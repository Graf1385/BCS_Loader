using System.Drawing;
using System.Reflection;

namespace BCS_Loader
{
    static class Icons
    {
        private static Bitmap Load(string name)
        {
            var asm = Assembly.GetExecutingAssembly();
            using (var stream = asm.GetManifestResourceStream("BCS_Loader.Images." + name))
                return new Bitmap(stream);
        }

        public static Bitmap Connect(bool connected)
        {
            return Load(connected ? "disconnect.png" : "connect.png");
        }

        public static Bitmap Gear()
        {
            return Load("settings.png");
        }
    }
}
