using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200108A RID: 4234
	internal sealed class SPClientSideFrameworkReliabilityHelper
	{
		// Token: 0x0600AB25 RID: 43813 RVA: 0x0044D420 File Offset: 0x0044B620
		internal static void ExecuteInReliabilityMonitoredScope<TException>(Action userCodeDelegate, SPReliabilityMonitor monitor, uint expectedFailureTag, Action<Exception> customErrorHandlerDelegate = null, bool reThrow = true) where TException : SPMonitoredScopeException
		{
			try
			{
				userCodeDelegate();
				monitor.Success(null);
			}
			catch (TException ex)
			{
				TException ex2 = (TException)((object)ex);
				if (ex2.IsExpectedFailure)
				{
					monitor.ExpectedFailure(expectedFailureTag, ex2, null);
				}
				else
				{
					monitor.UnexpectedFailure(ex2, null);
				}
				if (customErrorHandlerDelegate != null)
				{
					customErrorHandlerDelegate(ex2);
				}
				if (reThrow)
				{
					throw;
				}
			}
			catch (Exception ex3)
			{
				monitor.UnexpectedFailure(ex3, null);
				if (customErrorHandlerDelegate != null)
				{
					customErrorHandlerDelegate(ex3);
				}
				if (reThrow)
				{
					throw;
				}
			}
		}
	}
}
