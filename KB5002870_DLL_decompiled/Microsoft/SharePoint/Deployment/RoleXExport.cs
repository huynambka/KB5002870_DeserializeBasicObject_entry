using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class RoleXExport : SqlExport
{
	internal enum OrdExportRoleX
	{
		EventType,
		OperationCode,
		Guid0,
		Int0,
		WebId,
		WebUrl,
		RoleId,
		RoleTitle,
		DeletedRoleTitle,
		RoleDescription,
		RolePermMask,
		RoleHidden,
		RoleOrder,
		RoleType,
		UserId,
		UserLogin
	}

	public RoleXExport(ExportStreamingContext context, ExportObject eo, SPSite site, Guid webid, XmlTextWriter xw)
		: base(context, eo, site, webid, xw, "RoleX")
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
		return SPStoredProceduresContent.proc_DeplExportRoleX(base.Site.ID, eo.EventTime, eo.ChangeLogId);
	}

	public override void ProcessElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
	{
		xw.WriteAttributeString("Operation", SecurityObjectSerializer.EventTypeNameFromEventTypeCode(reader.GetInt32(0)));
		xw.WriteAttributeString("OperationCode", reader.GetInt32(1).ToString(CultureInfo.InvariantCulture));
		xw.WriteAttributeString("WebId", reader.GetGuid(4).ToString());
		xw.WriteAttributeString("WebUrl", reader.GetString(5));
		if (!reader.IsDBNull(6))
		{
			string text = reader.GetString(7);
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleImportExport", SPResource.GetString("Exporting"), text));
			xw.WriteAttributeString("RoleId", reader.GetInt32(6).ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("Title", text);
			if (!reader.IsDBNull(9))
			{
				xw.WriteAttributeString("Description", reader.GetString(9));
			}
			xw.WriteAttributeString("PermMask", reader.GetInt64(10).ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("Hidden", XmlConvert.ToString(reader.GetBoolean(11)));
			xw.WriteAttributeString("RoleOrder", reader.GetInt32(12).ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("Type", reader.GetByte(13).ToString(CultureInfo.InvariantCulture));
			if (!reader.IsDBNull(14))
			{
				xw.WriteAttributeString("UserId", reader.GetInt32(14).ToString(CultureInfo.InvariantCulture));
				xw.WriteAttributeString("UserLogin", reader.GetString(15));
			}
		}
		else if (!reader.IsDBNull(8))
		{
			string text2 = reader.GetString(8);
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleImportExport", SPResource.GetString("Exporting"), text2));
			xw.WriteAttributeString("Title", text2);
		}
	}
}
