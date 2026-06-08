namespace Microsoft.AnalysisServices.Tabular.DataRefresh;

internal interface IObjectOverride
{
	ObjectType ObjectType { get; }

	MetadataObject OriginalObject { get; }

	ObjectPath OriginalObjectPath { get; }

	MetadataObject ReplacementObject { get; }

	bool TryResolveOriginalObjectPath(Model model);
}
