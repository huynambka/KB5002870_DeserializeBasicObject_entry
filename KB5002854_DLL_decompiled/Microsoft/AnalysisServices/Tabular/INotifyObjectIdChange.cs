namespace Microsoft.AnalysisServices.Tabular;

internal interface INotifyObjectIdChange
{
	void NotifyIdChanging(MetadataObject obj, ObjectId newId);

	void NotifyIdChanged(MetadataObject obj, ObjectId oldId);
}
