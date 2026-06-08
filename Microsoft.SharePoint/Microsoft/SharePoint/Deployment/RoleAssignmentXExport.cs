using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017EE RID: 6126
	internal class RoleAssignmentXExport : SqlExport
	{
		// Token: 0x0600FD63 RID: 64867 RVA: 0x0063BEB8 File Offset: 0x0063A0B8
		public RoleAssignmentXExport(ExportStreamingContext context, ExportObject eo, SPSite site, Guid webid, XmlTextWriter xw)
			: base(context, eo, site, webid, xw, "RoleAssignmentX")
		{
		}

		// Token: 0x0600FD64 RID: 64868 RVA: 0x0063BECC File Offset: 0x0063A0CC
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

		// Token: 0x0600FD65 RID: 64869 RVA: 0x0063BF20 File Offset: 0x0063A120
		public override SPSqlCommand SetupSqlQuery(ExportStreamingContext context, ExportObject eo)
		{
			return SPStoredProceduresContent.proc_DeplExportRoleAssignmentX(new Guid?(base.Site.ID), new DateTime?(eo.EventTime), new long?(eo.ChangeLogId));
		}

		// Token: 0x0600FD66 RID: 64870 RVA: 0x0063BF50 File Offset: 0x0063A150
		public override void ProcessElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
		{
			string @string = reader.GetString(8);
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleAssignmentImportExport", new object[]
			{
				SPResource.GetString("Exporting", new object[0]),
				@string
			}));
			xw.WriteAttributeString("Operation", SecurityObjectSerializer.EventTypeNameFromEventTypeCode(reader.GetInt32(0)));
			xw.WriteAttributeString("OperationCode", reader.GetInt32(1).ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("ScopeId", reader.GetGuid(3).ToString());
			xw.WriteAttributeString("RoleDefWebId", reader.GetGuid(4).ToString());
			xw.WriteAttributeString("RoleDefWebUrl", reader.GetString(5));
			xw.WriteAttributeString("ObjectId", reader.GetGuid(6).ToString());
			xw.WriteAttributeString("ObjectType", reader.GetInt32(7).ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("ObjectUrl", @string);
			xw.WriteAttributeString("AnonymousPermMask", reader.GetInt64(9).ToString(CultureInfo.InvariantCulture));
			if (!reader.IsDBNull(10))
			{
				xw.WriteAttributeString("RoleName", reader.GetString(10));
			}
			if (!reader.IsDBNull(13))
			{
				xw.WriteAttributeString("UserLogin", reader.GetString(14));
				return;
			}
			if (!reader.IsDBNull(12))
			{
				xw.WriteAttributeString("GroupTitle", reader.GetString(12));
			}
		}

		// Token: 0x020017EF RID: 6127
		internal enum OrdExportRoleAssignmentX
		{
			// Token: 0x04009C35 RID: 39989
			EventType,
			// Token: 0x04009C36 RID: 39990
			OperationCode,
			// Token: 0x04009C37 RID: 39991
			WebId,
			// Token: 0x04009C38 RID: 39992
			ScopeId,
			// Token: 0x04009C39 RID: 39993
			RoleDefWebId,
			// Token: 0x04009C3A RID: 39994
			RoleDefWebUrl,
			// Token: 0x04009C3B RID: 39995
			ObjectId,
			// Token: 0x04009C3C RID: 39996
			ObjectType,
			// Token: 0x04009C3D RID: 39997
			ObjectUrl,
			// Token: 0x04009C3E RID: 39998
			AnonymousPermMask,
			// Token: 0x04009C3F RID: 39999
			RoleName,
			// Token: 0x04009C40 RID: 40000
			GroupId,
			// Token: 0x04009C41 RID: 40001
			GroupTitle,
			// Token: 0x04009C42 RID: 40002
			UserId,
			// Token: 0x04009C43 RID: 40003
			UserLogin
		}
	}
}
