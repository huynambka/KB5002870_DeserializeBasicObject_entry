using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

public abstract class BasicMarsLookupEvaluator<T> : ProducerEvaluator<T> where T : BasicMarsLookupOperator<T>
{
}
