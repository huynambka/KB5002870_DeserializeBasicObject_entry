using System;
using System.IO;
using System.Reflection;
using System.Web;

namespace Cobalt.Server;

public abstract class ProtocolRequestBatchExecutor : RequestBatchExecutor
{
	private RequestIdTracker _idTracker;

	private ProtocolVersion _protocolVersion;

	private bool _deserializedSuccessfully;

	private readonly bool _useLegacyProtocolErrorMode = true;

	private ProtocolWriterNew _protocolWriterNew;

	public static ulong GetResponseStreamLength(Stream responseStream)
	{
		if (responseStream == null)
		{
			throw new ArgumentNullException("responseStream");
		}
		FieldInfo field = responseStream.GetType().GetField("_writer", BindingFlags.Instance | BindingFlags.NonPublic);
		object obj = ((field != null) ? field.GetValue(responseStream) : null);
		MethodInfo method = typeof(HttpWriter).GetMethod("GetBufferedLength", BindingFlags.Instance | BindingFlags.NonPublic);
		ulong result = 0uL;
		if (obj != null && method != null)
		{
			object value = method.Invoke(obj, null);
			result = Convert.ToUInt64(value);
		}
		return result;
	}

	protected ProtocolRequestBatchExecutor(DisposalEscrow disposal)
		: base(disposal)
	{
		_protocolVersion = ProtocolVersion.FssHttp;
	}

	protected sealed override RequestBatch OnGetRequestBatchInput()
	{
		RequestBatch requestBatch = new RequestBatch();
		using (new LogScope(ComponentId.HttpRequestHandling, Log.Level.Verbose, "Deserializing request"))
		{
			ProtocolReader protocolReader = OnGetProtocolReader();
			if (protocolReader is XmlProtocolReader)
			{
				requestBatch.RequestDataElementCollection.TrackingGroupIds = true;
				requestBatch.ResponseDataElementCollection.TrackingGroupIds = true;
			}
			requestBatch.DeserializeInputFromProtocol(protocolReader, out var context);
			_protocolVersion = protocolReader.ProtocolVersion;
			_deserializedSuccessfully = true;
			_idTracker = (RequestIdTracker)context;
			if (_protocolVersion != ProtocolVersion.FssHttp)
			{
				requestBatch.RequestDataElementCollection.TrackingGroupIds = false;
				requestBatch.ResponseDataElementCollection.TrackingGroupIds = false;
			}
		}
		_protocolWriterNew = OnGetProtocolWriterNew(requestBatch);
		if (_protocolWriterNew != null)
		{
			_protocolWriterNew.WriteRequestBatchOutputStart(requestBatch, _idTracker);
		}
		return requestBatch;
	}

	protected sealed override void OnFinishedExecute(RequestBatch requestBatch, Error highLevelError)
	{
		if (_protocolWriterNew != null)
		{
			_protocolWriterNew.WriteRequestBatchOutputEnd(requestBatch, _idTracker, _deserializedSuccessfully, _protocolVersion, highLevelError);
			OnFinishedProtocolWriter();
			return;
		}
		XmlProtocolWriterBase xmlProtocolWriterBase = OnGetProtocolWriter(requestBatch, highLevelError);
		if (xmlProtocolWriterBase == null)
		{
			return;
		}
		try
		{
			using (new LogScope(ComponentId.HttpRequestHandling, Log.Level.Verbose, "Serializing request"))
			{
				if (highLevelError == null)
				{
					requestBatch.SerializeOutputToProtocol(xmlProtocolWriterBase, _protocolVersion, _idTracker);
				}
				else if (_useLegacyProtocolErrorMode && _protocolVersion == ProtocolVersion.FssHttp && highLevelError.ErrorValue == ErrorValue.IrmDocLibarysOnlySupportWebDav)
				{
					FssHttpProtocol.SerializeRoundtripRequestsWithError(requestBatch, highLevelError, _idTracker, xmlProtocolWriterBase.XmlWriter);
				}
				else if (_deserializedSuccessfully)
				{
					requestBatch.SerializeOutputToProtocol(xmlProtocolWriterBase, _protocolVersion, _idTracker);
				}
				else
				{
					RequestBatch.SerializeOutputWithError(xmlProtocolWriterBase, _protocolVersion, highLevelError);
				}
				xmlProtocolWriterBase.Finish();
			}
		}
		catch (Exception ex)
		{
			highLevelError = ((ex is ErrorException ex2) ? ex2.Error : new Error(ErrorValue.UnhandledException, ex.Message));
			Log.WriteTag(23660505u, ComponentId.HttpRequestHandling, Log.Level.Error, $"RequestBatch response serialization threw: {ex}. Stack: {ex.StackTrace}");
			RequestBatch.SerializeOutputWithError(xmlProtocolWriterBase, _protocolVersion, highLevelError);
		}
		OnFinishedProtocolWriter();
	}

	protected abstract ProtocolReader OnGetProtocolReader();

	protected abstract XmlProtocolWriterBase OnGetProtocolWriter(RequestBatch requestBatch, Error highLevelError);

	protected abstract ProtocolWriterNew OnGetProtocolWriterNew(RequestBatch requestBatch);

	protected virtual void OnFinishedProtocolWriter()
	{
	}
}
