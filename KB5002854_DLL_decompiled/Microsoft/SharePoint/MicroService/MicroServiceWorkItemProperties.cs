using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.MicroService;

[ClientCallableType(ServerTypeId = "{F2E085ED-37B2-475C-A839-1E0535161589}", ValueObject = true)]
[DataContract]
internal class MicroServiceWorkItemProperties
{
	[ClientCallable]
	[DataMember(Name = "microserviceName")]
	internal string MicroServiceName { get; set; }

	[ClientCallable]
	[DataMember(Name = "requestType")]
	internal MicroServiceUtilities.RequestType RequestType { get; set; }

	[ClientCallable]
	[DataMember(Name = "apiPath")]
	internal string ApiPath { get; set; }

	[ClientCallable]
	[DataMember(Name = "httpHeaders")]
	internal Dictionary<string, string> HttpHeaders { get; set; }

	[ClientCallable]
	[DataMember(Name = "customProperties")]
	internal Dictionary<string, object> CustomProperties { get; set; }

	[DataMember(Name = "siteUrl")]
	internal string SiteUrl { get; set; }

	[DataMember(Name = "siteSubscriptionId")]
	internal Guid SiteSubscriptionId { get; set; }

	[DataMember(Name = "executionCount")]
	internal int ExecutionCount { get; set; }

	public MicroServiceWorkItemProperties()
	{
	}

	[ClientCallable]
	public MicroServiceWorkItemProperties(string microServiceName, MicroServiceUtilities.RequestType requestType, string apiPath, Dictionary<string, string> httpHeaders, Dictionary<string, object> customProperties = null)
	{
		if (string.IsNullOrEmpty(microServiceName))
		{
			throw new ArgumentNullException("microserviceName");
		}
		if (string.IsNullOrEmpty(apiPath))
		{
			throw new ArgumentNullException("apiPath");
		}
		if (httpHeaders == null)
		{
			httpHeaders = new Dictionary<string, string>();
		}
		MicroServiceName = microServiceName;
		RequestType = requestType;
		ApiPath = apiPath;
		HttpHeaders = httpHeaders;
		CustomProperties = customProperties;
		ExecutionCount = 0;
	}
}
