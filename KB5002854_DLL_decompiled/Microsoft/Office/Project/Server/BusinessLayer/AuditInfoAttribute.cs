using System;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class AuditInfoAttribute : Attribute
{
	public bool ShouldAddAuditing;

	public SharePointAuditOperation Operation;

	public ProjectEntity Entity;

	public ProjectAction Action;

	public AuditInfoAttribute(SharePointAuditOperation operation, ProjectEntity entity, ProjectAction action)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ShouldAddAuditing = true;
		Entity = entity;
		Operation = operation;
		Action = action;
	}

	public AuditInfoAttribute(NoAuditReason reason, string explanation)
	{
		ShouldAddAuditing = false;
	}
}
