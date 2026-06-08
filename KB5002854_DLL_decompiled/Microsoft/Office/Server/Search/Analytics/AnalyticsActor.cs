using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Analytics;

[ClientCallableType(Name = "AnalyticsActor", ValueObject = true, ServerTypeId = "{BFA7B70A-DC33-4CD8-9E41-8933A46D86E7}", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/01")]
[Serializable]
public sealed class AnalyticsActor
{
	[ClientCallable]
	[DataMember]
	public string Id { get; set; }

	[ClientCallable]
	[DataMember]
	public Dictionary<string, string> Properties { get; set; }

	[ClientCallable]
	[DataMember]
	public Guid TenantId { get; set; }

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}", new object[3]
		{
			Id,
			JsonSerializer.ToJson(Properties),
			TenantId
		});
	}
}
