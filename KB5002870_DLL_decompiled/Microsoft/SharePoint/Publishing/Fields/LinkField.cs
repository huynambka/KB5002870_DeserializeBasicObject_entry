using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LinkField : BaseRichFieldType
{
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			RichLinkField richLinkField = new RichLinkField();
			((FieldMetadata)richLinkField).FieldName = ((SPField)this).InternalName;
			return (BaseFieldControl)(object)richLinkField;
		}
	}

	public override Type FieldValueType => typeof(LinkFieldValue);

	public override object PreviewValueTyped
	{
		get
		{
			LinkFieldValue linkFieldValue = new LinkFieldValue();
			linkFieldValue.NavigateUrl = "http://www.microsoft.com";
			linkFieldValue.Text = Resources.GetFormattedString("PreviewFieldValueLinkField", ((SPField)this).Title);
			return linkFieldValue.ToString();
		}
	}

	public LinkField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public LinkField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		return new LinkFieldValue(value);
	}

	public override string GetValidatedString(object value)
	{
		if (value == null || string.Empty == value as string)
		{
			return string.Empty;
		}
		if (!(value is LinkFieldValue linkFieldValue))
		{
			return string.Empty;
		}
		return linkFieldValue.ToString();
	}
}
