using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

internal sealed class SPClientSideFrameworkReliabilityHelper
{
	internal static void ExecuteInReliabilityMonitoredScope<TException>(Action userCodeDelegate, SPReliabilityMonitor monitor, uint expectedFailureTag, Action<Exception> customErrorHandlerDelegate = null, bool reThrow = true) where TException : SPMonitoredScopeException
	{
		try
		{
			userCodeDelegate();
			monitor.Success();
		}
		catch (TException ex)
		{
			if (ex.IsExpectedFailure)
			{
				monitor.ExpectedFailure(expectedFailureTag, ex);
			}
			else
			{
				monitor.UnexpectedFailure(ex);
			}
			customErrorHandlerDelegate?.Invoke(ex);
			if (reThrow)
			{
				throw;
			}
		}
		catch (Exception ex2)
		{
			monitor.UnexpectedFailure(ex2);
			customErrorHandlerDelegate?.Invoke(ex2);
			if (reThrow)
			{
				throw;
			}
		}
	}
}
