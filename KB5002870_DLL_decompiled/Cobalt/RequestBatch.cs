using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Reflection;
using Cobalt.Serialization;

namespace Cobalt;

public class RequestBatch : IDiagnosticDumpable
{
	public delegate void OnCloneRequestInput(Request source, Request dest);

	private readonly List<Request> _requests = new List<Request>();

	private readonly RequestBatchOptionCollection _options = new RequestBatchOptionCollection();

	private readonly Dictionary<Type, Metrics> _metrics = new Dictionary<Type, Metrics>();

	private bool _hasExecuted;

	public IEnumerable<Request> Requests => _requests;

	public int RequestCount => _requests.Count;

	public RequestBatchOptionCollection RequestBatchOptions => _options;

	public CoreRequestBatchOption CoreRequestBatchOption => _options.Option<CoreRequestBatchOption>();

	public CellRequestBatchOption CellRequestBatchOption => _options.Option<CellRequestBatchOption>();

	public GenericRequestBatchOption GenericRequestBatchOption => _options.Option<GenericRequestBatchOption>();

	public UserAgent UserAgent
	{
		get
		{
			return CoreRequestBatchOption.Input.UserAgent;
		}
		set
		{
			CoreRequestBatchOption.Input.UserAgent = value;
		}
	}

	public DataElementCollection RequestDataElementCollection => CellRequestBatchOption.Input.RequestDataElementCollection;

	public DataElementCollection ResponseDataElementCollection => CellRequestBatchOption.Output.ResponseDataElementCollection;

	public bool HasExecuted
	{
		get
		{
			return _hasExecuted;
		}
		set
		{
			if (_hasExecuted && !value)
			{
				throw new InvalidOperationException("Cannot set HasExecuted to false once it has been set to true");
			}
			_hasExecuted = value;
		}
	}

	public bool HasSideEffects => Requests.Any((Request request) => request.HasSideEffects);

	public RequestIdTracker LastRequestIdTracker { get; private set; }

	public FormattedString DiagnosticDumpName => "RequestBatch";

	public long TransferredBytes
	{
		get
		{
			long num = 0L;
			checked
			{
				num += Requests.OfType<GetStreamDataRequest>().Aggregate(0L, (long acc, GetStreamDataRequest x) => acc + x.Output.Data.Length);
				num += Requests.OfType<SetStreamDataRequest>().Aggregate(0L, (long acc, SetStreamDataRequest x) => acc + x.Input.Data.Length);
				num += RequestDataElementCollection.Aggregate(0L, (long acc, DataElement x) => acc + (long)x.SerializedSize);
				return num + ResponseDataElementCollection.Aggregate(0L, (long acc, DataElement x) => acc + (long)x.SerializedSize);
			}
		}
	}

	static RequestBatch()
	{
		TypeFactory<CobaltBaseTypeFactory>.Register();
		TypeFactory<CobaltCoreTypeFactory>.Register();
	}

	public RequestBatch()
	{
		CoreRequestBatchOption.Input.UserAgent = UserAgent.NotSpecified;
	}

	public void AddRequest(Request request, uint requestId = 0u)
	{
		RequestAttribute singleCustomAttribute = GetAttribute.GetSingleCustomAttribute<RequestAttribute>(request.GetType());
		if (singleCustomAttribute == null)
		{
			throw new CatastrophicBugException("Request is not marked with RequestAttribute");
		}
		if (_requests.Find((Request requestPred) => object.ReferenceEquals(requestPred, request)) != null)
		{
			throw new InvalidOperationException("Request has already been added");
		}
		if (request.RequestBatch != null || request.Completed)
		{
			throw new ArgumentException("Request is already associated with a request batch", "request");
		}
		if (requestId == 0)
		{
			requestId = ((!Requests.Any()) ? 1u : checked(Requests.Select((Request req) => req.RequestId).Max() + 1));
		}
		else if (Requests.Any((Request req) => req.RequestId == requestId))
		{
			throw new ArgumentException("requestId is not unique", "requestId");
		}
		request.SetBatchAndId(this, requestId);
		_requests.Add(request);
	}

