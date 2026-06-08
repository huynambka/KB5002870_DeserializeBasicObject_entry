using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Analytics;

[ClientCallableType(Name = "AnalyticsItem", ServerTypeId = "{9B80C698-4404-47FD-9415-C6163F162DBE}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/01")]
[Serializable]
public sealed class AnalyticsItem
{
	[ClientCallable]
	[DataMember]
	public string Id { get; set; }

	[ClientCallable]
	[DataMember]
	public Dictionary<string, string> Properties { get; set; }

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
		{
			Id,
			JsonSerializer.ToJson(Properties)
		});
	}
}
