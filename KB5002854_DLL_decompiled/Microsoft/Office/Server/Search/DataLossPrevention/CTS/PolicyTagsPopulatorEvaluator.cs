using System;
using System.Threading;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.DataLossPrevention.CTS;

internal class PolicyTagsPopulatorEvaluator : ProducerEvaluator<PolicyTagsPopulatorOperator>
{
	protected override IRecordProducer GetProducer(PolicyTagsPopulatorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		if (op == null)
		{
			throw new ArgumentNullException("op");
		}
		try
		{
			ULS.SendTraceTag(18359873u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "PolicyTagsPopulatorEvaluator.GetProducer :: Using Operator :: {0}", new object[1] { op });
			return (IRecordProducer)(object)new PolicyTagsPopulatorProducer();
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(18359874u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "Exception in PolicyTagsPopulatorEvaluator.GetProducer :: {0}", new object[1] { ex3 });
		}
		return null;
	}
}
