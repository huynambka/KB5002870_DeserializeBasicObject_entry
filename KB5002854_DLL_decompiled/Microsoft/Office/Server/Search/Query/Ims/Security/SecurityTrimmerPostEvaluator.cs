using System;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

internal sealed class SecurityTrimmerPostEvaluator : ProducerEvaluator<SecurityTrimmerPostOperator>
{
	private Func<Guid, ISearchServiceApplicationAccessor> ssaFactoryMethod;

	public SecurityTrimmerPostEvaluator()
	{
		ssaFactoryMethod = null;
	}

	public SecurityTrimmerPostEvaluator(Func<Guid, ISearchServiceApplicationAccessor> ssaFactoryMethod)
	{
		this.ssaFactoryMethod = ssaFactoryMethod;
	}

	protected override IRecordProducer GetProducer(SecurityTrimmerPostOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		if (ssaFactoryMethod == null)
		{
			return (IRecordProducer)(object)new SecurityTrimmerPostProducer();
		}
		return (IRecordProducer)(object)new SecurityTrimmerPostProducer(ssaFactoryMethod);
	}
}
