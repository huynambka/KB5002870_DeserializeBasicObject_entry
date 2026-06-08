using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001446 RID: 5190
	[ClientCallableType(Name = "PropertyValues", ServerTypeId = "3973524d-2d5a-4683-aa39-38a2acc6e63c", ExpandoFieldsPropertyName = "FieldNames", GetExpandoFieldValueMethodName = "GetFieldValue", SampleUrl = "{apiroot}/web/AllProperties")]
	internal abstract class SPPropertyValues
	{
		// Token: 0x17003FA7 RID: 16295
		// (get) Token: 0x0600D160 RID: 53600
		internal abstract string[] FieldNames { get; }

		// Token: 0x0600D161 RID: 53601
		internal abstract object GetFieldValue(string fieldName);

		// Token: 0x0600D162 RID: 53602
		[ClientCallableMethod(Internal = true, SetExpandoFieldValueIndexer = true)]
		internal abstract void SetFieldValue(string fieldName, object value);
	}
}
