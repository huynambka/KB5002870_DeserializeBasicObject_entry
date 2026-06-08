using System;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Policy.DLP.ExpressLane;

namespace Microsoft.Office.Server.Search.DataLossPrevention.CTS;

internal class DLPExpressLaneClientEvaluator : ProducerEvaluator<DLPExpressLaneClientOperator>
{
	private static bool? _isSpo = null;

	private static bool IsSpo
	{
		get
		{
			if (!_isSpo.HasValue)
			{
				_isSpo = SearchAdminUtils.IsSpo();
			}
			return _isSpo.Value;
		}
	}

	internal static bool IsFeatureEnabled()
	{
		ULS.SendTraceTag(17342869u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPExpressLaneClient is disabled.");
		return false;
	}

	protected override IRecordProducer GetProducer(DLPExpressLaneClientOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		if (!IsFeatureEnabled())
		{
			return null;
		}
		if (op == null)
		{
			throw new ArgumentNullException("op");
		}
		ULS.SendTraceTag(17897541u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DLPExpressLaneClientEvaluator.GetProducer :: Using Operator :: {0}", new object[1] { op });
		return (IRecordProducer)(object)new DLPExpressLaneClientProducer(op, new ExpressLaneClientFactoryFastAdapter());
	}
}
