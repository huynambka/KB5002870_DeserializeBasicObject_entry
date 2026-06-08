using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class FieldLookupPropertyNames
{
	public const string AllowMultipleValues = "AllowMultipleValues";

	public const string DependentLookupInternalNames = "DependentLookupInternalNames";

	public const string IsDependentLookup = "IsDependentLookup";

	public const string IsRelationship = "IsRelationship";

	public const string LookupField = "LookupField";

	public const string LookupList = "LookupList";

	public const string LookupWebId = "LookupWebId";

	public const string PrimaryFieldId = "PrimaryFieldId";

	public const string RelationshipDeleteBehavior = "RelationshipDeleteBehavior";

	public const string UnlimitedLengthInDocumentLibrary = "UnlimitedLengthInDocumentLibrary";
}
