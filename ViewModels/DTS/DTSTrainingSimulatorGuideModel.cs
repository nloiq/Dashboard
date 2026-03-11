using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dashboard.ViewModels.DTS
{
    public class DTSTrainingSimulatorGuideModel
    {
                public DTSSubsystemsData? DTSSubsystems { get; set; }

        // Generation Simulation Models
        public FossilFuelModelData? FossilFuelModel { get; set; }
        public BWRNuclearModelData? BWRNuclearModel { get; set; }
        public HydroModelData? HydroModel { get; set; }
        public CombustionTurbineModelData? CombustionTurbineModel { get; set; }
        public CombinedCycleModelData? CombinedCycleModel { get; set; }
        public SimplifiedModelData? SimplifiedModel { get; set; }
        public WindPowerModelData? WindPowerModel { get; set; }

        // Relay Models
        public List<ReclosureScheduleItem>? ReclosureSchedules { get; set; }
        public List<CapacitorAutoSwitchItem>? CapacitorAutoSwitches { get; set; }
        public List<BusCouplerFlowItem>? BusCouplerFlows { get; set; }
        public List<VoltageRelayItem>? VoltageRelays { get; set; }
        public List<FrequencyRelayItem>? FrequencyRelays { get; set; }
        public List<OutOfStepRelayItem>? OutOfStepRelays { get; set; }
        public List<OvercurrentRelayItem>? OvercurrentRelays { get; set; }
        public List<SynchronismCheckRelayItem>? SynchronismCheckRelays { get; set; }

        // Generator Data Structures
        public List<GeneratorGeneralParamsItem>? GeneratorGeneralParams { get; set; }
        public List<FossilFueledGeneratorItem>? FossilFueledGenerators { get; set; }
        public List<FossilFueledBoilerModelItem>? FossilFueledBoilerModels { get; set; }
        public List<CombustionTurbineGeneratorItem>? CombustionTurbineGenerators { get; set; }
        public List<HydroGeneratorItem>? HydroGenerators { get; set; }
        public List<BWRNuclearGeneratorItem>? BWRNuclearGenerators { get; set; }
        public List<SimplifiedGeneratorItem>? SimplifiedGenerators { get; set; }
        public List<WindPowerGeneratorItem>? WindPowerGenerators { get; set; }
        public List<GeneratorBoilerItem>? GeneratorBoilers { get; set; }

        // BIG Point Data Structures
        public List<BIGGeneralParamsItem>? BIGGeneralParams { get; set; }
        public List<FossilFueledBIGItem>? FossilFueledBIGs { get; set; }
        public List<FossilFueledBIGBoilerModelItem>? FossilFueledBIGBoilerModels { get; set; }
        public List<CombustionTurbineBIGItem>? CombustionTurbineBIGs { get; set; }
        public List<HydroBIGItem>? HydroBIGs { get; set; }
        public List<BWRNuclearBIGItem>? BWRNuclearBIGs { get; set; }
        public List<SimplifiedBIGItem>? SimplifiedBIGs { get; set; }
        public List<WindPowerBIGItem>? WindPowerBIGs { get; set; }
        public List<CombinedCycleSteamBIGItem>? CombinedCycleSteamBIGs { get; set; }

        // Load & Schedule Data
        public List<LoadPatternCurveItem>? LoadPatternCurves { get; set; }
        public List<NonconformingLoadItem>? NonconformingLoads { get; set; }
        public List<DynamicLoadProfileItem>? DynamicLoadProfiles { get; set; }
        public List<NonconformingLoadDTSItem>? NonconformingLoadDTS { get; set; }
        public List<DynamicScheduleItem>? DynamicSchedules { get; set; }
        public List<PseudoTieLineItem>? PseudoTieLines { get; set; }

        // Simulation Control
        public DynamicSimulationParamsInfo? DynamicSimulationParams { get; set; }
        public List<ExternalAreaAGCItem>? ExternalAreaAGC { get; set; }
        public List<TapPositionTimeDelayItem>? TapPositionTimeDelays { get; set; }
        public List<PlantAuxiliaryLoadItem>? PlantAuxiliaryLoads { get; set; }
        public List<SimulatorExecutiveFunctionItem>? SimulatorExecutiveFunctions { get; set; }

        // Event & Snapshot Data
        public List<EventDescriptionItem>? EventDescriptions { get; set; }
        public List<ScenarioSaveCaseItem>? ScenarioSaveCases { get; set; }
        public List<SnapshotSaveCaseItem>? SnapshotSaveCases { get; set; }
        public List<DynamicLoadFlowSnapshotItem>? DynamicLoadFlowSnapshots { get; set; }
        public List<DynamicGenFreqSnapshotItem>? DynamicGenFreqSnapshots { get; set; }
        public List<SupervisoryControlSnapshotItem>? SupervisoryControlSnapshots { get; set; }
        public List<ScenarioProcessorSnapshotItem>? ScenarioProcessorSnapshots { get; set; }
        public List<SystemStatusProcessorSnapshotItem>? SystemStatusProcessorSnapshots { get; set; }
        public List<DLFtoDTSTransferItem>? DLFtoDTSTransfers { get; set; }

        // Additional Simulation Data
        public List<AccumulatorSimulationItem>? AccumulatorSimulations { get; set; }
        public List<SDBRDataItem>? SDBRDataList { get; set; }  // Renamed from SDBRData
        public List<SupervisoryControlPointItem>? SupervisoryControlPoints { get; set; }

        public void OnGet()
        {
            // Initialize DTS Subsystems
            DTSSubsystems = new DTSSubsystemsData
            {
                SDBR = "Database Retrieval - transfers dynamic data between EMS and DTS databases",
                SEFG = "Scenario Event File Generation - stores instructor-defined events",
                SEXI = "External Area Interchange Scheduling - models transactions with external areas",
                SGEN = "Database Generation - error checking and source data linkage",
                SICR = "Instructor's Command Receiver - processes plant operator actions",
                SINI = "Dynamic Simulation Initialization - prepares data for simulation",
                SPSS = "Power System Simulator - calculates power system solution"
            };

            // Initialize Fossil Fuel Model Data
            FossilFuelModel = new FossilFuelModelData
            {
                BoilerTypes = new List<BoilerTypeInfo>
                {
                    new BoilerTypeInfo { Name = "SUPOT", Description = "Supercritical once-through", C01 = 0.067, C04 = 0.095, C05 = 0.0 },
                    new BoilerTypeInfo { Name = "SUBOT", Description = "Subcritical once-through", C01 = 0.067, C04 = 0.01, C05 = 0.0 },
                    new BoilerTypeInfo { Name = "OFDRUM", Description = "Oil-fired drum", C01 = 0.38, C04 = 0.0094, C05 = 0.0 },
                    new BoilerTypeInfo { Name = "CFDRUM", Description = "Coal-fired drum", C01 = 0.38, C04 = 0.0094, C05 = 0.0 },
                    new BoilerTypeInfo { Name = "NRDRUM", Description = "Nonreheat drum", C01 = 0.13, C04 = 0.1, C05 = 0.1 },
                    new BoilerTypeInfo { Name = "UNFIRE", Description = "Unfired combined cycle", C01 = 0.0, C04 = 0.0, C05 = 0.0 }
                }
            };

            // Initialize BWR Nuclear Model Data
            BWRNuclearModel = new BWRNuclearModelData
            {
                BWR34Data = new BWRTypeInfo
                {
                    CYB03 = 7.41, CYB04 = 0.27, CYB07 = 0.333, CYB08 = 9.0, CYB09 = 3.0, CYB12 = 0.32
                },
                BWR34FullData = new BWRTypeInfo
                {
                    CYB03 = 10.9, CYB04 = 0.386, CYB07 = 0.222, CYB08 = 9.0, CYB09 = 3.0, CYB12 = 0.32
                },
                BWR56Data = new BWRTypeInfo
                {
                    CYB03 = 4.56, CYB04 = 0.514, CYB07 = 0.167, CYB08 = 3.0, CYB09 = 2.0, CYB12 = 0.5
                }
            };

            // Initialize Hydro Model Data
            HydroModel = new HydroModelData
            {
                CYP02 = 0.125,
                CYP04 = 8.0,
                CYP08 = 1.0,
                CYP03 = 1.0,
                CYP05 = 43.33,
                CYP06 = 200.0,
                CYP07 = 20.0
            };

            // Initialize Combustion Turbine Model Data
            CombustionTurbineModel = new CombustionTurbineModelData
            {
                CDBYT = 1.0,
                CDELAY = 1.0,
                DPA = 0.0,
                DPF = 2.0,
                DPV = 1.0,
                TCOEF = 0.23,
                TRATE = 29.5
            };

            // Initialize Combined Cycle Model Data
            CombinedCycleModel = new CombinedCycleModelData
            {
                EC = 0.9,
                ET = 0.9,
                EGM = 0.9,
                KO = 0.176,
                PRO = 6.5,
                HTCOEF = 1.0,
                MC = 5.0,
                KP = 0.01,
                KPR = 15.0,
                KD = 1.0,
                RSTEAM = 1.0,
                TF = 2000.0
            };

            // Initialize Simplified Model Data
            SimplifiedModel = new SimplifiedModelData
            {
                TTURBI = 2.0
            };

            // Initialize Wind Power Model Data
            WindPowerModel = new WindPowerModelData
            {
                CP = 0.35,
                RADIUS = 30.0,
                NWGENU = 1,
                CTLTYP = "PF",
                PFMIN = -0.95,
                PFMAX = 0.95,
                GNTYPE = "IG",
                SK = 0.1,
                PK = 1.5
            };

            // Initialize Reclosure Schedules
            ReclosureSchedules = new List<ReclosureScheduleItem>
            {
                new ReclosureScheduleItem
                {
                    RCNAME = "RCL1",
                    T1 = 0,
                    T2 = 15,
                    T3 = 30,
                    T4 = 0
                },
                new ReclosureScheduleItem
                {
                    RCNAME = "RCL2",
                    T1 = 0,
                    T2 = 30,
                    T3 = 0,
                    T4 = 0
                }
            };

            // Initialize Capacitor Auto-Switches
            CapacitorAutoSwitches = new List<CapacitorAutoSwitchItem>
            {
                new CapacitorAutoSwitchItem
                {
                    CBBNAM = "BUS138",
                    CAPCON = "CAP1 C",
                    BRKNAM = "SUBSTATION/CB138-1",
                    RBUSNM = "RBUS138",
                    HIPUVL = 1.2,
                    LOPUVL = 0.8,
                    TDCLOS = 60,
                    TDOPEN = 180,
                    LKOPEN = 300
                }
            };

            // Initialize Voltage Relays
            VoltageRelays = new List<VoltageRelayItem>
            {
                new VoltageRelayItem
                {
                    CBBNAM = "BUS138",
                    VOLTRY = "V1 U",
                    RYTYPI = "UV",
                    VPUVAL = 0.85,
                    DLYTIM = 60,
                    Breakers = new List<string> { "SUBSTATION/CB138-1" }
                },
                new VoltageRelayItem
                {
                    CBBNAM = "BUS138",
                    VOLTRY = "V2 O",
                    RYTYPI = "OV",
                    VPUVAL = 1.15,
                    DLYTIM = 60,
                    Breakers = new List<string> { "SUBSTATION/CB138-2" }
                }
            };

            // Initialize Frequency Relays
            FrequencyRelays = new List<FrequencyRelayItem>
            {
                new FrequencyRelayItem
                {
                    CBXNAM = "LOAD001",
                    FREQRY = "F1 F",
                    UFTVAL = 59.3,
                    OFTVAL = 60.5,
                    LOADRF = 0.3,
                    LRPVAL = 59.8,
                    LRPTIM = 30,
                    FRSWNM = "SUBSTATION/FR1",
                    AUTSLV = "N",
                    Breakers = new List<string> { "SUBSTATION/CB138-1" }
                }
            };

            // Initialize Out-of-Step Relays
            OutOfStepRelays = new List<OutOfStepRelayItem>
            {
                new OutOfStepRelayItem
                {
                    CIRCNM = "LINE138",
                    OFSRY = "OS1 W",
                    ANGLE = 30.0,
                    DELTIM = 0,
                    Breakers = new List<string> { "SUBSTATION/CB138-1" }
                }
            };

            // Initialize Overcurrent Relays
            OvercurrentRelays = new List<OvercurrentRelayItem>
            {
                new OvercurrentRelayItem
                {
                    CIRCNM = "LINE138",
                    OCURRY = "OC1 A",
                    RYTPI = "OVCR",
                    CIREND = "FROM",
                    RPKAMP = 20.0,
                    INSTAM = 160.0,
                    TRPAMP = 80.0,
                    TRPTIM = 60.0,
                    DELTIM = 0,
                    DIRECT = "NONE",
                    ANGLE = "Y",
                    Breakers = new List<BreakerWithReclosureInfo>
                    {
                        new BreakerWithReclosureInfo { Name = "SUBSTATION/CB138-1", Schedule = "RCL1" }
                    }
                }
            };

            // Initialize Synchronism Check Relays
            SynchronismCheckRelays = new List<SynchronismCheckRelayItem>
            {
                new SynchronismCheckRelayItem
                {
                    CBBNM1 = "BUS138",
                    CBBNM2 = "BUS345",
                    SYNCRY = "SY1 S",
                    BKNAME = "SUBSTATION/CB138-345",
                    FRQDEV = 0.01,
                    VANGLS = 25.0,
                    VMGDIF = 0.17,
                    VMGMAX = 1.1,
                    VMGMIN = 0.87
                }
            };

            // Initialize Generator General DTS Parameters
            GeneratorGeneralParams = new List<GeneratorGeneralParamsItem>
            {
                new GeneratorGeneralParamsItem
                {
                    CGENUN = "GEN001",
                    FUELNA = "FOSSFL",
                    SUBNAM = "SUPOT",
                    GUMWR = 500.0,
                    HGU = 4.0,
                    GUMNFQ = 58.0,
                    GUMXFQ = 63.0,
                    GUCMVA = 0.0,
                    MNLDYS = 50.0,
                    DACUOL = 500.0,
                    DACLOL = 0.0,
                    DACURL = 0.1,
                    DACLRL = -0.1,
                    GMXRMU = 10.0,
                    GMXRMD = 10.0,
                    GSTRAM = 10.0,
                    KMANUL = 0.2,
                    PULMW1 = 0.2,
                    PULMW2 = 0.4,
                    PULMW3 = 0.6,
                    PULMW4 = 0.8,
                    PULMW5 = 1.0,
                    PULMW6 = 1.2,
                    PULMW7 = 1.4
                },
                new GeneratorGeneralParamsItem
                {
                    CGENUN = "GEN002",
                    FUELNA = "HYDRO",
                    SUBNAM = "",
                    GUMWR = 200.0,
                    HGU = 3.0,
                    GUMNFQ = 58.0,
                    GUMXFQ = 63.0,
                    DACUOL = 200.0,
                    GMXRMU = 20.0,
                    GMXRMD = 20.0,
                    GSTRAM = 20.0
                }
            };

            // Initialize Fossil-Fueled Generators
            FossilFueledGenerators = new List<FossilFueledGeneratorItem>
            {
                new FossilFueledGeneratorItem
                {
                    CGENUN = "GEN001",
                    C01 = 0.067,
                    C03 = 1.0,
                    C04 = 0.095,
                    C05 = 0.0,
                    PDSTRT = 1.06,
                    PTSTRT = 1.0
                }
            };

            // Initialize Fossil-Fueled Boiler Models
            FossilFueledBoilerModels = new List<FossilFueledBoilerModelItem>
            {
                new FossilFueledBoilerModelItem
                {
                    GGMNAM = "SUPOT",
                    C1 = 6.594,
                    C2 = 3.877,
                    CYS01 = 500.0,
                    CYF03 = 6.0,
                    CYS03 = 0.0,
                    CYS08 = 45.0,
                    CYS12 = 8.0,
                    F = 0.28,
                    K = 0.0,
                    K1 = 0.988,
                    K2 = 0.0214,
                    KP = 1.76,
                    KI = 0.115,
                    KD = 44.0,
                    M = 20.0,
                    MWBYX = 1.0,
                    PEBDB = 0.006,
                    PEBYXX = 1.0,
                    TF = 0.0,
                    EP = 1.0
                }
            };

            // Initialize Combustion Turbine Generators
            CombustionTurbineGenerators = new List<CombustionTurbineGeneratorItem>
            {
                new CombustionTurbineGeneratorItem
                {
                    CGENUN = "GEN003",
                    HCYCLE = "SINGLE",
                    CDBYT = 1.0,
                    CDELAY = 1.0,
                    DPA = 0.0,
                    DPF = 2.0,
                    DPV = 1.0,
                    FBP = 0.0,
                    VBP = 0.85,
                    TCOEF = 0.23,
                    TRATE = 29.5,
                    EC = 0.9,
                    ET = 0.9,
                    EGM = 0.9,
                    KGS = 0.2,
                    KO = 0.176,
                    PRO = 6.5,
                    HTCOEF = 1.0,
                    MC = 5.0,
                    KP_COMB = 0.01,
                    KPR = 15.0,
                    KD = 1.0,
                    RSTEAM = 1.0,
                    TF = 2000.0
                }
            };

            // Initialize Hydro Generators
            HydroGenerators = new List<HydroGeneratorItem>
            {
                new HydroGeneratorItem
                {
                    CGENUN = "GEN004",
                    CYP02 = 0.125,
                    CYP03 = 1.0,
                    CYP04 = 8.0,
                    CYP05 = 43.33,
                    CYP06 = 200.0,
                    CYP07 = 20.0,
                    CYP08 = 1.0
                }
            };

            // Initialize BWR Nuclear Generators
            BWRNuclearGenerators = new List<BWRNuclearGeneratorItem>
            {
                new BWRNuclearGeneratorItem
                {
                    CGENUN = "GEN005",
                    CYB02 = 0.0,
                    CYB03 = 7.41,
                    CYB04 = 0.27,
                    CYB05 = 1.0,
                    CYB06 = 0.1,
                    CYB07 = 0.333,
                    CYB08 = 9.0,
                    CYB09 = 3.0,
                    CYB10 = 0.3,
                    CYB11 = 3.0,
                    CYB12 = 0.32,
                    RCFLLM = 0.56,
                    RCFULM = 1.13,
                    RFAUX = new List<double> { 0.0204, 0.98, 0.9317, 48.54, 0.0304, 0.8875, 1.0, 0.55 }
                }
            };

            // Initialize Simplified Generators
            SimplifiedGenerators = new List<SimplifiedGeneratorItem>
            {
                new SimplifiedGeneratorItem
                {
                    CGENUN = "GEN006",
                    PMWMAX = 100.0,
                    TTURBI = 2.0
                }
            };

            // Initialize Wind Power Generators
            WindPowerGenerators = new List<WindPowerGeneratorItem>
            {
                new WindPowerGeneratorItem
                {
                    CGENUN = "GEN007",
                    GNTYPE = "IG",
                    RADIUS = 30.0,
                    CP = 0.35,
                    NWGENU = 1,
                    CTLTYP = "PF",
                    PFMIN = -0.95,
                    PFMAX = 0.95,
                    SK = 0.1,
                    PK = 1.5,
                    R1 = 0.01,
                    X1 = 0.1,
                    XM = 4.0,
                    R2 = 0.01,
                    X2 = 0.1,
                    COEF0 = 0.0,
                    COEF1 = 0.5,
                    COEF2 = 0.0,
                    COEF3 = 0.0,
                    COEF4 = 0.0
                }
            };

            // Initialize Generator Boilers
            GeneratorBoilers = new List<GeneratorBoilerItem>
            {
                new GeneratorBoilerItem
                {
                    CGENUN = "GEN001",
                    BOILNM = "BOILER1",
                    BOIFAC = 0.6,
                    UPTIME = 60.0,
                    DNTIME = 60.0
                },
                new GeneratorBoilerItem
                {
                    CGENUN = "GEN001",
                    BOILNM = "BOILER2",
                    BOIFAC = 0.4,
                    UPTIME = 60.0,
                    DNTIME = 60.0
                }
            };

            // Initialize BIG General DTS Parameters
            BIGGeneralParams = new List<BIGGeneralParamsItem>
            {
                new BIGGeneralParamsItem
                {
                    CBGNAM = "BIG001",
                    FUELNA = "FOSSFL",
                    SUBNAM = "SUPOT",
                    BGMWR = 200.0,
                    BIGH = 3.0,
                    BMXCLM = 200.0,
                    BMNCLM = 0.0,
                    BGMFNQ = 58.0,
                    BGMFXQ = 63.0,
                    BGCMVA = 0.0,
                    DACUOL = 200.0,
                    DACLOL = 0.0,
                    DACURL = 0.1,
                    DACLRL = -0.1,
                    BMXRMU = 10.0,
                    BMXRMD = 10.0,
                    BSTRAM = 10.0,
                    MNLDYS = 20.0,
                    EHLIM = 180.0,
                    ELLIM = 20.0,
                    KACE = 0.5,
                    KUCE = 0.05,
                    HRATEL = 0.2,
                    LRATEL = -2.0,
                    REG = 0.05,
                    TPG = 4.0,
                    FCOST = 2.5,
                    COSTA = 100.0,
                    PENALT = 1.0,
                    HeatRatePoints = new List<HeatRatePointInfo>
                    {
                        new HeatRatePointInfo { MW = 50.0, HeatRate = 10.0 },
                        new HeatRatePointInfo { MW = 100.0, HeatRate = 9.5 },
                        new HeatRatePointInfo { MW = 150.0, HeatRate = 9.2 },
                        new HeatRatePointInfo { MW = 200.0, HeatRate = 9.0 }
                    }
                }
            };

            // Initialize Fossil-Fueled BIGs
            FossilFueledBIGs = new List<FossilFueledBIGItem>
            {
                new FossilFueledBIGItem
                {
                    CBGNAM = "BIG001",
                    C01 = 0.067,
                    C03 = 1.0,
                    C04 = 0.095,
                    C05 = 0.0,
                    PDSTRT = 1.0,
                    PTSTRT = 1.0
                }
            };

            // Initialize Fossil-Fueled BIG Boiler Models
            FossilFueledBIGBoilerModels = new List<FossilFueledBIGBoilerModelItem>
            {
                new FossilFueledBIGBoilerModelItem
                {
                    BGMNAM = "SUPOT",
                    C1 = 6.594,
                    C2 = 3.877,
                    CYS01 = 200.0,
                    CYF03 = 6.0,
                    CYS03 = 0.0,
                    CYS08 = 45.0,
                    CYS12 = 8.0,
                    F = 0.28,
                    K = 0.0,
                    K1 = 0.988,
                    K2 = 0.0214,
                    KP = 1.76,
                    KI = 0.115,
                    KD = 44.0,
                    M = 20.0,
                    MWBYX = 1.0,
                    PEBDB = 0.006,
                    PEBYXX = 1.0,
                    TF = 0.0,
                    EP = 1.0,
                    MWPTH = 0.0
                }
            };

            // Initialize Combustion Turbine BIGs
            CombustionTurbineBIGs = new List<CombustionTurbineBIGItem>
            {
                new CombustionTurbineBIGItem
                {
                    CBGNAM = "BIG002",
                    HCYCLE = "SINGLE",
                    CDBYT = 1.0,
                    CDELAY = 1.0,
                    DPA = 0.0,
                    DPF = 2.0,
                    DPV = 1.0,
                    FBP = 0.0,
                    CFFBNM = "",
                    EC = 0.9,
                    ET = 0.9,
                    EGM = 0.9,
                    KGS = 0.2,
                    KO = 0.176,
                    PRO = 6.5,
                    HTCOEF = 1.0,
                    MC = 5.0,
                    KP_COMB = 0.01,
                    KPR = 15.0,
                    KD = 1.0,
                    RSTEAM = 1.0,
                    TF = 2000.0
                }
            };

            // Initialize Hydro BIGs
            HydroBIGs = new List<HydroBIGItem>
            {
                new HydroBIGItem
                {
                    CBGNAM = "BIG003",
                    CYP02 = 0.125,
                    CYP03 = 1.0,
                    CYP04 = 8.0,
                    CYP05 = 43.33,
                    CYP06 = 150.0,
                    CYP07 = 15.0,
                    CYP08 = 1.0
                }
            };

            // Initialize BWR Nuclear BIGs
            BWRNuclearBIGs = new List<BWRNuclearBIGItem>
            {
                new BWRNuclearBIGItem
                {
                    CBGNAM = "BIG004",
                    CYB02 = 0.0,
                    CYB03 = 7.41,
                    CYB04 = 0.27,
                    CYB05 = 1.0,
                    CYB06 = 0.1,
                    CYB07 = 0.333,
                    CYB08 = 9.0,
                    CYB09 = 3.0,
                    CYB10 = 0.3,
                    CYB11 = 3.0,
                    CYB12 = 0.32,
                    RCFLLM = 0.56,
                    RCFULM = 1.13,
                    RFAUX = new List<double> { 0.0204, 0.98, 0.9317, 48.54, 0.0304, 0.8875, 1.0, 0.55 }
                }
            };

            // Initialize Simplified BIGs
            SimplifiedBIGs = new List<SimplifiedBIGItem>
            {
                new SimplifiedBIGItem
                {
                    CBGNAM = "BIG005",
                    PMWMAX = 50.0,
                    TTURBI = 2.0
                }
            };

            // Initialize Wind Power BIGs
            WindPowerBIGs = new List<WindPowerBIGItem>
            {
                new WindPowerBIGItem
                {
                    CBGNAM = "BIG006",
                    GNTYPE = "IG",
                    RADIUS = 25.0,
                    CP = 0.35,
                    NWGENU = 5,
                    CTLTYP = "PF",
                    PFMIN = -0.95,
                    PFMAX = 0.95,
                    SK = 0.1,
                    PK = 1.5,
                    R1 = 0.01,
                    X1 = 0.1,
                    XM = 4.0,
                    R2 = 0.01,
                    X2 = 0.1
                }
            };

            // Initialize Combined Cycle Steam BIGs
            CombinedCycleSteamBIGs = new List<CombinedCycleSteamBIGItem>
            {
                new CombinedCycleSteamBIGItem
                {
                    CBGNAM = "BIG007",
                    CurvePoints = new List<SteamCurvePointInfo>
                    {
                        new SteamCurvePointInfo { GasMW = 0, SteamMW = 0 },
                        new SteamCurvePointInfo { GasMW = 50, SteamMW = 10 },
                        new SteamCurvePointInfo { GasMW = 100, SteamMW = 25 },
                        new SteamCurvePointInfo { GasMW = 150, SteamMW = 40 }
                    }
                }
            };

            // Initialize Load Pattern Curves
            LoadPatternCurves = new List<LoadPatternCurveItem>
            {
                new LoadPatternCurveItem
                {
                    LPCVNM = "WEEKDAY",
                    HourlyFactors = new double[24]
                    {
                        0.7, 0.65, 0.6, 0.58, 0.55, 0.6,
                        0.7, 0.8, 0.85, 0.9, 0.92, 0.95,
                        0.98, 1.0, 0.98, 0.96, 0.95, 0.94,
                        0.93, 0.92, 0.9, 0.85, 0.8, 0.75
                    }
                },
                new LoadPatternCurveItem
                {
                    LPCVNM = "WEEKEND",
                    HourlyFactors = new double[24]
                    {
                        0.65, 0.6, 0.55, 0.5, 0.48, 0.5,
                        0.6, 0.7, 0.75, 0.8, 0.82, 0.85,
                        0.88, 0.9, 0.9, 0.88, 0.86, 0.84,
                        0.82, 0.8, 0.78, 0.75, 0.7, 0.65
                    }
                }
            };

            // Initialize Nonconforming Loads
            NonconformingLoads = new List<NonconformingLoadItem>
            {
                new NonconformingLoadItem
                {
                    CBLNAM = "LOAD001",
                    DAY = 1,
                    HourlyMW = new double[24],
                    HourlyMVAR = new double[24]
                }
            };

            // Initialize Dynamic Load Profiles
            DynamicLoadProfiles = new List<DynamicLoadProfileItem>
            {
                new DynamicLoadProfileItem
                {
                    DYLPNM = "PROF1",
                    MinuteValues = new double[60]
                }
            };

            // Initialize Nonconforming Load DTS Info
            NonconformingLoadDTS = new List<NonconformingLoadDTSItem>
            {
                new NonconformingLoadDTSItem
                {
                    CBLNAM = "LOAD001",
                    NAMPL1 = 2.0,
                    NAMPL2 = 1.0,
                    MEAN1 = 0.0,
                    MEAN2 = 0.0,
                    STDEV1 = 1.0,
                    STDEV2 = 1.0,
                    NSEED1 = 12345,
                    NSEED2 = 12346
                }
            };

            // Initialize Dynamic Schedules
            DynamicSchedules = new List<DynamicScheduleItem>
            {
                new DynamicScheduleItem
                {
                    DYNNAM = "DYN001",
                    EQPTYP = "GEN",
                    EQPID = "GEN001",
                    ACOEF = 10.0,
                    BCOEF = 0.05,
                    RARNAM = ""
                }
            };

            // Initialize Pseudo Tie Lines
            PseudoTieLines = new List<PseudoTieLineItem>
            {
                new PseudoTieLineItem
                {
                    PTLSUB = "PSEUDO",
                    PTLPNT = "TIE_GROUP1",
                    CFCTNA = "TIE001",
                    FROMTO = "F",
                    TYPE = "P"
                },
                new PseudoTieLineItem
                {
                    PTLSUB = "PSEUDO",
                    PTLPNT = "TIE_GROUP1",
                    CFCTNA = "TIE002",
                    FROMTO = "F",
                    TYPE = "P"
                },
                new PseudoTieLineItem
                {
                    PTLSUB = "PSEUDO",
                    PTLPNT = "TIE_GROUP1_Q",
                    CFCTNA = "TIE001",
                    FROMTO = "F",
                    TYPE = "Q"
                }
            };

            // Initialize Dynamic Simulation Parameters
            DynamicSimulationParams = new DynamicSimulationParamsInfo
            {
                HL = 1000.0,
                LOADHL = 5000.0,
                CTTEMP = 70.0,
                DFRQMN = 0.05,
                DVMIN = 0.05,
                MNFREQ = 56.0,
                MXFREQ = 64.0,
                MU = 0.0,
                SIGMA = 1.0,
                PNOISE = 0.05,
                NSEED = 7,
                PACCTR = 0.1,
                TLCALC = "Y",
                TLFLIT = 0.5
            };

            // Initialize External Area AGC
            ExternalAreaAGC = new List<ExternalAreaAGCItem>
            {
                new ExternalAreaAGCItem
                {
                    ENNAME = "EXTERNAL1",
                    BBNAME = "BUS345",
                    XNFQSH = 60.0,
                    FQBIAS = 50.0,
                    GACE = 1.0,
                    TCACE = 4.0,
                    MXFQDV = 0.5,
                    MNTIME = 120.0
                }
            };

            // Initialize Tap Position Time Delays
            TapPositionTimeDelays = new List<TapPositionTimeDelayItem>
            {
                new TapPositionTimeDelayItem
                {
                    CFTRNA = "XFMR138",
                    TIMDLY = 5.0,
                    SUBDLY = 5.0,
                    AMSWCH = "SUBSTATION/AUTO_SW"
                }
            };

            // Initialize Plant Auxiliary Loads
            PlantAuxiliaryLoads = new List<PlantAuxiliaryLoadItem>
            {
                new PlantAuxiliaryLoadItem
                {
                    CGENUN = "GEN001",
                    PLTSUB = "PLANT_A",
                    PLTPNT = "AUX_LOAD"
                }
            };

            // Initialize Simulator Executive Functions
            SimulatorExecutiveFunctions = new List<SimulatorExecutiveFunctionItem>
            {
                new SimulatorExecutiveFunctionItem
                {
                    FUNAME = "SIM_START",
                    CATNUM = 0,
                    PRIORI = 1,
                    PGNAME = "SIMXEC",
                    DDBNUM = 1,
                    DMODE = 1,
                    DPARM3 = 0,
                    DSCTIM = 0,
                    EXLNM1 = "SIML",
                    EXLNM2 = "",
                    ORDER1 = 10,
                    ORDER2 = 0,
                    BEFORE = 0,
                    AFTER = 0,
                    IMPLEM = "IMPL",
                    PSECON = "N",
                    SETUP = "N",
                    INITIL = "Y",
                    HOLD = "N",
                    SIMULA = "Y",
                    ACCELE = "Y"
                }
            };

            // Initialize Event Descriptions
            EventDescriptions = new List<EventDescriptionItem>
            {
                new EventDescriptionItem
                {
                    ACRNYM = "TRIP_BRKR",
                    MODEL = 2,
                    ACTION = 1,
                    EVNTID = "STEVNT",
                    OPCTXT = "Trip Breaker",
                    MASK1 = "Trip breaker * at *",
                    MASK2 = "",
                    REVERT = "Y",
                    EVFLG = "N",
                    NUMV = 2,
                    DynamicVars = new List<DynamicVarInfo>
                    {
                        new DynamicVarInfo { VFX = 3, LINE = 1, FCOL = 13, NCOL = 8, FM = "A8" },
                        new DynamicVarInfo { VFX = 4, LINE = 1, FCOL = 22, NCOL = 8, FM = "A8" }
                    }
                }
            };

            // Initialize Scenario Save Cases
            ScenarioSaveCases = new List<ScenarioSaveCaseItem>
            {
                new ScenarioSaveCaseItem { DSNAME = "SCENDAT" },
                new ScenarioSaveCaseItem { DSNAME = "EVTFIL" }
            };

            // Initialize Snapshot Save Cases
            SnapshotSaveCases = new List<SnapshotSaveCaseItem>
            {
                new SnapshotSaveCaseItem { DSNAME = "SNAPSHT" }
            };

            // Initialize Dynamic Load Flow Snapshots
            DynamicLoadFlowSnapshots = new List<DynamicLoadFlowSnapshotItem>
            {
                new DynamicLoadFlowSnapshotItem { DSNAME = "DLFDAT" }
            };

            // Initialize Dynamic Gen/Freq Snapshots
            DynamicGenFreqSnapshots = new List<DynamicGenFreqSnapshotItem>
            {
                new DynamicGenFreqSnapshotItem { DSNAME = "GFDDAT" }
            };

            // Initialize Supervisory Control Snapshots
            SupervisoryControlSnapshots = new List<SupervisoryControlSnapshotItem>
            {
                new SupervisoryControlSnapshotItem { DSNAME = "SCRDAT" }
            };

            // Initialize Scenario Processor Snapshots
            ScenarioProcessorSnapshots = new List<ScenarioProcessorSnapshotItem>
            {
                new ScenarioProcessorSnapshotItem { DSNAME = "SPRDAT" }
            };

            // Initialize System Status Processor Snapshots
            SystemStatusProcessorSnapshots = new List<SystemStatusProcessorSnapshotItem>
            {
                new SystemStatusProcessorSnapshotItem { DSNAME = "SSPDAT" }
            };

            // Initialize DLF to DTS Transfers
            DLFtoDTSTransfers = new List<DLFtoDTSTransferItem>
            {
                new DLFtoDTSTransferItem { DSNAME = "LFDATA" }
            };

            // Initialize Accumulator Simulations
            AccumulatorSimulations = new List<AccumulatorSimulationItem>
            {
                new AccumulatorSimulationItem
                {
                    ACCSTA = "SUB_A",
                    ACCPTN = "ACCUM1",
                    ANASTA = "SUB_A",
                    ANAPTN = "ANALOG1"
                }
            };

            // Initialize SDBR Data List - Fixed naming conflict
            SDBRDataList = new List<SDBRDataItem>  // Changed from SDBRData
            {
                new SDBRDataItem
                {
                    DSNAME = "SOSGU",
                    KEYDSN = "",
                    KEYELN = "",
                    NBANK = 0,
                    Elements = new List<string> { "CGENUN", "FUELNA", "GUMWR", "HGU" }
                }
            };

            // Initialize Supervisory Control Points
            SupervisoryControlPoints = new List<SupervisoryControlPointItem>
            {
                new SupervisoryControlPointItem
                {
                    ELNAM1 = "SUBSTATION/CB138-1",
                    SPTYPE = "RLAY",
                    COMMND = "TRIP",
                    ELNAM2 = "SUBSTATION/RCL1",
                    ACTTYP = "STEOP",
                    PDEVAL = 0.0
                }
            };
        }

        // ==================== Nested Classes ====================

        // DTS Subsystems
        public class DTSSubsystemsData
        {
            public string? SDBR { get; set; }
            public string? SEFG { get; set; }
            public string? SEXI { get; set; }
            public string? SGEN { get; set; }
            public string? SICR { get; set; }
            public string? SINI { get; set; }
            public string? SPSS { get; set; }
        }

        // Generation Simulation Models
        public class FossilFuelModelData
        {
            public List<BoilerTypeInfo>? BoilerTypes { get; set; }
        }

        public class BoilerTypeInfo
        {
            public string? Name { get; set; }
            public string? Description { get; set; }
            public double? C01 { get; set; }
            public double? C04 { get; set; }
            public double? C05 { get; set; }
        }

        public class BWRNuclearModelData
        {
            public BWRTypeInfo? BWR34Data { get; set; }
            public BWRTypeInfo? BWR34FullData { get; set; }
            public BWRTypeInfo? BWR56Data { get; set; }
        }

        public class BWRTypeInfo
        {
            public double? CYB03 { get; set; }
            public double? CYB04 { get; set; }
            public double? CYB07 { get; set; }
            public double? CYB08 { get; set; }
            public double? CYB09 { get; set; }
            public double? CYB12 { get; set; }
        }

        public class HydroModelData
        {
            public double? CYP02 { get; set; }
            public double? CYP03 { get; set; }
            public double? CYP04 { get; set; }
            public double? CYP05 { get; set; }
            public double? CYP06 { get; set; }
            public double? CYP07 { get; set; }
            public double? CYP08 { get; set; }
        }

        public class CombustionTurbineModelData
        {
            public double? CDBYT { get; set; }
            public double? CDELAY { get; set; }
            public double? DPA { get; set; }
            public double? DPF { get; set; }
            public double? DPV { get; set; }
            public double? TCOEF { get; set; }
            public double? TRATE { get; set; }
        }

        public class CombinedCycleModelData
        {
            public double? EC { get; set; }
            public double? ET { get; set; }
            public double? EGM { get; set; }
            public double? KO { get; set; }
            public double? PRO { get; set; }
            public double? HTCOEF { get; set; }
            public double? MC { get; set; }
            public double? KP { get; set; }
            public double? KPR { get; set; }
            public double? KD { get; set; }
            public double? RSTEAM { get; set; }
            public double? TF { get; set; }
        }

        public class SimplifiedModelData
        {
            public double? TTURBI { get; set; }
        }

        public class WindPowerModelData
        {
            public double? CP { get; set; }
            public double? RADIUS { get; set; }
            public int? NWGENU { get; set; }
            public string? CTLTYP { get; set; }
            public double? PFMIN { get; set; }
            public double? PFMAX { get; set; }
            public string? GNTYPE { get; set; }
            public double? SK { get; set; }
            public double? PK { get; set; }
        }

        // Relay Models
        public class ReclosureScheduleItem
        {
            public string? RCNAME { get; set; }
            public int? T1 { get; set; }
            public int? T2 { get; set; }
            public int? T3 { get; set; }
            public int? T4 { get; set; }
        }

        public class CapacitorAutoSwitchItem
        {
            public string? CBBNAM { get; set; }
            public string? CAPCON { get; set; }
            public string? BRKNAM { get; set; }
            public string? RBUSNM { get; set; }
            public double? HIPUVL { get; set; }
            public double? LOPUVL { get; set; }
            public int? TDCLOS { get; set; }
            public int? TDOPEN { get; set; }
            public int? LKOPEN { get; set; }
        }

        public class BusCouplerFlowItem
        {
            public string? CBCFNA { get; set; }
            public string? ELCOPF { get; set; }
            public string? ELCOQF { get; set; }
            public string? PSIGNF { get; set; }
            public string? QSIGNF { get; set; }
        }

        public class VoltageRelayItem
        {
            public string? CBBNAM { get; set; }
            public string? VOLTRY { get; set; }
            public string? RYTYPI { get; set; }
            public double? VPUVAL { get; set; }
            public int? DLYTIM { get; set; }
            public List<string>? Breakers { get; set; }
        }

        public class FrequencyRelayItem
        {
            public string? CBXNAM { get; set; }
            public string? FREQRY { get; set; }
            public double? UFTVAL { get; set; }
            public double? OFTVAL { get; set; }
            public double? LOADRF { get; set; }
            public double? LRPVAL { get; set; }
            public int? LRPTIM { get; set; }
            public string? FRSWNM { get; set; }
            public string? FSSWNM { get; set; }
            public string? AUTSLV { get; set; }
            public List<string>? Breakers { get; set; }
        }

        public class OutOfStepRelayItem
        {
            public string? CIRCNM { get; set; }
            public string? OFSRY { get; set; }
            public double? ANGLE { get; set; }
            public int? DELTIM { get; set; }
            public List<string>? Breakers { get; set; }
        }

        public class BreakerWithReclosureInfo
        {
            public string? Name { get; set; }
            public string? Schedule { get; set; }
        }

        public class OvercurrentRelayItem
        {
            public string? CIRCNM { get; set; }
            public string? OCURRY { get; set; }
            public string? RYTPI { get; set; }
            public string? CIREND { get; set; }
            public double? RPKAMP { get; set; }
            public double? INSTAM { get; set; }
            public double? TRPAMP { get; set; }
            public double? TRPTIM { get; set; }
            public int? DELTIM { get; set; }
            public string? DIRECT { get; set; }
            public string? ANGLE { get; set; }
            public List<BreakerWithReclosureInfo>? Breakers { get; set; }
        }

        public class SynchronismCheckRelayItem
        {
            public string? CBBNM1 { get; set; }
            public string? CBBNM2 { get; set; }
            public string? SYNCRY { get; set; }
            public string? BKNAME { get; set; }
            public double? FRQDEV { get; set; }
            public double? VANGLS { get; set; }
            public double? VMGDIF { get; set; }
            public double? VMGMAX { get; set; }
            public double? VMGMIN { get; set; }
        }

        // Generator Data Structures
        public class GeneratorGeneralParamsItem
        {
            public string? CGENUN { get; set; }
            public string? FUELNA { get; set; }
            public string? SUBNAM { get; set; }
            public double? GUMWR { get; set; }
            public double? HGU { get; set; }
            public double? GUMNFQ { get; set; }
            public double? GUMXFQ { get; set; }
            public double? GUCMVA { get; set; }
            public double? MNLDYS { get; set; }
            public double? DACUOL { get; set; }
            public double? DACLOL { get; set; }
            public double? DACURL { get; set; }
            public double? DACLRL { get; set; }
            public double? GMXRMU { get; set; }
            public double? GMXRMD { get; set; }
            public double? GSTRAM { get; set; }
            public double? KMANUL { get; set; }
            public double? PULMW1 { get; set; }
            public double? PULMW2 { get; set; }
            public double? PULMW3 { get; set; }
            public double? PULMW4 { get; set; }
            public double? PULMW5 { get; set; }
            public double? PULMW6 { get; set; }
            public double? PULMW7 { get; set; }
        }

        public class FossilFueledGeneratorItem
        {
            public string? CGENUN { get; set; }
            public double? C01 { get; set; }
            public double? C03 { get; set; }
            public double? C04 { get; set; }
            public double? C05 { get; set; }
            public double? PDSTRT { get; set; }
            public double? PTSTRT { get; set; }
        }

        public class FossilFueledBoilerModelItem
        {
            public string? GGMNAM { get; set; }
            public double? C1 { get; set; }
            public double? C2 { get; set; }
            public double? CYS01 { get; set; }
            public double? CYF03 { get; set; }
            public double? CYS03 { get; set; }
            public double? CYS08 { get; set; }
            public double? CYS12 { get; set; }
            public double? F { get; set; }
            public double? K { get; set; }
            public double? K1 { get; set; }
            public double? K2 { get; set; }
            public double? KP { get; set; }
            public double? KI { get; set; }
            public double? KD { get; set; }
            public double? M { get; set; }
            public double? MWBYX { get; set; }
            public double? PEBDB { get; set; }
            public double? PEBYXX { get; set; }
            public double? TF { get; set; }
            public double? EP { get; set; }
        }

        public class CombustionTurbineGeneratorItem
        {
            public string? CGENUN { get; set; }
            public string? HCYCLE { get; set; }
            public double? CDBYT { get; set; }
            public double? CDELAY { get; set; }
            public double? DPA { get; set; }
            public double? DPF { get; set; }
            public double? DPV { get; set; }
            public double? FBP { get; set; }
            public double? VBP { get; set; }
            public double? TCOEF { get; set; }
            public double? TRATE { get; set; }
            public double? EC { get; set; }
            public double? ET { get; set; }
            public double? EGM { get; set; }
            public double? KGS { get; set; }
            public double? KO { get; set; }
            public double? PRO { get; set; }
            public double? HTCOEF { get; set; }
            public double? MC { get; set; }
            public double? KP_COMB { get; set; }
            public double? KPR { get; set; }
            public double? KD { get; set; }
            public double? RSTEAM { get; set; }
            public double? TF { get; set; }
        }

        public class HydroGeneratorItem
        {
            public string? CGENUN { get; set; }
            public double? CYP02 { get; set; }
            public double? CYP03 { get; set; }
            public double? CYP04 { get; set; }
            public double? CYP05 { get; set; }
            public double? CYP06 { get; set; }
            public double? CYP07 { get; set; }
            public double? CYP08 { get; set; }
        }

        public class BWRNuclearGeneratorItem
        {
            public string? CGENUN { get; set; }
            public double? CYB02 { get; set; }
            public double? CYB03 { get; set; }
            public double? CYB04 { get; set; }
            public double? CYB05 { get; set; }
            public double? CYB06 { get; set; }
            public double? CYB07 { get; set; }
            public double? CYB08 { get; set; }
            public double? CYB09 { get; set; }
            public double? CYB10 { get; set; }
            public double? CYB11 { get; set; }
            public double? CYB12 { get; set; }
            public double? RCFLLM { get; set; }
            public double? RCFULM { get; set; }
            public List<double>? RFAUX { get; set; }
        }

        public class SimplifiedGeneratorItem
        {
            public string? CGENUN { get; set; }
            public double? PMWMAX { get; set; }
            public double? TTURBI { get; set; }
        }

        public class WindPowerGeneratorItem
        {
            public string? CGENUN { get; set; }
            public string? GNTYPE { get; set; }
            public double? RADIUS { get; set; }
            public double? CP { get; set; }
            public int? NWGENU { get; set; }
            public string? CTLTYP { get; set; }
            public double? PFMIN { get; set; }
            public double? PFMAX { get; set; }
            public double? SK { get; set; }
            public double? PK { get; set; }
            public double? R1 { get; set; }
            public double? X1 { get; set; }
            public double? XM { get; set; }
            public double? R2 { get; set; }
            public double? X2 { get; set; }
            public double? COEF0 { get; set; }
            public double? COEF1 { get; set; }
            public double? COEF2 { get; set; }
            public double? COEF3 { get; set; }
            public double? COEF4 { get; set; }
            public double? LOSFAC { get; set; }
        }

        public class GeneratorBoilerItem
        {
            public string? CGENUN { get; set; }
            public string? BOILNM { get; set; }
            public double? BOIFAC { get; set; }
            public double? UPTIME { get; set; }
            public double? DNTIME { get; set; }
        }

        // BIG Point Data Structures
        public class BIGGeneralParamsItem
        {
            public string? CBGNAM { get; set; }
            public string? FUELNA { get; set; }
            public string? SUBNAM { get; set; }
            public double? BGMWR { get; set; }
            public double? BIGH { get; set; }
            public double? BMXCLM { get; set; }
            public double? BMNCLM { get; set; }
            public double? BGMFNQ { get; set; }
            public double? BGMFXQ { get; set; }
            public double? BGCMVA { get; set; }
            public double? DACUOL { get; set; }
            public double? DACLOL { get; set; }
            public double? DACURL { get; set; }
            public double? DACLRL { get; set; }
            public double? BMXRMU { get; set; }
            public double? BMXRMD { get; set; }
            public double? BSTRAM { get; set; }
            public double? MNLDYS { get; set; }
            public double? EHLIM { get; set; }
            public double? ELLIM { get; set; }
            public double? KACE { get; set; }
            public double? KUCE { get; set; }
            public double? HRATEL { get; set; }
            public double? LRATEL { get; set; }
            public double? REG { get; set; }
            public double? TPG { get; set; }
            public double? FCOST { get; set; }
            public double? COSTA { get; set; }
            public double? PENALT { get; set; }
            public List<HeatRatePointInfo>? HeatRatePoints { get; set; }
        }

        public class HeatRatePointInfo
        {
            public double? MW { get; set; }
            public double? HeatRate { get; set; }
        }

        public class FossilFueledBIGItem
        {
            public string? CBGNAM { get; set; }
            public double? C01 { get; set; }
            public double? C03 { get; set; }
            public double? C04 { get; set; }
            public double? C05 { get; set; }
            public double? PDSTRT { get; set; }
            public double? PTSTRT { get; set; }
        }

        public class FossilFueledBIGBoilerModelItem
        {
            public string? BGMNAM { get; set; }
            public double? C1 { get; set; }
            public double? C2 { get; set; }
            public double? CYS01 { get; set; }
            public double? CYF03 { get; set; }
            public double? CYS03 { get; set; }
            public double? CYS08 { get; set; }
            public double? CYS12 { get; set; }
            public double? F { get; set; }
            public double? K { get; set; }
            public double? K1 { get; set; }
            public double? K2 { get; set; }
            public double? KP { get; set; }
            public double? KI { get; set; }
            public double? KD { get; set; }
            public double? M { get; set; }
            public double? MWBYX { get; set; }
            public double? PEBDB { get; set; }
            public double? PEBYXX { get; set; }
            public double? TF { get; set; }
            public double? EP { get; set; }
            public double? MWPTH { get; set; }
        }

        public class CombustionTurbineBIGItem
        {
            public string? CBGNAM { get; set; }
            public string? HCYCLE { get; set; }
            public double? CDBYT { get; set; }
            public double? CDELAY { get; set; }
            public double? DPA { get; set; }
            public double? DPF { get; set; }
            public double? DPV { get; set; }
            public double? FBP { get; set; }
            public string? CFFBNM { get; set; }
            public double? EC { get; set; }
            public double? ET { get; set; }
            public double? EGM { get; set; }
            public double? KGS { get; set; }
            public double? KO { get; set; }
            public double? PRO { get; set; }
            public double? HTCOEF { get; set; }
            public double? MC { get; set; }
            public double? KP_COMB { get; set; }
            public double? KPR { get; set; }
            public double? KD { get; set; }
            public double? RSTEAM { get; set; }
            public double? TF { get; set; }
        }

        public class HydroBIGItem
        {
            public string? CBGNAM { get; set; }
            public double? CYP02 { get; set; }
            public double? CYP03 { get; set; }
            public double? CYP04 { get; set; }
            public double? CYP05 { get; set; }
            public double? CYP06 { get; set; }
            public double? CYP07 { get; set; }
            public double? CYP08 { get; set; }
        }

        public class BWRNuclearBIGItem
        {
            public string? CBGNAM { get; set; }
            public double? CYB02 { get; set; }
            public double? CYB03 { get; set; }
            public double? CYB04 { get; set; }
            public double? CYB05 { get; set; }
            public double? CYB06 { get; set; }
            public double? CYB07 { get; set; }
            public double? CYB08 { get; set; }
            public double? CYB09 { get; set; }
            public double? CYB10 { get; set; }
            public double? CYB11 { get; set; }
            public double? CYB12 { get; set; }
            public double? RCFLLM { get; set; }
            public double? RCFULM { get; set; }
            public List<double>? RFAUX { get; set; }
        }

        public class SimplifiedBIGItem
        {
            public string? CBGNAM { get; set; }
            public double? PMWMAX { get; set; }
            public double? TTURBI { get; set; }
        }

        public class WindPowerBIGItem
        {
            public string? CBGNAM { get; set; }
            public string? GNTYPE { get; set; }
            public double? RADIUS { get; set; }
            public double? CP { get; set; }
            public int? NWGENU { get; set; }
            public string? CTLTYP { get; set; }
            public double? PFMIN { get; set; }
            public double? PFMAX { get; set; }
            public double? SK { get; set; }
            public double? PK { get; set; }
            public double? R1 { get; set; }
            public double? X1 { get; set; }
            public double? XM { get; set; }
            public double? R2 { get; set; }
            public double? X2 { get; set; }
        }

        public class CombinedCycleSteamBIGItem
        {
            public string? CBGNAM { get; set; }
            public List<SteamCurvePointInfo>? CurvePoints { get; set; }
        }

        public class SteamCurvePointInfo
        {
            public double? GasMW { get; set; }
            public double? SteamMW { get; set; }
        }

        // Load & Schedule Data
        public class LoadPatternCurveItem
        {
            public string? LPCVNM { get; set; }
            public double[]? HourlyFactors { get; set; }
        }

        public class NonconformingLoadItem
        {
            public string? CBLNAM { get; set; }
            public int? DAY { get; set; }
            public double[]? HourlyMW { get; set; }
            public double[]? HourlyMVAR { get; set; }
        }

        public class DynamicLoadProfileItem
        {
            public string? DYLPNM { get; set; }
            public double[]? MinuteValues { get; set; }
        }

        public class NonconformingLoadDTSItem
        {
            public string? CBLNAM { get; set; }
            public double? NAMPL1 { get; set; }
            public double? NAMPL2 { get; set; }
            public double? MEAN1 { get; set; }
            public double? MEAN2 { get; set; }
            public double? STDEV1 { get; set; }
            public double? STDEV2 { get; set; }
            public int? NSEED1 { get; set; }
            public int? NSEED2 { get; set; }
        }

        public class DynamicScheduleItem
        {
            public string? DYNNAM { get; set; }
            public string? EQPTYP { get; set; }
            public string? EQPID { get; set; }
            public double? ACOEF { get; set; }
            public double? BCOEF { get; set; }
            public string? RARNAM { get; set; }
        }

        public class PseudoTieLineItem
        {
            public string? PTLSUB { get; set; }
            public string? PTLPNT { get; set; }
            public string? CFCTNA { get; set; }
            public string? FROMTO { get; set; }
            public string? TYPE { get; set; }
        }

        // Simulation Control
        public class DynamicSimulationParamsInfo
        {
            public double? HL { get; set; }
            public double? LOADHL { get; set; }
            public double? CTTEMP { get; set; }
            public double? DFRQMN { get; set; }
            public double? DVMIN { get; set; }
            public double? MNFREQ { get; set; }
            public double? MXFREQ { get; set; }
            public double? MU { get; set; }
            public double? SIGMA { get; set; }
            public double? PNOISE { get; set; }
            public int? NSEED { get; set; }
            public double? PACCTR { get; set; }
            public string? TLCALC { get; set; }
            public double? TLFLIT { get; set; }
        }

        public class ExternalAreaAGCItem
        {
            public string? ENNAME { get; set; }
            public string? BBNAME { get; set; }
            public double? XNFQSH { get; set; }
            public double? FQBIAS { get; set; }
            public double? GACE { get; set; }
            public double? TCACE { get; set; }
            public double? MXFQDV { get; set; }
            public double? MNTIME { get; set; }
        }

        public class TapPositionTimeDelayItem
        {
            public string? CFTRNA { get; set; }
            public double? TIMDLY { get; set; }
            public double? SUBDLY { get; set; }
            public string? AMSWCH { get; set; }
        }

        public class PlantAuxiliaryLoadItem
        {
            public string? CGENUN { get; set; }
            public string? PLTSUB { get; set; }
            public string? PLTPNT { get; set; }
        }

        public class SimulatorExecutiveFunctionItem
        {
            public string? FUNAME { get; set; }
            public int? CATNUM { get; set; }
            public int? PRIORI { get; set; }
            public string? PGNAME { get; set; }
            public int? DDBNUM { get; set; }
            public int? DMODE { get; set; }
            public int? DPARM3 { get; set; }
            public int? DSCTIM { get; set; }
            public string? EXLNM1 { get; set; }
            public string? EXLNM2 { get; set; }
            public int? ORDER1 { get; set; }
            public int? ORDER2 { get; set; }
            public int? BEFORE { get; set; }
            public int? AFTER { get; set; }
            public string? IMPLEM { get; set; }
            public string? PSECON { get; set; }
            public string? SETUP { get; set; }
            public string? INITIL { get; set; }
            public string? HOLD { get; set; }
            public string? SIMULA { get; set; }
            public string? ACCELE { get; set; }
        }

        // Event & Snapshot Data
        public class EventDescriptionItem
        {
            public string? ACRNYM { get; set; }
            public int? MODEL { get; set; }
            public int? ACTION { get; set; }
            public string? EVNTID { get; set; }
            public string? OPCTXT { get; set; }
            public string? MASK1 { get; set; }
            public string? MASK2 { get; set; }
            public string? REVERT { get; set; }
            public string? EVFLG { get; set; }
            public int? NUMV { get; set; }
            public List<DynamicVarInfo>? DynamicVars { get; set; }
        }

        public class DynamicVarInfo
        {
            public int? VFX { get; set; }
            public int? LINE { get; set; }
            public int? FCOL { get; set; }
            public int? NCOL { get; set; }
            public string? FM { get; set; }
        }

        public class ScenarioSaveCaseItem
        {
            public string? DSNAME { get; set; }
        }

        public class SnapshotSaveCaseItem
        {
            public string? DSNAME { get; set; }
        }

        public class DynamicLoadFlowSnapshotItem
        {
            public string? DSNAME { get; set; }
        }

        public class DynamicGenFreqSnapshotItem
        {
            public string? DSNAME { get; set; }
        }

        public class SupervisoryControlSnapshotItem
        {
            public string? DSNAME { get; set; }
        }

        public class ScenarioProcessorSnapshotItem
        {
            public string? DSNAME { get; set; }
        }

        public class SystemStatusProcessorSnapshotItem
        {
            public string? DSNAME { get; set; }
        }

        public class DLFtoDTSTransferItem
        {
            public string? DSNAME { get; set; }
        }

        // Additional Simulation Data
        public class AccumulatorSimulationItem
        {
            public string? ACCSTA { get; set; }
            public string? ACCPTN { get; set; }
            public string? ANASTA { get; set; }
            public string? ANAPTN { get; set; }
        }

        // Fixed: Renamed from SDBRData to SDBRDataItem
        public class SDBRDataItem
        {
            public string? DSNAME { get; set; }
            public string? KEYDSN { get; set; }
            public string? KEYELN { get; set; }
            public int? NBANK { get; set; }
            public List<string>? Elements { get; set; }
        }

        public class SupervisoryControlPointItem
        {
            public string? ELNAM1 { get; set; }
            public string? SPTYPE { get; set; }
            public string? COMMND { get; set; }
            public string? ELNAM2 { get; set; }
            public string? ACTTYP { get; set; }
            public double? PDEVAL { get; set; }
        }
    }
}