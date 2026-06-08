using System;

namespace Microsoft.AnalysisServices.BackEnd;

public static class DataModelingConnectionRetry
{
	public static void ExecuteOperation<T>(DataModelingSandboxConnection connection, bool retryable, ExecuteRetryCode code) where T : Exception
	{
		int currentAttempt = 0;
		while (true)
		{
			try
			{
				code();
				break;
			}
			catch (T ex)
			{
				if (!retryable)
				{
					throw;
				}
				if (!connection.IsAutoReconnectEnabled)
				{
					ExtendedCancelEventArgs e = new ExtendedCancelEventArgs(ex);
					while (!HandleConnectionReconnect(connection))
					{
						if (e.Cancel)
						{
							throw;
						}
					}
				}
				else if (!HandleConnectionRetry(connection, ref currentAttempt))
				{
					throw;
				}
			}
			catch
			{
				if (!retryable)
				{
					throw;
				}
				if (!HandleConnectionRetry(connection, ref currentAttempt))
				{
					throw;
				}
			}
		}
	}

	private static bool HandleConnectionRetry(DataModelingSandboxConnection connection, ref int currentAttempt)
	{
		while (connection.IsAutoReconnectEnabled && connection.NoOfReconnectAttempts > ++currentAttempt)
		{
			if (HandleConnectionReconnect(connection))
			{
				return true;
			}
		}
		return false;
	}

	private static bool HandleConnectionReconnect(DataModelingSandboxConnection connection)
	{
		try
		{
			connection.Reconnect();
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
