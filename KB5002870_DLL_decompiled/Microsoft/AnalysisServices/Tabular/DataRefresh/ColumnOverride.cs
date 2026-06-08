namespace Microsoft.AnalysisServices.Tabular.DataRefresh;

public abstract class ColumnOverride : IObjectOverride
{
	ObjectType IObjectOverride.ObjectType => ObjectType.Column;

	MetadataObject IObjectOverride.OriginalObject => GetOriginalObject();

	ObjectPath IObjectOverride.OriginalObjectPath => GetOriginalObjectPath();

	MetadataObject IObjectOverride.ReplacementObject => GetReplacementObject();

	internal ColumnOverride()
	{
	}

	internal abstract MetadataObject GetOriginalObject();

	internal abstract ObjectPath GetOriginalObjectPath();

	internal abstract MetadataObject GetReplacementObject();

	internal abstract bool TryResolveOriginalObjectPath(Model model);

	bool IObjectOverride.TryResolveOriginalObjectPath(Model model)
	{
		return TryResolveOriginalObjectPath(model);
	}
}
