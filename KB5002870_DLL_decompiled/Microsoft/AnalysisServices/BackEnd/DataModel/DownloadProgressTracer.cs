using System;

namespace Microsoft.AnalysisServices.BackEnd.DataModel;

public class DownloadProgressTracer : IDisposable
{
	public delegate void ProgressEventHandler(string tableName, long rowCount);

	private readonly SessionTrace sessionTrace;

	private readonly DataModelingSandbox sandbox;

	private readonly TraceEventHandler traceEventHandler;

	public event ProgressEventHandler ProgressEvent;

	public DownloadProgressTracer(DataModelingSandbox sandbox)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		this.sandbox = sandbox;
		try
		{
			traceEventHandler = new TraceEventHandler(OnTraceEvent);
			sessionTrace = sandbox.AMOServer.SessionTrace;
			if (sessionTrace != null)
			{
				if (!sessionTrace.IsStarted)
				{
					sessionTrace.Start();
				}
				sessionTrace.OnEvent += traceEventHandler;
			}
		}
		catch (Exception)
		{
		}
	}

	public void Dispose()
	{
		try
		{
			if (sessionTrace != null)
			{
				sessionTrace.OnEvent -= traceEventHandler;
			}
		}
		catch (Exception)
		{
		}
	}

	private void OnTraceEvent(object sender, TraceEventArgs e)
	{
		try
		{
			if (this.ProgressEvent == null)
			{
				return;
			}
			string text = null;
			long? num = null;
			if (e != null)
			{
				if (e[(TraceColumn)11] != null)
				{
					text = e.ObjectID;
				}
				if (e[(TraceColumn)10] != null)
				{
					num = e.IntegerData;
				}
			}
			if (string.IsNullOrEmpty(text) || !num.HasValue || num.Value == 0)
			{
				return;
			}
			string tableName;
			if (sandbox.IsTabularMetadata)
			{
				tableName = text;
				if (!sandbox.Tables.ContainsName(tableName))
				{
					return;
				}
			}
			else
			{
				if (!sandbox.Tables.ContainsID(text))
				{
					return;
				}
				tableName = sandbox.GetTableNamefromID(text);
			}
			this.ProgressEvent(tableName, num.Value);
		}
		catch (Exception)
		{
		}
	}
}
