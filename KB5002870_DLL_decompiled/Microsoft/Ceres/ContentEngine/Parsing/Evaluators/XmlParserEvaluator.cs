using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class XmlParserEvaluator : ProducerEvaluator<XmlParserOperator>
{
	protected override IRecordProducer GetProducer(XmlParserOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (op == null)
		{
			return (IRecordProducer)(object)new DirectMapperXmlParserProducer(context);
		}
		if ((int)op.MappingMode == 2)
		{
			return (IRecordProducer)(object)new XPathXmlParserProducer(context);
		}
		if ((int)op.MappingMode == 1)
		{
			return (IRecordProducer)(object)new StructuredMapperXmlParserProducer(context);
		}
		return (IRecordProducer)(object)new DirectMapperXmlParserProducer(context);
	}
}
