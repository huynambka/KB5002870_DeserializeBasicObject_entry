using System.Diagnostics.CodeAnalysis;

namespace Microsoft.AnalysisServices.AdomdServer;

[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue")]
public enum HierarchyOrigin
{
	UserHierarchy = 1,
	AttributeHierarchy,
	ParentChildHierarchy
}
