using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class GroupXExport : SqlExport
{
	internal enum OrdExportGroupX
	{
		EventType,
		Id,
		Title,
		Description,
		OwnerLogin,
		OwnerIsUser,
		UserId,
		UserLogin,
		RequestToJoinLeaveEmailSetting,
		Flags
	}

	public GroupXExport(ExportStreamingContext context, ExportObject eo, SPSite site, Guid webid, XmlTextWriter xw)
		: base(context, eo, site, webid, xw, "GroupX")
	{
	}

	public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
	{
		ExportObjectManager exportObjectManager = (ExportObjectManager)context.ObjectManager;
		if (exportObjectManager.ShouldExportGroupIncr())
		{
			return SecurityCheck.OnUserGroupExport(context);
		}
		return false;
	}

	public override SPSqlCommand SetupSqlQuery(ExportStreamingContext context, ExportObject eo)
	{
		return SPStoredProceduresContent.proc_DeplExportGroupX(base.Site.ID, eo.EventTime, eo.ChangeLogId);
	}

	public override void ProcessElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
	{
		int @int = reader.GetInt32(1);
		context.ObjectManager.AddUserGroupLookup(@int, bIsGroup: true);
		string text = reader.GetString(2);
		context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("GroupImportExport", SPResource.GetString("Exporting"), text));
		xw.WriteAttributeString("Operation", SecurityObjectSerializer.EventTypeNameFromEventTypeCode(reader.GetInt32(0)));
		xw.WriteAttributeString("Id", @int.ToString(CultureInfo.InvariantCulture));
		xw.WriteAttributeString("Name", text);
		if (!reader.IsDBNull(3))
		{
			xw.WriteAttributeString("Description", reader.GetString(3));
		}
		if (!reader.IsDBNull(4))
		{
			xw.WriteAttributeString("OwnerLogin", reader.GetString(4));
		}
		if (!reader.IsDBNull(5))
		{
			xw.WriteAttributeString("OwnerIsUser", XmlConvert.ToString(reader.GetBoolean(5)));
		}
		if (!reader.IsDBNull(6))
		{
			xw.WriteAttributeString("UserId", reader.GetInt32(6).ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("UserLogin", reader.GetString(7));
		}
		if (!reader.IsDBNull(8))
		{
			xw.WriteAttributeString("RequestToJoinLeaveEmailSetting", reader.GetString(8));
		}
		if (!reader.IsDBNull(9))
		{
			int int2 = reader.GetInt32(9);
			SecurityObjectSerializer.GroupFlagsToXmlAttributes(int2, xw);
		}
	}
}
