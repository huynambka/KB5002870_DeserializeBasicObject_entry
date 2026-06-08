using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldChoice", ServerTypeId = "a0b73943-fabc-47d3-b2c8-ec41b1216b1d")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldChoice : SPFieldMultiChoice
{
	private bool m_bChoiceJumpToInited;

	private StringCollection m_choicesJumpTo = new StringCollection();

	private Dictionary<string, object> m_fieldSchema;

	public override Type FieldValueType => typeof(string);

	public override object PreviewValueTyped
	{
		get
		{
			object defaultValueTyped = DefaultValueTyped;
			if (defaultValueTyped != null && defaultValueTyped is string)
			{
				return defaultValueTyped;
			}
			if (base.Choices.Count > 0)
			{
				return base.Choices[0];
			}
			return null;
		}
	}

	internal override bool IsMultiValued => false;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl;
			switch (EditFormat)
			{
			case SPChoiceFormatType.RadioButtons:
				baseFieldControl = new RadioButtonChoiceField();
				break;
			case SPChoiceFormatType.Dropdown:
				baseFieldControl = new DropDownChoiceField();
				break;
			default:
				return null;
			}
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileChoiceField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileChoiceField();

	[ClientCallable]
	public SPChoiceFormatType EditFormat
	{
		get
		{
			string fieldAttributeValue = GetFieldAttributeValue("Format", 16);
			if (fieldAttributeValue != null && fieldAttributeValue != string.Empty)
			{
				return (SPChoiceFormatType)Enum.Parse(SPChoiceFormatType.Dropdown.GetType(), fieldAttributeValue);
			}
			return SPChoiceFormatType.Dropdown;
		}
		set
		{
			SetFieldAttributeValue("Format", Convert.ToString(value));
		}
	}

	public override bool Sortable => GetFieldAttributeValue("Sortable", 34) != "FALSE";

	public StringCollection ChoicesJumpTo
	{
		get
		{
			InitChoiceJumpToCollection();
			return m_choicesJumpTo;
		}
	}

	public string FillinChoiceJumpTo
	{
		get
		{
			return GetFieldAttributeValue("JumpToFillinChoice");
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				SetFieldAttributeValue("JumpToFillinChoice", value);
			}
			else
			{
				RemoveFieldAttributeValue("JumpToFillinChoice");
			}
		}
	}

	public override string JSLink
	{
		get
		{
			string jSLink = base.JSLink;
			if (!string.IsNullOrEmpty(jSLink))
			{
				return jSLink;
			}
			if (GetType() == typeof(SPFieldChoice))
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

	public SPFieldChoice(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldChoice(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldChoice(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	public void AddChoiceJumpTo(string choice)
	{
		m_choicesJumpTo.Add(choice);
	}

	public void RemoveChoiceJumpTo(string choice)
	{
		m_choicesJumpTo.Remove(choice);
	}

	private void InitChoiceJumpToCollection()
	{
		if (m_bChoiceJumpToInited)
		{
			return;
		}
		if (base.NodeChoices == null)
		{
			InitFieldNodes();
		}
		if (base.NodeChoices == null)
		{
			base.NodeChoices = base.Node.OwnerDocument.CreateElement("CHOICES");
			base.Node.AppendChild(base.NodeChoices);
			m_bChoiceJumpToInited = true;
			return;
		}
		XmlNodeList childNodes = base.NodeChoices.ChildNodes;
		for (int i = 0; i < childNodes.Count; i++)
		{
			XmlAttribute xmlAttribute = ((childNodes.Item(i).Attributes != null) ? childNodes.Item(i).Attributes["JumpTo"] : null);
			if (xmlAttribute != null)
			{
				m_choicesJumpTo.Add(xmlAttribute.Value.Trim());
			}
			else
			{
				m_choicesJumpTo.Add(null);
			}
		}
		m_bChoiceJumpToInited = true;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected override void UpdateInternal()
	{
		InitChoiceCollection();
		InitChoiceJumpToCollection();
		base.NodeChoices.RemoveAll();
		int num = 0;
		StringEnumerator enumerator = base.Choices.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				XmlNode xmlNode = base.Node.OwnerDocument.CreateElement("CHOICE");
				xmlNode.InnerText = current;
				if (m_choicesJumpTo.Count > num && !string.IsNullOrEmpty(m_choicesJumpTo[num]))
				{
					XmlAttribute xmlAttribute = base.Node.OwnerDocument.CreateAttribute("JumpTo");
					xmlAttribute.Value = m_choicesJumpTo[num];
					xmlNode.Attributes.Append(xmlAttribute);
				}
				base.NodeChoices.AppendChild(xmlNode);
				num++;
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

	public override object GetFieldValue(string value)
	{
		return value;
	}

	internal override bool IsOperationSupported(SPDataCompOp op)
	{
		if (op != SPDataCompOp.Eq && op != SPDataCompOp.Neq && op != SPDataCompOp.IsNull)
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
			m_fieldSchema["Choices"] = base.Choices;
			m_fieldSchema["FormatType"] = EditFormat;
		}
		return m_fieldSchema;
	}

	public override string RenderFieldValueAsJson(object value)
	{
		return null;
	}
}
