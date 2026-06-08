using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;

namespace Cobalt;

public abstract class Roundtrip
{
	private readonly RequestBatch _requestBatch;

	private bool _hasExecuteStarted;

	private readonly Dictionary<Type, Metrics> _metrics = new Dictionary<Type, Metrics>();

	public RequestBatch RequestBatch => _requestBatch;

	public IEnumerable<Request> Requests => _requestBatch.Requests;

	public RequestBatchOptionCollection RequestBatchOptions => _requestBatch.RequestBatchOptions;

	public CoreRequestBatchOption CoreRequestBatchOption => _requestBatch.RequestBatchOptions.Option<CoreRequestBatchOption>();

	public CellRequestBatchOption CellRequestBatchOption => _requestBatch.CellRequestBatchOption;

	public GenericRequestBatchOption GenericRequestBatchOption => _requestBatch.GenericRequestBatchOption;

	public DataElementCollection RequestDataElementCollection => CellRequestBatchOption.Input.RequestDataElementCollection;

	public DataElementCollection ResponseDataElementCollection => CellRequestBatchOption.Output.ResponseDataElementCollection;

	public bool HasExecuted
	{
		get
		{
			return _requestBatch.HasExecuted;
		}
		set
		{
			if (_requestBatch.HasExecuted && !value)
			{
				throw new InvalidOperationException("Cannot set HasExecuted to false once it has been set to true");
			}
			_requestBatch.HasExecuted = value;
		}
	}

	public bool HasSideEffects => _requestBatch.HasSideEffects;

	protected Roundtrip()
	{
		_requestBatch = new RequestBatch();
	}

	public void AddRequest(Request request, uint requestId = 0u)
	{
		_requestBatch.AddRequest(request, requestId);
	}

	public T CreateRequest<T>() where T : Request
	{
		return _requestBatch.CreateRequest<T>();
	}

	public Request CreateRequest(Type requestType)
	{
		return _requestBatch.CreateRequest(requestType);
	}

	public IEnumerable<Request> GetRequests(RequestCategory requestCategory)
	{
		return _requestBatch.GetRequests(requestCategory);
	}

	public IEnumerable<Request> GetRequestsInDependencySortedOrder()
	{
		return _requestBatch.GetRequestsInDependencySortedOrder();
	}

	public Request GetRequest(uint requestId)
	{
		return _requestBatch.GetRequest(requestId);
	}

	public void Execute()
	{
		using ResourceMonitor monitor = ResourceMonitor.Create();
		using (ComponentTracer.Create(ComponentId.RequestProcessing, Log.Level.Info, "Execute", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Roundtrip.cs", 216))
		{
			if (HasExecuted || _hasExecuteStarted)
			{
				throw new InvalidOperationException("Roundtrip has already been executed");
			}
			_hasExecuteStarted = true;
			if (Log.IsEnabled(ComponentId.RequestBatch, Log.Level.Verbose))
			{
				using (new LogScope(ComponentId.RequestBatch, Log.Level.Verbose, "Roundtrip details"))
				{
					Log.WriteTag(7406853u, ComponentId.RequestBatch, Log.Level.Verbose, "UserAgent={0}, Requests={1}", CoreRequestBatchOption.Input.UserAgent, Requests.Count());
					foreach (Request request in Requests)
					{
						Log.WriteTag(7406854u, ComponentId.RequestBatch, Log.Level.Verbose, request.GetType().Name);
					}
				}
			}
			try
			{
				foreach (Request request2 in Requests)
				{
					request2.EnsureInputObject();
				}
				OnExecuteRoundtrip();
				HasExecuted = true;
				foreach (Request request3 in Requests)
				{
					if (!request3.Completed)
					{
						request3.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported));
					}
				}
			}
			catch (ErrorException ex)
			{
				Log.WriteTag(7406855u, ComponentId.RequestBatch, Log.Level.Verbose, "Exception {0} during Execute", ex);
				FailAllRequests(ex.Error);
			}
			catch (Exception ex2)
			{
				if (HostServices.Current.IsInternalHostException(ex2))
				{
					throw;
				}
				Log.WriteTag(7406856u, ComponentId.RequestBatch, Log.Level.Error, "Highlevel exception {0} during request processing. Message: {1}, Stack: {2}, TargetSite: {3}", ex2.GetType().Name, ex2.Message, ex2.StackTrace, ex2.TargetSite);
				FailAllRequests(Error.FromException(ex2));
			}
			FailAllIncompleteRequests(new Error(ErrorValue.RequestNotSupported));
			RequestBatch.GetMetrics<ResourceConsumptionMetrics>(ensureExist: true).SetFromMonitor(monitor);
		}
	}

