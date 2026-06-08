using System;
using System.Data;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200179C RID: 6044
	internal class LinkSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FB0B RID: 64267 RVA: 0x0062A1C8 File Offset: 0x006283C8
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
			this.GetDataFromDataSet(obj, info, context);
		}

		// Token: 0x0600FB0C RID: 64268 RVA: 0x0062A1F8 File Offset: 0x006283F8
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			SPFile spfile = obj as SPFile;
			SPFolder spfolder = obj as SPFolder;
			if (spfile == null && spfolder == null)
			{
				SPListItem splistItem = obj as SPListItem;
				object obj2 = splistItem["FileRef"];
				spfile = splistItem.Web.GetFile(obj2.ToString());
			}
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			base.LoggerObject = (SPLoggerObject)info.GetValue("SPLoggerObject", typeof(SPLoggerObject));
			XmlDocument xmlDocument = (XmlDocument)info.GetValue("Links", typeof(XmlDocument));
			int num = 0;
			foreach (object obj3 in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj3;
				string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode, "ServerRel");
				if (string.IsNullOrEmpty(namedStringItem) || bool.Parse(namedStringItem))
				{
					num++;
					Guid guid = new Guid(SPGlobal.GetNamedStringItem(xmlNode, "TargetId"));
					string namedStringItem2 = SPGlobal.GetNamedStringItem(xmlNode, "TargetUrl");
					string text;
					Guid guid2;
					Guid guid3;
					if (spfolder != null)
					{
						text = spfolder.ServerRelativeUrl;
						guid2 = spfolder.ParentWeb.ID;
						guid3 = spfolder.UniqueId;
					}
					else
					{
						text = spfile.ServerRelativeUrl;
						guid2 = spfile.Web.ID;
						guid3 = spfile.UniqueId;
					}
					string text2 = null;
					bool flag = true;
					if (base.ImportObjectManager.SourceIdToDestUrlMap.TryGetValue(guid, out text2))
					{
						flag = !base.ImportObjectManager.FixLinkInFile(text, guid2, true, namedStringItem2, text2);
					}
					else if (base.ImportObjectManager.NonContentDatabaseSystemUrl(spfile, namedStringItem2, out text2))
					{
						flag = !base.ImportObjectManager.FixLinkInFile(text, guid2, true, namedStringItem2, text2);
					}
					if (flag)
					{
						base.ImportObjectManager.AddBrokenLink(guid3, text, guid2, guid, namedStringItem2);
					}
				}
			}
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingLinkCount", new object[] { num }));
			return null;
		}

		// Token: 0x0600FB0D RID: 64269 RVA: 0x0062A430 File Offset: 0x00628630
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			DataRow dataRow = (DataRow)obj;
			info.AddValue("TargetId", dataRow.ItemArray[1]);
			info.AddValue("TargetUrl", dataRow.ItemArray[2]);
			info.AddValue("IsDirty", false);
			if (dataRow.ItemArray.Length == 11 && !dataRow.IsNull(3))
			{
				info.AddValue("WebPartId", dataRow.ItemArray[3]);
				if (!dataRow.IsNull(4))
				{
					info.AddValue("LinkNumber", dataRow.ItemArray[4]);
				}
				if (!dataRow.IsNull(5))
				{
					info.AddValue("Type", dataRow.ItemArray[5]);
				}
				if (!dataRow.IsNull(6))
				{
					info.AddValue("Security", dataRow.ItemArray[6]);
				}
				if (!dataRow.IsNull(7))
				{
					info.AddValue("Dynamic", dataRow.ItemArray[7]);
				}
				if (!dataRow.IsNull(8))
				{
					info.AddValue("ServerRel", dataRow.ItemArray[8]);
				}
				if (!dataRow.IsNull(9))
				{
					info.AddValue("Level", dataRow.ItemArray[9]);
				}
				if (!dataRow.IsNull(10))
				{
					info.AddValue("Search", dataRow.ItemArray[10]);
				}
			}
		}
	}
}
