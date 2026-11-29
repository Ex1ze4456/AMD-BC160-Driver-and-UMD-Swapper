// amdxcffx64.dll RDNA 1 Optimized FSR 4.0.2 Driver Bridge
// Routes native FidelityFX Driver Override (UpdateFfxApiProvider) upscaler calls
// directly to the RDNA 1 optimized FSR 4.0.2 INT8 DLL (~1.83 ms @ 1080p Quality),
// while forwarding Frame Generation & other effects to stock amdxcffx64_amd.dll.

#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <stdint.h>
#include <string.h>
#include <new>

// FidelityFX API constants
static constexpr uint64_t FFX_API_EFFECT_MASK            = 0xFFFF0000ULL;
static constexpr uint64_t FFX_API_EFFECT_ID_UPSCALE      = 0x00010000ULL;
static constexpr uint64_t FFX_API_DESC_TYPE_OVERRIDE_VER = 0x00000005ULL;
static constexpr uint32_t FFX_API_RETURN_OK              = 0;
static constexpr uint32_t FFX_API_RETURN_NO_PROVIDER     = 4;

// RDNA 1 DLL internal 4.0.2 version ID (from ffx_provider_fsr4_dx12.cpp)
static constexpr uint64_t RDNA1_INNER_VERSION_ID         = 0xF5A5CA1E01000002ULL;
// Driver-override version ID exposed to games (bit31 = driver override flag, patch=3 > 4.0.2)
static constexpr uint64_t RDNA1_DRIVER_VERSION_ID        = 0xF5A5CA1E81000003ULL;
static const char*        RDNA1_DRIVER_VERSION_NAME      = "4.0.2 RDNA1";

struct ffxApiHeader {
    uint64_t      type;
    ffxApiHeader* pNext;
};

struct ffxOverrideVersion {
    ffxApiHeader header;
    uint64_t     versionId;
};

typedef uint32_t (*pfnCanProvide)(uint64_t typeId);
typedef uint32_t (*pfnCreateContext)(void* context, void* desc, const void* allocator);
typedef uint32_t (*pfnDestroyContext)(void* context, const void* allocator);
typedef uint32_t (*pfnConfigure)(void* context, const void* desc);
typedef uint32_t (*pfnQuery)(void* context, void* desc);
typedef uint32_t (*pfnDispatch)(void* context, const void* desc);

struct ffxProviderInterface {
    uint64_t          versionId;
    const char*       versionName;
    pfnCanProvide     canProvide;
    pfnCreateContext  createContext;
    pfnDestroyContext destroyContext;
    pfnConfigure      configure;
    pfnQuery          query;
    pfnDispatch       dispatch;
};

struct ExternalProviderDataV2 {
    uint32_t             structVersion; // == 2
    uint32_t             _pad;
    uint64_t             descType;
    ffxProviderInterface provider;
};

// Context wrapper so ffxProviderExternal's overwrite of (*context)->provider
// never corrupts the inner RDNA 1 DLL's InternalContextHeader!
struct ProxyCtx {
    void* extProviderSlot;
    void* innerCtx;
};

typedef uint32_t (__cdecl *PFN_ffxCreateContext)(void** context, void* desc, const void* memCb);
typedef uint32_t (__cdecl *PFN_ffxDestroyContext)(void** context, const void* memCb);
typedef uint32_t (__cdecl *PFN_ffxConfigure)(void** context, const void* desc);
typedef uint32_t (__cdecl *PFN_ffxQuery)(void** context, void* desc);
typedef uint32_t (__cdecl *PFN_ffxDispatch)(void** context, const void* desc);

typedef HRESULT (__cdecl *PFN_UpdateFfxApiProvider)(void* pData, uint32_t dataSizeInBytes);
typedef HRESULT (__cdecl *PFN_UpdateFfxApiProviderEx)(void* pData, uint32_t dataSizeInBytes, const void* pMeta);

static SRWLOCK                  g_lock         = SRWLOCK_INIT;
static HMODULE                  g_selfMod      = nullptr;
static HMODULE                  g_rdna1Mod     = nullptr;
static HMODULE                  g_amdOrigMod   = nullptr;

