namespace RageChecker
{
    public class Native
    {
        // Field: UInt32 GENERIC_READ;
        public SafeFileHandle CreateFile(String name, UInt32 access, UInt32 share, IntPtr sec, UInt32 disp, UInt32 flags, IntPtr tmpl) // IL_Size: 0 bytes
        {
        }
        public Boolean DeviceIoControl(SafeFileHandle h, UInt32 code, IntPtr inBuf, UInt32 inSize, IntPtr outBuf, UInt32 outSize, UInt32& ret, IntPtr ov) // IL_Size: 0 bytes
        {
        }
        public SafeFileHandle OpenFileById(SafeFileHandle volHint, FILE_ID_DESCRIPTOR& desc, UInt32 access, UInt32 share, IntPtr sec, UInt32 flags) // IL_Size: 0 bytes
        {
        }
        public UInt32 GetFinalPathNameByHandle(SafeFileHandle h, StringBuilder sb, UInt32 len, UInt32 flags) // IL_Size: 0 bytes
        {
        }
        public UInt64 GetTickCount64() // IL_Size: 0 bytes
        {
        }
        public Int32 RegQueryInfoKey(SafeRegistryHandle hKey, IntPtr lpClass, IntPtr lpcbClass, IntPtr lpReserved, IntPtr lpcSubKeys, IntPtr lpcbMaxSubKeyLen, IntPtr lpcbMaxClassLen, IntPtr lpcValues, IntPtr lpcbMaxValueNameLen, IntPtr lpcbMaxValueLen, IntPtr lpcbSecurityDescriptor, Int64& lpftLastWriteTime) // IL_Size: 0 bytes
        {
        }
        public Int32 DnsGetCacheDataTable(IntPtr& ppTable) // IL_Size: 0 bytes
        {
        }
        public DateTime KeyTime(RegistryKey k) // IL_Size: 87 bytes
        {
        }
    }
}
