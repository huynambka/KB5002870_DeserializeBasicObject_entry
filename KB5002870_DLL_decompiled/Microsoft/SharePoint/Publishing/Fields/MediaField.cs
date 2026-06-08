using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MediaField : SPFieldMultiLineText
{
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl val = (BaseFieldControl)(object)new MediaFieldControl();
			((FieldMetadata)val).FieldName = ((SPField)this).InternalName;
			return val;
		}
	}

	public override Type FieldValueType => typeof(MediaFieldValue);

	public MediaField(SPFieldCollection fields, string typeName)
		: base(fields, typeName)
	{
	}

	public MediaField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
		((SPFieldMultiLineText)this).RichText = true;
		((SPFieldMultiLineText)this).SetRichTextMode((SPRichTextMode)1);
	}

	public override object GetFieldValue(string value)
	{
		return MediaFieldValue.FromString(value);
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value is MediaFieldValue mediaFieldValue)
		{
			return ((SPField)this).GetFieldValueAsHtml((object)mediaFieldValue);
		}
		return string.Empty;
	}

	public override string GetFieldValueAsHtml(object value)
	{
		if (value is MediaFieldValue mediaFieldValue)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = !string.IsNullOrEmpty(mediaFieldValue.Title);
			if (flag)
			{
				stringBuilder.Append(((SPField)this).Title);
			}
			if (!string.IsNullOrEmpty(mediaFieldValue.MediaSource))
			{
				stringBuilder.Append(' ');
				if (flag)
				{
					stringBuilder.Append('(');
				}
				stringBuilder.Append(mediaFieldValue.MediaSource);
				if (flag)
				{
					stringBuilder.Append(')');
				}
			}
			return stringBuilder.ToString();
		}
		return string.Empty;
	}
}