	public void RemoveRequest(Request request)
	{
		if (HasExecuted)
		{
			throw new InvalidOperationException("Cannot remove requests from an executed request batch");
		}
		request.DisconnectFromRequestBatch(this);
		_requests.Remove(request);
	}

	public T CreateRequest<T>() where T : Request
	{
		return (T)CreateRequest(typeof(T));
	}

	public Request CreateRequest(Type requestType)
	{
		Request request = (Request)Activator.CreateInstance(requestType);
		AddRequest(request);
		return request;
	}

	public IEnumerable<Request> GetRequests(params RequestCategory[] requestCategories)
	{
		return _requests.Where((Request req) => requestCategories.Contains(req.RequestCategory)).ToList();
	}

	public IEnumerable<Request> GetRequests(IEnumerable<RequestCategory> requestCategories)
	{
		return _requests.Where((Request req) => requestCategories.Contains(req.RequestCategory)).ToList();
	}

	public IEnumerable<Request> GetRequestsInDependencySortedOrder()
	{
		try
		{
			RequestDependencyGraph requestDependencyGraph = new RequestDependencyGraph(Requests);
			return from requestNode in requestDependencyGraph.TopologicalSort()
				select requestNode.Request;
		}
		catch (GraphCycleException)
		{
			throw new ErrorExceptionTag(18994136u, ErrorValue.RequestDependencyCycle);
		}
	}

	public Request GetRequest(uint requestId, bool nullIfNotFound = false)
	{
		Request request = Requests.FirstOrDefault((Request req) => req.RequestId == requestId);
		if (request == null)
		{
			if (nullIfNotFound)
			{
				return null;
			}
			throw new ErrorExceptionTag(18994137u, ErrorValue.BadToken);
		}
		return request;
	}

	public override string ToString()
	{
		return string.Format("RequestBatch: {0}", string.Join(", ", Requests.Select((Request x) => x.Kind)));
	}

	public void FailAllRequests(Error error)
	{
		if (error == null)
		{
			throw new ArgumentNullException("error");
		}
		foreach (Request request in Requests)
		{
			request.ForceSetCompletedWithError(error);
		}
	}

	public void FailAllIncompleteRequests(Error error)
	{
		foreach (Request request in Requests)
		{
			if (!request.Completed)
			{
				request.SetCompletedWithError(error);
			}
			request.EnsureOutputObject();
		}
	}

	public void ThrowIfAnyError()
	{
		foreach (Request request in Requests)
		{
			if (request.Error != null)
			{
				throw new ErrorExceptionTag(18994138u, request.Error);
			}
		}
	}

	public void Reset()
	{
		_hasExecuted = false;
		foreach (Request request in Requests)
		{
			request.Reset();
		}
	}

	public void CloneAllInputFrom(RequestBatch source, Func<Request, bool> filter = null, OnCloneRequestInput onCloneRequestInput = null)
	{
		_options.SetInputFromCopy(source.RequestBatchOptions);
		foreach (Request request4 in source.Requests)
		{
			if (filter == null || filter(request4))
			{
				Request request = (Request)Activator.CreateInstance(request4.GetType());
				request.CloneInputFrom(request4);
				AddRequest(request, request4.RequestId);
				onCloneRequestInput?.Invoke(request4, request);
			}
		}
		foreach (Request request5 in source.Requests)
		{
			if (filter != null && !filter(request5))
			{
				continue;
			}
			Request request2 = GetRequest(request5.RequestId);
			request2.DependencyType = request5.DependencyType;
			foreach (RequestDependency dependency in request5.Dependencies)
			{
				Request request3 = GetRequest(dependency.DependentOn.RequestId, filter != null);
				if (request3 != null)
				{
					RequestDependency requestDependency = new RequestDependency(request3, dependency.ResultTrigger, dependency.TriggerOnErrorIsFound);
					request2.AddDependency(requestDependency);
				}
			}
		}
	}

