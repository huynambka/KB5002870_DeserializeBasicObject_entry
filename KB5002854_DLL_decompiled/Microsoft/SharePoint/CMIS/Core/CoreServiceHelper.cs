using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.CMIS.Core;

internal class CoreServiceHelper
{
	public static class FeedHelperForRootFolder
	{
		public static cmisPropertyDateTime GetCreatedDate(SPList list)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected O, but got Unknown
			if (list == null)
			{
				ULS.SendTraceTag(373705u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FeedHelperForRootFolder::GetCreatedDate() - list is null. Throwing.");
				throw new ArgumentNullException("list");
			}
			cmisPropertyDateTime val = new cmisPropertyDateTime();
			((cmisProperty)val).localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, enumPropertiesFolder.creationDate.ToString());
			((cmisProperty)val).queryName = enumPropertiesFolder.creationDate.ToString();
			((cmisProperty)val).displayName = enumPropertiesFolder.creationDate.ToString();
			cmisPropertyDateTime val2 = val;
			((cmisProperty)val2).propertyDefinitionId = ((cmisProperty)val2).queryName;
			string s = list.RootFolder.Properties["vti_timecreated"].ToString();
			DateTime dateTime = DateTime.Parse(s, CultureInfo.CurrentCulture);
			val2.value = new DateTime[1] { dateTime };
			return val2;
		}

