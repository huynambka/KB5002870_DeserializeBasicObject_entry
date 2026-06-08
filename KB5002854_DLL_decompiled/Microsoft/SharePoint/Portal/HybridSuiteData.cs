using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.Online.BOX.Shell.Hybrid;

namespace Microsoft.SharePoint.Portal;

[DataContract(Name = "HybridSuiteData")]
[DebuggerStepThrough]
internal class HybridSuiteData
{
	[DataMember]
	public bool DoNotCache { get; set; }

	[DataMember]
	public NavBarDataHybrid NavBarData { get; set; }

	[DataMember]
	public int SPSuiteVersion { get; set; }

	[DataMember]
	public string CssUrl { get; set; }

	[DataMember]
	public string JsUrl { get; set; }
}
