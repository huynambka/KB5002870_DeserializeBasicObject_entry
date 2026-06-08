using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017BE RID: 6078
	internal class PersonalizationSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FCAF RID: 64687 RVA: 0x006373F4 File Offset: 0x006355F4
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			SPFile spfile = obj as SPFile;
			SPImportSettings spimportSettings = null;
			ImportStreamingContext importStreamingContext = (ImportStreamingContext)context.Context;
			if (importStreamingContext != null)
			{
				spimportSettings = importStreamingContext.Settings;
			}
			ImportObjectManager objectManager = importStreamingContext.ObjectManager;
			if (!objectManager.ShouldImportAuthorEditorInfo())
			{
				return spfile;
			}
			if (!spfile.Exists)
			{
				spimportSettings.Logger.Log(DeploymentLogSeverity.Error, new SPImportObject(spfile.UniqueId, SPDeploymentObjectType.File, spfile.ServerRelativeUrl), SPResource.GetString("FileNotFound", new object[0]));
				return spfile;
			}
			XmlElement xmlElement = (XmlElement)info.GetValue("Personalization", typeof(XmlElement));
			this.CreatePersonalization(objectManager, xmlElement, spfile);
			return spfile;
		}

		// Token: 0x0600FCB0 RID: 64688 RVA: 0x00637494 File Offset: 0x00635694
		private void CreatePersonalization(ImportObjectManager objectManager, XmlElement personalizationData, SPFile file)
		{
			bool flag = false;
			int num = -1;
			if (!int.TryParse(personalizationData.GetAttribute("UserId"), NumberStyles.None, CultureInfo.InvariantCulture, out num))
			{
				return;
			}
			num = objectManager.ConvertToDestUserId(num, false, ref flag);
			if (num == -1 || flag)
			{
				return;
			}
			TransactionalSqlSession transactionalSqlSession = objectManager.Site.CreateTransactionalSession();
			using (SqlCommand commandToCreatePersonalization = this.GetCommandToCreatePersonalization())
			{
				commandToCreatePersonalization.Parameters["@SiteId"].Value = objectManager.Site.ID;
				commandToCreatePersonalization.Parameters["@DocId"].Value = file.UniqueId;
				Guid targetId = objectManager.GetTargetId(new Guid(personalizationData.GetAttribute("WebPartId")));
				commandToCreatePersonalization.Parameters["@WebPartId"].Value = targetId;
				commandToCreatePersonalization.Parameters["@UserId"].Value = num;
				if (personalizationData.HasAttribute("WebPartOrder"))
				{
					commandToCreatePersonalization.Parameters["@PartOrder"].Value = int.Parse(personalizationData.GetAttribute("WebPartOrder"), CultureInfo.InvariantCulture);
				}
				else
				{
					commandToCreatePersonalization.Parameters["@PartOrder"].Value = DBNull.Value;
				}
				if (personalizationData.HasAttribute("WebPartZoneId"))
				{
					commandToCreatePersonalization.Parameters["@ZoneId"].Value = personalizationData.GetAttribute("WebPartZoneId");
				}
				else
				{
					commandToCreatePersonalization.Parameters["@ZoneId"].Value = DBNull.Value;
				}
				commandToCreatePersonalization.Parameters["@IsIncluded"].Value = bool.Parse(personalizationData.GetAttribute("IsIncluded"));
				commandToCreatePersonalization.Parameters["@FrameState"].Value = byte.Parse(personalizationData.GetAttribute("FrameState"), CultureInfo.InvariantCulture);
				commandToCreatePersonalization.Parameters["@UserProperties"].Value = DBNull.Value;
				if (personalizationData.HasAttribute("UserProperties"))
				{
					commandToCreatePersonalization.Parameters["@UserProperties"].Value = Convert.FromBase64String(personalizationData.GetAttribute("UserProperties"));
				}
				try
				{
					transactionalSqlSession.ExecuteNonQuery(commandToCreatePersonalization);
					transactionalSqlSession.Commit();
				}
				finally
				{
					transactionalSqlSession.Dispose();
				}
			}
		}

		// Token: 0x0600FCB1 RID: 64689 RVA: 0x00637718 File Offset: 0x00635918
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (context.Context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (obj is DataRow)
			{
				this.GetDataFromDataSet(obj, info, context);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600FCB2 RID: 64690 RVA: 0x00637754 File Offset: 0x00635954
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportStreamingContext exportStreamingContext = context.Context as ExportStreamingContext;
			SPExportSettings settings = exportStreamingContext.Settings;
			ExportObjectManager objectManager = ((ExportStreamingContext)context.Context).ObjectManager;
			DataRow dataRow = (DataRow)obj;
			info.AddValue("WebPartId", dataRow.ItemArray[0]);
			int num = (int)dataRow.ItemArray[2];
			info.AddValue("UserId", num);
			objectManager.AddUserGroupLookup(num, false);
			if (!dataRow.IsNull(3))
			{
				info.AddValue("WebPartOrder", dataRow.ItemArray[3]);
			}
			if (!dataRow.IsNull(4))
			{
				info.AddValue("WebPartZoneId", dataRow.ItemArray[4]);
			}
			if (!dataRow.IsNull(5))
			{
				info.AddValue("IsIncluded", dataRow.ItemArray[5]);
			}
			if (!dataRow.IsNull(6))
			{
				info.AddValue("FrameState", dataRow.ItemArray[6]);
			}
			if (!dataRow.IsNull(7))
			{
				info.AddValue("UserProperties", dataRow.ItemArray[7]);
			}
		}

		// Token: 0x0600FCB3 RID: 64691 RVA: 0x00637850 File Offset: 0x00635A50
		private SqlCommand GetCommandToCreatePersonalization()
		{
			return new SqlCommand
			{
				CommandType = CommandType.StoredProcedure,
				CommandText = "proc_AddNonListViewFormPersonalization ",
				Parameters = 
				{
					new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier),
					new SqlParameter("@DocId", SqlDbType.UniqueIdentifier),
					new SqlParameter("@WebPartId", SqlDbType.UniqueIdentifier),
					new SqlParameter("@UserId", SqlDbType.Int),
					new SqlParameter("@PartOrder", SqlDbType.Int),
					new SqlParameter("@ZoneId", SqlDbType.NVarChar, 64),
					new SqlParameter("@IsIncluded", SqlDbType.Bit),
					new SqlParameter("@FrameState", SqlDbType.TinyInt),
					new SqlParameter("@UserProperties", SqlDbType.VarBinary, -1)
				}
			};
		}
	}
}
