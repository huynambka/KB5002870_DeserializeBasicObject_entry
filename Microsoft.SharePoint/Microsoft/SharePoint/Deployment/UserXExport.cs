using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017D9 RID: 6105
	internal class UserXExport : SqlExport
	{
		// Token: 0x0600FD26 RID: 64806 RVA: 0x00639D35 File Offset: 0x00637F35
		public UserXExport(ExportStreamingContext context, ExportObject eo, SPSite site, Guid webid, XmlTextWriter xw)
			: base(context, eo, site, webid, xw, "UserX")
		{
		}

		// Token: 0x0600FD27 RID: 64807 RVA: 0x00639D4C File Offset: 0x00637F4C
		public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			ExportObjectManager exportObjectManager = (ExportObjectManager)context.ObjectManager;
			return exportObjectManager.ShouldExportUserIncr() && SecurityCheck.OnUserGroupExport(context);
		}

		// Token: 0x0600FD28 RID: 64808 RVA: 0x00639D75 File Offset: 0x00637F75
		public override SPSqlCommand SetupSqlQuery(ExportStreamingContext context, ExportObject eo)
		{
			return SPStoredProceduresContent.proc_DeplExportUserX(new Guid?(base.Site.ID), new DateTime?(eo.EventTime), new long?(eo.ChangeLogId));
		}

		// Token: 0x0600FD29 RID: 64809 RVA: 0x00639DA4 File Offset: 0x00637FA4
		public override void ProcessElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
		{
			int @int = reader.GetInt32(1);
			context.ObjectManager.AddUserGroupLookup(@int, false);
			xw.WriteAttributeString("Operation", SecurityObjectSerializer.EventTypeNameFromEventTypeCode(reader.GetInt32(0)));
			xw.WriteAttributeString("Id", @int.ToString(CultureInfo.InvariantCulture));
			xw.WriteAttributeString("Name", reader.GetString(2));
			xw.WriteAttributeString("Login", reader.GetString(3));
			xw.WriteAttributeString("Email", reader.GetString(4));
			xw.WriteAttributeString("IsDomainGroup", XmlConvert.ToString(reader.GetBoolean(6)));
			if (context.IsCurrentUserSiteAdminOrAuditor)
			{
				xw.WriteAttributeString("IsSiteAdmin", XmlConvert.ToString(reader.GetBoolean(7)));
			}
			xw.WriteAttributeString("SystemId", Convert.ToBase64String(reader.GetSqlBinary(8).Value));
			if (!reader.IsDBNull(9))
			{
				string @string = reader.GetString(9);
				xw.WriteAttributeString("MobilePhone", @string);
			}
			xw.WriteAttributeString("Flags", XmlConvert.ToString(reader.GetInt32(10)));
		}

		// Token: 0x020017DA RID: 6106
		internal enum OrdExportUserX
		{
			// Token: 0x04009BE2 RID: 39906
			EventType,
			// Token: 0x04009BE3 RID: 39907
			Id,
			// Token: 0x04009BE4 RID: 39908
			Title,
			// Token: 0x04009BE5 RID: 39909
			Login,
			// Token: 0x04009BE6 RID: 39910
			Email,
			// Token: 0x04009BE7 RID: 39911
			Notes,
			// Token: 0x04009BE8 RID: 39912
			IsDomainGroup,
			// Token: 0x04009BE9 RID: 39913
			IsSiteAdmin,
			// Token: 0x04009BEA RID: 39914
			SystemId,
			// Token: 0x04009BEB RID: 39915
			MobilePhone,
			// Token: 0x04009BEC RID: 39916
			Flags
		}
	}
}
