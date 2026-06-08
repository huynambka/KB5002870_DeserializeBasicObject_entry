using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal interface IDataModelingPerspectiveReader
{
	IEnumerable<DataModelingPerspective> Read(DataModelingSandbox sandbox);
}
