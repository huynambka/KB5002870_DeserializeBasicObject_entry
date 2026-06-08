using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Analytics;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/09")]
[Flags]
public enum AnalyticsTenantSettingOptions
{
	None = 0,
	AnalyticsDisabled = 1,
	DoNotHashUserName = 2
}
