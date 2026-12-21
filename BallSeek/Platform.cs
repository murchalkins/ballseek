using System.Runtime.InteropServices;

partial class Platform
{
    const bool windows = false; // Платформа

    public class Global
    {
        public static string? GetTextFromClipboard()
        {
            return windows ? Windows.GetTextFromClipboard() : Linux.GetTextFromClipboard();
        }
        public static string GetUserPath()
        {
            return windows ? Windows.GetUserPath() : Linux.GetUserPath();
        }
        public static string GetFolderPath()
        {
            return windows ? Windows.GetFolderPath() : Linux.GetFolderPath();
        }
        public static string GetSettingsPath()
        {
            return windows ? Windows.GetSettingsPath() : Linux.GetSettingsPath();
        }
        public static void ShowMessageBox(string text, string caption)
        {
            if (windows)
            {
                Windows.ShowMessageBox(text, caption);
            }
            else
            {
                Linux.ShowMessageBox(text, caption);
            }
        }
    }
    partial class Linux
    {
        [LibraryImport("libX11.so.6")]
        private static partial IntPtr XOpenDisplay(IntPtr displayname);
        [LibraryImport("libX11.so.6")]
        private static partial IntPtr XDefaultRootWindow(IntPtr display);
        [LibraryImport("libX11.so.6")]
        private static partial IntPtr XCreateSimpleWindow(IntPtr display, IntPtr parent, int x, int y, uint width, uint height, uint border_width, ulong border, ulong background);
        [LibraryImport("libX11.so.6", StringMarshalling = StringMarshalling.Utf8)]
        private static partial int XInternAtom(IntPtr display, string atomname, [MarshalAs(UnmanagedType.Bool)] bool exists);
        [LibraryImport("libX11.so.6")]
        private static partial int XConvertSelection(IntPtr display, IntPtr selection, IntPtr target, IntPtr property, IntPtr requestor, IntPtr time);
        [LibraryImport("libX11.so.6")]
        private static partial int XNextEvent(IntPtr display, IntPtr address);
        [LibraryImport("libX11.so.6")]
        private static partial int XGetWindowProperty(IntPtr display, IntPtr window, IntPtr property, long long_offset, long long_length, [MarshalAs(UnmanagedType.Bool)] bool delete, IntPtr req_type, out IntPtr actual_type_return, out IntPtr actual_format_return, out ulong nitems_return, out ulong bytes_after_return, out IntPtr prop_return);
        [LibraryImport("libX11.so.6")]
        private static partial int XDestroyWindow(IntPtr display, IntPtr window);
        [LibraryImport("libX11.so.6")]
        private static partial int XCloseDisplay(IntPtr display);
        [LibraryImport("libX11.so.6")]
        private static partial int XFree(IntPtr data);
        [LibraryImport("libc")]
        private static partial uint geteuid();
        [LibraryImport("libc")]
        private static partial IntPtr getpwuid(uint euid);
        [LibraryImport("libgtk-3.so.0")]
        private static partial void gtk_init(IntPtr argc, IntPtr argv);

        [LibraryImport("libgtk-3.so.0", StringMarshalling = StringMarshalling.Utf8)]
        private static partial IntPtr gtk_message_dialog_new(
            IntPtr parent,
            int flags,
            int type,
            int buttons,
            string message);

        [LibraryImport("libgtk-3.so.0")]
        private static partial int gtk_dialog_run(IntPtr dialog);

        [LibraryImport("libgtk-3.so.0")]
        private static partial void gtk_widget_destroy(IntPtr widget);
        [LibraryImport("libgtk-3.so.0", StringMarshalling = StringMarshalling.Utf8)]
        private static partial void gtk_window_set_title(IntPtr window, string title);

        [StructLayout(LayoutKind.Sequential)]
        struct User
        {
            public IntPtr name;
            public IntPtr a;
            public uint b;
            public uint c;
            public IntPtr d;
            public IntPtr e;
            public IntPtr f;
        }

