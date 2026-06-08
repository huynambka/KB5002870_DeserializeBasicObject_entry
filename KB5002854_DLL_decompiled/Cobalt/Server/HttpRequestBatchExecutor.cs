using System;
using System.IO;
using System.Net.Mime;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.Server;

public abstract class HttpRequestBatchExecutor : ProtocolRequestBatchExecutor
{
	private readonly HttpCobaltRequestHandler.Request _request;

	private readonly HttpCobaltRequestHandler.Response _response;

	protected HttpRequestBatchExecutor(DisposalEscrow disposal, HttpCobaltRequestHandler.Request request, HttpCobaltRequestHandler.Response response)
		: base(disposal)
	{
		_request = request;
		_response = response;
	}

	protected sealed override ProtocolReader OnGetProtocolReader()
	{
		string text = _request.Headers.Get("Content-Type");
		if (text == null)
		{
			throw new ErrorExceptionTag(23660506u, ErrorValue.UnsupportedMediaType);
		}
		Atom atom = Atom.CreateFromStreamCopy(_request.InputStream);
		if (DebugFlag.IsActive(35022))
		{
			Atom atom2 = atom.MakeAtom(Range.CreateFromFirstAndSize(0, Math.Min(1024L, atom.Length)));
			Log.WriteTag(36549027u, ComponentId.RequestProcessing, Log.Level.Info, "RequestBatchInput:{0}", atom2.ToBase64());
		}
		AtomBuilder atomBuilder = new AtomBuilder();
		StreamWriter streamWriter = new StreamWriter(atomBuilder);
		streamWriter.WriteLine("Content-Type: {0}", text);
		streamWriter.Flush();
		Atom bytes = Atom.CreateFromAtoms(atomBuilder.FinishBuild(), atom);
		return ProtocolReader.Create(CobaltStream.Get(bytes));
	}

	protected sealed override XmlProtocolWriterBase OnGetProtocolWriter(RequestBatch requestBatch, Error highLevelError)
	{
		if (requestBatch == null && highLevelError != null && highLevelError.ErrorValue == ErrorValue.UnsupportedMediaType)
		{
			_response.StatusCode = 415;
			return null;
		}
		return XmlProtocolWriterBase.CreateWriter(ProtocolReader.DataFormat.MultiPartMime, requestBatch, _response.OutputStream, includeSoapEnvelope: true, WriteMultipartMimeResponseHeaders);
	}

	protected sealed override ProtocolWriterNew OnGetProtocolWriterNew(RequestBatch requestBatch)
	{
		if (!Flight.IsActive(3717))
		{
			return null;
		}
		return new XmlProtocolWriterNew(_response.OutputStream, includeSoapEnvelope: true, WriteMultipartMimeResponseHeaders);
	}

	protected override void OnFinishedProtocolWriter()
	{
		ulong responseStreamLength = ProtocolRequestBatchExecutor.GetResponseStreamLength(_response.OutputStream);
		base.OperationResult.ResponseBytes = responseStreamLength;
		_response.AddHeader("Content-Length", responseStreamLength.ToString());
		_response.OutputStream.Flush();
		_response.OutputStream.Close();
	}

	private void WriteMultipartMimeResponseHeaders(string boundary, string startUri)
	{
		ContentType contentType = new ContentType();
		contentType.Boundary = boundary;
		contentType.MediaType = "multipart/related";
		ContentType contentType2 = contentType;
		if (contentType2.Parameters == null)
		{
			throw new CatastrophicBugException();
		}
		contentType2.Parameters.Add("start", "<" + startUri + ">");
		contentType2.Parameters.Add("start-info", "text/xml");
		contentType2.Parameters.Add("type", "application/xop+xml");
		_response.ContentType = contentType2;
		_response.AddHeader("MIME-Version", "1.0");
	}
}