static PFN_ffxCreateContext     g_pCreate      = nullptr;
static PFN_ffxDestroyContext    g_pDestroy     = nullptr;
static PFN_ffxConfigure         g_pConfigure   = nullptr;
static PFN_ffxQuery             g_pQuery       = nullptr;
static PFN_ffxDispatch          g_pDispatch    = nullptr;

static PFN_UpdateFfxApiProvider   g_pAmdUpdate   = nullptr;
static PFN_UpdateFfxApiProviderEx g_pAmdUpdateEx = nullptr;

static thread_local bool        g_inProxy      = false;

struct RecursionGuard {
    bool prev;
    RecursionGuard() : prev(g_inProxy) { g_inProxy = true; }
    ~RecursionGuard() { g_inProxy = prev; }
};

static bool GetSelfDir(wchar_t* outBuf, size_t cap) {
    if (!g_selfMod) {
        GetModuleHandleExW(
            GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT,
            reinterpret_cast<LPCWSTR>(&GetSelfDir),
            &g_selfMod);
    }
    if (!g_selfMod) return false;
    DWORD n = GetModuleFileNameW(g_selfMod, outBuf, static_cast<DWORD>(cap));
    if (n == 0 || n >= cap) return false;
    for (DWORD i = n; i > 0; --i) {
        if (outBuf[i - 1] == L'\\' || outBuf[i - 1] == L'/') {
            outBuf[i] = L'\0';
            return true;
        }
    }
    return false;
}

static bool EnsureRdna1Loaded() {
    if (g_pCreate && g_pDestroy && g_pConfigure && g_pQuery && g_pDispatch) return true;
    AcquireSRWLockExclusive(&g_lock);
    if (!g_rdna1Mod) {
        wchar_t path[MAX_PATH * 2];
        if (GetSelfDir(path, MAX_PATH * 2)) {
            wcscat_s(path, L"amd_fidelityfx_upscaler_dx12_rdna1.dll");
            g_rdna1Mod = LoadLibraryW(path);
        }
        if (!g_rdna1Mod) {
            g_rdna1Mod = LoadLibraryW(L"C:\\AMD_UMD_Custom\\26.11.2\\amd_fidelityfx_upscaler_dx12_rdna1.dll");
        }
        if (g_rdna1Mod) {
            g_pCreate    = reinterpret_cast<PFN_ffxCreateContext>(GetProcAddress(g_rdna1Mod, "ffxCreateContext"));
            g_pDestroy   = reinterpret_cast<PFN_ffxDestroyContext>(GetProcAddress(g_rdna1Mod, "ffxDestroyContext"));
            g_pConfigure = reinterpret_cast<PFN_ffxConfigure>(GetProcAddress(g_rdna1Mod, "ffxConfigure"));
            g_pQuery     = reinterpret_cast<PFN_ffxQuery>(GetProcAddress(g_rdna1Mod, "ffxQuery"));
            g_pDispatch  = reinterpret_cast<PFN_ffxDispatch>(GetProcAddress(g_rdna1Mod, "ffxDispatch"));
        }
    }
    ReleaseSRWLockExclusive(&g_lock);
    return (g_pCreate && g_pDestroy && g_pConfigure && g_pQuery && g_pDispatch);
}

static void EnsureAmdOrigLoaded() {
    if (g_amdOrigMod) return;
    AcquireSRWLockExclusive(&g_lock);
    if (!g_amdOrigMod) {
        wchar_t path[MAX_PATH * 2];
        if (GetSelfDir(path, MAX_PATH * 2)) {
            wcscat_s(path, L"amdxcffx64_amd.dll");
            g_amdOrigMod = LoadLibraryW(path);
        }
        if (!g_amdOrigMod) {
            g_amdOrigMod = LoadLibraryW(L"C:\\AMD_UMD_Custom\\26.11.2\\amdxcffx64_amd.dll");
        }
        if (g_amdOrigMod) {
            g_pAmdUpdate   = reinterpret_cast<PFN_UpdateFfxApiProvider>(GetProcAddress(g_amdOrigMod, "UpdateFfxApiProvider"));
            g_pAmdUpdateEx = reinterpret_cast<PFN_UpdateFfxApiProviderEx>(GetProcAddress(g_amdOrigMod, "UpdateFfxApiProviderEx"));
        }
    }
    ReleaseSRWLockExclusive(&g_lock);
}

