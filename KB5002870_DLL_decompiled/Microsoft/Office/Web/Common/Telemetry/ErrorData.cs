using System;
using System.Runtime.Serialization;
using System.Threading;

namespace Microsoft.Office.Web.Common.Telemetry;

[DataContract]
public class ErrorData
{
	[DataMember]
	private int _hits;

	public int Hits => _hits;

	[DataMember]
	public string ErrorId { get; private set; }

	[DataMember]
	public DateTime FirstHitUtc { get; private set; }

	private ErrorData()
	{
	}

	public ErrorData(string errorId, DateTime errorTimeUtc, int initialValue = 1)
	{
		ErrorId = errorId;
		FirstHitUtc = errorTimeUtc;
		_hits = initialValue;
	}

	public void Increment()
	{
		Interlocked.Increment(ref _hits);
	}

	public bool Merge(ErrorData e)
	{
		if (ErrorId != e.ErrorId)
		{
			Log.TraceTag(35780112u, (LogCategory)913, Log.Level.Warning, $"Not merging mismatched errors [OriginalId: {ErrorId}, MergeId: {e.ErrorId}");
			return false;
		}
		Interlocked.Add(ref _hits, e.Hits);
		if (e.FirstHitUtc < FirstHitUtc)
		{
			FirstHitUtc = e.FirstHitUtc;
		}
		return true;
	}
}
