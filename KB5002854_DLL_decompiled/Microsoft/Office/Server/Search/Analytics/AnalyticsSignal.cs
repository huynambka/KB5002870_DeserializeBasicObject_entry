using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Analytics;

[ClientCallableType(Name = "AnalyticsSignal", ValueObject = true, ServerTypeId = "{03D155A7-C640-4808-8B1F-2ED8F2EFA0C1}", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/01")]
[Serializable]
public sealed class AnalyticsSignal
{
	[ClientCallable]
	[DataMember]
	public string Source { get; set; }

	[ClientCallable]
	[DataMember]
	public AnalyticsActor Actor { get; set; }

	[ClientCallable]
	[DataMember]
	public AnalyticsAction Action { get; set; }

	[ClientCallable]
	[DataMember]
	public AnalyticsItem Item { get; set; }

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}--{1}--{2}--{3}", Source, Actor, Action, Item);
	}
}
