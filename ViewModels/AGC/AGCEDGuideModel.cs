using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dashboard.ViewModels.AGC
{
    public class AGCEDGuideModel
    {
         // Properties for each data structure category
        public AGCParameters? AGCParams { get; set; }
        public List<GeneratorData>? Generators { get; set; }
        public List<TieLineData>? TieLines { get; set; }
        public EDParameters? EDParams { get; set; }
        public List<HydroReservoirData>? HydroReservoirs { get; set; }
        public List<HydroPlantData>? HydroPlants { get; set; }
        public DataTransferConfig? DataTransfer { get; set; }

        public void OnGet()
        {
            // Initialize with default values
            AGCParams = new AGCParameters
            {
                // ACE Parameters
                A5AFL = "Y",
                A5AMD = "TLB",
                ACEGN1 = 0.5,
                ACEGN2 = 0.5,
                EWMANP = 15,
                XWMATC = 20.0,
                FK1 = 2.0,
                FK2 = 5.0,
                FK3 = 0.5,
                FK5 = 50.0,

                // Frequency Parameters
                A3FLM = "N",
                A4FLM = "N",
                AFRELM = 0.3,
                DBFRED = 0.01,
                FREQ = 60.0,
                FREDLM = 0.5,
                FREBCT = 30.0,
                LDDAMP = 0.0,

                // Timing Parameters
                A1LST = 4,
                AGCLM = 300,
                ALPHA1 = 0.7,
                DELT = 4,
                DELTM = 60,
                DELTT = 300,
                MCHGLM = 9999,

                // Limit Parameters
                K1 = 200,
                K2 = 100,
                K4 = 50,
                K5 = 50,
                K10 = 50,
                KD2 = 2,
                NIDLIM = 50,

                // Spike Filter
                ZSPILM = 4,
                ZSPIMW = 20,

                // Peak Times
                PEAKT1 = 6,      // 0006
                PEAKT2 = 9,      // 0009
                PEAKT3 = 1800,   // 1800
                PEAKT4 = 2000,   // 2000

                // External ACE
                EXAFLG = "N",
                EXACOE = 1.0
            };

            // Sample Generator Data
            Generators = new List<GeneratorData>
            {
                new GeneratorData
                {
                    Name = "GEN001",
                    ControlType = "R/L",
                    IsDispatchable = true,
                    HasHeatRateCurve = true,
                    UnitType = "THRM",
                    PlantName = "PLANT_A",
                    HardHighLimit = 500,
                    HardLowLimit = 50,
                    EconomicHighLimit = 450,
                    EconomicLowLimit = 60,
                    RampRate = 10.0,
                    SpeedRegulation = 0.05,
                    RegulationRange = 400,
                    ThresholdMW = 10,
                    Acoeff = 0.0,
                    Bcoeff = 0,
                    AFactor = 1.0,
                    K6 = 10,
                    K7 = 20,
                    K9 = 5,
                    KD = 2.0,
                    MinPulse = 0,
                    PCLong = 2,
                    PCShort = 0,
                    PCPulseWait = 0,
                    TrackingCycleLimit = 1,
                    TrackingRetryLimit = 30,
                    TimeConstantT1 = 25,
                    TimeConstantT2 = 50,
                    TimeConstantT3 = 20,
                    TimeConstantT4 = 50.0,
                    TimeConstantT5 = 20.0,
                    TimeConstantT6 = 20.0
                }
            };

            // Sample Tie Line Data
            TieLines = new List<TieLineData>
            {
                new TieLineData
                {
                    Name = "TIE001",
                    AggregateName = "AGG_TIE1",
                    ErrorDeadband = 1.0,
                    EDBus = 101,
                    FromArea = "AREA1",
                    ToArea = "AREA2",
                    ErrorLimit = 10.0,
                    SignReversal = "N"
                }
            };

            // ED Parameters
            EDParams = new EDParameters
            {
                ControlArea = "AREA1",
                LossMethod = "LINR",
                CorrectionFactor = 5000.0,
                GaussSeidelTolerance = 0.0002,
                LambdaTolerance = 0.001,
                MaxGaussSeidelIter = 30,
                MaxLambdaIter = 50,
                AccelFactor = 1.0,
                SmoothingConstant = 0.9,
                AATerm = 0.0,
                BBTerm = 0.0,
                CCTerm = 0.0,
                BOOTerm = 0.0,
                LoadBreakpoint1 = 0,
                LoadBreakpoint2 = 500,
                InterchangeBreakpoint1 = 0,
                InterchangeBreakpoint2 = 100
            };

            // Sample Hydro Data
            HydroReservoirs = new List<HydroReservoirData>
            {
                new HydroReservoirData
                {
                    Name = "RES001",
                    Watershed = "WS1",
                    River = "RIVER1",
                    MaxElevation = 500.0,
                    MinElevation = 400.0,
                    RefElev1 = 450.0,
                    RefElev2 = 475.0,
                    HasNullStorage = false,
                    HasNoInflow = false,
                    ForecastInflow = 100.0,
                    PlannedElevation = 425.0,
                    PlannedWaterValue = 1.0,
                    SensibilityCoeff = 0.5
                }
            };

            HydroPlants = new List<HydroPlantData>
            {
                new HydroPlantData
                {
                    Name = "HYDRO_PLANT1",
                    Watershed = "WS1",
                    UnitNames = new List<string> { "UNIT1", "UNIT2" },
                    HasDownstreamReservoir = false,
                    HasParallelPlant = false
                }
            };

            // Data Transfer Config
            DataTransfer = new DataTransferConfig
            {
                IDBToRTDBTransfers = new List<TransferPoint>
                {
                    new TransferPoint
                    {
                        SequenceNum = 1,
                        DataStructure = "SOAGC",
                        ElementName = "ACE",
                        RTDBSubstation = "SUB1",
                        RTDBPointName = "ACE_POINT",
                        PointType = "ANALOG",
                        UpdatePeriod = 4
                    }
                },
                RTDBToIDBTransfers = new List<TransferPoint>
                {
                    new TransferPoint
                    {
                        SequenceNum = 1,
                        RTDBSubstation = "SUB1",
                        RTDBPointName = "GEN_MW",
                        PointType = "ANALOG",
                        DataStructure = "SOGEN",
                        ElementName = "PO",
                        UpdatePeriod = 4
                    }
                }
            };
        }

        // Nested classes for data structures

        public class AGCParameters
        {
            // ACE Parameters
            public string? A5AFL { get; set; }
            public string? A5AMD { get; set; }
            public double? ACEGN1 { get; set; }
            public double? ACEGN2 { get; set; }
            public int? EWMANP { get; set; }
            public double? XWMATC { get; set; }
            public double? FK1 { get; set; }
            public double? FK2 { get; set; }
            public double? FK3 { get; set; }
            public double? FK5 { get; set; }

            // Frequency Parameters
            public string? A3FLM { get; set; }
            public string? A4FLM { get; set; }
            public double? AFRELM { get; set; }
            public double? DBFRED { get; set; }
            public double? FREQ { get; set; }
            public double? FREDLM { get; set; }
            public double? FREBCT { get; set; }
            public double? LDDAMP { get; set; }

            // Timing Parameters
            public int? A1LST { get; set; }
            public int? AGCLM { get; set; }
            public double? ALPHA1 { get; set; }
            public int? DELT { get; set; }
            public int? DELTM { get; set; }
            public int? DELTT { get; set; }
            public int? MCHGLM { get; set; }

            // Limit Parameters
            public int? K1 { get; set; }
            public int? K2 { get; set; }
            public int? K4 { get; set; }
            public int? K5 { get; set; }
            public int? K10 { get; set; }
            public int? KD2 { get; set; }
            public int? NIDLIM { get; set; }

            // Spike Filter
            public int? ZSPILM { get; set; }
            public int? ZSPIMW { get; set; }

            // Peak Times
            public int? PEAKT1 { get; set; }
            public int? PEAKT2 { get; set; }
            public int? PEAKT3 { get; set; }
            public int? PEAKT4 { get; set; }

            // External ACE
            public string? EXAFLG { get; set; }
            public double? EXACOE { get; set; }
            public string? EXANAM { get; set; }

            // Reserve Requirements
            public int? OperatingReserve { get; set; }
            public int? ReadyReserve { get; set; }
            public int? SpinningReserve { get; set; }
        }

        public class GeneratorData
        {
            // Basic Identification
            public string? Name { get; set; }
            public string? ControlType { get; set; }
            public bool IsDispatchable { get; set; }
            public bool HasHeatRateCurve { get; set; }
            public string? UnitType { get; set; }
            public string? ICType { get; set; }
            public string? AGCflag { get; set; }
            public string? PlantName { get; set; }

            // Ratings
            public int? HardHighLimit { get; set; }
            public int? HardLowLimit { get; set; }
            public int? EconomicHighLimit { get; set; }
            public int? EconomicLowLimit { get; set; }
            public double? RampRate { get; set; }
            public double? SpeedRegulation { get; set; }
            public int? RegulationRange { get; set; }
            public int? ThresholdMW { get; set; }

            // Telemetry Names
            public string? PrimaryMW { get; set; }
            public string? AlternateMW { get; set; }
            public string? BreakerPath1 { get; set; }
            public string? BreakerPath2 { get; set; }
            public string? LocalRemoteSwitch { get; set; }
            public string? HighLimitSource { get; set; }
            public string? LowLimitSource { get; set; }

            // Auxiliary Load Coefficients
            public double? Acoeff { get; set; }
            public int? Bcoeff { get; set; }

            // Emergency Assist
            public double? AFactor { get; set; }

            // Tracking Parameters
            public double? KD { get; set; }
            public int? K6 { get; set; }
            public double? K7 { get; set; }
            public double? K9 { get; set; }
            public double? KRATLM { get; set; }

            // Pulse Control
            public int? MinPulse { get; set; }
            public int? PCLong { get; set; }
            public int? PCShort { get; set; }
            public int? PCPulseWait { get; set; }
            public int? PCReverseWait { get; set; }
            public int? PCInitialWait { get; set; }
            public int? TrackingCycleLimit { get; set; }
            public int? TrackingRetryLimit { get; set; }

            // Time Constants
            public int? TimeConstantT1 { get; set; }
            public int? TimeConstantT2 { get; set; }
            public int? TimeConstantT3 { get; set; }
            public double? TimeConstantT4 { get; set; }
            public double? TimeConstantT5 { get; set; }
            public double? TimeConstantT6 { get; set; }

            // Mode Validity Flags
            public bool AutoModeValid { get; set; } = true;
            public bool BaseloadModeValid { get; set; } = true;
            public bool BaseloadRegModeValid { get; set; } = true;
            public bool EconomicModeValid { get; set; } = true;
            public bool ManualDispatchModeValid { get; set; } = true;
            public bool ManualModeValid { get; set; } = true;
            public bool TestModeValid { get; set; } = true;

            // Jointly Owned Unit
            public string? JOUFlag { get; set; }
            public double? Entitlement { get; set; }

            // Additional Data (SOGEN1)
            public string? AggregateName { get; set; }
            public string? CombinedCycleFlag { get; set; }
            public string? FrequencySource { get; set; }
            public string? ControlArea { get; set; }
            public string? NAFlag { get; set; }
            public string? PrimaryMVAR { get; set; }
            public string? ConnectivityStatus { get; set; }
            public string? AuxLoad { get; set; }
            public string? RampUpRate { get; set; }
            public string? RampDownRate { get; set; }

            // Prohibited Zones
            public double? PRZL1 { get; set; }
            public double? PRZU1 { get; set; }
            public double? PRZL2 { get; set; }
            public double? PRZU2 { get; set; }

            // Gas Turbine Temperature Model
            public double? GTSlope { get; set; }
            public double? GTYIntercept { get; set; }

            // Synchronous Condenser
            public double? SC_P_Threshold { get; set; }
            public double? SC_Q_Threshold { get; set; }
            public string? SC_StatusPoint { get; set; }
            public string? SyncModeValid { get; set; }

            // Pulse Durations
            public int? PulseLength1 { get; set; }
            public int? PulseLength2 { get; set; }
            public int? PulseLength3 { get; set; }
            public int? PulseLength4 { get; set; }
            public int? PulseLength5 { get; set; }
            public int? PulseLength6 { get; set; }
            public int? PulseLength7 { get; set; }
        }

        public class TieLineData
        {
            public string? Name { get; set; }
            public string? AggregateName { get; set; }
            public double? ErrorDeadband { get; set; }
            public int? EDBus { get; set; }
            public string? FromArea { get; set; }
            public string? ToArea { get; set; }
            public string? PrimaryMeasurement { get; set; }
            public string? AlternateMeasurement { get; set; }
            public double? ErrorLimit { get; set; }
            public string? SignReversal { get; set; }
            public string? MWHMeasurement { get; set; }
        }

        public class EDParameters
        {
            public string? ControlArea { get; set; }
            public string? LossMethod { get; set; }
            public double? CorrectionFactor { get; set; }
            public double? GaussSeidelTolerance { get; set; }
            public double? LambdaTolerance { get; set; }
            public int? MaxGaussSeidelIter { get; set; }
            public int? MaxLambdaIter { get; set; }
            public double? AccelFactor { get; set; }
            public double? SmoothingConstant { get; set; }
            public double? AATerm { get; set; }
            public double? BBTerm { get; set; }
            public double? CCTerm { get; set; }
            public double? BOOTerm { get; set; }

            // Breakpoints
            public int? LoadBreakpoint1 { get; set; }
            public int? LoadBreakpoint2 { get; set; }
            public int? InterchangeBreakpoint1 { get; set; }
            public int? InterchangeBreakpoint2 { get; set; }

            // Penalty Factor coefficients (per bus)
            public Dictionary<int, double>? C1Coefficients { get; set; }
            public Dictionary<int, double>? C2Coefficients { get; set; }
        }

        public class HydroReservoirData
        {
            public string? Name { get; set; }
            public string? Watershed { get; set; }
            public string? River { get; set; }
            public double? MaxElevation { get; set; }
            public double? MinElevation { get; set; }
            public double? RefElev1 { get; set; }
            public double? RefElev2 { get; set; }
            public double[]? Coef1 { get; set; } = new double[5];
            public double[]? Coef2 { get; set; } = new double[5];
            public bool HasNullStorage { get; set; }
            public bool HasNoInflow { get; set; }
            public double? ForecastInflow { get; set; }
            public double? PlannedElevation { get; set; }
            public double? PlannedWaterValue { get; set; }
            public double? SensibilityCoeff { get; set; }
        }

        public class HydroPlantData
        {
            public string? Name { get; set; }
            public string? Watershed { get; set; }
            public List<string>? UnitNames { get; set; }
            public bool HasDownstreamReservoir { get; set; }
            public bool HasParallelPlant { get; set; }
            public string? CurrentSchemePoint { get; set; }
            public string? DischargePoint { get; set; }

            // Scheme configurations (1-10)
            public Dictionary<int, HydroSchemeData>? Schemes { get; set; }
        }

        public class HydroSchemeData
        {
            public int SchemeNumber { get; set; }
            public string? UpstreamReservoir { get; set; }
            public string? DownstreamReservoir { get; set; }

            // Marginal water curves
            public List<MarginalWaterCurve>? MarginalWaterCurves { get; set; }

            // Water flow release curves
            public List<WaterFlowReleaseCurve>? WaterFlowReleaseCurves { get; set; }

            // Afterbay elevation curves
            public List<AfterbayElevationCurve>? AfterbayElevationCurves { get; set; }

            // Hydraulic losses
            public Dictionary<int, double>? HydraulicLossCoeffs { get; set; }

            // Pumping mode curves
            public List<PumpingModeCurve>? PumpingModeCurves { get; set; }
        }

        public class MarginalWaterCurve
        {
            public double NetHead { get; set; }
            public double[]? MWBreakpoints { get; set; }
            public double[]? MarginalRates { get; set; }
        }

        public class WaterFlowReleaseCurve
        {
            public double NetHead { get; set; }
            public double[]? Coefficients { get; set; }  // 4 coefficients for 3rd degree polynomial
        }

        public class AfterbayElevationCurve
        {
            public double DownstreamElev { get; set; }
            public double ParallelFlow { get; set; }
            public double MaxFlow { get; set; }
            public double[]? Coefficients { get; set; }
        }

        public class PumpingModeCurve
        {
            public int UnitsRunning { get; set; }
            public double MaxGrossHead { get; set; }
            public double[]? Coefficients { get; set; }
        }

        public class DataTransferConfig
        {
            public List<TransferPoint>? IDBToRTDBTransfers { get; set; }
            public List<TransferPoint>? RTDBToIDBTransfers { get; set; }
        }

        public class TransferPoint
        {
            public int SequenceNum { get; set; }

            // IDB side
            public string? DataStructure { get; set; }
            public string? DataStructureMode { get; set; }
            public int? Bank { get; set; }
            public string? ElementName { get; set; }
            public int? RecordNo { get; set; }
            public string? KeyDataStructure { get; set; }
            public string? KeyDataStructureMode { get; set; }
            public int? KeyBank { get; set; }
            public string? KeyElementName { get; set; }
            public string? KeyValue { get; set; }

            // RTDB side
            public string? RTDBSubstation { get; set; }
            public string? RTDBPointName { get; set; }
            public string? PointType { get; set; }  // STATUS, ANALOG, ACCUMU
            public int? UpdatePeriod { get; set; }   // seconds

            // Process words
            public string? ProcessWordDataStruct { get; set; }
            public string? ProcessWordElement { get; set; }
            public int? ProcessWordBank { get; set; }
            public string? ProcessWordMode { get; set; }
        }
    }
    }
