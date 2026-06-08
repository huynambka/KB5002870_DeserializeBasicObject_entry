using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Query;

public class DatacenterInfoProvider : IDatacenterInfoProvider
{
	private string datacenterEnvironment = string.Empty;

	private Constants.RedirectionInfo.RequestType EndpointType;

	public DatacenterInfoProvider(Constants.RedirectionInfo.RequestType endpointType, string environment)
	{
		datacenterEnvironment = environment;
		EndpointType = endpointType;
	}

	public DatacenterInfoProvider(Constants.RedirectionInfo.RequestType endpointType)
	{
		EndpointType = endpointType;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			ULS.SendTraceTag(36313046u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SPFarm.Local is not initialized.");
			throw new ArgumentNullException("SPFarm.Local is null");
		}
		string value = local.InitializationSettings.GetValue<string>("Deployment_TargetEnvironment");
		ULS.SendTraceTag(36313047u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "EnvironmentProperty has value {0}.", value);
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentNullException("EnvironmentProperty has value null/empty");
		}
		if (!string.Equals(value, "DataCenter", StringComparison.OrdinalIgnoreCase))
		{
			datacenterEnvironment = "test";
			ULS.SendTraceTag(36313048u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "EnvironmentProperty is not {0}. Initialized environment to {1}.", "DataCenter", datacenterEnvironment);
			return;
		}
		string value2 = local.InitializationSettings.GetValue<string>("Deployment_TargetEnvironmentSubtype");
		ULS.SendTraceTag(36313049u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "EnvironmentSubTypeProperty has value {0}.", value2);
		if (string.IsNullOrWhiteSpace(value2))
		{
			throw new ArgumentNullException("EnvironmentSubTypeProperty has value null/empty.");
		}
		if (value2.StartsWith("EDog", StringComparison.OrdinalIgnoreCase) || value2.StartsWith("DDog", StringComparison.OrdinalIgnoreCase))
		{
			datacenterEnvironment = "test";
			ULS.SendTraceTag(36313050u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "EnvironmentSubTypeProperty corresponds to test environment. Initialized environment to {0}.", datacenterEnvironment);
		}
		else
		{
			datacenterEnvironment = "prod";
			ULS.SendTraceTag(36313051u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "EnvironmentSubTypeProperty corresponds to prod environment. Initialized environment to {0}.", datacenterEnvironment);
		}
	}

	public string GetDatacenterEnvironment()
	{
		return datacenterEnvironment;
	}

	public virtual string GetEndpointFqdn(string farmLabel)
	{
		string arg = string.Empty;
		string text = GetDatacenterEnvironment();
		if (!string.IsNullOrEmpty(text))
		{
			arg = string.Format(".{0}{1}", text, ".sponlinesearch.com");
		}
		return EndpointType switch
		{
			Constants.RedirectionInfo.RequestType.Admin => $"https://{farmLabel}-sa{arg}/api/chameleon", 
			Constants.RedirectionInfo.RequestType.Query => $"https://{farmLabel}{arg}/query", 
			_ => throw new InvalidOperationException("Missing implementation in GetEndpoint."), 
		};
	}
}
