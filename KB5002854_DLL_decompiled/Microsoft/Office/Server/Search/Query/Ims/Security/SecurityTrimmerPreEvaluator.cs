using System;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

internal sealed class SecurityTrimmerPreEvaluator : ProducerEvaluator<SecurityTrimmerPreOperator>
{
	private Func<Guid, ISearchServiceApplicationAccessor> ssaFactoryMethod;

	public SecurityTrimmerPreEvaluator()
	{
		ssaFactoryMethod = null;
	}

	public SecurityTrimmerPreEvaluator(Func<Guid, ISearchServiceApplicationAccessor> ssaFactoryMethod)
	{
		this.ssaFactoryMethod = ssaFactoryMethod;
	}

	protected override IRecordProducer GetProducer(SecurityTrimmerPreOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		if (ssaFactoryMethod == null)
		{
			return (IRecordProducer)(object)new SecurityTrimmerPreProducer();
		}
		return (IRecordProducer)(object)new SecurityTrimmerPreProducer(ssaFactoryMethod);
	}
}
