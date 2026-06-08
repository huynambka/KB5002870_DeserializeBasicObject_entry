using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class GroupsExport : SqlBatchExport
{
	internal enum OrdExportGroups
	{
		Id,
		Title,
		Description,
		Owner,
		OwnerIsUser,
		RequestToJoinLeaveEmailSetting,
		Flags
	}

	internal enum OrdExportGroupMembers
	{
		UserId
	}

	private int m_idCur = -1;

	public GroupsExport(ExportStreamingContext context, SPSite site, Guid webid, XmlTextWriter xw, int iBatchSize, string nameSpace)
		: base(context, site, webid, xw, bComplexElement: true, iBatchSize, "Groups", nameSpace)
	{
	}

	public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
	{
		return true;
	}

	public override SPSqlCommand SetupNextBatch(ExportStreamingContext context)
	{
		return SPStoredProceduresContent.proc_DeplExportGroups(base.Site.ID, m_idCur);
	}

	public override bool ProcessComplexElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
	{
		bool result = false;
		if (reader.Read())
		{
			m_idCur = reader.GetInt32(0);
			if (!context.ObjectManager.ShouldExportGroup(m_idCur))
			{
				return true;
			}
			string text = reader.GetString(1);
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("GroupImportExport", SPResource.GetString("Exporting"), text));
			xw.WriteStartElement("Group", base.NameSpace);
			xw.WriteAttributeString("Id", m_idCur.ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("Name", text);
			if (!reader.IsDBNull(2))
			{
				xw.WriteAttributeString("Description", reader.GetString(2));
			}
			xw.WriteAttributeString("Owner", reader.GetInt32(3).ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("OwnerIsUser", XmlConvert.ToString(reader.GetBoolean(4)));
			if (!reader.IsDBNull(5))
			{
				xw.WriteAttributeString("RequestToJoinLeaveEmailSetting", reader.GetString(5));
			}
			if (!reader.IsDBNull(6))
			{
				int @int = reader.GetInt32(6);
				SecurityObjectSerializer.GroupFlagsToXmlAttributes(@int, xw);
			}
			if (reader.NextResult())
			{
				while (reader.Read())
				{
					int int2 = reader.GetInt32(0);
					if (int2 == context.CurrentUserId || context.IsCurrentUserSiteAdminOrAuditor)
					{
						xw.WriteStartElement("Member", base.NameSpace);
						xw.WriteAttributeString("UserId", int2.ToString(CultureInfo.InvariantCulture));
						xw.WriteEndElement();
					}
				}
			}
			xw.WriteEndElement();
			result = true;
		}
		return result;
	}
}
