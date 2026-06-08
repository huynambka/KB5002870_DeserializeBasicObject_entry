using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Cobalt.Base.IO;
using Cobalt.Reflection;

namespace Cobalt;

public abstract class Request : ObjectWithInputOutput
{
	private uint _requestId;

	private RequestBatch _requestBatch;

	private readonly RequestCategory _requestCategory;

	private List<RequestDependency> _requestDependencies;

	private bool _isCompleted;

	private Error _error;

	private readonly Dictionary<Type, Metrics> _metrics = new Dictionary<Type, Metrics>();

	private readonly RequestOptionCollection _options = new RequestOptionCollection();

	private static readonly List<RequestDependency> EmptyDependencies = new List<RequestDependency>(0);

	public abstract RequestKind Kind { get; }

	public RequestCategory RequestCategory => _requestCategory;

	public RequestBatch RequestBatch => _requestBatch;

	public uint RequestId => _requestId;

	public virtual FilePartitionId PartitionId
	{
		get
		{
			return RequestOptions.Option<CoreRequestOption>().Input.PartitionId;
		}
		set
		{
			RequestOptions.Option<CoreRequestOption>().Input.PartitionId = value;
		}
	}

	public virtual bool DirectedAtSinglePartition => true;

	public FilePartitionId? SinglePartitionId
	{
		get
		{
			if (!DirectedAtSinglePartition)
			{
				return null;
			}
			return PartitionId;
		}
	}

	public RequestExecutionDetails RequestExecutionDetails { get; set; }

	public RequestOptionCollection RequestOptions => _options;

	public CoreRequestOption CoreRequestOption => _options.Option<CoreRequestOption>();

	public WssCellRequestOption WssCellRequestOption => _options.Option<WssCellRequestOption>();

	public ServerDiagnosticOption ServerDiagnosticOption => _options.Option<ServerDiagnosticOption>();

	public RequestBatchOptionCollection RequestBatchOptions => _requestBatch.RequestBatchOptions;

	public CoreRequestBatchOption CoreRequestBatchOption => _requestBatch.RequestBatchOptions.Option<CoreRequestBatchOption>();

	public CellRequestBatchOption CellRequestBatchOption => _requestBatch.CellRequestBatchOption;

	public GenericRequestBatchOption GenericRequestBatchOption => _requestBatch.GenericRequestBatchOption;

	public DataElementCollection RequestDataElementCollection => CellRequestBatchOption.Input.RequestDataElementCollection;

	public DataElementCollection ResponseDataElementCollection => CellRequestBatchOption.Output.ResponseDataElementCollection;

	public RequestDependencyType DependencyType { get; set; }

	public IList<RequestDependency> Dependencies => _requestDependencies ?? EmptyDependencies;

	public bool Completed => _isCompleted;

	public bool CompletedSuccessfully => Error == null;

	public bool Failed => Error != null;

	public Error Error
	{
		get
		{
			if (!_isCompleted)
			{
				throw new InvalidOperationException("Request has not completed");
			}
			return _error;
		}
	}

	public virtual bool HasSideEffects => false;

	public virtual bool TargetsSpecificPartition => false;

	public abstract bool FailOnFileNotFound { get; }

	protected Request()
	{
		DependencyType = RequestDependencyType.And;
		RequestAttribute singleCustomAttribute = GetAttribute.GetSingleCustomAttribute<RequestAttribute>(GetType());
		_requestCategory = singleCustomAttribute.RequestCategory;
	}

	internal void SetBatchAndId(RequestBatch requestBatch, uint requestId)
	{
		if (_requestBatch != null)
		{
			throw new InvalidOperationException("Request is already attached to a Roundtrip");
		}
		_requestBatch = requestBatch;
		_requestId = requestId;
	}

	internal void DisconnectFromRequestBatch(RequestBatch requestBatch)
	{
		if (!object.ReferenceEquals(requestBatch, _requestBatch))
		{
			throw new InvalidOperationException("Not connected to the specified request batch");
		}
		_requestBatch = null;
		_requestId = 0u;
	}

	public void AddDependency(RequestDependency requestDependency)
	{
		if (_requestDependencies == null)
		{
			_requestDependencies = new List<RequestDependency>();
		}
		_requestDependencies.Add(requestDependency);
	}

	public void AddOrderingDependency(Request executeAfter)
	{
		AddDependency(new RequestDependency(executeAfter, null));
	}

