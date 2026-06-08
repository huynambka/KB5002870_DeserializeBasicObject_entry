using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017E4 RID: 6116
	internal class RolesExport : SqlBatchExport
	{
		// Token: 0x0600FD3F RID: 64831 RVA: 0x0063AAE0 File Offset: 0x00638CE0
		public RolesExport(ExportStreamingContext context, SPSite site, Guid webid, XmlTextWriter xw, int iBatchSize, string nameSpace)
			: base(context, site, webid, xw, false, iBatchSize, "Roles", nameSpace)
		{
		}

		// Token: 0x0600FD40 RID: 64832 RVA: 0x0063AB0C File Offset: 0x00638D0C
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

		// Token: 0x0600FD41 RID: 64833 RVA: 0x0063AB60 File Offset: 0x00638D60
		public override SPSqlCommand SetupNextBatch(ExportStreamingContext context)
		{
			return SPStoredProceduresContent.proc_DeplExportRoles(new Guid?(base.Site.ID), new Guid?(base.WebId), new int?(this.m_idRoleCur));
		}

		// Token: 0x0600FD42 RID: 64834 RVA: 0x0063AB90 File Offset: 0x00638D90
		public override void ProcessSimpleElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
		{
			string @string = reader.GetString(3);
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleImportExport", new object[]
			{
				SPResource.GetString("Exporting", new object[0]),
				@string
			}));
			this.m_idRoleCur = reader.GetInt32(2);
			xw.WriteStartElement("Role", base.NameSpace);
			xw.WriteAttributeString("RoleId", this.m_idRoleCur.ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("Title", @string);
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

		// Token: 0x04009C07 RID: 39943
		private int m_idRoleCur = -1;

		// Token: 0x020017E5 RID: 6117
		private enum OrdExportRoles
		{
			// Token: 0x04009C09 RID: 39945
			SiteId,
			// Token: 0x04009C0A RID: 39946
			WebId,
			// Token: 0x04009C0B RID: 39947
			RoleId,
			// Token: 0x04009C0C RID: 39948
			Title,
			// Token: 0x04009C0D RID: 39949
			Description,
			// Token: 0x04009C0E RID: 39950
			PermMask,
			// Token: 0x04009C0F RID: 39951
			Hidden,
			// Token: 0x04009C10 RID: 39952
			RoleOrder,
			// Token: 0x04009C11 RID: 39953
			Type
		}
	}
}
