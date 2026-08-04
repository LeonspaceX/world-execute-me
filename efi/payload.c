#include "efi.h"

EFI_STATUS EFIAPI efi_main(EFI_HANDLE ImageHandle, EFI_SYSTEM_TABLE *SystemTable)
{
    (void)ImageHandle;

    if (SystemTable != 0 && SystemTable->ConOut != 0)
    {
        SystemTable->ConOut->OutputString(SystemTable->ConOut, L"EXECUTION.\r\n");
        SystemTable->ConOut->OutputString(
            SystemTable->ConOut,
            L"World.execute(me); By Leonxie\r\n");
    }

    // Must not return: firmware would continue to the next boot entry and may enter Windows.
    volatile int spin = 1;
    while (spin)
    {
    }

    return EFI_SUCCESS;
}
