using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

public interface IUpdateableResultTableCollectionField : IResultTableCollectionField, IUpdateableField, IField, ISizeEstimable
{
	new ResultTableCollection ResultTableCollectionValue { get; set; }
}
