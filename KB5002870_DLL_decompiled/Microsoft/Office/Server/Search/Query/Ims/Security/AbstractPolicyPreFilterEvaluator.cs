using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

public abstract class AbstractPolicyPreFilterEvaluator<T> : ProducerEvaluator<T> where T : OperatorBase
{
}