	public void CloneAllOutputFrom(RequestBatch source)
	{
		_options.SetFromCopy(source.RequestBatchOptions);
		foreach (Request request2 in source.Requests)
		{
			Request request = GetRequest(request2.RequestId);
			request.CloneOutputFrom(request2);
		}
		FailAllIncompleteRequests(new Error(ErrorValue.RequestNotSupported));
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

	public void AddMetrics(Metrics metrics)
	{
		if (_metrics.ContainsKey(metrics.GetType()))
		{
			throw new ArgumentException("Metrics already exists");
		}
		_metrics.Add(metrics.GetType(), metrics);
	}

	private ProtocolWriter CreateProtocolWriterForProtocol(ProtocolVersion protocolVersion)
	{
		return protocolVersion switch
		{
			ProtocolVersion.FssHttp => XmlProtocolWriterBase.CreateWriter(ProtocolReader.DataFormat.MultiPartMime, this, null, includeSoapEnvelope: true, null, writeProtocolPreamble: true), 
			ProtocolVersion.FssHttpB => new BinaryProtocolWriter(protocolVersion), 
			ProtocolVersion.FssHttpC => new BinarySerializationElementProtocolWriter(protocolVersion), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public void SerializeInputToProtocol(ProtocolWriter protocolWriter, ProtocolVersion version, out object context)
	{
		RequestIdTracker requestIdTracker = (LastRequestIdTracker = (RequestIdTracker)(context = new RequestIdTracker()));
		foreach (Request request in Requests)
		{
			request.EnsureInputObject();
		}
		switch (version)
		{
		case ProtocolVersion.FssHttp:
			if (!(protocolWriter is XmlProtocolWriterBase xmlProtocolWriterBase))
			{
				throw new ArgumentException("FssHttp only supports XmlProtocolWriter");
			}
			FssHttpProtocol.SerializeRoundtripInput(this, requestIdTracker, xmlProtocolWriterBase.XmlWriter);
			break;
		case ProtocolVersion.FssHttpB:
			if (!(protocolWriter is BinaryProtocolWriter binaryProtocolWriter))
			{
				throw new ArgumentException("FssHttp only supports XmlProtocolWriter");
			}
			binaryProtocolWriter.AppendAtom(BinaryProtocol.SerializeRoundtripInput(this, requestIdTracker));
			break;
		case ProtocolVersion.FssHttpC:
			SerializeInput(protocolWriter);
			break;
		default:
			throw new ArgumentException("Unknown ProtocolVersion");
		}
	}

	public Atom SerializeInputToProtocol(ProtocolVersion version, out object context)
	{
		if (version == ProtocolVersion.Any)
		{
			version = ChooseProtocol();
		}
		ProtocolWriter protocolWriter = CreateProtocolWriterForProtocol(version);
		SerializeInputToProtocol(protocolWriter, version, out context);
		return protocolWriter.FinishAndGetAtom();
	}

	public Atom SerializeInputToProtocol(ProtocolVersion version)
	{
		object context;
		return SerializeInputToProtocol(version, out context);
	}

	public void SerializeOutputToProtocol(ProtocolWriter protocolWriter, ProtocolVersion version, object context = null)
	{
		using (ComponentTracer.Create(ComponentId.ProtocolSerialization, Log.Level.Info, "SerializeOutputToProtocol", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\RequestBatch.cs", 572))
		{
			if (context == null)
			{
				context = LastRequestIdTracker;
			}
			RequestIdTracker tracker = context as RequestIdTracker;
			if (tracker == null)
			{
				throw new ArgumentException("Context must have been issued by DeserializeInputFromProtocol");
			}
			switch (version)
			{
			case ProtocolVersion.FssHttp:
			{
				XmlWriter xmlWriter;
				FssHttpProtocol.WriteBinaryContent writeBinaryContent;
				if (protocolWriter is StreamingXmlProtocolWriter)
				{
					StreamingXmlProtocolWriter writer = (StreamingXmlProtocolWriter)protocolWriter;
					xmlWriter = writer.XmlWriter;
					writeBinaryContent = delegate(uint cellRequestId)
					{
						writer.WriteBinaryContentPlaceholder(cellRequestId);
					};
				}
				else
				{
					if (!(protocolWriter is XmlProtocolWriter))
					{
						throw new ArgumentException("FssHttp only supports XmlProtocolWriter and StreamingXmlProtocolWriter.");
					}
					XmlProtocolWriter writer2 = (XmlProtocolWriter)protocolWriter;
					xmlWriter = writer2.XmlWriter;
					writeBinaryContent = delegate(uint cellRequestId)
					{
						Atom data = SerializeBinaryOutputByCellRequestId(cellRequestId, tracker);
						writer2.WriteBinaryValue(data);
					};
				}
				FssHttpProtocol.SerializeRoundtripOutput(this, tracker, xmlWriter, writeBinaryContent);
				if (protocolWriter is StreamingXmlProtocolWriter)
				{
					StreamingXmlProtocolWriter streamingXmlProtocolWriter = (StreamingXmlProtocolWriter)protocolWriter;
					streamingXmlProtocolWriter.FinishXml();
					if (streamingXmlProtocolWriter.BinaryContentCellRequestId != 0)
					{
						streamingXmlProtocolWriter.AppendBinaryContent(SerializeBinaryOutputByCellRequestId(streamingXmlProtocolWriter.BinaryContentCellRequestId, tracker));
					}
				}
				break;
			}
			case ProtocolVersion.FssHttpB:
				if (!(protocolWriter is BinaryProtocolWriter binaryProtocolWriter))
				{
					throw new ArgumentException("FssHttp only supports XmlProtocolWriter");
				}
				binaryProtocolWriter.AppendAtom(BinaryProtocol.SerializeRoundtripOutput(this, tracker));
				break;
			case ProtocolVersion.FssHttpC:
				SerializeOutput(protocolWriter);
				break;
			default:
				throw new ArgumentException("Unknown ProtocolVersion");
			}
		}
	}

	private Atom SerializeBinaryOutputByCellRequestId(uint cellRequestId, RequestIdTracker tracker)
	{
		Predicate<DataElement> dataElementFilter = GenerateTrackingGroupIdDataElementFilter(cellRequestId);
		Predicate<Request> requestFilter = GenerateTrackingGroupIdRequestFilter(cellRequestId, tracker);
		return BinaryProtocol.SerializeRoundtripOutput(this, tracker, requestFilter, dataElementFilter);
	}

	internal Predicate<DataElement> GenerateTrackingGroupIdDataElementFilter(uint cellRequestId)
	{
		return (DataElement d) => !CellRequestBatchOption.Output.ResponseDataElementCollection.TrackingGroupIds || CellRequestBatchOption.Output.ResponseDataElementCollection.DataElementIsTaggedWithGroupId(d, cellRequestId);
	}

	internal Predicate<Request> GenerateTrackingGroupIdRequestFilter(uint cellRequestId, RequestIdTracker tracker)
	{
		return (Request x) => BinaryProtocol.IsRequestTypeSupported(x.GetType()) && tracker.GetGroupForRequest(x) == cellRequestId;
	}

	public Atom SerializeOutputToProtocol(ProtocolVersion version, object context = null)
	{
		ProtocolWriter protocolWriter = CreateProtocolWriterForProtocol(version);
		SerializeOutputToProtocol(protocolWriter, version, context);
		return protocolWriter.FinishAndGetAtom();
	}

	public static void SerializeOutputWithError(ProtocolWriter protocolWriter, ProtocolVersion version, Error error)
	{
		using (ComponentTracer.Create(ComponentId.ProtocolSerialization, Log.Level.Info, "SerializeOutputWithError", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\RequestBatch.cs", 707))
		{
			switch (version)
			{
			case ProtocolVersion.FssHttp:
				if (!(protocolWriter is XmlProtocolWriterBase xmlProtocolWriterBase))
				{
					throw new ArgumentException("FssHttp needs an XmlProtocolWriterBase");
				}
				FssHttpProtocol.SerializeRoundtripOutputWithError(error, xmlProtocolWriterBase.XmlWriter);
				break;
			case ProtocolVersion.FssHttpB:
				if (!(protocolWriter is BinaryProtocolWriter protocolWriter2))
				{
					throw new ArgumentException("FssHttpB needs a BinaryProtocolWriter");
				}
				BinaryProtocol.SerializeRoundtripOutputWithError(protocolWriter2, error);
				break;
			default:
				throw new NotSupportedException();
			}
		}
	}

	public ProtocolVersion ChooseProtocol()
	{
		ProtocolVersion result = ProtocolVersion.FssHttpB;
		if (Requests.Any((Request x) => !BinaryProtocol.IsRequestTypeSupported(x.GetType())))
		{
			result = ProtocolVersion.FssHttp;
		}
		if (RequestBatchOptions.TheOptions.Any((RequestBatchOption options) => !(options is CoreRequestBatchOption) && !(options is CellRequestBatchOption)))
		{
			result = ProtocolVersion.FssHttp;
		}
		else
		{
			foreach (Request request in Requests)
			{
				if (request.RequestOptions.TheOptions.Any((RequestOption options) => !(options is CoreRequestOption)))
				{
					result = ProtocolVersion.FssHttp;
					break;
				}
			}
		}
		return result;
	}

	public void DeserializeOutputFromProtocol(ProtocolReader protocolReader, object context, bool createRequestsIfNecessary = false)
	{
		using (ComponentTracer.Create(ComponentId.ProtocolDeserialization, "DeserializeOutputFromProtocol", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\RequestBatch.cs", 788))
		{
			if (context == null)
			{
				context = LastRequestIdTracker;
			}
			if (!(context is RequestIdTracker requestIdTracker))
			{
				throw new ArgumentException("Context must have been issued by SerializeInputToProtocol");
			}
			if (protocolReader.ProtocolType != ProtocolType.Output)
			{
				throw new ErrorExceptionTag(18994139u, ErrorValue.InvalidSerialization);
			}
			switch (protocolReader.ProtocolVersion)
			{
			case ProtocolVersion.FssHttp:
				if (!(protocolReader is XmlProtocolReader xmlProtocolReader))
				{
					throw new ArgumentException("FssHttp only supports XmlProtocolReader");
				}
				FssHttpProtocol.DeserializeRoundtripOutput(this, requestIdTracker, xmlProtocolReader.XmlReader, FssHttpProtocol.ReadBinaryContentDefault, createRequestsIfNecessary);
				break;
			case ProtocolVersion.FssHttpB:
				if (!(protocolReader is BinaryProtocolReader protocolReader2))
				{
					throw new ArgumentException("FssHttp only supports BinaryProtocolReader");
				}
				BinaryProtocol.DeserializeRoundtripOutput(this, requestIdTracker, protocolReader2, createRequestsIfNecessary);
				break;
			case ProtocolVersion.FssHttpC:
				DeserializeOutput(protocolReader);
				break;
			default:
				throw new ErrorExceptionTag(18994140u, ErrorValue.InvalidSerialization);
			}
		}
	}

	public void DeserializeOutputFromProtocol(CobaltStream data, object context = null, bool createRequestsIfNecessary = false)
	{
		DeserializeOutputFromProtocol(ProtocolReader.Create(data), context, createRequestsIfNecessary);
	}

	public void DeserializeOutputFromProtocol(Atom data, object context = null, bool createRequestsIfNecessary = false)
	{
		DeserializeOutputFromProtocol(ProtocolReader.Create(CobaltStream.Get(data)), context, createRequestsIfNecessary);
	}

	public void DeserializeInputFromProtocol(ProtocolReader protocolReader, out object context)
	{
		using (ComponentTracer.Create(ComponentId.ProtocolDeserialization, "DeserializeInputFromProtocol", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\RequestBatch.cs", 870))
		{
			RequestIdTracker requestIdTracker = new RequestIdTracker();
			if (protocolReader.ProtocolType != ProtocolType.Input)
			{
				throw new ErrorExceptionTag(18994141u, ErrorValue.InvalidSerialization);
			}
			switch (protocolReader.ProtocolVersion)
			{
			case ProtocolVersion.FssHttp:
				if (!(protocolReader is XmlProtocolReader xmlProtocolReader))
				{
					throw new ArgumentException("FssHttp only supports XmlProtocolReader");
				}
				RequestDataElementCollection.TrackingGroupIds = true;
				ResponseDataElementCollection.TrackingGroupIds = true;
				FssHttpProtocol.DeserializeRoundtripInput(this, requestIdTracker, xmlProtocolReader.XmlReader, protocolReader.QuotaLimits);
				break;
			case ProtocolVersion.FssHttpB:
				if (!(protocolReader is BinaryProtocolReader protocolReader2))
				{
					throw new ArgumentException("FssHttp only supports BinaryProtocolReader");
				}
				BinaryProtocol.DeserializeRoundtripInput(this, requestIdTracker, protocolReader2);
				break;
			case ProtocolVersion.FssHttpC:
				DeserializeInput(protocolReader);
				break;
			default:
				throw new ErrorExceptionTag(18994142u, ErrorValue.InvalidSerialization);
			}
			context = requestIdTracker;
			LastRequestIdTracker = requestIdTracker;
		}
	}

	public void DeserializeInputFromProtocol(CobaltStream data, out object context, out ProtocolVersion protocolVersion)
	{
		ProtocolReader protocolReader = ProtocolReader.Create(data);
		DeserializeInputFromProtocol(protocolReader, out context);
		protocolVersion = protocolReader.ProtocolVersion;
	}

	public void DeserializeInputFromProtocol(CobaltStream data)
	{
		DeserializeInputFromProtocol(ProtocolReader.Create(data), out var _);
	}

	public void DeserializeInputFromProtocol(Atom data)
	{
		DeserializeInputFromProtocol(ProtocolReader.Create(CobaltStream.Get(data)), out var _);
	}

	public void SerializeInput(ProtocolWriter protocolWriter)
	{
		if (!(protocolWriter is BinarySerializationElementProtocolWriter binarySerializationElementProtocolWriter))
		{
			throw new ArgumentException();
		}
		binarySerializationElementProtocolWriter.Start(ProtocolType.Input);
		SerializationWriter writer = binarySerializationElementProtocolWriter.StartSerializationWriter();
		RequestBatchInput requestBatchInput = new RequestBatchInput(this);
		requestBatchInput.Serialize(writer, 1, 0);
		binarySerializationElementProtocolWriter.FinishSerializationWriter();
	}

	public void SerializeOutput(ProtocolWriter protocolWriter)
	{
		if (!(protocolWriter is BinarySerializationElementProtocolWriter binarySerializationElementProtocolWriter))
		{
			throw new ArgumentException();
		}
		binarySerializationElementProtocolWriter.Start(ProtocolType.Output);
		SerializationWriter writer = binarySerializationElementProtocolWriter.StartSerializationWriter();
		RequestBatchOutput requestBatchOutput = new RequestBatchOutput(this);
		requestBatchOutput.Serialize(writer, 1, 0);
		binarySerializationElementProtocolWriter.FinishSerializationWriter();
	}

	public void DeserializeInput(ProtocolReader protocolReader)
	{
		if (!(protocolReader is BinarySerializationElementProtocolReader binarySerializationElementProtocolReader))
		{
			throw new ArgumentException("Must use BinarySerializationElementProtocolReader");
		}
		binarySerializationElementProtocolReader.EnsureProtocolType(ProtocolType.Input);
		RequestBatchInput requestBatchInput = RequestBatchInput.Deserialize(binarySerializationElementProtocolReader.SerializationReader);
		requestBatchInput.ApplyToRequestBatch(this);
	}

	public void DeserializeOutput(ProtocolReader protocolReader, bool createRequestsIfNecessary = false)
	{
		if (!(protocolReader is BinarySerializationElementProtocolReader binarySerializationElementProtocolReader))
		{
			throw new ArgumentException("Must use BinarySerializationElementProtocolReader");
		}
		binarySerializationElementProtocolReader.EnsureProtocolType(ProtocolType.Output);
		RequestBatchOutput requestBatchOutput = RequestBatchOutput.Deserialize(binarySerializationElementProtocolReader.SerializationReader);
		requestBatchOutput.ApplyToRequestBatch(this);
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("User Agent", CoreRequestBatchOption.Input.UserAgent);
		diagnosticDumpTable.AddRow("Requests", Requests);
		diagnosticDumpTable.AddRow("Options", RequestBatchOptions.TheOptions);
		return diagnosticDumpTable;
	}
}
