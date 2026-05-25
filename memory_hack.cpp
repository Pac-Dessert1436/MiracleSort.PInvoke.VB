#include <cstdint>

#ifdef _WIN32
#define EXPORT extern "C" __declspec(dllexport)
#else
#define EXPORT extern "C"
#endif

using byte = unsigned char;
using intptr = uintptr_t;

EXPORT void poke_mem(intptr addr, byte val)
{
    *reinterpret_cast<byte *>(addr) = val;
}

EXPORT byte peek_mem(intptr addr)
{
    return *reinterpret_cast<byte *>(addr);
}