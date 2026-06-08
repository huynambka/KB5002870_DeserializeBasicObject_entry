using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class MyWorkViewPropertyGroup : ViewPropertyGroup
{
	[PWAProperty(PersistenceType.IfChanged)]
	public PredefinedFilterTypes PredefinedFilter { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public int DefaultLayout { get; set; }
}
