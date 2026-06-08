using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Project.Server.Utility;

internal static class AuditLogger
{
	internal static void LogAudit(IPlatformContext context, SharePointAuditOperation operation, ProjectEntity? type = null, ProjectAction? action = null, Dictionary<string, string> props = null)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (context.InQueue)
			{
				context.Error.SendTraceTag(36823626u, ULSCat.msoulscat_PS_ProjectServerAnalytics, ULSTraceLevel.Monitorable, "LogAudit called from queue service - this will not log correctly. Operation: {0}, type: {1}, action: {2}", operation, type, action);
			}
			LogAudit(context, context.ContextInfo, operation, type, action, props);
		}
		catch (Exception exception)
		{
			context.Error.SendExceptionTag(36708433u, ULSCat.msoulscat_PS_ProjectServerAnalytics, exception, "Exception while logging audit event. Operation: {0}, type: {1}, action: {2}", operation, type, action);
		}
	}

	internal static void LogAudit(IPJContext context, IPSContextInfoInternal contextInfo, SharePointAuditOperation operation, ProjectEntity? type = null, ProjectAction? action = null, Dictionary<string, string> props = null)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (Flighting.IsFlightEnabled(context, ExpFeatureId.ProjectServer_Auditing))
		{
			Guid? delegateGuid = ((contextInfo.DelegateGuid == Guid.Empty) ? ((Guid?)null) : new Guid?(contextInfo.DelegateGuid));
			LogAudit(((object)operation).ToString(), type.HasValue ? type.ToString() : null, action.HasValue ? action.ToString() : null, delegateGuid, props);
		}
	}

	private static void LogAudit(string operation, string type, string action, Guid? delegateGuid, Dictionary<string, string> props)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ProjectAuditRecord val = new ProjectAuditRecord();
		((BaseAuditRecord)val).Operation = operation;
		val.Entity = type;
		val.Action = action;
		val.OnBehalfOfResId = delegateGuid;
		((SharePointBaseAuditRecord)val).ItemType = ((object)(ItemType)12).ToString();
		((SharePointBaseAuditRecord)val).EventSource = ((object)(EventSource)2).ToString();
		ProjectAuditRecord val2 = val;
		if (props != null)
		{
			val2.ExtendedProperties = props.Select(delegate(KeyValuePair<string, string> kvp)
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Expected O, but got Unknown
				NameValuePair val3 = new NameValuePair();
				val3.Name = kvp.Key;
				val3.Value = kvp.Value;
				return val3;
			}).ToList();
		}
		SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val2);
	}
}
