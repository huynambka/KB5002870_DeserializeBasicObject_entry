using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;
using Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRootObjectMap;
using Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentSystemData;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017FC RID: 6140
	internal class SPConvert
	{
		// Token: 0x0600FD8E RID: 64910 RVA: 0x0063D014 File Offset: 0x0063B214
		internal SPCopyMigrationLocation Convert(Uri azureContainerSas, SPCopyMigrationLocation srcLocation, Uri targetLocationUri, AzureHelperObj azureHelper, string fileLocation = null)
		{
			this._idTranslation = new Dictionary<string, string>();
			ULS.SendTraceTag(19159115U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Starting convert, target location: [{0}]", new object[] { targetLocationUri.AbsoluteUri }));
			return this.ConvertWithXDocument(azureContainerSas, srcLocation, targetLocationUri, azureHelper, fileLocation);
		}

		// Token: 0x0600FD8F RID: 64911 RVA: 0x0063D06C File Offset: 0x0063B26C
		private SPCopyMigrationLocation ConvertWithXDocument(Uri azureContainerSas, SPCopyMigrationLocation srcLocation, Uri targetLocationUri, AzureHelperObj azureHelper, string fileLocation = null)
		{
			XDocument xdocument = this.LoadXDocument(azureHelper, azureContainerSas, "SystemData.xml", fileLocation);
			int num = 6;
			try
			{
				int num2;
				if (SPFarm.Local.Properties.ContainsKey("MaxObjectsForXDocument") && int.TryParse(SPFarm.Local.Properties["MaxObjectsForXDocument"].ToString(), out num2))
				{
					num = num2;
				}
			}
			catch
			{
			}
			if (long.Parse(xdocument.Root.Element(this._nsSystemData + "SchemaVersion").Attribute("ObjectsProcessed").Value) <= (long)num)
			{
				XDocument xdocument2 = this.LoadXDocument(azureHelper, azureContainerSas, "RootObjectMap.xml", fileLocation);
				Dictionary<string, XDocument> dictionary = new Dictionary<string, XDocument>();
				foreach (XElement xelement in xdocument.Descendants(this._nsSystemData + "ManifestFile"))
				{
					string value = xelement.Attribute("Name").Value;
					dictionary.Add(value, this.LoadXDocument(azureHelper, azureContainerSas, value, fileLocation));
				}
				Guid guid;
				Guid guid2;
				Guid guid3;
				this.AnalyzeSource(xdocument2, dictionary, srcLocation.SiteUri.ToString(), out guid, out guid2, out guid3);
				Guid guid4;
				Guid guid5;
				string text;
				string text2;
				SPCopyMigrationLocation spcopyMigrationLocation = this.AnalyzeTarget(targetLocationUri, out guid4, out guid5, out text, out text2);
				srcLocation.WebID = guid;
				ULS.SendTraceTag(24417307U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Add id mapping: srcSite=[{0}], tgtSite=[{1}], srcWeb=[{2}], tgtWeb=[{3}], srcList=[{4}], tgtList=[{5}], srcRootFolder=[{6}], tgtRootFolder=[{7}]", new object[] { srcLocation.SiteID, spcopyMigrationLocation.SiteID, srcLocation.WebID, spcopyMigrationLocation.WebID, guid2, guid4, guid3, guid5 });
				this.AddTranslatedID(srcLocation.WebID, spcopyMigrationLocation.WebID);
				this.AddTranslatedID(srcLocation.SiteID, spcopyMigrationLocation.SiteID);
				this.AddTranslatedID(guid2, guid4);
				this.AddTranslatedID(guid3, guid5);
				string text3;
				this.ProcessRootObjects(xdocument2, out text3);
				this.ReplaceIDsAndUrls(xdocument, xdocument2, dictionary, text3, text, text2);
				foreach (KeyValuePair<string, XDocument> keyValuePair in dictionary)
				{
					SPConvert.WriteXDocument(azureHelper, azureContainerSas, fileLocation, keyValuePair.Key, keyValuePair.Value);
				}
				SPConvert.WriteXDocument(azureHelper, azureContainerSas, fileLocation, "RootObjectMap.xml", xdocument2);
				ULS.SendTraceTag(23208080U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finished convert.");
				return spcopyMigrationLocation;
			}
			return this.ConvertWithXmlSerializer(azureContainerSas, srcLocation, targetLocationUri, azureHelper, fileLocation);
		}

		// Token: 0x0600FD90 RID: 64912 RVA: 0x0063D370 File Offset: 0x0063B570
		private SPCopyMigrationLocation ConvertWithXmlSerializer(Uri azureContainerSas, SPCopyMigrationLocation srcLocation, Uri targetLocationUri, AzureHelperObj azureHelper, string fileLocation = null)
		{
			SPRootObjects sprootObjects = SPConvert.LoadSingleXml<SPRootObjects>(azureHelper, azureContainerSas, fileLocation, "RootObjectMap.xml");
			SPSystemData spsystemData = SPConvert.LoadSingleXml<SPSystemData>(azureHelper, azureContainerSas, fileLocation, "SystemData.xml");
			Dictionary<string, SPGenericObjectCollection1> dictionary = spsystemData.ManifestFiles.ToDictionary<SPManifestFile, string, SPGenericObjectCollection1>((SPManifestFile manifest) => manifest.Name, (SPManifestFile manifest) => SPConvert.LoadSingleXml<SPGenericObjectCollection1>(azureHelper, azureContainerSas, fileLocation, manifest.Name));
			ULS.SendTraceTag(19159116U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finished downloading XML metadata files.");
			SPCopyMigrationLocation spcopyMigrationLocation;
			string text;
			string text2;
			this.SetTargetIDMapping(sprootObjects, dictionary, targetLocationUri, srcLocation, out spcopyMigrationLocation, out text, out text2);
			string text3;
			this.ProcessRootObjects(sprootObjects, out text3);
			this.ReplaceIDsAndUrls(spsystemData, sprootObjects, dictionary, text3, text, text2);
			ULS.SendTraceTag(19159117U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Start uploading XML metadata files.");
			foreach (KeyValuePair<string, SPGenericObjectCollection1> keyValuePair in dictionary)
			{
				SPConvert.WriteSingleXml<SPGenericObjectCollection1>(azureHelper, azureContainerSas, fileLocation, keyValuePair.Key, keyValuePair.Value);
			}
			SPConvert.WriteSingleXml<SPRootObjects>(azureHelper, azureContainerSas, fileLocation, "RootObjectMap.xml", sprootObjects);
			ULS.SendTraceTag(19159118U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finished convert.");
			return spcopyMigrationLocation;
		}

		// Token: 0x0600FD91 RID: 64913 RVA: 0x0063D504 File Offset: 0x0063B704
		private void SetTargetIDMapping(SPRootObjects rootObjects, Dictionary<string, SPGenericObjectCollection1> manifests, Uri targetLocationUri, SPCopyMigrationLocation srcLocation, out SPCopyMigrationLocation dstLocation, out string dstWebUrl, out string dstServerRelativeRootLocation)
		{
			Guid guid;
			Guid guid2;
			Guid guid3;
			this.AnalyzeSource(rootObjects, manifests, srcLocation.SiteUri.ToString(), out guid, out guid2, out guid3);
			srcLocation.WebID = guid;
			Guid guid4;
			Guid guid5;
			dstLocation = this.AnalyzeTarget(targetLocationUri, out guid4, out guid5, out dstWebUrl, out dstServerRelativeRootLocation);
			ULS.SendTraceTag(24417308U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Add id mapping: srcSite=[{0}], tgtSite=[{1}], srcWeb=[{2}], tgtWeb=[{3}], srcList=[{4}], tgtList=[{5}], srcRootFolder=[{6}], tgtRootFolder=[{7}]", new object[] { srcLocation.SiteID, dstLocation.SiteID, srcLocation.WebID, dstLocation.WebID, guid2, guid4, guid3, guid5 });
			this.AddTranslatedID(srcLocation.WebID, dstLocation.WebID);
			this.AddTranslatedID(srcLocation.SiteID, dstLocation.SiteID);
			this.AddTranslatedID(guid2, guid4);
			this.AddTranslatedID(guid3, guid5);
		}

		// Token: 0x0600FD92 RID: 64914 RVA: 0x0063D614 File Offset: 0x0063B814
		private void AnalyzeSource(SPRootObjects rootObjects, Dictionary<string, SPGenericObjectCollection1> manifests, string srcSiteUrl, out Guid webID, out Guid srcListID, out Guid srcRootFolderID)
		{
			ULS.SendTraceTag(19159119U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Start analyzing source.");
			webID = Guid.Empty;
			srcListID = Guid.Empty;
			srcRootFolderID = Guid.Empty;
			if (rootObjects.RootObject == null)
			{
				throw new SPException("No root object is found in RootObjectMap.Xml.");
			}
			List<string> list = rootObjects.RootObject.Select<SPRootObject, string>((SPRootObject obj) => obj.Id).ToList<string>();
			ULS.SendTraceTag(23208081U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Got {0} root objects.", new object[] { list.Count });
			foreach (KeyValuePair<string, SPGenericObjectCollection1> keyValuePair in manifests)
			{
				if (keyValuePair.Value == null)
				{
					throw new SPException("Manifest file is null.");
				}
				foreach (SPGenericObject spgenericObject in keyValuePair.Value.SPObject)
				{
					if (spgenericObject == null)
					{
						throw new SPException("spObject node in manifest file is null.");
					}
					if (string.IsNullOrEmpty(spgenericObject.Id))
					{
						throw new SPException("spObject Id is null.");
					}
					if (spgenericObject.ObjectType == SPObjectType.SPListItem && list.Contains(spgenericObject.Id))
					{
						ULS.SendTraceTag(22288322U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Analyzing root list item object {0}", new object[] { spgenericObject.Id });
						srcListID = new Guid(spgenericObject.ParentId);
						SPListItem splistItem = (SPListItem)spgenericObject.Item;
						srcRootFolderID = new Guid(splistItem.ParentFolderId);
						webID = new Guid(spgenericObject.ParentWebId);
						ULS.SendTraceTag(19159120U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finish analyzing source.");
						return;
					}
				}
			}
			string text = "Failed to locate the source list or root folder ID.";
			ULS.SendTraceTag(18638866U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text);
			throw new InvalidOperationException(text);
		}

		// Token: 0x0600FD93 RID: 64915 RVA: 0x0063D85C File Offset: 0x0063BA5C
		private void AnalyzeSource(XDocument rootObjectsDocument, Dictionary<string, XDocument> manifestDocuments, string srcSiteUrl, out Guid webID, out Guid srcListID, out Guid srcRootFolderID)
		{
			ULS.SendTraceTag(23208082U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Start analyzing source.");
			webID = Guid.Empty;
			srcListID = Guid.Empty;
			srcRootFolderID = Guid.Empty;
			List<string> list = (from root in rootObjectsDocument.Descendants(this._nsRootObject + "RootObject")
				select root.Attribute("Id").Value).ToList<string>();
			ULS.SendTraceTag(23208083U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Got {0} root objects.", new object[] { list.Count });
			foreach (XDocument xdocument in manifestDocuments.Values)
			{
				foreach (XElement xelement in xdocument.Descendants(this._nsManifest + "SPObject"))
				{
					if (xelement.Attribute("ObjectType") == null || xelement.Attribute("Id") == null)
					{
						throw new SPException("No ObjectType or Id attribute is found on SPObject element.");
					}
					if (xelement.Attribute("ObjectType").Value.Equals(SPObjectType.SPListItem.ToString()) && list.Contains(xelement.Attribute("Id").Value))
					{
						ULS.SendTraceTag(23208084U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Analyzing root list item object {0}", new object[] { xelement.Attribute("Id").Value });
						srcListID = new Guid(xelement.Attribute("ParentId").Value);
						webID = new Guid(xelement.Attribute("ParentWebId").Value);
						XElement xelement2 = xelement.Element(this._nsManifest + "ListItem");
						srcRootFolderID = new Guid(xelement2.Attribute("ParentFolderId").Value);
						ULS.SendTraceTag(23208085U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finish analyzing source.");
						return;
					}
				}
			}
			string text = "Failed to locate the source list or root folder ID.";
			ULS.SendTraceTag(23208086U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text);
			throw new InvalidOperationException(text);
		}

		// Token: 0x0600FD94 RID: 64916 RVA: 0x0063DB24 File Offset: 0x0063BD24
		internal SPCopyMigrationLocation AnalyzeTarget(Uri targetLocationUri, out Guid dstListID, out Guid dstRootFolderID, out string dstWebUrl, out string dstServerRelativeRootLocation)
		{
			ULS.SendTraceTag(19159121U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Start analyzing target.");
			string text = Uri.UnescapeDataString(targetLocationUri.AbsoluteUri);
			string text2 = Uri.UnescapeDataString(targetLocationUri.AbsolutePath);
			dstServerRelativeRootLocation = text2.Trim(new char[] { '/' });
			SPCopyMigrationLocation spcopyMigrationLocation = null;
			dstWebUrl = string.Empty;
			dstListID = Guid.Empty;
			dstRootFolderID = Guid.Empty;
			try
			{
				using (SPSite spsite = new SPSite(text))
				{
					using (SPWeb spweb = spsite.OpenWeb())
					{
						dstWebUrl = spweb.ServerRelativeUrl;
						spcopyMigrationLocation = new SPCopyMigrationLocation
						{
							WebID = spweb.ID,
							SiteID = spsite.ID,
							SiteUri = new Uri(spsite.Url),
							ContentDatabaseID = spsite.ContentDatabaseId,
							SubscriptionID = spsite.SafeSubScriptionId,
							WebUri = new Uri(spweb.Url),
							DestinationUri = targetLocationUri
						};
						ULS.SendTraceTag(22118989U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Getting list object for target location [{0}]. SiteId: [{1}], WebId: [{2}]", new object[] { text, spsite.ID, spweb.ID });
						Microsoft.SharePoint.SPList splist;
						if (!SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob"))
						{
							splist = spweb.GetList(SPResourcePath.FromUri(targetLocationUri));
						}
						else
						{
							splist = spweb.GetList(text);
						}
						dstListID = splist.ID;
						SPFolder spfolder;
						if (!SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob"))
						{
							spfolder = spweb.GetFileOrFolderObject(SPResourcePath.FromUri(targetLocationUri)) as SPFolder;
						}
						else
						{
							spfolder = spweb.GetFileOrFolderObject(text2) as SPFolder;
						}
						if (spfolder != null)
						{
							dstRootFolderID = spfolder.UniqueId;
						}
					}
				}
			}
			catch (Exception ex)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "Failed to access target site. ex:{0}", new object[] { ex });
				ULS.SendTraceTag(18638867U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text3);
				throw;
			}
			if (dstRootFolderID == Guid.Empty)
			{
				string text4 = string.Format(CultureInfo.InvariantCulture, "Failed to identify the target parent folder id for {0}.", new object[] { targetLocationUri });
				ULS.SendTraceTag(18638868U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text4);
				throw new InvalidOperationException(text4);
			}
			ULS.SendTraceTag(19159122U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finish analyzing target.");
			return spcopyMigrationLocation;
		}

		// Token: 0x0600FD95 RID: 64917 RVA: 0x0063DE20 File Offset: 0x0063C020
		private void ProcessRootObjects(SPRootObjects rootObjects, out string serverRelativeRootLocation)
		{
			List<SPRootObject> list = rootObjects.RootObject.Where<SPRootObject>((SPRootObject ro) => ro.Type != Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRootObjectMap.SPDeploymentObjectType.List && ro.Type != Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRootObjectMap.SPDeploymentObjectType.Site && ro.Type != Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRootObjectMap.SPDeploymentObjectType.Web).ToList<SPRootObject>();
			string text = null;
			serverRelativeRootLocation = null;
			foreach (SPRootObject sprootObject in list)
			{
				if (text == null)
				{
					text = sprootObject.WebUrl;
				}
				else if (!text.Equals(sprootObject.WebUrl, StringComparison.OrdinalIgnoreCase))
				{
					string text2 = "Objects must be from the same web.";
					ULS.SendTraceTag(18638869U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text2);
					throw new InvalidOperationException(text2);
				}
				string[] array = sprootObject.Url.Split(new char[] { '/' });
				string text3 = array[array.Length - 1];
				string text4 = sprootObject.Url.Substring(0, sprootObject.Url.LastIndexOf(text3, StringComparison.OrdinalIgnoreCase));
				if (serverRelativeRootLocation == null)
				{
					serverRelativeRootLocation = text4;
				}
				else if (!serverRelativeRootLocation.Equals(text4, StringComparison.OrdinalIgnoreCase))
				{
					string text5 = "Root objects must be exported from the same folder level.";
					ULS.SendTraceTag(18638870U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text5);
					throw new InvalidOperationException(text5);
				}
			}
			if (serverRelativeRootLocation == null || text == null)
			{
				string text6 = string.Format(CultureInfo.InvariantCulture, "Could not set serverRelativeRootLocation or webUrl with {0} root objects", new object[] { list.Count<SPRootObject>() });
				ULS.SendTraceTag(18638871U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text6);
				throw new InvalidOperationException(text6);
			}
			serverRelativeRootLocation = serverRelativeRootLocation.Trim(new char[] { '/' });
		}

		// Token: 0x0600FD96 RID: 64918 RVA: 0x0063DFBC File Offset: 0x0063C1BC
		private void ProcessRootObjects(XDocument rootObjectsDocument, out string serverRelativeRootLocation)
		{
			string text = null;
			serverRelativeRootLocation = null;
			foreach (XElement xelement in rootObjectsDocument.Descendants(this._nsRootObject + "RootObject"))
			{
				if (text == null)
				{
					text = xelement.Attribute("WebUrl").Value;
				}
				else if (!text.Equals(xelement.Attribute("WebUrl").Value, StringComparison.OrdinalIgnoreCase))
				{
					string text2 = "Objects must be from the same web.";
					ULS.SendTraceTag(23208087U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text2);
					throw new InvalidOperationException(text2);
				}
				string value = xelement.Attribute("Url").Value;
				string[] array = value.Split(new char[] { '/' });
				string text3 = array[array.Length - 1];
				string text4 = value.Substring(0, value.LastIndexOf(text3, StringComparison.OrdinalIgnoreCase));
				if (serverRelativeRootLocation == null)
				{
					serverRelativeRootLocation = text4;
				}
				else if (!serverRelativeRootLocation.Equals(text4, StringComparison.OrdinalIgnoreCase))
				{
					string text5 = "Root objects must be exported from the same folder level.";
					ULS.SendTraceTag(23208088U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text5);
					throw new InvalidOperationException(text5);
				}
			}
			if (serverRelativeRootLocation == null || text == null)
			{
				string text6 = string.Format(CultureInfo.InvariantCulture, "Could not set serverRelativeRootLocation or webUrl from root object map.", new object[0]);
				ULS.SendTraceTag(23208089U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text6);
				throw new InvalidOperationException(text6);
			}
			serverRelativeRootLocation = serverRelativeRootLocation.Trim(new char[] { '/' });
		}

		// Token: 0x0600FD97 RID: 64919 RVA: 0x0063E15C File Offset: 0x0063C35C
		private void ReplaceIDsAndUrls(SPSystemData systemData, SPRootObjects rootObjects, Dictionary<string, SPGenericObjectCollection1> manifests, string srcServerRelativeRootLocation, string dstWebLocation, string dstServerRelativeRootLocation)
		{
			foreach (SPRootObject sprootObject in rootObjects.RootObject)
			{
				sprootObject.Id = this.GetTranslatedID(sprootObject.Id);
				sprootObject.ParentId = this.GetTranslatedID(sprootObject.ParentId);
				sprootObject.WebUrl = dstWebLocation;
				sprootObject.Url = this.ReparentUrl(sprootObject.Url, srcServerRelativeRootLocation, dstServerRelativeRootLocation);
			}
			foreach (KeyValuePair<string, SPGenericObjectCollection1> keyValuePair in manifests)
			{
				foreach (SPGenericObject spgenericObject in keyValuePair.Value.SPObject)
				{
					spgenericObject.Id = this.GetTranslatedID(spgenericObject.Id);
					spgenericObject.ParentId = this.GetTranslatedID(spgenericObject.ParentId);
					spgenericObject.ParentWebId = this.GetTranslatedID(spgenericObject.ParentWebId);
					spgenericObject.ParentWebUrl = dstWebLocation;
					spgenericObject.Url = this.ReparentUrl(spgenericObject.Url, srcServerRelativeRootLocation, dstServerRelativeRootLocation);
					if (spgenericObject.ObjectType == SPObjectType.SPFile)
					{
						SPFile spfile = (SPFile)spgenericObject.Item;
						spfile.Id = this.GetTranslatedID(spfile.Id);
						spfile.ParentId = this.GetTranslatedID(spfile.ParentId);
						spfile.ParentWebId = this.GetTranslatedID(spfile.ParentWebId);
						spfile.ParentWebUrl = spgenericObject.ParentWebUrl;
						spfile.ListId = this.GetTranslatedID(spfile.ListId);
						spfile.Url = spgenericObject.Url.Substring(dstWebLocation.Length).TrimStart(new char[] { '/' });
						if (spfile.Versions != null)
						{
							foreach (SPFile spfile2 in spfile.Versions)
							{
								spfile2.Url = spfile.Url;
								spfile2.ParentWebId = spfile.ParentWebId;
								spfile2.Id = spfile.Id;
							}
						}
					}
					else if (spgenericObject.ObjectType == SPObjectType.SPFolder)
					{
						SPFolder spfolder = (SPFolder)spgenericObject.Item;
						spfolder.Id = spgenericObject.Id;
						spfolder.ParentFolderId = spgenericObject.ParentId;
						spfolder.ParentWebId = spgenericObject.ParentWebId;
						spfolder.ParentWebUrl = spgenericObject.ParentWebUrl;
						spfolder.ContainingDocumentLibrary = this.GetTranslatedID(spfolder.ContainingDocumentLibrary);
						spfolder.Url = spgenericObject.Url.Substring(dstWebLocation.Length).TrimStart(new char[] { '/' });
					}
					else
					{
						if (spgenericObject.ObjectType != SPObjectType.SPListItem)
						{
							string text = string.Format(CultureInfo.InvariantCulture, "Unexpected object type. Found {0}", new object[] { spgenericObject.ObjectType });
							ULS.SendTraceTag(18638872U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text);
							throw new InvalidOperationException(text);
						}
						SPListItem splistItem = (SPListItem)spgenericObject.Item;
						splistItem.Id = spgenericObject.Id;
						splistItem.ParentWebId = spgenericObject.ParentWebId;
						splistItem.DocId = this.GetTranslatedID(splistItem.DocId);
						splistItem.DirName = this.ReparentUrl(splistItem.DirName, srcServerRelativeRootLocation, dstServerRelativeRootLocation);
						splistItem.ParentListId = this.GetTranslatedID(splistItem.ParentListId);
						splistItem.ParentFolderId = this.GetTranslatedID(splistItem.ParentFolderId);
						splistItem.FileUrl = spgenericObject.Url.Substring(spgenericObject.ParentWebUrl.Length).TrimStart(new char[] { '/' });
						SPListItemVersionCollection splistItemVersionCollection = (SPListItemVersionCollection)splistItem.Items.FirstOrDefault<object>((object i) => i is SPListItemVersionCollection);
						if (splistItemVersionCollection != null && splistItemVersionCollection.ListItem != null)
						{
							foreach (SPListItem splistItem2 in splistItemVersionCollection.ListItem)
							{
								splistItem2.Id = splistItem.Id;
								splistItem2.ParentWebId = splistItem.ParentWebId;
								splistItem2.ParentListId = splistItem.ParentListId;
								splistItem2.DirName = splistItem.DirName;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600FD98 RID: 64920 RVA: 0x0063E5C0 File Offset: 0x0063C7C0
		private void ReplaceIDsAndUrls(XDocument systemDataDocument, XDocument rootObjectsDocument, Dictionary<string, XDocument> manifestDocuments, string srcServerRelativeRootLocation, string dstWebLocation, string dstServerRelativeRootLocation)
		{
			foreach (XElement xelement in rootObjectsDocument.Descendants(this._nsRootObject + "RootObject"))
			{
				xelement.Attribute("Id").Value = this.GetTranslatedID(xelement.Attribute("Id").Value);
				xelement.Attribute("ParentId").Value = this.GetTranslatedID(xelement.Attribute("ParentId").Value);
				xelement.Attribute("WebUrl").Value = dstWebLocation;
				xelement.Attribute("Url").Value = this.ReparentUrl(xelement.Attribute("Url").Value, srcServerRelativeRootLocation, dstServerRelativeRootLocation);
			}
			foreach (XDocument xdocument in manifestDocuments.Values)
			{
				foreach (XElement xelement2 in xdocument.Descendants(this._nsManifest + "SPObject"))
				{
					xelement2.Attribute("Id").Value = this.GetTranslatedID(xelement2.Attribute("Id").Value);
					xelement2.Attribute("ParentId").Value = this.GetTranslatedID(xelement2.Attribute("ParentId").Value);
					xelement2.Attribute("ParentWebId").Value = this.GetTranslatedID(xelement2.Attribute("ParentWebId").Value);
					xelement2.Attribute("ParentWebUrl").Value = dstWebLocation;
					xelement2.Attribute("Url").Value = this.ReparentUrl(xelement2.Attribute("Url").Value, srcServerRelativeRootLocation, dstServerRelativeRootLocation);
					if (xelement2.Attribute("ObjectType").Value.Equals(SPObjectType.SPFile.ToString()))
					{
						XElement xelement3 = xelement2.Element(this._nsManifest + "File");
						xelement3.Attribute("Id").Value = this.GetTranslatedID(xelement3.Attribute("Id").Value);
						xelement3.Attribute("ParentId").Value = this.GetTranslatedID(xelement3.Attribute("ParentId").Value);
						xelement3.Attribute("ParentWebId").Value = this.GetTranslatedID(xelement3.Attribute("ParentWebId").Value);
						xelement3.Attribute("ParentWebUrl").Value = dstWebLocation;
						xelement3.Attribute("ListId").Value = this.GetTranslatedID(xelement3.Attribute("ListId").Value);
						xelement3.Attribute("Url").Value = xelement2.Attribute("Url").Value.Substring(dstWebLocation.Length).TrimStart(new char[] { '/' });
						using (IEnumerator<XElement> enumerator4 = xelement3.Descendants(this._nsManifest + "File").GetEnumerator())
						{
							while (enumerator4.MoveNext())
							{
								XElement xelement4 = enumerator4.Current;
								xelement4.Attribute("Url").Value = xelement3.Attribute("Url").Value;
								xelement4.Attribute("ParentWebId").Value = xelement3.Attribute("ParentWebId").Value;
								xelement4.Attribute("Id").Value = xelement3.Attribute("Id").Value;
							}
							continue;
						}
					}
					if (!xelement2.Attribute("ObjectType").Value.Equals(SPObjectType.SPFolder.ToString()))
					{
						if (xelement2.Attribute("ObjectType").Value.Equals(SPObjectType.SPListItem.ToString()))
						{
							XElement xelement5 = xelement2.Element(this._nsManifest + "ListItem");
							xelement5.Attribute("Id").Value = xelement2.Attribute("Id").Value;
							xelement5.Attribute("ParentWebId").Value = xelement2.Attribute("ParentWebId").Value;
							xelement5.Attribute("DocId").Value = this.GetTranslatedID(xelement5.Attribute("DocId").Value);
							xelement5.Attribute("DirName").Value = this.ReparentUrl(xelement5.Attribute("DirName").Value, srcServerRelativeRootLocation, dstServerRelativeRootLocation);
							xelement5.Attribute("ParentListId").Value = this.GetTranslatedID(xelement5.Attribute("ParentListId").Value);
							xelement5.Attribute("ParentFolderId").Value = this.GetTranslatedID(xelement5.Attribute("ParentFolderId").Value);
							xelement5.Attribute("FileUrl").Value = xelement2.Attribute("Url").Value.Substring(xelement2.Attribute("ParentWebUrl").Value.Length).TrimStart(new char[] { '/' });
							using (IEnumerator<XElement> enumerator5 = xelement5.Descendants(this._nsManifest + "ListItem").GetEnumerator())
							{
								while (enumerator5.MoveNext())
								{
									XElement xelement6 = enumerator5.Current;
									xelement6.Attribute("Id").Value = xelement5.Attribute("Id").Value;
									xelement6.Attribute("ParentWebId").Value = xelement5.Attribute("ParentWebId").Value;
									xelement6.Attribute("ParentListId").Value = xelement5.Attribute("ParentListId").Value;
									xelement6.Attribute("DirName").Value = xelement5.Attribute("DirName").Value;
								}
								continue;
							}
						}
						string text = string.Format(CultureInfo.InvariantCulture, "Unexpected object type. Found {0}", new object[] { xelement2.Attribute("ObjectType").Value });
						ULS.SendTraceTag(23208090U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text);
						throw new InvalidOperationException(text);
					}
					XElement xelement7 = xelement2.Element(this._nsManifest + "Folder");
					xelement7.Attribute("Id").Value = xelement2.Attribute("Id").Value;
					xelement7.Attribute("ParentFolderId").Value = xelement2.Attribute("ParentId").Value;
					xelement7.Attribute("ParentWebId").Value = xelement2.Attribute("ParentWebId").Value;
					xelement7.Attribute("ParentWebUrl").Value = xelement2.Attribute("ParentWebUrl").Value;
					xelement7.Attribute("ContainingDocumentLibrary").Value = this.GetTranslatedID(xelement7.Attribute("ContainingDocumentLibrary").Value);
					xelement7.Attribute("Url").Value = xelement2.Attribute("Url").Value.Substring(dstWebLocation.Length).TrimStart(new char[] { '/' });
				}
			}
		}

		// Token: 0x0600FD99 RID: 64921 RVA: 0x0063EF34 File Offset: 0x0063D134
		private string GetTranslatedID(string oldID)
		{
			if (!this._idTranslation.ContainsKey(oldID))
			{
				this._idTranslation[oldID] = Guid.NewGuid().ToString();
			}
			return this._idTranslation[oldID];
		}

		// Token: 0x0600FD9A RID: 64922 RVA: 0x0063EF7A File Offset: 0x0063D17A
		private void AddTranslatedID(Guid oldID, Guid newID)
		{
			this._idTranslation[oldID.ToString()] = newID.ToString();
		}

		// Token: 0x0600FD9B RID: 64923 RVA: 0x0063EFA4 File Offset: 0x0063D1A4
		private string ReparentUrl(string url, string oldPath, string newPath)
		{
			bool flag = url.StartsWith("/", StringComparison.OrdinalIgnoreCase);
			string text = url.TrimStart(new char[] { '/' });
			if (text.StartsWith(oldPath, StringComparison.OrdinalIgnoreCase))
			{
				return (flag ? "/" : "") + newPath + "/" + text.Substring(oldPath.Length).TrimStart(new char[] { '/' });
			}
			return url;
		}

		// Token: 0x0600FD9C RID: 64924 RVA: 0x0063F12C File Offset: 0x0063D32C
		private void RemoveDisallowedElements(SPGenericObjectCollection1 manifest, string srcServerRelativeListUrl)
		{
			IEnumerable<SPGenericObject> enumerable = manifest.SPObject.ToList<SPGenericObject>();
			string sourceObjectFormsServerRelativeUrl = srcServerRelativeListUrl + "/forms";
			enumerable = enumerable.Where<SPGenericObject>((SPGenericObject o) => (o.ObjectType != SPObjectType.SPFolder && o.ObjectType != SPObjectType.SPFile) || (!o.Url.Equals(sourceObjectFormsServerRelativeUrl, StringComparison.OrdinalIgnoreCase) && !o.Url.StartsWith(sourceObjectFormsServerRelativeUrl + "/", StringComparison.OrdinalIgnoreCase)));
			enumerable = enumerable.Where<SPGenericObject>((SPGenericObject o) => o.ObjectType == SPObjectType.SPFile || o.ObjectType == SPObjectType.SPFolder || o.ObjectType == SPObjectType.SPListItem);
			enumerable = enumerable.Where<SPGenericObject>(delegate(SPGenericObject o)
			{
				if (o.ObjectType == SPObjectType.SPListItem)
				{
					return !((SPListItem)o.Item).Items.Any<object>((object i) => i is SPEventReceiverDefinitionCollection || i is SPLinkCollection);
				}
				return true;
			});
			(from o in enumerable
				where o.ObjectType == SPObjectType.SPFile
				select o.Item as SPFile).ToList<SPFile>().ForEach(delegate(SPFile f)
			{
				f.Links = new SPLink[0];
				f.EventReceivers = new SPEventReceiverDefinition[0];
			});
			manifest.SPObject = enumerable.ToArray<SPGenericObject>();
		}

		// Token: 0x0600FD9D RID: 64925 RVA: 0x0063F230 File Offset: 0x0063D430
		private static T LoadSingleXml<T>(AzureHelperObj azureHelper, Uri azureContainerSas, string fileLocation, string blobName)
		{
			using (new SPMonitoredScope("SPConvert LoadSingleXml", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter()
			}))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				if (azureHelper != null && azureContainerSas != null)
				{
					Stream stream = null;
					try
					{
						string text;
						long num;
						azureHelper.DownloadToStream(null, azureContainerSas.AbsoluteUri, blobName, null, null, out stream, out text, out num);
						SPConvert.RemoveInvalidCharacters(fileLocation, blobName, ref stream);
						return (T)((object)xmlSerializer.Deserialize(stream));
					}
					catch (Exception)
					{
						return default(T);
					}
					finally
					{
						if (stream != null)
						{
							stream.Close();
						}
					}
				}
				if (!string.IsNullOrEmpty(fileLocation) && Directory.Exists(fileLocation))
				{
					Stream stream2 = null;
					try
					{
						stream2 = File.OpenRead(Path.Combine(fileLocation, blobName));
						SPConvert.RemoveInvalidCharacters(fileLocation, blobName, ref stream2);
						return (T)((object)xmlSerializer.Deserialize(stream2));
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(25204514U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Error occured while reading the file {0} for fixing the invalid xml characters. Exception: {1}", new object[] { blobName, ex });
						return default(T);
					}
					finally
					{
						if (stream2 != null)
						{
							stream2.Close();
						}
					}
				}
				throw new SPException("No Azure location or local file path location is provided to read the manifests.");
			}
			T t;
			return t;
		}

		// Token: 0x0600FD9E RID: 64926 RVA: 0x0063F3A4 File Offset: 0x0063D5A4
		private XDocument LoadXDocument(AzureHelperObj azureHelper, Uri azureContainerSas, string fileName, string fileLocation = null)
		{
			Stream stream = null;
			XDocument xdocument2;
			try
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				if (azureHelper != null && azureContainerSas != null)
				{
					string text;
					long num;
					azureHelper.DownloadToStream(null, azureContainerSas.AbsoluteUri, fileName, null, null, out stream, out text, out num);
				}
				else
				{
					if (string.IsNullOrEmpty(fileLocation) || !Directory.Exists(fileLocation))
					{
						throw new SPException("No Azure location or local file path location is provided to read the manifests.");
					}
					stream = File.OpenRead(Path.Combine(fileLocation, fileName));
				}
				SPConvert.RemoveInvalidCharacters(fileLocation, fileName, ref stream);
				XDocument xdocument = XDocument.Load(stream);
				stopwatch.Stop();
				ULS.SendTraceTag(23208091U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Loaded {0} in {1}ms.", new object[] { fileName, stopwatch.ElapsedMilliseconds });
				xdocument2 = xdocument;
			}
			finally
			{
				if (stream != null)
				{
					stream.Dispose();
				}
			}
			return xdocument2;
		}

		// Token: 0x0600FD9F RID: 64927 RVA: 0x0063F480 File Offset: 0x0063D680
		private static void RemoveInvalidCharacters(string fileLocation, string fileName, ref Stream stream)
		{
			try
			{
				SPConvert.GenerateInvalidXmlCharsList();
				if (SPConvert._invalidXmlCharsEncoded != null && SPConvert._invalidXmlCharsEncoded.Count > 0)
				{
					string text2;
					if (!string.IsNullOrEmpty(fileLocation) && Directory.Exists(fileLocation))
					{
						string text = string.Format("Updated_{0}", fileName);
						text2 = Path.Combine(fileLocation, text);
					}
					else
					{
						string text = string.Format("{0}_{1}", Guid.NewGuid(), fileName);
						text2 = Path.Combine(Path.GetTempPath(), text);
					}
					using (TextWriter textWriter = File.CreateText(text2))
					{
						using (TextReader textReader = new StreamReader(stream))
						{
							string text3;
							while ((text3 = textReader.ReadLine()) != null)
							{
								string text4 = text3;
								foreach (string text5 in SPConvert._invalidXmlCharsEncoded)
								{
									try
									{
										text4 = Regex.Replace(text4, text5, string.Empty, RegexOptions.IgnoreCase);
									}
									catch (Exception ex)
									{
										ULS.SendTraceTag(25809943U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Error occured during the removal of invalid XML character {0:X} from {1}. Exception: {2}", new object[] { text5, fileName, ex.Message });
									}
								}
								textWriter.WriteLine(text4);
							}
						}
					}
					stream = File.OpenRead(text2);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(24973660U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Error occured during the removal of invalid XML characters from {0}. Exception: {1}", new object[] { fileName, ex2 });
			}
		}

		// Token: 0x0600FDA0 RID: 64928 RVA: 0x0063F66C File Offset: 0x0063D86C
		private static void GenerateInvalidXmlCharsList()
		{
			try
			{
				if (SPConvert._invalidXmlCharsEncoded == null)
				{
					SPConvert._invalidXmlCharsEncoded = new List<string>();
					for (int i = 0; i <= 65535; i++)
					{
						char c = global::System.Convert.ToChar(i);
						if (char.IsControl(c) && !XmlConvert.IsXmlChar(c))
						{
							string text = string.Format("&#x{0:X};", global::System.Convert.ToUInt32(c));
							SPConvert._invalidXmlCharsEncoded.Add(text);
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPConvert._invalidXmlCharsEncoded = null;
				ULS.SendTraceTag(24973661U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Error generating invalid xml chars list. Exception: {0}", new object[] { ex });
			}
		}

		// Token: 0x0600FDA1 RID: 64929 RVA: 0x0063F714 File Offset: 0x0063D914
		private static void WriteSingleXml<T>(AzureHelperObj azureHelper, Uri azureContainerSas, string fileLocation, string blobName, T item)
		{
			using (new SPMonitoredScope("SPConvert WriteSingleXml", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter()
			}))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				if (azureHelper != null && azureContainerSas != null)
				{
					using (Stream stream = SPUtility.CreateCoordinatedStreamBuffer(0L))
					{
						xmlSerializer.Serialize(stream, item);
						stream.Seek(0L, SeekOrigin.Begin);
						azureHelper.UploadFromStream(azureContainerSas.AbsoluteUri, stream, blobName);
						goto IL_00B8;
					}
				}
				if (!string.IsNullOrEmpty(fileLocation) && Directory.Exists(fileLocation))
				{
					using (StreamWriter streamWriter = new StreamWriter(Path.Combine(fileLocation, blobName)))
					{
						xmlSerializer.Serialize(streamWriter, item);
						goto IL_00B8;
					}
				}
				throw new SPException("No Azure location or local file path location is provided to write the manifests.");
				IL_00B8:;
			}
		}

		// Token: 0x0600FDA2 RID: 64930 RVA: 0x0063F810 File Offset: 0x0063DA10
		private static void WriteXDocument(AzureHelperObj azureHelper, Uri azureContainerSas, string fileLocation, string blobName, XDocument xd)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			if (azureHelper != null && azureContainerSas != null)
			{
				using (Stream stream = SPUtility.CreateCoordinatedStreamBuffer(0L))
				{
					xd.Save(stream);
					stream.Seek(0L, SeekOrigin.Begin);
					azureHelper.UploadFromStream(azureContainerSas.AbsoluteUri, stream, blobName);
					goto IL_0077;
				}
			}
			if (string.IsNullOrEmpty(fileLocation) || !Directory.Exists(fileLocation))
			{
				throw new SPException("No Azure location or local file path location is provided to write the manifests.");
			}
			xd.Save(Path.Combine(fileLocation, blobName));
			IL_0077:
			stopwatch.Stop();
			ULS.SendTraceTag(23208092U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Saved {0} in {1}ms.", new object[] { blobName, stopwatch.ElapsedMilliseconds });
		}

		// Token: 0x04009C4D RID: 40013
		private const string ExportSettingsFileName = "ExportSettings.xml";

		// Token: 0x04009C4E RID: 40014
		private const string LookupListMapFileName = "LookupListMap.xml";

		// Token: 0x04009C4F RID: 40015
		private const string RootObjectMapFileName = "RootObjectMap.xml";

		// Token: 0x04009C50 RID: 40016
		private const string RequirementsFileName = "Requirements.xml";

		// Token: 0x04009C51 RID: 40017
		private const string SystemDataFileName = "SystemData.xml";

		// Token: 0x04009C52 RID: 40018
		private const string UserGroupFileName = "UserGroup.xml";

		// Token: 0x04009C53 RID: 40019
		private const string ViewFormsListFileName = "ViewFormsList.xml";

		// Token: 0x04009C54 RID: 40020
		private XNamespace _nsSystemData = "urn:deployment-systemdata-schema";

		// Token: 0x04009C55 RID: 40021
		private XNamespace _nsRootObject = "urn:deployment-rootobjectmap-schema";

		// Token: 0x04009C56 RID: 40022
		private XNamespace _nsManifest = "urn:deployment-manifest-schema";

		// Token: 0x04009C57 RID: 40023
		private Dictionary<string, string> _idTranslation;

		// Token: 0x04009C58 RID: 40024
		[ThreadStatic]
		private static List<string> _invalidXmlCharsEncoded;
	}
}
