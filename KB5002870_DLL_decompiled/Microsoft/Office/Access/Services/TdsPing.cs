using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class TdsPing
{
	private const int TimeOut = 30000;

	private const int SqlAzurePort = 1433;

	private static readonly byte[] RequestBuffer = new byte[47]
	{
		18, 1, 0, 47, 0, 0, 1, 0, 0, 0,
		26, 0, 6, 1, 0, 32, 0, 1, 2, 0,
		33, 0, 1, 3, 0, 34, 0, 4, 4, 0,
		38, 0, 1, 255, 9, 0, 0, 0, 0, 0,
		1, 0, 184, 13, 0, 0, 1
	};

	private static readonly byte[] ExpectedResponseBuffer = new byte[43]
	{
		4, 1, 0, 43, 0, 0, 1, 0, 0, 0,
		26, 0, 6, 1, 0, 32, 0, 1, 2, 0,
		33, 0, 1, 3, 0, 34, 0, 0, 4, 0,
		34, 0, 1, 255, 11, 0, 4, 223, 0, 2,
		1, 0, 1
	};

	internal SocketError Status { get; private set; }

	public Exception ReceivedException { get; private set; }

	public static void TestConnection(SecureSqlConnection connection)
	{
		string dataSource = connection.DataSource;
		try
		{
			if (!DataHost.ServerIsSQLAzure(connection))
			{
				return;
			}
			TdsPing tdsPing = new TdsPing();
			if (!tdsPing.PingSqlAzure(dataSource))
			{
				ULS.SendTraceTag(6099539u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "TDSPing to server '{0}' failed. Ping Status : '{1}'", dataSource, tdsPing.Status);
				if (tdsPing.ReceivedException != null)
				{
					ULSEvent.eventAccSrvSqlAzurePingFailedWithException.Send(dataSource, tdsPing.Status.ToString(), tdsPing.ReceivedException.ToString());
				}
				else
				{
					ULSEvent.eventAccSrvSqlAzurePingFailed.Send(dataSource, tdsPing.Status.ToString());
				}
			}
			else
			{
				ULSEvent.eventAccSrvSqlAzurePingSucceeded.Send(dataSource, tdsPing.Status.ToString());
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6099540u, ULSCat.msoulscat_ACCSRV_Database, ex, "SqlRetryUtil.ExecuteTransactionalSession: Received exception while performing ping to server '{0}'", dataSource);
			ULSEvent.eventAccSrvSqlAzurePingCouldNotBePerformed.Send(dataSource, ex.ToString());
		}
	}

	public bool PingSqlAzure(string hostName)
	{
		return Send(hostName, 1433);
	}

	public bool Send(string hostName, int port)
	{
		Status = SocketError.Success;
		ReceivedException = null;
		int num = 0;
		Stopwatch stopwatch = new Stopwatch();
		byte[] array = new byte[ExpectedResponseBuffer.Length];
		ULS.SendTraceTag(6099541u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "TdsPing.Send: Pinging host '{0}' at port '{1}'", hostName, port);
		try
		{
			using TcpClient tcpClient = new TcpClient();
			stopwatch.Restart();
			tcpClient.Connect(hostName, port);
			using (NetworkStream networkStream = tcpClient.GetStream())
			{
				networkStream.ReadTimeout = 30000;
				networkStream.WriteTimeout = 30000;
				ULS.SendTraceTag(6099542u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "TdsPing.Send: Sending SqlAzure prelogin request to ping host '{0}' at port '{1}'. Start", hostName, port);
				stopwatch.Restart();
				networkStream.Write(RequestBuffer, 0, RequestBuffer.Length);
				do
				{
					num += networkStream.Read(array, num, array.Length);
				}
				while (networkStream.DataAvailable);
			}
			stopwatch.Stop();
			tcpClient.Close();
			if (array.SequenceEqual(ExpectedResponseBuffer))
			{
				Status = SocketError.Success;
				ULS.SendTraceTag(6099543u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "TdsPing.Send: Succeeded to ping host '{0}' at port '{1}'. Time: {2} milliseconds.", hostName, port, stopwatch.ElapsedMilliseconds);
				return true;
			}
			Status = SocketError.SocketError;
			StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
			byte[] array2 = array;
			foreach (byte b in array2)
			{
				stringBuilder.AppendFormat("{0:x2}", b);
			}
			ULS.SendTraceTag(6099544u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "TdsPing.Send: Failed to ping host '{0}' at port '{1}'. Received unexpected SqlAzure response: '{2}'", hostName, port, stringBuilder.ToString());
			return false;
		}
		catch (IOException ex)
		{
			stopwatch.Stop();
			ReceivedException = ex;
			Status = SocketError.TimedOut;
			ULS.SendTraceTag(6099545u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "TdsPing.Send: Failed to ping host '{0}' at port '{1}'. Time out after {2} milliseconds. Exception Thrown: {3}", hostName, port, stopwatch.ElapsedMilliseconds, ex.Message);
			return false;
		}
		catch (SocketException ex2)
		{
			stopwatch.Stop();
			ReceivedException = ex2;
			if (ex2.SocketErrorCode == SocketError.TimedOut)
			{
				Status = SocketError.TimedOut;
				ULS.SendTraceTag(6099546u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "TdsPing.Send: Failed to ping host '{0}' at port '{1}'. Connect request timed out after {2} milliseconds. Exception Thrown: {3}", hostName, port, stopwatch.ElapsedMilliseconds, ex2.Message);
			}
			else
			{
				Status = ex2.SocketErrorCode;
				ULS.SendTraceTag(6099547u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "TdsPing.Send: Failed to ping host '{0}' at port '{1}'. Status returned: '{2}'. Socket Exception Thrown: {3}", hostName, port, Status, ex2.Message);
			}
			return false;
		}
		catch (Exception ex3)
		{
			Status = SocketError.SocketError;
			ReceivedException = ex3;
			ULS.SendTraceTag(6099548u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "TdsPing.Send: Failed to ping host '{0}' at port '{1}'. Status should be discarded. Exception Thrown: '{2}'", hostName, port, ex3.ToString());
			throw;
		}
		finally
		{
			ULS.SendTraceTag(6099549u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "TdsPing.Send: Finishing to ping host '{0}' at port '{1}'.", hostName, port);
		}
	}
}
