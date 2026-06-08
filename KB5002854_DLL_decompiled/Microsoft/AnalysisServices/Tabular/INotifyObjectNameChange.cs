namespace Microsoft.AnalysisServices.Tabular;

internal interface INotifyObjectNameChange
{
	void NotifyNameChanging(NamedMetadataObject obj, string newName);

	void NotifyNameChanged(NamedMetadataObject obj, string oldName);
}
