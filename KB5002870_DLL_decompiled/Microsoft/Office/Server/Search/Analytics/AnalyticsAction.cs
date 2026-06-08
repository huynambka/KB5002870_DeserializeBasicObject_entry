using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Analytics;

[ClientCallableType(Name = "AnalyticsAction", ValueObject = true, ServerTypeId = "{E33F994E-78C2-4805-BEE3-69B61321A6D6}", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/01")]
[Serializable]
public sealed class AnalyticsAction
{
	[ClientCallable]
	[DataMember]
	public string ActionType { get; set; }

	[ClientCallable]
	[DataMember]
	public DateTime UserTime { get; set; }

	[ClientCallable]
	[DataMember]
	public DateTime ExpireTime { get; set; }

	[ClientCallable]
	[DataMember]
	public Dictionary<string, string> Properties { get; set; }

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}:{3}", ActionType, UserTime, ExpireTime, JsonSerializer.ToJson(Properties));
	}
}
