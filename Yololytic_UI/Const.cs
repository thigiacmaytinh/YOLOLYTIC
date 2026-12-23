using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yololytic
{
    internal class Const
    {
        public class ExtractModes
        {
            public const string FrameOnly = "FrameOnly";
            public const string FrameAndLabel = "FrameAndLabel";
        }

        public class OutputModes
        {
            public const string Draw = "Draw";
            public const string ExtractLabel = "ExtractLabel";
            public const string Crop = "Crop";
        }
    }
}
