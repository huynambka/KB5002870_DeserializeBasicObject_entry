using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldMultiChoice", ServerTypeId = "{284C160F-3783-4344-A471-80E032719F26}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldMultiChoice : SPField
{
	private bool m_bChoiceInited;

	private XmlNode m_NodeChoices;

	private StringCollection m_choices = new StringCollection();

	private string m_mappings;

	private string m_mappingsLocalized;

	private string m_listSeparator = ", ";

	private Dictionary<string, object> m_fieldSchema;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	protected XmlNode NodeChoices
	{
		get
		{
			return m_NodeChoices;
		}
		set
		{
			m_NodeChoices = value;
		}
	}

	public override Type FieldValueType => typeof(SPFieldMultiChoiceValue);

	public override object PreviewValueTyped
	{
		get
		{
			SPFieldMultiChoiceValue sPFieldMultiChoiceValue = new SPFieldMultiChoiceValue();
			if (Choices.Count > 0)
			{
				int num = Math.Min(3, Choices.Count);
				for (int i = 0; i < num; i++)
				{
					sPFieldMultiChoiceValue.Add(Choices[i]);
				}
			}
			return sPFieldMultiChoiceValue;
		}
	}

	internal override bool IsMultiValued => true;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new CheckBoxChoiceField();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileMultiChoiceField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileMultiChoiceField();

	[ClientCallable]
	public bool FillInChoice
	{
		get
		{
			return GetFieldBoolValue("FillInChoice");
		}
		set
		{
			SetFieldBoolValue("FillInChoice", value);
		}
	}

	public StringCollection Choices
	{
		get
		{
			InitChoiceCollection();
			return m_choices;
		}
	}

	[ClientCallable(Name = "Choices")]
	internal string[] MultiChoices
	{
		get
		{
			StringCollection choices = Choices;
			string[] array = new string[choices.Count];
			choices.CopyTo(array, 0);
			return array;
		}
		set
		{
			StringCollection stringCollection = new StringCollection();
			if (value != null)
			{
				stringCollection.AddRange(value);
			}
			UpdateChoiceCollection(stringCollection);
		}
	}

	[ClientCallableConstraint(FixedId = "MappingsXML", Type = ClientCallableConstraintType.Custom, Value = "MUST be NULL or XML that is valid according to the schema for MAPPINGDEFINITION specified in [MS-WSSCAML], 2.3.2.12.1.")]
	[ClientCallable]
	public string Mappings
	{
		get
		{
			if (m_mappings == null)
			{
				XmlNodeList childNodes = base.Node.ChildNodes;
				for (int i = 0; i < childNodes.Count; i++)
				{
					if (childNodes.Item(i).Name == "MAPPINGS")
					{
						m_mappings = childNodes.Item(i).OuterXml;
						break;
					}
				}
			}
			return m_mappings;
		}
	}

	internal string MappingsLocalized
	{
		get
		{
			if (m_mappingsLocalized == null)
			{
				XmlNodeList childNodes = base.NodeLocalized.ChildNodes;
				for (int i = 0; i < childNodes.Count; i++)
				{
					if (childNodes.Item(i).Name == "MAPPINGS")
					{
						m_mappingsLocalized = childNodes.Item(i).OuterXml;
						break;
					}
				}
			}
			return m_mappingsLocalized;
		}
	}

	public override bool Sortable => false;

	public override string JSLink
	{
		get
		{
			string jSLink = base.JSLink;
			if (!string.IsNullOrEmpty(jSLink))
			{
				return jSLink;
			}
			if (GetType() == typeof(SPFieldMultiChoice))
			{
				return "clienttemplates.js";
			}
			return string.Empty;
		}
		set
		{
			base.JSLink = value;
		}
	}

	internal SPFieldMultiChoice(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	public SPFieldMultiChoice(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldMultiChoice(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	public void AddChoice(string choice)
	{
		m_choices.Add(choice);
	}

	public void RemoveChoice(string choice)
	{
		m_choices.Remove(choice);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected void InitFieldNodes()
	{
		XmlNodeList childNodes = base.Node.ChildNodes;
		for (int i = 0; i < childNodes.Count; i++)
		{
			if (childNodes.Item(i).Name == "CHOICES")
			{
				NodeChoices = childNodes.Item(i);
				break;
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected void InitChoiceCollection()
	{
		if (m_bChoiceInited)
		{
			return;
		}
		if (NodeChoices == null)
		{
			InitFieldNodes();
		}
		if (NodeChoices == null)
		{
			NodeChoices = base.Node.OwnerDocument.CreateElement("CHOICES");
			base.Node.AppendChild(NodeChoices);
			m_bChoiceInited = true;
			return;
		}
		XmlNodeList childNodes = NodeChoices.ChildNodes;
		for (int i = 0; i < childNodes.Count; i++)
		{
			string innerText = childNodes.Item(i).InnerText;
			m_choices.Add(SPUtility.GetLocalizedString(innerText.Trim(), "core", base.Fields.Web.Language));
		}
		m_bChoiceInited = true;
	}

	internal void UpdateChoiceCollection(StringCollection choices)
	{
		if (NodeChoices == null)
		{
			InitFieldNodes();
		}
		if (NodeChoices == null)
		{
			NodeChoices = base.Node.OwnerDocument.CreateElement("CHOICES");
			base.Node.AppendChild(NodeChoices);
		}
		else
		{
			NodeChoices.RemoveAll();
		}
		m_choices = choices;
		for (int i = 0; i < m_choices.Count; i++)
		{
			XmlNode xmlNode = base.Node.OwnerDocument.CreateElement("CHOICE");
			xmlNode.InnerText = m_choices[i].Trim();
			NodeChoices.AppendChild(xmlNode);
		}
		m_bChoiceInited = true;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected virtual void UpdateInternal()
	{
		InitChoiceCollection();
		NodeChoices.RemoveAll();
		StringEnumerator enumerator = m_choices.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				XmlNode xmlNode = base.Node.OwnerDocument.CreateElement("CHOICE");
				xmlNode.InnerText = current;
				NodeChoices.AppendChild(xmlNode);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	public override void Update()
	{
		UpdateInternal();
		base.Update();
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		return new SPFieldMultiChoiceValue(value);
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		SPFieldMultiChoiceValue sPFieldMultiChoiceValue = value as SPFieldMultiChoiceValue;
		if (sPFieldMultiChoiceValue == null)
		{
			sPFieldMultiChoiceValue = new SPFieldMultiChoiceValue((string)value);
		}
		StringBuilder stringBuilder = new StringBuilder(255);
		for (int i = 0; i < sPFieldMultiChoiceValue.Count; i++)
		{
			string value2 = sPFieldMultiChoiceValue[i];
			if (!string.IsNullOrEmpty(value2))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(m_listSeparator);
				}
				stringBuilder.Append(value2);
			}
		}
		return stringBuilder.ToString();
	}

	public override string GetFieldValueAsHtml(object value)
	{
		if (base.IsXLVWPRendering)
		{
			return GetFieldValueAsText(value);
		}
		return base.GetFieldValueAsHtml(value);
	}

	internal override bool IsOperationSupported(SPDataCompOp op)
	{
		if (op != SPDataCompOp.IsNull)
		{
			return op == SPDataCompOp.IsNotNull;
		}
		return true;
	}

	public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
	{
		if (m_fieldSchema == null)
		{
			m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
			m_fieldSchema["FillInChoice"] = FillInChoice;
			m_fieldSchema["MultiChoices"] = MultiChoices;
		}
		return m_fieldSchema;
	}

	public override object ValidateAndParseValue(SPListItem item, string value)
	{
		CheckRequiredValue(value);
		if (SPUtility.InvalidLengthForDocumentLibrary(base.ParentList, value))
		{
			throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "InputLengthGreaterThanMaxLength", 255L));
		}
		return ParseValue(item, value);
	}

	public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
	{
		if (item == null || mode == SPControlMode.Invalid)
		{
			return string.Empty;
		}
		m_listSeparator = "; ";
		object obj = null;
		obj = mode switch
		{
			SPControlMode.Display => GetFieldValueAsText(item[base.InternalName]), 
			SPControlMode.Edit => item[base.InternalName], 
			_ => DefaultValueTyped, 
		};
		if (obj != null)
		{
			return obj;
		}
		return string.Empty;
	}

	public override string RenderFieldValueAsJson(object value)
	{
		if (value == null)
		{
			return JSonString(string.Empty);
		}
		SPFieldMultiChoiceValue sPFieldMultiChoiceValue = value as SPFieldMultiChoiceValue;
		if (sPFieldMultiChoiceValue == null)
		{
			sPFieldMultiChoiceValue = new SPFieldMultiChoiceValue((string)value);
		}
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		for (int i = 0; i < sPFieldMultiChoiceValue.Count; i++)
		{
			string text = sPFieldMultiChoiceValue[i];
			if (!string.IsNullOrEmpty(text))
			{
				if (stringBuilder.Length > 0 && !flag)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(JSonString(text));
				flag = false;
			}
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
