using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017E1 RID: 6113
	internal class GroupXExport : SqlExport
	{
		// Token: 0x0600FD38 RID: 64824 RVA: 0x0063A564 File Offset: 0x00638764
		public GroupXExport(ExportStreamingContext context, ExportObject eo, SPSite site, Guid webid, XmlTextWriter xw)
			: base(context, eo, site, webid, xw, "GroupX")
		{
		}

		// Token: 0x0600FD39 RID: 64825 RVA: 0x0063A578 File Offset: 0x00638778
		public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			ExportObjectManager exportObjectManager = (ExportObjectManager)context.ObjectManager;
			return exportObjectManager.ShouldExportGroupIncr() && SecurityCheck.OnUserGroupExport(context);
		}

		// Token: 0x0600FD3A RID: 64826 RVA: 0x0063A5A1 File Offset: 0x006387A1
		public override SPSqlCommand SetupSqlQuery(ExportStreamingContext context, ExportObject eo)
		{
			return SPStoredProceduresContent.proc_DeplExportGroupX(new Guid?(base.Site.ID), new DateTime?(eo.EventTime), new long?(eo.ChangeLogId));
		}

		// Token: 0x0600FD3B RID: 64827 RVA: 0x0063A5D0 File Offset: 0x006387D0
		public override void ProcessElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
		{
			int @int = reader.GetInt32(1);
			context.ObjectManager.AddUserGroupLookup(@int, true);
			string @string = reader.GetString(2);
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("GroupImportExport", new object[]
			{
				SPResource.GetString("Exporting", new object[0]),
				@string
			}));
			xw.WriteAttributeString("Operation", SecurityObjectSerializer.EventTypeNameFromEventTypeCode(reader.GetInt32(0)));
			xw.WriteAttributeString("Id", @int.ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("Name", @string);
			if (!reader.IsDBNull(3))
			{
				xw.WriteAttributeString("Description", reader.GetString(3));
			}
			if (!reader.IsDBNull(4))
			{
				xw.WriteAttributeString("OwnerLogin", reader.GetString(4));
			}
			if (!reader.IsDBNull(5))
			{
				xw.WriteAttributeString("OwnerIsUser", XmlConvert.ToString(reader.GetBoolean(5)));
			}
			if (!reader.IsDBNull(6))
			{
				xw.WriteAttributeString("UserId", reader.GetInt32(6).ToString(CultureInfo.InvariantCulture));
				xw.WriteAttributeString("UserLogin", reader.GetString(7));
			}
			if (!reader.IsDBNull(8))
			{
				xw.WriteAttributeString("RequestToJoinLeaveEmailSetting", reader.GetString(8));
			}
			if (!reader.IsDBNull(9))
			{
				int int2 = reader.GetInt32(9);
				SecurityObjectSerializer.GroupFlagsToXmlAttributes(int2, xw);
			}
		}

		// Token: 0x020017E2 RID: 6114
		internal enum OrdExportGroupX
		{
			// Token: 0x04009BFD RID: 39933
			EventType,
			// Token: 0x04009BFE RID: 39934
			Id,
			// Token: 0x04009BFF RID: 39935
			Title,
			// Token: 0x04009C00 RID: 39936
			Description,
			// Token: 0x04009C01 RID: 39937
			OwnerLogin,
			// Token: 0x04009C02 RID: 39938
			OwnerIsUser,
			// Token: 0x04009C03 RID: 39939
			UserId,
			// Token: 0x04009C04 RID: 39940
			UserLogin,
			// Token: 0x04009C05 RID: 39941
			RequestToJoinLeaveEmailSetting,
			// Token: 0x04009C06 RID: 39942
			Flags
		}
	}
}
