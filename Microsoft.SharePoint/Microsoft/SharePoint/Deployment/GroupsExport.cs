using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017DD RID: 6109
	internal class GroupsExport : SqlBatchExport
	{
		// Token: 0x0600FD31 RID: 64817 RVA: 0x0063A1B4 File Offset: 0x006383B4
		public GroupsExport(ExportStreamingContext context, SPSite site, Guid webid, XmlTextWriter xw, int iBatchSize, string nameSpace)
			: base(context, site, webid, xw, true, iBatchSize, "Groups", nameSpace)
		{
		}

		// Token: 0x0600FD32 RID: 64818 RVA: 0x0063A1DD File Offset: 0x006383DD
		public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			return true;
		}

		// Token: 0x0600FD33 RID: 64819 RVA: 0x0063A1E0 File Offset: 0x006383E0
		public override SPSqlCommand SetupNextBatch(ExportStreamingContext context)
		{
			return SPStoredProceduresContent.proc_DeplExportGroups(new Guid?(base.Site.ID), new int?(this.m_idCur));
		}

		// Token: 0x0600FD34 RID: 64820 RVA: 0x0063A204 File Offset: 0x00638404
		public override bool ProcessComplexElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
		{
			bool flag = false;
			if (reader.Read())
			{
				this.m_idCur = reader.GetInt32(0);
				if (!context.ObjectManager.ShouldExportGroup(this.m_idCur))
				{
					return true;
				}
				string @string = reader.GetString(1);
				context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("GroupImportExport", new object[]
				{
					SPResource.GetString("Exporting", new object[0]),
					@string
				}));
				xw.WriteStartElement("Group", base.NameSpace);
				xw.WriteAttributeString("Id", this.m_idCur.ToString(CultureInfo.InvariantCulture));
				xw.WriteAttributeString("Name", @string);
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
				flag = true;
			}
			return flag;
		}

		// Token: 0x04009BF1 RID: 39921
		private int m_idCur = -1;

		// Token: 0x020017DE RID: 6110
		internal enum OrdExportGroups
		{
			// Token: 0x04009BF3 RID: 39923
			Id,
			// Token: 0x04009BF4 RID: 39924
			Title,
			// Token: 0x04009BF5 RID: 39925
			Description,
			// Token: 0x04009BF6 RID: 39926
			Owner,
			// Token: 0x04009BF7 RID: 39927
			OwnerIsUser,
			// Token: 0x04009BF8 RID: 39928
			RequestToJoinLeaveEmailSetting,
			// Token: 0x04009BF9 RID: 39929
			Flags
		}

		// Token: 0x020017DF RID: 6111
		internal enum OrdExportGroupMembers
		{
			// Token: 0x04009BFB RID: 39931
			UserId
		}
	}
}
