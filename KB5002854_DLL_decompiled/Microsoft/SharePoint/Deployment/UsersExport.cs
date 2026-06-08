using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class UsersExport : SqlBatchExport
{
	internal enum OrdExportUsers
	{
		SiteId,
		Id,
		Title,
		Login,
		Email,
		Notes,
		IsDomainGroup,
		IsSiteAdmin,
		SystemId,
		IsDeleted,
		MobilePhone,
		Flags
	}

	private int m_idCur = -1;

	public UsersExport(ExportStreamingContext context, SPSite site, Guid webid, XmlTextWriter xw, int iBatchSize, string nameSpace)
		: base(context, site, webid, xw, bComplexElement: false, iBatchSize, "Users", nameSpace)
	{
	}

	public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
	{
		return true;
	}

	public override SPSqlCommand SetupNextBatch(ExportStreamingContext context)
	{
		if (context.Settings.IncludeSecurity == SPIncludeSecurity.None && context.ObjectManager.UserGroupExportMap.Count < base.BatchSize && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ExportSelectedUsers) && base.Site.ContentDatabase.SupportsQuerySelectedExportUsers)
		{
			SPStoredProceduresContent.tvpArrayOfInts UserIds;
			SPSqlCommand result = SPStoredProceduresContent.proc_DeplExportUserSelected(base.Site.ID, out UserIds);
			int num = 0;
			foreach (KeyValuePair<int, bool> item in context.ObjectManager.UserGroupExportMap)
			{
				if (!item.Value && item.Key != 1073741823 && item.Key != 1073741822)
				{
					UserIds.Add(item.Key);
					num++;
				}
			}
			ULS.SendTraceTag(23185157u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Calling proc_DeplExportUserSelected for {0} users", num);
			return result;
		}
		ULS.SendTraceTag(23425244u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Calling proc_DeplExportUsers with UserIdCur: {0}", m_idCur);
		return SPStoredProceduresContent.proc_DeplExportUsers(base.Site.ID, m_idCur);
	}

	public override void ProcessSimpleElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
	{
		m_idCur = reader.GetInt32(1);
		if (context.ObjectManager.ShouldExportUser(m_idCur))
		{
			string text = reader.GetString(3);
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("UserImportExport", SPResource.GetString("Exporting"), text));
			xw.WriteStartElement("User", base.NameSpace);
			xw.WriteAttributeString("Id", m_idCur.ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("Name", reader.GetString(2));
			xw.WriteAttributeString("Login", text);
			xw.WriteAttributeString("Email", reader.GetString(4));
			xw.WriteAttributeString("IsDomainGroup", XmlConvert.ToString(reader.GetBoolean(6)));
			if (context.IsCurrentUserSiteAdminOrAuditor)
			{
				xw.WriteAttributeString("IsSiteAdmin", XmlConvert.ToString(reader.GetBoolean(7)));
			}
			xw.WriteAttributeString("SystemId", Convert.ToBase64String(reader.GetSqlBinary(8).Value));
			bool value = reader.GetInt32(9) != 0;
			XmlFormatter.WriteBoolean(xw, value, "IsDeleted");
			if (!reader.IsDBNull(10))
			{
				string value2 = reader.GetString(10);
				xw.WriteAttributeString("MobilePhone", value2);
			}
			xw.WriteAttributeString("Flags", XmlConvert.ToString(reader.GetInt32(11)));
			xw.WriteEndElement();
		}
	}
}
