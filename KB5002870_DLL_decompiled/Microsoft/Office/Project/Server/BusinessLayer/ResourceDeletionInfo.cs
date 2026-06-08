using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourceDeletionInfo
{
	public Guid RES_UID { get; set; }

	public int DELETED_REV_COUNTER { get; set; }
}
