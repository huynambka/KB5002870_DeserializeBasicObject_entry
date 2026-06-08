using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal interface ITabularDataModelingObject<TOMObject> where TOMObject : MetadataObject
{
	TOMObject Object { get; }

	string Name { get; }

	void RefreshFromMetadata();
}
