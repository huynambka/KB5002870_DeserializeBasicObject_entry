namespace Microsoft.Office.Server.Search.Administration;

internal sealed class ManagedPropertyOverride
{
	internal int ManagedPropertyPid { get; set; }

	internal int SchemaId { get; set; }

	internal bool MappingsOverridden { get; set; }

	internal bool AliasesOverridden { get; set; }

	internal bool TokenNormalization { get; set; }

	internal string ExtraProperties { get; set; }

	internal int EntityExtractorBitMap { get; set; }
}
