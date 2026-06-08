using System;
using System.Collections.Generic;

namespace Cobalt;

public class RequestBatchLogInterceptor : IDisposable
{
	private RequestBatch _requestBatch;

	private GlobalLogWriter.Interceptor _interceptor;

	private LogStreamWriter _logWriter;

	public RequestBatchLogInterceptor(RequestBatch requestBatch = null)
	{
		if (requestBatch != null)
		{
			Set(requestBatch);
		}
	}

	public void Set(RequestBatch requestBatch)
	{
		if (requestBatch == null)
		{
			throw new ArgumentNullException();
		}
		if (_requestBatch != null)
		{
			throw new InvalidOperationException();
		}
		_requestBatch = requestBatch;
		DiagnosticRequestBatchOption diagnosticRequestBatchOption = _requestBatch.RequestBatchOptions.OptionOrNull<DiagnosticRequestBatchOption>();
		if (diagnosticRequestBatchOption != null)
		{
			_logWriter = new LogStreamWriter(new LogConfigAdvanced((IEnumerable<ComponentId>)diagnosticRequestBatchOption.Input.LoggingTags, diagnosticRequestBatchOption.Input.LoggingLevel));
			_interceptor = new GlobalLogWriter.Interceptor(_logWriter);
		}
	}

	public void Dispose()
	{
		if (_interceptor != null)
		{
			_interceptor.Dispose();
			_interceptor = null;
		}
		if (_requestBatch != null)
		{
			DiagnosticRequestBatchOption diagnosticRequestBatchOption = _requestBatch.RequestBatchOptions.OptionOrNull<DiagnosticRequestBatchOption>();
			if (diagnosticRequestBatchOption != null && _logWriter != null)
			{
				diagnosticRequestBatchOption.Output.Log = _logWriter.FinishAndGetAtom();
				_logWriter = null;
			}
		}
	}
}
