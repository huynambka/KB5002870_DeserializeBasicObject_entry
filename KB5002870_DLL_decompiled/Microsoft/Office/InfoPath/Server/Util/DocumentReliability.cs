using System;
using System.Runtime.Serialization;
using System.Threading;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class DocumentReliability
{
	internal static readonly string OutOfMemoryEscalationErrorMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OutOfMemoryBusinessLogicEscalationErrorMessage);

	private Solution _solution;

	private int _businessLogicCallDepth;

	private int BusinessLogicCallDepth
	{
		get
		{
			return _businessLogicCallDepth;
		}
		set
		{
			_businessLogicCallDepth = value;
		}
	}

	internal DocumentReliability(Solution solution)
	{
		_solution = solution;
	}

	internal void InvokeBusinessLogic(Thunk thunk)
	{
		bool flag = false;
		bool flag2 = BusinessLogicCallDepth == 0;
		try
		{
			BusinessLogicCallDepth++;
			if (flag2)
			{
				flag = true;
				thunk();
				flag = false;
			}
			else
			{
				flag = true;
				thunk();
				flag = false;
			}
		}
		catch (Exception ex)
		{
			if (flag && flag2)
			{
				if (ex is OutOfMemoryException)
				{
					try
					{
						Monitoring.LogExceptionTag(1831889518u, MonitoringEvent.IpfsBusinessLogicOutOfMemory, _solution, ex);
						ULS.SendTraceTag(1831889519u, ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Verbose, "OOM exception when calling into business logic: {0}. StackTrace: {1}", ex.Message, ex.StackTrace);
						InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCLRESCALATIONCOUNT);
					}
					catch
					{
					}
					Environment.FailFast(OutOfMemoryEscalationErrorMessage);
				}
				else if (ex is ThreadAbortException)
				{
					try
					{
						Monitoring.LogExceptionTag(1831889520u, MonitoringEvent.IpfsBusinessLogicExceededTimeout, _solution, ex);
					}
					catch
					{
					}
				}
				else if (!(ex is SerializationException))
				{
					Monitoring.LogExceptionTag(1831889521u, MonitoringEvent.IpfsBusinessLogicFailed, _solution, ex);
				}
			}
			throw;
		}
		finally
		{
			BusinessLogicCallDepth--;
		}
	}
}
