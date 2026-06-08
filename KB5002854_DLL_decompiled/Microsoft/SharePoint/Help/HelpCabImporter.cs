using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Help;

internal class HelpCabImporter
{
	private Dictionary<string, HelpItem> allHelpItems;

	private SPList m_HelpLib;

	private SPContentTypeId helpTopicId;

	private SPContentTypeId helpMediaFileId;

	private SPContentTypeId helpCategoryId;

	private SPContentTypeId helpCollectionId;

	private string m_CabFile;

	private string m_ManifestFilePath;

	private string m_ContentDir;

	private string m_MetadataDir;

	private string m_TempDir;

	private StringBuilder resources;

	private HelpImportThrottlingMode m_throttlingMode;

	private int m_numItemsImportedPerThrottlingOperation;

	private int m_throttlingSleepDuration;

	private int m_numImportedItemsInThisSession;

	private bool m_hasBeenValidated;

	public string CabFile
	{
		get
		{
			return m_CabFile;
		}
		set
		{
			m_CabFile = value;
		}
	}

	public string ManifestFilePath
	{
		get
		{
			return m_ManifestFilePath;
		}
		set
		{
			m_ManifestFilePath = value;
		}
	}

	public string ContentDir
	{
		get
		{
			return m_ContentDir;
		}
		set
		{
			m_ContentDir = value;
		}
	}

	public string MetadataDir
	{
		get
		{
			return m_MetadataDir;
		}
		set
		{
			m_MetadataDir = value;
		}
	}

	public string TempDir
	{
		get
		{
			return m_TempDir;
		}
		set
		{
			m_TempDir = value;
		}
	}

	public HelpImportThrottlingMode ThrottlingMode
	{
		get
		{
			return m_throttlingMode;
		}
		set
		{
			m_throttlingMode = value;
		}
	}

	public HelpCabImporter(SPList helpLibrary)
	{
		m_HelpLib = helpLibrary;
		m_hasBeenValidated = false;
		LoadHelpContentTypes();
	}

	internal void ExtractCab()
	{
		try
		{
			using SPRequest sPRequest = SPFarm.Request;
			sPRequest.ExtractFilesFromCabinet(m_TempDir, m_CabFile);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1630629487u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", ex.ToString());
		}
		ValidateExtractedCabFolder();
	}

