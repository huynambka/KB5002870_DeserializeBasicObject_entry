using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ImageField : BaseRichFieldType
{
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			RichImageField richImageField = new RichImageField();
			((FieldMetadata)richImageField).FieldName = ((SPField)this).InternalName;
			return (BaseFieldControl)(object)richImageField;
		}
	}

	public override object PreviewValueTyped
	{
		get
		{
			ImageFieldValue imageFieldValue = new ImageFieldValue();
			imageFieldValue.ImageUrl = "/_layouts/images/home.gif";
			return imageFieldValue.ToString();
		}
	}

	public override Type FieldValueType => typeof(ImageFieldValue);

	public ImageField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public ImageField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		return new ImageFieldValue(value);
	}

	public override string GetValidatedString(object value)
	{
		if (value == null || string.Empty == value as string)
		{
			return string.Empty;
		}
		if (!(value is ImageFieldValue imageFieldValue))
		{
			return string.Empty;
		}
		return imageFieldValue.ToString();
	}
}