		public static cmisPropertyString GetCreatedBy(SPList list, bool shouldValueBeHidden)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected O, but got Unknown
			if (list == null)
			{
				ULS.SendTraceTag(373707u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FeedHelperForRootFolder::GetCreatedBy() - list is null. Throwing.");
				throw new ArgumentNullException("list");
			}
			cmisPropertyString val = new cmisPropertyString();
			((cmisProperty)val).localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, enumPropertiesFolder.createdBy.ToString());
			((cmisProperty)val).queryName = enumPropertiesFolder.createdBy.ToString();
			((cmisProperty)val).displayName = enumPropertiesFolder.createdBy.ToString();
			val.value = (shouldValueBeHidden ? new string[0] : new string[1] { ((SPPrincipal)list.Author).Name });
			cmisPropertyString val2 = val;
			((cmisProperty)val2).propertyDefinitionId = ((cmisProperty)val2).queryName;
			return val2;
		}

		public static cmisPropertyDateTime GetLastModificationDate(SPList list)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected O, but got Unknown
			if (list == null)
			{
				ULS.SendTraceTag(373709u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FeedHelperForRootFolder::GetLastModificationDate() - list is null. Throwing.");
				throw new ArgumentNullException("list");
			}
			cmisPropertyDateTime val = new cmisPropertyDateTime();
			((cmisProperty)val).localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, enumPropertiesFolder.lastModificationDate.ToString());
			((cmisProperty)val).queryName = enumPropertiesFolder.lastModificationDate.ToString();
			((cmisProperty)val).displayName = enumPropertiesFolder.lastModificationDate.ToString();
			cmisPropertyDateTime val2 = val;
			string s = list.RootFolder.Properties["vti_timelastmodified"].ToString();
			DateTime dateTime = DateTime.Parse(s, CultureInfo.CurrentCulture);
			val2.value = new DateTime[1] { dateTime };
			((cmisProperty)val2).propertyDefinitionId = ((cmisProperty)val2).queryName;
			return val2;
		}
	}

	private const int CONTENTTYPEIDGUIDLENGTH = 32;

	private static Dictionary<string, string> mimeMap;

	public static int NumberOfRolesMappingToCmisBasicPermissions => 3;

	public static void MergeNameAndContentStreamFileName(SPList list, cmisPropertiesType properties, cmisContentStreamType contentStream)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			properties = new cmisPropertiesType();
		}
		string text = null;
		string text2 = null;
		cmisProperty cmisPropertyByQueryName = GetCmisPropertyByQueryName(properties, enumPropertiesDocument.name);
		cmisPropertyString val = (cmisPropertyString)(object)((cmisPropertyByQueryName is cmisPropertyString) ? cmisPropertyByQueryName : null);
		cmisProperty cmisPropertyByQueryName2 = GetCmisPropertyByQueryName(properties, enumPropertiesDocument.contentStreamFileName);
		cmisPropertyString val2 = (cmisPropertyString)(object)((cmisPropertyByQueryName2 is cmisPropertyString) ? cmisPropertyByQueryName2 : null);
		if (val != null)
		{
			if (val.value == null || val.value.Length != 1)
			{
				ULS.SendTraceTag(373535u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::MergeNameAndContentStreamFileName() - property name invalid '{0}'. Throwing.", (val.value != null) ? val.value.Length.ToString(CultureInfo.InvariantCulture) : "NULL");
				throw new InvalidArgumentException("properties", (string)null);
			}
			text = val.value[0];
		}
		if (val2 != null)
		{
			if (val2.value == null || val2.value.Length != 1)
			{
				ULS.SendTraceTag(373536u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::MergeNameAndContentStreamFileName() - property contentstreamfilename invalid. '{0}'. Throwing.", (val2.value != null) ? val2.value.Length.ToString(CultureInfo.InvariantCulture) : "NULL");
				throw new InvalidArgumentException("properties", (string)null);
			}
			text2 = val2.value[0];
		}
		if (contentStream != null && !string.IsNullOrEmpty(contentStream.filename))
		{
			if (val2 == null)
			{
				val2 = new cmisPropertyString();
				((cmisProperty)val2).queryName = enumPropertiesDocument.contentStreamFileName.ToString();
				((cmisProperty)val2).localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, enumPropertiesDocument.contentStreamFileName.ToString());
				val2.value = new string[1] { contentStream.filename };
				List<cmisProperty> list2 = new List<cmisProperty>();
				if (properties.Items != null)
				{
					list2.AddRange(properties.Items);
				}
				list2.Add((cmisProperty)(object)val2);
				properties.Items = list2.ToArray();
			}
			else
			{
				val2.value[0] = contentStream.filename;
			}
			text2 = val2.value[0];
		}
		if (text != null && text2 != null)
		{
			string text3 = text;
			string text4 = null;
			if (text2.Contains('.'))
			{
				text4 = text2.Substring(text2.LastIndexOf('.'));
				text3 = ((!text3.Contains('.')) ? (text3 + text4) : (text3.Substring(0, text3.LastIndexOf('.')) + text4));
			}
			val.value[0] = text3;
			contentStream.filename = text3;
			RemoveCmisPropertyItem(ref properties, enumPropertiesDocument.contentStreamFileName.ToString());
		}
	}

	public static cmisProperty GetCmisPropertyByQueryName(cmisPropertiesType properties, string queryName)
	{
		if (properties == null || properties.Items == null)
		{
			return null;
		}
		cmisProperty[] items = properties.Items;
		foreach (cmisProperty val in items)
		{
			if (string.Equals(val.queryName, queryName, StringComparison.OrdinalIgnoreCase))
			{
				return val;
			}
		}
		return null;
	}

	public static cmisProperty GetCmisPropertyByPropertyDefinitionId(cmisPropertiesType properties, string propertyDefinitionId)
	{
		cmisProperty result = null;
		if (properties != null && properties.Items != null)
		{
			cmisProperty[] items = properties.Items;
			foreach (cmisProperty val in items)
			{
				if (string.Equals(val.propertyDefinitionId, propertyDefinitionId, StringComparison.OrdinalIgnoreCase))
				{
					return val;
				}
			}
		}
		return result;
	}

	public static string GetObjectIdFromProperties(cmisPropertiesType properties)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		string result = null;
		if (properties != null && properties.Items != null)
		{
			cmisProperty cmisPropertyByPropertyDefinitionId = GetCmisPropertyByPropertyDefinitionId(properties, enumPropertiesDocument.objectId);
			cmisPropertyId val = (cmisPropertyId)(object)((cmisPropertyByPropertyDefinitionId is cmisPropertyId) ? cmisPropertyByPropertyDefinitionId : null);
			if (val == null || val.value == null || val.value.Length != 1)
			{
				ULS.SendTraceTag(373537u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetObjectIdFromProperties() - the value of the propertyID object is invalid. Throwing.");
				throw new InvalidArgumentException("properties/objectId", (string)null);
			}
			result = val.value[0];
		}
		return result;
	}

	public static void PeekListContentType(SPList list, out bool hasDocumentType, out bool hasFolderType)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			ULS.SendTraceTag(373538u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::PeekListContentType() - list is null. Throwing.");
			throw new ArgumentNullException("list");
		}
		hasDocumentType = (hasFolderType = false);
		foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
		{
			SPContentType val = item;
			if (val.Hidden)
			{
				continue;
			}
			if (IsContentTypeDescendant(list, "0x0101", ((object)val.Id/*cast due to .constrained prefix*/).ToString(), out var descendantGenerationNumber))
			{
				hasDocumentType = true;
			}
			if (!hasFolderType && IsContentTypeDescendant(list, "0x0120", ((object)val.Id/*cast due to .constrained prefix*/).ToString(), out descendantGenerationNumber))
			{
				if (IsForbiddenBaseFolderType(list, val))
				{
					hasFolderType = false;
				}
				else if (IsBaseContentType(val))
				{
					if (list.EnableFolderCreation)
					{
						hasFolderType = true;
					}
					else
					{
						hasFolderType = false;
					}
				}
				else
				{
					hasFolderType = true;
				}
			}
			if (hasDocumentType && hasFolderType)
			{
				break;
			}
		}
	}

	internal static void EnsureLocalName(SPList list, cmisProperty[] allProperties)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (allProperties == null)
		{
			return;
		}
		foreach (cmisProperty val in allProperties)
		{
			if (string.IsNullOrEmpty(val.queryName) && !string.IsNullOrEmpty(val.propertyDefinitionId))
			{
				val.queryName = val.propertyDefinitionId;
			}
			if (string.IsNullOrEmpty(val.localName))
			{
				if (string.IsNullOrEmpty(val.queryName))
				{
					ULS.SendTraceTag(373539u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "QueryName is null or empty. Throwing.");
					throw new InvalidArgumentException("properties", (string)null);
				}
				val.localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, val.queryName);
			}
		}
	}

	public static Dictionary<TKey, TValue> MergeDictionary<TKey, TValue>(Dictionary<TKey, TValue> dict1, Dictionary<TKey, TValue> dict2)
	{
		if (dict1 == null)
		{
			return dict2;
		}
		if (dict2 == null)
		{
			return dict1;
		}
		Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>(dict1);
		foreach (TKey key in dict2.Keys)
		{
			if (dictionary.ContainsKey(key))
			{
				ULS.SendTraceTag(373568u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisCannotMergeDict"));
				InnerLogicErrorException.Assert(false);
			}
			dictionary.Add(key, dict2[key]);
		}
		return dictionary;
	}

	public static string GetSPListAuthor(SPList list)
	{
		if (list == null)
		{
			ULS.SendTraceTag(373569u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetSPListAuthor() - list is null. Throwing.");
			throw new ArgumentNullException("list");
		}
		return ((SPPrincipal)list.Author).Name;
	}

	public static string GetHostURL(string fullURI)
	{
		Uri uri = new Uri(fullURI);
		return uri.Scheme + "://" + uri.Host;
	}

	public static int GetPositionOfEndNode(string xmlDoc, string nodeName, int startPosition, out string endNodeTag)
	{
		if (xmlDoc == null)
		{
			ULS.SendTraceTag(373570u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetPositionOfEndNode() - xmlDoc is null. Throwing.");
			throw new ArgumentNullException("xmlDoc");
		}
		if (nodeName == null)
		{
			ULS.SendTraceTag(373571u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetPOsitionOdEndNode() - nodeName is null. Throwing.");
			throw new ArgumentNullException("nodeName");
		}
		string text = "<" + nodeName;
		endNodeTag = "</" + nodeName + ">";
		checked
		{
			int num = xmlDoc.IndexOf(text, startPosition + text.Length, StringComparison.OrdinalIgnoreCase);
			int num2 = xmlDoc.IndexOf(endNodeTag, startPosition, StringComparison.OrdinalIgnoreCase);
			while (num != -1 && num <= num2)
			{
				num = xmlDoc.IndexOf(text, num + text.Length, StringComparison.OrdinalIgnoreCase);
				num2 = xmlDoc.IndexOf(endNodeTag, num2 + endNodeTag.Length, StringComparison.OrdinalIgnoreCase);
			}
			return num2;
		}
	}

	public static string RemoveXmlElementName(string xmlDoc, string nodeName)
	{
		if (xmlDoc == null)
		{
			ULS.SendTraceTag(373572u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::RemoveXmlElementName() - xmlDoc is null. Throwing.");
			throw new ArgumentNullException("xmlDoc");
		}
		if (nodeName == null)
		{
			ULS.SendTraceTag(373573u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::RemoveXmlElementName() - nodename is null. Throwing.");
			throw new ArgumentNullException("nodeName");
		}
		string value = "<" + nodeName + " ";
		int num = xmlDoc.IndexOf(value, StringComparison.Ordinal);
		if (num == -1)
		{
			value = "<" + nodeName + ">";
			num = xmlDoc.IndexOf(value, StringComparison.Ordinal);
		}
		if (num == -1)
		{
			return xmlDoc;
		}
		int num2 = xmlDoc.IndexOf('>', num);
		if (num2 == -1)
		{
			ULS.SendTraceTag(373574u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisXmlFormatIsWrong"));
			return xmlDoc;
		}
		string oldData = xmlDoc.Substring(num, checked(num2 - num + 1));
		string endNodeTag;
		int positionOfEndNode = GetPositionOfEndNode(xmlDoc, nodeName, num, out endNodeTag);
		if (positionOfEndNode == -1)
		{
			ULS.SendTraceTag(373575u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisXmlFormatIsWrong"));
			return xmlDoc;
		}
		xmlDoc = StringHelper.ReplaceFirstString(xmlDoc, endNodeTag, string.Empty, positionOfEndNode, StringComparison.OrdinalIgnoreCase);
		xmlDoc = StringHelper.ReplaceFirstString(xmlDoc, oldData, string.Empty, num, StringComparison.OrdinalIgnoreCase);
		xmlDoc = RemoveXmlElementName(xmlDoc, nodeName);
		return xmlDoc;
	}

	public static string RemoveXmlElementWithContent(string xmlDoc, string nodeName)
	{
		if (xmlDoc == null)
		{
			ULS.SendTraceTag(373576u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::RemoveXmlElementWithContent() - xmlDoc is null. Throwing.");
			throw new ArgumentNullException("xmlDoc");
		}
		if (nodeName == null)
		{
			ULS.SendTraceTag(373577u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::RemoveXmlElementWithContent() - nodeName is null. Throwing.");
			throw new ArgumentNullException("nodeName");
		}
		string value = "<" + nodeName + " ";
		int num = xmlDoc.IndexOf(value, StringComparison.Ordinal);
		if (num == -1)
		{
			value = "<" + nodeName + ">";
			num = xmlDoc.IndexOf(value, StringComparison.Ordinal);
		}
		if (num == -1)
		{
			return xmlDoc;
		}
		string endNodeTag;
		int positionOfEndNode = GetPositionOfEndNode(xmlDoc, nodeName, num, out endNodeTag);
		if (positionOfEndNode == -1)
		{
			ULS.SendTraceTag(373578u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisXmlFormatIsWrong"));
			return xmlDoc;
		}
		string oldData = xmlDoc.Substring(num, checked(positionOfEndNode - num + endNodeTag.Length));
		while (true)
		{
			string text = StringHelper.ReplaceFirstString(xmlDoc, oldData, string.Empty, 0, StringComparison.OrdinalIgnoreCase);
			if (text == xmlDoc)
			{
				break;
			}
			xmlDoc = text;
		}
		return xmlDoc;
	}

	public static SPContentType GetSPBaseContentType(SPList list, SPContentTypeId baseCtid, bool fallbackToWeb)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			ULS.SendTraceTag(373580u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetSpDocumentCotentType() - list is null. Throwing.");
			throw new ArgumentNullException("list");
		}
		foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
		{
			SPContentType val = item;
			if (IsContentTypeDescendant(list, baseCtid, val.Id, out var descendantGenerationNumber) && descendantGenerationNumber == 0)
			{
				return val;
			}
		}
		if (fallbackToWeb)
		{
			ULS.SendTraceTag(2472074u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, "Falling back to web content type for CT {0}", baseCtid);
			SPContentType val2 = list.ParentWeb.AvailableContentTypes[baseCtid];
			if (val2 == null)
			{
				ULS.SendTraceTag(2472075u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, "Could not find content type despite falling back to web content type for CT {0}", baseCtid);
			}
			return val2;
		}
		return null;
	}

	public static SPContentType GetSPDocumentContentType(SPList list)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SPContentType sPBaseContentType = GetSPBaseContentType(list, SPBuiltInContentTypeId.Document, fallbackToWeb: true);
		if (sPBaseContentType == null)
		{
			ULS.SendTraceTag(373581u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisCannotGetSPDocumentContentTypeId"));
		}
		return sPBaseContentType;
	}

	public static string GetSPDocumentContentTypeId(SPList list)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		SPContentType sPDocumentContentType = GetSPDocumentContentType(list);
		if (sPDocumentContentType == null)
		{
			ULS.SendTraceTag(373582u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisCannotGetSPDocumentContentTypeId"));
			return null;
		}
		return ((object)sPDocumentContentType.Id/*cast due to .constrained prefix*/).ToString();
	}

	public static string WrapContentTypeIdIntoCmisId(SPList list, SPContentType contentType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return WrapContentTypeIdIntoCmisId(list, contentType.Id, null);
	}

	public static string WrapContentTypeIdIntoCmisId(SPList list, SPContentType contentType, bool isFolder)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return WrapContentTypeIdIntoCmisId(list, contentType.Id, (bool?)isFolder);
	}

	public unsafe static string WrapContentTypeIdIntoCmisId(SPList list, SPContentTypeId contentTypeId, bool? isFolder)
	{
		return WrapContentTypeIdIntoCmisId(list, ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString(), isFolder);
	}

	public static string WrapContentTypeIdIntoCmisId(SPList list, string contentTypeId, bool? isFolder)
	{
		if (!isFolder.HasValue || !isFolder.Value)
		{
			string sPDocumentContentTypeId = GetSPDocumentContentTypeId(list);
			if (string.Equals(contentTypeId, sPDocumentContentTypeId, StringComparison.OrdinalIgnoreCase))
			{
				return "cmis:document";
			}
		}
		if (!isFolder.HasValue || isFolder.Value)
		{
			string sPFolderContentTypeId = GetSPFolderContentTypeId(list);
			if (string.Equals(contentTypeId, sPFolderContentTypeId, StringComparison.OrdinalIgnoreCase))
			{
				return "cmis:folder";
			}
		}
		return contentTypeId.ToString();
	}

	public static SPContentType GetSPFolderContentType(SPList list)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SPContentType sPBaseContentType = GetSPBaseContentType(list, SPBuiltInContentTypeId.Folder, fallbackToWeb: true);
		if (sPBaseContentType == null)
		{
			ULS.SendTraceTag(373584u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisCannotGetSPFolderContentTypeId"));
		}
		return sPBaseContentType;
	}

	public static string GetSPFolderContentTypeId(SPList list)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		SPContentType sPFolderContentType = GetSPFolderContentType(list);
		if (sPFolderContentType == null)
		{
			ULS.SendTraceTag(373585u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisCannotGetSPFolderContentTypeId"));
			return null;
		}
		return ((object)sPFolderContentType.Id/*cast due to .constrained prefix*/).ToString();
	}

	public static bool IsContentTypeDescendant(SPList list, string parentTypeId, string childTypeId, out int descendantGenerationNumber)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (parentTypeId == null)
		{
			ULS.SendTraceTag(373592u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::IsContentTypeDescendant() - parentTypeId is null. Throwing.");
			throw new ArgumentNullException("parentTypeId");
		}
		if (childTypeId == null)
		{
			ULS.SendTraceTag(373593u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::IsContentTypeDescendant() - childTypeId is null. Throwing.");
			throw new ArgumentNullException("childTypeId");
		}
		descendantGenerationNumber = -1;
		try
		{
			SPContentTypeId parentId = new SPContentTypeId(parentTypeId);
			SPContentTypeId childId = new SPContentTypeId(childTypeId);
			return IsContentTypeDescendant(list, parentId, childId, out descendantGenerationNumber);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(373594u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex.ToString());
			return false;
		}
	}

	public unsafe static bool IsContentTypeDescendant(SPList list, SPContentTypeId parentId, SPContentTypeId childId, out int descendantGenerationNumber)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			ULS.SendTraceTag(373591u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::IsContentTypeDescendant() - list is null. Throwing.");
			throw new ArgumentNullException("list");
		}
		descendantGenerationNumber = -1;
		SPContentType val = list.ContentTypes[parentId];
		if (val != null)
		{
			parentId = val.Parent.Id;
		}
		SPContentType val2 = list.ContentTypes[childId];
		if (val2 != null)
		{
			childId = val2.Parent.Id;
		}
		if (parentId == childId)
		{
			descendantGenerationNumber = 0;
			ULS.SendTraceTag(373595u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, CoreServiceBase.GetResourceString("ReturnedTrue"));
			return true;
		}
		if (!((SPContentTypeId)(ref parentId)).IsParentOf(childId))
		{
			return false;
		}
		string text = ((object)(*(SPContentTypeId*)(&childId))/*cast due to .constrained prefix*/).ToString();
		string text2 = ((object)(*(SPContentTypeId*)(&parentId))/*cast due to .constrained prefix*/).ToString();
		string text3 = text.Substring(text2.Length);
		if (text3.Length % 2 != 0)
		{
			ULS.SendTraceTag(373598u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::IsContentTypeDescendant() - descendants length is not even. Throwing.");
			throw new ArgumentException(CoreServiceBase.GetResourceString("ContentTypeIDFormatInvalid"));
		}
		descendantGenerationNumber = 0;
		checked
		{
			for (int i = 0; i < text3.Length; i += 2)
			{
				if (text3[i] == '0' && text3[i + 1] == '0')
				{
					i += 32;
				}
				descendantGenerationNumber++;
			}
			ULS.SendTraceTag(373599u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, CoreServiceBase.GetResourceString("ReturnedTrue"));
			return true;
		}
	}

	public static bool IsContentTypeDescendant(SPList list, SPContentType parentType, SPContentType childType, out int descendantGenerationNumber)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(373600u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, "");
		if (list == null)
		{
			ULS.SendTraceTag(373601u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::IsContentTypeDescendant() - list is null. Throwing.");
			throw new ArgumentNullException("list");
		}
		if (parentType == null)
		{
			ULS.SendTraceTag(373602u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::IsContentTypeDescendant() - parentType is null. Throwing.");
			throw new ArgumentNullException("parentType");
		}
		if (childType == null)
		{
			ULS.SendTraceTag(373603u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::IsContentTypeDescendant() - childType is null. Throwing.");
			throw new ArgumentNullException("childType");
		}
		descendantGenerationNumber = -1;
		string parentTypeId = ((string.Compare(((object)parentType.Id/*cast due to .constrained prefix*/).ToString(), "0x0101", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(((object)parentType.Id/*cast due to .constrained prefix*/).ToString(), "0x0101", StringComparison.OrdinalIgnoreCase) != 0) ? ((object)parentType.Parent.Id/*cast due to .constrained prefix*/).ToString() : ((object)parentType.Id/*cast due to .constrained prefix*/).ToString());
		string childTypeId = ((string.Compare(((object)childType.Id/*cast due to .constrained prefix*/).ToString(), "0x0101", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(((object)childType.Id/*cast due to .constrained prefix*/).ToString(), "0x0101", StringComparison.OrdinalIgnoreCase) != 0) ? ((object)childType.Parent.Id/*cast due to .constrained prefix*/).ToString() : ((object)childType.Id/*cast due to .constrained prefix*/).ToString());
		return IsContentTypeDescendant(list, parentTypeId, childTypeId, out descendantGenerationNumber);
	}

	public static SPListItem TryGetRandomSPListItem(SPList list)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		if (list == null)
		{
			ULS.SendTraceTag(373632u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::TryGetRandomSPListItem() - list is null. Throwing.");
			throw new ArgumentNullException("list");
		}
		SPQuery val = new SPQuery();
		val.RowLimit = 1u;
		SPListItemCollection items = list.GetItems(val);
		if (((SPBaseCollection)items).Count == 0)
		{
			return null;
		}
		return items[0];
	}

	public static string RemovePortNumber(string requestUrl)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Uri uri = null;
		try
		{
			uri = new Uri(requestUrl);
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceTag(373633u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Url='{0}' format is wrong. Caught Exception:'{1}'.", (requestUrl != null) ? requestUrl : "NULL", ex.ToString());
			throw new InvalidArgumentException("requestUrl", ex.Message, (Exception)ex);
		}
		if (uri.Port != 80)
		{
			string text = uri.Scheme + "://" + uri.Host + ":" + uri.Port;
			string text2 = string.Empty;
			if (uri.AbsoluteUri.Length > text.Length)
			{
				text2 = uri.AbsoluteUri.Substring(text.Length);
			}
			string text3 = uri.Scheme + "://" + uri.Host;
			requestUrl = text3 + text2;
		}
		return requestUrl;
	}

	public static XmlNode GetXmlElementByTagName(XmlDocument xmlDoc, string nodeName)
	{
		if (xmlDoc == null)
		{
			ULS.SendTraceTag(373634u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetXmlElementByTagName() - xmlDoc is null. Throwing.");
			throw new ArgumentNullException("xmlDoc");
		}
		if (nodeName == null)
		{
			ULS.SendTraceTag(373635u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetXmlElementByTagName() - nodeName is null. Throwing.");
			throw new ArgumentNullException("nodeName");
		}
		XmlNodeList elementsByTagName = xmlDoc.GetElementsByTagName(nodeName);
		if (elementsByTagName.Count != 1)
		{
			ULS.SendTraceTag(373636u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisGetXmlNodeFailed"));
			return null;
		}
		return elementsByTagName[0];
	}

	public static string TryGetXmlElementAttribute(XmlDocument xmlDoc, string nodeName, string nodeAttribute)
	{
		XmlNode xmlElementByTagName = GetXmlElementByTagName(xmlDoc, nodeName);
		if (xmlElementByTagName == null)
		{
			ULS.SendTraceTag(373637u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisCannotGetRootNode") + nodeName);
			return null;
		}
		XmlAttribute xmlAttribute = xmlElementByTagName.Attributes[nodeAttribute];
		if (xmlAttribute == null)
		{
			ULS.SendTraceTag(373638u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisGetXmlAttributeFailed"));
			return null;
		}
		return xmlAttribute.Value;
	}

	public static bool IsForbiddenBaseFolderType(SPList list, SPContentType contentType)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			ULS.SendTraceTag(373639u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::IsForbiddenBaseFolderType() - list is null. Throwing.");
			throw new ArgumentNullException("list");
		}
		if (contentType == null)
		{
			ULS.SendTraceTag(373640u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::IsForbiddenBaseFolderType() - contentType is null. Throwing.");
			throw new ArgumentNullException("contentType");
		}
		SPContentType parent = contentType.Parent;
		if (string.Equals(((object)parent.Id/*cast due to .constrained prefix*/).ToString(), "0x0120", StringComparison.OrdinalIgnoreCase))
		{
			if (list.EnableFolderCreation)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool IsBaseContentType(SPContentType contentType)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (contentType == null)
		{
			ULS.SendTraceTag(373641u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::IsBaseContentType() - contentType is null. Throwing.");
			throw new ArgumentNullException("contentType");
		}
		SPContentType parent = contentType.Parent;
		if (string.Equals(((object)parent.Id/*cast due to .constrained prefix*/).ToString(), "0x0101", StringComparison.OrdinalIgnoreCase) || string.Equals(((object)parent.Id/*cast due to .constrained prefix*/).ToString(), "0x0120", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	public static string GetCmisPermissionName(SPRoleDefinition sharepointRoleDefinition)
	{
		if (sharepointRoleDefinition == null)
		{
			ULS.SendTraceTag(373642u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetCmisPermissionName() - sharePointRoleDefinition is null. Throwing.");
			throw new ArgumentNullException("sharepointRoleDefinition");
		}
		if (sharepointRoleDefinition.Id == 1073741826)
		{
			return "cmis:read";
		}
		if (sharepointRoleDefinition.Id == 1073741827)
		{
			return "cmis:write";
		}
		if (sharepointRoleDefinition.Id == 1073741829)
		{
			return "cmis:all";
		}
		return sharepointRoleDefinition.Name;
	}

	public static bool DoesMatchCmisBasicPermission(SPRoleDefinition sharepointRoleDefinition)
	{
		if (sharepointRoleDefinition == null)
		{
			ULS.SendTraceTag(406738u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::DoesMatchCmisBasicPermission() - sharePointRoleDefinition is null. Throwing.");
			throw new ArgumentNullException("sharepointRoleDefinition");
		}
		if (sharepointRoleDefinition.Id != 1073741826 && sharepointRoleDefinition.Id != 1073741827)
		{
			return sharepointRoleDefinition.Id == 1073741829;
		}
		return true;
	}

	public static bool HasAllCmisBasicPermission(SPRoleDefinitionCollection collection)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		if (collection == null)
		{
			ULS.SendTraceTag(406739u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::HasAllCmisBasicPermission() - collection is null. Throwing.");
			throw new ArgumentNullException("collection");
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (SPRoleDefinition item in (SPBaseCollection)collection)
		{
			SPRoleDefinition val = item;
			flag |= val.Id == 1073741829;
			flag2 |= val.Id == 1073741826;
			flag3 |= val.Id == 1073741827;
		}
		return flag && flag2 && flag3;
	}

	public static object GetValueFromCmisExtension(ref cmisExtensionType extension, string key, string defaultValue)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (extension == null || extension.Any == null)
		{
			extension = new cmisExtensionType();
			XmlElement xmlElement = CreateXmlElement(key, defaultValue);
			extension.Any = new XmlElement[1] { xmlElement };
			return defaultValue;
		}
		XmlElement[] any = extension.Any;
		foreach (XmlElement xmlElement2 in any)
		{
			if (string.Equals(xmlElement2.Name, key, StringComparison.OrdinalIgnoreCase))
			{
				return xmlElement2.InnerText;
			}
		}
		XmlElement item = CreateXmlElement(key, defaultValue);
		List<XmlElement> list = new List<XmlElement>();
		list.AddRange(extension.Any);
		list.Add(item);
		extension.Any = list.ToArray();
		return defaultValue;
	}

	public static XmlElement CreateXmlElement(string key, string value)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(XmlElement));
		string s = string.Format(CultureInfo.InvariantCulture, "<{0}>{1}</{0}>", new object[2] { key, value });
		XmlElement xmlElement = null;
		using StringReader textReader = new StringReader(s);
		return xmlSerializer.Deserialize(textReader) as XmlElement;
	}

	public static void RemoveCmisPropertyItem(ref cmisPropertiesType properties, string name)
	{
		if (properties == null)
		{
			return;
		}
		List<cmisProperty> list = new List<cmisProperty>();
		cmisProperty[] items = properties.Items;
		foreach (cmisProperty val in items)
		{
			if (!string.Equals(val.localName, name, StringComparison.OrdinalIgnoreCase) && !string.Equals(val.displayName, name, StringComparison.OrdinalIgnoreCase) && !string.Equals(val.queryName, name, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(val);
			}
		}
		properties.Items = list.ToArray();
	}

	public static SPListItem GetSPListItem(string listItemURL, bool needWeb, out SPWeb web)
	{
		if (listItemURL == null)
		{
			ULS.SendTraceTag(373643u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetSPListItem() - listItemURL is null. Throwing.");
			throw new ArgumentNullException("listItemURL");
		}
		listItemURL = listItemURL.TrimEnd(' ', '/');
		string listURL = listItemURL.Substring(0, listItemURL.LastIndexOf('/'));
		SPList sPList = GetSPList(listURL, needWeb, out web);
		string itemID = listItemURL.Substring(listItemURL.LastIndexOf('/')).Trim(' ', '/');
		return CoreServiceBase.GetSPListItemBySPID(sPList, itemID);
	}

	public static SPList GetSPList(string listURL, bool needWeb, out SPWeb web)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPSite val = null;
		web = null;
		checked
		{
			try
			{
				val = new SPSite(listURL);
				Uri uri = new Uri(listURL);
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 1; i < uri.Segments.Length - 1; i++)
				{
					stringBuilder.Append(uri.Segments[i]);
				}
				string text = stringBuilder.ToString();
				web = val.OpenWeb(text);
				return web.GetList(uri.Segments[uri.Segments.Length - 1]);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(373644u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex.ToString());
				throw new ObjectNotFoundException(listURL);
			}
			finally
			{
				if (!needWeb && web != null)
				{
					web.Dispose();
				}
				if (val != null)
				{
					val.Dispose();
				}
			}
		}
	}

	public static cmisObjectInFolderContainerType[] WrapObjectInFolderToContainer(cmisObjectInFolderType[] objects)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (objects == null)
		{
			return null;
		}
		cmisObjectInFolderContainerType[] array = (cmisObjectInFolderContainerType[])(object)new cmisObjectInFolderContainerType[objects.Length];
		for (int i = 0; i < objects.Length; i = checked(i + 1))
		{
			array[i] = new cmisObjectInFolderContainerType();
			array[i].objectInFolder = objects[i];
		}
		return array;
	}

	public static bool IsRootFolderId(string objectId)
	{
		if (string.Equals("-1", objectId, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	internal static bool IsUserAnonymous()
	{
		return !Thread.CurrentPrincipal.Identity.IsAuthenticated;
	}

	public static byte[] ReadAllByteFromStream(Stream stream)
	{
		if (stream == null)
		{
			ULS.SendTraceTag(373645u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::ReadAllByteFromStream() - stream is null. Throwing.");
			throw new ArgumentNullException("stream");
		}
		byte[] array = new byte[stream.Length];
		for (int i = 0; i < array.Length; i = checked(i + stream.Read(array, i, array.Length - i)))
		{
		}
		return array;
	}

	public static cmisChangeEventType GetChangeEventInfo(SPWeb web, SPListItem item)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if (web == null)
		{
			ULS.SendTraceTag(373646u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetChangeEventInfo() - web is null. Throwing.");
			throw new ArgumentNullException("web");
		}
		if (item == null)
		{
			ULS.SendTraceTag(373647u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetChangeEventInf0() - item is null. Throwing.");
			throw new ArgumentNullException("item");
		}
		cmisChangeEventType result = null;
		SPRegionalSettings regionalSettings = web.RegionalSettings;
		SPTimeZone timeZone = regionalSettings.TimeZone;
		SPChangeQuery val = new SPChangeQuery(false, false);
		val.Item = true;
		val.Add = true;
		val.Update = true;
		val.Delete = true;
		val.SecurityPolicy = true;
		SPList parentList = item.ParentList;
		SPChangeCollection changes = parentList.GetChanges(val);
		checked
		{
			for (int num = ((SPBaseCollection)changes).Count - 1; num >= 0; num--)
			{
				SPChangeItem val2 = (SPChangeItem)changes[num];
				if (val2.UniqueId == item.UniqueId)
				{
					cmisChangeEventType val3 = new cmisChangeEventType();
					val3.changeTime = timeZone.UTCToLocalTime(((SPChange)val2).Time);
					val3.changeType = GetListItemChangeType(val2);
					result = val3;
					break;
				}
			}
			return result;
		}
	}

	private static enumTypeOfChanges GetListItemChangeType(SPChangeItem change)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		SPChangeType changeType = ((SPChange)change).ChangeType;
		return (enumTypeOfChanges)((changeType - 1) switch
		{
			0 => 0, 
			1 => 1, 
			2 => 2, 
			_ => 3, 
		});
	}

	public static void CheckObjectIdNotExist(cmisPropertiesType properties)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null || properties.Items == null)
		{
			return;
		}
		cmisProperty[] items = properties.Items;
		foreach (cmisProperty val in items)
		{
			if (string.Equals(val.queryName, "cmis:objectId", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(373649u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::CheckObjectIdNotExist() - ObjectId is not allowed. Throwing.");
				throw new InvalidArgumentException("properties", CMISResourcesHelper.GetResourceString("CmisObjectIdIsNotAllowed"));
			}
		}
	}

	public static void CheckRenditions(bool? includeRenditions)
	{
	}

	public static void CheckUnfileObject(enumUnfileObject? unfileObject)
	{
	}

	public static SPListItemVersion GetCurrentListItemVersion(SPListItem item)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		if (item == null)
		{
			ULS.SendTraceTag(373650u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetCurrentListItemVersion() - item is null. Throwing.");
			throw new ArgumentNullException("item");
		}
		SPListItemVersion result = null;
		foreach (SPListItemVersion item2 in (SPBaseCollection)item.Versions)
		{
			SPListItemVersion val = item2;
			if (val.IsCurrentVersion)
			{
				result = val;
				break;
			}
		}
		return result;
	}

	public static bool IsMajorVersion(string version)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (version == null)
		{
			ULS.SendTraceTag(373651u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::IsMajorVersion() - version is null. Throwing.");
			throw new ArgumentNullException("version");
		}
		string[] array = version.Split('.');
		if (array.Length != 2)
		{
			ULS.SendTraceTag(373652u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::IsMajorVersion() - version is invalid. '{0}'. Throwing.", (version != null) ? version : "NULL");
			throw new InvalidArgumentException("version", (string)null);
		}
		if (int.Parse(array[1], CultureInfo.CurrentCulture) == 0)
		{
			return true;
		}
		return false;
	}

	public static SPListItemVersion GetLatestMajorVersion(SPListItem item)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			ULS.SendTraceTag(373653u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetLatestMajorVersion() - item is null. Throwing.");
			throw new ArgumentNullException("item");
		}
		SPListItemVersion val = null;
		for (int i = 0; i < ((SPBaseCollection)item.Versions).Count; i = checked(i + 1))
		{
			SPListItemVersion val2 = item.Versions[i];
			if (IsMajorVersion(val2.VersionLabel))
			{
				val = val2;
				break;
			}
		}
		if (val == null)
		{
			ULS.SendTraceTag(373654u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetLatestMajorVersion() - result is null. Throwing.");
			throw new ObjectNotFoundException(CMISResourcesHelper.GetResourceString("CmisCannotFindMajorVersion"));
		}
		return val;
	}

	public static void CheckChangeToken(SPListItem item, string changeToken)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(changeToken))
		{
			if (!DateTime.TryParse(changeToken, out var result))
			{
				ULS.SendTraceTag(373655u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisChangeTokenIsNotDateTimeFormat"));
				ULS.SendTraceTag(373656u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::CheckChangeToken() - cannot parse change token. '{0}'. Throwing.", (changeToken != null) ? changeToken : "NULL");
				throw new InvalidArgumentException("changeToken", (string)null, (Exception)null);
			}
			object obj = ((SPItem)item)["Modified"];
			DateTime? dateTime = obj as DateTime?;
			if (!dateTime.HasValue)
			{
				ULS.SendTraceTag(373657u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisCannotCheckChangeToken"));
			}
			else if (result.CompareTo(dateTime) < 0)
			{
				ULS.SendTraceTag(373658u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisChangeTokenValueIsIllegal"));
				ULS.SendTraceTag(373659u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::CheckChangeToken() - change token value illegal. CT='{0}'. ItemModifiedTime='{1}'. Throwing.", XmlConvert.ToString(result, XmlDateTimeSerializationMode.RoundtripKind), (dateTime.HasValue && dateTime.HasValue) ? XmlConvert.ToString(dateTime.Value, XmlDateTimeSerializationMode.RoundtripKind) : "NULL");
				throw new UpdateConflictException();
			}
		}
	}

	public static SPField TryGetSPField(SPList list, string fieldName, bool throwException)
	{
		if (list == null)
		{
			ULS.SendTraceTag(1115204u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::TryGetSPField() - list is null. Throwing.");
			throw new ArgumentNullException("list");
		}
		return TryGetSPField(list.Fields, fieldName, throwException);
	}

	public static SPField TryGetSPField(SPListItem item, string fieldName, bool throwException)
	{
		if (item == null)
		{
			ULS.SendTraceTag(373660u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::TryGetSPField() - item is null. Throwing.");
			throw new ArgumentNullException("item");
		}
		return TryGetSPField(((SPItem)item).Fields, fieldName, throwException);
	}

	public static SPField TryGetSPField(SPFieldCollection fieldCollection, string fieldName, bool throwException)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		if (fieldName == null)
		{
			ULS.SendTraceTag(373661u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::TryGetSPField() - fieldName is null. Throwing.");
			throw new ArgumentNullException("fieldName");
		}
		SPField val = null;
		for (int i = 0; i < ((SPBaseCollection)fieldCollection).Count; i = checked(i + 1))
		{
			try
			{
				SPField val2 = fieldCollection[i];
				if (string.Equals(val2.InternalName, fieldName, StringComparison.OrdinalIgnoreCase) || string.Equals(val2.StaticName, fieldName, StringComparison.OrdinalIgnoreCase) || string.Equals(val2.Title, fieldName, StringComparison.OrdinalIgnoreCase))
				{
					val = val2;
					break;
				}
			}
			catch (TargetInvocationException ex)
			{
				ULS.SendTraceTag(373662u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.ThrowException='{1}'.", ex.ToString(), throwException.ToString());
				if (throwException)
				{
					throw new PermissionDeniedException();
				}
				ULS.SendTraceTag(373663u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, ex.GetType().ToString() + Environment.NewLine + ex.Message);
			}
		}
		if (val == null && throwException)
		{
			ULS.SendTraceTag(373664u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Cannot find SPField. Throwing.");
			throw new InvalidArgumentException("properties/" + fieldName, (string)null);
		}
		return val;
	}

	public static SPField GetSPField(SPListItem item, string fieldName)
	{
		return TryGetSPField(item, fieldName, throwException: true);
	}

	public static void CheckContentStream(string parameter, cmisContentStreamType content)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (content == null || (content.stream == null && content.rawStream == null))
		{
			ULS.SendTraceTag(373665u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Content stream is null. Throwing.");
			throw new InvalidArgumentException(parameter, CMISResourcesHelper.GetResourceString("CmisContentStreamIsNull"));
		}
	}

	public static void CheckPolicies(string[] applyPolicies)
	{
	}

	public static void CheckIncludePolicyIds(bool? includePolicyIds)
	{
	}

	public static void CheckIncludeRelationships(enumIncludeRelationships? includeRelationships)
	{
	}

	public static void CheckIncludeRendition(bool? includeRendition)
	{
	}

	public static void CheckRenditionFilter(string filter)
	{
	}

	public static void CheckSearchAllVersions(bool? searchAllVersions)
	{
	}

	public static bool TrySplitOrderBy(string orderBy, out bool orderBySpecified, out string orderByFieldName, out bool ascending)
	{
		orderBySpecified = true;
		orderByFieldName = null;
		ascending = true;
		if (string.IsNullOrEmpty(orderBy))
		{
			orderBySpecified = false;
			return true;
		}
		string[] array = orderBy.Trim().Split(',');
		if (array.Length >= 2)
		{
			return false;
		}
		orderByFieldName = array[0];
		array = orderBy.Trim().Split(' ');
		if (array.Length == 2)
		{
			orderByFieldName = array[0];
			if (string.Equals("asc", array[1], StringComparison.OrdinalIgnoreCase))
			{
				ascending = true;
			}
			else
			{
				if (!string.Equals("desc", array[1], StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				ascending = false;
			}
		}
		return true;
	}

	public static void CheckFilter(string filter, string orderBy, SPListItem item)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		bool orderBySpecified = false;
		string orderByFieldName = null;
		bool ascending = true;
		bool flag = true;
		if (!TrySplitOrderBy(orderBy, out orderBySpecified, out orderByFieldName, out ascending))
		{
			flag = false;
		}
		if (orderBySpecified && !CmisPropertyContainerOfVersion.IsExisting(item, orderByFieldName))
		{
			flag = false;
		}
		if (!flag)
		{
			ULS.SendTraceTag(373666u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Orderby is nvalid. Throwing.");
			throw new InvalidArgumentException("orderBy", CoreServiceBase.GetResourceString("OrderByParamIsNotValid") + orderBy);
		}
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(orderByFieldName))
		{
			list.Add(orderByFieldName);
		}
		if (!string.IsNullOrEmpty(filter) && filter != "*")
		{
			string[] collection = filter.Split(',');
			list.AddRange(collection);
		}
		foreach (string item2 in list)
		{
			if (!CmisPropertyContainerOfVersion.IsExisting(item, item2))
			{
				ULS.SendTraceTag(373667u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CoreServiceBase.GetResourceString("FilterNotValid") + item2);
				ULS.SendTraceTag(373696u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::CheckFilter() - Filter not valid. Non-existent property: '{0}'. Throwing.", (item2 != null) ? item2 : "NULL");
				throw new FilterNotValidException();
			}
		}
	}

	public static cmisObjectType WrapSPListItemIntoCMISObjectType(SPWeb web, SPListItemVersion itemVersion, bool itemVersionSpecified, SPFolder folder, bool folderSpecified, string filter, bool includeAllowableAction, bool includeACL)
	{
		cmisAllowableActionsType allowableActions;
		return WrapSPListItemIntoCMISObjectType(web, itemVersion, itemVersionSpecified, folder, folderSpecified, filter, includeAllowableAction, includeACL, out allowableActions);
	}

	public static cmisObjectType WrapSPListItemIntoCMISObjectType(SPWeb web, SPListItemVersion itemVersion, bool itemVersionSpecified, SPFolder folder, bool folderSpecified, string filter, bool includeAllowableAction, bool includeACL, out cmisAllowableActionsType allowableActions)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		allowableActions = null;
		cmisObjectType val = new cmisObjectType();
		SPListItem val2 = null;
		SPList val3 = null;
		if (itemVersionSpecified)
		{
			val2 = itemVersion.ListItem;
		}
		else if (folderSpecified && !IsRootFolder(folder))
		{
			val2 = folder.Item;
		}
		else if (folderSpecified && IsRootFolder(folder))
		{
			val3 = web.Lists[folder.ParentListId];
		}
		if (includeACL)
		{
			bool mapToCmisBasicPermissions = HasAllCmisBasicPermission(web.RoleDefinitions);
			val.acl = CoreACLService.GetAccessControlList(val3, val3 != null, val2, val2 != null, onlyBasicPermission: false, mapToCmisBasicPermissions).ACL;
		}
		if (itemVersionSpecified)
		{
			val.properties = new cmisPropertiesType();
			val.properties.Items = GetDocumentProperties(itemVersion, filter);
		}
		else if (folderSpecified)
		{
			val.properties = new cmisPropertiesType();
			val.properties.Items = GetFolderProperties(web, folder, filter);
		}
		if (includeAllowableAction)
		{
			allowableActions = GetAllowableActions(web, itemVersion, itemVersionSpecified, folder, folderSpecified);
			val.allowableActions = allowableActions;
		}
		val.relationship = null;
		if (val2 != null)
		{
			val.changeEventInfo = GetChangeEventInfo(web, val2);
		}
		return val;
	}

	public static cmisObjectInFolderType WrapSPListItemIntoCMISObjectInFolderType(SPWeb web, SPListItemVersion itemVersion, bool itemVersionSpecified, SPFolder folder, bool folderSpecified, string filter, bool includeAllowableAction, bool includeACL, bool includePathSegment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		cmisObjectInFolderType val = new cmisObjectInFolderType();
		val.@object = WrapSPListItemIntoCMISObjectType(web, itemVersion, itemVersionSpecified, folder, folderSpecified, filter, includeAllowableAction, includeACL);
		if (includePathSegment)
		{
			val.pathSegment = GetSPListItemPathSegment(itemVersion, itemVersionSpecified, folder, folderSpecified);
		}
		return val;
	}

	internal static string GetSPListItemPathSegment(SPListItemVersion version, bool versionSpecified, SPFolder folder, bool folderSpecified)
	{
		InnerLogicErrorException.Assert(versionSpecified || folderSpecified);
		string text = null;
		if (versionSpecified)
		{
			return version["FileLeafRef"].ToString();
		}
		if (IsRootFolder(folder))
		{
			return string.Empty;
		}
		return ((SPItem)folder.Item)["FileLeafRef"].ToString();
	}

	public static cmisObjectInFolderType WrapSPListRootFolderIntoCMISObjectInFolder(SPWeb web, SPList list, string filter, bool includeAllowableAction, bool includeACL)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		cmisObjectInFolderType val = new cmisObjectInFolderType();
		val.@object = WrapSPListRootFolderIntoCMISObject(web, list, filter, includeAllowableAction, includeACL);
		val.pathSegment = "/";
		return val;
	}

	public static cmisObjectType WrapSPListRootFolderIntoCMISObject(SPWeb web, SPList list, string filter, bool includeAllowableAction, bool includeACL)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		cmisObjectType val = new cmisObjectType();
		val.properties = new cmisPropertiesType();
		val.properties.Items = GetRootFolderProperties(list, filter);
		if (includeAllowableAction)
		{
			val.allowableActions = GetAllowableActionsForRootFolder(list);
		}
		if (includeACL)
		{
			bool mapToCmisBasicPermissions = HasAllCmisBasicPermission(web.RoleDefinitions);
			cmisACLType accessControlList = CoreACLService.GetAccessControlList(list, listSpecified: true, null, listItemSpecified: false, onlyBasicPermission: false, mapToCmisBasicPermissions);
			val.acl = accessControlList.ACL;
			val.exactACL = accessControlList.exact;
			val.exactACLSpecified = accessControlList.exactSpecified;
		}
		val.relationship = null;
		val.changeEventInfo = null;
		return val;
	}

	public static cmisAllowableActionsType GetAllowableActions(SPWeb web, SPListItemVersion itemVersion, bool itemVersionSpecified, SPFolder folder, bool foldeSpecified)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Invalid comparison between Unknown and I4
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Invalid comparison between Unknown and I4
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		if (web == null)
		{
			ULS.SendTraceTag(373697u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetAllowableActionsForRootFolder() - web is null. Throwing.");
			throw new ArgumentNullException("web");
		}
		if (itemVersionSpecified && itemVersion == null)
		{
			ULS.SendTraceTag(373698u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetAllowableActionsForRootFolder() -  item version is null. Throwing.");
			throw new ArgumentNullException("itemVersion");
		}
		if (foldeSpecified && folder == null)
		{
			ULS.SendTraceTag(373699u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetAllowableActionsForRootFolder() - folder is null. Throwing.");
			throw new ArgumentNullException("folder");
		}
		if (foldeSpecified && IsRootFolder(folder))
		{
			SPList list = web.Lists[folder.ParentListId];
			return GetAllowableActionsForRootFolder(list);
		}
		InnerLogicErrorException.Assert(itemVersionSpecified || foldeSpecified);
		InnerLogicErrorException.Assert(!itemVersionSpecified || !foldeSpecified);
		SPListItem val = null;
		bool flag = false;
		if (foldeSpecified)
		{
			val = folder.Item;
		}
		else
		{
			val = itemVersion.ListItem;
			if (!itemVersion.IsCurrentVersion)
			{
				flag = true;
			}
		}
		cmisAllowableActionsType val2 = new cmisAllowableActionsType();
		SPUser currentUser = web.CurrentUser;
		bool flag2 = (int)val.FileSystemObjectType == 0 && val.File != null;
		bool flag3 = (int)val.FileSystemObjectType == 1 && val.Folder != null;
		val2.canGetFolderTree = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)1, (SPSecurableObject)(object)val);
		val2.canGetFolderTreeSpecified = true;
		val2.canDeleteObject = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)14, (SPSecurableObject)(object)val);
		val2.canDeleteObjectSpecified = true;
		val2.canUpdateProperties = !flag && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)10, (SPSecurableObject)(object)val);
		val2.canUpdatePropertiesSpecified = true;
		val2.canGetProperties = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)8, (SPSecurableObject)(object)val);
		val2.canGetPropertiesSpecified = true;
		val2.canGetObjectRelationships = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)26, (SPSecurableObject)(object)val);
		val2.canGetObjectRelationshipsSpecified = true;
		val2.canGetFolderParent = flag3 && !IsRootFolder(val.Folder) && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)3, (SPSecurableObject)(object)val);
		val2.canGetFolderParentSpecified = true;
		val2.canGetObjectParents = ((int)val.FileSystemObjectType == 1 && val2.canGetFolderParent) || ((int)val.FileSystemObjectType == 0 && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)2, (SPSecurableObject)(object)val));
		val2.canGetObjectParentsSpecified = true;
		val2.canGetDescendants = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)0, (SPSecurableObject)(object)val);
		val2.canGetDescendantsSpecified = true;
		val2.canMoveObject = !flag && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)11, (SPSecurableObject)(object)val);
		val2.canMoveObjectSpecified = true;
		val2.canDeleteContentStream = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)17, (SPSecurableObject)(object)val);
		val2.canDeleteContentStreamSpecified = true;
		val2.canCheckOut = !flag && flag2 && val.File.CheckedOutByUser == null && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)22, (SPSecurableObject)(object)val);
		val2.canCheckOutSpecified = true;
		bool flag4 = !flag && flag2 && val.File.CheckedOutByUser != null && string.Equals(((SPPrincipal)val.File.CheckedOutByUser).LoginName, ((SPPrincipal)currentUser).LoginName, StringComparison.OrdinalIgnoreCase);
		val2.canCancelCheckOut = flag4 && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)23, (SPSecurableObject)(object)val);
		val2.canCancelCheckOutSpecified = true;
		val2.canCheckIn = flag4 && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)24, (SPSecurableObject)(object)val);
		val2.canCheckInSpecified = true;
		val2.canSetContentStream = !flag && flag2 && (val.File.CheckedOutByUser == null || string.Equals(((SPPrincipal)val.File.CheckedOutByUser).LoginName, ((SPPrincipal)currentUser).LoginName, StringComparison.OrdinalIgnoreCase)) && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)16, (SPSecurableObject)(object)val);
		val2.canSetContentStreamSpecified = true;
		val2.canGetAllVersions = flag2 && val.ParentList.EnableVersioning && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)25, (SPSecurableObject)(object)val);
		val2.canGetAllVersionsSpecified = true;
		val2.canAddObjectToFolder = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)18, (SPSecurableObject)(object)val);
		val2.canAddObjectToFolderSpecified = true;
		val2.canRemoveObjectFromFolder = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)20, (SPSecurableObject)(object)val);
		val2.canRemoveObjectFromFolderSpecified = true;
		val2.canGetContentStream = flag2 && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)9, (SPSecurableObject)(object)val);
		val2.canGetContentStreamSpecified = true;
		val2.canApplyPolicy = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)27, (SPSecurableObject)(object)val);
		val2.canApplyPolicySpecified = true;
		val2.canGetAppliedPolicies = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)31, (SPSecurableObject)(object)val);
		val2.canGetAppliedPoliciesSpecified = true;
		val2.canRemovePolicy = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)29, (SPSecurableObject)(object)val);
		val2.canRemovePolicySpecified = true;
		val2.canGetChildren = flag3 && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)1, (SPSecurableObject)(object)val);
		val2.canGetChildrenSpecified = true;
		val2.canCreateDocument = flag3 && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)4, (SPSecurableObject)(object)val);
		val2.canCreateDocumentSpecified = true;
		val2.canCreateFolder = flag3 && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)5, (SPSecurableObject)(object)val);
		val2.canCreateFolderSpecified = true;
		val2.canCreateRelationship = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)6, (SPSecurableObject)(object)val);
		val2.canCreateRelationshipSpecified = true;
		val2.canDeleteTree = flag3 && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)15, (SPSecurableObject)(object)val);
		val2.canDeleteTreeSpecified = true;
		val2.canGetACL = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)32, (SPSecurableObject)(object)val);
		val2.canGetACLSpecified = true;
		val2.canGetRenditions = false;
		val2.canGetRenditionsSpecified = true;
		val2.canApplyACL = !flag && PermissionsMap.IsActionAllowed((enumAllowableActionsKey)33, (SPSecurableObject)(object)val);
		val2.canApplyACLSpecified = true;
		return val2;
	}

	private static cmisAllowableActionsType GetAllowableActionsForRootFolder(SPList list)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		cmisAllowableActionsType val = new cmisAllowableActionsType();
		val.canGetFolderTree = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)1, (SPSecurableObject)(object)list);
		val.canGetFolderTreeSpecified = true;
		val.canDeleteObject = false;
		val.canDeleteObjectSpecified = true;
		val.canUpdateProperties = false;
		val.canUpdatePropertiesSpecified = true;
		val.canGetProperties = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)8, (SPSecurableObject)(object)list);
		val.canGetPropertiesSpecified = true;
		val.canGetObjectRelationships = false;
		val.canGetObjectRelationshipsSpecified = true;
		val.canGetObjectParents = false;
		val.canGetObjectParentsSpecified = true;
		val.canGetFolderParent = false;
		val.canGetFolderParentSpecified = true;
		val.canGetDescendants = false;
		val.canGetDescendantsSpecified = true;
		val.canMoveObject = false;
		val.canMoveObjectSpecified = true;
		val.canDeleteObject = false;
		val.canDeleteObjectSpecified = true;
		val.canDeleteContentStream = false;
		val.canDeleteContentStreamSpecified = true;
		val.canCheckOut = false;
		val.canCheckOutSpecified = true;
		val.canCancelCheckOut = false;
		val.canCancelCheckOutSpecified = true;
		val.canCheckIn = false;
		val.canCheckInSpecified = true;
		val.canSetContentStream = false;
		val.canSetContentStreamSpecified = true;
		val.canGetAllVersions = false;
		val.canGetAllVersionsSpecified = true;
		val.canAddObjectToFolder = false;
		val.canAddObjectToFolderSpecified = true;
		val.canRemoveObjectFromFolder = false;
		val.canRemoveObjectFromFolderSpecified = true;
		val.canGetContentStream = false;
		val.canGetContentStreamSpecified = true;
		val.canApplyPolicy = false;
		val.canApplyPolicySpecified = true;
		val.canGetAppliedPolicies = false;
		val.canGetAppliedPoliciesSpecified = true;
		val.canRemovePolicy = false;
		val.canRemovePolicySpecified = true;
		val.canGetChildren = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)1, (SPSecurableObject)(object)list);
		val.canGetChildrenSpecified = true;
		val.canCreateDocument = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)4, (SPSecurableObject)(object)list);
		val.canCreateDocumentSpecified = true;
		val.canCreateFolder = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)5, (SPSecurableObject)(object)list);
		val.canCreateFolderSpecified = true;
		val.canCreateRelationship = false;
		val.canCreateRelationshipSpecified = true;
		val.canDeleteTree = false;
		val.canDeleteTreeSpecified = true;
		val.canGetACLSpecified = true;
		val.canGetACL = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)32, (SPSecurableObject)(object)list);
		val.canGetRenditionsSpecified = true;
		val.canGetRenditions = false;
		val.canApplyACLSpecified = true;
		val.canApplyACL = PermissionsMap.IsActionAllowed((enumAllowableActionsKey)33, (SPSecurableObject)(object)list);
		return val;
	}

	private static cmisProperty[] RemoveEmptyItems(cmisProperty[] items)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		if (items == null)
		{
			return null;
		}
		List<cmisProperty> list = new List<cmisProperty>();
		foreach (cmisProperty val in items)
		{
			if (val is cmisPropertyUri)
			{
				cmisPropertyUri val2 = (cmisPropertyUri)val;
				if (val2.value != null && val2.value.Length == 1 && string.IsNullOrEmpty(val2.value[0]))
				{
					val2.value = null;
				}
			}
			else if (val is cmisPropertyString)
			{
				cmisPropertyString val3 = (cmisPropertyString)val;
				if (val3.value != null && val3.value.Length == 1 && string.IsNullOrEmpty(val3.value[0]))
				{
					val3.value = null;
				}
			}
			else if (val is cmisPropertyHtml)
			{
				cmisPropertyHtml val4 = (cmisPropertyHtml)val;
				if (val4.value != null && val4.value.Length == 1 && string.IsNullOrEmpty(val4.value[0]))
				{
					val4.value = null;
				}
			}
			else if (val is cmisPropertyId)
			{
				cmisPropertyId val5 = (cmisPropertyId)val;
				if (val5.value != null && val5.value.Length == 1 && string.IsNullOrEmpty(val5.value[0]))
				{
					val5.value = null;
				}
			}
			list.Add(val);
		}
		return list.ToArray();
	}

	public static cmisProperty[] GetDocumentProperties(SPListItemVersion version, string filter)
	{
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Expected O, but got Unknown
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Expected O, but got Unknown
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Invalid comparison between Unknown and I4
		List<cmisProperty> list = new List<cmisProperty>();
		CmisPropertyContainerOfVersion cmisPropertyContainerOfVersion = new CmisPropertyContainerOfVersion(version);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> filterHashSet = GetFilterHashSet(filter);
		if (IsContainedInFilter(enumPropertiesDocument.name.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesDocument.name.ToString()));
			hashSet.Add(enumPropertiesDocument.name.ToString());
			hashSet.Add("FileLeafRef");
			hashSet.Add("Name");
		}
		if (IsContainedInFilter(enumPropertiesDocument.objectId.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyId(enumPropertiesDocument.objectId.ToString()));
			hashSet.Add(enumPropertiesDocument.objectId.ToString());
			hashSet.Add("ID");
		}
		if (IsContainedInFilter(enumPropertiesDocument.baseTypeId.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyId(enumPropertiesDocument.baseTypeId.ToString()));
			hashSet.Add(enumPropertiesDocument.baseTypeId.ToString());
		}
		if (IsContainedInFilter(enumPropertiesDocument.objectTypeId.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyId(enumPropertiesDocument.objectTypeId.ToString()));
			hashSet.Add(enumPropertiesDocument.objectTypeId.ToString());
			hashSet.Add("ContentTypeId");
		}
		if (IsContainedInFilter(enumPropertiesDocument.createdBy.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesDocument.createdBy.ToString(), IsUserAnonymous()));
			hashSet.Add(enumPropertiesDocument.createdBy.ToString());
			hashSet.Add("Author");
			hashSet.Add("Created_x0020_By");
		}
		if (IsContainedInFilter(enumPropertiesDocument.creationDate.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyDateTime(enumPropertiesDocument.creationDate.ToString()));
			hashSet.Add(enumPropertiesDocument.creationDate.ToString());
			hashSet.Add("Created");
		}
		if (IsContainedInFilter(enumPropertiesDocument.lastModifiedBy.ToString(), filterHashSet))
		{
			try
			{
				list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesDocument.lastModifiedBy.ToString(), IsUserAnonymous()));
				hashSet.Add(enumPropertiesDocument.lastModifiedBy.ToString());
				hashSet.Add("Editor");
				hashSet.Add("Modified_x0020_By");
			}
			catch (UnauthorizedAccessException ex)
			{
				ULS.SendTraceTag(373700u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex.ToString());
				ULS.SendTraceTag(373701u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisCannotGetLastModifiedBy"));
			}
		}
		if (IsContainedInFilter(enumPropertiesDocument.lastModificationDate.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyDateTime(enumPropertiesDocument.lastModificationDate.ToString()));
			hashSet.Add(enumPropertiesDocument.lastModificationDate.ToString());
			hashSet.Add("Modified");
		}
		if (IsContainedInFilter(enumPropertiesDocument.changeToken.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesDocument.changeToken.ToString()));
			hashSet.Add(enumPropertiesDocument.changeToken.ToString());
			hashSet.Add("Modified");
		}
		if (IsContainedInFilter(enumPropertiesDocument.isImmutable.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyBool(enumPropertiesDocument.isImmutable.ToString()));
			hashSet.Add(enumPropertiesDocument.isImmutable.ToString());
		}
		if (IsContainedInFilter(enumPropertiesDocument.isLatestVersion.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyBool(enumPropertiesDocument.isLatestVersion.ToString()));
			hashSet.Add(enumPropertiesDocument.isLatestVersion.ToString());
		}
		if (IsContainedInFilter(enumPropertiesDocument.isMajorVersion.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyBool(enumPropertiesDocument.isMajorVersion.ToString()));
			hashSet.Add(enumPropertiesDocument.isMajorVersion.ToString());
		}
		if (IsContainedInFilter(enumPropertiesDocument.isLatestMajorVersion.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyBool(enumPropertiesDocument.isLatestMajorVersion.ToString()));
			hashSet.Add(enumPropertiesDocument.isLatestMajorVersion.ToString());
		}
		if (IsContainedInFilter(enumPropertiesDocument.versionLabel.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesDocument.versionLabel.ToString()));
			hashSet.Add(enumPropertiesDocument.versionLabel.ToString());
		}
		if (IsContainedInFilter(enumPropertiesDocument.versionSeriesId.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyId(enumPropertiesDocument.versionSeriesId.ToString()));
			hashSet.Add(enumPropertiesDocument.versionSeriesId.ToString());
		}
		if (IsContainedInFilter(enumPropertiesDocument.isVersionSeriesCheckedOut.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyBool(enumPropertiesDocument.isVersionSeriesCheckedOut.ToString()));
			hashSet.Add(enumPropertiesDocument.isVersionSeriesCheckedOut.ToString());
		}
		if (IsContainedInFilter(enumPropertiesDocument.versionSeriesCheckedOutBy.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesDocument.versionSeriesCheckedOutBy.ToString(), IsUserAnonymous()));
			hashSet.Add(enumPropertiesDocument.versionSeriesCheckedOutBy.ToString());
			hashSet.Add("Checked Out To");
		}
		if (IsContainedInFilter(enumPropertiesDocument.versionSeriesCheckedOutId.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyId(enumPropertiesDocument.versionSeriesCheckedOutId.ToString()));
			hashSet.Add(enumPropertiesDocument.versionSeriesCheckedOutId.ToString());
			hashSet.Add("CheckedOutUserId");
		}
		if (IsContainedInFilter(enumPropertiesDocument.checkinComment.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesDocument.checkinComment.ToString()));
			hashSet.Add(enumPropertiesDocument.checkinComment.ToString());
			hashSet.Add("_CheckinComment");
		}
		if (IsContainedInFilter(enumPropertiesDocument.contentStreamLength.ToString(), filterHashSet))
		{
			cmisPropertyInteger cmisPropertyInteger = cmisPropertyContainerOfVersion.GetCmisPropertyInteger(enumPropertiesDocument.contentStreamLength.ToString());
			if (version.FileVersion != null)
			{
				cmisPropertyInteger.value = new string[1] { version.FileVersion.Length.ToString(CultureInfo.CurrentCulture) };
			}
			list.Add((cmisProperty)(object)cmisPropertyInteger);
			hashSet.Add(enumPropertiesDocument.contentStreamLength.ToString());
			hashSet.Add("File Size");
		}
		if (IsContainedInFilter(enumPropertiesDocument.contentStreamMimeType.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesDocument.contentStreamMimeType.ToString()));
			hashSet.Add(enumPropertiesDocument.contentStreamMimeType.ToString());
		}
		if (IsContainedInFilter(enumPropertiesDocument.contentStreamFileName.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesDocument.contentStreamFileName.ToString()));
			hashSet.Add(enumPropertiesDocument.contentStreamFileName.ToString());
		}
		if (IsContainedInFilter(enumPropertiesDocument.contentStreamId.ToString(), filterHashSet))
		{
			list.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyId(enumPropertiesDocument.contentStreamId.ToString()));
			hashSet.Add(enumPropertiesDocument.contentStreamId.ToString());
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (SPField item in (SPBaseCollection)version.ListItem.ContentType.Fields)
		{
			SPField val = item;
			if (!val.Hidden)
			{
				hashSet2.Add(val.StaticName);
			}
		}
		foreach (SPField item2 in (SPBaseCollection)version.ListItem.ContentType.Fields)
		{
			SPField val2 = item2;
			if (!val2.Hidden && !hashSet.Contains(val2.Title) && !hashSet.Contains(val2.StaticName) && (!IsUserAnonymous() || (int)val2.Type != 20) && IsContainedInFilter(val2.StaticName, filterHashSet) && IsContainedInFilter(val2.StaticName, hashSet2) && val2.StaticName != "ContentType")
			{
				list.Add(cmisPropertyContainerOfVersion.GetCmisProperty(val2));
			}
		}
		return RemoveEmptyItems(list.ToArray());
	}

	public static bool IsContainedInFilter(string fieldName, string filter)
	{
		if (string.IsNullOrEmpty(filter))
		{
			return true;
		}
		HashSet<string> hashSet = new HashSet<string>();
		string[] array = filter.Split(',');
		string[] array2 = array;
		foreach (string item in array2)
		{
			hashSet.Add(item);
		}
		return IsContainedInFilter(fieldName, hashSet);
	}

	public static bool IsContainedInFilter(string fieldName, HashSet<string> filter)
	{
		if (filter == null || filter.Count == 0)
		{
			return true;
		}
		if (filter.Count == 1 && filter.ElementAt(0) == "*")
		{
			return true;
		}
		foreach (string item in filter)
		{
			if (string.Equals(item, fieldName, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static HashSet<string> GetFilterHashSet(string filter)
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (!string.IsNullOrEmpty(filter))
		{
			string[] array = filter.Split(',');
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!hashSet.Contains(text) && !string.IsNullOrEmpty(text))
				{
					hashSet.Add(text);
				}
			}
		}
		return hashSet;
	}

	public static cmisProperty[] GetRootFolderProperties(SPList list, string filter)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected O, but got Unknown
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Expected O, but got Unknown
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Expected O, but got Unknown
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Expected O, but got Unknown
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Expected O, but got Unknown
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Expected O, but got Unknown
		List<cmisProperty> list2 = new List<cmisProperty>();
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> filterHashSet = GetFilterHashSet(filter);
		if (IsContainedInFilter(enumPropertiesFolder.name.ToString(), filterHashSet))
		{
			cmisPropertyString val = new cmisPropertyString();
			((cmisProperty)val).localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, enumPropertiesFolder.name.ToString());
			((cmisProperty)val).displayName = enumPropertiesFolder.name.ToString();
			((cmisProperty)val).queryName = enumPropertiesFolder.name.ToString();
			val.value = new string[1] { list.Title };
			cmisPropertyString val2 = val;
			((cmisProperty)val2).propertyDefinitionId = ((cmisProperty)val2).queryName;
			list2.Add((cmisProperty)(object)val2);
			hashSet.Add(enumPropertiesFolder.name.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.objectId.ToString(), filterHashSet))
		{
			cmisPropertyId val3 = new cmisPropertyId();
			((cmisProperty)val3).localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, enumPropertiesFolder.objectId.ToString());
			((cmisProperty)val3).queryName = enumPropertiesFolder.objectId.ToString();
			((cmisProperty)val3).displayName = enumPropertiesFolder.objectId.ToString();
			val3.value = new string[1] { "-1" };
			cmisPropertyId val4 = val3;
			((cmisProperty)val4).propertyDefinitionId = ((cmisProperty)val4).queryName;
			list2.Add((cmisProperty)(object)val4);
			hashSet.Add(enumPropertiesFolder.objectId.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.baseTypeId.ToString(), filterHashSet))
		{
			cmisPropertyId val5 = new cmisPropertyId();
			((cmisProperty)val5).localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, enumPropertiesFolder.baseTypeId.ToString());
			((cmisProperty)val5).queryName = enumPropertiesFolder.baseTypeId.ToString();
			((cmisProperty)val5).displayName = enumPropertiesFolder.baseTypeId.ToString();
			val5.value = new string[1] { "cmis:folder" };
			cmisPropertyId val6 = val5;
			((cmisProperty)val6).propertyDefinitionId = ((cmisProperty)val6).queryName;
			list2.Add((cmisProperty)(object)val6);
			hashSet.Add(enumPropertiesFolder.baseTypeId.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.path.ToString(), filterHashSet))
		{
			cmisPropertyString val7 = new cmisPropertyString();
			((cmisProperty)val7).localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, enumPropertiesFolder.path.ToString());
			((cmisProperty)val7).queryName = enumPropertiesFolder.path.ToString();
			((cmisProperty)val7).displayName = enumPropertiesFolder.path.ToString();
			val7.value = new string[1] { "/" };
			cmisPropertyString val8 = val7;
			((cmisProperty)val8).propertyDefinitionId = ((cmisProperty)val8).queryName;
			list2.Add((cmisProperty)(object)val8);
			hashSet.Add(enumPropertiesFolder.path.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.objectTypeId.ToString(), filterHashSet))
		{
			cmisPropertyId val9 = new cmisPropertyId();
			((cmisProperty)val9).localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, enumPropertiesFolder.objectTypeId.ToString());
			((cmisProperty)val9).queryName = enumPropertiesFolder.objectTypeId.ToString();
			((cmisProperty)val9).displayName = enumPropertiesFolder.objectTypeId.ToString();
			val9.value = new string[1] { "cmis:folder" };
			cmisPropertyId val10 = val9;
			((cmisProperty)val10).propertyDefinitionId = ((cmisProperty)val10).queryName;
			list2.Add((cmisProperty)(object)val10);
			hashSet.Add(enumPropertiesFolder.objectTypeId.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.createdBy.ToString(), filterHashSet))
		{
			cmisPropertyString createdBy = FeedHelperForRootFolder.GetCreatedBy(list, IsUserAnonymous());
			list2.Add((cmisProperty)(object)createdBy);
			hashSet.Add(enumPropertiesFolder.createdBy.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.creationDate.ToString(), filterHashSet))
		{
			cmisPropertyDateTime createdDate = FeedHelperForRootFolder.GetCreatedDate(list);
			list2.Add((cmisProperty)(object)createdDate);
			hashSet.Add(enumPropertiesFolder.creationDate.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.lastModifiedBy.ToString(), filterHashSet))
		{
			cmisPropertyString val11 = new cmisPropertyString();
			((cmisProperty)val11).localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, enumPropertiesFolder.lastModifiedBy.ToString());
			((cmisProperty)val11).queryName = enumPropertiesFolder.lastModifiedBy.ToString();
			((cmisProperty)val11).displayName = enumPropertiesFolder.lastModifiedBy.ToString();
			val11.value = (IsUserAnonymous() ? new string[0] : new string[1] { ((SPPrincipal)list.Author).Name });
			cmisPropertyString val12 = val11;
			((cmisProperty)val12).propertyDefinitionId = ((cmisProperty)val12).queryName;
			list2.Add((cmisProperty)(object)val12);
			hashSet.Add(enumPropertiesFolder.lastModifiedBy.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.lastModificationDate.ToString(), filterHashSet))
		{
			cmisPropertyDateTime lastModificationDate = FeedHelperForRootFolder.GetLastModificationDate(list);
			list2.Add((cmisProperty)(object)lastModificationDate);
			hashSet.Add(enumPropertiesFolder.lastModificationDate.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.changeToken.ToString(), filterHashSet))
		{
			cmisPropertyString val13 = new cmisPropertyString();
			((cmisProperty)val13).localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, enumPropertiesFolder.changeToken.ToString());
			((cmisProperty)val13).queryName = enumPropertiesFolder.changeToken.ToString();
			((cmisProperty)val13).displayName = enumPropertiesFolder.changeToken.ToString();
			cmisPropertyString val14 = val13;
			string text = list.RootFolder.Properties["vti_timelastmodified"].ToString();
			val14.value = new string[1] { text };
			((cmisProperty)val14).propertyDefinitionId = ((cmisProperty)val14).queryName;
			list2.Add((cmisProperty)(object)val14);
			hashSet.Add(enumPropertiesFolder.changeToken.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.parentId.ToString(), filterHashSet))
		{
			cmisPropertyId val15 = new cmisPropertyId();
			((cmisProperty)val15).localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, enumPropertiesFolder.parentId.ToString());
			((cmisProperty)val15).queryName = enumPropertiesFolder.parentId.ToString();
			((cmisProperty)val15).displayName = enumPropertiesFolder.parentId.ToString();
			val15.value = new string[1] { "" };
			cmisPropertyId val16 = val15;
			((cmisProperty)val16).propertyDefinitionId = ((cmisProperty)val16).queryName;
			list2.Add((cmisProperty)(object)val16);
			hashSet.Add(enumPropertiesFolder.parentId.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.allowedChildObjectTypeIds.ToString(), filterHashSet))
		{
			List<string> list3 = new List<string>();
			foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
			{
				SPContentType val17 = item;
				list3.Add(((object)val17.Id/*cast due to .constrained prefix*/).ToString());
			}
			cmisPropertyId val18 = new cmisPropertyId();
			((cmisProperty)val18).localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, enumPropertiesFolder.allowedChildObjectTypeIds.ToString());
			((cmisProperty)val18).queryName = enumPropertiesFolder.allowedChildObjectTypeIds.ToString();
			((cmisProperty)val18).displayName = enumPropertiesFolder.allowedChildObjectTypeIds.ToString();
			val18.value = list3.ToArray();
			cmisPropertyId val19 = val18;
			((cmisProperty)val19).propertyDefinitionId = ((cmisProperty)val19).queryName;
			list2.Add((cmisProperty)(object)val19);
			hashSet.Add(enumPropertiesFolder.allowedChildObjectTypeIds.ToString().ToUpperInvariant());
		}
		return RemoveEmptyItems(list2.ToArray());
	}

	public static cmisProperty[] GetFolderProperties(SPWeb web, SPFolder folder, string filter)
	{
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Expected O, but got Unknown
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Expected O, but got Unknown
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Invalid comparison between Unknown and I4
		if (IsRootFolder(folder))
		{
			SPList list = web.Lists[folder.ParentListId];
			return GetRootFolderProperties(list, filter);
		}
		List<cmisProperty> list2 = new List<cmisProperty>();
		CmisPropertyContainerOfVersion cmisPropertyContainerOfVersion = new CmisPropertyContainerOfVersion(folder.Item.Versions[0]);
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> filterHashSet = GetFilterHashSet(filter);
		if (IsContainedInFilter(enumPropertiesFolder.name.ToString(), filterHashSet))
		{
			list2.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesFolder.name.ToString()));
			hashSet.Add(enumPropertiesFolder.name.ToString().ToUpperInvariant());
			hashSet.Add("FileLeafRef".ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.objectId.ToString(), filterHashSet))
		{
			list2.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyId(enumPropertiesFolder.objectId.ToString()));
			hashSet.Add(enumPropertiesFolder.objectId.ToString().ToUpperInvariant());
			hashSet.Add("ID".ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.baseTypeId.ToString(), filterHashSet))
		{
			list2.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyId(enumPropertiesFolder.baseTypeId.ToString()));
			hashSet.Add(enumPropertiesFolder.baseTypeId.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.path.ToString(), filterHashSet))
		{
			list2.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesFolder.path.ToString()));
			hashSet.Add(enumPropertiesFolder.path.ToString().ToUpperInvariant());
			hashSet.Add("ServerUrl".ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.objectTypeId.ToString(), filterHashSet))
		{
			list2.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyId(enumPropertiesFolder.objectTypeId.ToString()));
			hashSet.Add(enumPropertiesFolder.objectTypeId.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.createdBy.ToString(), filterHashSet))
		{
			list2.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesFolder.createdBy.ToString(), IsUserAnonymous()));
			hashSet.Add(enumPropertiesFolder.createdBy.ToString().ToUpperInvariant());
			hashSet.Add("Author".ToUpperInvariant());
			hashSet.Add("Created_x0020_By".ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.creationDate.ToString(), filterHashSet))
		{
			list2.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyDateTime(enumPropertiesFolder.creationDate.ToString()));
			hashSet.Add(enumPropertiesFolder.creationDate.ToString().ToUpperInvariant());
			hashSet.Add("Created".ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.lastModifiedBy.ToString(), filterHashSet))
		{
			list2.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesFolder.lastModifiedBy.ToString(), IsUserAnonymous()));
			hashSet.Add(enumPropertiesFolder.lastModifiedBy.ToString().ToUpperInvariant());
			hashSet.Add("Editor".ToUpperInvariant());
			hashSet.Add("Modified_x0020_By".ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.lastModificationDate.ToString(), filterHashSet))
		{
			list2.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyDateTime(enumPropertiesFolder.lastModificationDate.ToString()));
			hashSet.Add(enumPropertiesFolder.lastModificationDate.ToString().ToUpperInvariant());
			hashSet.Add("Modified".ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.changeToken.ToString(), filterHashSet))
		{
			list2.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyString(enumPropertiesFolder.changeToken.ToString()));
			hashSet.Add(enumPropertiesFolder.changeToken.ToString().ToUpperInvariant());
			hashSet.Add("Modified".ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.parentId.ToString(), filterHashSet))
		{
			list2.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyId(enumPropertiesFolder.parentId.ToString()));
			hashSet.Add(enumPropertiesFolder.parentId.ToString().ToUpperInvariant());
		}
		if (IsContainedInFilter(enumPropertiesFolder.allowedChildObjectTypeIds.ToString(), filterHashSet))
		{
			list2.Add((cmisProperty)(object)cmisPropertyContainerOfVersion.GetCmisPropertyId(enumPropertiesFolder.allowedChildObjectTypeIds.ToString()));
			hashSet.Add(enumPropertiesFolder.allowedChildObjectTypeIds.ToString().ToUpperInvariant());
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (SPField item in (SPBaseCollection)folder.Item.ContentType.Fields)
		{
			SPField val = item;
			if (!val.Hidden)
			{
				hashSet2.Add(val.StaticName);
			}
		}
		foreach (SPField item2 in (SPBaseCollection)folder.Item.ContentType.Fields)
		{
			SPField val2 = item2;
			if (!val2.Hidden && !hashSet.Contains(val2.Title.ToUpperInvariant()) && !hashSet.Contains(val2.StaticName.ToUpperInvariant()) && (!IsUserAnonymous() || (int)val2.Type != 20) && IsContainedInFilter(val2.StaticName, filterHashSet) && IsContainedInFilter(val2.StaticName, hashSet2) && val2.StaticName != "ContentType")
			{
				list2.Add(cmisPropertyContainerOfVersion.GetCmisProperty(val2));
			}
		}
		return RemoveEmptyItems(list2.ToArray());
	}

	public static cmisProperty GetCmisPropertyItemByLocalName(SPList list, cmisProperty[] collection, string localName)
	{
		if (collection == null)
		{
			return null;
		}
		foreach (cmisProperty val in collection)
		{
			if (string.IsNullOrEmpty(val.localName))
			{
				string text = val.queryName;
				if (string.IsNullOrEmpty(text))
				{
					text = val.propertyDefinitionId;
				}
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				val.localName = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(list, text);
			}
			if (string.Equals(val.localName, localName, StringComparison.OrdinalIgnoreCase))
			{
				return val;
			}
		}
		return null;
	}

	public static string GetMimeTypeFromExtension(string fileName)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		if (HttpContext.Current == null || HttpContext.Current.Server == null)
		{
			return string.Empty;
		}
		if (mimeMap == null)
		{
			mimeMap = new Dictionary<string, string>();
			string machineName = HttpContext.Current.Server.MachineName;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				ServerManager val = ServerManager.OpenRemote(machineName);
				try
				{
					Configuration applicationHostConfiguration = val.GetApplicationHostConfiguration();
					ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/staticContent");
					ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
					foreach (ConfigurationElement item in (ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection)
					{
						string text = (string)item.GetAttribute("fileExtension").Value;
						string value = (string)item.GetAttribute("mimeType").Value;
						mimeMap[text.ToUpperInvariant()] = value;
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
		}
		FileInfo fileInfo = new FileInfo(fileName);
		string key = fileInfo.Extension.ToUpperInvariant();
		if (mimeMap.ContainsKey(key))
		{
			return mimeMap[key];
		}
		return string.Empty;
	}

	internal static void EnsureFileExtensionIsSafe(SPWeb web, SPListItem item)
	{
		if (item.File != null)
		{
			EnsureFileExtensionIsSafe(web, item.File.Name);
		}
	}

	internal static void EnsureFileExtensionIsSafe(SPWeb web, string fileName)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		string extension = Path.GetExtension(fileName);
		if (!string.IsNullOrEmpty(extension) && web.Site.WebApplication.WebFileExtensions.Contains(extension.Substring(1), StringComparer.InvariantCultureIgnoreCase))
		{
			throw new PermissionDeniedException("Cannot edit unsafe file types");
		}
	}

	public static string GetSPListItemFieldValue(SPListItem item, string staticName)
	{
		if (item == null)
		{
			ULS.SendTraceTag(373710u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetSPListItemFiledValue() - item is null. Throwing.");
			throw new ArgumentNullException("item");
		}
		if (staticName == null)
		{
			ULS.SendTraceTag(373712u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::GetSPListItemFiledValue() - statisName is null. Throwing.");
			throw new ArgumentNullException("staticName");
		}
		SPField val = ((SPItem)item).Fields.TryGetFieldByStaticName(staticName);
		return val.GetFieldValueAsText(((SPItem)item)[staticName]);
	}

	public static string GetSPListItemAuthor(SPListItem item)
	{
		return GetSPListItemFieldValue(item, "Author");
	}

	public static string GetSPListItemUrl(SPListItem item)
	{
		return GetSPListItemFieldValue(item, "EncodedAbsUrl");
	}

	public static bool IsRootFolder(SPFolder folder)
	{
		if (folder == null)
		{
			ULS.SendTraceTag(373713u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::IsRootFolder() - folder is null. Throwing.");
			throw new ArgumentNullException("folder");
		}
		if (folder.Item == null)
		{
			return true;
		}
		return false;
	}

	public static string ConvertCMISTypeToSPType(SPList list, string typeId)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		string result = typeId;
		if (string.Equals("cmis:document", typeId, StringComparison.OrdinalIgnoreCase))
		{
			result = GetSPDocumentContentTypeId(list);
		}
		else if (string.Equals("cmis:folder", typeId, StringComparison.OrdinalIgnoreCase))
		{
			result = GetSPFolderContentTypeId(list);
		}
		else if (string.Equals("cmis:relationship", typeId, StringComparison.OrdinalIgnoreCase) || string.Equals("cmis:policy", typeId, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(373714u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::ConvertCMISTypeToSPType() - typeId '{0}' is not supported. Throwing.", (typeId != null) ? typeId : "NULL");
			throw new NotSupportedException(typeId);
		}
		return result;
	}

	public static string ConvertSPTypeToCMISType(SPList list, string typeId)
	{
		string result = typeId;
		if (string.Equals(typeId, GetSPDocumentContentTypeId(list), StringComparison.OrdinalIgnoreCase))
		{
			result = "cmis:document";
		}
		else if (string.Equals(typeId, GetSPFolderContentTypeId(list), StringComparison.OrdinalIgnoreCase))
		{
			result = "cmis:folder";
		}
		return result;
	}

	public static void CheckRequiredParameter<T>(string parameter, T value) where T : class
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (value == null)
		{
			ULS.SendTraceTag(373715u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServuceHelper::CheckRequiredParameter - parameter='{0}'. This parameter is required. Throwing.", parameter);
			throw new InvalidArgumentException(parameter, (string)null);
		}
	}

	public static void CheckRequiredStringParameter(string parameter, string value)
	{
		CheckRequiredStringParameter(parameter, value, null);
	}

	public static void CheckRequiredStringParameter(string parameter, string value, string message)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(373716u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CoreServiceHelper::CheckRequiredStringParameter - parameter='{0}. This parameter is required. Throwing.", parameter);
			throw new InvalidArgumentException(parameter, message);
		}
	}

	internal static string ConvertSPChangeTokenToCMIS(SPChangeToken token, DateTime time)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0};{1}", new object[2]
		{
			((object)token).ToString(),
			time.ToString(CultureInfo.InvariantCulture)
		});
	}

	internal static void ConvertCMISChangeTokenToSP(SPList list, string token, out SPChangeToken valid, out SPChangeToken fake)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (token.LastIndexOf(";", StringComparison.OrdinalIgnoreCase) == -1)
		{
			throw new InvalidArgumentException("token", "ConvertCMISChangeTokenToSP - token does not contain CMIS wrapper");
		}
		DateTime dateTime = DateTime.Parse(token.Substring(checked(token.LastIndexOf(";", StringComparison.OrdinalIgnoreCase) + 1)), CultureInfo.InvariantCulture).AddSeconds(-1.0);
		fake = new SPChangeToken((CollectionScope)3, list.ID, dateTime);
		valid = new SPChangeToken(token.Substring(0, token.LastIndexOf(";", StringComparison.OrdinalIgnoreCase)));
	}

	internal static cmisObjectListType WrapChangesIntoCmisObjectListType(SPChangeCollection changeCollection, string filter, SPChangeToken validToken, int myMaxItems, ref string changeLogToken)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Expected O, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Expected O, but got Unknown
		List<cmisObjectType> list = new List<cmisObjectType>();
		bool flag = false;
		HashSet<string> filterHashSet = GetFilterHashSet(filter);
		bool flag2 = validToken == (SPChangeToken)null;
		SPChange val = null;
		foreach (SPChange item in (SPBaseCollection)changeCollection)
		{
			SPChange val2 = item;
			if (!flag2)
			{
				if (!string.Equals(((object)val2.ChangeToken).ToString(), ((object)validToken).ToString(), StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				flag2 = true;
			}
			SPChangeItem val3 = (SPChangeItem)val2;
			cmisObjectType val4 = new cmisObjectType();
			cmisChangeEventType val5 = new cmisChangeEventType();
			val5.changeType = GetChangeType((SPChange)(object)val3);
			val5.changeTime = ((SPChange)val3).Time;
			val4.changeEventInfo = val5;
			val4.properties = new cmisPropertiesType();
			List<cmisProperty> list2 = new List<cmisProperty>();
			if (IsContainedInFilter("objectId", filterHashSet))
			{
				cmisPropertyId val6 = new cmisPropertyId();
				string text = (((cmisProperty)val6).queryName = "cmis:objectId");
				string text3 = (((cmisProperty)val6).propertyDefinitionId = text);
				string localName = (((cmisProperty)val6).displayName = text3);
				((cmisProperty)val6).localName = localName;
				try
				{
					val6.value = new string[1] { val3.Id.ToString(CultureInfo.InvariantCulture) };
					list2.Add((cmisProperty)(object)val6);
				}
				catch (NotSupportedException ex)
				{
					ULS.SendTraceTag(2220805u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex.ToString());
					continue;
				}
			}
			if (IsContainedInFilter("SiteId", filterHashSet))
			{
				cmisPropertyId val7 = new cmisPropertyId();
				string text6 = (((cmisProperty)val7).queryName = "SiteId");
				string text8 = (((cmisProperty)val7).propertyDefinitionId = text6);
				string localName2 = (((cmisProperty)val7).displayName = text8);
				((cmisProperty)val7).localName = localName2;
				val7.value = new string[1] { ((SPChange)val3).SiteId.ToString() };
				list2.Add((cmisProperty)(object)val7);
			}
			if (IsContainedInFilter("ChangeToken", filterHashSet))
			{
				cmisPropertyString val8 = new cmisPropertyString();
				string text11 = (((cmisProperty)val8).propertyDefinitionId = "ChangeToken");
				string text13 = (((cmisProperty)val8).queryName = text11);
				string localName3 = (((cmisProperty)val8).displayName = text13);
				((cmisProperty)val8).localName = localName3;
				val8.value = new string[1] { ConvertSPChangeTokenToCMIS(((SPChange)val3).ChangeToken, ((SPChange)val3).Time) };
				list2.Add((cmisProperty)(object)val8);
			}
			if (IsContainedInFilter("ChangeType", filterHashSet))
			{
				cmisPropertyString val9 = new cmisPropertyString();
				string text16 = (((cmisProperty)val9).propertyDefinitionId = "ChangeType");
				string text18 = (((cmisProperty)val9).queryName = text16);
				string localName4 = (((cmisProperty)val9).displayName = text18);
				((cmisProperty)val9).localName = localName4;
				val9.value = new string[1] { ((object)((SPChange)val3).ChangeType).ToString() };
				list2.Add((cmisProperty)(object)val9);
			}
			if (IsContainedInFilter("Time", filterHashSet))
			{
				cmisPropertyDateTime val10 = new cmisPropertyDateTime();
				string text21 = (((cmisProperty)val10).propertyDefinitionId = "Time");
				string text23 = (((cmisProperty)val10).queryName = text21);
				string localName5 = (((cmisProperty)val10).displayName = text23);
				((cmisProperty)val10).localName = localName5;
				val10.value = new DateTime[1] { ((SPChange)val3).Time };
				list2.Add((cmisProperty)(object)val10);
			}
			val4.properties.Items = list2.ToArray();
			list.Add(val4);
			if (list.Count > myMaxItems)
			{
				list.RemoveAt(checked(list.Count - 1));
				flag = true;
				break;
			}
			val = (SPChange)(object)val3;
		}
		if (val != null)
		{
			changeLogToken = ConvertSPChangeTokenToCMIS(val.ChangeToken, val.Time);
		}
		cmisObjectListType val11 = new cmisObjectListType();
		val11.objects = list.ToArray();
		val11.numItems = (flag ? ((int?)null) : new int?(val11.objects.Length));
		val11.hasMoreItems = flag;
		return val11;
	}

	private static enumTypeOfChanges GetChangeType(SPChange change)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected I4, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		enumTypeOfChanges result = (enumTypeOfChanges)0;
		SPChangeType changeType = change.ChangeType;
		switch ((int)changeType)
		{
		case 1:
		case 19:
			result = (enumTypeOfChanges)0;
			break;
		case 2:
		case 4:
		case 5:
		case 6:
		case 7:
		case 15:
			result = (enumTypeOfChanges)1;
			break;
		case 3:
		case 20:
			result = (enumTypeOfChanges)2;
			break;
		case 8:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 17:
		case 18:
			result = (enumTypeOfChanges)3;
			break;
		}
		return result;
	}
}
