using System;
using System.Data;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.SharePoint.Deployment;

internal class LinkSerializer : DeploymentSerializationSurrogate
{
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
		GetDataFromDataSet(obj, info, context);
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		SPFile sPFile = obj as SPFile;
		SPFolder sPFolder = obj as SPFolder;
		if (sPFile == null && sPFolder == null)
		{
			SPListItem sPListItem = obj as SPListItem;
			object obj2 = sPListItem["FileRef"];
			sPFile = sPListItem.Web.GetFile(obj2.ToString());
		}
		InitializeImport(info, context.Context as ImportStreamingContext);
		base.LoggerObject = (SPLoggerObject)info.GetValue("SPLoggerObject", typeof(SPLoggerObject));
		XmlDocument xmlDocument = (XmlDocument)info.GetValue("Links", typeof(XmlDocument));
		int num = 0;
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			string namedStringItem = SPGlobal.GetNamedStringItem(childNode, "ServerRel");
			if (string.IsNullOrEmpty(namedStringItem) || bool.Parse(namedStringItem))
			{
				num++;
				Guid guid = new Guid(SPGlobal.GetNamedStringItem(childNode, "TargetId"));
				string namedStringItem2 = SPGlobal.GetNamedStringItem(childNode, "TargetUrl");
				string serverRelativeUrl;
				Guid iD;
				Guid uniqueId;
				if (sPFolder != null)
				{
					serverRelativeUrl = sPFolder.ServerRelativeUrl;
					iD = sPFolder.ParentWeb.ID;
					uniqueId = sPFolder.UniqueId;
				}
				else
				{
					serverRelativeUrl = sPFile.ServerRelativeUrl;
					iD = sPFile.Web.ID;
					uniqueId = sPFile.UniqueId;
				}
				string value = null;
				bool flag = true;
				if (base.ImportObjectManager.SourceIdToDestUrlMap.TryGetValue(guid, out value))
				{
					flag = !base.ImportObjectManager.FixLinkInFile(serverRelativeUrl, iD, useCachedWeb: true, namedStringItem2, value);
				}
				else if (base.ImportObjectManager.NonContentDatabaseSystemUrl(sPFile, namedStringItem2, out value))
				{
					flag = !base.ImportObjectManager.FixLinkInFile(serverRelativeUrl, iD, useCachedWeb: true, namedStringItem2, value);
				}
				if (flag)
				{
					base.ImportObjectManager.AddBrokenLink(uniqueId, serverRelativeUrl, iD, guid, namedStringItem2);
				}
			}
		}
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingLinkCount", num));
		return null;
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		DataRow dataRow = (DataRow)obj;
		info.AddValue("TargetId", dataRow.ItemArray[1]);
		info.AddValue("TargetUrl", dataRow.ItemArray[2]);
		info.AddValue("IsDirty", value: false);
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
