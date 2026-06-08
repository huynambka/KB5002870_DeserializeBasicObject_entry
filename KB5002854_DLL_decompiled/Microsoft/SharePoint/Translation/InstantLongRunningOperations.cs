using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class InstantLongRunningOperations : LongRunningOperationJob
{
	internal PreprocessorMemento PreprocessorMemento { get; private set; }

	internal InstantLongRunningOperations(PreprocessorMemento preprocessorMemento)
	{
		CommonUtilities.ConfirmNotNull((object)preprocessorMemento, "preprocessorMemento");
		PreprocessorMemento = preprocessorMemento;
		((LongRunningOperationJob)this).UserCanCancel = true;
		((LongRunningOperationJob)this).RedirectWhenFinished = true;
		((LongRunningOperationJob)this).Title = string.Empty;
		((LongRunningOperationJob)this).StatusDescription = string.Empty;
		((LongRunningOperationJob)this).GearsImageUrl = "/_layouts/Images/progress-circle-24.gif";
		((LongRunningOperationJob)this).MillisecondsToWaitForFinish = 500;
	}

	public override void DoWork()
	{
		//IL_0091: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		SyncProcessor syncProcessor = null;
		if (ULS.CorrelationGetVisibleID() == Guid.Empty)
		{
			ULS.CorrelationStart();
		}
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("InstantLongRunningOperations.DoWork", 5000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
			{
				(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
				(ISPScopedPerformanceMonitor)new SPRequestUsageCounter()
			});
			try
			{
				using JobPreprocessor jobPreprocessor = PreprocessorMemento.CreatePreprocessor();
				PreprocessorMemento = null;
				for (syncProcessor = jobPreprocessor.Process(((LongRunningOperationJob)this).Site); syncProcessor != null; syncProcessor = syncProcessor.Process())
				{
					syncProcessor.LongRunningOperationWrapper = (LongRunningOperationJob)(object)this;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2209676u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "InstantLongRunningOperation.DoWork: Failed with exception. (Site: {0}, Exception: {1})", ((LongRunningOperationJob)this).Site, ex2);
			throw;
		}
		finally
		{
			((LongRunningOperationJob)this).UpdateStatus();
		}
	}
}
