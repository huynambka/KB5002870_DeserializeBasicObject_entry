using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BusinessDataField : SPFieldText
{
	internal const string SystemInstanceFieldPropName = "SystemInstance";

	internal const string SecondaryFieldWssNamesFieldPropName = "SecondaryFieldWssNames";

	internal const string SecondaryFieldBdcNamesFieldPropName = "SecondaryFieldBdcNames";

	internal const string IdFieldFieldPropName = "IdField";

	internal const string RelatedFieldFieldPropName = "RelatedField";

	internal const string BdcFieldFieldPropName = "BdcField";

	internal const string EntityFieldPropName = "Entity";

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

	private FieldCollection bdcFields;

	private string systemInstanceName;

	private string entityName;

	private string bdcFieldName;

	private string[] secondaryFieldsNames;

	private string profile;

	private XmlDocument m_schemaXmlDoc;

	internal FieldCollection BdcFields
	{
		get
		{
			if (bdcFields == null)
			{
				systemInstanceName = GetPropertyValueFromThreadOrList("SystemInstance");
				entityName = GetPropertyValueFromThreadOrList("Entity");
				LobSystem lobSystem = ApplicationRegistry.GetLobSystemInstanceByName(SystemInstanceName).GetLobSystem();
				Entity entity = lobSystem.GetEntities()[EntityName];
				return entity.GetSpecificFinderView().Fields;
			}
			return bdcFields;
		}
	}

	public string SystemInstanceName
	{
		get
		{
			if (systemInstanceName == null)
			{
				systemInstanceName = ((SPField)this).GetProperty("SystemInstance");
			}
			return systemInstanceName;
		}
		set
		{
			systemInstanceName = value;
			SetPropertyOnThread("SystemInstance", value.ToString(CultureInfo.InvariantCulture));
		}
	}

	public string EntityName
	{
		get
		{
			if (entityName == null)
			{
				entityName = ((SPField)this).GetProperty("Entity");
			}
			return entityName;
		}
		set
		{
			entityName = value;
			SetPropertyOnThread("Entity", value.ToString(CultureInfo.InvariantCulture));
		}
	}

	public string BdcFieldName
	{
		get
		{
			if (bdcFieldName == null)
			{
				bdcFieldName = ((SPField)this).GetProperty("BdcField");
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
				profile = ((SPField)this).GetProperty("Profile");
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
			string property = ((SPField)this).GetProperty("HasActions");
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
				ULS.SendTraceTag(925989234u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "FormatException when getting the HasActions flag from the list field");
				throw new BusinessDataListConfigurationException(StringResourceManager.GetString((LocStringId)7289));
			}
		}
		set
		{
			SetPropertyOnThread("HasActions", value.ToString());
		}
	}

	private XmlDocument SchemaXmlDoc
	{
		get
		{
			if (m_schemaXmlDoc == null)
			{
				string schemaXml = ((SPField)this).SchemaXml;
				m_schemaXmlDoc = new XmlDocument();
				using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				m_schemaXmlDoc.Load(xmlTextReader);
			}
			return m_schemaXmlDoc;
		}
	}

	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl val = (BaseFieldControl)(object)new BusinessDataFieldControl();
			((FieldMetadata)val).FieldName = ((SPField)this).InternalName;
			return val;
		}
	}

	public BusinessDataField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
		m_Fields = fields;
	}

	public BusinessDataField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
		m_Fields = fields;
	}

	public string[] GetSecondaryFieldsNames()
	{
		if (secondaryFieldsNames == null)
		{
			string property = ((SPField)this).GetProperty("SecondaryFieldBdcNames");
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
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(925989235u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BusinessDataField::OnAdded called on field " + ((SPField)this).InternalName);
		if (!callbackDone)
		{
			callbackDone = true;
			string idFieldInternalName = CreateIdField(op);
			if (secondaryFieldsNames == null)
			{
				string propertyValueFromThreadOrList = GetPropertyValueFromThreadOrList("SecondaryFieldBdcNames");
				secondaryFieldsNames = SplitSecondaryFieldNames(propertyValueFromThreadOrList);
			}
			string secondaryFieldsInternalNames = AddNeededSecondaryFields("", new string[0], secondaryFieldsNames, op);
			((SPField)this).SchemaXml = ConstructPrimaryFieldXml(idFieldInternalName, secondaryFieldsInternalNames, op);
			CleanThreadLocalStorage();
		}
	}

	public override void OnUpdated()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(925989236u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BusinessDataField::OnUpdated called");
		if (!callbackDone)
		{
			string property = ((SPField)this).GetProperty("RelatedField");
			if (property != null)
			{
				string property2 = ((SPField)this).GetProperty("SecondaryFieldWssNames");
				string[] newNames = SplitSecondaryFieldNames(GetPropertyFromThread("SecondaryFieldBdcNames"));
				string[] oldNames = SplitSecondaryFieldNames(((SPField)this).GetProperty("SecondaryFieldBdcNames"));
				SPAddFieldOptions op = (SPAddFieldOptions)Enum.Parse(typeof(SPAddFieldOptions), ((SPField)this).GetProperty("AddFieldOption"), ignoreCase: true);
				DeleteUnneededSecondaryFields(property2, oldNames, newNames);
				string secondaryFieldsInternalNames = AddNeededSecondaryFields(property2, oldNames, newNames, op);
				callbackDone = true;
				((SPField)this).SchemaXml = ConstructPrimaryFieldXml(property, secondaryFieldsInternalNames, op);
				CleanThreadLocalStorage();
			}
		}
	}

	private bool IsInDefaultView()
	{
		SPView defaultView = m_Fields.List.DefaultView;
		return defaultView.ViewFields.Exists(((SPField)this).InternalName);
	}

	private string ConstructPrimaryFieldXml(string idFieldInternalName, string secondaryFieldsInternalNames, SPAddFieldOptions op)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		XmlDocument schemaXmlDoc = SchemaXmlDoc;
		AddAttributeFromThread(schemaXmlDoc, "SystemInstance");
		AddAttributeFromThread(schemaXmlDoc, "Entity");
		AddAttributeFromThread(schemaXmlDoc, "BdcField");
		AddAttributeFromThread(schemaXmlDoc, "Profile");
		AddAttributeFromThread(schemaXmlDoc, "HasActions");
		AddAttributeFromThread(schemaXmlDoc, "SecondaryFieldBdcNames");
		UpdateAttributeOnField(schemaXmlDoc, "RelatedField", idFieldInternalName);
		UpdateAttributeOnField(schemaXmlDoc, "SecondaryFieldWssNames", secondaryFieldsInternalNames);
		UpdateAttributeOnField(schemaXmlDoc, "RelatedFieldBDCField", GetPropertyValueFromThreadOrList("IdField"));
		UpdateFieldStaticNames(schemaXmlDoc, "RelatedFieldWssStaticName", idFieldInternalName);
		UpdateFieldStaticNames(schemaXmlDoc, "SecondaryFieldsWssStaticNames", secondaryFieldsInternalNames);
		UpdateAttributeOnField(schemaXmlDoc, "AddFieldOption", ((object)op).ToString());
		return schemaXmlDoc.OuterXml;
	}

	private void UpdateFieldStaticNames(XmlDocument xmlDoc, string attributeName, string fields)
	{
		string[] array = SplitSecondaryFieldNames(fields);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			if (i != 0)
			{
				stringBuilder.Append(":");
			}
			stringBuilder.Append(m_Fields.GetFieldByInternalName(array[i]).StaticName);
		}
		UpdateAttributeOnField(xmlDoc, attributeName, stringBuilder.ToString());
	}

	public override void OnDeleting()
	{
		ULS.SendTraceTag(925989237u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BusinessDataField::OnDeleting called");
		if (!callbackDone)
		{
			callbackDone = true;
			string property = ((SPField)this).GetProperty("SecondaryFieldWssNames");
			string[] oldNames = SplitSecondaryFieldNames(((SPField)this).GetProperty("SecondaryFieldBdcNames"));
			DeleteAuxiliaryField(((SPField)this).RelatedField);
			DeleteUnneededSecondaryFields(property, oldNames, new string[0]);
		}
	}

	private string[] SplitSecondaryFieldNames(string namesString)
	{
		if (string.IsNullOrEmpty(namesString))
		{
			return new string[0];
		}
		string[] array = namesString.Split(':');
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			array2[i] = HttpUtility.UrlDecode(array[i]);
		}
		return array2;
	}

	private string JoinSecondaryFieldNames(string[] nameArray)
	{
		for (int i = 0; i < nameArray.Length; i = checked(i + 1))
		{
			nameArray[i] = HttpUtility.UrlEncode(nameArray[i]);
		}
		return string.Join(":", nameArray);
	}

	private void SetPropertyOnThread(string propName, string value)
	{
		LocalDataStoreSlot namedDataSlot = Thread.GetNamedDataSlot(propName);
		Thread.SetData(namedDataSlot, value);
	}

	private string GetPropertyValueFromThreadOrList(string propName)
	{
		string text = GetPropertyFromThread(propName);
		if (string.IsNullOrEmpty(text))
		{
			text = ((SPField)this).GetProperty(propName);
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
		Thread.FreeNamedDataSlot("Entity");
		Thread.FreeNamedDataSlot("Profile");
		Thread.FreeNamedDataSlot("HasActions");
		Thread.FreeNamedDataSlot("SystemInstance");
		Thread.FreeNamedDataSlot("SystemInstance");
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

	private void AddAttributeFromThread(XmlDocument xmlDoc, string propName)
	{
		UpdateAttributeOnField(xmlDoc, propName, GetPropertyFromThread(propName));
	}

	private string AddNeededSecondaryFields(string wssNames, string[] oldNames, string[] newNames, SPAddFieldOptions op)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		string[] array = wssNames.Split(':');
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			for (int i = 0; i < newNames.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(":");
				}
				string value = null;
				bool flag = false;
				for (int j = 0; j < oldNames.Length; j++)
				{
					if (oldNames[j] == newNames[i])
					{
						value = array[j];
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					value = CreateSpFieldForBdcType(newNames[i], hidden: false, readOnly: true, idField: false, op);
				}
				stringBuilder.Append(value);
			}
			return stringBuilder.ToString();
		}
	}

	private void DeleteUnneededSecondaryFields(string wssNames, string[] oldNames, string[] newNames)
	{
		if (string.IsNullOrEmpty(wssNames))
		{
			return;
		}
		string[] array = wssNames.Split(':');
		checked
		{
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
	}

	private void DeleteAuxiliaryField(string fieldName)
	{
		ULS.SendTraceTag(925989238u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BusinessDataField::DeleteAuxiliaryField is about to delete field " + fieldName);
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
			((SPField)this).ParentList.Fields.Delete(fieldName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(925989239u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in BusinessDataField while deleting auxiliary field: " + ex.ToString());
		}
	}

	private string CreateIdField(SPAddFieldOptions op)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		string propertyValueFromThreadOrList = GetPropertyValueFromThreadOrList("Entity");
		if (string.IsNullOrEmpty(propertyValueFromThreadOrList))
		{
			throw new BusinessDataListConfigurationException(StringResourceManager.GetString((LocStringId)7290));
		}
		return CreateSpFieldForBdcType(propertyValueFromThreadOrList + "_ID", hidden: true, readOnly: true, idField: true, op);
	}

	private string CreateSpFieldForBdcType(string bdcName, bool hidden, bool readOnly, bool idField, SPAddFieldOptions op)
	{
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		TypeDescriptor typeDescriptor = null;
		string text = bdcName;
		string attributeValue = bdcName;
		if (!idField)
		{
			foreach (Field bdcField in BdcFields)
			{
				if (bdcField.Name == bdcName)
				{
					typeDescriptor = bdcField.TypeDescriptor;
					attributeValue = typeDescriptor.Name;
				}
			}
			text = ((SPField)this).Title + ": ";
			text = ((!typeDescriptor.ContainsLocalizedDisplayName()) ? (text + typeDescriptor.GetDefaultDisplayName()) : (text + typeDescriptor.GetLocalizedDisplayName()));
		}
		ULS.SendTraceTag(925989240u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BusinessDataField::CreateSpFieldForBdcType is about to create field " + text);
		string text2 = "Text";
		if (!idField)
		{
			if ("System.Byte" == typeDescriptor.InterpretedTypeName || "System.SByte" == typeDescriptor.InterpretedTypeName || "System.Decimal" == typeDescriptor.InterpretedTypeName || "System.Double" == typeDescriptor.InterpretedTypeName || "System.Single" == typeDescriptor.InterpretedTypeName || "System.Int16" == typeDescriptor.InterpretedTypeName || "System.Int32" == typeDescriptor.InterpretedTypeName || "System.Int64" == typeDescriptor.InterpretedTypeName || "System.UInt16" == typeDescriptor.InterpretedTypeName || "System.UInt32" == typeDescriptor.InterpretedTypeName || "System.UInt64" == typeDescriptor.InterpretedTypeName)
			{
				text2 = "Number";
			}
			else if ("System.Boolean" == typeDescriptor.InterpretedTypeName)
			{
				text2 = "Boolean";
			}
		}
		SPField val = m_Fields.CreateNewField(text2, text);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(val.SchemaXml)))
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
		bool flag = !hidden && IsInDefaultView();
		if (idField)
		{
			op = (SPAddFieldOptions)(op & -17);
		}
		return m_Fields.AddFieldAsXml(xmlDocument.OuterXml, flag, op);
	}
}