	public void ThrowIfAnyError()
	{
		_requestBatch.ThrowIfAnyError();
	}

	public void FailAllRequests(Error error)
	{
		_requestBatch.FailAllRequests(error);
		HasExecuted = true;
	}

	public void FailAllIncompleteRequests(Error error)
	{
		_requestBatch.FailAllIncompleteRequests(error);
		HasExecuted = true;
	}

	public void CloneAllInputFrom(Roundtrip sourceRoundtrip)
	{
		_requestBatch.CloneAllInputFrom(sourceRoundtrip._requestBatch);
	}

	public void CloneAllOutputFrom(Roundtrip sourceRoundtrip)
	{
		_requestBatch.CloneAllOutputFrom(sourceRoundtrip._requestBatch);
	}

	public T GetMetrics<T>() where T : Metrics
	{
		if (!HasExecuted)
		{
			throw new InvalidOperationException("Roundtrip has not completed");
		}
		if (!_metrics.TryGetValue(typeof(T), out var value))
		{
			return null;
		}
		return (T)value;
	}

	public void AddMetrics(Metrics metrics)
	{
		if (_metrics.ContainsKey(metrics.GetType()))
		{
			throw new ArgumentException("Metrics already exists");
		}
		_metrics.Add(metrics.GetType(), metrics);
	}

	public void SerializeInputToProtocol(ProtocolWriter protocolWriter, ProtocolVersion version, out object context)
	{
		_requestBatch.SerializeInputToProtocol(protocolWriter, version, out context);
	}

	public Atom SerializeInputToProtocol(ProtocolVersion version, out object context)
	{
		return _requestBatch.SerializeInputToProtocol(version, out context);
	}

	public Atom SerializeInputToProtocol(ProtocolVersion version)
	{
		return _requestBatch.SerializeInputToProtocol(version);
	}

	public void SerializeOutputToProtocol(ProtocolWriter protocolWriter, ProtocolVersion version, object context = null)
	{
		_requestBatch.SerializeOutputToProtocol(protocolWriter, version, context);
	}

	public Atom SerializeOutputToProtocol(ProtocolVersion version, object context = null)
	{
		return _requestBatch.SerializeOutputToProtocol(version, context);
	}

	public void DeserializeOutputFromProtocol(ProtocolReader protocolReader, object context, bool createRequestsIfNecessary = false)
	{
		_requestBatch.DeserializeOutputFromProtocol(protocolReader, context, createRequestsIfNecessary);
	}

	public void DeserializeOutputFromProtocol(CobaltStream data, object context = null, bool createRequestsIfNecessary = false)
	{
		_requestBatch.DeserializeOutputFromProtocol(data, context, createRequestsIfNecessary);
	}

	public void DeserializeInputFromProtocol(ProtocolReader protocolReader, out object context)
	{
		_requestBatch.DeserializeInputFromProtocol(protocolReader, out context);
	}

	public void DeserializeInputFromProtocol(CobaltStream data, out object context, out ProtocolVersion protocolVersion)
	{
		ProtocolReader protocolReader = ProtocolReader.Create(data);
		_requestBatch.DeserializeInputFromProtocol(protocolReader, out context);
		protocolVersion = protocolReader.ProtocolVersion;
	}

	public void DeserializeInputFromProtocol(CobaltStream data)
	{
		_requestBatch.DeserializeInputFromProtocol(data);
	}

	public void DeserializeInputFromProtocol(Atom data)
	{
		_requestBatch.DeserializeInputFromProtocol(CobaltStream.Get(data));
	}

	protected abstract void OnExecuteRoundtrip();
}
