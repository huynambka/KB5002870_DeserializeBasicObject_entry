using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

public interface IResultTableCollectionField : IField, ISizeEstimable
{
	ResultTableCollection ResultTableCollectionValue { get; }
}
