using System;
using System.Data;
using Microsoft.Ceres.ContentEngine.NlpEvaluators.Tokenizer;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class WordBreakerEvaluator : ProducerEvaluator<WordBreakerOperator>
{
	protected override IRecordProducer GetProducer(WordBreakerOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		if (op == null)
		{
			throw new ArgumentNullException("op");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		int num = op.SingleInput.RecordSetType.RecordType.Position(op.InputField);
		ITypeDescriptor type2 = op.SingleInput.RecordSetType.RecordType[num].Type;
		if (type2 is TextualType)
		{
			return (IRecordProducer)(object)new WordBreakerTokenizerProducer(op, context);
		}
		if (type2 is TreeNodeType)
		{
			QueryWordBreakerProducer queryWordBreakerProducer = new QueryWordBreakerProducer(op, context);
			((Evaluator)this).AddToDisposeList((IDisposable)queryWordBreakerProducer);
			return (IRecordProducer)(object)queryWordBreakerProducer;
		}
		throw new EvaluateException("Invalid input field type: " + type2);
	}
}