// Temporarily rewrites or appends ffxOverrideVersion in pNext chain so the inner RDNA 1 DLL
// ALWAYS selects our 4.0.2 RDNA 1 provider (0xF5A5CA1E01000002), then restores caller's chain!
struct ScopedVersionOverride {
    ffxApiHeader*      tailNode     = nullptr;
    ffxOverrideVersion* existingNode = nullptr;
    uint64_t           savedVerId   = 0;
    ffxOverrideVersion localNode    = {};

    explicit ScopedVersionOverride(ffxApiHeader* head) {
        if (!head) return;
        ffxApiHeader* it = head;
        while (it) {
            if (it->type == FFX_API_DESC_TYPE_OVERRIDE_VER) {
                existingNode = reinterpret_cast<ffxOverrideVersion*>(it);
                savedVerId = existingNode->versionId;
                existingNode->versionId = RDNA1_INNER_VERSION_ID;
                return;
            }
            if (!it->pNext) {
                tailNode = it;
                break;
            }
            it = it->pNext;
        }
        if (tailNode) {
            localNode.header.type  = FFX_API_DESC_TYPE_OVERRIDE_VER;
            localNode.header.pNext = nullptr;
            localNode.versionId    = RDNA1_INNER_VERSION_ID;
            tailNode->pNext        = &localNode.header;
        }
    }

    ~ScopedVersionOverride() {
        if (existingNode) {
            existingNode->versionId = savedVerId;
        } else if (tailNode) {
            tailNode->pNext = nullptr;
        }
    }
};

static uint32_t __cdecl ProxyCanProvide(uint64_t typeId) {
    return ((typeId & FFX_API_EFFECT_MASK) == FFX_API_EFFECT_ID_UPSCALE) ? 1u : 0u;
}

static uint32_t __cdecl ProxyCreateContext(void* contextPtr, void* desc, const void* allocator) {
    if (!contextPtr || !desc || !EnsureRdna1Loaded()) return FFX_API_RETURN_NO_PROVIDER;
    RecursionGuard guard;
    ScopedVersionOverride verFix(reinterpret_cast<ffxApiHeader*>(desc));

    void* innerCtx = nullptr;
    uint32_t rc = g_pCreate(&innerCtx, desc, allocator);
    if (rc != FFX_API_RETURN_OK || !innerCtx) return rc ? rc : FFX_API_RETURN_NO_PROVIDER;

    ProxyCtx* wrapper = new (std::nothrow) ProxyCtx{ nullptr, innerCtx };
    if (!wrapper) {
        g_pDestroy(&innerCtx, allocator);
        return FFX_API_RETURN_NO_PROVIDER;
    }
    *reinterpret_cast<void**>(contextPtr) = wrapper;
    return FFX_API_RETURN_OK;
}

static uint32_t __cdecl ProxyDestroyContext(void* contextPtr, const void* allocator) {
    if (!contextPtr || !EnsureRdna1Loaded()) return FFX_API_RETURN_OK;
    ProxyCtx* wrapper = *reinterpret_cast<ProxyCtx**>(contextPtr);
    if (!wrapper) return FFX_API_RETURN_OK;
    RecursionGuard guard;
    void* inner = wrapper->innerCtx;
    uint32_t rc = inner ? g_pDestroy(&inner, allocator) : FFX_API_RETURN_OK;
    delete wrapper;
    *reinterpret_cast<void**>(contextPtr) = nullptr;
    return rc;
}

static uint32_t __cdecl ProxyConfigure(void* contextPtr, const void* desc) {
    if (!contextPtr || !desc || !EnsureRdna1Loaded()) return FFX_API_RETURN_NO_PROVIDER;
    ProxyCtx* wrapper = *reinterpret_cast<ProxyCtx**>(contextPtr);
    if (!wrapper || !wrapper->innerCtx) return FFX_API_RETURN_NO_PROVIDER;
    RecursionGuard guard;
    void* inner = wrapper->innerCtx;
    return g_pConfigure(&inner, desc);
}

