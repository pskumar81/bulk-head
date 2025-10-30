using System;

namespace MutualFundOrderManagement.Common
{
    /// <summary>
    /// Common constants and configuration values used across all services
    /// </summary>
    public static class Constants
    {
        public const string OrderProcessingServiceName = "OrderProcessingService";
        public const string PortfolioManagementServiceName = "PortfolioManagementService";
        public const string ComplianceServiceName = "ComplianceService";
        public const string SettlementServiceName = "SettlementService";
        public const string NotificationServiceName = "NotificationService";

        public static class BulkHeadSettings
        {
            public const int OrderProcessingMaxConcurrency = 20;
            public const int PortfolioManagementMaxConcurrency = 15;
            public const int ComplianceMaxConcurrency = 10;
            public const int SettlementMaxConcurrency = 8;
            public const int NotificationMaxConcurrency = 25;
        }

        public static class ServicePorts
        {
            public const int OrderProcessing = 5001;
            public const int PortfolioManagement = 5002;
            public const int Compliance = 5003;
            public const int Settlement = 5004;
            public const int Notification = 5005;
        }
    }
}
