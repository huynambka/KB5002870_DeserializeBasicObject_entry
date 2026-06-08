using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;

namespace System.Web.Http.Tracing;

[DebuggerDisplay("Category: {Category}, Operation: {Operation}, Level: {Level}, Kind: {Kind}")]
public class TraceRecord
{
	private TraceKind _traceKind;

	private TraceLevel _traceLevel;

	private Lazy<Dictionary<object, object>> _properties = new Lazy<Dictionary<object, object>>(() => new Dictionary<object, object>());

	public string Category { get; set; }

	public Exception Exception { get; set; }

	public TraceKind Kind
	{
		get
		{
			return _traceKind;
		}
		set
		{
			TraceKindHelper.Validate(value, "value");
			_traceKind = value;
		}
	}

	public TraceLevel Level
	{
		get
		{
			return _traceLevel;
		}
		set
		{
			TraceLevelHelper.Validate(value, "value");
			_traceLevel = value;
		}
	}

	public string Message { get; set; }

	public string Operation { get; set; }

	public string Operator { get; set; }

	public Dictionary<object, object> Properties => _properties.Value;

	public HttpRequestMessage Request { get; private set; }

	public Guid RequestId { get; private set; }

	public HttpStatusCode Status { get; set; }

	public DateTime Timestamp { get; private set; }

	public TraceRecord(HttpRequestMessage request, string category, TraceLevel level)
	{
		Timestamp = DateTime.UtcNow;
		Request = request;
		RequestId = request?.GetCorrelationId() ?? Guid.Empty;
		Category = category;
		Level = level;
	}
}
