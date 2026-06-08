using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("0F483045-46CE-4e4f-82F4-2184B051D7B6")]
public enum DiscretizationMethod
{
	None,
	Automatic,
	EqualAreas,
	Clusters,
	[Browsable(false)]
	Thresholds,
	[Browsable(false)]
	UserDefined
}
