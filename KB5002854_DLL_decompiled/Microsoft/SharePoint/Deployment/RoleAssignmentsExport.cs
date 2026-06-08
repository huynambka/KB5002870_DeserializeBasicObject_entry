using System;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class RoleAssignmentsExport : SqlBatchExport
{
	private enum OrdExportScopes
	{
		SiteId,
		WebId,
		ScopeId,
		RoleDefWebId,
		RoleDefWebUrl,
		ObjectId,
		ObjectType,
		ObjectUrl,
		AnonymousPermMask
	}

	private enum OrdExportRoleAssignments
	{
		RoleId,
		PrincipalId,
		UserId
	}

	private SqlGuid m_guidScopeCur;

	public RoleAssignmentsExport(ExportStreamingContext context, SPSite site, Guid webid, XmlTextWriter xw, int iBatchSize, string nameSpace)
		: base(context, site, webid, xw, bComplexElement: true, iBatchSize, "RoleAssignments", nameSpace)
	{
		m_guidScopeCur = Guid.Empty;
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
		bool value = context.Settings.IncludeSecurity == SPIncludeSecurity.WssOnly;
		return SPStoredProceduresContent.proc_DeplExportRoleAssignments(base.Site.ID, base.WebId, value, (Guid)m_guidScopeCur);
	}

	public override bool ProcessComplexElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
	{
		bool result = false;
		if (reader.Read())
		{
			string text = reader.GetString(7);
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleAssignmentImportExport", SPResource.GetString("Exporting"), text));
			m_guidScopeCur = reader.GetGuid(2);
			xw.WriteStartElement("RoleAssignment", base.NameSpace);
			xw.WriteAttributeString("ScopeId", m_guidScopeCur.ToString());
			xw.WriteAttributeString("RoleDefWebId", reader.GetGuid(3).ToString());
			xw.WriteAttributeString("RoleDefWebUrl", reader.GetString(4));
			xw.WriteAttributeString("ObjectId", reader.GetGuid(5).ToString());
			xw.WriteAttributeString("ObjectType", reader.GetInt32(6).ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("ObjectUrl", text);
			xw.WriteAttributeString("AnonymousPermMask", reader.GetInt64(8).ToString(CultureInfo.InvariantCulture));
			if (reader.NextResult())
			{
				while (reader.Read())
				{
					int @int = reader.GetInt32(0);
					int int2 = reader.GetInt32(1);
					bool bIsGroup = reader.IsDBNull(2);
					xw.WriteStartElement("Assignment", "urn:deployment-manifest-schema");
					xw.WriteAttributeString("RoleId", @int.ToString(CultureInfo.InvariantCulture));
					xw.WriteAttributeString("PrincipalId", int2.ToString(CultureInfo.InvariantCulture));
					xw.WriteEndElement();
					context.ObjectManager.AddUserGroupLookup(int2, bIsGroup);
				}
			}
			xw.WriteEndElement();
			result = true;
		}
		return result;
	}
}