	public void AddDependency(RequestDependency requestDependency, RequestDependencyType requestDependencyType)
	{
		if (_requestDependencies == null)
		{
			_requestDependencies = new List<RequestDependency>();
		}
		if (DependencyType != requestDependencyType && Dependencies.Count > 0)
		{
			NoOpRequest noOpRequest = new NoOpRequest();
			RequestBatch.AddRequest(noOpRequest);
			noOpRequest.DependencyType = DependencyType;
			foreach (RequestDependency dependency in Dependencies)
			{
				noOpRequest.AddDependency(dependency);
			}
			Dependencies.Clear();
			DependencyType = requestDependencyType;
			Dependencies.Add(new RequestDependency(noOpRequest, new Error(ErrorValue.RequestDependencyNotSatisfied), triggerOnErrorIsFound: false));
			Dependencies.Add(requestDependency);
		}
		else
		{
			DependencyType = requestDependencyType;
			Dependencies.Add(requestDependency);
		}
	}

	public bool IsDependentOn(Request request)
	{
		foreach (RequestDependency dependency in Dependencies)
		{
			if (dependency.DependentOn == request || dependency.DependentOn.IsDependentOn(request))
			{
				return true;
			}
		}
		return false;
	}

	public void FailRequestIfDependenciesNotSatisfied()
	{
		if (Dependencies.Count <= 0)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		foreach (RequestDependency dependency in Dependencies)
		{
			if (!dependency.DependentOn.Completed)
			{
				throw new InvalidOperationException("Internal dependency calculation failure");
			}
			if ((dependency.TriggerOnErrorIsFound && dependency.DependentOn.Error == dependency.ResultTrigger) || (!dependency.TriggerOnErrorIsFound && dependency.DependentOn.Error != dependency.ResultTrigger))
			{
				flag = true;
			}
			else
			{
				flag2 = true;
			}
		}
		if (DependencyType == RequestDependencyType.Or)
		{
			if (!flag)
			{
				SetCompletedWithError(new Error(ErrorValue.RequestDependencyNotSatisfied));
			}
		}
		else if (flag2)
		{
			SetCompletedWithError(new Error(ErrorValue.RequestDependencyNotSatisfied));
		}
	}

	public void SetCompletedSuccessfully()
	{
		if (_error != null)
		{
			throw new InvalidOperationException("Request is already complete with an Error.");
		}
		_isCompleted = true;
	}

	public void ForceSetCompletedSuccessfully()
	{
		_isCompleted = true;
		_error = null;
	}

	public void SetCompletedWithError(Error error)
	{
		if (error == null)
		{
			throw new ArgumentNullException("error");
		}
		if (_error != null && _error.ErrorValue != error.ErrorValue)
		{
			throw new InvalidOperationException("Request is already complete with a different Error.");
		}
		_isCompleted = true;
		_error = error;
		OutputObject = null;
	}

	public void ForceSetCompletedWithError(Error error)
	{
		if (error == null)
		{
			throw new ArgumentNullException("error");
		}
		_isCompleted = true;
		_error = error;
		OutputObject = null;
	}

	public void ThrowIfError()
	{
		if (Error != null)
		{
			throw new ErrorExceptionTag(18994134u, Error);
		}
	}

	public void Reset()
	{
		_isCompleted = false;
		_error = null;
		OutputObject = null;
	}

	public T GetMetrics<T>(bool ensureExist = false) where T : Metrics, new()
	{
		if (!_metrics.TryGetValue(typeof(T), out var value))
		{
			if (!ensureExist)
			{
				return null;
			}
			T val = new T();
			_metrics.Add(typeof(T), val);
			value = val;
		}
		return (T)value;
	}

	public void AddMetrics(Metrics metrics, bool ignoreIfAlreadyPresent = false)
	{
		if (metrics == null)
		{
			return;
		}
		if (_metrics.ContainsKey(metrics.GetType()))
		{
			if (!ignoreIfAlreadyPresent)
			{
				throw new ArgumentException("Metrics already exists");
			}
		}
		else
		{
			_metrics.Add(metrics.GetType(), metrics);
		}
	}

	public virtual RequestSpecificTelemetry GetRequestSpecificTelemetry()
	{
		return null;
	}

	public void CloneInputFrom(Request request)
	{
		if (Completed)
		{
			throw new InvalidOperationException("Request has already completed");
		}
		InputObject = request.CloneInputObject();
		PartitionId = request.PartitionId;
		RequestOptions.SetInputFromCopy(request.RequestOptions);
	}

