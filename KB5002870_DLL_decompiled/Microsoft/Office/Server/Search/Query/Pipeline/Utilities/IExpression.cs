using Microsoft.Ceres.Evaluation.DataModel;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal interface IExpression<TResultType>
{
	IExpression<TResultType> CreateWorker();

	TResultType Execute(IRecord data);
}
