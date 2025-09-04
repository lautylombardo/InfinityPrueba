using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cfotech.InfinityWizard.Infrastructure.Constants
{
    public static class ModelConstants
    {
        public const string ORGANIZATION_TAG_VIP = "VIP";

        public const string OPERATIONAL_STATUS_ACTIVE = "ACTIVE";
        public const string OPERATIONAL_STATUS_SUSPENDED = "SUSPENDED";
        public const string OPERATIONAL_STATUS_CLOSED = "CLOSED";

        public const string INTEGRATION_TYPE_N8N = "N8N";
        public const string INTEGRATION_TYPE_FLOWISE = "FLOWISE";
        public const string INTEGRATION_TYPE_lANGFUSE = "LANGFUSE";

        public const string TASK_STATUS_PENDING = "PENDING";
        public const string TASK_STATUS_IN_PROGRESS = "IN_PROGRESS";
        public const string TASK_STATUS_COMPLETED = "COMPLETED";
        public const string TASK_STATUS_FAILED = "FAILED";

        public const string RESOURCE_LOGO = "TENANT_LOGO";
        public const string RESOURCE_MAIN_COLOR = "#007bff";
        public const string RESOURCE_SECONDARY_COLOR = "#6c757d";
        public const string RESOURCE_TEXT_COLOR = "#333333";

        public const string PERMISSION_FULL_ACCESS = "FULL_ACCESS";
        public const string PERMISSION_BACK_OFFICE = "BACK_OFFICE";
    }
}
