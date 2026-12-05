namespace RageChecker
{
    public class Usn
    {
        // Field: String[] InterestExt;
        // Field: UInt32 FSCTL_QUERY_USN_JOURNAL;
        // Field: UInt32 FSCTL_READ_USN_JOURNAL;
        // Field: UInt32 R_DELETE;
        // Field: UInt32 R_RENAME_OLD;
        // Field: UInt32 R_RENAME_NEW;
        // Field: UInt32 R_CREATE;
        public String ReasonText(UInt32 r) // IL_Size: 191 bytes
        {
        }
        public Boolean Interesting(String name) // IL_Size: 109 bytes
        {
        }
        public String ResolveDir(SafeFileHandle vol, UInt64 frn) // IL_Size: 174 bytes
        {
        }
        public UsnResult Read(Char drive, TimeSpan window) // IL_Size: 1007 bytes
        {
        }
    }
}
