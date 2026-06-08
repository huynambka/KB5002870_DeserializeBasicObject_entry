using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class UserXExport : SqlExport
{
	internal enum OrdExportUserX
	{
		EventType,
		Id,
		Title,
		Login,
		Email,
		Notes,
		IsDomainGroup,
		IsSiteAdmin,
		SystemId,
		MobilePhone,
		Flags
	}

	public UserXExport(ExportStreamingContext context, ExportObject eo, SPSite site, Guid webid, XmlTextWriter xw)
		: base(context, eo, site, webid, xw, "UserX")
	{
	}

	public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
	{
		ExportObjectManager exportObjectManager = (ExportObjectManager)context.ObjectManager;
		if (exportObjectManager.ShouldExportUserIncr())
		{
			return SecurityCheck.OnUserGroupExport(context);
		}
		return false;
	}

	public override SPSqlCommand SetupSqlQuery(ExportStreamingContext context, ExportObject eo)
	{
		return SPStoredProceduresContent.proc_DeplExportUserX(base.Site.ID, eo.EventTime, eo.ChangeLogId);
	}

	public override void ProcessElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
	{
		int @int = reader.GetInt32(1);
		context.ObjectManager.AddUserGroupLookup(@int, bIsGroup: false);
		xw.WriteAttributeString("Operation", SecurityObjectSerializer.EventTypeNameFromEventTypeCode(reader.GetInt32(0)));
		xw.WriteAttributeString("Id", @int.ToString(CultureInfo.InvariantCulture));
		xw.WriteAttributeString("Name", reader.GetString(2));
		xw.WriteAttributeString("Login", reader.GetString(3));
		xw.WriteAttributeString("Email", reader.GetString(4));
		xw.WriteAttributeString("IsDomainGroup", XmlConvert.ToString(reader.GetBoolean(6)));
		if (context.IsCurrentUserSiteAdminOrAuditor)
		{
			xw.WriteAttributeString("IsSiteAdmin", XmlConvert.ToString(reader.GetBoolean(7)));
		}
		xw.WriteAttributeString("SystemId", Convert.ToBase64String(reader.GetSqlBinary(8).Value));
		if (!reader.IsDBNull(9))
		{
			string value = reader.GetString(9);
			xw.WriteAttributeString("MobilePhone", value);
		}
		xw.WriteAttributeString("Flags", XmlConvert.ToString(reader.GetInt32(10)));
	}
}
