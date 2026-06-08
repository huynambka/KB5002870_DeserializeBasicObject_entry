using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017E7 RID: 6119
	internal class RoleXExport : SqlExport
	{
		// Token: 0x0600FD4D RID: 64845 RVA: 0x0063B103 File Offset: 0x00639303
		public RoleXExport(ExportStreamingContext context, ExportObject eo, SPSite site, Guid webid, XmlTextWriter xw)
			: base(context, eo, site, webid, xw, "RoleX")
		{
		}

		// Token: 0x0600FD4E RID: 64846 RVA: 0x0063B118 File Offset: 0x00639318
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

		// Token: 0x0600FD4F RID: 64847 RVA: 0x0063B16C File Offset: 0x0063936C
		public override SPSqlCommand SetupSqlQuery(ExportStreamingContext context, ExportObject eo)
		{
			return SPStoredProceduresContent.proc_DeplExportRoleX(new Guid?(base.Site.ID), new DateTime?(eo.EventTime), new long?(eo.ChangeLogId));
		}

		// Token: 0x0600FD50 RID: 64848 RVA: 0x0063B19C File Offset: 0x0063939C
		public override void ProcessElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
		{
			xw.WriteAttributeString("Operation", SecurityObjectSerializer.EventTypeNameFromEventTypeCode(reader.GetInt32(0)));
			xw.WriteAttributeString("OperationCode", reader.GetInt32(1).ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("WebId", reader.GetGuid(4).ToString());
			xw.WriteAttributeString("WebUrl", reader.GetString(5));
			if (!reader.IsDBNull(6))
			{
				string @string = reader.GetString(7);
				context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleImportExport", new object[]
				{
					SPResource.GetString("Exporting", new object[0]),
					@string
				}));
				xw.WriteAttributeString("RoleId", reader.GetInt32(6).ToString(CultureInfo.InvariantCulture));
				xw.WriteAttributeString("Title", @string);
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
					return;
				}
			}
			else if (!reader.IsDBNull(8))
			{
				string string2 = reader.GetString(8);
				context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleImportExport", new object[]
				{
					SPResource.GetString("Exporting", new object[0]),
					string2
				}));
				xw.WriteAttributeString("Title", string2);
			}
		}

		// Token: 0x020017E8 RID: 6120
		internal enum OrdExportRoleX
		{
			// Token: 0x04009C14 RID: 39956
			EventType,
			// Token: 0x04009C15 RID: 39957
			OperationCode,
			// Token: 0x04009C16 RID: 39958
			Guid0,
			// Token: 0x04009C17 RID: 39959
			Int0,
			// Token: 0x04009C18 RID: 39960
			WebId,
			// Token: 0x04009C19 RID: 39961
			WebUrl,
			// Token: 0x04009C1A RID: 39962
			RoleId,
			// Token: 0x04009C1B RID: 39963
			RoleTitle,
			// Token: 0x04009C1C RID: 39964
			DeletedRoleTitle,
			// Token: 0x04009C1D RID: 39965
			RoleDescription,
			// Token: 0x04009C1E RID: 39966
			RolePermMask,
			// Token: 0x04009C1F RID: 39967
			RoleHidden,
			// Token: 0x04009C20 RID: 39968
			RoleOrder,
			// Token: 0x04009C21 RID: 39969
			RoleType,
			// Token: 0x04009C22 RID: 39970
			UserId,
			// Token: 0x04009C23 RID: 39971
			UserLogin
		}
	}
}
