namespace Microsoft.AnalysisServices.Turtle;

public sealed class TablePermissionExtendedMetadataCollection : NamedObjectCollection<TablePermission, ExtendedMetadata>
{
	internal TablePermissionExtendedMetadataCollection(TablePermission parent)
		: base(parent)
	{
	}
}
