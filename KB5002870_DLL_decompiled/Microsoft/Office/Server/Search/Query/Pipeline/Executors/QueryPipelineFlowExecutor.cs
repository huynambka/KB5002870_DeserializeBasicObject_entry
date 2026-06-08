using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Engine;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Executor;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.Evaluation.Services.Diagnostics;
using Microsoft.Ceres.InteractionEngine.Component;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

public abstract class QueryPipelineFlowExecutor : FlowExecutor, IQueryPipelineFlowExecutor, ISimpleFlowExecutor
{
	internal const string CorrelationIdName = "CorrelationId";

	internal const string ParentCorrelationIdName = "ParentCorrelationId";

	internal const string TenantIdName = "TenantId";

	internal const string QueryName = "Query";

	private static string componentName = typeof(QueryPipelineFlowExecutor).FullName;

	private IDictionary<string, RecordSetProperties> _namedOutputProperties;

	protected GraphStatusMessages _status;

	protected int _correlationIdInputFieldPosition;

	protected int _tenantIdInputFieldPosition;

	protected int _queryInputFieldPosition;

	protected Guid _correlationId = Guid.Empty;

	protected Guid _tenantId = Guid.Empty;

	protected string _query = string.Empty;

	protected Guid executorId = Guid.Empty;

	protected OperatorGraph OperatorGraph { get; private set; }

	protected FragmentStartOperator InputOperator { get; private set; }

	protected FragmentEndOperator OutputOperator { get; private set; }

	protected OperatorExecutorFactory ExecutorFactory { get; private set; }

	protected IQueryPipelineService QueryPipelineService { get; private set; }

	protected ExecutorHolder InputHolder { get; private set; }

	public RecordSetProperties OutputProperties { get; protected set; }

	public TransformationSpecification Specification { get; protected set; }

	public override IDictionary<string, RecordSetProperties> NamedOutputProperties
	{
		get
		{
			if (_namedOutputProperties == null)
			{
				_namedOutputProperties = new Dictionary<string, RecordSetProperties>();
				_namedOutputProperties["Primary"] = OutputProperties;
			}
			return _namedOutputProperties;
		}
	}

	public bool IsTimedOut { get; protected set; }

	internal string Error { get; private set; }

	internal string ParentFlowName { get; set; }

	protected Dictionary<string, long> CategoryTimings { get; private set; }

	protected List<string> CategoryNames { get; private set; }

