using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "PropertyValues", ServerTypeId = "3973524d-2d5a-4683-aa39-38a2acc6e63c", ExpandoFieldsPropertyName = "FieldNames", GetExpandoFieldValueMethodName = "GetFieldValue", SampleUrl = "{apiroot}/web/AllProperties")]
internal abstract class SPPropertyValues
{
	internal abstract string[] FieldNames { get; }

	internal abstract object GetFieldValue(string fieldName);

	[ClientCallableMethod(Internal = true, SetExpandoFieldValueIndexer = true)]
	internal abstract void SetFieldValue(string fieldName, object value);
}