	internal void ValidateExtractedCabFolder()
	{
		m_hasBeenValidated = true;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPResource.GetString("HelpUnableToProcessCabInManifDir"));
		string[] files = Directory.GetFiles(TempDir, "*.manifest.xml");
		if (files.Length == 0)
		{
			stringBuilder.Append(SPResource.GetString("HelpManifFileNotFoundOnFileSys", TempDir));
			throw new SPException(stringBuilder.ToString());
		}
		m_ManifestFilePath = files[0];
		string path = Path.Combine(TempDir, "content");
		string path2 = Path.Combine(TempDir, "metadata");
		if (!Directory.Exists(path) || !Directory.Exists(path2))
		{
			stringBuilder.Append(SPResource.GetString("HelpReqSubdirMetadataOrContent", TempDir));
			throw new SPException(stringBuilder.ToString());
		}
		m_ContentDir = Path.Combine(TempDir, "content");
		m_MetadataDir = Path.Combine(TempDir, "metadata");
	}

	internal void LoadData()
	{
		if (!m_hasBeenValidated)
		{
			ValidateExtractedCabFolder();
		}
		InitializeThrottling();
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(m_ManifestFilePath))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		Dictionary<string, HelpItem> itemsNotInHierarchy;
		Hashtable collectionProperties;
		try
		{
			allHelpItems = ReadCabManifest(xmlDocument, out itemsNotInHierarchy);
			collectionProperties = GetCollectionProperties(xmlDocument);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1702259255u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", SPResource.GetString("HelpErrorProcessingFile", m_ManifestFilePath, "\n", ex.ToString()));
			throw;
		}
		SPFolder sPFolder = m_HelpLib.RootFolder.SubFolders.GetFolderByUrl((string)collectionProperties["Name"]);
		sPFolder?.Delete();
		try
		{
			sPFolder = AddHelpFolder(m_HelpLib.RootFolder, (string)collectionProperties["Name"], collectionProperties);
			resources = new StringBuilder();
			string valueOfRequiredParameter = GetValueOfRequiredParameter(xmlDocument, "rootCategory");
			FillSPFolder(sPFolder, valueOfRequiredParameter);
			itemsNotInHierarchy.Remove(valueOfRequiredParameter);
			int count = allHelpItems[valueOfRequiredParameter].Children.Count;
			foreach (KeyValuePair<string, HelpItem> item in itemsNotInHierarchy)
			{
				try
				{
					AddAssetToFolder(sPFolder, item.Key, count);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1681142833u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", SPResource.GetString("HelpErrorImportingItemWithId", item.Key, "\n", ex2.ToString()));
					throw;
				}
			}
			sPFolder.Properties["HelpResources"] = resources.ToString();
			sPFolder.Update();
		}
		catch
		{
			sPFolder?.Delete();
			throw;
		}
	}

	private Dictionary<string, HelpItem> ReadCabManifest(XmlDocument manifestFile, out Dictionary<string, HelpItem> itemsNotInHierarchy)
	{
		if (manifestFile == null)
		{
			throw new ArgumentNullException("manifestFile");
		}
		if (!m_hasBeenValidated)
		{
			ValidateExtractedCabFolder();
		}
		Dictionary<string, HelpItem> dictionary = new Dictionary<string, HelpItem>();
		itemsNotInHierarchy = new Dictionary<string, HelpItem>();
		foreach (XmlNode item in manifestFile.SelectNodes("/helpCollection/helpItems/helpItem"))
		{
			if (item.FirstChild == null)
			{
				continue;
			}
			string innerText = item.FirstChild.InnerText;
			HelpItem helpItem;
			if (!dictionary.ContainsKey(innerText))
			{
				helpItem = new HelpItem();
				helpItem.MetadataDoc = GetXmlDocument(innerText);
				dictionary[innerText] = helpItem;
			}
			else
			{
				helpItem = dictionary[innerText];
			}
			XmlNodeList xmlNodeList = item.SelectNodes("parents/parent");
			if (xmlNodeList == null || xmlNodeList.Count < 1)
			{
				if (!itemsNotInHierarchy.ContainsKey(innerText))
				{
					itemsNotInHierarchy.Add(innerText, helpItem);
				}
			}
			else
			{
				foreach (XmlNode item2 in xmlNodeList)
				{
					string innerText2 = item2.InnerText;
					XmlAttribute xmlAttribute = item2.Attributes["sortOrder"];
					HelpItem helpItem2;
					if (!dictionary.ContainsKey(innerText2))
					{
						helpItem2 = new HelpItem();
						helpItem2.MetadataDoc = GetXmlDocument(innerText2);
						dictionary[innerText2] = helpItem2;
					}
					else
					{
						helpItem2 = dictionary[innerText2];
					}
					if (!helpItem2.Children.ContainsKey(innerText) && xmlAttribute != null)
					{
						if (int.TryParse(xmlAttribute.Value, out var result))
						{
							helpItem2.Children.Add(innerText, result);
						}
						else
						{
							helpItem2.Children.Add(innerText, 0);
						}
					}
				}
			}
			foreach (XmlNode item3 in item.SelectNodes("relatedItemsPointingToMe/item"))
			{
				string innerText3 = item3.InnerText;
				HelpItem helpItem3;
				if (!dictionary.ContainsKey(innerText3))
				{
					helpItem3 = new HelpItem();
					helpItem3.MetadataDoc = GetXmlDocument(innerText3);
					dictionary[innerText3] = helpItem3;
				}
				else
				{
					helpItem3 = dictionary[innerText3];
				}
				if (!helpItem3.SeeAlso.Contains(innerText))
				{
					helpItem3.SeeAlso.Add(innerText);
				}
				if (!helpItem3.MetadataDoc.DocumentElement.Name.Equals("helpcontext", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				XmlElement xmlElement = helpItem3.MetadataDoc.DocumentElement["url"];
				if (xmlElement == null)
				{
					if (string.IsNullOrEmpty(helpItem.ContextKey))
					{
						helpItem.ContextKey = GetValueOfRequiredParameter(helpItem3.MetadataDoc, "name");
					}
					else
					{
						helpItem.ContextKey = helpItem.ContextKey + ";# " + GetValueOfRequiredParameter(helpItem3.MetadataDoc, "name");
					}
				}
			}
		}
		return dictionary;
	}

	private void InitializeThrottling()
	{
		if (ThrottlingMode == HelpImportThrottlingMode.Provisioning)
		{
			m_numItemsImportedPerThrottlingOperation = 37;
			m_throttlingSleepDuration = 3001;
		}
		else
		{
			m_numItemsImportedPerThrottlingOperation = 74;
			m_throttlingSleepDuration = (int)Math.Floor(1500.5);
		}
		m_numImportedItemsInThisSession = 0;
	}

	private void UpdateThrottling()
	{
		if (m_numImportedItemsInThisSession == m_numItemsImportedPerThrottlingOperation)
		{
			m_numImportedItemsInThisSession = 0;
			Thread.Sleep(m_throttlingSleepDuration);
		}
		else
		{
			m_numImportedItemsInThisSession++;
		}
	}

	private void AddAssetIdToResourcesList(string assetId)
	{
		if (!string.IsNullOrEmpty(assetId))
		{
			if (resources.Length > 0)
			{
				resources.Append(";#");
			}
			resources.Append(assetId);
		}
	}

	public void DeleteTempDir()
	{
		Directory.Delete(m_TempDir, recursive: true);
	}

	private void FillSPFolder(SPFolder folder, string assetId)
	{
		HelpItem helpItem = allHelpItems[assetId];
		SPFolder sPFolder = null;
		foreach (KeyValuePair<string, int> child in helpItem.Children)
		{
			try
			{
				sPFolder = AddAssetToFolder(folder, child.Key, child.Value);
				UpdateThrottling();
				if (sPFolder != null)
				{
					FillSPFolder(sPFolder, child.Key);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1681142834u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", SPResource.GetString("HelpErrorImportingItemWithId", child.Key, "\n", ex.ToString()));
				throw;
			}
		}
	}

	private SPFolder AddAssetToFolder(SPFolder folder, string asset, int sortOrder)
	{
		SPFolder result = null;
		HelpItem helpItem = allHelpItems[asset];
		string text = null;
		string text2 = null;
		string text3 = null;
		XmlDocument metadataDoc = helpItem.MetadataDoc;
		XmlElement xmlElement = metadataDoc.DocumentElement["contentFileExtension"];
		if (xmlElement == null)
		{
			text = null;
		}
		else
		{
			string text4 = "." + xmlElement.InnerText;
			text = asset + text4;
		}
		switch (metadataDoc.DocumentElement.Name.ToUpperInvariant())
		{
		case "HELPTOPIC":
		{
			Hashtable topicProperties = GetTopicProperties(metadataDoc);
			topicProperties["HelpSeeAlso"] = CreateSeeAlsoString(helpItem.SeeAlso);
			if (!string.IsNullOrEmpty(helpItem.ContextKey))
			{
				if (!string.IsNullOrEmpty(topicProperties["HelpContextKey"].ToString()))
				{
					Hashtable hashtable2;
					object key2;
					(hashtable2 = topicProperties)[key2 = "HelpContextKey"] = string.Concat(hashtable2[key2], ";# ", helpItem.ContextKey);
				}
				else
				{
					topicProperties["HelpContextKey"] = helpItem.ContextKey;
				}
			}
			topicProperties["HelpItemOrder"] = sortOrder;
			using (FileStream file5 = File.Open(Path.Combine(m_ContentDir, text), FileMode.Open, FileAccess.Read, FileShare.None))
			{
				AddHelpFile(folder, text, file5, topicProperties);
			}
			break;
		}
		case "HELPIMAGE":
		{
			Hashtable topicProperties = GetMediaProperties(metadataDoc);
			topicProperties["HelpItemOrder"] = sortOrder;
			using (FileStream file3 = File.Open(Path.Combine(m_ContentDir, text), FileMode.Open, FileAccess.Read, FileShare.None))
			{
				AddHelpFile(folder, text, file3, topicProperties);
			}
			break;
		}
		case "HELPSCRIPT":
		{
			Hashtable topicProperties = GetMediaProperties(metadataDoc);
			topicProperties["HelpItemOrder"] = sortOrder;
			using (FileStream file4 = File.Open(Path.Combine(m_ContentDir, text), FileMode.Open, FileAccess.Read, FileShare.None))
			{
				AddHelpFile(folder, text, file4, topicProperties);
			}
			AddAssetIdToResourcesList((string)topicProperties["HelpAssetId"]);
			break;
		}
		case "HELPCSS":
		{
			Hashtable topicProperties = GetMediaProperties(metadataDoc);
			topicProperties["HelpItemOrder"] = sortOrder;
			using (FileStream file2 = File.Open(Path.Combine(m_ContentDir, text), FileMode.Open, FileAccess.Read, FileShare.None))
			{
				AddHelpFile(folder, text, file2, topicProperties);
			}
			AddAssetIdToResourcesList((string)topicProperties["HelpAssetId"]);
			break;
		}
		case "HELPCATEGORY":
		{
			Hashtable topicProperties = GetCategoryProperties(metadataDoc);
			if (!string.IsNullOrEmpty(helpItem.ContextKey))
			{
				if (!string.IsNullOrEmpty(topicProperties["HelpContextKey"].ToString()))
				{
					Hashtable hashtable;
					object key;
					(hashtable = topicProperties)[key = "HelpContextKey"] = string.Concat(hashtable[key], ";# ", helpItem.ContextKey);
				}
				else
				{
					topicProperties["HelpContextKey"] = helpItem.ContextKey;
				}
			}
			topicProperties["HelpItemOrder"] = sortOrder;
			result = AddHelpFolder(folder, asset, topicProperties);
			break;
		}
		case "HELPCONTEXT":
		{
			Hashtable topicProperties = GetTopicProperties(metadataDoc);
			topicProperties["HelpContextKey"] = helpItem.ContextKey;
			text3 = GetValueOfRequiredParameter(metadataDoc, "name");
			XmlElement xmlElement2 = metadataDoc.DocumentElement["url"];
			if (xmlElement2 != null)
			{
				text2 = xmlElement2.InnerText;
				string s = string.Format(CultureInfo.InvariantCulture, "\r\n                            <!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">\r\n                            <html>\r\n                            <head>\r\n                            <title>{0}</title>\r\n                            <meta http-equiv=\"REFRESH\" content=\"0;url={1}\"></HEAD>\r\n                            <BODY>\r\n                            </BODY>\r\n                            </HTML>\r\n                            ", new object[2] { text3, text2 });
				using MemoryStream file = new MemoryStream(Encoding.Default.GetBytes(s));
				AddHelpFile(folder, text3 + ".htm", file, topicProperties);
			}
			break;
		}
		}
		return result;
	}

	private XmlDocument GetXmlDocument(string asset)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(Path.Combine(m_MetadataDir, asset + ".xml"));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
			return xmlDocument;
		}
		catch (IOException)
		{
			ULS.SendTraceTag(1681142835u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", SPResource.GetString("HelpManifFileNotFoundOnFileSys", Path.Combine(m_MetadataDir, asset + ".xml")));
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1681142836u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", SPResource.GetString("HelpErrorProcessingFile", Path.Combine(m_MetadataDir, asset + ".xml"), "\n", ex2.ToString()));
			throw;
		}
	}

	private static SPFolder AddHelpFolder(SPFolder parent, string name, Hashtable properties)
	{
		SPFolder sPFolder = parent.SubFolders.Add(name);
		SetItemProperties(sPFolder.Properties, properties);
		sPFolder.Update();
		return sPFolder;
	}

	private static SPFile AddHelpFile(SPFolder parent, string fileUrl, Stream file, Hashtable properties)
	{
		SPFile sPFile = parent.Files.Add(fileUrl, file, properties, overwrite: true);
		if (sPFile.CheckOutType != SPFile.SPCheckOutType.None)
		{
			sPFile.CheckIn(SPResource.GetString("HelpAssetCheckedInByCabImporter"));
		}
		return sPFile;
	}

	private static void SetItemProperties(Hashtable itemProperties, Hashtable properties)
	{
		foreach (DictionaryEntry property in properties)
		{
			itemProperties[property.Key] = property.Value;
		}
	}

	private static string CreateSeeAlsoString(List<string> seeAlsoList)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string seeAlso in seeAlsoList)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(";#");
			}
			stringBuilder.Append(seeAlso);
		}
		return stringBuilder.ToString();
	}

	private Hashtable GetTopicProperties(XmlDocument assetMetadata)
	{
		Hashtable hashtable = new Hashtable();
		string text = "";
		foreach (XmlNode item in assetMetadata.SelectNodes("/helpTopic/keywords/keyword"))
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += ";#";
			}
			text += item.InnerText;
		}
		hashtable["Name"] = GetValueOfRequiredParameter(assetMetadata, "id");
		hashtable["vti_title"] = GetValueOfRequiredParameter(assetMetadata, "name");
		hashtable["HelpAssetId"] = GetValueOfRequiredParameter(assetMetadata, "id");
		hashtable["Comments"] = "";
		hashtable["Keywords"] = text;
		hashtable["HelpSeeAlso"] = "";
		hashtable["HelpContextKey"] = GetValueOfMultiValuedParameter(assetMetadata, "/helpTopic/contextKeys/contextKey");
		hashtable["ContentTypeId"] = helpTopicId.ToString();
		hashtable["HelpItemOrder"] = 0;
		return hashtable;
	}

	private Hashtable GetMediaProperties(XmlDocument assetMetadata)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["Name"] = GetValueOfRequiredParameter(assetMetadata, "id");
		hashtable["vti_title"] = GetValueOfRequiredParameter(assetMetadata, "name");
		hashtable["HelpAssetId"] = GetValueOfRequiredParameter(assetMetadata, "id");
		hashtable["ContentTypeId"] = helpMediaFileId.ToString();
		hashtable["HelpItemOrder"] = 0;
		return hashtable;
	}

	private Hashtable GetCategoryProperties(XmlDocument assetMetadata)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["Name"] = GetValueOfRequiredParameter(assetMetadata, "id");
		hashtable["vti_title"] = GetValueOfRequiredParameter(assetMetadata, "name");
		hashtable["HelpAssetId"] = GetValueOfRequiredParameter(assetMetadata, "id");
		hashtable["Comments"] = "";
		hashtable["Keywords"] = "";
		hashtable["HelpContextKey"] = GetValueOfMultiValuedParameter(assetMetadata, "/helpCategory/contextKeys/contextKey");
		hashtable["ContentTypeId"] = helpCategoryId.ToString();
		hashtable["HelpItemOrder"] = 0;
		return hashtable;
	}

	private Hashtable GetCollectionProperties(XmlDocument manifestDocument)
	{
		Hashtable hashtable = new Hashtable();
		string text = GetValueOfOptionalParameter(manifestDocument, "lcid", string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			text = GetValueOfMultiValuedParameter(manifestDocument, "/helpCollection/lcids/lcid");
		}
		if (string.IsNullOrEmpty(text))
		{
			string strMessage = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				SPResource.GetString("HelpUnableToProcessCabInManifDir"),
				SPResource.GetString("HelpMissingRequiredParameter", "LCID")
			});
			throw new SPException(strMessage);
		}
		string valueOfRequiredParameter = GetValueOfRequiredParameter(manifestDocument, "name");
		string value = GetValueOfOptionalParameter(manifestDocument, "product", string.Empty);
		if (string.IsNullOrEmpty(value))
		{
			value = valueOfRequiredParameter;
		}
		if (string.IsNullOrEmpty(value))
		{
			string strMessage2 = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				SPResource.GetString("HelpUnableToProcessCabInManifDir"),
				SPResource.GetString("HelpMissingRequiredParameter", "Product")
			});
			throw new SPException(strMessage2);
		}
		int versionMajor;
		bool majorVersion = GetMajorVersion(manifestDocument, out versionMajor);
		HelpItem helpItem = allHelpItems[GetValueOfRequiredParameter(manifestDocument, "rootCategory")];
		string valueOfRequiredParameter2 = GetValueOfRequiredParameter(helpItem.MetadataDoc, "name");
		hashtable["Name"] = string.Format(CultureInfo.InvariantCulture, "{0}.{1}{2}", new object[3]
		{
			valueOfRequiredParameter,
			text.Replace(";#", "."),
			majorVersion ? ("." + versionMajor) : ""
		});
		hashtable["vti_title"] = valueOfRequiredParameter2;
		hashtable["HelpResources"] = "";
		hashtable["HelpCollectionProduct"] = value;
		hashtable["HelpLocaleId"] = text;
		hashtable["HelpCollectionId"] = GetValueOfRequiredParameter(manifestDocument, "id");
		hashtable["HelpBrandingImage"] = GetValueOfOptionalParameter(manifestDocument, "brandingImage", "");
		if (majorVersion)
		{
			hashtable["HelpCollectionVersion"] = versionMajor;
		}
		XmlNode xmlNode = manifestDocument.DocumentElement["hosting"];
		if (xmlNode != null)
		{
			XmlAttribute xmlAttribute = xmlNode.Attributes["officeOnline"];
			if (xmlAttribute != null)
			{
				if (bool.TryParse(xmlAttribute.Value, out var result))
				{
					hashtable["HelpCollectionIsOfficeOnlineHelp"] = result.ToString(CultureInfo.InvariantCulture);
				}
				else
				{
					hashtable["HelpCollectionIsOfficeOnlineHelp"] = false.ToString(CultureInfo.InvariantCulture);
				}
			}
		}
		else
		{
			hashtable["HelpCollectionIsOfficeOnlineHelp"] = true.ToString(CultureInfo.InvariantCulture);
		}
		XmlNode xmlNode2 = manifestDocument.DocumentElement["enabled"];
		if (xmlNode2 != null)
		{
			XmlAttribute xmlAttribute2 = xmlNode2.Attributes["onByDefault"];
			if (xmlAttribute2 != null)
			{
				if (bool.TryParse(xmlAttribute2.Value, out var result2))
				{
					hashtable["HelpCollectionIsOnByDefault"] = result2.ToString(CultureInfo.InvariantCulture);
				}
				else
				{
					hashtable["HelpCollectionIsOnByDefault"] = false.ToString(CultureInfo.InvariantCulture);
				}
			}
		}
		else
		{
			hashtable["HelpCollectionIsOnByDefault"] = true.ToString(CultureInfo.InvariantCulture);
		}
		hashtable["HelpCollectionsOverride"] = GetValueOfOptionalParameter(manifestDocument, "overriddenCollection", "");
		hashtable["HelpCollectionOnlineSearchUrl"] = GetValueOfOptionalParameter(manifestDocument, "onlineSearchUrl", "");
		hashtable["HelpCollectionOnlineBrowseUrl"] = GetValueOfOptionalParameter(manifestDocument, "onlineBrowseUrl", "");
		hashtable["ContentTypeId"] = helpCollectionId.ToString();
		hashtable["HelpItemOrder"] = 0;
		return hashtable;
	}

	private static string GetValueOfOptionalParameter(XmlDocument manifestDocument, string field, string defaultValue)
	{
		XmlNode xmlNode = manifestDocument.DocumentElement[field];
		if (xmlNode != null)
		{
			return xmlNode.InnerText;
		}
		return defaultValue;
	}

	private static string GetValueOfRequiredParameter(XmlDocument manifestDocument, string field)
	{
		XmlNode xmlNode = manifestDocument.DocumentElement[field];
		if (xmlNode != null)
		{
			return xmlNode.InnerText;
		}
		string strMessage = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
		{
			SPResource.GetString("HelpUnableToProcessCabInManifDir"),
			SPResource.GetString("HelpMissingRequiredParameter", field)
		});
		throw new SPException(strMessage);
	}

	private static string GetValueOfMultiValuedParameter(XmlDocument manifestDocument, string fieldsPath)
	{
		string text = string.Empty;
		XmlNodeList xmlNodeList = manifestDocument.SelectNodes(fieldsPath);
		if (xmlNodeList != null && xmlNodeList.Count > 0)
		{
			foreach (XmlNode item in xmlNodeList)
			{
				string innerText = item.InnerText;
				if (string.IsNullOrEmpty(text))
				{
					text = innerText;
				}
				else if (!string.IsNullOrEmpty(innerText) && !text.Contains(innerText))
				{
					text = text + ";# " + innerText;
				}
			}
		}
		return text;
	}

	private static bool GetMajorVersion(XmlDocument manifestDocument, out int versionMajor)
	{
		string text = GetValueOfOptionalParameter(manifestDocument, "version", string.Empty);
		int num = text.IndexOf('.');
		if (num > -1)
		{
			text = text.Substring(0, num);
		}
		return int.TryParse(text, out versionMajor);
	}

	private void LoadHelpContentTypes()
	{
		SPContentTypeCollection contentTypes = m_HelpLib.ContentTypes;
		helpTopicId = contentTypes.BestMatch(new SPContentTypeId("0x0101002BC33ABE0D8E4c16869C931114180652"));
		helpMediaFileId = contentTypes.BestMatch(new SPContentTypeId("0x01010200843A16AAA75E4183BE3B5C15E22CD5F3"));
		helpCategoryId = contentTypes.BestMatch(new SPContentTypeId("0x0120008DA1DFDB55E84aa7BE833756C834A9AD"));
		helpCollectionId = contentTypes.BestMatch(new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F"));
	}
}
