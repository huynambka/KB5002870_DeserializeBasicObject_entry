using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

internal interface IMetadataObjectCollectionBody : ITxObjectBody
{
	IEnumerable<MetadataObject> AllObjects { get; }
}
