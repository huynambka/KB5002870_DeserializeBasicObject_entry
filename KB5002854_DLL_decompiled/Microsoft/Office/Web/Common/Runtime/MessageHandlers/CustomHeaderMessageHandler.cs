using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using Microsoft.Office.ServiceInfrastructure.Runtime;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.Runtime.MessageHandlers;

public class CustomHeaderMessageHandler : MessageProcessingHandler
{
	private static readonly Lazy<Dictionary<string, string>> CustomHeaderDictionary = new Lazy<Dictionary<string, string>>(GetCustomHeaderDictionary, LazyThreadSafetyMode.PublicationOnly);

	private static string ResponseHeaderNames = string.Empty;

	private static Dictionary<string, string> GetCustomHeaderDictionary()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string empty = string.Empty;
		_ = string.Empty;
		empty = "ship";
		try
		{
			dictionary["X-OfficeCluster"] = Config.GetClusterSpecificValue("OsiServicePoolHostName", string.Empty);
			dictionary["X-OfficeEnvrionment"] = RuntimeSettings.Instance.CommonEnvironmentName.CurrentValue;
			dictionary["X-OfficeDeploymentTime"] = Config.GetClusterSpecificValue("OsiDeploymentTime", string.Empty);
			dictionary["X-OfficeServiceMoniker"] = Config.GetClusterSpecificValue("ServiceMoniker", string.Empty);
			dictionary["X-OfficeVersion"] = Config.BuildVersion;
			dictionary["X-OfficeFlavor"] = empty;
			dictionary["X-OfficeFE"] = ServiceInstanceFinder.MachineId;
		}
		catch (Exception ex)
		{
			Log.TraceTag(18744387u, (LogCategory)702, Log.Level.Error, "Exception encountered while retrieving attributes from Config and ServiceInstanceFinder with Exception: '{0}'.", ex);
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
		}
		return dictionary;
	}

	public static string GetResponseHeaderNames()
	{
		if (ResponseHeaderNames == string.Empty)
		{
			ResponseHeaderNames = string.Join(",", CustomHeaderDictionary.Value.Keys.ToArray());
		}
		return ResponseHeaderNames;
	}

	protected override HttpRequestMessage ProcessRequest(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return request;
	}

	protected override HttpResponseMessage ProcessResponse(HttpResponseMessage response, CancellationToken cancellationToken)
	{
		foreach (KeyValuePair<string, string> item in CustomHeaderDictionary.Value)
		{
			try
			{
				response.Headers.Add(item.Key, item.Value);
			}
			catch (Exception ex)
			{
				Log.TraceTag(18744388u, (LogCategory)702, Log.Level.Error, "Exception encountered while adding http response headers: '{0}'", ex);
				if (ExceptionUtils.IsFatalException(ex))
				{
					throw;
				}
			}
		}
		return response;
	}
}
