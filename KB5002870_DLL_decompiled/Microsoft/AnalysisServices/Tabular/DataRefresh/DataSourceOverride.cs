namespace Microsoft.AnalysisServices.Tabular.DataRefresh;

public abstract class DataSourceOverride : IObjectOverride
{
	ObjectType IObjectOverride.ObjectType => ObjectType.DataSource;

	MetadataObject IObjectOverride.OriginalObject => GetOriginalObject();

	ObjectPath IObjectOverride.OriginalObjectPath => GetOriginalObjectPath();

	MetadataObject IObjectOverride.ReplacementObject => GetReplacementObject();

	internal DataSourceOverride()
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
