using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SummaryLinkField : SPFieldMultiLineText
{
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl val = (BaseFieldControl)(object)new SummaryLinkFieldControl();
			((FieldMetadata)val).FieldName = ((SPField)this).InternalName;
			return val;
		}
	}

	public override Type FieldValueType => typeof(SummaryLinkFieldValue);

	public SummaryLinkField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SummaryLinkField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
		((SPFieldMultiLineText)this).RichText = true;
		((SPFieldMultiLineText)this).SetRichTextMode((SPRichTextMode)1);
	}

	protected override bool HasValue(object value)
	{
		bool result = false;
		if (value != null && value is SummaryLinkFieldValue summaryLinkFieldValue)
		{
			result = checked(summaryLinkFieldValue.SummaryLinks.Count - summaryLinkFieldValue.Groups.Count) > 0;
		}
		return result;
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		return new SummaryLinkFieldValue(value);
	}

	public override string GetFieldValueAsText(object value)
	{
		string result = string.Empty;
		if (value is SummaryLinkFieldValue summaryLinkFieldValue)
		{
			result = summaryLinkFieldValue.GetLinksAsText;
		}
		return result;
	}

	public override string GetFieldValueAsHtml(object value)
	{
		string result = string.Empty;
		if (value is SummaryLinkFieldValue summaryLinkFieldValue)
		{
			result = summaryLinkFieldValue.GetLinksAsHtml;
		}
		return result;
	}

	public override string GetValidatedString(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		return value.ToString();
	}
}
