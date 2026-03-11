using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dashboard.ViewModels.ESA
{
    public class ESAGuideModel
    {
          // Properties for each ESA data structure
        public ESAFileDefinition? ESAFile { get; set; }
        public List<AccountDefinition>? Accounts { get; set; }
        public List<CalculationDefinition>? Calculations { get; set; }
        public List<ReportDefinition>? Reports { get; set; }
        public List<TransactionType>? TransactionTypes { get; set; }
        public List<InterchangeCompany>? InterchangeCompanies { get; set; }
        public TaggingData? Tagging { get; set; }
        public OASISConfiguration? OASIS { get; set; }

        public void OnGet()
        {
            // Initialize ESA File Definition
            ESAFile = new ESAFileDefinition
            {
                FileName = "ESA_MAIN",
                DataSource = "Network Manager",
                CollectionPeriod = 60,
                DelaySeconds = 0,
                FutureDays = 0,
                HistoryDays = 41,
                MaxWeeks = 8,
                MaxMonths = 3,
                MaxYears = 1,
                StartHour = 0,
                StartDay = 1,
                StartMonthDay = 1,
                StartYearMonth = 1
            };

            // Sample Account Definitions
            Accounts = new List<AccountDefinition>
            {
                new AccountDefinition
                {
                    AccountName = "TIE_001",
                    AccountType = "I",
                    FileID = 1,
                    AccountID = 1001,
                    Units = "MW",
                    Implemented = "Y",
                    
                    // Collection Configuration
                    ResourceID = "RTDB",
                    SubstationName = "SUB_MAIN",
                    PointName = "TIE_FLOW",
                    PointType = "ANLG",
                    
                    // Key-Based Collection
                    KeyDataStruct = "",
                    KeyElement = "",
                    KeyMode = 0,
                    EquipmentName = "",
                    
                    // Historian
                    HistorianTagName = "",
                    HistorianTagNo = 0,
                    
                    // Grouping Keys
                    DataGroup = "TIEL",
                    GenericFlag = "SINT",
                    GroupKey1 = "COMPANY_A",
                    GroupKey2 = "COMPANY_B",
                    
                    // Initialization
                    AutoInit = "DFLT",
                    DefaultValue = 0.0,
                    DefaultQuality = "N",
                    DataFormat = "ASIS",
                    
                    // Statistics
                    TotalsFreq = "DAY",
                    AverageFreq = "DAY",
                    MinMaxFreq = "DAY",
                    
                    // Schedule Flags
                    IsSchedule = "Y",
                    ToCompany = "COMPANY_B",
                    TransactionType = "FIRM_SALE",
                    NetInterchange = "Y",
                    Firm = "Y",
                    Interruptible = "N",
                    Reserve = "N",
                    Dynamic = "N",
                    Joint = "N",
                    Payback = "N",
                    Wheel = "N",
                    
                    // Calculation
                    CalcSequence = 0
                },
                
                new AccountDefinition
                {
                    AccountName = "GEN_001_OUTPUT",
                    AccountType = "I",
                    FileID = 1,
                    AccountID = 2001,
                    Units = "MW",
                    Implemented = "Y",
                    
                    ResourceID = "RTDB",
                    SubstationName = "SUB_GEN",
                    PointName = "GEN_MW",
                    PointType = "ANLG",
                    
                    DataGroup = "GENU",
                    GenericFlag = "THER",
                    GroupKey1 = "PLANT_A",
                    GroupKey2 = "UNIT_1",
                    
                    AutoInit = "DFLT",
                    DefaultValue = 0.0,
                    DefaultQuality = "N",
                    DataFormat = "ASIS",
                    
                    TotalsFreq = "DAY",
                    AverageFreq = "DAY",
                    MinMaxFreq = "DAY",
                    
                    IsSchedule = "N",
                    NetInterchange = "N",
                    Firm = "N",
                    Interruptible = "N",
                    Reserve = "N",
                    
                    CalcSequence = 0
                },
                
                new AccountDefinition
                {
                    AccountName = "TOTAL_GEN",
                    AccountType = "D",
                    FileID = 1,
                    AccountID = 3001,
                    Units = "MW",
                    Implemented = "Y",
                    
                    ResourceID = "NOT COLL",
                    
                    DataGroup = "GENU",
                    GenericFlag = "THER",
                    GroupKey1 = "TOTAL",
                    
                    AutoInit = "DFLT",
                    DefaultValue = 0.0,
                    DefaultQuality = "N",
                    DataFormat = "ASIS",
                    
                    TotalsFreq = "DAY",
                    AverageFreq = "DAY",
                    MinMaxFreq = "DAY",
                    
                    IsSchedule = "N",
                    NetInterchange = "N",
                    
                    CalcSequence = 1
                }
            };

            // Sample Calculation Definitions
            Calculations = new List<CalculationDefinition>
            {
                new CalculationDefinition
                {
                    DependentVariable = "TOTAL_GEN",
                    FileID = 1,
                    SequenceNo = 1,
                    Data1 = "GEN_001_OUTPUT",
                    Oper1 = "ADD",
                    Data2 = "GEN_002_OUTPUT",
                    Oper2 = "ADD",
                    Data3 = "GEN_003_OUTPUT",
                    Oper3 = "ADD",
                    Data4 = "",
                    Oper4 = ""
                },
                
                new CalculationDefinition
                {
                    DependentVariable = "ONPEAK_GEN",
                    FileID = 1,
                    SequenceNo = 1,
                    Data1 = "TOTAL_GEN",
                    Oper1 = "ADD1",
                    Data2 = "",
                    Oper2 = "",
                    Data3 = "",
                    Oper3 = "",
                    Data4 = "",
                    Oper4 = ""
                },
                
                new CalculationDefinition
                {
                    DependentVariable = "OFFPEAK_GEN",
                    FileID = 1,
                    SequenceNo = 1,
                    Data1 = "TOTAL_GEN",
                    Oper1 = "ADD0",
                    Data2 = "",
                    Oper2 = "",
                    Data3 = "",
                    Oper3 = "",
                    Data4 = "",
                    Oper4 = ""
                }
            };

            // Sample Report Definitions
            Reports = new List<ReportDefinition>
            {
                new ReportDefinition
                {
                    ReportFile = "esadly",
                    ReportName = "ESA Daily Report",
                    ReportType = "DAILY",
                    Active = "Y",
                    DestinationType = "PRINTER",
                    DestinationName = "lp1",
                    Copies = 1,
                    Param1 = "1",
                    Param2 = "",
                    Param3 = "100",
                    Param4 = ""
                },
                
                new ReportDefinition
                {
                    ReportFile = "esawk",
                    ReportName = "ESA Weekly Report",
                    ReportType = "WEEKLY",
                    Active = "Y",
                    DestinationType = "PRINTER",
                    DestinationName = "lp1",
                    Copies = 1,
                    Param1 = "1",
                    Param2 = "",
                    Param3 = "100",
                    Param4 = ""
                },
                
                new ReportDefinition
                {
                    ReportFile = "esamon",
                    ReportName = "ESA Monthly Report",
                    ReportType = "MONTHLY",
                    Active = "Y",
                    DestinationType = "FILE",
                    DestinationName = "/reports/esa_monthly.txt",
                    Copies = 1,
                    Param1 = "1",
                    Param2 = "",
                    Param3 = "100",
                    Param4 = ""
                },
                
                new ReportDefinition
                {
                    ReportFile = "esayr",
                    ReportName = "ESA Yearly Report",
                    ReportType = "YEARLY",
                    Active = "Y",
                    DestinationType = "FILE",
                    DestinationName = "/reports/esa_yearly.txt",
                    Copies = 1,
                    Param1 = "1",
                    Param2 = "",
                    Param3 = "100",
                    Param4 = ""
                }
            };

            // Sample Transaction Types
            TransactionTypes = new List<TransactionType>
            {
                new TransactionType
                {
                    TransactionTypeCode = "FIRM_SALE",
                    Firm = "Y",
                    Interruptible = "N",
                    Reserve = "Y",
                    NetInterchange = "Y",
                    Dynamic = "N",
                    Joint = "N",
                    Payback = "N",
                    Wheel = "N"
                },
                
                new TransactionType
                {
                    TransactionTypeCode = "FIRM_PURCHASE",
                    Firm = "Y",
                    Interruptible = "N",
                    Reserve = "Y",
                    NetInterchange = "Y",
                    Dynamic = "N",
                    Joint = "N",
                    Payback = "N",
                    Wheel = "N"
                },
                
                new TransactionType
                {
                    TransactionTypeCode = "INTER_SALE",
                    Firm = "N",
                    Interruptible = "Y",
                    Reserve = "Y",
                    NetInterchange = "N",
                    Dynamic = "N",
                    Joint = "N",
                    Payback = "N",
                    Wheel = "N"
                },
                
                new TransactionType
                {
                    TransactionTypeCode = "INTER_PURCHASE",
                    Firm = "N",
                    Interruptible = "Y",
                    Reserve = "Y",
                    NetInterchange = "N",
                    Dynamic = "N",
                    Joint = "N",
                    Payback = "N",
                    Wheel = "N"
                }
            };

            // Sample Interchange Companies
            InterchangeCompanies = new List<InterchangeCompany>
            {
                new InterchangeCompany
                {
                    CompanyName = "COMPANY_A",
                    ShortName = "COA",
                    ExternalAreaNo = 101
                },
                
                new InterchangeCompany
                {
                    CompanyName = "COMPANY_B",
                    ShortName = "COB",
                    ExternalAreaNo = 102
                },
                
                new InterchangeCompany
                {
                    CompanyName = "COMPANY_C",
                    ShortName = "COC",
                    ExternalAreaNo = 103
                }
            };

            // Sample Tagging Data
            Tagging = new TaggingData
            {
                ControlAreas = new List<ControlArea>
                {
                    new ControlArea
                    {
                        Code = "CA01",
                        Name = "Control Area 1",
                        Entity = "ENT1",
                        NERCID = 10001,
                        Region = "SERC",
                        SecurityCode = "SC01",
                        TagType = "CA",
                        BeginDate = "01-JAN-2024",
                        EndDate = "",
                        Contact24 = "John Doe",
                        Phone24 = "+1-555-123-4567",
                        Fax = "+1-555-123-4568",
                        AgentURL = "http://agent.ca1.com",
                        AuthorityURL = "http://auth.ca1.com",
                        ApprovalURL = "http://approve.ca1.com",
                        ForwardURL = ""
                    }
                },
                
                TransmissionProviders = new List<TransmissionProvider>
                {
                    new TransmissionProvider
                    {
                        Code = "TP01",
                        Name = "Transmission Provider 1",
                        Entity = "ENT1",
                        NERCID = 20001,
                        Region = "SERC",
                        SecurityCode = "SC01",
                        TagType = "TP",
                        BeginDate = "01-JAN-2024",
                        EndDate = "",
                        Contact24 = "Jane Smith",
                        Phone24 = "+1-555-987-6543",
                        Fax = "+1-555-987-6544",
                        AgentURL = "http://agent.tp1.com",
                        AuthorityURL = "http://auth.tp1.com",
                        ApprovalURL = "http://approve.tp1.com",
                        ForwardURL = ""
                    }
                },
                
                PurchasingSellingEntities = new List<PSEntity>
                {
                    new PSEntity
                    {
                        Code = "PSE001",
                        Name = "Power Seller Inc",
                        Entity = "ENT2",
                        NERCID = 30001,
                        Region = "SERC",
                        SecurityCode = "SC02",
                        TagType = "PSE",
                        BeginDate = "01-JAN-2024",
                        EndDate = "",
                        Contact24 = "Bob Johnson",
                        Phone24 = "+1-555-456-7890",
                        Fax = "+1-555-456-7891",
                        AgentURL = "http://agent.pse1.com",
                        AuthorityURL = "http://auth.pse1.com",
                        ApprovalURL = "http://approve.pse1.com",
                        ForwardURL = ""
                    }
                },
                
                Products = new List<Product>
                {
                    new Product { Sequence = 1, Code = "ENGY", Description = "Energy" },
                    new Product { Sequence = 2, Code = "CAP", Description = "Capacity" },
                    new Product { Sequence = 3, Code = "RES", Description = "Reserves" },
                    new Product { Sequence = 4, Code = "REG", Description = "Regulation" }
                }
            };

            // Sample OASIS Configuration
            OASIS = new OASISConfiguration
            {
                PrimaryProviderCode = "EKPC",
                PrimaryProviderDUNS = 960307197,
                RegionCode = "E",
                BaseURL = "http://oasisdev.ecar.org:488/OASIS/EKPC/data",
                PrimaryGateway = "ekpcmmi1",
                BackupGateway = "ekpcmni2",
                Version = 1.3,
                TimeZone = "ES",
                OutputFormat = "data",
                
                PostTemplate = "transpost",
                UpdateTemplate = "transupdate",
                PollTemplate = "transstatus",
                
                InputPostFile = "data/TCPOST.TXT",
                InputUpdateFile = "data/TCUPDATE.TXT",
                QueryPollFile = "data/TRPOLL.TXT",
                ResponsePostFile = "data/RESPONSE_POST.TXT",
                ResponseUpdateFile = "data/RESPONSE_UPDATE.TXT",
                ResponsePollFile = "data/TRESPONSE.TXT"
            };
        }

        // ==================== Nested Classes ====================

        public class ESAFileDefinition
        {
            // Basic File Information
            public string? FileName { get; set; }
            public string? DataSource { get; set; }
            
            // Collection Settings
            public int? CollectionPeriod { get; set; }  // minutes
            public int? DelaySeconds { get; set; }
            
            // Retention Periods
            public int? FutureDays { get; set; }
            public int? HistoryDays { get; set; }
            public int? MaxWeeks { get; set; }
            public int? MaxMonths { get; set; }
            public int? MaxYears { get; set; }
            
            // Accounting Period Start Times
            public int? StartHour { get; set; }        // hour of day
            public int? StartDay { get; set; }          // day of week (1=Sunday)
            public int? StartMonthDay { get; set; }     // day of month
            public int? StartYearMonth { get; set; }    // month of year
        }

        public class AccountDefinition
        {
            // Basic Information
            public string? AccountName { get; set; }
            public string? AccountType { get; set; }    // I = Independent, D = Dependent
            public int? FileID { get; set; }
            public int? AccountID { get; set; }
            public string? Units { get; set; }
            public string? Implemented { get; set; }    // Y/N

            // Collection Configuration
            public string? ResourceID { get; set; }     // NOT COLL, IDBMS, RTDB, RTDBSTUF, HIST
            public string? SubstationName { get; set; }
            public string? PointName { get; set; }
            public string? PointType { get; set; }      // ACCU, ANLG, STAT
            public string? DataStruct { get; set; }
            public string? ElementName { get; set; }
            public int? DataStructMode { get; set; }
            public int? DataStructBank { get; set; }
            public string? BankFlag { get; set; }       // ABSO, RELA
            public int? RecordNo { get; set; }

            // Key-Based Collection
            public string? KeyDataStruct { get; set; }
            public string? KeyElement { get; set; }
            public int? KeyMode { get; set; }
            public string? EquipmentName { get; set; }

            // Historian Collection
            public string? HistorianTagName { get; set; }
            public int? HistorianTagNo { get; set; }

            // Grouping Keys
            public string? DataGroup { get; set; }      // ACCU, ANLG, STAT, GENU, TIEL, IDBD
            public string? GenericFlag { get; set; }    // THER, HYDR, INTL, BDLD, INTG, EXTG, SINT, AINT
            public string? GroupKey1 { get; set; }
            public string? GroupKey2 { get; set; }

            // Initialization and Storage
            public string? AutoInit { get; set; }       // DFLT, DAY, WEEK
            public double? DefaultValue { get; set; }
            public string? DefaultQuality { get; set; } // A,B,C,M,N,O,P,Q
            public string? DataFormat { get; set; }     // ASIS, ROUN, TRUN

            // Statistical Calculations
            public string? TotalsFreq { get; set; }     // NONE, DAY, WEEK, MON, YEAR
            public string? AverageFreq { get; set; }    // NONE, DAY, WEEK, MON, YEAR
            public string? MinMaxFreq { get; set; }     // NONE, DAY, WEEK, MON, YEAR

            // Schedule Account Flags
            public string? IsSchedule { get; set; }     // Y/N
            public string? ToCompany { get; set; }
            public string? TransactionType { get; set; }
            public string? NetInterchange { get; set; } // Y/N
            public string? Firm { get; set; }           // Y/N
            public string? Interruptible { get; set; }  // Y/N
            public string? Reserve { get; set; }        // Y/N
            public string? Dynamic { get; set; }        // Y/N - Not implemented
            public string? Joint { get; set; }          // Y/N - Not implemented
            public string? Payback { get; set; }        // Y/N - Not implemented
            public string? Wheel { get; set; }          // Y/N - Not implemented

            // Calculation Configuration (for dependent accounts)
            public int? CalcSequence { get; set; }
        }

        public class CalculationDefinition
        {
            public string? DependentVariable { get; set; }
            public int? FileID { get; set; }
            public int? SequenceNo { get; set; }        // DEPVNO
            
            public string? Data1 { get; set; }
            public string? Oper1 { get; set; }
            
            public string? Data2 { get; set; }
            public string? Oper2 { get; set; }
            
            public string? Data3 { get; set; }
            public string? Oper3 { get; set; }
            
            public string? Data4 { get; set; }
            public string? Oper4 { get; set; }
        }

        public class ReportDefinition
        {
            public string? ReportFile { get; set; }     // REPFIL
            public string? ReportName { get; set; }     // REPNAM
            public string? ReportType { get; set; }     // DAILY, WEEKLY, MONTHLY, YEARLY
            public string? Active { get; set; }         // Y/N
            public string? DestinationType { get; set; } // PRINTER, SCREEN, FILE
            public string? DestinationName { get; set; } // DESNAM
            public int? Copies { get; set; }
            
            // User Parameters
            public string? Param1 { get; set; }
            public string? Param2 { get; set; }
            public string? Param3 { get; set; }
            public string? Param4 { get; set; }
        }

        public class TransactionType
        {
            public string? TransactionTypeCode { get; set; } // TRTYPE
            public string? Firm { get; set; }          // Y/N
            public string? Interruptible { get; set; } // Y/N
            public string? Reserve { get; set; }       // Y/N
            public string? NetInterchange { get; set; } // Y/N
            public string? Dynamic { get; set; }       // Y/N - Not implemented
            public string? Joint { get; set; }         // Y/N - Not implemented
            public string? Payback { get; set; }       // Y/N - Not implemented
            public string? Wheel { get; set; }         // Y/N - Not implemented
        }

        public class InterchangeCompany
        {
            public string? CompanyName { get; set; }   // CONAME
            public string? ShortName { get; set; }     // ACONAM
            public int? ExternalAreaNo { get; set; }   // EXANO
        }

        public class TaggingData
        {
            public List<ControlArea>? ControlAreas { get; set; }
            public List<TransmissionProvider>? TransmissionProviders { get; set; }
            public List<PSEntity>? PurchasingSellingEntities { get; set; }
            public List<Product>? Products { get; set; }
        }

        public class ControlArea
        {
            public string? Code { get; set; }
            public string? Name { get; set; }
            public string? Entity { get; set; }
            public int? NERCID { get; set; }
            public string? Region { get; set; }
            public string? SecurityCode { get; set; }
            public string? TagType { get; set; }
            public string? BeginDate { get; set; }
            public string? EndDate { get; set; }
            public string? Contact24 { get; set; }
            public string? Phone24 { get; set; }
            public string? Fax { get; set; }
            public string? AgentURL { get; set; }
            public string? AuthorityURL { get; set; }
            public string? ApprovalURL { get; set; }
            public string? ForwardURL { get; set; }
        }

        public class TransmissionProvider
        {
            public string? Code { get; set; }
            public string? Name { get; set; }
            public string? Entity { get; set; }
            public int? NERCID { get; set; }
            public string? Region { get; set; }
            public string? SecurityCode { get; set; }
            public string? TagType { get; set; }
            public string? BeginDate { get; set; }
            public string? EndDate { get; set; }
            public string? Contact24 { get; set; }
            public string? Phone24 { get; set; }
            public string? Fax { get; set; }
            public string? AgentURL { get; set; }
            public string? AuthorityURL { get; set; }
            public string? ApprovalURL { get; set; }
            public string? ForwardURL { get; set; }
        }

        public class PSEntity
        {
            public string? Code { get; set; }
            public string? Name { get; set; }
            public string? Entity { get; set; }
            public int? NERCID { get; set; }
            public string? Region { get; set; }
            public string? SecurityCode { get; set; }
            public string? TagType { get; set; }
            public string? BeginDate { get; set; }
            public string? EndDate { get; set; }
            public string? Contact24 { get; set; }
            public string? Phone24 { get; set; }
            public string? Fax { get; set; }
            public string? AgentURL { get; set; }
            public string? AuthorityURL { get; set; }
            public string? ApprovalURL { get; set; }
            public string? ForwardURL { get; set; }
        }

        public class Product
        {
            public int? Sequence { get; set; }
            public string? Code { get; set; }
            public string? Description { get; set; }
        }

        public class OASISConfiguration
        {
            // Provider Information
            public string? PrimaryProviderCode { get; set; }
            public int? PrimaryProviderDUNS { get; set; }
            public string? RegionCode { get; set; }
            
            // Connection Information
            public string? BaseURL { get; set; }
            public string? PrimaryGateway { get; set; }
            public string? BackupGateway { get; set; }
            
            // Version and Format
            public double? Version { get; set; }
            public string? TimeZone { get; set; }
            public string? OutputFormat { get; set; }
            
            // Templates
            public string? PostTemplate { get; set; }
            public string? UpdateTemplate { get; set; }
            public string? PollTemplate { get; set; }
            
            // Input Files
            public string? InputPostFile { get; set; }
            public string? InputUpdateFile { get; set; }
            public string? QueryPollFile { get; set; }
            
            // Response Files
            public string? ResponsePostFile { get; set; }
            public string? ResponseUpdateFile { get; set; }
            public string? ResponsePollFile { get; set; }
            
            // Optional Fields
            public string? OptionalCode { get; set; }
            public string? SpareCode { get; set; }
        }
    }
}