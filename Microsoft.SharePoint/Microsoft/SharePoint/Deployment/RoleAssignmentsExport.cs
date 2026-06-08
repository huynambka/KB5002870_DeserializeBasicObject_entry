using System;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017EA RID: 6122
	internal class RoleAssignmentsExport : SqlBatchExport
	{
		// Token: 0x0600FD5C RID: 64860 RVA: 0x0063B8A8 File Offset: 0x00639AA8
		public RoleAssignmentsExport(ExportStreamingContext context, SPSite site, Guid webid, XmlTextWriter xw, int iBatchSize, string nameSpace)
			: base(context, site, webid, xw, true, iBatchSize, "RoleAssignments", nameSpace)
		{
			this.m_guidScopeCur = Guid.Empty;
		}

		// Token: 0x0600FD5D RID: 64861 RVA: 0x0063B8DC File Offset: 0x00639ADC
		public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			if (!base.ShouldRun(settings, context))
			{
				return false;
			}
			bool flag = false;
			try
			{
				SPWeb spweb = base.Site.OpenWeb(base.WebId);
				flag = SecurityCheck.OnRoleExport(context, spweb);
				spweb.Dispose();
			}
			catch
			{
			}
			return flag;
		}

		// Token: 0x0600FD5E RID: 64862 RVA: 0x0063B930 File Offset: 0x00639B30
		public override SPSqlCommand SetupNextBatch(ExportStreamingContext context)
		{
			bool flag = context.Settings.IncludeSecurity == SPIncludeSecurity.WssOnly;
			return SPStoredProceduresContent.proc_DeplExportRoleAssignments(new Guid?(base.Site.ID), new Guid?(base.WebId), new bool?(flag), new Guid?((Guid)this.m_guidScopeCur));
		}

		// Token: 0x0600FD5F RID: 64863 RVA: 0x0063B984 File Offset: 0x00639B84
		public override bool ProcessComplexElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
		{
			bool flag = false;
			if (reader.Read())
			{
				string @string = reader.GetString(7);
				context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleAssignmentImportExport", new object[]
				{
					SPResource.GetString("Exporting", new object[0]),
					@string
				}));
				this.m_guidScopeCur = reader.GetGuid(2);
				xw.WriteStartElement("RoleAssignment", base.NameSpace);
				xw.WriteAttributeString("ScopeId", this.m_guidScopeCur.ToString());
				xw.WriteAttributeString("RoleDefWebId", reader.GetGuid(3).ToString());
				xw.WriteAttributeString("RoleDefWebUrl", reader.GetString(4));
				xw.WriteAttributeString("ObjectId", reader.GetGuid(5).ToString());
				xw.WriteAttributeString("ObjectType", reader.GetInt32(6).ToString(CultureInfo.InvariantCulture));
				xw.WriteAttributeString("ObjectUrl", @string);
				xw.WriteAttributeString("AnonymousPermMask", reader.GetInt64(8).ToString(CultureInfo.InvariantCulture));
				if (reader.NextResult())
				{
					while (reader.Read())
					{
						int @int = reader.GetInt32(0);
						int int2 = reader.GetInt32(1);
						bool flag2 = reader.IsDBNull(2);
						xw.WriteStartElement("Assignment", "urn:deployment-manifest-schema");
						xw.WriteAttributeString("RoleId", @int.ToString(CultureInfo.InvariantCulture));
						xw.WriteAttributeString("PrincipalId", int2.ToString(CultureInfo.InvariantCulture));
						xw.WriteEndElement();
						context.ObjectManager.AddUserGroupLookup(int2, flag2);
					}
				}
				xw.WriteEndElement();
				flag = true;
			}
			return flag;
		}

		// Token: 0x04009C24 RID: 39972
		private SqlGuid m_guidScopeCur;

		// Token: 0x020017EB RID: 6123
		private enum OrdExportScopes
		{
			// Token: 0x04009C26 RID: 39974
			SiteId,
			// Token: 0x04009C27 RID: 39975
			WebId,
			// Token: 0x04009C28 RID: 39976
			ScopeId,
			// Token: 0x04009C29 RID: 39977
			RoleDefWebId,
			// Token: 0x04009C2A RID: 39978
			RoleDefWebUrl,
			// Token: 0x04009C2B RID: 39979
			ObjectId,
			// Token: 0x04009C2C RID: 39980
			ObjectType,
			// Token: 0x04009C2D RID: 39981
			ObjectUrl,
			// Token: 0x04009C2E RID: 39982
			AnonymousPermMask
		}

		// Token: 0x020017EC RID: 6124
		private enum OrdExportRoleAssignments
		{
			// Token: 0x04009C30 RID: 39984
			RoleId,
			// Token: 0x04009C31 RID: 39985
			PrincipalId,
			// Token: 0x04009C32 RID: 39986
			UserId
		}
	}
}
