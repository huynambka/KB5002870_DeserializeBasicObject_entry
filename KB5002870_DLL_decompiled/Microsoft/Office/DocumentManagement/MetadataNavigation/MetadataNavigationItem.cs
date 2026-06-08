using System;
using System.Globalization;
using System.Xml;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

public abstract class MetadataNavigationItem
{
	internal const string SpecialTreeFieldFolders = "Folders";

	internal const string SpecialTypeNameTaxonomyField = "TaxonomyFieldType";

	internal const string SpecialTypeNameTaxonomyFieldMulti = "TaxonomyFieldTypeMulti";

	internal const string SpecialTypeNameUserMulti = "UserMulti";

	internal const string XmlElementNameFolderHierarchy = "FolderHierarchy";

	internal const string XmlElementNameViewSettings = "ViewSettings";

	internal const string XmlElementNameView = "View";

	internal const string XmlElementNameMetadataField = "MetadataField";

	internal const string XmlAttributeNameFieldId = "FieldID";

	internal const string XmlAttributeNameFieldType = "FieldType";

	internal const string XmlAttributeNameCachedName = "CachedName";

	internal const string XmlAttributeNameCachedUrl = "CachedUrl";

	internal const string XmlAttributeNameViewId = "ViewId";

	internal const string XmlAttributeNameCachedDisplayName = "CachedDisplayName";

	internal const string XmlAttributeNameViewIndex = "Index";

	internal const string XmlAttributeNameDefaultViewId = "DefaultViewId";

	internal const string XmlAttributeNameUniqueNodeId = "UniqueNodeId";

	internal const string XmlAttributeNameFolderId = "FolderId";

	internal const string XmlAttributeNameHideFoldersNode = "HideFoldersNode";

	internal static readonly SPFieldType SpecialTypeContentType = (SPFieldType)25;

	internal static readonly SPFieldType SpecialTypeFolder = (SPFieldType)14;

	internal static readonly Guid SpecialFieldIdFolder = SPBuiltInFieldId.ParentFolderId;

	internal static readonly Guid SpecialFieldIdContentType = SPBuiltInFieldId.ContentTypeId;

	private XmlNode dataXmlNode;

	internal ViewSettingsCollection configuredViews;

	private Guid fieldId;

	private SPFieldType fieldType;

	private string fieldTypeAsString;

	private string fieldTitle = string.Empty;

	private string fieldDisplayName = string.Empty;

	internal ViewSettingsCollection ConfiguredViews => configuredViews;

	internal abstract SupportedFieldsLookup SupportedFields { get; }

	public bool IsContentTypeField => FieldId == SpecialFieldIdContentType;

	public bool IsTaxonomyField
	{
		get
		{
			if (!string.Equals("TaxonomyFieldType", FieldTypeAsString))
			{
				return string.Equals("TaxonomyFieldTypeMulti", FieldTypeAsString);
			}
			return true;
		}
	}

	public bool IsMultiValueLookup => IsMultiValueLookupFieldTypeString(FieldTypeAsString);

	public Guid FieldId => fieldId;

	public SPFieldType FieldType => fieldType;

	public string FieldTypeAsString => fieldTypeAsString;

	public string FieldTitle => fieldTitle;

	public string FieldDisplayName
	{
		get
		{
			if (!string.IsNullOrEmpty(fieldDisplayName))
			{
				return fieldDisplayName;
			}
			return FieldTitle;
		}
	}

	internal bool IsSupportedType => SupportedFields.IsSupported(this);

	internal bool IsHiddenFoldersNode { get; set; }

	public MetadataNavigationItem()
	{
	}

	internal MetadataNavigationItem(XmlNode xmlNode)
	{
		CommonUtilities.ConfirmNotNull((object)xmlNode, "xmlNode");
		PopulateFromXmlNode(xmlNode);
	}

	internal virtual void EnsureXmlNode(XmlNode parentNode, XmlDocument parentDocument)
	{
		parentNode.AppendChild(dataXmlNode);
	}

