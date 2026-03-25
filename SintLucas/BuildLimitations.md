# WEBGL Build Limitations

## Threads (C#):
Managed threads and System.Threading.* aren’t supported. Only native C/C++ worker threads are possible, and only with SharedArrayBuffer + cross-origin isolation (COOP/COEP) on a secure origin. Even then, C# still runs single-threaded. 

## Networking:
No raw sockets, no ICMP ping, no System.Net. Use HTTP(S)/WebSockets and respect CORS. 

## Graphics:
WebGL 2.0 baseline (OGLES3-level). Realtime GI unsupported (baked only). Compute shaders: not supported in WebGL. Video: don’t import into build, stream via VideoPlayer URL. 

## Render pipelines:
Use URP. HDRP isn’t supported on WebGL (depends on features WebGL lacks). 

## Audio:
Basic only (Web Audio backend). Expect autoplay/device restrictions and fewer FMOD features. 

## Memory:
WebAssembly heap tops out around 2 GB (configurable). Asset .data unpacks to browser memory, watch peak usage. GC only runs end-of-frame -> avoid per-frame temp churn. 

## Profiling & perf:
Can’t attach the Editor to a running Web build; draw-call profiling not available. CPU-side WebGL calls are slower than native, batch/instance aggressively. Background tabs get throttled. 

## Input:
No physical -> layout keyboard mapping in the Input System (non-EN layouts can be quirky). 

## Codegen:
AOT only, no System.Reflection.Emit or JIT. 

## Build/deploy quirks:
Use compression (Brotli/Gzip → .unityweb). Unity’s “Build & Run” mini-server lacks caching. Real caching uses IndexedDB/Cache API via Data Caching.