using System;

namespace Microsoft.Office.Project.Server.Utility;

public class JSGridViewPropertyGroup : JSGridPropertyGroup
{
	[PWAProperty(PersistenceType.IfChanged)]
	public Guid ViewUid { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public Guid DefaultViewUid { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public string ViewType { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public Guid TSProjectUid { get; set; }
}
