using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

internal interface IMetadataObjectCollection : INotifyObjectIdChange, ITxObject
{
	ObjectType ItemType { get; }

	MetadataObject Owner { get; }

	IEnumerable<MetadataObject> GetObjects();

	void Add(MetadataObject obj);

	void Remove(MetadataObject obj);
}
