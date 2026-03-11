using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dashboard.ViewModels.PP
{
    public class ProductionPlanningGuideModel
    {
         // Resource Scheduling Properties
        public List<RSGeneratorData>? RSGenerators { get; set; }
        public List<RSGeneratorAdditionalData>? RSGeneratorAdditional { get; set; }
        public List<RSCostData>? RSCosts { get; set; }
        public List<RSPlantData>? RSPlants { get; set; }
        public List<RSFuelData>? RSFuels { get; set; }

        // STLF Properties
        public List<STLFForecastAreaData>? STLFForecastAreas { get; set; }
        public STLFHistoricalData? STLFHistorical { get; set; }

        // Supporting Data Structure References
        public List<SupportingDataReference>? SupportingReferences { get; set; }

        public void OnGet()
        {
            // Initialize Resource Scheduling Generator Data
            RSGenerators = new List<RSGeneratorData>
            {
                new RSGeneratorData
                {
                    CGENUN = "GEN001",
                    UNTYPE = "THRM",
                    HYDROT = "",
                    NUKE = "N",
                    HLIMH = 500,
                    HLIML = 50,
                    EHL = 450,
                    ELL = 60,
                    RATEX = 10.0
                },
                new RSGeneratorData
                {
                    CGENUN = "GEN002",
                    UNTYPE = "THRM",
                    HYDROT = "",
                    NUKE = "N",
                    HLIMH = 300,
                    HLIML = 30,
                    EHL = 270,
                    ELL = 35,
                    RATEX = 8.0
                },
                new RSGeneratorData
                {
                    CGENUN = "HYDRO001",
                    UNTYPE = "HYDR",
                    HYDROT = "POND",
                    NUKE = "N",
                    HLIMH = 200,
                    HLIML = 0,
                    EHL = 180,
                    ELL = 10,
                    RATEX = 20.0
                }
            };

            // Initialize Resource Scheduling Additional Generator Data
            RSGeneratorAdditional = new List<RSGeneratorAdditionalData>
            {
                new RSGeneratorAdditionalData
                {
                    CGENUN = "GEN001",
                    STRTOD = 0,
                    UMSTRT = 2,
                    STRTFG = "Y",
                    CBBNM1 = "RBUS138",
                    INETIM = 50.0,
                    RZONNM = "RZONE1"
                },
                new RSGeneratorAdditionalData
                {
                    CGENUN = "GEN002",
                    STRTOD = 1,
                    UMSTRT = 3,
                    STRTFG = "Y",
                    CBBNM1 = "RBUS138",
                    INETIM = 40.0,
                    RZONNM = "RZONE1"
                },
                new RSGeneratorAdditionalData
                {
                    CGENUN = "HYDRO001",
                    STRTOD = 0,
                    UMSTRT = 4,
                    STRTFG = "N",
                    CBBNM1 = "RBUS345",
                    INETIM = 30.0,
                    RZONNM = "RZONE2"
                }
            };

            // Initialize Resource Scheduling Cost Data
            RSCosts = new List<RSCostData>
            {
                new RSCostData
                {
                    CGENUN = "GEN001",
                    SUCFL1 = "Y",
                    HSUC00 = 150.0,
                    LCOK00 = 25.0,
                    QCOK00 = 1.5,
                    SUDAMG = 500.0,
                    HSUTI1 = 60,
                    CSUTI1 = 48,
                    HSUTIM = 30,
                    ISUTIM = 60,
                    CSUTIM = 120,
                    MINUP1 = 4,
                    MAXUP1 = 168,
                    MINDN1 = 2,
                    SHDCST = 200.0,
                    UNINM1 = 0.5,
                    UNPRM1 = 1.0,
                    PRFGE1 = 400.0
                },
                new RSCostData
                {
                    CGENUN = "GEN002",
                    SUCFL1 = "Y",
                    HSUC00 = 100.0,
                    LCOK00 = 20.0,
                    QCOK00 = 1.2,
                    SUDAMG = 400.0,
                    HSUTI1 = 45,
                    CSUTI1 = 36,
                    HSUTIM = 20,
                    ISUTIM = 40,
                    CSUTIM = 90,
                    MINUP1 = 3,
                    MAXUP1 = 168,
                    MINDN1 = 2,
                    SHDCST = 150.0,
                    UNINM1 = 0.6,
                    UNPRM1 = 1.0,
                    PRFGE1 = 250.0
                },
                new RSCostData
                {
                    CGENUN = "HYDRO001",
                    SUCFL1 = "N",
                    HSUC00 = 50.0,
                    LCOK00 = 0.0,
                    QCOK00 = 0.0,
                    SUDAMG = 100.0,
                    HSUTI1 = 30,
                    CSUTI1 = 24,
                    HSUTIM = 10,
                    ISUTIM = 15,
                    CSUTIM = 30,
                    MINUP1 = 1,
                    MAXUP1 = 168,
                    MINDN1 = 1,
                    SHDCST = 50.0,
                    UNINM1 = 0.3,
                    UNPRM1 = 1.0,
                    PRFGE1 = 150.0
                }
            };

            // Initialize Plant Data
            RSPlants = new List<RSPlantData>
            {
                new RSPlantData
                {
                    PLTNAM = "PLANT_A",
                    MXNUST = 2,
                    STINVL = 2,
                    Units = new List<string> { "GEN001", "GEN002" }
                },
                new RSPlantData
                {
                    PLTNAM = "PLANT_B",
                    MXNUST = 1,
                    STINVL = 4,
                    Units = new List<string> { "HYDRO001" }
                }
            };

            // Initialize Fuel Data
            RSFuels = new List<RSFuelData>
            {
                new RSFuelData
                {
                    FUELNM = "COAL",
                    FUELNB = 1,
                    FCOST = 2.50,
                    FCNTNT = 24.0,
                    NOXRAT = 1.5,
                    SO2RAT = 2.0
                },
                new RSFuelData
                {
                    FUELNM = "NGAS",
                    FUELNB = 2,
                    FCOST = 4.00,
                    FCNTNT = 1.03,
                    NOXRAT = 0.1,
                    SO2RAT = 0.0
                },
                new RSFuelData
                {
                    FUELNM = "OIL",
                    FUELNB = 3,
                    FCOST = 3.20,
                    FCNTNT = 6.0,
                    NOXRAT = 1.2,
                    SO2RAT = 1.8
                }
            };

            // Initialize STLF Forecast Areas
            STLFForecastAreas = new List<STLFForecastAreaData>
            {
                new STLFForecastAreaData
                {
                    AREAIID = 1,
                    AREANM = "Area 1",
                    AGCAID = "AREA1",
                    APPSID = "INTERNAL",
                    PAREID = 0,
                    OPERID = 1,
                    
                    // Load Collection Points
                    LSUBNM = "SUB_MAIN",
                    LPNTNM = "SYSTEM_LOAD",
                    LPNTTY = "ANLG",
                    
                    // Weather Collection Points
                    TSUBUN = "SUB_WEATHER",
                    TPNTNM = "TEMP_MAIN",
                    TPNTTY = "ANLG",
                    
                    T2SUBUN = "SUB_WEATHER",
                    T2PNTN = "TEMP_SECOND",
                    T2PNTY = "ANLG",
                    
                    HSUBNM = "SUB_WEATHER",
                    HPNTNM = "HUMIDITY",
                    HPNTTY = "ANLG",
                    
                    CSUBNM = "SUB_WEATHER",
                    CPNTNM = "CLOUD_COVER",
                    CPNTTY = "ANLG",
                    
                    WSUBMM = "SUB_WEATHER",
                    WPNTNM = "WIND_SPEED",
                    WPNTTY = "ANLG",
                    
                    DSUBNM = "SUB_WEATHER",
                    DPNTNM = "WIND_DIR",
                    DPNTTY = "ANLG",
                    
                    DWSUBN = "SUB_WEATHER",
                    DWPNTN = "DEW_POINT",
                    DWPNTY = "ANLG",
                    
                    HISUBN = "SUB_WEATHER",
                    HIPNTN = "HEAT_INDEX",
                    HIPNTY = "ANLG",
                    
                    WCSUBN = "SUB_WEATHER",
                    WCPNTN = "WIND_CHILL",
                    WCPNTY = "ANLG",
                    
                    LFSUBN = "SUB_WEATHER",
                    LFPNTN = "LIGHT_FACTOR",
                    LFPNTY = "ANLG",
                    
                    PSUBNM = "SUB_WEATHER",
                    PPNTNM = "PRECIP",
                    PPNTTY = "ANLG"
                },
                new STLFForecastAreaData
                {
                    AREAIID = 2,
                    AREANM = "Area 2",
                    AGCAID = "AREA2",
                    APPSID = "",
                    PAREID = 1,
                    OPERID = 1,
                    
                    LSUBNM = "SUB_AREA2",
                    LPNTNM = "LOAD_AREA2",
                    LPNTTY = "ANLG",
                    
                    TSUBUN = "SUB_WX2",
                    TPNTNM = "TEMP2",
                    TPNTTY = "ANLG"
                }
            };

            // Initialize STLF Historical Data Structure
            STLFHistorical = new STLFHistoricalData
            {
                Records = new List<STLFHistoricalRecord>
                {
                    new STLFHistoricalRecord
                    {
                        Month = 1,
                        Day = 19,
                        Year = 96,
                        Hour = 1,
                        DayOfWeek = 2,
                        DayOfYear = 19,
                        Load = 1480.0,
                        Temperature = 18.7,
                        SpecialDayID = 0,
                        Humidity = 65.0,
                        CloudCover = 25.0,
                        WindSpeed = 10.5,
                        WindDirection = 180.0,
                        Temperature2 = 18.0,
                        DewPoint = 12.0,
                        HeatIndex = 18.7,
                        WindChillFactor = 18.7,
                        LightFactor = 0.8,
                        Precipitation = 0.0
                    },
                    new STLFHistoricalRecord
                    {
                        Month = 1,
                        Day = 19,
                        Year = 96,
                        Hour = 2,
                        DayOfWeek = 2,
                        DayOfYear = 19,
                        Load = 1460.0,
                        Temperature = 17.9,
                        SpecialDayID = 0,
                        Humidity = 66.0,
                        CloudCover = 30.0,
                        WindSpeed = 9.5,
                        WindDirection = 175.0,
                        Temperature2 = 17.5,
                        DewPoint = 11.5,
                        HeatIndex = 17.9,
                        WindChillFactor = 17.9,
                        LightFactor = 0.8,
                        Precipitation = 0.0
                    },
                    new STLFHistoricalRecord
                    {
                        Month = 1,
                        Day = 19,
                        Year = 96,
                        Hour = 3,
                        DayOfWeek = 2,
                        DayOfYear = 19,
                        Load = 1441.0,
                        Temperature = 17.4,
                        SpecialDayID = 0
                    },
                    new STLFHistoricalRecord
                    {
                        Month = 1,
                        Day = 19,
                        Year = 96,
                        Hour = 4,
                        DayOfWeek = 2,
                        DayOfYear = 19,
                        Load = 1433.0,
                        Temperature = 17.3,
                        SpecialDayID = 0
                    },
                    new STLFHistoricalRecord
                    {
                        Month = 1,
                        Day = 19,
                        Year = 96,
                        Hour = 5,
                        DayOfWeek = 2,
                        DayOfYear = 19,
                        Load = 1427.0,
                        Temperature = 16.9,
                        SpecialDayID = 0
                    },
                    new STLFHistoricalRecord
                    {
                        Month = 1,
                        Day = 19,
                        Year = 96,
                        Hour = 6,
                        DayOfWeek = 2,
                        DayOfYear = 19,
                        Load = 1441.0,
                        Temperature = 15.8,
                        SpecialDayID = 0
                    }
                }
            };

            // Initialize Supporting Data Structure References
            SupportingReferences = new List<SupportingDataReference>
            {
                new SupportingDataReference
                {
                    StructureName = "SOHRCV",
                    Description = "Heat Rate Curves",
                    KeyElement = "CGENUN",
                    UsedBy = "Resource Scheduling",
                    Elements = new List<string> { "X11-X1j (MW breakpoints)", "Y11-Y1j (MBtu/MWh)", "CCURVi (combined cycle indicator)" }
                },
                new SupportingDataReference
                {
                    StructureName = "SOAGC",
                    Description = "AGC Miscellaneous Parameters",
                    KeyElement = "GCARNM",
                    UsedBy = "Resource Scheduling",
                    Elements = new List<string> { "DELTM (min time between ED)", "DELTT (max time between ED)" }
                },
                new SupportingDataReference
                {
                    StructureName = "SOCNAM",
                    Description = "Interchange Companies",
                    KeyElement = "CONAME",
                    UsedBy = "Resource Scheduling",
                    Elements = new List<string> { "CONAME (company name)", "ACONAM (short name)", "EXANO (external area number)" }
                },
                new SupportingDataReference
                {
                    StructureName = "SOCCYC",
                    Description = "Combined Cycle Gas Turbine Data",
                    KeyElement = "CGENUN",
                    UsedBy = "Resource Scheduling",
                    Elements = new List<string> { "STMNAM (first steam unit)", "STM2NM (second steam unit)" }
                },
                new SupportingDataReference
                {
                    StructureName = "SOSCCV",
                    Description = "Combined Cycle Steam Unit Curves",
                    KeyElement = "CGENUN",
                    UsedBy = "Resource Scheduling",
                    Elements = new List<string> { "CCCNAM (complex name)", "X11-X1j (MW breakpoints)", "Y11-Y1j (steam MW output)" }
                }
            };
        }

        // ==================== Nested Classes ====================

        // Resource Scheduling - Generator Data (SOGEN elements used by RS)
        public class RSGeneratorData
        {
            public string? CGENUN { get; set; }           // Generator customer name
            public string? UNTYPE { get; set; }            // Unit type (THRM/HYDR/WIND)
            public string? HYDROT { get; set; }            // Hydro unit type (RUN/POND)
            public string? NUKE { get; set; }              // Nuclear unit flag
            public int? HLIMH { get; set; }                // Hard high limit (MW)
            public int? HLIML { get; set; }                // Hard low limit (MW)
            public int? EHL { get; set; }                  // Economic high limit
            public int? ELL { get; set; }                  // Economic low limit
            public double? RATEX { get; set; }             // Ramp rate (MW/min)
        }

        // Resource Scheduling - Additional Generator Data (SOGEN1 elements used by RS)
        public class RSGeneratorAdditionalData
        {
            public string? CGENUN { get; set; }           // Generator customer name
            public int? STRTOD { get; set; }               // Startup priority order (0=highest)
            public int? UMSTRT { get; set; }               // Maximum daily startups
            public string? STRTFG { get; set; }            // Startup constraints flag (Y/N)
            public string? CBBNM1 { get; set; }            // Regulated bus bar name
            public double? INETIM { get; set; }            // Inertia time constant (seconds)
            public string? RZONNM { get; set; }            // Reserve zone name
        }

        // Resource Scheduling - Cost Data (SOGTCD)
        public class RSCostData
        {
            public string? CGENUN { get; set; }           // Generator customer name
            
            // Startup Cost Parameters
            public string? SUCFL1 { get; set; }            // Startup cost function of downtime flag
            public double? HSUC00 { get; set; }            // Constant term of quadratic startup heat (MBtu)
            public double? LCOK00 { get; set; }            // Linear coefficient (MBtu/hour)
            public double? QCOK00 { get; set; }            // Quadratic coefficient (MBtu/hour²)
            public double? SUDAMG { get; set; }            // Fixed startup maintenance cost ($)
            
            // Startup Timing Parameters
            public int? HSUTI1 { get; set; }               // Hot startup off-line threshold (minutes)
            public int? CSUTI1 { get; set; }               // Cold startup off-line threshold (hours)
            public int? HSUTIM { get; set; }               // Hot startup time to min limit (minutes)
            public int? ISUTIM { get; set; }               // Intermediate startup time (minutes)
            public int? CSUTIM { get; set; }               // Cold startup time (minutes)
            
            // Unit Operating Constraints
            public int? MINUP1 { get; set; }               // Minimum on-line time (hours)
            public int? MAXUP1 { get; set; }               // Maximum on-line time (hours, 99999=unlimited)
            public int? MINDN1 { get; set; }               // Minimum off-line time (hours)
            
            // Cost and Performance
            public double? SHDCST { get; set; }            // Shutdown cost ($)
            public double? UNINM1 { get; set; }            // Incremental maintenance cost ($/MW)
            public double? UNPRM1 { get; set; }            // Heat rate performance factor (0-2)
            public double? PRFGE1 { get; set; }            // Preferred (economical) MW generation
        }

        // Resource Scheduling - Plant Data (SOPLNT)
        public class RSPlantData
        {
            public string? PLTNAM { get; set; }            // Plant name
            public int? MXNUST { get; set; }               // Max units to start within an hour
            public int? STINVL { get; set; }               // Min intervals between startups
            public List<string>? Units { get; set; }       // Units in this plant (for reference)
        }

        // Resource Scheduling - Fuel Data (SOFUEL)
        public class RSFuelData
        {
            public string? FUELNM { get; set; }            // Fuel name
            public int? FUELNB { get; set; }               // Fuel type number
            public double? FCOST { get; set; }             // Fuel cost ($/vol)
            public double? FCNTNT { get; set; }            // Fuel heat content (MBtu/vol)
            public double? NOXRAT { get; set; }            // NOx content per volume
            public double? SO2RAT { get; set; }            // SO2 content per volume
        }

        // STLF - Forecast Area Data (SONNLF)
        public class STLFForecastAreaData
        {
            // Area Identification
            public int? AREAIID { get; set; }              // Forecast area index (primary key)
            public string? AREANM { get; set; }            // Area name
            public string? AGCAID { get; set; }            // AGC control area name
            public string? APPSID { get; set; }            // Network application area name
            public int? PAREID { get; set; }               // Parent area ID (0 = no parent)
            public int? OPERID { get; set; }               // DBG option (0=no gen, 1=gen, 2=delete)
            
            // Load Collection Points
            public string? LSUBNM { get; set; }            // Substation for load collection
            public string? LPNTNM { get; set; }            // Point name for load collection
            public string? LPNTTY { get; set; }            // Point type for load collection
            
            // Temperature Collection
            public string? TSUBUN { get; set; }            // Substation for temperature
            public string? TPNTNM { get; set; }            // Point name for temperature
            public string? TPNTTY { get; set; }            // Point type for temperature
            
            // Temperature 2 Collection
            public string? T2SUBUN { get; set; }           // Substation for temperature 2
            public string? T2PNTN { get; set; }            // Point name for temperature 2
            public string? T2PNTY { get; set; }            // Point type for temperature 2
            
            // Humidity Collection
            public string? HSUBNM { get; set; }            // Substation for humidity
            public string? HPNTNM { get; set; }            // Point name for humidity
            public string? HPNTTY { get; set; }            // Point type for humidity
            
            // Cloud Cover Collection
            public string? CSUBNM { get; set; }            // Substation for cloud cover
            public string? CPNTNM { get; set; }            // Point name for cloud cover
            public string? CPNTTY { get; set; }            // Point type for cloud cover
            
            // Wind Speed Collection
            public string? WSUBMM { get; set; }            // Substation for wind speed
            public string? WPNTNM { get; set; }            // Point name for wind speed
            public string? WPNTTY { get; set; }            // Point type for wind speed
            
            // Wind Direction Collection
            public string? DSUBNM { get; set; }            // Substation for wind direction
            public string? DPNTNM { get; set; }            // Point name for wind direction
            public string? DPNTTY { get; set; }            // Point type for wind direction
            
            // Dew Point Collection
            public string? DWSUBN { get; set; }            // Substation for dew point
            public string? DWPNTN { get; set; }            // Point name for dew point
            public string? DWPNTY { get; set; }            // Point type for dew point
            
            // Heat Index Collection
            public string? HISUBN { get; set; }            // Substation for heat index
            public string? HIPNTN { get; set; }            // Point name for heat index
            public string? HIPNTY { get; set; }            // Point type for heat index
            
            // Wind Chill Collection
            public string? WCSUBN { get; set; }            // Substation for wind chill
            public string? WCPNTN { get; set; }            // Point name for wind chill
            public string? WCPNTY { get; set; }            // Point type for wind chill
            
            // Light Factor Collection
            public string? LFSUBN { get; set; }            // Substation for light factor
            public string? LFPNTN { get; set; }            // Point name for light factor
            public string? LFPNTY { get; set; }            // Point type for light factor
            
            // Precipitation Collection
            public string? PSUBNM { get; set; }            // Substation for precipitation
            public string? PPNTNM { get; set; }            // Point name for precipitation
            public string? PPNTTY { get; set; }            // Point type for precipitation
        }

        // STLF - Historical Data Structure
        public class STLFHistoricalData
        {
            public List<STLFHistoricalRecord>? Records { get; set; }
        }

        public class STLFHistoricalRecord
        {
            // Required Fields
            public int? Month { get; set; }                 // 01-12
            public int? Day { get; set; }                   // 01-31
            public int? Year { get; set; }                  // 2-digit year (95, 96, etc.)
            public int? Hour { get; set; }                  // 00-23
            public int? DayOfWeek { get; set; }             // 1=Sunday to 7=Saturday
            public int? DayOfYear { get; set; }             // 001-366
            public double? Load { get; set; }               // System load in MW
            public double? Temperature { get; set; }        // Temperature (°F or °C)
            public int? SpecialDayID { get; set; }          // 0=normal, 1=holiday
            
            // Optional Weather Fields
            public double? Humidity { get; set; }           // Relative humidity (%)
            public double? CloudCover { get; set; }         // Cloud coverage (%)
            public double? WindSpeed { get; set; }          // Wind speed
            public double? WindDirection { get; set; }      // Wind direction (degrees)
            public double? Temperature2 { get; set; }       // Second temperature reading
            public double? DewPoint { get; set; }           // Dew point temperature
            public double? HeatIndex { get; set; }          // Heat index
            public double? WindChillFactor { get; set; }    // Wind chill temperature
            public double? LightFactor { get; set; }        // Light intensity factor
            public double? Precipitation { get; set; }      // Precipitation amount
        }

        // Supporting Data Structure References
        public class SupportingDataReference
        {
            public string? StructureName { get; set; }
            public string? Description { get; set; }
            public string? KeyElement { get; set; }
            public string? UsedBy { get; set; }
            public List<string>? Elements { get; set; }
        }

        // Startup Cost Calculation Helper
        public class StartupCostCalculator
        {
            public static double CalculateStartupFuel(int downtimeHours, RSCostData costData)
            {
                // U = A + B*t + C*t²
                double fuel = costData.HSUC00 ?? 0;
                fuel += (costData.LCOK00 ?? 0) * downtimeHours;
                fuel += (costData.QCOK00 ?? 0) * downtimeHours * downtimeHours;
                return fuel;
            }

            public static string GetStartupType(int downtimeHours, RSCostData costData)
            {
                if (downtimeHours <= ((costData.HSUTI1 ?? 0) / 60.0))
                    return "Hot Startup";
                else if (downtimeHours < (costData.CSUTI1 ?? 0))
                    return "Intermediate Startup";
                else
                    return "Cold Startup";
            }

            public static int GetStartupTime(int downtimeHours, RSCostData costData)
            {
                if (downtimeHours <= ((costData.HSUTI1 ?? 0) / 60.0))
                    return costData.HSUTIM ?? 0;
                else if (downtimeHours < (costData.CSUTI1 ?? 0))
                    return costData.ISUTIM ?? 0;
                else
                    return costData.CSUTIM ?? 0;
            }
        }
    }
}