	internal QueryPipelineFlowExecutor(FlowExecutorDescriptor descriptor, OperatorExecutorFactory operatorExecutorFactory, IQueryPipelineService queryPipelineService)
		: base(descriptor)
	{
		InputOperator = new FragmentStartOperator();
		OutputOperator = new FragmentEndOperator();
		ExecutorFactory = operatorExecutorFactory;
		QueryPipelineService = queryPipelineService;
		Specification = CreateSpecification(descriptor.InputDescriptor);
		InputOperator.Descriptor = Specification.MakeOutputType();
		_status = null;
		_namedOutputProperties = null;
		CategoryTimings = new Dictionary<string, long>();
		CategoryNames = new List<string>();
		_correlationIdInputFieldPosition = descriptor.InputDescriptor.RecordType.Position("CorrelationId");
		_tenantIdInputFieldPosition = descriptor.InputDescriptor.RecordType.Position("TenantId");
		_queryInputFieldPosition = descriptor.InputDescriptor.RecordType.Position("Query");
		base.inCacheCounters = (Counter[])(object)new Counter[1] { (Counter)178 };
		base.inUseCounters = (Counter[])(object)new Counter[1] { (Counter)179 };
		base.existsCounters = (Counter[])(object)new Counter[1] { (Counter)180 };
		base.createCounters = (Counter[])(object)new Counter[1] { (Counter)181 };
		base.destroyCounters = (Counter[])(object)new Counter[1] { (Counter)182 };
		IsTimedOut = false;
		Error = string.Empty;
		executorId = Guid.NewGuid();
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2488354u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "{0}: Creating executor with id {1}", ((object)this).GetType().ToString(), executorId.ToString());
		}
	}

	protected abstract OperatorGraph SetupGraph();

	protected abstract void SetupExecutors();

	protected abstract IRecord ExecuteCore(KeywordQueryProperties keywordProperties);

	protected abstract IRecord ExecuteCore(IRecord inputRecord);

	public virtual IRecord Execute(KeywordQueryProperties keywordProperties)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2488355u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "{0}: Execute executor id {1}", ((object)this).GetType().ToString(), executorId.ToString());
		}
		_correlationId = ((QueryProperties)keywordProperties).CorrelationId;
		_tenantId = ((QueryProperties)keywordProperties).PartitionId;
		_query = ((QueryProperties)keywordProperties).QueryText;
		bool flag = false;
		if (ULS.CorrelationGet() != _correlationId)
		{
			ULS.CorrelationStart(_correlationId);
			flag = true;
		}
		IRecord val = null;
		try
		{
			return ExecuteCore(keywordProperties);
		}
		catch (Exception ex)
		{
			Error = Logs.ExceptionInfo(ex);
			throw;
		}
		finally
		{
			ReportCategoryTimings();
			if (flag)
			{
				ULS.CorrelationEnd();
			}
		}
	}

	public virtual IRecord Execute(IRecord inputRecord)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2488384u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "{0}: Execute executor id {1}", ((object)this).GetType().ToString(), executorId.ToString());
		}
		if (_correlationIdInputFieldPosition >= 0)
		{
			_correlationId = ((IGuidField)((IFieldTuple)inputRecord)[_correlationIdInputFieldPosition]).GuidValue ?? Guid.Empty;
		}
		if (_tenantIdInputFieldPosition >= 0)
		{
			_tenantId = ((IGuidField)((IFieldTuple)inputRecord)[_tenantIdInputFieldPosition]).GuidValue ?? Guid.Empty;
		}
		if (_queryInputFieldPosition >= 0)
		{
			_query = ((IStringField)((IFieldTuple)inputRecord)[_queryInputFieldPosition]).StringValue ?? string.Empty;
		}
		bool flag = false;
		if (ULS.CorrelationGet() != _correlationId)
		{
			ULS.CorrelationStart(_correlationId);
			flag = true;
		}
		IRecord val = null;
		try
		{
			return ExecuteCore(inputRecord);
		}
		catch (Exception ex)
		{
			Error = Logs.ExceptionInfo(ex);
			throw;
		}
		finally
		{
			ReportCategoryTimings();
			if (flag)
			{
				ULS.CorrelationEnd();
			}
		}
	}

	protected override void Setup()
	{
		if (_status == null)
		{
			OperatorGraph = SetupGraph();
			ValidationController validationController = new ValidationController();
			_status = validationController.LocalValidateAndType(OperatorGraph);
			if (_status.Status != ValidationStatus.Ok)
			{
				throw new OperatorGraphException(_status.ToString());
			}
			InputHolder = ExecutorFactory.CreateExecutorHolder(InputOperator.Descriptor);
			SetupExecutors();
		}
	}

	public virtual void ValidateAndType(OperatorStatus validationStatus)
	{
		if (_status.Status == ValidationStatus.Ok)
		{
			validationStatus.SetSingleOutput(OutputProperties.RecordSetType);
			return;
		}
		foreach (OperatorStatusMessage operatorMessage in _status.OperatorMessages)
		{
			validationStatus.AddError("Internal graph validation message: " + operatorMessage);
		}
	}

	protected virtual TransformationSpecification CreateSpecification(IRecordSetTypeDescriptor inputDescriptor)
	{
		TransformationSpecification transformationSpecification = new TransformationSpecification();
		transformationSpecification.AddAll(0, inputDescriptor);
		return transformationSpecification;
	}

	public virtual IUpdateableRecord GetSingleInput()
	{
		return InputHolder.Holder;
	}

	public override void Reset()
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2488385u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "{0}: Resetting executor id {1}", ((object)this).GetType().ToString(), executorId.ToString());
		}
		ParentFlowName = string.Empty;
		CategoryTimings.Clear();
		CategoryNames.Clear();
		_correlationId = Guid.Empty;
		_tenantId = Guid.Empty;
		_query = string.Empty;
		IsTimedOut = false;
		Error = string.Empty;
		((FlowExecutor)this).Reset();
	}

	public virtual void AbortOnTimeout()
	{
		((FlowExecutor)this).Abort();
	}

	protected void StartTimer(string categoryName, DateTime? startTime = null)
	{
		if (!startTime.HasValue)
		{
			startTime = DateTime.Now;
		}
		CategoryTimings[categoryName] = startTime.Value.Ticks;
		Events.SubFlowStarted(((SPPersistedObject)QueryPipelineService.SearchApplication).Id, _correlationId, _tenantId, Environment.MachineName, QueryPipelineService.NodeName, ParentFlowName, categoryName, "QueryProcessing", startTime.Value, -1);
	}

	protected void StopTimer(string categoryName)
	{
		if (CategoryTimings.TryGetValue(categoryName, out var value))
		{
			long ticks = DateTime.Now.Ticks;
			CategoryTimings[categoryName] = ticks - value;
			CategoryNames.Add(categoryName);
		}
		Events.SubFlowDone(((SPPersistedObject)QueryPipelineService.SearchApplication).Id, _correlationId, _tenantId, Environment.MachineName, QueryPipelineService.NodeName, ParentFlowName, categoryName, "QueryProcessing", DateTime.Now, -1);
	}

	private void ReportCategoryTimings()
	{
		if (CategoryNames.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string categoryName in CategoryNames)
		{
			if (CategoryTimings.TryGetValue(categoryName, out var value))
			{
				stringBuilder.AppendFormat("{0}={1} ", categoryName, (int)(value / 10000));
			}
		}
		string text = ((SPPersistedObject)QueryPipelineService.SearchApplication).Id.ToString();
		ULS.SendTraceTag(2199948u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : " + $"FlowExecutor done: SearchApplication={text}. ParentFlow={ParentFlowName} SubFlowTimings: {stringBuilder.ToString()} {_correlationId.ToString()}");
	}

	protected override void IncrementPerformanceCounters(Counter[] counters)
	{
		if (counters != null && FlowHandleRegistry.PerfCounter != null)
		{
			FlowHandleRegistry.PerfCounter.Increment(counters);
		}
	}

	protected override void DecrementPerformanceCounters(Counter[] counters)
	{
		if (counters != null && FlowHandleRegistry.PerfCounter != null)
		{
			FlowHandleRegistry.PerfCounter.Decrement(counters);
		}
	}
}
