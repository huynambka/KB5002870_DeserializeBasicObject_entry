using System;

namespace Microsoft.SharePoint.Publishing;

internal struct FieldMetaData
{
	public Guid id;

	public string title;

	public string internalName;

	public SPFieldType type;

	public string guidAsString;

	public bool containsAllFields;
}
