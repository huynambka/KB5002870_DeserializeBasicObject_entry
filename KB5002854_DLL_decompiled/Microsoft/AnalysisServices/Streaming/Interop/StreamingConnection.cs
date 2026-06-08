using System;
using Microsoft.AnalysisServices.Streaming.Diagnostics;

namespace Microsoft.AnalysisServices.Streaming.Interop;

public sealed class StreamingConnection : IStreamingConnection, IDisposable
{
	private const int BUFFER_SIZE = 4096;

	private IConnection connection;

	string IStreamingConnection.Database
	{
		get
		{
			try
			{
				return connection.Database.Name;
			}
			catch (Exception e)
			{
				ServerPool.Diagnostics.LogInteropError(e);
				throw;
			}
		}
	}

	string IStreamingConnection.Server
	{
		get
		{
			try
			{
				return connection.Database.Server.ToString();
			}
			catch (Exception e)
			{
				ServerPool.Diagnostics.LogInteropError(e);
				throw;
			}
		}
	}

	internal StreamingConnection(IConnection connection)
	{
		this.connection = connection;
	}

	void IStreamingConnection.Close()
	{
		((IDisposable)this).Dispose();
	}

	void IDisposable.Dispose()
	{
		try
		{
			connection.Close();
		}
		catch (Exception e)
		{
			ServerPool.Diagnostics.LogInteropError(e);
			throw;
		}
	}

	string IStreamingConnection.GetAccessToken(string userId, BIServiceType serviceType, DatabaseAccess access)
	{
		try
		{
			return connection.GetAccessToken(userId, serviceType, access);
		}
		catch (Exception e)
		{
			ServerPool.Diagnostics.LogInteropError(e);
			throw;
		}
	}

	void IStreamingConnection.Trace(TraceLevel traceLevel, string message)
	{
		try
		{
			ServerPool.Diagnostics.LogMessage(traceLevel, message);
		}
		catch
		{
		}
	}

	void IStreamingConnection.ReportQueryExecution(uint elapsedTime, string query)
	{
		try
		{
			WorkbookModelUsageWrapper.RequestComplete(connection.UsageHandle, connection.UserName, (int)elapsedTime);
		}
		catch (Exception e)
		{
			ServerPool.Diagnostics.LogInteropError(e);
		}
	}

	public bool IsLicenseRequired(uint in_uAlgorithmId, uint in_cbAlgorithmParams, byte[] in_algorithmParams, out uint out_cbAdditionalDecisionData, out byte[] out_additionalDecisionData)
	{
		try
		{
			bool result = connection.IsLicenseRequired(in_uAlgorithmId, in_algorithmParams, out out_additionalDecisionData);
			out_cbAdditionalDecisionData = ((out_additionalDecisionData != null) ? ((uint)out_additionalDecisionData.Length) : 0u);
			return result;
		}
		catch (Exception e)
		{
			ServerPool.Diagnostics.LogInteropError(e);
			throw;
		}
	}
}