static uint32_t __cdecl ProxyQuery(void* contextPtr, void* desc) {
    if (!desc || !EnsureRdna1Loaded()) return FFX_API_RETURN_NO_PROVIDER;
    RecursionGuard guard;
    if (contextPtr) {
        ProxyCtx* wrapper = *reinterpret_cast<ProxyCtx**>(contextPtr);
        if (wrapper && wrapper->innerCtx) {
            void* inner = wrapper->innerCtx;
            return g_pQuery(&inner, desc);
        }
    }
    ScopedVersionOverride verFix(reinterpret_cast<ffxApiHeader*>(desc));
    return g_pQuery(nullptr, desc);
}

static uint32_t __cdecl ProxyDispatch(void* contextPtr, const void* desc) {
    if (!contextPtr || !desc || !EnsureRdna1Loaded()) return FFX_API_RETURN_NO_PROVIDER;
    ProxyCtx* wrapper = *reinterpret_cast<ProxyCtx**>(contextPtr);
    if (!wrapper || !wrapper->innerCtx) return FFX_API_RETURN_NO_PROVIDER;
    RecursionGuard guard;
    void* inner = wrapper->innerCtx;
    return g_pDispatch(&inner, desc);
}

static bool TryFillRdna1Upscaler(void* pData, uint32_t dataSizeInBytes) {
    if (g_inProxy) return true; // Prevent self-recursion from inner RDNA 1 DLL's GetExternalProviders()
    if (dataSizeInBytes < sizeof(ExternalProviderDataV2)) return false;

    auto* ext = reinterpret_cast<ExternalProviderDataV2*>(pData);
    if (ext->structVersion != 2) return false;
    if ((ext->descType & FFX_API_EFFECT_MASK) != FFX_API_EFFECT_ID_UPSCALE) return false;

    if (!EnsureRdna1Loaded()) return false;

    ext->provider.versionId      = RDNA1_DRIVER_VERSION_ID;
    ext->provider.versionName    = RDNA1_DRIVER_VERSION_NAME;
    ext->provider.canProvide     = &ProxyCanProvide;
    ext->provider.createContext  = &ProxyCreateContext;
    ext->provider.destroyContext = &ProxyDestroyContext;
    ext->provider.configure      = &ProxyConfigure;
    ext->provider.query          = &ProxyQuery;
    ext->provider.dispatch       = &ProxyDispatch;
    return true;
}

extern "C" __declspec(dllexport) HRESULT __cdecl UpdateFfxApiProvider(void* pData, uint32_t dataSizeInBytes) {
    if (!pData || dataSizeInBytes == 0) return E_INVALIDARG;
    if (TryFillRdna1Upscaler(pData, dataSizeInBytes)) return S_OK;
    EnsureAmdOrigLoaded();
    if (g_pAmdUpdate) return g_pAmdUpdate(pData, dataSizeInBytes);
    return S_OK;
}

extern "C" __declspec(dllexport) HRESULT __cdecl UpdateFfxApiProviderEx(void* pData, uint32_t dataSizeInBytes, const void* pMeta) {
    if (!pData || dataSizeInBytes == 0) return E_INVALIDARG;
    if (TryFillRdna1Upscaler(pData, dataSizeInBytes)) return S_OK;
    EnsureAmdOrigLoaded();
    if (g_pAmdUpdateEx) return g_pAmdUpdateEx(pData, dataSizeInBytes, pMeta);
    if (g_pAmdUpdate) return g_pAmdUpdate(pData, dataSizeInBytes);
    return S_OK;
}

BOOL WINAPI DllMain(HINSTANCE hinstDLL, DWORD fdwReason, LPVOID) {
    if (fdwReason == DLL_PROCESS_ATTACH) {
        g_selfMod = hinstDLL;
        DisableThreadLibraryCalls(hinstDLL);
    }
    return TRUE;
}
