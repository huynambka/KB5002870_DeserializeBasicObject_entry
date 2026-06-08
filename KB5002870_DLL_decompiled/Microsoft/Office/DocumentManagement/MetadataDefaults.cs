using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement;

[ClientCallableType(ServerTypeId = "9410C048-D7DF-4E86-B218-BE5B4F4C427F", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public class MetadataDefaults
{
	internal const string DefaultMetadataDefaultsString = "<MetadataDefaults />";

	internal const string MetadataDefaultsFileName = "client_LocationBasedDefaults.html";

	internal const string XmlElementLocation = "a";

	internal const string XmlElementMetadataDefaults = "MetadataDefaults";

	internal const string XmlElementDefaultValue = "DefaultValue";

	internal const string XmlAttributeUrl = "href";

	internal const string XmlAttributeFieldName = "FieldName";

	internal const string MetadataDefaultsKey = "client_LocationBasedMetadataDefaults";

	internal const string SingleFolderXPathQuery = "/MetadataDefaults/a[@href='{0}']";

	internal const string SingleFieldXPathQuery = "/MetadataDefaults/a[@href='{0}']/DefaultValue[@FieldName='{1}']";

	internal const string SingleFieldAtFolderXPathQuery = "./DefaultValue[@FieldName='{0}']";

	internal const string DefaultsFileListProperty = "client_LocationBasedMetadataDefaults_file";

	private SPList currentList;

	private SPFile defaultsDataFile;

	private SPWeb currentWeb;

	private SPResourcePath listPath;

	private static Guid s_guidUseSPResourcePath = new Guid("{3CA9E55D-F094-4CA5-B5FC-15F2608CB7D3}");

	private bool dirtyXml;

	private bool emptyAtInit;

	private XmlDocument defaultsXmlDoc;

	internal SPResourcePath MetadataDefaultsFilePath => SPResourcePath.FromDecodedUrl("client_LocationBasedDefaults.html");

	private SPList CurrentList
	{
		get
		{
			if (currentList != null)
			{
				return currentList;
			}
			currentList = currentWeb.GetList(listPath);
			return currentList;
		}
	}

	internal XmlDocument DefaultsXml
	{
		get
		{
			if (defaultsXmlDoc == null)
			{
				RefreshDataFile();
			}
			return defaultsXmlDoc;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public MetadataDefaults(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_ListNull, CultureInfo.CurrentCulture));
		}
		currentList = list;
		listPath = currentList.RootFolder.ServerRelativePath;
		currentWeb = list.ParentWeb;
		emptyAtInit = !DefaultsXml.DocumentElement.HasChildNodes;
	}

	public MetadataDefaults(string listPath, SPWeb currentWeb)
	{
		if (string.IsNullOrEmpty(listPath))
		{
			throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_URLInvalid, CultureInfo.CurrentCulture));
		}
		this.currentWeb = currentWeb;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	public Pair[] GetDefaultMetadata(SPFolder folder)
	{
		if (folder == null)
		{
			throw new ArgumentNullException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_FolderNull, CultureInfo.CurrentCulture));
		}
		return GetDefaultMetadata(folder.ServerRelativeUrl);
	}

	private XmlNode SelectSingleFolderNode(string folderPath)
	{
		return DefaultsXml.DocumentElement.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "/MetadataDefaults/a[@href='{0}']", new object[1] { SPHttpUtility.UrlPathEncode(folderPath, false) }));
	}

	private XmlNode SelectSingleFieldDefaultNode(string folderPath, string fieldName)
	{
		return DefaultsXml.DocumentElement.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "/MetadataDefaults/a[@href='{0}']/DefaultValue[@FieldName='{1}']", new object[2]
		{
			SPHttpUtility.UrlPathEncode(folderPath, false),
			fieldName
		}));
	}

	public Pair[] GetDefaultMetadata(string folderPath)
	{
		if (string.IsNullOrEmpty(folderPath))
		{
			throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_URLInvalid, CultureInfo.CurrentCulture));
		}
		XmlNode xmlNode = SelectSingleFolderNode(folderPath);
		if (xmlNode == null)
		{
			return new Pair[0];
		}
		XmlNodeList childNodes = xmlNode.ChildNodes;
		Pair[] array = new Pair[childNodes.Count];
		int num = 0;
		for (int i = 0; i < childNodes.Count; i++)
		{
			XmlNode xmlNode2 = childNodes[i];
			XmlAttribute xmlAttribute = xmlNode2.Attributes["FieldName"];
			XmlNode firstChild = xmlNode2.FirstChild;
			if (xmlAttribute == null || firstChild == null)
			{
				ULS.SendTraceTag(1667381362u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Child node {0} of folder {1} has either no FieldName attribute or no value.", i, folderPath);
			}
			else
			{
				array[i] = new Pair(childNodes[i].Attributes["FieldName"].Value, childNodes[i].FirstChild.Value);
				num++;
			}
		}
		if (num < array.Length)
		{
			Array.Resize(ref array, num);
		}
		return array;
	}

	internal bool HasFieldDefaults(string folderPath)
	{
		if (string.IsNullOrEmpty(folderPath))
		{
			throw new ArgumentNullException("folderPath");
		}
		string text = folderPath;
		string value = listPath.DecodedUrl.Substring(0, listPath.DecodedUrl.LastIndexOf('/'));
		do
		{
			XmlNode xmlNode = SelectSingleFolderNode(text);
			if (xmlNode != null && xmlNode.ChildNodes.Count > 0)
			{
				return true;
			}
			text = text.Substring(0, text.LastIndexOf('/'));
		}
		while (!text.Equals(value));
		return false;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	public string GetFieldDefault(SPFolder folder, string fieldName)
	{
		if (folder == null)
		{
			throw new ArgumentNullException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_FolderNull, CultureInfo.CurrentCulture));
		}
		return GetFieldDefault(folder.ServerRelativeUrl, fieldName);
	}

	public string GetFieldDefault(string folderPath, string fieldName)
	{
		if (string.IsNullOrEmpty(folderPath))
		{
			throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_URLInvalid, CultureInfo.CurrentCulture));
		}
		if (string.IsNullOrEmpty(fieldName))
		{
			throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_FieldNameInvalid, CultureInfo.CurrentCulture));
		}
		XmlNode xmlNode = SelectSingleFieldDefaultNode(folderPath, fieldName);
		if (xmlNode != null)
		{
			if (xmlNode.FirstChild == null)
			{
				throw new InvalidDataException();
			}
			return xmlNode.FirstChild.Value;
		}
		return null;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	public bool RemoveFieldDefault(SPFolder folder, string fieldName)
	{
		if (folder == null)
		{
			throw new ArgumentNullException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_FolderNull, CultureInfo.CurrentCulture));
		}
		return RemoveFieldDefault(folder.ServerRelativeUrl, fieldName);
	}

	public bool RemoveFieldDefault(string folderPath, string fieldName)
	{
		if (string.IsNullOrEmpty(folderPath))
		{
			throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_URLInvalid, CultureInfo.CurrentCulture));
		}
		if (string.IsNullOrEmpty(fieldName))
		{
			throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_FieldNameInvalid, CultureInfo.CurrentCulture));
		}
		XmlNode xmlNode = SelectSingleFolderNode(folderPath);
		if (xmlNode == null)
		{
			return false;
		}
		XmlNode xmlNode2 = xmlNode.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "./DefaultValue[@FieldName='{0}']", new object[1] { fieldName }));
		if (xmlNode2 == null)
		{
			return false;
		}
		xmlNode.RemoveChild(xmlNode2);
		if (!xmlNode.HasChildNodes)
		{
			DefaultsXml.DocumentElement.RemoveChild(xmlNode);
		}
		dirtyXml = true;
		return true;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	public bool RemoveAllFieldDefaults(SPFolder folder)
	{
		if (folder == null)
		{
			throw new ArgumentNullException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_FolderNull, CultureInfo.CurrentCulture));
		}
		return RemoveAllFieldDefaults(folder.ServerRelativeUrl);
	}

	public bool RemoveAllFieldDefaults(string folderPath)
	{
		if (string.IsNullOrEmpty(folderPath))
		{
			throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_URLInvalid, CultureInfo.CurrentCulture));
		}
		XmlNode xmlNode = SelectSingleFolderNode(folderPath);
		if (xmlNode == null)
		{
			return false;
		}
		DefaultsXml.DocumentElement.RemoveChild(xmlNode);
		dirtyXml = true;
		return true;
	}

	public void RemoveAllDefaults()
	{
		DefaultsXml.DocumentElement.RemoveAll();
		dirtyXml = true;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	public bool SetFieldDefault(SPFolder folder, string fieldName, string value)
	{
		if (folder == null)
		{
			throw new ArgumentNullException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_ListNull, CultureInfo.CurrentCulture));
		}
		return SetFieldDefault(folder.ServerRelativeUrl, fieldName, value);
	}

	public bool SetFieldDefault(string folderPath, string fieldName, string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_NoValue, CultureInfo.CurrentCulture));
		}
		if (string.IsNullOrEmpty(folderPath))
		{
			throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_URLInvalid, CultureInfo.CurrentCulture));
		}
		if (string.IsNullOrEmpty(fieldName))
		{
			throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_FieldNameInvalid, CultureInfo.CurrentCulture));
		}
		XmlNode xmlNode = SelectSingleFolderNode(folderPath);
		if (xmlNode == null)
		{
			xmlNode = DefaultsXml.CreateNode("element", "a", string.Empty);
			XmlAttribute xmlAttribute = DefaultsXml.CreateAttribute("href");
			xmlAttribute.Value = SPHttpUtility.UrlPathEncode(folderPath.ToString(), false);
			xmlNode.Attributes.Append(xmlAttribute);
			DefaultsXml.DocumentElement.AppendChild(xmlNode);
		}
		XmlNode xmlNode2 = xmlNode.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "./DefaultValue[@FieldName='{0}']", new object[1] { fieldName }));
		if (xmlNode2 != null)
		{
			xmlNode2.FirstChild.Value = value;
			dirtyXml = true;
			return true;
		}
		if (CurrentList.Fields.GetFieldByInternalName(fieldName) == null)
		{
			return false;
		}
		XmlElement newChild = DefaultsXml.CreateElement("DefaultValue");
		XmlText newChild2 = DefaultsXml.CreateTextNode(value);
		XmlAttribute xmlAttribute2 = DefaultsXml.CreateAttribute("FieldName");
		xmlAttribute2.Value = fieldName;
		xmlNode.AppendChild(newChild);
		xmlNode.LastChild.AppendChild(newChild2);
		xmlNode.LastChild.Attributes.Append(xmlAttribute2);
		dirtyXml = true;
		return true;
	}

	public bool ApplyDefaults(SPListItem item)
	{
		return ApplyDefaults(item, null);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3", "1cb8dc53-eb83-4633-9407-6403ec8b74a7", "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	internal bool ApplyDefaults(SPListItem item, SPFieldCollection fields)
	{
		if (item == null || item.Url == null)
		{
			return false;
		}
		SPFolder folder;
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "MetadataDefaults.ApplyDefaultsKillSwitchId"))
		{
			SPResourcePath directory = SPUtility.GetDirectory(item.Path);
			folder = currentWeb.GetFolder(directory);
		}
		else
		{
			string urlDirectory = SPUtility.GetUrlDirectory(item.Url);
			folder = currentWeb.GetFolder(urlDirectory);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text = folder.ServerRelativeUrl;
		string value = listPath.DecodedUrl.Substring(0, listPath.DecodedUrl.LastIndexOf('/'));
		do
		{
			Pair[] defaultMetadata = GetDefaultMetadata(text);
			Pair[] array = defaultMetadata;
			foreach (Pair pair in array)
			{
				if (!dictionary.ContainsKey(pair.First.ToString()))
				{
					dictionary.Add(pair.First.ToString(), (string)pair.Second);
				}
			}
			text = text.Substring(0, text.LastIndexOf('/'));
		}
		while (!text.Equals(value));
		if (fields == null)
		{
			fields = CurrentList.Fields;
		}
		foreach (KeyValuePair<string, string> item2 in dictionary)
		{
			try
			{
				string key = item2.Key;
				SPField fieldByInternalName = fields.GetFieldByInternalName(key);
				Guid id = fieldByInternalName.Id;
				object itemValue = item[id];
				object defaultValueTyped = fieldByInternalName.DefaultValueTyped;
				if (IsItemValueNull(itemValue, fieldByInternalName) || (defaultValueTyped != null && IsValueEqualToListDefault(itemValue, defaultValueTyped, fieldByInternalName)))
				{
					CommonUtility.SetFieldValueOnItem(item, fieldByInternalName, item2.Value);
				}
			}
			catch
			{
				ULS.SendTraceTag(1731277420u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Exception encountered when trying to apply default value \"{0}\" from location {1} on field \"{2}\"", item2.Value, item.Url, item2.Key);
			}
		}
		return dictionary.Count > 0;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[SuppressPoundPercentUnsafeRef(new string[] { "3dbc863b-c6a9-4fcb-b5ee-8fc431bc8cf8", "22043be5-0b23-42c4-9b61-1f72e3ee76d0", "a1ff5589-a86b-4def-a230-952b687944bd" })]
	public void Update()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		if (!dirtyXml)
		{
			return;
		}
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(DefaultsXml.OuterXml);
		if (defaultsDataFile == null)
		{
			SPFolder folder;
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocSetWelcomePageControl.BuildV15BreadcrumbScript"))
			{
				if (!SPFolderHierarchy.TryGetFolderByPath(CurrentList.ParentWeb, SPUrlUtility.CombineUrl(listPath, SPResourcePath.FromDecodedUrl("Forms")), fCheckIfExists: true, out folder))
				{
					throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_NoFormsFolder, CultureInfo.CurrentCulture));
				}
			}
			else if (!SPFolderHierarchy.TryGetFolderByUrl(CurrentList.ParentWeb, SPUrlUtility.CombineUrl(listPath.DecodedUrl, "Forms"), fCheckIfExists: true, out folder))
			{
				throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataDefaults_NoFormsFolder, CultureInfo.CurrentCulture));
			}
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.ProvisionDefaultDocumentsKillSwitchId"))
			{
				SPFileCollectionAddParameters val = new SPFileCollectionAddParameters();
				defaultsDataFile = folder.Files.Add(MetadataDefaultsFilePath, bytes, val);
			}
			else
			{
				defaultsDataFile = folder.Files.Add("client_LocationBasedDefaults.html", bytes);
			}
		}
		else
		{
			defaultsDataFile.SaveBinary(bytes);
		}
		if (DefaultsXml.DocumentElement.HasChildNodes)
		{
			if (emptyAtInit)
			{
				CommonUtility.AddEventHandler(CurrentList, "LocationBasedMetadataDefaultsReceiver ItemAdded", typeof(LocationBasedMetadataDefaultsReceiver), (SPEventReceiverType)10001, 1000, (SPEventReceiverSynchronization)1);
				CurrentList.RootFolder.Properties["client_LocationBasedMetadataDefaults_file"] = defaultsDataFile.ServerRelativeUrl;
				CurrentList.RootFolder.Update();
			}
		}
		else if (!emptyAtInit)
		{
			CommonUtility.RemoveEventHandler(CurrentList, "LocationBasedMetadataDefaultsReceiver ItemAdded", (SPEventReceiverType)10001);
			CurrentList.RootFolder.Properties.Remove("client_LocationBasedMetadataDefaults_file");
			CurrentList.RootFolder.Update();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
	private void RefreshDataFile()
	{
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "MetadataDefaults.RefreshDataFileKillSwitchId"))
		{
			SPResourcePath val = SPUrlUtility.CombineUrl(listPath, SPResourcePath.FromDecodedUrl("Forms/client_LocationBasedDefaults.html"));
			defaultsDataFile = currentWeb.GetFile(val);
		}
		else
		{
			defaultsDataFile = currentWeb.GetFile(SPUrlUtility.CombineUrl(listPath.DecodedUrl, "Forms/client_LocationBasedDefaults.html"));
		}
		if (defaultsDataFile != null && defaultsDataFile.Exists)
		{
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			string text = uTF8Encoding.GetString(defaultsDataFile.OpenBinary());
			defaultsXmlDoc = new XmlDocument();
			try
			{
				CommonUtility.LoadXmlString(defaultsXmlDoc, text);
			}
			catch (XmlException)
			{
				Match match = Regex.Match(text, "< *?MetadataDefaults ?>.*?</ *?MetadataDefaults *?>", RegexOptions.Singleline);
				if (!match.Success)
				{
					match = Regex.Match(text, "< *?MetadataDefaults *?/>", RegexOptions.Singleline);
				}
				if (match.Success)
				{
					CommonUtility.LoadXmlString(defaultsXmlDoc, match.ToString());
				}
			}
		}
		if (defaultsXmlDoc == null)
		{
			defaultsXmlDoc = new XmlDocument();
			CommonUtility.LoadXmlString(defaultsXmlDoc, "<MetadataDefaults />");
		}
	}

	private static bool IsValueEqualToListDefault(object itemValue, object listDefault, SPField field)
	{
		switch (field.TypeAsString)
		{
		case "MultiChoice":
			return field.GetFieldValue(itemValue.ToString()).ToString().Equals(field.GetFieldValue(listDefault.ToString()).ToString(), StringComparison.Ordinal);
		case "TaxonomyFieldType":
		case "TaxonomyFieldTypeMulti":
			return itemValue.ToString().Equals(listDefault.ToString().ToString(), StringComparison.OrdinalIgnoreCase);
		default:
			return itemValue.ToString().Equals(listDefault.ToString().ToString(), StringComparison.Ordinal);
		}
	}

	private static bool IsItemValueNull(object itemValue, SPField field)
	{
		if (itemValue == null)
		{
			return true;
		}
		if (field.TypeAsString == "TaxonomyFieldTypeMulti")
		{
			return ((TaxonomyFieldValueCollection)itemValue).Count <= 0;
		}
		return false;
	}
}