        public static unsafe string? GetTextFromClipboard()
        {
            IntPtr display = XOpenDisplay(0);
            if (display == IntPtr.Zero) return null;
            IntPtr rootwindow = XDefaultRootWindow(display);
            IntPtr window = XCreateSimpleWindow(display, rootwindow, 0, 0, 1, 1, 0, 0, 0);
            IntPtr eventik = (IntPtr)NativeMemory.Alloc(192);
            try
            {
                IntPtr clipboard = XInternAtom(display, "CLIPBOARD", false);
                IntPtr utf8 = XInternAtom(display, "UTF8_STRING", false);
                IntPtr ballseekcopy = XInternAtom(display, "ballseekcopy", false);
                XConvertSelection(display, clipboard, utf8, ballseekcopy, window, 0);
                while (true)
                {
                    XNextEvent(display, eventik);
                    int eventid = Marshal.ReadInt32(eventik);
                    if(eventid == 31)
                    {
                        XGetWindowProperty(display, window, ballseekcopy, 0, int.MaxValue / 4, true, 0, out _, out _, out ulong length, out _, out IntPtr property);
                        string text = Marshal.PtrToStringUTF8(property, (int)length);
                        XFree(property);
                        return text;
                    }
                }
            }
            finally
            {
                if (window != IntPtr.Zero) XDestroyWindow(display, window);
                XCloseDisplay(display);
                NativeMemory.Free(eventik.ToPointer());
            }
        }
        public static string GetUserPath()
        {
            uint id = geteuid();
            IntPtr idstruct = getpwuid(id);
            User user = Marshal.PtrToStructure<User>(idstruct);
            string username = Marshal.PtrToStringUTF8(user.name)!;
            if(id == 0)
            {
                return $"/{username}";
            }
            else
            {
                return $"/home/{username}";
            }
        }
        public static string GetFolderPath()
        {
            return GetUserPath() + "/BallSeek";
        }
        public static string GetSettingsPath()
        {
            return GetFolderPath() + "/settings";
        }
        public static void ShowMessageBox(string text, string caption)
        {
            gtk_init(IntPtr.Zero, IntPtr.Zero);
            IntPtr window = gtk_message_dialog_new(IntPtr.Zero, 0, 1, 1, text);
            gtk_window_set_title(window, caption);
            gtk_dialog_run(window);
            
        }
    }
    public partial class Windows
    {
        [LibraryImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool OpenClipboard(IntPtr window);
        [LibraryImport("user32.dll")]
        private static partial IntPtr GetClipboardData(uint format);
        [LibraryImport("kernel32.dll")]
        private static partial IntPtr GlobalLock(IntPtr address);
        [LibraryImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool GlobalUnlock(IntPtr address);
        [LibraryImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool CloseClipboard();
        [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf8)]
        private static partial int MessageBoxA(IntPtr hWnd, string lpText, string lpCaption, uint uType);


        public static string? GetTextFromClipboard()
        {
            if (!OpenClipboard(IntPtr.Zero))
            {
                return null;
            }
            try
            {
                IntPtr text = GetClipboardData(13);
                IntPtr lockedtext = GlobalLock(text);
                try
                {
                    if (lockedtext == IntPtr.Zero) return null;
                    return Marshal.PtrToStringUni(lockedtext);
                }
                finally
                {
                    GlobalUnlock(lockedtext);
                }
            }
            finally
            {
                CloseClipboard();
            }
        }
        public static string GetUserPath()
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        }
        public static string GetFolderPath()
        {
            return GetUserPath() + @"\AppData\Local\BallSeek";
        }
        public static string GetSettingsPath()
        {
            return GetFolderPath() + @"\settings.txt";
        }
        public static void ShowMessageBox(string text, string caption)
        {
            MessageBoxA(IntPtr.Zero, text, caption, (uint)0x00000010L);
        }
    }
}