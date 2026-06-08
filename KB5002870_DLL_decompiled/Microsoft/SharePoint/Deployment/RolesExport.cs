using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class RolesExport : SqlBatchExport
{
	private enum OrdExportRoles
	{
		SiteId,
		WebId,
		RoleId,
		Title,
		Description,
		PermMask,
		Hidden,
		RoleOrder,
		Type
	}

	private int m_idRoleCur = -1;

	public RolesExport(ExportStreamingContext context, SPSite site, Guid webid, XmlTextWriter xw, int iBatchSize, string nameSpace)
		: base(context, site, webid, xw, bComplexElement: false, iBatchSize, "Roles", nameSpace)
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

	public override SPSqlCommand SetupNextBatch(ExportStreamingContext context)
	{
		return SPStoredProceduresContent.proc_DeplExportRoles(base.Site.ID, base.WebId, m_idRoleCur);
	}

	public override void ProcessSimpleElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
	{
		string text = reader.GetString(3);
		context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleImportExport", SPResource.GetString("Exporting"), text));
		m_idRoleCur = reader.GetInt32(2);
		xw.WriteStartElement("Role", base.NameSpace);
		xw.WriteAttributeString("RoleId", m_idRoleCur.ToString(CultureInfo.InvariantCulture));
		xw.WriteAttributeString("Title", text);
		if (!reader.IsDBNull(4))
		{
			xw.WriteAttributeString("Description", reader.GetString(4));
		}
		xw.WriteAttributeString("PermMask", reader.GetInt64(5).ToString(CultureInfo.InvariantCulture));
		xw.WriteAttributeString("Hidden", XmlConvert.ToString(reader.GetBoolean(6)));
		xw.WriteAttributeString("RoleOrder", reader.GetInt32(7).ToString(CultureInfo.InvariantCulture));
		xw.WriteAttributeString("Type", reader.GetByte(8).ToString(CultureInfo.InvariantCulture));
		xw.WriteEndElement();
	}
}
