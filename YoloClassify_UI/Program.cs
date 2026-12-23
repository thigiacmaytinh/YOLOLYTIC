using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TGMT;
using TGMTcs;

namespace YoloClassify
{
    static class Program
    {
        public static bool inited = false;

        public static bool selectClass = false;
        public static List<int> classSelecteds = new List<int>();

        public static string weightPath = "";
        public static string classesPath = "";
        public static int inputWidth = 224;
        public static int inputHeight = 224;

#if HAVE_CUDA
        public static int limitVRAM = 1024;
#endif
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            TGMTregistry.GetInstance().Init("YOLOCLASSIFIER");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(FormMain.GetInstance());
        }
    }
}
