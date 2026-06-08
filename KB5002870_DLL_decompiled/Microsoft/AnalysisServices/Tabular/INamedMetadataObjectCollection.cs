namespace Microsoft.AnalysisServices.Tabular;

internal interface INamedMetadataObjectCollection : IMetadataObjectCollection, INotifyObjectIdChange, ITxObject, INotifyObjectNameChange
{
	MetadataObject Find(string name);

	void Remove(string name);

	void UpdateCultureInfo(string culture, string collation);

	bool CanUpdateCultureInfo(string culture, string collation);

	bool IsCultureInfoChanged(string culture, string collation);
}
