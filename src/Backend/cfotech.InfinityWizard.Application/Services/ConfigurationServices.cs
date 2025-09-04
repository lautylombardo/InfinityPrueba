using cfotech.InfinityWizard.Application.Services.Abstract;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using pfr.poc.Application.Common.Interfaces;

namespace pfr.poc.Application.Services
{
    public class ConfigurationServices : AbstractServices<ConfigurationServices>, IConfigurationServices
    {
        private IConfiguration? _configuration;

        public ConfigurationServices(ILogger<ConfigurationServices> logger, IConfiguration Configuration) : base(null,null,logger)
        {
            if (this._configuration == null)
                this._configuration = Configuration;
        }

        public int PriorityLevel() {
            string? str = _configuration.GetSection("Priority:Level").Get<string>();
            int result = 0;
            if (str != null)
            {
                Int32.TryParse(str, out result);
            }
            return result;
        }

        public string ApplicationName { get; set; } = String.Empty;
        public int Version { get; set; } = 1;


    }
}