	public void CloneOutputFrom(Request request)
	{
		if (request.CompletedSuccessfully)
		{
			OutputObject = request.CloneOutputObject();
			SetCompletedSuccessfully();
		}
		else
		{
			SetCompletedWithError(request.Error);
		}
		RequestOptions.SetFromCopy(request.RequestOptions);
	}

	public InputData CloneInputObject()
	{
		if (InputObject != null)
		{
			return (InputData)InputObject.Clone();
		}
		return null;
	}

	public OutputData CloneOutputObject()
	{
		return (OutputData)OutputObject.Clone();
	}

	protected override void AddToDiagnosticDump(DiagnosticDumpTable table, bool beforeBaseClassAddsInfo)
	{
		if (beforeBaseClassAddsInfo)
		{
			table.AddRow("Partition", PartitionId.ToDiagnosticString());
			if (Completed)
			{
				table.AddRow("Result", ((object)Error) ?? ((object)"Success"));
			}
			else
			{
				table.AddRow("Result", "Not marked as completed.");
			}
			return;
		}
		table.AddRow("Options", RequestOptions.TheOptions);
		if (PartitionId == FilePartitionId.O14EditorsTable && (this is QueryChangesRequest || this is PutChangesRequest))
		{
			try
			{
				using DisposalEscrow disposal = new DisposalEscrow();
				bool flag = false;
				GenericFda genericFda;
				if (this is QueryChangesRequest)
				{
					QueryChangesRequest queryChangesRequest = (QueryChangesRequest)this;
					CobaltEndpoint cobaltEndpoint = EndpointUtils.CreateTemporaryCobaltEndpoint(disposal);
					Roundtrip roundtrip = cobaltEndpoint.CreateRoundtrip();
					PutChangesRequest putChangesRequest = roundtrip.PutChanges();
					putChangesRequest.Input = new PutChangesRequest.InputType
					{
						StorageIndexId = queryChangesRequest.Output.StorageIndexId
					};
					roundtrip.CellRequestBatchOption.Input.RequestDataElementCollection.AddDataElements(queryChangesRequest.CellRequestBatchOption.Output.ResponseDataElementCollection);
					roundtrip.Execute();
					roundtrip.ThrowIfAnyError();
					genericFda = new GenericFda(cobaltEndpoint);
					flag = !queryChangesRequest.RequestBatch.ResponseDataElementCollection.OfType<ObjectGroup>().Any();
				}
				else
				{
					PutChangesRequest putChangesRequest2 = (PutChangesRequest)this;
					CobaltEndpoint cobaltEndpoint2 = EndpointUtils.CreateTemporaryCobaltEndpoint(disposal);
					Roundtrip roundtrip2 = cobaltEndpoint2.CreateRoundtrip();
					PutChangesRequest putChangesRequest3 = roundtrip2.PutChanges();
					putChangesRequest3.Input = (PutChangesRequest.InputType)putChangesRequest2.Input.Clone();
					putChangesRequest3.Input.StorageIndexIdExpected = DataElementId.Nil;
					roundtrip2.CellRequestBatchOption.Input.RequestDataElementCollection.AddDataElements(putChangesRequest2.CellRequestBatchOption.Input.RequestDataElementCollection);
					roundtrip2.Execute();
					roundtrip2.ThrowIfAnyError();
					genericFda = new GenericFda(cobaltEndpoint2);
				}
				if (!flag)
				{
					StreamFromBytes streamFromBytes = new StreamFromBytes(genericFda.GetContentStream());
					byte[] buffer = new byte[8];
					streamFromBytes.Read(buffer, 0, 8);
					streamFromBytes.Seek(8L, SeekOrigin.Begin);
					using DeflateStream xmlStream = new DeflateStream(streamFromBytes, CompressionMode.Decompress);
					EditorsTable editorsTable = EditorsTableUtils.DeserializeXmlEditorsTable(xmlStream);
					table.AddRow("Editors Table", editorsTable);
				}
				else
				{
					table.AddRow("Editors Table", "Up-to-date, non-received");
				}
			}
			catch (Exception arg)
			{
				table.AddRow("Editors Table", $"Unable to dump, exception={arg}");
			}
		}
		table.AddRow("Dependency Type", DependencyType);
	}
}
