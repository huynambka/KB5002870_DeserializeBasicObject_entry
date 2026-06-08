using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

public abstract class BasicReaderEvaluator<T> : ProducerEvaluator<T> where T : BasicReaderOperator<T>
{
	private int _index = -1;

	protected override Edge MainOutput
	{
		get
		{
			if (_index == -1)
			{
				_index = ((Evaluator)this).Op.GetOutputPositionForDownstream(((BasicReaderOperator<T>)(T)(object)((Evaluator)this).Op).QueryRecordOutputLabel);
			}
			return ((Evaluator)this).Op.Outputs[_index];
		}
	}
}
