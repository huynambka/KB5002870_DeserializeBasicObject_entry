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

namespace Microsoft.SharePoint.Deployment;

internal class SPConvert
{
	private const string ExportSettingsFileName = "ExportSettings.xml";

	private const string LookupListMapFileName = "LookupListMap.xml";

	private const string RootObjectMapFileName = "RootObjectMap.xml";

	private const string RequirementsFileName = "Requirements.xml";

	private const string SystemDataFileName = "SystemData.xml";

	private const string UserGroupFileName = "UserGroup.xml";

	private const string ViewFormsListFileName = "ViewFormsList.xml";

	private XNamespace _nsSystemData = "urn:deployment-systemdata-schema";

	private XNamespace _nsRootObject = "urn:deployment-rootobjectmap-schema";

	private XNamespace _nsManifest = "urn:deployment-manifest-schema";

	private Dictionary<string, string> _idTranslation;

	[ThreadStatic]
	private static List<string> _invalidXmlCharsEncoded;

	internal SPCopyMigrationLocation Convert(Uri azureContainerSas, SPCopyMigrationLocation srcLocation, Uri targetLocationUri, AzureHelperObj azureHelper, string fileLocation = null)
	{
		_idTranslation = new Dictionary<string, string>();
		ULS.SendTraceTag(19159115u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Starting convert, target location: [{0}]", new object[1] { targetLocationUri.AbsoluteUri }));
		return ConvertWithXDocument(azureContainerSas, srcLocation, targetLocationUri, azureHelper, fileLocation);
	}

	private SPCopyMigrationLocation ConvertWithXDocument(Uri azureContainerSas, SPCopyMigrationLocation srcLocation, Uri targetLocationUri, AzureHelperObj azureHelper, string fileLocation = null)
	{
		XDocument xDocument = LoadXDocument(azureHelper, azureContainerSas, "SystemData.xml", fileLocation);
		int num = 6;
		try
		{
			if (SPFarm.Local.Properties.ContainsKey("MaxObjectsForXDocument") && int.TryParse(SPFarm.Local.Properties["MaxObjectsForXDocument"].ToString(), out var result))
			{
				num = result;
			}
		}
		catch
		{
		}
		if (long.Parse(xDocument.Root.Element(_nsSystemData + "SchemaVersion").Attribute("ObjectsProcessed").Value) <= num)
		{
			XDocument xDocument2 = LoadXDocument(azureHelper, azureContainerSas, "RootObjectMap.xml", fileLocation);
			Dictionary<string, XDocument> dictionary = new Dictionary<string, XDocument>();
			foreach (XElement item in xDocument.Descendants(_nsSystemData + "ManifestFile"))
			{
				string value = item.Attribute("Name").Value;
				dictionary.Add(value, LoadXDocument(azureHelper, azureContainerSas, value, fileLocation));
			}
			AnalyzeSource(xDocument2, dictionary, srcLocation.SiteUri.ToString(), out var webID, out var srcListID, out var srcRootFolderID);
			Guid dstListID;
			Guid dstRootFolderID;
			string dstWebUrl;
			string dstServerRelativeRootLocation;
			SPCopyMigrationLocation sPCopyMigrationLocation = AnalyzeTarget(targetLocationUri, out dstListID, out dstRootFolderID, out dstWebUrl, out dstServerRelativeRootLocation);
			srcLocation.WebID = webID;
			ULS.SendTraceTag(24417307u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Add id mapping: srcSite=[{0}], tgtSite=[{1}], srcWeb=[{2}], tgtWeb=[{3}], srcList=[{4}], tgtList=[{5}], srcRootFolder=[{6}], tgtRootFolder=[{7}]", srcLocation.SiteID, sPCopyMigrationLocation.SiteID, srcLocation.WebID, sPCopyMigrationLocation.WebID, srcListID, dstListID, srcRootFolderID, dstRootFolderID);
			AddTranslatedID(srcLocation.WebID, sPCopyMigrationLocation.WebID);
			AddTranslatedID(srcLocation.SiteID, sPCopyMigrationLocation.SiteID);
			AddTranslatedID(srcListID, dstListID);
			AddTranslatedID(srcRootFolderID, dstRootFolderID);
			ProcessRootObjects(xDocument2, out var serverRelativeRootLocation);
			ReplaceIDsAndUrls(xDocument, xDocument2, dictionary, serverRelativeRootLocation, dstWebUrl, dstServerRelativeRootLocation);
			foreach (KeyValuePair<string, XDocument> item2 in dictionary)
			{
				WriteXDocument(azureHelper, azureContainerSas, fileLocation, item2.Key, item2.Value);
			}
			WriteXDocument(azureHelper, azureContainerSas, fileLocation, "RootObjectMap.xml", xDocument2);
			ULS.SendTraceTag(23208080u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finished convert.");
			return sPCopyMigrationLocation;
		}
		return ConvertWithXmlSerializer(azureContainerSas, srcLocation, targetLocationUri, azureHelper, fileLocation);
	}

	private SPCopyMigrationLocation ConvertWithXmlSerializer(Uri azureContainerSas, SPCopyMigrationLocation srcLocation, Uri targetLocationUri, AzureHelperObj azureHelper, string fileLocation = null)
	{
		SPRootObjects sPRootObjects = LoadSingleXml<SPRootObjects>(azureHelper, azureContainerSas, fileLocation, "RootObjectMap.xml");
		SPSystemData sPSystemData = LoadSingleXml<SPSystemData>(azureHelper, azureContainerSas, fileLocation, "SystemData.xml");
		Dictionary<string, SPGenericObjectCollection1> dictionary = sPSystemData.ManifestFiles.ToDictionary((SPManifestFile manifest) => manifest.Name, (SPManifestFile manifest) => LoadSingleXml<SPGenericObjectCollection1>(azureHelper, azureContainerSas, fileLocation, manifest.Name));
		ULS.SendTraceTag(19159116u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finished downloading XML metadata files.");
		SetTargetIDMapping(sPRootObjects, dictionary, targetLocationUri, srcLocation, out var dstLocation, out var dstWebUrl, out var dstServerRelativeRootLocation);
		ProcessRootObjects(sPRootObjects, out var serverRelativeRootLocation);
		ReplaceIDsAndUrls(sPSystemData, sPRootObjects, dictionary, serverRelativeRootLocation, dstWebUrl, dstServerRelativeRootLocation);
		ULS.SendTraceTag(19159117u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Start uploading XML metadata files.");
		foreach (KeyValuePair<string, SPGenericObjectCollection1> item in dictionary)
		{
			WriteSingleXml(azureHelper, azureContainerSas, fileLocation, item.Key, item.Value);
		}
		WriteSingleXml(azureHelper, azureContainerSas, fileLocation, "RootObjectMap.xml", sPRootObjects);
		ULS.SendTraceTag(19159118u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finished convert.");
		return dstLocation;
	}

	private void SetTargetIDMapping(SPRootObjects rootObjects, Dictionary<string, SPGenericObjectCollection1> manifests, Uri targetLocationUri, SPCopyMigrationLocation srcLocation, out SPCopyMigrationLocation dstLocation, out string dstWebUrl, out string dstServerRelativeRootLocation)
	{
		AnalyzeSource(rootObjects, manifests, srcLocation.SiteUri.ToString(), out var webID, out var srcListID, out var srcRootFolderID);
		srcLocation.WebID = webID;
		dstLocation = AnalyzeTarget(targetLocationUri, out var dstListID, out var dstRootFolderID, out dstWebUrl, out dstServerRelativeRootLocation);
		ULS.SendTraceTag(24417308u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Add id mapping: srcSite=[{0}], tgtSite=[{1}], srcWeb=[{2}], tgtWeb=[{3}], srcList=[{4}], tgtList=[{5}], srcRootFolder=[{6}], tgtRootFolder=[{7}]", srcLocation.SiteID, dstLocation.SiteID, srcLocation.WebID, dstLocation.WebID, srcListID, dstListID, srcRootFolderID, dstRootFolderID);
		AddTranslatedID(srcLocation.WebID, dstLocation.WebID);
		AddTranslatedID(srcLocation.SiteID, dstLocation.SiteID);
		AddTranslatedID(srcListID, dstListID);
		AddTranslatedID(srcRootFolderID, dstRootFolderID);
	}

	private void AnalyzeSource(SPRootObjects rootObjects, Dictionary<string, SPGenericObjectCollection1> manifests, string srcSiteUrl, out Guid webID, out Guid srcListID, out Guid srcRootFolderID)
	{
		ULS.SendTraceTag(19159119u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Start analyzing source.");
		webID = Guid.Empty;
		srcListID = Guid.Empty;
		srcRootFolderID = Guid.Empty;
		if (rootObjects.RootObject == null)
		{
			throw new SPException("No root object is found in RootObjectMap.Xml.");
		}
		List<string> list = rootObjects.RootObject.Select((SPRootObject obj) => obj.Id).ToList();
		ULS.SendTraceTag(23208081u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Got {0} root objects.", list.Count);
		foreach (KeyValuePair<string, SPGenericObjectCollection1> manifest in manifests)
		{
			if (manifest.Value == null)
			{
				throw new SPException("Manifest file is null.");
			}
			SPGenericObject[] sPObject = manifest.Value.SPObject;
			foreach (SPGenericObject sPGenericObject in sPObject)
			{
				if (sPGenericObject == null)
				{
					throw new SPException("spObject node in manifest file is null.");
				}
				if (string.IsNullOrEmpty(sPGenericObject.Id))
				{
					throw new SPException("spObject Id is null.");
				}
				if (sPGenericObject.ObjectType == Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPListItem && list.Contains(sPGenericObject.Id))
				{
					ULS.SendTraceTag(22288322u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Analyzing root list item object {0}", sPGenericObject.Id);
					srcListID = new Guid(sPGenericObject.ParentId);
					Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPListItem sPListItem = (Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPListItem)sPGenericObject.Item;
					srcRootFolderID = new Guid(sPListItem.ParentFolderId);
					webID = new Guid(sPGenericObject.ParentWebId);
					ULS.SendTraceTag(19159120u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finish analyzing source.");
					return;
				}
			}
		}
		string text = "Failed to locate the source list or root folder ID.";
		ULS.SendTraceTag(18638866u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text);
		throw new InvalidOperationException(text);
	}

	private void AnalyzeSource(XDocument rootObjectsDocument, Dictionary<string, XDocument> manifestDocuments, string srcSiteUrl, out Guid webID, out Guid srcListID, out Guid srcRootFolderID)
	{
		ULS.SendTraceTag(23208082u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Start analyzing source.");
		webID = Guid.Empty;
		srcListID = Guid.Empty;
		srcRootFolderID = Guid.Empty;
		List<string> list = (from root in rootObjectsDocument.Descendants(_nsRootObject + "RootObject")
			select root.Attribute("Id").Value).ToList();
		ULS.SendTraceTag(23208083u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Got {0} root objects.", list.Count);
		foreach (XDocument value in manifestDocuments.Values)
		{
			foreach (XElement item in value.Descendants(_nsManifest + "SPObject"))
			{
				if (item.Attribute("ObjectType") == null || item.Attribute("Id") == null)
				{
					throw new SPException("No ObjectType or Id attribute is found on SPObject element.");
				}
				if (item.Attribute("ObjectType").Value.Equals(Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPListItem.ToString()) && list.Contains(item.Attribute("Id").Value))
				{
					ULS.SendTraceTag(23208084u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Analyzing root list item object {0}", item.Attribute("Id").Value);
					srcListID = new Guid(item.Attribute("ParentId").Value);
					webID = new Guid(item.Attribute("ParentWebId").Value);
					XElement xElement = item.Element(_nsManifest + "ListItem");
					srcRootFolderID = new Guid(xElement.Attribute("ParentFolderId").Value);
					ULS.SendTraceTag(23208085u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finish analyzing source.");
					return;
				}
			}
		}
		string text = "Failed to locate the source list or root folder ID.";
		ULS.SendTraceTag(23208086u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text);
		throw new InvalidOperationException(text);
	}

	internal SPCopyMigrationLocation AnalyzeTarget(Uri targetLocationUri, out Guid dstListID, out Guid dstRootFolderID, out string dstWebUrl, out string dstServerRelativeRootLocation)
	{
		ULS.SendTraceTag(19159121u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Start analyzing target.");
		string text = Uri.UnescapeDataString(targetLocationUri.AbsoluteUri);
		string text2 = Uri.UnescapeDataString(targetLocationUri.AbsolutePath);
		dstServerRelativeRootLocation = text2.Trim('/');
		SPCopyMigrationLocation result = null;
		dstWebUrl = string.Empty;
		dstListID = Guid.Empty;
		dstRootFolderID = Guid.Empty;
		try
		{
			using SPSite sPSite = new SPSite(text);
			using SPWeb sPWeb = sPSite.OpenWeb();
			dstWebUrl = sPWeb.ServerRelativeUrl;
			SPCopyMigrationLocation sPCopyMigrationLocation = new SPCopyMigrationLocation();
			sPCopyMigrationLocation.WebID = sPWeb.ID;
			sPCopyMigrationLocation.SiteID = sPSite.ID;
			sPCopyMigrationLocation.SiteUri = new Uri(sPSite.Url);
			sPCopyMigrationLocation.ContentDatabaseID = sPSite.ContentDatabaseId;
			sPCopyMigrationLocation.SubscriptionID = sPSite.SafeSubScriptionId;
			sPCopyMigrationLocation.WebUri = new Uri(sPWeb.Url);
			sPCopyMigrationLocation.DestinationUri = targetLocationUri;
			result = sPCopyMigrationLocation;
			ULS.SendTraceTag(22118989u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Getting list object for target location [{0}]. SiteId: [{1}], WebId: [{2}]", text, sPSite.ID, sPWeb.ID);
			SPList sPList = (SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob") ? sPWeb.GetList(text) : sPWeb.GetList(SPResourcePath.FromUri(targetLocationUri)));
			dstListID = sPList.ID;
			SPFolder sPFolder = (SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob") ? (sPWeb.GetFileOrFolderObject(text2) as SPFolder) : (sPWeb.GetFileOrFolderObject(SPResourcePath.FromUri(targetLocationUri)) as SPFolder));
			if (sPFolder != null)
			{
				dstRootFolderID = sPFolder.UniqueId;
			}
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "Failed to access target site. ex:{0}", new object[1] { ex });
			ULS.SendTraceTag(18638867u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, output);
			throw;
		}
		if (dstRootFolderID == Guid.Empty)
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, "Failed to identify the target parent folder id for {0}.", new object[1] { targetLocationUri });
			ULS.SendTraceTag(18638868u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text3);
			throw new InvalidOperationException(text3);
		}
		ULS.SendTraceTag(19159122u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finish analyzing target.");
		return result;
	}

	private void ProcessRootObjects(SPRootObjects rootObjects, out string serverRelativeRootLocation)
	{
		List<SPRootObject> list = rootObjects.RootObject.Where((SPRootObject ro) => ro.Type != Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRootObjectMap.SPDeploymentObjectType.List && ro.Type != Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRootObjectMap.SPDeploymentObjectType.Site && ro.Type != Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRootObjectMap.SPDeploymentObjectType.Web).ToList();
		string text = null;
		serverRelativeRootLocation = null;
		foreach (SPRootObject item in list)
		{
			if (text == null)
			{
				text = item.WebUrl;
			}
			else if (!text.Equals(item.WebUrl, StringComparison.OrdinalIgnoreCase))
			{
				string text2 = "Objects must be from the same web.";
				ULS.SendTraceTag(18638869u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text2);
				throw new InvalidOperationException(text2);
			}
			string[] array = item.Url.Split('/');
			string value = array[array.Length - 1];
			string text3 = item.Url.Substring(0, item.Url.LastIndexOf(value, StringComparison.OrdinalIgnoreCase));
			if (serverRelativeRootLocation == null)
			{
				serverRelativeRootLocation = text3;
			}
			else if (!serverRelativeRootLocation.Equals(text3, StringComparison.OrdinalIgnoreCase))
			{
				string text4 = "Root objects must be exported from the same folder level.";
				ULS.SendTraceTag(18638870u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text4);
				throw new InvalidOperationException(text4);
			}
		}
		if (serverRelativeRootLocation == null || text == null)
		{
			string text5 = string.Format(CultureInfo.InvariantCulture, "Could not set serverRelativeRootLocation or webUrl with {0} root objects", new object[1] { list.Count() });
			ULS.SendTraceTag(18638871u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text5);
			throw new InvalidOperationException(text5);
		}
		serverRelativeRootLocation = serverRelativeRootLocation.Trim('/');
	}

	private void ProcessRootObjects(XDocument rootObjectsDocument, out string serverRelativeRootLocation)
	{
		string text = null;
		serverRelativeRootLocation = null;
		foreach (XElement item in rootObjectsDocument.Descendants(_nsRootObject + "RootObject"))
		{
			if (text == null)
			{
				text = item.Attribute("WebUrl").Value;
			}
			else if (!text.Equals(item.Attribute("WebUrl").Value, StringComparison.OrdinalIgnoreCase))
			{
				string text2 = "Objects must be from the same web.";
				ULS.SendTraceTag(23208087u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text2);
				throw new InvalidOperationException(text2);
			}
			string value = item.Attribute("Url").Value;
			string[] array = value.Split('/');
			string value2 = array[array.Length - 1];
			string text3 = value.Substring(0, value.LastIndexOf(value2, StringComparison.OrdinalIgnoreCase));
			if (serverRelativeRootLocation == null)
			{
				serverRelativeRootLocation = text3;
			}
			else if (!serverRelativeRootLocation.Equals(text3, StringComparison.OrdinalIgnoreCase))
			{
				string text4 = "Root objects must be exported from the same folder level.";
				ULS.SendTraceTag(23208088u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text4);
				throw new InvalidOperationException(text4);
			}
		}
		if (serverRelativeRootLocation == null || text == null)
		{
			string text5 = string.Format(CultureInfo.InvariantCulture, "Could not set serverRelativeRootLocation or webUrl from root object map.");
			ULS.SendTraceTag(23208089u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text5);
			throw new InvalidOperationException(text5);
		}
		serverRelativeRootLocation = serverRelativeRootLocation.Trim('/');
	}

	private void ReplaceIDsAndUrls(SPSystemData systemData, SPRootObjects rootObjects, Dictionary<string, SPGenericObjectCollection1> manifests, string srcServerRelativeRootLocation, string dstWebLocation, string dstServerRelativeRootLocation)
	{
		SPRootObject[] rootObject = rootObjects.RootObject;
		foreach (SPRootObject sPRootObject in rootObject)
		{
			sPRootObject.Id = GetTranslatedID(sPRootObject.Id);
			sPRootObject.ParentId = GetTranslatedID(sPRootObject.ParentId);
			sPRootObject.WebUrl = dstWebLocation;
			sPRootObject.Url = ReparentUrl(sPRootObject.Url, srcServerRelativeRootLocation, dstServerRelativeRootLocation);
		}
		foreach (KeyValuePair<string, SPGenericObjectCollection1> manifest in manifests)
		{
			SPGenericObject[] sPObject = manifest.Value.SPObject;
			foreach (SPGenericObject sPGenericObject in sPObject)
			{
				sPGenericObject.Id = GetTranslatedID(sPGenericObject.Id);
				sPGenericObject.ParentId = GetTranslatedID(sPGenericObject.ParentId);
				sPGenericObject.ParentWebId = GetTranslatedID(sPGenericObject.ParentWebId);
				sPGenericObject.ParentWebUrl = dstWebLocation;
				sPGenericObject.Url = ReparentUrl(sPGenericObject.Url, srcServerRelativeRootLocation, dstServerRelativeRootLocation);
				if (sPGenericObject.ObjectType == Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPFile)
				{
					Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPFile sPFile = (Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPFile)sPGenericObject.Item;
					sPFile.Id = GetTranslatedID(sPFile.Id);
					sPFile.ParentId = GetTranslatedID(sPFile.ParentId);
					sPFile.ParentWebId = GetTranslatedID(sPFile.ParentWebId);
					sPFile.ParentWebUrl = sPGenericObject.ParentWebUrl;
					sPFile.ListId = GetTranslatedID(sPFile.ListId);
					sPFile.Url = sPGenericObject.Url.Substring(dstWebLocation.Length).TrimStart('/');
					if (sPFile.Versions != null)
					{
						Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPFile[] versions = sPFile.Versions;
						foreach (Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPFile sPFile2 in versions)
						{
							sPFile2.Url = sPFile.Url;
							sPFile2.ParentWebId = sPFile.ParentWebId;
							sPFile2.Id = sPFile.Id;
						}
					}
					continue;
				}
				if (sPGenericObject.ObjectType == Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPFolder)
				{
					Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPFolder sPFolder = (Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPFolder)sPGenericObject.Item;
					sPFolder.Id = sPGenericObject.Id;
					sPFolder.ParentFolderId = sPGenericObject.ParentId;
					sPFolder.ParentWebId = sPGenericObject.ParentWebId;
					sPFolder.ParentWebUrl = sPGenericObject.ParentWebUrl;
					sPFolder.ContainingDocumentLibrary = GetTranslatedID(sPFolder.ContainingDocumentLibrary);
					sPFolder.Url = sPGenericObject.Url.Substring(dstWebLocation.Length).TrimStart('/');
					continue;
				}
				if (sPGenericObject.ObjectType == Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPListItem)
				{
					Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPListItem sPListItem = (Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPListItem)sPGenericObject.Item;
					sPListItem.Id = sPGenericObject.Id;
					sPListItem.ParentWebId = sPGenericObject.ParentWebId;
					sPListItem.DocId = GetTranslatedID(sPListItem.DocId);
					sPListItem.DirName = ReparentUrl(sPListItem.DirName, srcServerRelativeRootLocation, dstServerRelativeRootLocation);
					sPListItem.ParentListId = GetTranslatedID(sPListItem.ParentListId);
					sPListItem.ParentFolderId = GetTranslatedID(sPListItem.ParentFolderId);
					sPListItem.FileUrl = sPGenericObject.Url.Substring(sPGenericObject.ParentWebUrl.Length).TrimStart('/');
					Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPListItemVersionCollection sPListItemVersionCollection = (Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPListItemVersionCollection)sPListItem.Items.FirstOrDefault((object obj) => obj is Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPListItemVersionCollection);
					if (sPListItemVersionCollection != null && sPListItemVersionCollection.ListItem != null)
					{
						Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPListItem[] listItem = sPListItemVersionCollection.ListItem;
						foreach (Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPListItem sPListItem2 in listItem)
						{
							sPListItem2.Id = sPListItem.Id;
							sPListItem2.ParentWebId = sPListItem.ParentWebId;
							sPListItem2.ParentListId = sPListItem.ParentListId;
							sPListItem2.DirName = sPListItem.DirName;
						}
					}
					continue;
				}
				string text = string.Format(CultureInfo.InvariantCulture, "Unexpected object type. Found {0}", new object[1] { sPGenericObject.ObjectType });
				ULS.SendTraceTag(18638872u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text);
				throw new InvalidOperationException(text);
			}
		}
	}

	private void ReplaceIDsAndUrls(XDocument systemDataDocument, XDocument rootObjectsDocument, Dictionary<string, XDocument> manifestDocuments, string srcServerRelativeRootLocation, string dstWebLocation, string dstServerRelativeRootLocation)
	{
		foreach (XElement item in rootObjectsDocument.Descendants(_nsRootObject + "RootObject"))
		{
			item.Attribute("Id").Value = GetTranslatedID(item.Attribute("Id").Value);
			item.Attribute("ParentId").Value = GetTranslatedID(item.Attribute("ParentId").Value);
			item.Attribute("WebUrl").Value = dstWebLocation;
			item.Attribute("Url").Value = ReparentUrl(item.Attribute("Url").Value, srcServerRelativeRootLocation, dstServerRelativeRootLocation);
		}
		foreach (XDocument value in manifestDocuments.Values)
		{
			foreach (XElement item2 in value.Descendants(_nsManifest + "SPObject"))
			{
				item2.Attribute("Id").Value = GetTranslatedID(item2.Attribute("Id").Value);
				item2.Attribute("ParentId").Value = GetTranslatedID(item2.Attribute("ParentId").Value);
				item2.Attribute("ParentWebId").Value = GetTranslatedID(item2.Attribute("ParentWebId").Value);
				item2.Attribute("ParentWebUrl").Value = dstWebLocation;
				item2.Attribute("Url").Value = ReparentUrl(item2.Attribute("Url").Value, srcServerRelativeRootLocation, dstServerRelativeRootLocation);
				if (item2.Attribute("ObjectType").Value.Equals(Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPFile.ToString()))
				{
					XElement xElement = item2.Element(_nsManifest + "File");
					xElement.Attribute("Id").Value = GetTranslatedID(xElement.Attribute("Id").Value);
					xElement.Attribute("ParentId").Value = GetTranslatedID(xElement.Attribute("ParentId").Value);
					xElement.Attribute("ParentWebId").Value = GetTranslatedID(xElement.Attribute("ParentWebId").Value);
					xElement.Attribute("ParentWebUrl").Value = dstWebLocation;
					xElement.Attribute("ListId").Value = GetTranslatedID(xElement.Attribute("ListId").Value);
					xElement.Attribute("Url").Value = item2.Attribute("Url").Value.Substring(dstWebLocation.Length).TrimStart('/');
					foreach (XElement item3 in xElement.Descendants(_nsManifest + "File"))
					{
						item3.Attribute("Url").Value = xElement.Attribute("Url").Value;
						item3.Attribute("ParentWebId").Value = xElement.Attribute("ParentWebId").Value;
						item3.Attribute("Id").Value = xElement.Attribute("Id").Value;
					}
					continue;
				}
				if (item2.Attribute("ObjectType").Value.Equals(Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPFolder.ToString()))
				{
					XElement xElement2 = item2.Element(_nsManifest + "Folder");
					xElement2.Attribute("Id").Value = item2.Attribute("Id").Value;
					xElement2.Attribute("ParentFolderId").Value = item2.Attribute("ParentId").Value;
					xElement2.Attribute("ParentWebId").Value = item2.Attribute("ParentWebId").Value;
					xElement2.Attribute("ParentWebUrl").Value = item2.Attribute("ParentWebUrl").Value;
					xElement2.Attribute("ContainingDocumentLibrary").Value = GetTranslatedID(xElement2.Attribute("ContainingDocumentLibrary").Value);
					xElement2.Attribute("Url").Value = item2.Attribute("Url").Value.Substring(dstWebLocation.Length).TrimStart('/');
					continue;
				}
				if (item2.Attribute("ObjectType").Value.Equals(Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPListItem.ToString()))
				{
					XElement xElement3 = item2.Element(_nsManifest + "ListItem");
					xElement3.Attribute("Id").Value = item2.Attribute("Id").Value;
					xElement3.Attribute("ParentWebId").Value = item2.Attribute("ParentWebId").Value;
					xElement3.Attribute("DocId").Value = GetTranslatedID(xElement3.Attribute("DocId").Value);
					xElement3.Attribute("DirName").Value = ReparentUrl(xElement3.Attribute("DirName").Value, srcServerRelativeRootLocation, dstServerRelativeRootLocation);
					xElement3.Attribute("ParentListId").Value = GetTranslatedID(xElement3.Attribute("ParentListId").Value);
					xElement3.Attribute("ParentFolderId").Value = GetTranslatedID(xElement3.Attribute("ParentFolderId").Value);
					xElement3.Attribute("FileUrl").Value = item2.Attribute("Url").Value.Substring(item2.Attribute("ParentWebUrl").Value.Length).TrimStart('/');
					foreach (XElement item4 in xElement3.Descendants(_nsManifest + "ListItem"))
					{
						item4.Attribute("Id").Value = xElement3.Attribute("Id").Value;
						item4.Attribute("ParentWebId").Value = xElement3.Attribute("ParentWebId").Value;
						item4.Attribute("ParentListId").Value = xElement3.Attribute("ParentListId").Value;
						item4.Attribute("DirName").Value = xElement3.Attribute("DirName").Value;
					}
					continue;
				}
				string text = string.Format(CultureInfo.InvariantCulture, "Unexpected object type. Found {0}", new object[1] { item2.Attribute("ObjectType").Value });
				ULS.SendTraceTag(23208090u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text);
				throw new InvalidOperationException(text);
			}
		}
	}

	private string GetTranslatedID(string oldID)
	{
		if (!_idTranslation.ContainsKey(oldID))
		{
			_idTranslation[oldID] = Guid.NewGuid().ToString();
		}
		return _idTranslation[oldID];
	}

	private void AddTranslatedID(Guid oldID, Guid newID)
	{
		_idTranslation[oldID.ToString()] = newID.ToString();
	}

	private string ReparentUrl(string url, string oldPath, string newPath)
	{
		bool flag = url.StartsWith("/", StringComparison.OrdinalIgnoreCase);
		string text = url.TrimStart('/');
		if (text.StartsWith(oldPath, StringComparison.OrdinalIgnoreCase))
		{
			return (flag ? "/" : "") + newPath + "/" + text.Substring(oldPath.Length).TrimStart('/');
		}
		return url;
	}

	private void RemoveDisallowedElements(SPGenericObjectCollection1 manifest, string srcServerRelativeListUrl)
	{
		IEnumerable<SPGenericObject> source = manifest.SPObject.ToList();
		string sourceObjectFormsServerRelativeUrl = srcServerRelativeListUrl + "/forms";
		source = source.Where((SPGenericObject o) => (o.ObjectType != Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPFolder && o.ObjectType != Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPFile) || (!o.Url.Equals(sourceObjectFormsServerRelativeUrl, StringComparison.OrdinalIgnoreCase) && !o.Url.StartsWith(sourceObjectFormsServerRelativeUrl + "/", StringComparison.OrdinalIgnoreCase)));
		source = source.Where((SPGenericObject o) => o.ObjectType == Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPFile || o.ObjectType == Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPFolder || o.ObjectType == Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPListItem);
		source = source.Where((SPGenericObject o) => o.ObjectType != Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPListItem || !((Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPListItem)o.Item).Items.Any((object i) => i is Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPEventReceiverDefinitionCollection || i is Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPLinkCollection));
		(from o in source
			where o.ObjectType == Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPObjectType.SPFile
			select o.Item as Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPFile).ToList().ForEach(delegate(Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPFile f)
		{
			f.Links = new Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPLink[0];
			f.EventReceivers = new Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest.SPEventReceiverDefinition[0];
		});
		manifest.SPObject = source.ToArray();
	}

	private static T LoadSingleXml<T>(AzureHelperObj azureHelper, Uri azureContainerSas, string fileLocation, string blobName)
	{
		using (new SPMonitoredScope("SPConvert LoadSingleXml", TraceSeverity.Medium, new SPExecutionTimeCounter()))
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			if (azureHelper != null && azureContainerSas != null)
			{
				Stream stm = null;
				try
				{
					azureHelper.DownloadToStream(null, azureContainerSas.AbsoluteUri, blobName, null, null, out stm, out var _, out var _);
					RemoveInvalidCharacters(fileLocation, blobName, ref stm);
					return (T)xmlSerializer.Deserialize(stm);
				}
				catch (Exception)
				{
					return default(T);
				}
				finally
				{
					stm?.Close();
				}
			}
			if (!string.IsNullOrEmpty(fileLocation) && Directory.Exists(fileLocation))
			{
				Stream stream = null;
				try
				{
					stream = File.OpenRead(Path.Combine(fileLocation, blobName));
					RemoveInvalidCharacters(fileLocation, blobName, ref stream);
					return (T)xmlSerializer.Deserialize(stream);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(25204514u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Error occured while reading the file {0} for fixing the invalid xml characters. Exception: {1}", blobName, ex2);
					return default(T);
				}
				finally
				{
					stream?.Close();
				}
			}
			throw new SPException("No Azure location or local file path location is provided to read the manifests.");
		}
	}

	private XDocument LoadXDocument(AzureHelperObj azureHelper, Uri azureContainerSas, string fileName, string fileLocation = null)
	{
		Stream stm = null;
		try
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			if (azureHelper != null && azureContainerSas != null)
			{
				azureHelper.DownloadToStream(null, azureContainerSas.AbsoluteUri, fileName, null, null, out stm, out var _, out var _);
			}
			else
			{
				if (string.IsNullOrEmpty(fileLocation) || !Directory.Exists(fileLocation))
				{
					throw new SPException("No Azure location or local file path location is provided to read the manifests.");
				}
				stm = File.OpenRead(Path.Combine(fileLocation, fileName));
			}
			RemoveInvalidCharacters(fileLocation, fileName, ref stm);
			XDocument result = XDocument.Load(stm);
			stopwatch.Stop();
			ULS.SendTraceTag(23208091u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Loaded {0} in {1}ms.", fileName, stopwatch.ElapsedMilliseconds);
			return result;
		}
		finally
		{
			stm?.Dispose();
		}
	}

	private static void RemoveInvalidCharacters(string fileLocation, string fileName, ref Stream stream)
	{
		try
		{
			GenerateInvalidXmlCharsList();
			if (_invalidXmlCharsEncoded == null || _invalidXmlCharsEncoded.Count <= 0)
			{
				return;
			}
			string path2;
			if (!string.IsNullOrEmpty(fileLocation) && Directory.Exists(fileLocation))
			{
				string path = $"Updated_{fileName}";
				path2 = Path.Combine(fileLocation, path);
			}
			else
			{
				string path = $"{Guid.NewGuid()}_{fileName}";
				path2 = Path.Combine(Path.GetTempPath(), path);
			}
			using (TextWriter textWriter = File.CreateText(path2))
			{
				using TextReader textReader = new StreamReader(stream);
				string text;
				while ((text = textReader.ReadLine()) != null)
				{
					string text2 = text;
					foreach (string item in _invalidXmlCharsEncoded)
					{
						try
						{
							text2 = Regex.Replace(text2, item, string.Empty, RegexOptions.IgnoreCase);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(25809943u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Error occured during the removal of invalid XML character {0:X} from {1}. Exception: {2}", item, fileName, ex.Message);
						}
					}
					textWriter.WriteLine(text2);
				}
			}
			stream = File.OpenRead(path2);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(24973660u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Error occured during the removal of invalid XML characters from {0}. Exception: {1}", fileName, ex2);
		}
	}

	private static void GenerateInvalidXmlCharsList()
	{
		try
		{
			if (_invalidXmlCharsEncoded != null)
			{
				return;
			}
			_invalidXmlCharsEncoded = new List<string>();
			for (int i = 0; i <= 65535; i++)
			{
				char c = System.Convert.ToChar(i);
				if (char.IsControl(c) && !XmlConvert.IsXmlChar(c))
				{
					string item = $"&#x{System.Convert.ToUInt32(c):X};";
					_invalidXmlCharsEncoded.Add(item);
				}
			}
		}
		catch (Exception ex)
		{
			_invalidXmlCharsEncoded = null;
			ULS.SendTraceTag(24973661u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Error generating invalid xml chars list. Exception: {0}", ex);
		}
	}

	private static void WriteSingleXml<T>(AzureHelperObj azureHelper, Uri azureContainerSas, string fileLocation, string blobName, T item)
	{
		using (new SPMonitoredScope("SPConvert WriteSingleXml", TraceSeverity.Medium, new SPExecutionTimeCounter()))
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			if (azureHelper != null && azureContainerSas != null)
			{
				using (Stream stream = SPUtility.CreateCoordinatedStreamBuffer(0L))
				{
					xmlSerializer.Serialize(stream, item);
					stream.Seek(0L, SeekOrigin.Begin);
					azureHelper.UploadFromStream(azureContainerSas.AbsoluteUri, stream, blobName);
					return;
				}
			}
			if (!string.IsNullOrEmpty(fileLocation) && Directory.Exists(fileLocation))
			{
				using (StreamWriter textWriter = new StreamWriter(Path.Combine(fileLocation, blobName)))
				{
					xmlSerializer.Serialize(textWriter, item);
					return;
				}
			}
			throw new SPException("No Azure location or local file path location is provided to write the manifests.");
		}
	}

	private static void WriteXDocument(AzureHelperObj azureHelper, Uri azureContainerSas, string fileLocation, string blobName, XDocument xd)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		if (azureHelper != null && azureContainerSas != null)
		{
			using Stream stream = SPUtility.CreateCoordinatedStreamBuffer(0L);
			xd.Save(stream);
			stream.Seek(0L, SeekOrigin.Begin);
			azureHelper.UploadFromStream(azureContainerSas.AbsoluteUri, stream, blobName);
		}
		else
		{
			if (string.IsNullOrEmpty(fileLocation) || !Directory.Exists(fileLocation))
			{
				throw new SPException("No Azure location or local file path location is provided to write the manifests.");
			}
			xd.Save(Path.Combine(fileLocation, blobName));
		}
		stopwatch.Stop();
		ULS.SendTraceTag(23208092u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Saved {0} in {1}ms.", blobName, stopwatch.ElapsedMilliseconds);
	}
}
