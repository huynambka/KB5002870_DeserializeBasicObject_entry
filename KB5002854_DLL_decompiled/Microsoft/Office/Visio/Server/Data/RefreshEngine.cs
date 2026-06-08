using System;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Calculation;
using Microsoft.Office.Visio.Server.GraphicsServer;
using Microsoft.Office.Visio.Server.Model;
using Microsoft.Office.Visio.Server.TextServices;

namespace Microsoft.Office.Visio.Server.Data;

internal class RefreshEngine
{
	private bool disableConfigChecks;

	private Microsoft.Office.Visio.Server.Model.Page page;

	private RecalcManager recalcManager;

	private Exception recalcException;

	private Guid correlationGuid;

	internal RefreshEngine(bool disableConfigChecks, Microsoft.Office.Visio.Server.Model.Page page)
	{
		this.disableConfigChecks = disableConfigChecks;
		this.page = page;
		recalcManager = new RecalcManager(this.page);
	}

	internal void Refresh(AddonDataSource[] customData)
	{
		DataProviderManager dataProviderManager = null;
		dataProviderManager = DataProviderManager.CreateDataProviderManager(page, ignoreConfigChecks: false);
		if (customData != null)
		{
			for (int i = 0; i < customData.Length; i = checked(i + 1))
			{
				AddonDataProvider addonDataProvider = (AddonDataProvider)dataProviderManager.GetDataProvider(customData[i].Id);
				addonDataProvider.DataSource = customData[i];
			}
		}
		Refresh(dataProviderManager);
	}

	internal void Refresh(DataProviderManager dataManager)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(4285463u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] Refresh triggered on file: {0}", page.OwnerDocument.Info.Url);
		if (dataManager == null || dataManager.DataProviders.Count <= 0)
		{
			return;
		}
		PerfmonDuration val = new PerfmonDuration();
		val.Start(PCID.VsrvVGSDataRefreshTime, PCID.VsrvVGSDataRefreshTimeBase);
		dataManager.ExecuteAsynchronousQueries();
		try
		{
			Microsoft.Office.Visio.Server.Model.Page backgroundPage = page;
			bool flag = false;
			do
			{
				DataRefresh dataRefresh = new DataRefresh(dataManager, backgroundPage);
				dataRefresh.UpdatePage();
				if ((int)dataRefresh.State > 0 && !flag)
				{
					flag = true;
				}
				backgroundPage = backgroundPage.BackgroundPage;
			}
			while (backgroundPage != null);
			page.OwnerDocument.Info.ExistDataBindingConflicts = flag;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(263621u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "refresh failed : {0}", ex.ToString());
			throw;
		}
		finally
		{
			val.End();
		}
	}

	internal void Recalculate()
	{
		ULS.SendTraceTag(263617u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Start recalc for {0}", page.OwnerDocument.Info.Url);
		correlationGuid = ULS.CorrelationGetVisibleID();
		ThreadStart start = delegate
		{
			Recalc(correlationGuid);
		};
		Thread thread = new Thread(start);
		int millisecondsTimeout = (disableConfigChecks ? 3600000 : checked(VisioServerContext.Default.ConfigurationManager.ServiceSettings.MaxRecalcDuration * 1000));
		thread.Start();
		thread.Join(millisecondsTimeout);
		if (thread.IsAlive)
		{
			thread.Abort();
			thread.Join(200);
			if (recalcException is ThreadAbortException)
			{
				recalcException = null;
			}
			ULS.SendTraceTag(263618u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "terminating recalc for {0}", page.OwnerDocument.Info.Url);
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)26));
		}
		if (recalcException != null)
		{
			ULS.SendTraceTag(263619u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "recalc failed for {0} due to {1}", page.OwnerDocument.Info.Url, recalcException.ToString());
			throw recalcException;
		}
		ULS.SendTraceTag(263620u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "End recalc for {0}", page.OwnerDocument.Info.Url);
	}

	private void Recalc(Guid correlationId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		ULS.CorrelationStart(correlationId);
		ThreadTextShared threadTextShared = null;
		PerfmonDuration val = new PerfmonDuration();
		try
		{
			val.Start(PCID.VsrvVGSDataRecalcTime, PCID.VsrvVGSDataRecalcTimeBase);
			threadTextShared = new ThreadTextShared();
			recalcManager.Recalc();
			if (recalcManager.UnsupportedCellRecalcDetected)
			{
				page.OwnerDocument.Info.AddUnsupportFeature(UnsupportedFeatures.UnsupportedCellRecalc);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1878104u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "recalc failed : {0}", ex.ToString());
			recalcException = ex;
		}
		finally
		{
			threadTextShared?.Dispose();
			val.End();
			ULS.CorrelationEnd();
		}
	}
}
