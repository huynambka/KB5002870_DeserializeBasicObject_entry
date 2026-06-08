using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class RoleAssignmentXExport : SqlExport
{
	internal enum OrdExportRoleAssignmentX
	{
		EventType,
		OperationCode,
		WebId,
		ScopeId,
		RoleDefWebId,
		RoleDefWebUrl,
		ObjectId,
		ObjectType,
		ObjectUrl,
		AnonymousPermMask,
		RoleName,
		GroupId,
		GroupTitle,
		UserId,
		UserLogin
	}

	public RoleAssignmentXExport(ExportStreamingContext context, ExportObject eo, SPSite site, Guid webid, XmlTextWriter xw)
		: base(context, eo, site, webid, xw, "RoleAssignmentX")
	{
	}

	public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
	{
		if (!base.ShouldRun(settings, context))
		{
			return false;
		}
		bool result = false;
		try
		{
			SPWeb sPWeb = base.Site.OpenWeb(base.WebId);
			result = SecurityCheck.OnRoleExport(context, sPWeb);
			sPWeb.Dispose();
		}
		catch
		{
		}
		return result;
	}

	public override SPSqlCommand SetupSqlQuery(ExportStreamingContext context, ExportObject eo)
	{
		return SPStoredProceduresContent.proc_DeplExportRoleAssignmentX(base.Site.ID, eo.EventTime, eo.ChangeLogId);
	}

	public override void ProcessElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
	{
		string text = reader.GetString(8);
		context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleAssignmentImportExport", SPResource.GetString("Exporting"), text));
		xw.WriteAttributeString("Operation", SecurityObjectSerializer.EventTypeNameFromEventTypeCode(reader.GetInt32(0)));
		xw.WriteAttributeString("OperationCode", reader.GetInt32(1).ToString(CultureInfo.InvariantCulture));
		xw.WriteAttributeString("ScopeId", reader.GetGuid(3).ToString());
		xw.WriteAttributeString("RoleDefWebId", reader.GetGuid(4).ToString());
		xw.WriteAttributeString("RoleDefWebUrl", reader.GetString(5));
		xw.WriteAttributeString("ObjectId", reader.GetGuid(6).ToString());
		xw.WriteAttributeString("ObjectType", reader.GetInt32(7).ToString(CultureInfo.InvariantCulture));
		xw.WriteAttributeString("ObjectUrl", text);
		xw.WriteAttributeString("AnonymousPermMask", reader.GetInt64(9).ToString(CultureInfo.InvariantCulture));
		if (!reader.IsDBNull(10))
		{
			xw.WriteAttributeString("RoleName", reader.GetString(10));
		}
		if (!reader.IsDBNull(13))
		{
			xw.WriteAttributeString("UserLogin", reader.GetString(14));
		}
		else if (!reader.IsDBNull(12))
		{
			xw.WriteAttributeString("GroupTitle", reader.GetString(12));
		}
	}
}
