using System;
using System.Diagnostics;
using System.ServiceProcess;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Services.Diagnostics;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal abstract class QueryPipelineHardWiredFlowExecutor : QueryPipelineFlowExecutor
{
	private string flowName = string.Empty;

	private static string internal_componentName = typeof(QueryPipelineHardWiredFlowExecutor).FullName;

	internal QueryPipelineHardWiredFlowExecutor(FlowExecutorDescriptor descriptor, OperatorExecutorFactory operatorExecutorFactory, IQueryPipelineService queryPipelineService, string flowName)
		: base(descriptor, operatorExecutorFactory, queryPipelineService)
	{
		this.flowName = flowName;
		base.IsTimedOut = false;
		((FlowExecutor)this).inCacheCounters = (Counter[])(object)new Counter[1] { (Counter)173 };
		((FlowExecutor)this).inUseCounters = (Counter[])(object)new Counter[1] { (Counter)174 };
		((FlowExecutor)this).existsCounters = (Counter[])(object)new Counter[1] { (Counter)175 };
		((FlowExecutor)this).createCounters = (Counter[])(object)new Counter[1] { (Counter)176 };
		((FlowExecutor)this).destroyCounters = (Counter[])(object)new Counter[1] { (Counter)177 };
	}

	public override IRecord Execute(KeywordQueryProperties keywordProperties)
	{
		base.ParentFlowName = flowName;
		IRecord val = null;
		Stopwatch stopwatch = new Stopwatch();
		string text = ((SPPersistedObject)base.QueryPipelineService.SearchApplication).Id.ToString();
		try
		{
			stopwatch.Start();
			val = base.Execute(keywordProperties);
			stopwatch.Stop();
			return val;
		}
		finally
		{
			int num = Convert.ToInt32(stopwatch.ElapsedMilliseconds);
			Events.SearchFlowDone(text, _correlationId.ToString(), (_query.Length > 2048) ? _query.Substring(0, 2048) : _query, base.ParentFlowName, num, Environment.MachineName);
			ULS.SendTraceTag(2199949u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, internal_componentName + " : " + $"(FlowExecutor)eventSearchFlowDone: {text}, {base.ParentFlowName}, {num}, {Environment.MachineName}, Error={base.Error} {_correlationId.ToString()}");
		}
	}

	public override IUpdateableRecord GetSingleInput()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IUpdateableRecord holder = base.InputHolder.Holder;
		for (int i = 0; i < ((IFieldTuple)holder).Count; i++)
		{
			if (holder[i] is IUpdateableBucketField)
			{
				((IUpdateableBucketField)holder[i]).Clear();
			}
			else if (holder[i] != null)
			{
				if (((IRecord)holder).Descriptor[i].IsPrimitiveImplementation())
				{
					holder[i].Value = ((IRecord)holder).Descriptor[i].ImmutableDefaultField.Value;
				}
				else
				{
					holder[i].Value = null;
				}
			}
		}
		return holder;
	}

	public override void Reset()
	{
		base.IsTimedOut = false;
		base.Reset();
	}

	public override void AbortOnTimeout()
	{
		base.AbortOnTimeout();
		base.IsTimedOut = true;
	}

	internal void ThrowIfTimedOut()
	{
		if (base.IsTimedOut)
		{
			ULS.SendTraceTag(1978505u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FlowExecutor {0} timed out", flowName);
			throw new System.ServiceProcess.TimeoutException();
		}
	}
}
