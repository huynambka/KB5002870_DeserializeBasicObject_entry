using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017D3 RID: 6099
	internal class UsersExport : SqlBatchExport
	{
		// Token: 0x0600FD0F RID: 64783 RVA: 0x006395B0 File Offset: 0x006377B0
		public UsersExport(ExportStreamingContext context, SPSite site, Guid webid, XmlTextWriter xw, int iBatchSize, string nameSpace)
			: base(context, site, webid, xw, false, iBatchSize, "Users", nameSpace)
		{
		}

		// Token: 0x0600FD10 RID: 64784 RVA: 0x006395D9 File Offset: 0x006377D9
		public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			return true;
		}

		// Token: 0x0600FD11 RID: 64785 RVA: 0x006395DC File Offset: 0x006377DC
		public override SPSqlCommand SetupNextBatch(ExportStreamingContext context)
		{
			if (context.Settings.IncludeSecurity == SPIncludeSecurity.None && context.ObjectManager.UserGroupExportMap.Count < base.BatchSize && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ExportSelectedUsers) && base.Site.ContentDatabase.SupportsQuerySelectedExportUsers)
			{
				SPStoredProceduresContent.tvpArrayOfInts tvpArrayOfInts;
				SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeplExportUserSelected(new Guid?(base.Site.ID), out tvpArrayOfInts);
				int num = 0;
				foreach (KeyValuePair<int, bool> keyValuePair in context.ObjectManager.UserGroupExportMap)
				{
					if (!keyValuePair.Value && keyValuePair.Key != 1073741823 && keyValuePair.Key != 1073741822)
					{
						tvpArrayOfInts.Add(new int?(keyValuePair.Key));
						num++;
					}
				}
				ULS.SendTraceTag(23185157U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Calling proc_DeplExportUserSelected for {0} users", new object[] { num });
				return spsqlCommand;
			}
			ULS.SendTraceTag(23425244U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Calling proc_DeplExportUsers with UserIdCur: {0}", new object[] { this.m_idCur });
			return SPStoredProceduresContent.proc_DeplExportUsers(new Guid?(base.Site.ID), new int?(this.m_idCur));
		}

		// Token: 0x0600FD12 RID: 64786 RVA: 0x00639750 File Offset: 0x00637950
		public override void ProcessSimpleElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
		{
			this.m_idCur = reader.GetInt32(1);
			if (!context.ObjectManager.ShouldExportUser(this.m_idCur))
			{
				return;
			}
			string @string = reader.GetString(3);
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("UserImportExport", new object[]
			{
				SPResource.GetString("Exporting", new object[0]),
				@string
			}));
			xw.WriteStartElement("User", base.NameSpace);
			xw.WriteAttributeString("Id", this.m_idCur.ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("Name", reader.GetString(2));
			xw.WriteAttributeString("Login", @string);
			xw.WriteAttributeString("Email", reader.GetString(4));
			xw.WriteAttributeString("IsDomainGroup", XmlConvert.ToString(reader.GetBoolean(6)));
			if (context.IsCurrentUserSiteAdminOrAuditor)
			{
				xw.WriteAttributeString("IsSiteAdmin", XmlConvert.ToString(reader.GetBoolean(7)));
			}
			xw.WriteAttributeString("SystemId", Convert.ToBase64String(reader.GetSqlBinary(8).Value));
			bool flag = reader.GetInt32(9) != 0;
			XmlFormatter.WriteBoolean(xw, flag, "IsDeleted");
			if (!reader.IsDBNull(10))
			{
				string string2 = reader.GetString(10);
				xw.WriteAttributeString("MobilePhone", string2);
			}
			xw.WriteAttributeString("Flags", XmlConvert.ToString(reader.GetInt32(11)));
			xw.WriteEndElement();
		}

		// Token: 0x04009BC8 RID: 39880
		private int m_idCur = -1;

		// Token: 0x020017D4 RID: 6100
		internal enum OrdExportUsers
		{
			// Token: 0x04009BCA RID: 39882
			SiteId,
			// Token: 0x04009BCB RID: 39883
			Id,
			// Token: 0x04009BCC RID: 39884
			Title,
			// Token: 0x04009BCD RID: 39885
			Login,
			// Token: 0x04009BCE RID: 39886
			Email,
			// Token: 0x04009BCF RID: 39887
			Notes,
			// Token: 0x04009BD0 RID: 39888
			IsDomainGroup,
			// Token: 0x04009BD1 RID: 39889
			IsSiteAdmin,
			// Token: 0x04009BD2 RID: 39890
			SystemId,
			// Token: 0x04009BD3 RID: 39891
			IsDeleted,
			// Token: 0x04009BD4 RID: 39892
			MobilePhone,
			// Token: 0x04009BD5 RID: 39893
			Flags
		}
	}
}
