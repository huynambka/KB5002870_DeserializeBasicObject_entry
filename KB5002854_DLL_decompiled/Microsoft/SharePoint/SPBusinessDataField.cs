using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPBusinessDataField : SPFieldText
{
	internal const string SystemInstanceFieldPropName = "SystemInstance";

	internal const string SecondaryFieldWssNamesFieldPropName = "SecondaryFieldWssNames";

	internal const string SecondaryFieldBdcNamesFieldPropName = "SecondaryFieldBdcNames";

	internal const string IdFieldFieldPropName = "IdField";

	internal const string RelatedFieldFieldPropName = "RelatedField";

	internal const string BdcFieldFieldPropName = "BdcField";

	internal const string EntityNamespaceFieldPropName = "EntityNamespace";

	internal const string EntityNameFieldPropName = "EntityName";

	internal const string O12EntityNameFieldPropName = "Entity";

	internal const string UrlFieldPropName = "Profile";

	internal const string HasActionsFieldPropName = "HasActions";

	internal const string HiddenFieldPropName = "Hidden";

	internal const string ReadOnlyFieldPropName = "ReadOnly";

	internal const string AddFieldOptionPropName = "AddFieldOption";

	internal const string SecondaryFieldsWssStaticNamesFieldPropName = "SecondaryFieldsWssStaticNames";

	internal const string RelatedFieldWssStaticName = "RelatedFieldWssStaticName";

	internal const string RelatedFieldBDCFieldFieldPropName = "RelatedFieldBDCField";

	private SPFieldCollection m_Fields;

	private bool callbackDone;

	private IFieldCollection bdcFields;

	private IMetadataCatalog metadataCatalog;

	private string systemInstanceName;

	private string entityNamespace;

	private string entityName;

	private string o12EntityName;

	private string bdcFieldName;

	private string[] secondaryFieldsNames;

	private string profile;

	private bool? m_hasActions;

	private XmlDocument m_schemaXmlDoc;

	private bool upgradeCheckAttempted;

	internal IFieldCollection BdcFields
	{
		get
		{
			if (bdcFields == null)
			{
				if (entityName == null)
				{
					entityName = GetPropertyValueFromThreadOrList("EntityName");
				}
				if (entityNamespace == null)
				{
					entityNamespace = GetPropertyValueFromThreadOrList("EntityNamespace");
				}
				IEntity entity = BdcClientUtil.GetEntity(MetadataCatalog, entityNamespace, entityName);
				bdcFields = entity.GetDefaultSpecificFinderView().Fields;
			}
			return bdcFields;
		}
	}

	internal IMetadataCatalog MetadataCatalog
	{
		get
		{
			if (metadataCatalog == null)
			{
				SPWeb web = base.Fields.Web;
				SPSite site = web.Site;
				if (base.ParentList != null && base.ParentList.HasExternalDataSource && base.ParentList.DataSource.UsesFileBackedMetadataCatalog)
				{
					metadataCatalog = BdcClientUtil.GetFileBackedMetadataCatalog(web);
				}
				else
				{
					metadataCatalog = BdcClientUtil.GetMetadataCatalog(site);
				}
			}
			return metadataCatalog;
		}
	}

	public string SystemInstanceName
	{
		get
		{
			if (systemInstanceName == null)
			{
				systemInstanceName = GetProperty("SystemInstance");
			}
			return systemInstanceName;
		}
		set
		{
			systemInstanceName = value;
			SetPropertyOnThread("SystemInstance", value.ToString(CultureInfo.InvariantCulture));
		}
	}

	public string EntityNamespace
	{
		get
		{
			if (entityNamespace == null)
			{
				entityNamespace = GetProperty("EntityNamespace");
				if (string.IsNullOrEmpty(entityNamespace))
				{
					PerformUpgradeCheck();
				}
			}
			return entityNamespace;
		}
		set
		{
			entityNamespace = value;
			SetPropertyOnThread("EntityNamespace", value.ToString(CultureInfo.InvariantCulture));
		}
	}

	public string EntityName
	{
		get
		{
			if (entityName == null)
			{
				entityName = GetProperty("EntityName");
				if (string.IsNullOrEmpty(entityName))
				{
					PerformUpgradeCheck();
				}
			}
			return entityName;
		}
		set
		{
			entityName = value;
			SetPropertyOnThread("EntityName", value.ToString(CultureInfo.InvariantCulture));
		}
	}

	internal string Entity
	{
		get
		{
			if (o12EntityName == null)
			{
				o12EntityName = GetProperty("Entity");
			}
			return o12EntityName;
		}
		set
		{
			o12EntityName = value;
			SetPropertyOnThread("Entity", value.ToString(CultureInfo.InvariantCulture));
		}
	}

	public string BdcFieldName
	{
		get
		{
			if (bdcFieldName == null)
			{
				bdcFieldName = GetProperty("BdcField");
			}
			return bdcFieldName;
		}
		set
		{
			bdcFieldName = value;
			SetPropertyOnThread("BdcField", value.ToString(CultureInfo.InvariantCulture));
		}
	}

	public string Profile
	{
		get
		{
			if (profile == null)
			{
				profile = GetProperty("Profile");
			}
			return profile;
		}
		set
		{
			profile = value;
			SetPropertyOnThread("Profile", value);
		}
	}

	public bool HasActions
	{
		get
		{
			if (m_hasActions.HasValue)
			{
				return m_hasActions.Value;
			}
			string property = GetProperty("HasActions");
			if (string.IsNullOrEmpty(property))
			{
				return false;
			}
			try
			{
				return bool.Parse(property);
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(892497780u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "FormatException when getting the HasActions flag from the list field");
				throw new BusinessDataListConfigurationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "Exception_BusinessDataField_cs0"));
			}
		}
		set
		{
			m_hasActions = value;
			SetPropertyOnThread("HasActions", value.ToString());
		}
	}

	internal bool ContainsDefaultAction
	{
		get
		{
			bool result = false;
			PerformUpgradeCheck();
			entityName = GetPropertyValueFromThreadOrList("EntityName");
			entityNamespace = GetPropertyValueFromThreadOrList("EntityNamespace");
			try
			{
				IEntity entity = BdcClientUtil.GetEntity(MetadataCatalog, entityNamespace, entityName);
				if (entity != null)
				{
					result = ((IDataClass)entity).ContainsDefaultAction();
				}
			}
			catch (MetadataObjectNotFoundException)
			{
				result = false;
			}
			return result;
		}
	}

	private XmlDocument SchemaXmlDoc
	{
		get
		{
			if (m_schemaXmlDoc == null)
			{
				string schemaXml = base.SchemaXml;
				m_schemaXmlDoc = new XmlDocument();
				using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				m_schemaXmlDoc.Load(xmlTextReader);
			}
			return m_schemaXmlDoc;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new BusinessDataFieldControl();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileBusinessDataField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileBusinessDataField();

	public SPBusinessDataField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
		m_Fields = fields;
	}

	public SPBusinessDataField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
		m_Fields = fields;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override void AnnotateField(XmlNode fieldRefNode)
	{
		base.AnnotateField(fieldRefNode);
		SPField.AddAttributeNode(fieldRefNode, "RelatedField", base.RelatedField);
		SPField.AddAttributeNode(fieldRefNode, "EntityName", EntityName);
		SPField.AddAttributeNode(fieldRefNode, "EntityNamespace", EntityNamespace);
		SPField.AddAttributeNode(fieldRefNode, "SystemInstanceName", SystemInstanceName);
		SPField.AddAttributeNode(fieldRefNode, "HasActions", HasActions.ToString());
		SPField.AddAttributeNode(fieldRefNode, "ContainsDefaultAction", ContainsDefaultAction.ToString());
		SPField.AddAttributeNode(fieldRefNode, "Profile", Profile);
		SPField.AddAttributeNode(fieldRefNode, "AllowGridEditing", "FALSE");
		if (base.ParentList.HasExternalDataSource)
		{
			SPField.AddAttributeNode(fieldRefNode, "AssociationName", ((IMetadataStruct)base.AssociationInfo.Association).Name);
		}
	}

	public string[] GetSecondaryFieldsNames()
	{
		if (secondaryFieldsNames == null)
		{
			PerformUpgradeCheck();
			string property = GetProperty("SecondaryFieldBdcNames");
			secondaryFieldsNames = SplitSecondaryFieldNames(property);
		}
		return secondaryFieldsNames;
	}

	public void SetSecondaryFieldsNames(string[] names)
	{
		secondaryFieldsNames = names;
		string value = JoinSecondaryFieldNames(names);
		SetPropertyOnThread("SecondaryFieldBdcNames", value);
	}

	public override void OnAdded(SPAddFieldOptions op)
	{
		ULS.SendTraceTag(892497969u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "BusinessDataField::OnAdded called on field " + base.InternalName);
		if (callbackDone)
		{
			return;
		}
		callbackDone = true;
		if (m_Fields != null && m_Fields.List != null && m_Fields.List.BaseTemplate == SPListTemplateType.DocumentLibrary)
		{
			SQM.DpIncrementOne(SQMDP.DATAID_BDIWECT);
		}
		else if (m_Fields != null && m_Fields.List != null && m_Fields.List.BaseTemplate == SPListTemplateType.GenericList)
		{
			SQM.DpIncrementOne(SQMDP.DATAID_BDILECT);
		}
		string text = CreateIdField(op);
		if (text == null)
		{
			ULS.SendTraceTag(1702000182u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "BusinessDataField::OnAdded failed for " + base.InternalName + " because the column name was too long");
			return;
		}
		if (secondaryFieldsNames == null)
		{
			string propertyValueFromThreadOrList = GetPropertyValueFromThreadOrList("SecondaryFieldBdcNames");
			secondaryFieldsNames = SplitSecondaryFieldNames(propertyValueFromThreadOrList);
		}
		string secondaryFieldsInternalNames = AddNeededSecondaryFields("", new string[0], secondaryFieldsNames, op);
		base.SchemaXml = ConstructPrimaryFieldXml(text, secondaryFieldsInternalNames, op);
		CleanThreadLocalStorage();
	}

	public override void OnUpdated()
	{
		ULS.SendTraceTag(892497973u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "BusinessDataField::OnUpdated called");
		if (!callbackDone)
		{
			string property = GetProperty("RelatedField");
			if (property != null)
			{
				string property2 = GetProperty("SecondaryFieldWssNames");
				string[] newNames = SplitSecondaryFieldNames(GetPropertyValueFromThreadOrList("SecondaryFieldBdcNames"));
				string[] oldNames = SplitSecondaryFieldNames(GetProperty("SecondaryFieldBdcNames"));
				SPAddFieldOptions op = (SPAddFieldOptions)Enum.Parse(typeof(SPAddFieldOptions), GetProperty("AddFieldOption"), ignoreCase: true);
				DeleteUnneededSecondaryFields(property2, oldNames, newNames);
				string secondaryFieldsInternalNames = AddNeededSecondaryFields(property2, oldNames, newNames, op);
				callbackDone = true;
				base.SchemaXml = ConstructPrimaryFieldXml(property, secondaryFieldsInternalNames, op);
				CleanThreadLocalStorage();
			}
		}
	}

	private bool IsInDefaultView()
	{
		SPView defaultView = m_Fields.List.DefaultView;
		return defaultView.ViewFields.Exists(base.InternalName);
	}

	private string ConstructPrimaryFieldXml(string idFieldInternalName, string secondaryFieldsInternalNames, SPAddFieldOptions op)
	{
		XmlDocument schemaXmlDoc = SchemaXmlDoc;
		AddAttributeFromThreadOrList(schemaXmlDoc, "SystemInstance");
		AddAttributeFromThreadOrList(schemaXmlDoc, "EntityNamespace");
		AddAttributeFromThreadOrList(schemaXmlDoc, "EntityName");
		AddAttributeFromThreadOrList(schemaXmlDoc, "BdcField");
		AddAttributeFromThreadOrList(schemaXmlDoc, "Profile");
		AddAttributeFromThreadOrList(schemaXmlDoc, "HasActions");
		AddAttributeFromThreadOrList(schemaXmlDoc, "SecondaryFieldBdcNames");
		UpdateAttributeOnField(schemaXmlDoc, "RelatedField", idFieldInternalName);
		UpdateAttributeOnField(schemaXmlDoc, "SecondaryFieldWssNames", secondaryFieldsInternalNames);
		UpdateAttributeOnField(schemaXmlDoc, "RelatedFieldBDCField", GetPropertyValueFromThreadOrList("IdField"));
		UpdateFieldStaticNames(schemaXmlDoc, "RelatedFieldWssStaticName", idFieldInternalName);
		if (secondaryFieldsInternalNames.Length > 14000)
		{
			ULS.SendTraceTag(1731227761u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "BusinessDataField::The encoded string for external data secondary fields is too large for column: " + base.Title);
		}
		UpdateFieldStaticNames(schemaXmlDoc, "SecondaryFieldsWssStaticNames", secondaryFieldsInternalNames);
		UpdateAttributeOnField(schemaXmlDoc, "AddFieldOption", op.ToString());
		return schemaXmlDoc.OuterXml;
	}

	private void UpdateFieldStaticNames(XmlDocument xmlDoc, string attributeName, string fields)
	{
		UpdateAttributeOnField(xmlDoc, attributeName, fields);
	}

	public override void OnDeleting()
	{
		ULS.SendTraceTag(892497976u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "BusinessDataField::OnDeleting called");
		if (!callbackDone)
		{
			callbackDone = true;
			string property = GetProperty("SecondaryFieldWssNames");
			string[] oldNames = SplitSecondaryFieldNames(GetProperty("SecondaryFieldBdcNames"));
			DeleteAuxiliaryField(base.RelatedField);
			DeleteUnneededSecondaryFields(property, oldNames, new string[0]);
		}
	}

	private string[] SplitSecondaryFieldNames(string namesString)
	{
		if (string.IsNullOrEmpty(namesString))
		{
			return new string[0];
		}
		return BdcClientUtil.SplitStrings(namesString);
	}

	private string[] O12SplitSecondaryFieldNames(string namesString)
	{
		if (string.IsNullOrEmpty(namesString))
		{
			return new string[0];
		}
		string[] array = namesString.Split(':');
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = HttpUtility.UrlDecode(array[i]);
		}
		return array2;
	}

	private string JoinSecondaryFieldNames(string[] nameArray)
	{
		return BdcClientUtil.CombineStrings(nameArray);
	}

	private void SetPropertyOnThread(string propName, string value)
	{
		LocalDataStoreSlot namedDataSlot = Thread.GetNamedDataSlot(propName);
		Thread.SetData(namedDataSlot, value);
	}

	private string GetPropertyValueFromThreadOrList(string propName)
	{
		string text = GetPropertyFromThread(propName);
		if (text == null)
		{
			text = GetProperty(propName);
		}
		return text;
	}

	private string GetPropertyFromThread(string propName)
	{
		LocalDataStoreSlot namedDataSlot = Thread.GetNamedDataSlot(propName);
		return (string)Thread.GetData(namedDataSlot);
	}

	private void CleanThreadLocalStorage()
	{
		Thread.FreeNamedDataSlot("SystemInstance");
		Thread.FreeNamedDataSlot("SecondaryFieldBdcNames");
		Thread.FreeNamedDataSlot("IdField");
		Thread.FreeNamedDataSlot("BdcField");
		Thread.FreeNamedDataSlot("EntityNamespace");
		Thread.FreeNamedDataSlot("EntityName");
		Thread.FreeNamedDataSlot("Profile");
		Thread.FreeNamedDataSlot("HasActions");
		Thread.FreeNamedDataSlot("Entity");
	}

	private void UpdateAttributeOnField(XmlDocument xmlDoc, string attributeName, string attributeValue)
	{
		XmlElement documentElement = xmlDoc.DocumentElement;
		XmlAttribute xmlAttribute = documentElement.Attributes[attributeName];
		if (xmlAttribute == null)
		{
			xmlAttribute = xmlDoc.CreateAttribute(attributeName);
		}
		xmlAttribute.Value = attributeValue;
		documentElement.Attributes.Append(xmlAttribute);
	}

	private void AddAttributeFromThreadOrList(XmlDocument xmlDoc, string propName)
	{
		UpdateAttributeOnField(xmlDoc, propName, GetPropertyValueFromThreadOrList(propName));
	}

	private string AddNeededSecondaryFields(string wssNames, string[] oldNames, string[] newNames, SPAddFieldOptions op)
	{
		string[] array = SplitSecondaryFieldNames(wssNames);
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < newNames.Length; i++)
		{
			string text = null;
			bool flag = false;
			for (int j = 0; j < oldNames.Length; j++)
			{
				if (oldNames[j] == newNames[i])
				{
					text = array[j];
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				text = CreateSpFieldForBdcType(newNames[i], hidden: false, readOnly: true, idField: false, op);
				if (text == null)
				{
					continue;
				}
			}
			arrayList.Add(text);
		}
		string[] array2 = new string[arrayList.Count];
		int num = 0;
		foreach (string item in arrayList)
		{
			array2[num++] = item;
		}
		return JoinSecondaryFieldNames(array2);
	}

	private void DeleteUnneededSecondaryFields(string wssNames, string[] oldNames, string[] newNames)
	{
		if (string.IsNullOrEmpty(wssNames))
		{
			return;
		}
		string[] array = SplitSecondaryFieldNames(wssNames);
		for (int i = 0; i < oldNames.Length; i++)
		{
			bool flag = false;
			for (int j = 0; j < newNames.Length; j++)
			{
				if (newNames[j] == oldNames[i])
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				DeleteAuxiliaryField(array[i]);
			}
		}
	}

	private void DeleteAuxiliaryField(string fieldName)
	{
		ULS.SendTraceTag(892498025u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "BusinessDataField::DeleteAuxiliaryField is about to delete field " + fieldName);
		try
		{
			SPField fieldByInternalName = m_Fields.GetFieldByInternalName(fieldName);
			string schemaXml = fieldByInternalName.SchemaXml;
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			UpdateAttributeOnField(xmlDocument, "Hidden", "FALSE");
			UpdateAttributeOnField(xmlDocument, "ReadOnly", "FALSE");
			fieldByInternalName.SchemaXml = xmlDocument.OuterXml;
			base.ParentList.Fields.Delete(fieldName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(892498026u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Exception in BusinessDataField while deleting auxiliary field: " + ex.ToString());
		}
	}

	private string CreateIdField(SPAddFieldOptions op)
	{
		string propertyValueFromThreadOrList = GetPropertyValueFromThreadOrList("EntityName");
		string propertyValueFromThreadOrList2 = GetPropertyValueFromThreadOrList("EntityNamespace");
		if (string.IsNullOrEmpty(propertyValueFromThreadOrList) || string.IsNullOrEmpty(propertyValueFromThreadOrList2))
		{
			throw new BusinessDataListConfigurationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "Exception_BusinessDataField_cs1"));
		}
		return CreateSpFieldForBdcType(propertyValueFromThreadOrList + "_ID", hidden: true, readOnly: true, idField: true, op);
	}

	private bool IsWssTypeNumber(Type dotNetType)
	{
		bool result = false;
		if (dotNetType.Equals(typeof(byte)) || dotNetType.Equals(typeof(byte?)) || dotNetType.Equals(typeof(sbyte)) || dotNetType.Equals(typeof(sbyte?)) || dotNetType.Equals(typeof(decimal)) || dotNetType.Equals(typeof(decimal?)) || dotNetType.Equals(typeof(double)) || dotNetType.Equals(typeof(double?)) || dotNetType.Equals(typeof(float)) || dotNetType.Equals(typeof(float?)) || dotNetType.Equals(typeof(short)) || dotNetType.Equals(typeof(short?)) || dotNetType.Equals(typeof(int)) || dotNetType.Equals(typeof(int?)) || dotNetType.Equals(typeof(long)) || dotNetType.Equals(typeof(long?)) || dotNetType.Equals(typeof(ushort)) || dotNetType.Equals(typeof(ushort?)) || dotNetType.Equals(typeof(uint)) || dotNetType.Equals(typeof(uint?)) || dotNetType.Equals(typeof(ulong)) || dotNetType.Equals(typeof(ulong?)))
		{
			result = true;
		}
		return result;
	}

	private string GetWssTypeForBdcType(ITypeDescriptor typeDescriptor)
	{
		string result = "Note";
		Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
		if (IsWssTypeNumber(dotNetType))
		{
			result = "Number";
		}
		else if (dotNetType.Equals(typeof(bool)) || dotNetType.Equals(typeof(bool?)))
		{
			result = "Boolean";
		}
		else if (dotNetType.Equals(typeof(char)) || dotNetType.Equals(typeof(char?)) || dotNetType.Equals(typeof(Guid)) || dotNetType.Equals(typeof(Guid?)))
		{
			result = "Text";
		}
		return result;
	}

	private string CreateSpFieldForBdcType(string bdcName, bool hidden, bool readOnly, bool idField, SPAddFieldOptions op)
	{
		ITypeDescriptor val = null;
		string text = bdcName;
		string attributeValue = bdcName;
		if (!idField)
		{
			foreach (IField item in (IEnumerable<IField>)BdcFields)
			{
				if (item.Name == bdcName)
				{
					val = item.TypeDescriptor;
					attributeValue = ((IMetadataStruct)val).Name;
				}
			}
			text = base.Title + ": ";
			text = ((!((IMetadataObject)val).ContainsLocalizedDisplayName()) ? (text + ((IMetadataObject)val).GetDefaultDisplayName()) : (text + ((IMetadataObject)val).GetLocalizedDisplayName()));
		}
		if (text.Length > 255)
		{
			ULS.SendTraceTag(1702000183u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "BusinessDataField::CreateSpFieldForBdcType field creation failed because it is too long: " + text);
			return null;
		}
		ULS.SendTraceTag(892498028u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "BusinessDataField::CreateSpFieldForBdcType is about to create field " + text);
		string typeName = "Note";
		if (!idField)
		{
			typeName = GetWssTypeForBdcType(val);
		}
		SPField sPField = m_Fields.CreateNewField(typeName, text);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(sPField.SchemaXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		if (hidden)
		{
			UpdateAttributeOnField(xmlDocument, "Hidden", "TRUE");
		}
		if (readOnly)
		{
			UpdateAttributeOnField(xmlDocument, "ReadOnly", "TRUE");
		}
		UpdateAttributeOnField(xmlDocument, "BdcField", attributeValue);
		bool addToDefaultView = !hidden && IsInDefaultView();
		if (idField)
		{
			op &= ~SPAddFieldOptions.AddFieldToDefaultView;
		}
		return m_Fields.AddFieldAsXml(xmlDocument.OuterXml, addToDefaultView, op);
	}

	private void PerformUpgradeCheck()
	{
		if (upgradeCheckAttempted)
		{
			return;
		}
		upgradeCheckAttempted = true;
		if (!string.IsNullOrEmpty(GetProperty("EntityNamespace")) || !string.IsNullOrEmpty(GetProperty("EntityName")) || MetadataCatalog == null)
		{
			return;
		}
		o12EntityName = GetPropertyValueFromThreadOrList("Entity");
		if (string.IsNullOrEmpty(o12EntityName))
		{
			return;
		}
		ULS.SendTraceTag(946745709u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Business Data field upgrade : starting upgrade of field with entity name \"{0}\".", o12EntityName);
		bool flag = false;
		INamespacedEntityDictionaryDictionary entities = MetadataCatalog.GetEntities(o12EntityName);
		if (entities != null)
		{
			for (int i = 0; i < ((IReadOnlyCollection<KeyValuePair<string, INamedEntityDictionary>>)(object)entities).Count; i++)
			{
				if (flag)
				{
					break;
				}
				INamedEntityDictionary value = ((IReadOnlyCollection<KeyValuePair<string, INamedEntityDictionary>>)(object)entities)[i].Value;
				if (value == null)
				{
					continue;
				}
				for (int j = 0; j < ((IReadOnlyCollection<KeyValuePair<string, IEntity>>)(object)value).Count; j++)
				{
					if (((IReadOnlyCollection<KeyValuePair<string, IEntity>>)(object)value)[j].Key == o12EntityName && TryFindLobSystemInstance(MetadataCatalog, ((IReadOnlyCollection<KeyValuePair<string, INamedEntityDictionary>>)(object)entities)[i].Key, o12EntityName, SystemInstanceName))
					{
						flag = true;
						entityName = o12EntityName;
						entityNamespace = ((IReadOnlyCollection<KeyValuePair<string, INamedEntityDictionary>>)(object)entities)[i].Key;
						if (!string.IsNullOrEmpty(Profile))
						{
							Profile = BdcClientUtil.BuildActionRedirectorUrl(entityNamespace, entityName, SystemInstanceName, null, null, prepareForItemId: true);
						}
						SetPropertyOnThread("EntityNamespace", entityNamespace);
						SetFieldAttributeValue("EntityNamespace", entityNamespace);
						SetPropertyOnThread("EntityName", entityName);
						SetFieldAttributeValue("EntityName", entityName);
						ULS.SendTraceTag(946745710u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Business Data field upgrade : matched entity \"{0}\" to namespace \"{1}\".", entityName, entityNamespace);
					}
				}
			}
		}
		try
		{
			SetSecondaryFieldsNames(O12SplitSecondaryFieldNames(GetProperty("SecondaryFieldBdcNames")));
			SetFieldAttributeValue("SecondaryFieldBdcNames", GetPropertyFromThread("SecondaryFieldBdcNames"));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946745711u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Business Data field upgrade : failed to upgrade the secondary BDC fileds.\n{0}", ex.ToString());
			throw;
		}
		try
		{
			SetPropertyOnThread("SecondaryFieldWssNames", JoinSecondaryFieldNames(O12SplitSecondaryFieldNames(GetProperty("SecondaryFieldWssNames"))));
			SetFieldAttributeValue("SecondaryFieldWssNames", GetPropertyFromThread("SecondaryFieldWssNames"));
			SetPropertyOnThread("SecondaryFieldsWssStaticNames", JoinSecondaryFieldNames(O12SplitSecondaryFieldNames(GetProperty("SecondaryFieldsWssStaticNames"))));
			SetFieldAttributeValue("SecondaryFieldsWssStaticNames", GetPropertyFromThread("SecondaryFieldsWssStaticNames"));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(946745712u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Business Data field upgrade : failed to upgrade the secondary WSS fileds.\n{0}", ex2.ToString());
			throw;
		}
		if (flag)
		{
			SPSecurity.RunWithElevatedPrivileges(PerformUpgrade, this);
		}
		else
		{
			ULS.SendTraceTag(946745713u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Business Data field upgrade : failed to match entity \"{0}\".", o12EntityName);
		}
		ULS.SendTraceTag(946745714u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Business Data field upgrade : ending upgrade of field with entity name \"{0}\".", o12EntityName);
	}

	private static bool TryFindLobSystemInstance(IMetadataCatalog metadataCatalog, string entityNamespace, string entityName, string lobSystemInstanceName)
	{
		bool result = false;
		IEntity entity = BdcClientUtil.GetEntity(metadataCatalog, entityNamespace, entityName);
		if (entity != null)
		{
			result = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)entity).GetLobSystem().GetLobSystemInstances()).ContainsKey(lobSystemInstanceName);
		}
		return result;
	}

	private static void PerformUpgrade(object state)
	{
		try
		{
			SPBusinessDataField sPBusinessDataField = (SPBusinessDataField)state;
			if (!sPBusinessDataField.Fields.ReadOnly)
			{
				SPWeb parentWeb = sPBusinessDataField.Fields.List.ParentWeb;
				bool allowUnsafeUpdates = parentWeb.AllowUnsafeUpdates;
				bool flag = sPBusinessDataField.callbackDone;
				try
				{
					parentWeb.AllowUnsafeUpdates = true;
					sPBusinessDataField.callbackDone = true;
					sPBusinessDataField.Update();
					return;
				}
				finally
				{
					sPBusinessDataField.callbackDone = flag;
					parentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946745715u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Business Data field upgrade : failed to persist the upgraded field metadata.\n{0}", ex.ToString());
			throw;
		}
	}
}
