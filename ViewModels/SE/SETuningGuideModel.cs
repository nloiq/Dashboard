using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Dashboard.ViewModels.SE{
    public class SETuningGuideModel
    {
        // Properties - using distinct names from the classes
        public GlobalTuningParamsData? GlobalParams { get; set; }
        public SolutionConvergenceParamsData? ConvergenceParams { get; set; }  // Property name
        public GrossErrorDetectionParamsData? GrossErrorParams { get; set; }   // Property name

        public void OnGet()
        {
            // TODO: In a real application, you would fetch this data
            // from your database or service layer.
            // This data would map to structures like APANMC, APSESC, etc.

            GlobalParams = new GlobalTuningParamsData  // Using class name
            {
                MEMPYS = 1.0,
                MXSCYC = 2,
                AMSCT = 3.0,
                ALSCNT = 3.0
            };

            ConvergenceParams = new SolutionConvergenceParamsData  // Using class name
            {
                PTOL = 0.01,
                QTOL = 0.01,
                ITRLIM = 50,
                DVLIM = 0.2,
                EXPTOL = 0.05,
                EXQTOL = 0.05,
                IDECEL = 4,
                DANLIM = 0.4,
                TAPFLG = true
            };

            GrossErrorParams = new GrossErrorDetectionParamsData  // Using class name
            {
                CHITE = 1.645,
                TCHEK = 2.0,
                NSIGMA = 3.0,
                REDNTH = 1.0E-10,
                DFMIN = 2.0,
                DORMAN = true,
                SDGMDA = true
            };
        }

        // Handler for updating parameters (example for MEMPYS)
        // public IActionResult OnPostUpdateMempys(double newValue) { ... }

        // Nested classes - each with a distinct name ending in "Data"
        public class GlobalTuningParamsData
        {
            public double MEMPYS { get; set; }
            public int MXSCYC { get; set; }
            public int MXECYC { get; set; }
            public double AMSCT { get; set; }
            public double ALSCNT { get; set; }
            public double BRFAC { get; set; }
            public double BDFAC { get; set; }
            public double VLMTFR { get; set; }
            public double ERRPMM { get; set; }
        }

        public class SolutionConvergenceParamsData  // Class name - different from property
        {
            public double PTOL { get; set; }          // Internal MW tolerance
            public double QTOL { get; set; }          // Internal MVAR tolerance
            public double EXPTOL { get; set; }        // External MW tolerance
            public double EXQTOL { get; set; }        // External MVAR tolerance
            public int ITRLIM { get; set; }           // Max iterations
            public int IDECEL { get; set; }           // Iteration to begin deceleration
            public double DVLIM { get; set; }         // Voltage magnitude change limit
            public double DANLIM { get; set; }        // Voltage angle change limit
            public double DTVLIM { get; set; }        // Tap ratio change limit
            public double DTALIM { get; set; }        // Tap angle change limit
            public bool TAPFLG { get; set; }          // Global tap estimation flag
            public bool BIGDOR { get; set; }          // BIG regulation control flag
            public double BIGTOL { get; set; }        // BIG MVAR tolerance
            public bool IFLANG { get; set; }          // Flat start flag
            public bool SDESTM { get; set; }          // Chi-square diagnostic flag
        }

        public class GrossErrorDetectionParamsData  // Class name - different from property
        {
            public double CHITE { get; set; }         // Standard normal distribution number
            public double TCHEK { get; set; }         // Student T threshold
            public double NSIGMA { get; set; }        // Gross error deadband
            public double REDNTH { get; set; }        // Low measurement redundancy threshold
            public double DFMIN { get; set; }         // Minimum degrees of freedom
            public bool DORMAN { get; set; }          // Dormant technique flag
            public bool SDGMDA { get; set; }          // Gross error diagnostic flag
            public double DORMLT { get; set; }        // Dormant measurement multiplier
            public int MGROSS { get; set; }           // Max gross errors allowed
            public double NORMTH { get; set; }        // Normalized residual threshold
            public double COVSIG { get; set; }        // Covariance-to-sigma threshold
        }
    }
}