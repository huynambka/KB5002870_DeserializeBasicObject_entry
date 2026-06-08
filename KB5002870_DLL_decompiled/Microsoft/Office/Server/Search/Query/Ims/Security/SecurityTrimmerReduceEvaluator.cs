using System;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

internal sealed class SecurityTrimmerReduceEvaluator : ProducerEvaluator<SecurityTrimmerReduceOperator>
{
	private Func<Guid, ISearchServiceApplicationAccessor> ssaFactoryMethod;

	public SecurityTrimmerReduceEvaluator()
	{
		ssaFactoryMethod = null;
	}

	public SecurityTrimmerReduceEvaluator(Func<Guid, ISearchServiceApplicationAccessor> ssaFactoryMethod)
	{
		this.ssaFactoryMethod = ssaFactoryMethod;
	}

	protected override IRecordProducer GetProducer(SecurityTrimmerReduceOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		if (ssaFactoryMethod == null)
		{
			return (IRecordProducer)(object)new SecurityTrimmerReduceProducer();
		}
		return (IRecordProducer)(object)new SecurityTrimmerReduceProducer(ssaFactoryMethod);
	}
}
