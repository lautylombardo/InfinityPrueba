using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pfr.poc.Application.Common.Interfaces
{
    public interface IConfigurationServices 
    {
        public int PriorityLevel();

        public string ApplicationName { get; set; }
        public int Version { get; set; }

    }
}