	internal void PopulateFromXmlNode(XmlNode xmlNodeData)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		dataXmlNode = xmlNodeData;
		if ("MetadataField" == dataXmlNode.Name)
		{
			fieldId = new Guid(dataXmlNode.Attributes["FieldID"].Value);
			fieldTitle = dataXmlNode.Attributes["CachedName"].Value;
			fieldDisplayName = dataXmlNode.Attributes["CachedDisplayName"].Value;
			fieldTypeAsString = dataXmlNode.Attributes["FieldType"].Value;
			fieldType = GetFieldType(fieldTypeAsString);
		}
		else if ("FolderHierarchy" == dataXmlNode.Name)
		{
			InitializeForFolder();
			if (dataXmlNode.Attributes["CachedDisplayName"] != null && string.IsNullOrEmpty(dataXmlNode.Attributes["CachedDisplayName"].Value))
			{
				fieldDisplayName = dataXmlNode.Attributes["CachedDisplayName"].Value;
			}
			XmlAttribute xmlAttribute = dataXmlNode.Attributes["HideFoldersNode"];
			bool result = false;
			if (xmlAttribute == null || !bool.TryParse(xmlAttribute.Value, out result))
			{
				IsHiddenFoldersNode = false;
			}
			else
			{
				IsHiddenFoldersNode = result;
			}
		}
		configuredViews = ReadViewsXmlStatic(this, dataXmlNode);
	}

	internal static bool IsMultiValueLookupFieldTypeString(string fieldTypeAsString)
	{
		if (!string.Equals("UserMulti", fieldTypeAsString))
		{
			return string.Equals("TaxonomyFieldTypeMulti", fieldTypeAsString);
		}
		return true;
	}

	internal void VerifyIsSupportedType()
	{
		if (!IsSupportedType)
		{
			string message = string.Format(CultureInfo.CurrentUICulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataNav_FieldTypeNotSupportedError, CultureInfo.CurrentUICulture), new object[3]
			{
				GetType().Name,
				FieldTypeAsString,
				FieldId.ToString()
			});
			throw new NotSupportedException(message);
		}
	}

	protected MetadataNavigationItem(SPField metaDataField)
	{
		CommonUtilities.ConfirmNotNull((object)metaDataField, "metaDataField");
		if (SpecialFieldIdFolder == metaDataField.Id)
		{
			InitializeForFolder();
		}
		else
		{
			InitializeFromSPField(metaDataField);
		}
	}

	internal void InitializeForContentType(string displayName)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		fieldId = SpecialFieldIdContentType;
		fieldTitle = ((object)(SPFieldType)25).ToString();
		fieldDisplayName = displayName;
		fieldTypeAsString = Enum.GetName(typeof(SPFieldType), (object)(SPFieldType)25);
		fieldType = (SPFieldType)25;
	}

	internal void InitializeForFolder()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		fieldId = SpecialFieldIdFolder;
		fieldTitle = "Folders";
		fieldDisplayName = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataNav_FoldersTreeLabel, CultureInfo.CurrentUICulture);
		fieldTypeAsString = Enum.GetName(typeof(SPFieldType), (object)(SPFieldType)14);
		fieldType = (SPFieldType)14;
	}

	internal void InitializeFromSPField(SPField metaDataField)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)metaDataField, "metaDataField");
		if (SPBuiltInFieldId.ContentTypeId == metaDataField.Id)
		{
			SPField val = metaDataField.ParentList.Fields[SPBuiltInFieldId.ContentType];
			InitializeForContentType(val.Title);
			return;
		}
		if (SpecialFieldIdFolder == metaDataField.Id)
		{
			InitializeForFolder();
			return;
		}
		fieldType = metaDataField.Type;
		fieldId = metaDataField.Id;
		fieldTypeAsString = metaDataField.TypeAsString;
		fieldTitle = metaDataField.InternalName;
		fieldDisplayName = metaDataField.Title;
		if (metaDataField is TaxonomyField { IsKeyword: not false })
		{
			fieldDisplayName = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.KeyFiltersKeywordsCatchAll_AllTags, CultureInfo.CurrentUICulture);
		}
	}

	internal static SPFieldType GetFieldType(string typeString)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(typeString))
		{
			return (SPFieldType)0;
		}
		if (string.Equals("UserMulti", typeString))
		{
			return (SPFieldType)20;
		}
		if (string.Equals("TaxonomyFieldType", typeString))
		{
			return (SPFieldType)0;
		}
		if (string.Equals("TaxonomyFieldTypeMulti", typeString))
		{
			return (SPFieldType)0;
		}
		try
		{
			return (SPFieldType)Enum.Parse(typeof(SPFieldType), typeString, ignoreCase: true);
		}
		catch (ArgumentException)
		{
			return (SPFieldType)0;
		}
	}

	internal SPField TryGetFieldObject(SPWeb web, Guid listId)
	{
		SPList val = null;
		if (CommonUtilities.TryGetListByID(web, listId, false, ref val))
		{
			return TryGetFieldObject(val.Fields);
		}
		return null;
	}

	internal SPField TryGetFieldObject(SPFieldCollection sourceFieldCollection)
	{
		return CommonUtilities.TryGetField(sourceFieldCollection, fieldId);
	}

	internal static void WriteViewsXmlStatic(ViewSettingsCollection configuredViews, XmlWriter xmlWriter)
	{
		if (configuredViews == null)
		{
			return;
		}
		foreach (NodeViewSettings configuredView in configuredViews)
		{
			if (configuredView.Count != 0)
			{
				xmlWriter.WriteStartElement("ViewSettings");
				xmlWriter.WriteAttributeString("UniqueNodeId", configuredView.UniqueNodeId);
				if (configuredView.FolderId != 0)
				{
					xmlWriter.WriteAttributeString("FolderId", configuredView.FolderId.ToString(CultureInfo.InvariantCulture));
				}
				MetadataNavigationSettings.WriteStorageXml(configuredView, xmlWriter);
				xmlWriter.WriteEndElement();
			}
		}
	}

	internal static ViewSettingsCollection ReadViewsXmlStatic(MetadataNavigationItem mni, XmlNode node)
	{
		string xpath = "ViewSettings";
		ViewSettingsCollection viewSettingsCollection = new ViewSettingsCollection(mni);
		XmlNodeList xmlNodeList = node.SelectNodes(xpath);
		if (xmlNodeList != null)
		{
			foreach (XmlNode item in xmlNodeList)
			{
				XmlAttributeCollection attributes = item.Attributes;
				int result = 0;
				XmlAttribute xmlAttribute = attributes["FolderId"];
				if (xmlAttribute != null)
				{
					int.TryParse(xmlAttribute.Value, out result);
				}
				XmlAttribute xmlAttribute2 = attributes["UniqueNodeId"];
				if (xmlAttribute2 == null)
				{
					continue;
				}
				NodeViewSettings nodeViewSettings = new NodeViewSettings(viewSettingsCollection, xmlAttribute2.Value, result);
				foreach (XmlNode childNode in item.ChildNodes)
				{
					try
					{
						nodeViewSettings.Add(new ConfiguredView(childNode));
					}
					catch (ArgumentOutOfRangeException)
					{
					}
				}
				viewSettingsCollection.Add(nodeViewSettings);
			}
		}
		return viewSettingsCollection;
	}

	internal void WriteViewsXml(XmlWriter xmlWriter)
	{
		WriteViewsXmlStatic(ConfiguredViews, xmlWriter);
	}

	internal virtual void WriteStorageXml(XmlWriter xmlWriter)
	{
		xmlWriter.WriteStartElement("MetadataField");
		xmlWriter.WriteAttributeString("FieldID", FieldId.ToString(null, CultureInfo.InvariantCulture));
		xmlWriter.WriteAttributeString("FieldType", FieldTypeAsString);
		xmlWriter.WriteAttributeString("CachedName", FieldTitle);
		xmlWriter.WriteAttributeString("CachedDisplayName", FieldDisplayName);
		WriteViewsXml(xmlWriter);
		xmlWriter.WriteEndElement();
	}

	internal bool TryUpdateToMatchFieldObject(SPFieldCollection fields)
	{
		if (SpecialFieldIdFolder == FieldId || SpecialFieldIdContentType == FieldId)
		{
			return false;
		}
		SPField val = TryGetFieldObject(fields);
		if (val != null)
		{
			UpdateToMatchSPField(val);
			return true;
		}
		return false;
	}

	internal void UpdateToMatchSPField(SPField matchingField)
	{
		InitializeFromSPField(matchingField);
	}

	public override string ToString()
	{
		return FieldTitle;
	}
}
