using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentTypeIdFieldType : SPFieldMultiColumn
{
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl val = (BaseFieldControl)(object)new ContentTypeIdField();
			((FieldMetadata)val).FieldName = ((SPField)this).InternalName;
			return val;
		}
	}

	public ContentTypeIdFieldType(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public ContentTypeIdFieldType(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		return new ContentTypeIdFieldValue(value);
	}

	public override string GetValidatedString(object value)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		ContentTypeIdFieldValue contentTypeIdFieldValue = value as ContentTypeIdFieldValue;
		if (((SPField)this).Required && (contentTypeIdFieldValue == null || contentTypeIdFieldValue.IsEmpty))
		{
			throw new SPFieldValidationException(SPResource.GetString("MissingRequiredField", new object[0]));
		}
		if (contentTypeIdFieldValue == null)
		{
			return string.Empty;
		}
		return ((object)contentTypeIdFieldValue).ToString();
	}
}
