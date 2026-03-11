using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dashboard.ViewModels.CA
{
    public class SecurityAnalysisGuideModel
    {
        // Properties for each major data structure category
        public ApplicationsExecutiveData? APXData { get; set; }
        public List<BusBarData>? BusBars { get; set; }
        public List<RegulatedBusBarData>? RegulatedBusBars { get; set; }
        public List<GeneratorData>? Generators { get; set; }
        public List<BIGData>? BIGPoints { get; set; }
        public List<LoadData>? Loads { get; set; }
        public List<CircuitData>? Circuits { get; set; }
        public List<TransformerData>? Transformers { get; set; }
        public List<ShuntData>? Shunts { get; set; }
        public List<SwitchData>? Switches { get; set; }
        public List<FlowGateData>? FlowGates { get; set; }
        public List<ControlAreaData>? ControlAreas { get; set; }
        public List<ReserveZoneData>? ReserveZones { get; set; }
        public List<RelayData>? Relays { get; set; }
        public List<ContingencyData>? Contingencies { get; set; }
        public OPFData? OPF { get; set; }
        public HVDCData? HVDC { get; set; }
        public SVCData? SVC { get; set; }
        public MotorData? Motors { get; set; }
        public StateEstimatorData? StateEstimator { get; set; }
        public RemedialActionData? RemedialAction { get; set; }
        public TransferPathData? TransferPaths { get; set; }
        public ModelTypeData? ModelTypes { get; set; }

        public void OnGet()
        {
            // Initialize Applications Executive Data
            APXData = new ApplicationsExecutiveData
            {
                // SOAXPA Parameters
                AXSTAT = "N",
                MSGSTA = "N",
                RERATE = 1,
                RESULT = "INVL",
                SEDLAY = 1,
                SESTAT = "N",
                SEWAIT = 10,

                // SOCATB - Category Control
                Categories = new List<CategoryData>
                {
                    new CategoryData { ECATNO = 1, EXECUT = "ONLY ONE", PRIOR = 1 },
                    new CategoryData { ECATNO = 2, EXECUT = "MULTIPLE", PRIOR = 5 }
                },

                // SOFUNC - Function Table
                Functions = new List<FunctionData>
                {
                    new FunctionData { FUNCNO = 1, FNAME = "State Estimator", PRGNAM = "sesolver", CATNUM = 1, DISABL = "N", IMPLM = "Y" },
                    new FunctionData { FUNCNO = 2, FNAME = "Contingency Analysis", PRGNAM = "caexec", CATNUM = 1, DISABL = "N", IMPLM = "Y" },
                    new FunctionData { FUNCNO = 3, FNAME = "Dispatcher Load Flow", PRGNAM = "dlfexec", CATNUM = 2, DISABL = "N", IMPLM = "Y" }
                },

                // SOSMEL - Study Mode List
                StudyModeFunctions = new List<StudyModeFunctionData>
                {
                    new StudyModeFunctionData { EXECNO = 10, SMFUNC = 3, INHIB1 = "N", INHIB2 = "N", INHIB3 = "N", INHIB4 = "N", INHIB5 = "N" },
                    new StudyModeFunctionData { EXECNO = 20, SMFUNC = 2, INHIB1 = "N", INHIB2 = "N", INHIB3 = "N", INHIB4 = "N", INHIB5 = "N" }
                },

                // SOXLST - Real-Time List
                RealTimeFunctions = new List<RealTimeFunctionData>
                {
                    new RealTimeFunctionData { EXECNO = 10, SELIST = 1, INHIB = "N" },
                    new RealTimeFunctionData { EXECNO = 20, SELIST = 2, INHIB = "N" }
                }
            };

            // Sample Bus Bars
            BusBars = new List<BusBarData>
            {
                new BusBarData
                {
                    CBBNAM = "BUS138-A",
                    SUBNAM = "SUBSTATION1",
                    BSVNOM = 138.0,
                    BDFVOL = 138.0,
                    BSVMIN = 130.0,
                    BSVMAX = 145.0,
                    BTVMIN = 125.0,
                    BTVMAX = 150.0,
                    PSEUDO = "N",
                    IPSARN = 0,
                    VALPHA = 1.0,
                    VERROR = 1.0,
                    ELCODv = "Y",
                    BVWFAC = 10,
                    BVDWFC = 5,
                    DELTAV = 6.0,
                    ALMCAT = 1,
                    PROTECT = "Y",
                    SMCATE = "Y",
                    SMSYST = "Y",
                    SMRTFL = "N",
                    CATTYP = "TRN",
                    ALTNAM = "BUS138",
                    SRCUPD = "NO"
                },
                new BusBarData
                {
                    CBBNAM = "BUS345-B",
                    SUBNAM = "SUBSTATION2",
                    BSVNOM = 345.0,
                    BDFVOL = 345.0,
                    BSVMIN = 330.0,
                    BSVMAX = 360.0,
                    PSEUDO = "N",
                    IPSARN = 1,
                    CATTYP = "TRN",
                    SRCUPD = "NO"
                }
            };

            // Sample Regulated Bus Bars
            RegulatedBusBars = new List<RegulatedBusBarData>
            {
                new RegulatedBusBarData
                {
                    CBBNAM = "RBUS138",
                    SUBNAM = "SUBSTATION1",
                    BSVNOM = 138.0,
                    BDFVOL = 138.0,
                    BSVMIN = 135.0,
                    BSVMAX = 142.0,
                    ISSPL = 1,
                    VRANGE = 2.0,
                    RBVER = 0.5,
                    SRCUPD = "NO"
                }
            };

            // Sample Generators
            Generators = new List<GeneratorData>
            {
                new GeneratorData
                {
                    CGENUN = "GEN001",
                    CBBNAM = "BUS138-A",
                    HLIMH = 500,
                    HLIML = 50,
                    MVARAT = 550,
                    DISFAC = 50,
                    SEDSFC = 50,
                    RPWFAC = 50,
                    QFACTR = 1.0,
                    VOLTRG = "Y",
                    OPFEQP = "Y",
                    OPFMOD = "N",
                    RPSEQP = "Y",
                    RPSMOD = "N",
                    IDEALY = 10,
                    
                    // Capability Curve
                    GMW1 = 0, GMW2 = 100, GMW3 = 200, GMW4 = 300, GMW5 = 400, GMW6 = 500,
                    QMAX1 = 200, QMAX2 = 180, QMAX3 = 160, QMAX4 = 140, QMAX5 = 120, QMAX6 = 100,
                    QMIN1 = -100, QMIN2 = -90, QMIN3 = -80, QMIN4 = -70, QMIN5 = -60, QMIN6 = -50,
                    
                    // Sequence Impedances
                    X0 = 0.1, X2 = 0.1, XD = 0.2, XDD = 0.15,
                    R0 = 0.01, R2 = 0.01, RD = 0.01, RDD = 0.01,
                    
                    // DSA Model Data
                    MODELD = "GENCLS",
                    INETIM = 50.0,
                    DMCOEF = 0.0,
                    DSYNCX = 1.5,
                    QSYNCX = 1.4,
                    DTRANX = 0.3,
                    QTRANX = 0.3,
                    DSUBTX = 0.2,
                    QSUBTX = 0.2,
                    TDTRAN = 5.0,
                    TQTRAN = 0.5,
                    AVRKE = 100.0,
                    AVRTE = 0.05,
                    EFDMAX = 5.0,
                    EFDMIN = -5.0,
                    RZONNM = "RZONE1"
                }
            };

            // Sample BIG Points
            BIGPoints = new List<BIGData>
            {
                new BIGData
                {
                    CBGNAM = "BIG001",
                    CBBNAM = "BUS345-B",
                    BIGTYP = "GEN",
                    GPMAX = 200,
                    GPMIN = 0,
                    BGMAXR = 100,
                    BGMINR = -50,
                    VOLTRG = "Y",
                    CBBNM1 = "RBUS138",
                    DISFAC = 30,
                    SECSFC = 30,
                    RPWFAC = 30,
                    QFACTR = 1.0,
                    PUMP = "N",
                    OPFEQP = "Y",
                    OPFMOD = "N",
                    RPSEQP = "Y",
                    RPSMOD = "N",
                    
                    // DSA Model Data
                    MODELD = "GENCLS",
                    INETIM = 30.0,
                    DSYNCX = 1.2,
                    QSYNCX = 1.2,
                    DTRANX = 0.25,
                    QTRANX = 0.25,
                    DSUBTX = 0.15,
                    QSUBTX = 0.15
                }
            };

            // Sample Loads
            Loads = new List<LoadData>
            {
                new LoadData
                {
                    CBLNAM = "LOAD001",
                    CBBNAM = "BUS138-A",
                    LDTYPE = "CONF",
                    CLTNAM = "RESIDENTIAL",
                    LDARNA = "AREA1",
                    BLCOEF = 0.5,
                    PLPERR = 2.0,
                    PLQERR = 2.0,
                    ELCODp = "Y",
                    ELCODQ = "N",
                    PALPHA = 1.0,
                    QALPHA = 1.0,
                    PERROR = 2.0,
                    QERROR = 1.0,
                    PSIGN = "N",
                    QSIGN = "N",
                    OPFEQP = "Y",
                    OPFMOD = "N",
                    MOTNAM = "",
                    LODTYP = 1,
                    EBRCN1 = "",
                    EBRCN2 = ""
                }
            };

            // Sample Circuits
            Circuits = new List<CircuitData>
            {
                new CircuitData
                {
                    CFCTNA = "LINE138-1",
                    BBNAMF = "BUS138-A",
                    BBNAMT = "BUS138-B",
                    RESIST = 0.01,
                    REACT = 0.05,
                    RES0 = 0.02,
                    REACT0 = 0.15,
                    LNCHRG = 0.001,
                    FMWL = 200,
                    TMWL = 200,
                    FMVARL = 100,
                    TMVARL = 100,
                    FCIRL1 = 250, FCIRL2 = 250, FCIRL3 = 250, FCIRL4 = 250,
                    TCIRL1 = 250, TCIRL2 = 250, TCIRL3 = 250, TCIRL4 = 250,
                    PDELTA = 5.0,
                    VANGLM = 30.0,
                    ELCOPF = "Y",
                    ELCOPT = "Y",
                    ELCOQF = "Y",
                    ELCOQT = "Y",
                    PALPHF = 1.0,
                    PALPHT = 1.0,
                    QALPHF = 1.0,
                    QALPHT = 1.0,
                    PERROF = 1.0,
                    PERROT = 1.0,
                    QERROF = 1.0,
                    QERROT = 1.0,
                    PSIGNF = "N",
                    PSIGNT = "N",
                    QSIGNF = "N",
                    QSIGNT = "N",
                    CFWFAC = 10,
                    PSSBNO = 0,
                    STLFLG = "N",
                    PROTEC = "Y",
                    SMCATE = "Y",
                    SMSYST = "Y",
                    SMRTFL = "F"
                }
            };

            // Sample Transformers
            Transformers = new List<TransformerData>
            {
                new TransformerData
                {
                    CFTRNA = "XFMR138-345",
                    BBNAMF = "BUS138-A",
                    BBNAMT = "BUS345-B",
                    TRTYPE = "INPH",
                    ICBUS = "T",
                    RESIST = 0.001,
                    REACT = 0.08,
                    FIXVR = 2.5,
                    FIXPH = 0.0,
                    LNCHRG = 0.0,
                    TAPMIN = 1,
                    TAPMAX = 33,
                    TAPINI = 17,
                    STPPVR = 0.00625,
                    STPPPH = 0.0,
                    PCONDT = "Y",
                    VRANGE = 2.0,
                    PRANGE = 0.0,
                    PSCH = 0.0,
                    TCULON = "Y",
                    PSHION = "N",
                    CBBNAM = "RBUS138",
                    TR3FLG = "N",
                    VCOMLG = "",
                    VREMLG = "",
                    WINDCF = "YEYE"
                }
            };

            // Sample Shunts
            Shunts = new List<ShuntData>
            {
                new ShuntData
                {
                    CSRNAM = "CAP138-1",
                    CBBNAM = "BUS138-A",
                    SRSUS = 0.05,
                    QVALUE = 20,
                    QFACTR = 1.0,
                    XZERO = 99999.0,
                    IDELAY = 10,
                    BREAK1 = ""
                }
            };

            // Sample Switches
            Switches = new List<SwitchData>
            {
                new SwitchData
                {
                    CBCFNA = "CB138-1",
                    SUBNAM = "SUBSTATION1",
                    PNTNAM = "CB138-1",
                    FBBNAM = "BUS138-A",
                    TBBNAM = "BUS138-1",
                    SWTTYP = 1,
                    BRKTYP = 3,
                    INTRAT = 40000,
                    VMAX = 145,
                    VRNGFC = 1.0,
                    CONTIM = 2.0,
                    KCB = 1.0,
                    KRCLOS = 1.0,
                    STATE = "CLOS"
                }
            };

            // Sample Flow Gates
            FlowGates = new List<FlowGateData>
            {
                new FlowGateData
                {
                    FLGTNA = "FGATE001",
                    PEXPL = 500,
                    PIMPL = 500,
                    QEXPL = 200,
                    QIMPL = 200,
                    ADJFLG = "YES",
                    RSFLAG = "Y",
                    SECFLG = "Y",
                    Circuits = new List<FlowGateCircuit>
                    {
                        new FlowGateCircuit { CKTNAM = "LINE138-1", SUMEND = "F", RSIGN = "N", MVAFRA = 1.0 }
                    }
                }
            };

            // Sample Control Areas
            ControlAreas = new List<ControlAreaData>
            {
                new ControlAreaData
                {
                    ENNAME = "INTERNAL",
                    EXARNO = 1,
                    EXTERN = "N",
                    OUSCAT = "CAT1",
                    QRESLM = 500,
                    DATFLG = "Y",
                    XNLOAD = "",
                    XNALPH = 0.0,
                    XNRROR = 0.0,
                    PARTID = "OWNER1"
                },
                new ControlAreaData
                {
                    ENNAME = "EXTERNAL1",
                    EXARNO = 2,
                    EXTERN = "Y",
                    OUSCAT = "CAT2",
                    QRESLM = 0,
                    DATFLG = "N",
                    XNLOAD = "SUB_EXT/LOAD",
                    XNALPH = 0.7,
                    XNRROR = 5.0,
                    PARTID = "OWNER2"
                }
            };

            // Sample Reserve Zones
            ReserveZones = new List<ReserveZoneData>
            {
                new ReserveZoneData
                {
                    RZONNM = "RZONE1",
                    RZONNO = 1,
                    ENNAME = "INTERNAL",
                    SPNRS1 = 200,
                    SPNRS2 = 100
                }
            };

            // Sample Relays
            Relays = new List<RelayData>
            {
                new FrequencyRelayData
                {
                    CBXNAM = "LOAD001",
                    UFTVAL = 59.3,
                    OFTVAL = 60.5,
                    Breakers = new List<string> { "CB138-1", "CB138-2" }
                },
                new MWRelayData
                {
                    CIRCNM = "LINE138-1",
                    CIREND = "FROM",
                    RPKTHD = 150,
                    Facilities = new List<FacilityData>
                    {
                        new FacilityData { Name = "GEN001", Type = "GU" },
                        new FacilityData { Name = "LINE138-1", Type = "LINE" }
                    }
                }
            };

            // Sample Contingencies
            Contingencies = new List<ContingencyData>
            {
                new ContingencyData
                {
                    CONTNM = "LINE138-1 OUT",
                    CGROUP = 1,
                    Equipment = new List<ContingencyEquipment>
                    {
                        new ContingencyEquipment { Name = "LINE138-1", Type = "LINE", BreakerStatus = "" }
                    },
                    COMMNT = "Single line outage"
                },
                new DSAContingencyData
                {
                    CONTNM = "BUS FAULT",
                    CACATG = "NORMAL",
                    CBBNAM = "BUS138-A",
                    FLTCLR = 0.083,
                    SwitchedEquipment = new List<SwitchedEquipment>
                    {
                        new SwitchedEquipment { Name = "LINE138-1", Type = "CIRC" }
                    }
                }
            };

            // OPF Data
            OPF = new OPFData
            {
                // SOAPPC
                PGENWT = 1.0,
                CGENWT = 1.0,
                VGENWT = 1.0,
                CVLTWT = 1.0,
                CAMPWT = 1.0,
                LSHDWT = 10.0,
                CMWIWT = 1.0,
                CMVIWT = 1.0,
                CSVRWT = 1.0,
                TVRPWT = 1.0,
                TRAPWT = 1.0,
                TVAPWT = 1.0,
                YPSOWT = 1.0,
                RMWMIN = 0,
                RMWMAX = 10000,
                RSMVAR = 0,
                RXMVAR = 10000,
                JTAP = 6,
                LOGNUM = 1,

                // SOAPPX
                PGENWS = 1.0,
                CGENWS = 1.0,
                VGENWS = 1.0,
                CVLTWS = 1.0,
                CAMPWS = 1.0,
                LSHDWS = 10.0,
                CMWIWS = 1.0,
                CMVIWS = 1.0,
                CSVRWS = 1.0,
                TVRPWS = 1.0,
                TRAPWS = 1.0,
                TVAPWS = 1.0,
                YPSOWS = 1.0,

                // Non-Separable Controls
                NonSeparableControls = new List<NonSeparableControl>
                {
                    new NonSeparableControl { ISETNO = 1, EQPNAM = "GEN001", IDTYPE = "VLTS" },
                    new NonSeparableControl { ISETNO = 1, EQPNAM = "BIG001", IDTYPE = "VLTS" }
                },

                // Internal Areas
                InternalAreas = new List<OPFInternalArea>
                {
                    new OPFInternalArea
                    {
                        UCNAME = "AREA1",
                        SEQNUM = 1,
                        PHIGHL = 500,
                        PLOWLI = 500,
                        QHIGHL = 200,
                        QLOWLI = 200,
                        BoundaryCircuits = new List<BoundaryCircuit>
                        {
                            new BoundaryCircuit { CKTNAM = "LINE138-1", UCARNO = 1, UCFLAG = "Y", FTFLAG = "F" }
                        }
                    }
                }
            };

            // HVDC Data
            HVDC = new HVDCData
            {
                Systems = new List<HVDCSystem>
                {
                    new HVDCSystem
                    {
                        DCNAME = "HVDC1",
                        CBLNMF = "LOAD_HVDC_F",
                        CBLNMT = "LOAD_HVDC_T",
                        CoefficientSets = new List<HVDCCoefficientSet>
                        {
                            new HVDCCoefficientSet
                            {
                                SETNO = 1,
                                FRA = 0.01, FRB = 1.0, FRC = 10,
                                FIA = 0.02, FIB = 1.5, FIC = 15,
                                TRA = 0.01, TRB = 1.0, TRC = 10,
                                TIA = 0.02, TIB = 1.5, TIC = 15
                            }
                        }
                    }
                }
            };

            // SVC Data
            SVC = new SVCData
            {
                Devices = new List<SVCDevice>
                {
                    new SVCDevice
                    {
                        CBGNAM = "SVC001",
                        BSVCMX = 200,
                        BSVCMN = -100,
                        BFC = 50,
                        BTSC = 25,
                        NTSC = 4,
                        SVCKV1 = 100,
                        SVCTV1 = 0.01,
                        SVCTV2 = 0.1,
                        SVCTV3 = 0.1,
                        VTHOLD = 2.0
                    }
                }
            };

            // Motor Data
            Motors = new MotorData
            {
                Motors = new List<MotorModel>
                {
                    new MotorModel
                    {
                        MOTNAM = "MOTOR_IND1",
                        TYPE = 1,
                        RATING = 5.0,
                        VNOM = 4.16,
                        XSUBT = 0.2,
                        RSUBT = 0.02,
                        X2 = 0.2,
                        R2 = 0.02,
                        X0 = 99999.0,
                        R0 = 0.0
                    },
                    new MotorModel
                    {
                        MOTNAM = "MOTOR_SYNC1",
                        TYPE = 2,
                        RATING = 10.0,
                        VNOM = 13.8,
                        XSUBT = 0.15,
                        RSUBT = 0.01,
                        XTRAN = 0.25,
                        RTRAN = 0.01,
                        X2 = 0.15,
                        R2 = 0.01,
                        X0 = 99999.0,
                        R0 = 0.0
                    }
                }
            };

            // State Estimator Data
            StateEstimator = new StateEstimatorData
            {
                SpringStart = new SeasonStart { Month = 3, Day = 21 },
                SummerStart = new SeasonStart { Month = 6, Day = 21 },
                FallStart = new SeasonStart { Month = 9, Day = 21 },
                WinterStart = new SeasonStart { Month = 12, Day = 12 }
            };

            // Remedial Action Data
            RemedialAction = new RemedialActionData
            {
                Schemes = new List<RemedialActionScheme>
                {
                    new RemedialActionScheme
                    {
                        RASNAM = "RAS001",
                        SUBNAM = "SUBSTATION1",
                        PNTNAM = "RAS_STATUS",
                        StartMonth = 1,
                        StartDay = 1,
                        EndMonth = 12,
                        EndDay = 31
                    }
                }
            };

            // Transfer Path Data
            TransferPaths = new TransferPathData
            {
                Paths = new List<TransferPath>
                {
                    new TransferPath
                    {
                        PANAME = "PATH001",
                        FRARNM = "INTERNAL",
                        TOARNM = "EXTERNAL1"
                    }
                }
            };

            // Model Type Data
            ModelTypes = new ModelTypeData
            {
                Types = new List<ModelType>
                {
                    new ModelType
                    {
                        MDLMNE = "GEN",
                        MDLNAM = "Generating Unit",
                        KEYNAM = "SOGEN",
                        KEYTYP = 0,
                        NPARLL = 5,
                        ParallelStructures = new List<string> { "SOGEN1", "SOGENX", "SOGAL1", "SOHRCV", "SOGTCD" }
                    },
                    new ModelType
                    {
                        MDLMNE = "LOAD",
                        MDLNAM = "Bus Injection Load",
                        KEYNAM = "SOLOAD",
                        KEYTYP = 0,
                        NPARLL = 3,
                        ParallelStructures = new List<string> { "SOLOAX", "SOCLDM", "SOAXLD" }
                    }
                }
            };
        }

        // ==================== Nested Classes ====================

        public class ApplicationsExecutiveData
        {
            // SOAXPA
            public string? AXSTAT { get; set; }
            public string? MSGSTA { get; set; }
            public int? RERATE { get; set; }
            public string? RESULT { get; set; }
            public int? SEDLAY { get; set; }
            public string? SESTAT { get; set; }
            public int? SEWAIT { get; set; }

            // SOCATB
            public List<CategoryData>? Categories { get; set; }

            // SOFUNC
            public List<FunctionData>? Functions { get; set; }

            // SOSMEL
            public List<StudyModeFunctionData>? StudyModeFunctions { get; set; }

            // SOXLST
            public List<RealTimeFunctionData>? RealTimeFunctions { get; set; }
        }

        public class CategoryData
        {
            public int? ECATNO { get; set; }
            public string? EXECUT { get; set; }
            public int? PRIOR { get; set; }
        }

        public class FunctionData
        {
            public int? FUNCNO { get; set; }
            public string? FNAME { get; set; }
            public string? PRGNAM { get; set; }
            public int? CATNUM { get; set; }
            public int? PRILST { get; set; }
            public int? BEFORE { get; set; }
            public int? AFTER { get; set; }
            public int? DEFDB { get; set; }
            public int? DEFMOD { get; set; }
            public string? DISABL { get; set; }
            public int? DTIME { get; set; }
            public string? DTSEXC { get; set; }
            public string? GRPFLG { get; set; }
            public string? IMPLM { get; set; }
            public string? MSGSUP { get; set; }
            public string? PFFUNC { get; set; }
            public string? RSTFLG { get; set; }
            public string? SECREQ { get; set; }
            public string? UCFUNC { get; set; }
        }

        public class StudyModeFunctionData
        {
            public int? EXECNO { get; set; }
            public int? SMFUNC { get; set; }
            public string? INHIB1 { get; set; }
            public string? INHIB2 { get; set; }
            public string? INHIB3 { get; set; }
            public string? INHIB4 { get; set; }
            public string? INHIB5 { get; set; }
        }

        public class RealTimeFunctionData
        {
            public int? EXECNO { get; set; }
            public int? SELIST { get; set; }
            public string? INHIB { get; set; }
        }

        public class BusBarData
        {
            // Basic Identification
            public string? CBBNAM { get; set; }
            public string? SUBNAM { get; set; }
            
            // Voltage Parameters
            public double? BSVNOM { get; set; }
            public double? BDFVOL { get; set; }
            public double? BSVMIN { get; set; }
            public double? BSVMAX { get; set; }
            public double? BTVMIN { get; set; }
            public double? BTVMAX { get; set; }
            
            // Bus Type
            public string? PSEUDO { get; set; }
            public string? CBNAME { get; set; }
            
            // Network Model
            public int? IPSARN { get; set; }
            
            // Measurements
            public double? VALPHA { get; set; }
            public double? VERROR { get; set; }
            public string? ELCODv { get; set; }
            
            // Performance Indices
            public int? BVWFAC { get; set; }
            public int? BVDWFC { get; set; }
            public double? DELTAV { get; set; }
            
            // Alarms and Monitoring
            public int? ALMCAT { get; set; }
            public string? PROTECT { get; set; }
            public string? SMCATE { get; set; }
            public string? SMSYST { get; set; }
            public string? SMRTFL { get; set; }
            
            // Categorization
            public string? CATTYP { get; set; }
            public string? ALTNAM { get; set; }
            
            // Source Update
            public string? SRCUPD { get; set; }
        }

        public class RegulatedBusBarData : BusBarData
        {
            // Additional Regulated Bus Bar Parameters
            public int? ISSPL { get; set; }
            public double? VRANGE { get; set; }
            public double? RBVER { get; set; }
        }

        public class GeneratorData
        {
            // Basic Identification
            public string? CGENUN { get; set; }
            public string? CBBNAM { get; set; }
            
            // Limits
            public int? HLIMH { get; set; }
            public int? HLIML { get; set; }
            public double? MVARAT { get; set; }
            
            // Distribution Factors
            public int? DISFAC { get; set; }
            public int? SEDSFC { get; set; }
            public int? RPWFAC { get; set; }
            public double? QFACTR { get; set; }
            
            // Control Flags
            public string? VOLTRG { get; set; }
            public string? OPFEQP { get; set; }
            public string? OPFMOD { get; set; }
            public string? RPSEQP { get; set; }
            public string? RPSMOD { get; set; }
            public int? IDEALY { get; set; }
            
            // Capability Curve Breakpoints (up to MXCCBP)
            public double? GMW1 { get; set; }
            public double? GMW2 { get; set; }
            public double? GMW3 { get; set; }
            public double? GMW4 { get; set; }
            public double? GMW5 { get; set; }
            public double? GMW6 { get; set; }
            public double? QMAX1 { get; set; }
            public double? QMAX2 { get; set; }
            public double? QMAX3 { get; set; }
            public double? QMAX4 { get; set; }
            public double? QMAX5 { get; set; }
            public double? QMAX6 { get; set; }
            public double? QMIN1 { get; set; }
            public double? QMIN2 { get; set; }
            public double? QMIN3 { get; set; }
            public double? QMIN4 { get; set; }
            public double? QMIN5 { get; set; }
            public double? QMIN6 { get; set; }
            
            // Sequence Impedances
            public double? X0 { get; set; }
            public double? X2 { get; set; }
            public double? XD { get; set; }
            public double? XDD { get; set; }
            public double? R0 { get; set; }
            public double? R2 { get; set; }
            public double? RD { get; set; }
            public double? RDD { get; set; }
            
            // DSA Model Data (from SOGEN1)
            public string? MODELD { get; set; }
            public double? INETIM { get; set; }
            public double? DMCOEF { get; set; }
            public double? DSYNCX { get; set; }
            public double? QSYNCX { get; set; }
            public double? DTRANX { get; set; }
            public double? QTRANX { get; set; }
            public double? DSUBTX { get; set; }
            public double? QSUBTX { get; set; }
            public double? TDTRAN { get; set; }
            public double? TQTRAN { get; set; }
            public double? AVRKE { get; set; }
            public double? AVRTE { get; set; }
            public double? EFDMAX { get; set; }
            public double? EFDMIN { get; set; }
            
            // Reserve Zone
            public string? RZONNM { get; set; }
            
            // Regulated Bus Bars
            public string? CBBNM1 { get; set; }
            public string? CBBNM2 { get; set; }
            
            // Load Flow Test Case Values
            public double? PG { get; set; }
            public double? QG { get; set; }
        }

        public class BIGData
        {
            // Basic Identification
            public string? CBGNAM { get; set; }
            public string? CBBNAM { get; set; }
            public string? BIGTYP { get; set; }
            
            // Limits
            public double? GPMAX { get; set; }
            public double? GPMIN { get; set; }
            public double? BGMAXR { get; set; }
            public double? BGMINR { get; set; }
            
            // Control Flags
            public string? VOLTRG { get; set; }
            public string? CBBNM1 { get; set; }
            public string? CBBNM2 { get; set; }
            
            // Distribution Factors
            public int? DISFAC { get; set; }
            public int? SECSFC { get; set; }
            public int? RPWFAC { get; set; }
            public double? QFACTR { get; set; }
            
            // Pump Unit Flag
            public string? PUMP { get; set; }
            
            // OPF Control
            public string? OPFEQP { get; set; }
            public string? OPFMOD { get; set; }
            public string? RPSEQP { get; set; }
            public string? RPSMOD { get; set; }
            
            // DSA Model Data
            public string? MODELD { get; set; }
            public double? INETIM { get; set; }
            public double? DSYNCX { get; set; }
            public double? QSYNCX { get; set; }
            public double? DTRANX { get; set; }
            public double? QTRANX { get; set; }
            public double? DSUBTX { get; set; }
            public double? QSUBTX { get; set; }
            
            // Measurements
            public double? PALPHA { get; set; }
            public double? PERROR { get; set; }
            public string? PSIGN { get; set; }
            public double? QALPHA { get; set; }
            public double? QERROR { get; set; }
            public string? QSIGN { get; set; }
            public double? BGPGPE { get; set; }
            public double? BGQGPE { get; set; }
            public string? MCONTIL { get; set; }
            public string? VCONTIL { get; set; }
            public string? VMGCTL { get; set; }
        }

        public class LoadData
        {
            public string? CBLNAM { get; set; }
            public string? CBBNAM { get; set; }
            public string? LDTYPE { get; set; }
            public string? CLTNAM { get; set; }
            public string? LDARNA { get; set; }
            public double? BLCOEF { get; set; }
            public double? PLPERR { get; set; }
            public double? PLQERR { get; set; }
            public string? ELCODp { get; set; }
            public string? ELCODQ { get; set; }
            public double? PALPHA { get; set; }
            public double? QALPHA { get; set; }
            public double? PERROR { get; set; }
            public double? QERROR { get; set; }
            public string? PSIGN { get; set; }
            public string? QSIGN { get; set; }
            public string? OPFEQP { get; set; }
            public string? OPFMOD { get; set; }
            public string? MOTNAM { get; set; }
            public int? LODTYP { get; set; }
            public string? EBRCN1 { get; set; }
            public string? EBRCN2 { get; set; }
        }

        public class CircuitData
        {
            public string? CFCTNA { get; set; }
            public string? BBNAMF { get; set; }
            public string? BBNAMT { get; set; }
            public double? RESIST { get; set; }
            public double? REACT { get; set; }
            public double? RES0 { get; set; }
            public double? REACT0 { get; set; }
            public double? LNCHRG { get; set; }
            public double? FMWL { get; set; }
            public double? TMWL { get; set; }
            public double? FMVARL { get; set; }
            public double? TMVARL { get; set; }
            public double? FCIRL1 { get; set; }
            public double? FCIRL2 { get; set; }
            public double? FCIRL3 { get; set; }
            public double? FCIRL4 { get; set; }
            public double? TCIRL1 { get; set; }
            public double? TCIRL2 { get; set; }
            public double? TCIRL3 { get; set; }
            public double? TCIRL4 { get; set; }
            public double? PDELTA { get; set; }
            public double? VANGLM { get; set; }
            public string? ELCOPF { get; set; }
            public string? ELCOPT { get; set; }
            public string? ELCOQF { get; set; }
            public string? ELCOQT { get; set; }
            public double? PALPHF { get; set; }
            public double? PALPHT { get; set; }
            public double? QALPHF { get; set; }
            public double? QALPHT { get; set; }
            public double? PERROF { get; set; }
            public double? PERROT { get; set; }
            public double? QERROF { get; set; }
            public double? QERROT { get; set; }
            public string? PSIGNF { get; set; }
            public string? PSIGNT { get; set; }
            public string? QSIGNF { get; set; }
            public string? QSIGNT { get; set; }
            public int? CFWFAC { get; set; }
            public int? PSSBNO { get; set; }
            public string? STLFLG { get; set; }
            public string? PROTEC { get; set; }
            public string? SMCATE { get; set; }
            public string? SMSYST { get; set; }
            public string? SMRTFL { get; set; }
            public string? FEBCN1 { get; set; }
            public string? FEBCN2 { get; set; }
            public string? TEBCN1 { get; set; }
            public string? TEBCN2 { get; set; }
            public string? LOADRV { get; set; }
            public string? LBLRV1 { get; set; }
            public string? LBLRV2 { get; set; }
        }

        public class TransformerData
        {
            public string? CFTRNA { get; set; }
            public string? BBNAMF { get; set; }
            public string? BBNAMT { get; set; }
            public string? TRTYPE { get; set; }
            public string? ICBUS { get; set; }
            public double? RESIST { get; set; }
            public double? REACT { get; set; }
            public double? FIXVR { get; set; }
            public double? FIXPH { get; set; }
            public double? LNCHRG { get; set; }
            public int? TAPMIN { get; set; }
            public int? TAPMAX { get; set; }
            public int? TAPINI { get; set; }
            public double? STPPVR { get; set; }
            public double? STPPPH { get; set; }
            public string? PCONDT { get; set; }
            public double? VRANGE { get; set; }
            public double? PRANGE { get; set; }
            public double? PSCH { get; set; }
            public string? TCULON { get; set; }
            public string? PSHION { get; set; }
            public string? CBBNAM { get; set; }
            public string? TR3FLG { get; set; }
            public string? VCOMLG { get; set; }
            public string? VREMLG { get; set; }
            public string? WINDCF { get; set; }
        }

        public class ShuntData
        {
            public string? CSRNAM { get; set; }
            public string? CBBNAM { get; set; }
            public double? SRSUS { get; set; }
            public double? QVALUE { get; set; }
            public double? QFACTR { get; set; }
            public double? XZERO { get; set; }
            public int? IDELAY { get; set; }
            public string? BREAK1 { get; set; }
        }

        public class SwitchData
        {
            public string? CBCFNA { get; set; }
            public string? SUBNAM { get; set; }
            public string? PNTNAM { get; set; }
            public string? FBBNAM { get; set; }
            public string? TBBNAM { get; set; }
            public int? SWTTYP { get; set; }
            public int? BRKTYP { get; set; }
            public double? INTRAT { get; set; }
            public double? VMAX { get; set; }
            public double? VRNGFC { get; set; }
            public double? CONTIM { get; set; }
            public double? KCB { get; set; }
            public double? KRCLOS { get; set; }
            public string? STATE { get; set; }
        }

        public class FlowGateData
        {
            public string? FLGTNA { get; set; }
            public double? PEXPL { get; set; }
            public double? PIMPL { get; set; }
            public double? QEXPL { get; set; }
            public double? QIMPL { get; set; }
            public string? ADJFLG { get; set; }
            public string? RSFLAG { get; set; }
            public string? SECFLG { get; set; }
            public List<FlowGateCircuit>? Circuits { get; set; }
        }

        public class FlowGateCircuit
        {
            public string? CKTNAM { get; set; }
            public string? SUMEND { get; set; }
            public string? RSIGN { get; set; }
            public double? MVAFRA { get; set; }
        }

        public class ControlAreaData
        {
            public string? ENNAME { get; set; }
            public int? EXARNO { get; set; }
            public string? EXTERN { get; set; }
            public string? OUSCAT { get; set; }
            public double? QRESLM { get; set; }
            public string? DATFLG { get; set; }
            public string? XNLOAD { get; set; }
            public double? XNALPH { get; set; }
            public double? XNRROR { get; set; }
            public string? PARTID { get; set; }
        }

        public class ReserveZoneData
        {
            public string? RZONNM { get; set; }
            public int? RZONNO { get; set; }
            public string? ENNAME { get; set; }
            public double? SPNRS1 { get; set; }
            public double? SPNRS2 { get; set; }
        }

        // Base Relay Class
        public abstract class RelayData { }

        public class FrequencyRelayData : RelayData
        {
            public string? CBXNAM { get; set; }
            public double? UFTVAL { get; set; }
            public double? OFTVAL { get; set; }
            public List<string>? Breakers { get; set; }
        }

        public class MWRelayData : RelayData
        {
            public string? CIRCNM { get; set; }
            public string? CIREND { get; set; }
            public double? RPKTHD { get; set; }
            public List<FacilityData>? Facilities { get; set; }
        }

        public class FacilityData
        {
            public string? Name { get; set; }
            public string? Type { get; set; }
        }

        // Contingency Classes
        public class ContingencyData
        {
            public string? CONTNM { get; set; }
            public int? CGROUP { get; set; }
            public List<ContingencyEquipment>? Equipment { get; set; }
            public string? COMMNT { get; set; }
        }

        public class ContingencyEquipment
        {
            public string? Name { get; set; }
            public string? Type { get; set; }
            public string? BreakerStatus { get; set; }
        }

        public class DSAContingencyData : ContingencyData
        {
            public string? CACATG { get; set; }
            public string? CBBNAM { get; set; }
            public double? FLTCLR { get; set; }
            public List<SwitchedEquipment>? SwitchedEquipment { get; set; }
        }

        public class SwitchedEquipment
        {
            public string? Name { get; set; }
            public string? Type { get; set; }
        }

        // OPF Classes
        public class OPFData
        {
            // SOAPPC Weighting Factors
            public double? PGENWT { get; set; }
            public double? CGENWT { get; set; }
            public double? VGENWT { get; set; }
            public double? CVLTWT { get; set; }
            public double? CAMPWT { get; set; }
            public double? LSHDWT { get; set; }
            public double? CMWIWT { get; set; }
            public double? CMVIWT { get; set; }
            public double? CSVRWT { get; set; }
            public double? TVRPWT { get; set; }
            public double? TRAPWT { get; set; }
            public double? TVAPWT { get; set; }
            public double? YPSOWT { get; set; }
            
            // Limits
            public double? RMWMIN { get; set; }
            public double? RMWMAX { get; set; }
            public double? RSMVAR { get; set; }
            public double? RXMVAR { get; set; }
            
            // Control Parameters
            public int? JTAP { get; set; }
            public int? LOGNUM { get; set; }
            
            // SOAPPX Control Sequencing
            public double? PGENWS { get; set; }
            public double? CGENWS { get; set; }
            public double? VGENWS { get; set; }
            public double? CVLTWS { get; set; }
            public double? CAMPWS { get; set; }
            public double? LSHDWS { get; set; }
            public double? CMWIWS { get; set; }
            public double? CMVIWS { get; set; }
            public double? CSVRWS { get; set; }
            public double? TVRPWS { get; set; }
            public double? TRAPWS { get; set; }
            public double? TVAPWS { get; set; }
            public double? YPSOWS { get; set; }
            
            // Non-Separable Controls
            public List<NonSeparableControl>? NonSeparableControls { get; set; }
            
            // Internal Areas
            public List<OPFInternalArea>? InternalAreas { get; set; }
        }

        public class NonSeparableControl
        {
            public int? ISETNO { get; set; }
            public string? EQPNAM { get; set; }
            public string? IDTYPE { get; set; }
        }

        public class OPFInternalArea
        {
            public string? UCNAME { get; set; }
            public int? SEQNUM { get; set; }
            public double? PHIGHL { get; set; }
            public double? PLOWLI { get; set; }
            public double? QHIGHL { get; set; }
            public double? QLOWLI { get; set; }
            public List<BoundaryCircuit>? BoundaryCircuits { get; set; }
        }

        public class BoundaryCircuit
        {
            public string? CKTNAM { get; set; }
            public int? UCARNO { get; set; }
            public string? UCFLAG { get; set; }
            public string? FTFLAG { get; set; }
        }

        // HVDC Classes
        public class HVDCData
        {
            public List<HVDCSystem>? Systems { get; set; }
        }

        public class HVDCSystem
        {
            public string? DCNAME { get; set; }
            public string? CBLNMF { get; set; }
            public string? CBLNMT { get; set; }
            public List<HVDCCoefficientSet>? CoefficientSets { get; set; }
        }

        public class HVDCCoefficientSet
        {
            public int? SETNO { get; set; }
            public double? FRA { get; set; }
            public double? FRB { get; set; }
            public double? FRC { get; set; }
            public double? FIA { get; set; }
            public double? FIB { get; set; }
            public double? FIC { get; set; }
            public double? TRA { get; set; }
            public double? TRB { get; set; }
            public double? TRC { get; set; }
            public double? TIA { get; set; }
            public double? TIB { get; set; }
            public double? TIC { get; set; }
        }

        // SVC Classes
        public class SVCData
        {
            public List<SVCDevice>? Devices { get; set; }
        }

        public class SVCDevice
        {
            public string? CBGNAM { get; set; }
            public double? BSVCMX { get; set; }
            public double? BSVCMN { get; set; }
            public double? BFC { get; set; }
            public double? BTSC { get; set; }
            public int? NTSC { get; set; }
            public double? SVCKV1 { get; set; }
            public double? SVCTV1 { get; set; }
            public double? SVCTV2 { get; set; }
            public double? SVCTV3 { get; set; }
            public double? VTHOLD { get; set; }
        }

        // Motor Classes
        public class MotorData
        {
            public List<MotorModel>? Motors { get; set; }
        }

        public class MotorModel
        {
            public string? MOTNAM { get; set; }
            public int? TYPE { get; set; }
            public double? RATING { get; set; }
            public double? VNOM { get; set; }
            public double? XSUBT { get; set; }
            public double? RSUBT { get; set; }
            public double? XTRAN { get; set; }
            public double? RTRAN { get; set; }
            public double? X2 { get; set; }
            public double? R2 { get; set; }
            public double? X0 { get; set; }
            public double? R0 { get; set; }
        }

        // State Estimator Classes
        public class StateEstimatorData
        {
            public SeasonStart? SpringStart { get; set; }
            public SeasonStart? SummerStart { get; set; }
            public SeasonStart? FallStart { get; set; }
            public SeasonStart? WinterStart { get; set; }
        }

        public class SeasonStart
        {
            public int? Month { get; set; }
            public int? Day { get; set; }
        }

        // Remedial Action Classes
        public class RemedialActionData
        {
            public List<RemedialActionScheme>? Schemes { get; set; }
        }

        public class RemedialActionScheme
        {
            public string? RASNAM { get; set; }
            public string? SUBNAM { get; set; }
            public string? PNTNAM { get; set; }
            public int? StartMonth { get; set; }
            public int? StartDay { get; set; }
            public int? EndMonth { get; set; }
            public int? EndDay { get; set; }
        }

        // Transfer Path Classes
        public class TransferPathData
        {
            public List<TransferPath>? Paths { get; set; }
        }

        public class TransferPath
        {
            public string? PANAME { get; set; }
            public string? FRARNM { get; set; }
            public string? TOARNM { get; set; }
        }

        // Model Type Classes
        public class ModelTypeData
        {
            public List<ModelType>? Types { get; set; }
        }

        public class ModelType
        {
            public string? MDLMNE { get; set; }
            public string? MDLNAM { get; set; }
            public string? KEYNAM { get; set; }
            public int? KEYTYP { get; set; }
            public int? NPARLL { get; set; }
            public List<string>? ParallelStructures { get; set; }
        } 
    }
}