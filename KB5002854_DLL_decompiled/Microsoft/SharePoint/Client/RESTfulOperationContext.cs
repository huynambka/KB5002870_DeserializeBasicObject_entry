using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.ServiceModel;

namespace Microsoft.SharePoint.Client;

public sealed class RESTfulOperationContext
{
	private class RESTfulOperationContextScope : IDisposable, IExtension<OperationContext>
	{
		private OperationContext m_operationContext;

		private RESTfulOperationContext m_restCtx;

		public static RESTfulOperationContextScope Current
		{
			get
			{
				if (OperationContext.Current == null)
				{
					return null;
				}
				return OperationContext.Current.Extensions.Find<RESTfulOperationContextScope>();
			}
		}

		public RESTfulOperationContext RESTfulOperationContext => m_restCtx;

		public RESTfulOperationContextScope(OperationContext operationContext, RESTfulOperationContext restCtx)
		{
			m_operationContext = operationContext;
			m_restCtx = restCtx;
		}

		void IExtension<OperationContext>.Attach(OperationContext owner)
		{
		}

		void IExtension<OperationContext>.Detach(OperationContext owner)
		{
		}

		public void Dispose()
		{
			if (m_operationContext != null)
			{
				m_operationContext.Extensions.Remove(this);
			}
		}
	}

	private RESTfulRequestProcessor m_requestProcessor;

	private string m_responseStreamContentDispositionFileNameQuotedString;

	private Dictionary<string, object> m_resultObjects = new Dictionary<string, object>();

	public static RESTfulOperationContext Current
	{
		get
		{
			if (RESTfulOperationContextScope.Current == null)
			{
				return null;
			}
			return RESTfulOperationContextScope.Current.RESTfulOperationContext;
		}
	}

	public HttpStatusCode? StatusCode { get; set; }

	public Uri Location { get; set; }

	public string ETag { get; set; }

	public string ContentTag { get; set; }

	public string CardActionStatus { get; set; }

	public string CardUpdateInBody { get; set; }

	public string ResponseStreamContentType { get; set; }

	public string ResponseStreamContentRange { get; set; }

	public long ResponseStreamContentLength { get; set; }

	public string ResponseStreamAcceptRanges { get; set; }

	public bool ResponseReturnOriginalStream { get; set; }

	public string ResponseStreamContentDispositionFileNameQuotedString
	{
		get
		{
			return m_responseStreamContentDispositionFileNameQuotedString;
		}
		set
		{
			if (string.IsNullOrEmpty(value) || (value.Length > 2 && value.StartsWith("\"", StringComparison.Ordinal) && value.EndsWith("\"", StringComparison.Ordinal)))
			{
				m_responseStreamContentDispositionFileNameQuotedString = value;
				return;
			}
			m_requestProcessor.ServiceHost.SendTraceTag(6636047u, TraceLevel.Error, "Unexpected ResponseStreamContentDispositionFileNameQuotedString. value={0}", value);
			throw Utility.GetArgumentException("value");
		}
	}

	public string WildcardPath { get; internal set; }

	internal RESTfulRequestProcessor RequestProcessor => m_requestProcessor;

	public ProxyContext ProxyContext => m_requestProcessor.ProxyContext;

	internal RESTfulQuery Query { get; set; }

	internal RESTfulQuery RelativeQuery { get; set; }

	internal Dictionary<string, object> ResultObjects => m_resultObjects;

	private RESTfulOperationContext(RESTfulRequestProcessor requestProcessor)
	{
		if (requestProcessor == null)
		{
			throw new ArgumentNullException("requestProcessor");
		}
		m_requestProcessor = requestProcessor;
	}

	internal void Reset()
	{
		Query = null;
		StatusCode = null;
		ResponseStreamContentType = null;
		WildcardPath = null;
	}

	internal static IDisposable InitCurrent(RESTfulRequestProcessor requestProcessor)
	{
		if (requestProcessor == null)
		{
			throw new ArgumentNullException("requestProcessor");
		}
		OperationContext current = OperationContext.Current;
		RESTfulOperationContextScope rESTfulOperationContextScope = null;
		if (current == null)
		{
			throw new InvalidOperationException();
		}
		rESTfulOperationContextScope = current.Extensions.Find<RESTfulOperationContextScope>();
		if (rESTfulOperationContextScope != null)
		{
			throw new InvalidOperationException();
		}
		RESTfulOperationContext restCtx = new RESTfulOperationContext(requestProcessor);
		rESTfulOperationContextScope = new RESTfulOperationContextScope(current, restCtx);
		current.Extensions.Add(rESTfulOperationContextScope);
		return rESTfulOperationContextScope;
	}
}
