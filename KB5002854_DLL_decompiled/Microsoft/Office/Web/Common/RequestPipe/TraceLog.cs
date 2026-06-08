using System;
using System.Runtime.Serialization;
using System.Text;

namespace Microsoft.Office.Web.Common.RequestPipe;

[DataContract]
public class TraceLog
{
	private const int MaxTraceLength = 6144;

	[DataMember]
	private StringBuilder _trace;

	public TraceLog()
	{
		_trace = new StringBuilder();
	}

	public void SetConvertingMachine(string machine)
	{
		AddTrace("Converting machine: {0}", machine);
	}

	public void SetStartingQueuePosition(int pos)
	{
		AddTrace("Starting queue position: {0}", pos);
	}

	public void SetDocumentDownloadTime(TimeSpan documentDownloadTime)
	{
		AddTrace("Document Download Time: {0}", documentDownloadTime);
	}

	public void SetDocumentOpenTime(TimeSpan documentOpenTime)
	{
		AddTrace("Document Open Time: {0}", documentOpenTime);
	}

	public void SetResponseTime(TimeSpan responseTime)
	{
		AddTrace("Response Time: {0}", responseTime);
	}

	public void SetUploadBundleStatus(bool success)
	{
		AddTrace("Upload bundle status: {0}", success.ToString());
	}

	public void AddException(Exception e)
	{
		AddTrace("Exception: {0}", e.ToString());
	}

	public void AddTrace(TraceLog trace)
	{
		AddTrace(trace.ToString(), addTimeStamp: false);
	}

	public override string ToString()
	{
		return _trace.ToString();
	}

	public void AddTrace(string formatString, params object[] data)
	{
		if (data != null)
		{
			string trace = string.Format(formatString, data);
			AddTrace(trace);
		}
		else
		{
			AddTrace(formatString);
		}
	}

	public void AddAssert(string formatString, params object[] data)
	{
		string[] array = ((data != null) ? string.Format(formatString, data) : formatString).Split('\n');
		int num = 4;
		for (int i = 0; i < num && i < array.Length; i = checked(i + 1))
		{
			if (!string.IsNullOrEmpty(array[i].Trim()))
			{
				AddTrace((i > 0) ? ("   " + array[i]) : array[i], i == 0);
			}
		}
	}

	public void AddTrace(string trace)
	{
		AddTrace(trace, addTimeStamp: true);
	}

	public void AddTrace(string trace, bool addTimeStamp)
	{
		if (_trace.Length <= 6144 && !string.IsNullOrEmpty(trace))
		{
			if (addTimeStamp)
			{
				_trace.Append(DateTime.Now.ToString("yy/MM/dd HH/mm/ss.ff") + ": ");
			}
			_trace.Append(trace.TrimEnd());
			_trace.Append('\n');
		}
	}
}
