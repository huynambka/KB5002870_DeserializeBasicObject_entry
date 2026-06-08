using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.XPath;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class EntityEditorIInfoPathSupportImpl : InfoPathSupportImpl
{
	private const string partnerControlsSchemaNamespace = "http://schemas.microsoft.com/office/infopath/2007/PartnerControls";

	private const string entityInstanceReference = "EntityInstanceReference";

	private const string entityDisplayName = "EntityDisplayName";

	private const string entityId1 = "EntityId1";

	private const string entityId2 = "EntityId2";

	private const string entityId3 = "EntityId3";

	private const string entityId4 = "EntityId4";

	private const string entityId5 = "EntityId5";

	private const string partnerControlPrefix = "pc";

	private const string associatedEntity = "BDCAssociatedEntity";

	private const string entityInfoXPath = "pc:BDCAssociatedEntity";

	private const string entityXPath = "pc:BDCAssociatedEntity/pc:BDCEntity";

	private const string entityRootName = "BDCEntity";

	private const string entityTemplate = "<pc:BDCEntity xmlns:pc=\"http://schemas.microsoft.com/office/infopath/2007/PartnerControls\"><pc:EntityDisplayName></pc:EntityDisplayName><pc:EntityInstanceReference></pc:EntityInstanceReference><pc:EntityId1></pc:EntityId1><pc:EntityId2></pc:EntityId2><pc:EntityId3></pc:EntityId3><pc:EntityId4></pc:EntityId4><pc:EntityId5></pc:EntityId5></pc:BDCEntity>";

	private const string entityNamespaceAttribute = "EntityNamespace";

	private const string entityNameAttribute = "EntityName";

	private const string systemInstanceNameAttribute = "SystemInstanceName";

	private const string associationNameAttribute = "AssociationName";

	private const string JavaScriptFunctionDeclaration = "if(typeof(ExternalOnFocus)=='function') {{ ExternalOnFocus('{0}');}}";

	private ItemPickerExtendedData extendedData;

	private string temporaryStorageForName;

	private SafeXmlDocument templateDoc;

	private SafeXmlDocument compiledDoc;

	private readonly string _onActivate = "OnActivate";

	private static IMetadataCatalog Catalog
	{
		get
		{
			IMetadataCatalog result = null;
			BdcService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<BdcService>(string.Empty);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
			{
				result = (IMetadataCatalog)(object)value.GetDatabaseBackedMetadataCatalog(SPServiceContext.Current);
			}
			return result;
		}
	}

	public override bool DoesDataNeedValidation => true;

	public override bool UpdatesDomDirectly => true;

	public override InfoPathBindDataType GetBindType => InfoPathBindDataType.BindAsXmlDocument;

	public override string GetXPath => null;

	public override bool InsertIntoLocation => false;

	public override string GetInsertXPath => null;

	public override Type GetBindObjectType => null;

	public override string XmlToEdit => null;

	public override char[] GroupDelimiters => new char[0];

	public override char[] FieldDelimiters => new char[0];

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (base.PartnerControl != null)
		{
			WebControl partnerControl = base.PartnerControl;
			ItemPicker val = (ItemPicker)(object)((partnerControl is ItemPicker) ? partnerControl : null);
			((WebControl)(object)val)?.Attributes.Add(_onActivate, $"if(typeof(ExternalOnFocus)=='function') {{ ExternalOnFocus('{((Control)(object)val).ClientID}');}}");
		}
	}

	internal EntityEditorIInfoPathSupportImpl()
	{
		templateDoc = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		compiledDoc = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
	}

	internal EntityEditorIInfoPathSupportImpl(WebControl entityEditor)
		: base(entityEditor)
	{
		templateDoc = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		compiledDoc = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		ItemPicker val = (ItemPicker)(object)((entityEditor is ItemPicker) ? entityEditor : null);
		((EntityEditor)val).MultiSelect = false;
		((EntityEditor)val).OnValueChangedClientScript = "CustomControl.OnValueChanged(\"" + entityEditor.ClientID + "\");";
	}

	private static string GetValue(Dictionary<string, string> dict, string key, string defaultValue)
	{
		string value = null;
		if (dict == null || !dict.TryGetValue(key, out value))
		{
			value = defaultValue;
		}
		return value;
	}

	private void SetExtendedDataOnPicker(ItemPicker picker)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		extendedData = new ItemPickerExtendedData();
		extendedData.SystemInstanceName = GetValue(base.ControlProperties, "SystemInstanceName", null);
		extendedData.EntityNamespace = GetValue(base.ControlProperties, "EntityNamespace", null);
		extendedData.EntityName = GetValue(base.ControlProperties, "EntityName", null);
		extendedData.PrimaryColumnName = GetValue(base.ControlProperties, "DisplayFieldName", null);
		extendedData.SetSecondaryColumnNames(new string[0]);
		picker.ExtendedData = extendedData;
	}

	public override void Bind(object navigator)
	{
	}

	public override string[] ValidateData(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			temporaryStorageForName = null;
		}
		else
		{
			temporaryStorageForName = name;
		}
		return new string[0];
	}

	public override void ShowCannotBeBlankError(bool showError, string errorMessage)
	{
		if (showError)
		{
			WebControl partnerControl = base.PartnerControl;
			((ItemPicker)((partnerControl is ItemPicker) ? partnerControl : null)).ShowCannotBeBlankError(errorMessage);
		}
		else
		{
			WebControl partnerControl2 = base.PartnerControl;
			((ItemPicker)((partnerControl2 is ItemPicker) ? partnerControl2 : null)).ShowCannotBeBlankError((string)null);
		}
	}

	public override XPathNavigator UpdateDom(XPathNavigator editableNode, XmlDocument mainDom, string[] groupsToBind)
	{
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Expected O, but got Unknown
		XmlNodeList xmlNodeList = null;
		if (temporaryStorageForName != null)
		{
			WebControl partnerControl = base.PartnerControl;
			ItemPicker val = (ItemPicker)(object)((partnerControl is ItemPicker) ? partnerControl : null);
			SetExtendedDataOnPicker(val);
			val.LoadExternalSpanData(temporaryStorageForName);
			((EntityEditor)val).Validate();
		}
		compiledDoc.SafeLoadXml(editableNode.OuterXml);
		XmlElement documentElement = compiledDoc.DocumentElement;
		XmlElement xmlElement = documentElement.FirstChild as XmlElement;
		if (xmlElement != null)
		{
			foreach (XmlNode childNode in xmlElement.ChildNodes)
			{
				childNode.ParentNode.RemoveChild(childNode);
			}
		}
		else
		{
			xmlElement = compiledDoc.CreateElement("pc", "BDCAssociatedEntity", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
			xmlElement.SetAttribute("EntityNamespace", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls", extendedData.EntityNamespace);
			xmlElement.SetAttribute("EntityName", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls", extendedData.EntityName);
			xmlElement.SetAttribute("SystemInstanceName", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls", extendedData.SystemInstanceName);
			object value = GetValue(base.ControlProperties, "AssociationName", null);
			string text = value as string;
			xmlElement.SetAttribute("AssociationName", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls", (text != null) ? text : string.Empty);
			documentElement.AppendChild(xmlElement);
		}
		if (temporaryStorageForName != null)
		{
			bool flag = true;
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(mainDom.NameTable);
			xmlNamespaceManager.AddNamespace("pc", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
			string[] array = null;
			foreach (PickerEntity entity in ((EntityEditor)(ItemPicker)base.PartnerControl).Entities)
			{
				PickerEntity val2 = entity;
				if (flag)
				{
					array = new string[7];
					for (int i = 0; i < 7; i++)
					{
						array[i] = null;
					}
				}
				templateDoc.SafeLoadXml("<pc:BDCEntity xmlns:pc=\"http://schemas.microsoft.com/office/infopath/2007/PartnerControls\"><pc:EntityDisplayName></pc:EntityDisplayName><pc:EntityInstanceReference></pc:EntityInstanceReference><pc:EntityId1></pc:EntityId1><pc:EntityId2></pc:EntityId2><pc:EntityId3></pc:EntityId3><pc:EntityId4></pc:EntityId4><pc:EntityId5></pc:EntityId5></pc:BDCEntity>");
				XmlElement documentElement2 = templateDoc.DocumentElement;
				xmlNodeList = documentElement2.GetElementsByTagName("EntityInstanceReference", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
				XmlElement xmlElement2 = xmlNodeList[0] as XmlElement;
				object[] entityObjectIds = null;
				string key = val2.Key;
				string text2 = null;
				if (val2.IsResolved && !string.IsNullOrEmpty(key))
				{
					text2 = (xmlElement2.InnerText = TranslateSerializedIdentifiersToEIR(val2.Key, out entityObjectIds));
				}
				if (flag)
				{
					array[0] = text2;
				}
				if (entityObjectIds != null && entityObjectIds.Length > 0 && entityObjectIds.Length < 6)
				{
					for (int j = 0; j < entityObjectIds.Length; j++)
					{
						string localName = "EntityId" + (j + 1).ToString(CultureInfo.InvariantCulture);
						xmlNodeList = documentElement2.GetElementsByTagName(localName, "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
						XmlElement xmlElement3 = xmlNodeList[0] as XmlElement;
						string text4 = (xmlElement3.InnerText = ConvertToString(entityObjectIds[j]));
						if (flag)
						{
							array[j + 2] = text4;
						}
					}
				}
				xmlNodeList = documentElement2.GetElementsByTagName("EntityDisplayName", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
				XmlElement xmlElement4 = xmlNodeList[0] as XmlElement;
				xmlElement4.InnerText = val2.DisplayText;
				if (flag)
				{
					array[1] = val2.DisplayText;
				}
				if (flag)
				{
					flag = false;
					xmlNamespaceManager.AddNamespace("my", mainDom.DocumentElement.GetNamespaceOfPrefix("my"));
					xmlNamespaceManager.AddNamespace("aux", mainDom.DocumentElement.GetNamespaceOfPrefix("aux"));
					xmlNamespaceManager.AddNamespace("dfs", mainDom.DocumentElement.GetNamespaceOfPrefix("dfs"));
					FillSecondaryFields(array, mainDom, xmlNamespaceManager);
				}
				xmlElement.AppendChild(compiledDoc.ImportNode(templateDoc.DocumentElement, deep: true));
			}
		}
		editableNode.OuterXml = compiledDoc.DocumentElement.OuterXml;
		temporaryStorageForName = null;
		return editableNode;
	}

	private static string ConvertToString(object id)
	{
		string result = null;
		Type type = id?.GetType();
		if (null != type)
		{
			result = ((typeof(DateTime) == type) ? XmlConvert.ToString((DateTime)id, "yyyy-MM-ddTHH:mm:sszzzzzz") : ((!(typeof(TimeSpan) == type)) ? id.ToString() : XmlConvert.ToString((TimeSpan)id)));
		}
		return result;
	}

	private void FillSecondaryFields(string[] firstEntityValues, XmlDocument mainDom, XmlNamespaceManager xmlNamespaceManager)
	{
		string[] array = new string[7] { "EIRLocation", "DisplayNameLocation", "Id1Location", "Id2Location", "Id3Location", "Id4Location", "Id5Location" };
		for (int i = 0; i < firstEntityValues.Length; i++)
		{
			string text = base.ControlProperties[array[i]];
			string text2 = firstEntityValues[i];
			if (!string.IsNullOrEmpty(text))
			{
				XmlElement xmlElement = mainDom.SelectSingleNode(text, xmlNamespaceManager) as XmlElement;
				XPathNavigator xPathNavigator = xmlElement.CreateNavigator();
				if (string.IsNullOrEmpty(text2))
				{
					XmlUtils.AddXsiNilToElementIfNillable(xPathNavigator);
				}
				else
				{
					XmlUtils.RemoveXsiNil(xPathNavigator);
				}
				if (xmlElement != null)
				{
					xmlElement.InnerText = text2;
				}
			}
		}
	}

	private string TranslateSerializedIdentifiersToEIR(string identifiersValue, out object[] entityObjectIds)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		string result = string.Empty;
		entityObjectIds = EntityInstanceIdEncoder.DecodeEntityInstanceId(identifiersValue);
		if (entityObjectIds != null && entityObjectIds.Length > 0)
		{
			IEntity entity = Catalog.GetEntity(extendedData.EntityNamespace, extendedData.EntityName);
			if (entity != null)
			{
				ILobSystemInstance val = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)entity).GetLobSystem().GetLobSystemInstances())[extendedData.SystemInstanceName];
				if (val != null)
				{
					IEntityInstance val2 = entity.FindSpecific(new Identity(entityObjectIds), val);
					if (val2 != null)
					{
						EntityInstanceReference val3 = new EntityInstanceReference(val2);
						if (val3 != null)
						{
							result = val3.Serialize();
						}
					}
				}
			}
		}
		return result;
	}

	private static string TranslateEIRToSerializedIdentifiers(string eirValue)
	{
		string result = string.Empty;
		object[] array = null;
		if (!string.IsNullOrEmpty(eirValue))
		{
			EntityInstanceReference val = EntityInstanceReference.Deserialize(eirValue, Catalog);
			if (val != null)
			{
				array = val.Identity.GetIdentifierValues();
				result = EntityInstanceIdEncoder.EncodeEntityInstanceId(array);
			}
		}
		return result;
	}

	public override void Bind(object o, XmlDocument mainDom)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		WebControl partnerControl = base.PartnerControl;
		ItemPicker extendedDataOnPicker = (ItemPicker)(object)((partnerControl is ItemPicker) ? partnerControl : null);
		SetExtendedDataOnPicker(extendedDataOnPicker);
		XPathNavigator xPathNavigator = o as XPathNavigator;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(mainDom.NameTable);
		xmlNamespaceManager.AddNamespace("pc", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
		ArrayList arrayList = new ArrayList();
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("pc:BDCAssociatedEntity/pc:BDCEntity", xmlNamespaceManager);
		while (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current = xPathNodeIterator.Current;
			XPathNavigator xPathNavigator2 = current.SelectSingleNode("pc:EntityInstanceReference", xmlNamespaceManager);
			string text = xPathNavigator2.ToString();
			string text2 = ((text == null) ? null : TranslateEIRToSerializedIdentifiers(text));
			XPathNavigator xPathNavigator3 = current.SelectSingleNode("pc:EntityDisplayName", xmlNamespaceManager);
			string text3 = xPathNavigator3.ToString();
			PickerEntity val = new PickerEntity();
			val.Key = text2;
			val.IsResolved = !string.IsNullOrEmpty(text2);
			val.Key = ((!string.IsNullOrEmpty(text2)) ? text2 : text3);
			val.DisplayText = text3;
			arrayList.Add(val);
		}
		((EntityEditor)(ItemPicker)base.PartnerControl).UpdateEntities(arrayList);
	}
}
