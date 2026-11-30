using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.AI.Configuration
{
    public sealed class AzureAIOptions
    {
        public const string SectionName = "AzureAI";

        public string ApiKey { get; set; } = string.Empty;

        public string Endpoint { get; set; } = string.Empty;

        public string DeploymentName { get; set; } = string.Empty;
    }
}