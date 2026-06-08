using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;
using Microsoft.SharePoint.WebTemplateExtensions.Actions;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions;

internal class ExecutionEngine : WebTemplateExtensionsFeatureReceiver.IExecutionEngine
{
	internal const int MAX_STAGE_COUNT = 30;

	private IStorageProvider _storageProvider;

	private ISiteScriptManager _siteScriptManager;

	private Action<ActionRegistry, SPWeb, ActionTrigger> _initializeRegistryDelegate;

	private readonly Guid MaxStageCountKillSwitchGuid = new Guid("5218e7f4-ee47-4e2e-99b6-83642d29007a");

	public ActionRegistry ActionRegistry { get; private set; }

	public IProgressMonitor ProgressMonitor { get; private set; }

	public ExecutionEngine()
		: this(null, null, null, null)
	{
	}

	public ExecutionEngine(ISiteScriptManager siteScriptManager = null, IProgressMonitor progressMonitor = null, IStorageProvider storageProvider = null, Action<ActionRegistry, SPWeb, ActionTrigger> initializeRegistryDelegate = null)
	{
		_storageProvider = storageProvider;
		_siteScriptManager = siteScriptManager;
		ProgressMonitor = progressMonitor;
		_initializeRegistryDelegate = initializeRegistryDelegate;
	}

	public void RunSiteDesign(SPWeb web, SiteDesignMetadata siteDesignMetadata, string trigger)
	{
		RunSiteDesign(web, new SiteDesignMetadataLoader(siteDesignMetadata), trigger);
	}

	public void RunSiteDesign(SPWeb web, Guid id, string trigger)
	{
		RunSiteDesign(web, new SiteDesignMetadataLoader(id), trigger);
	}

	private void RunSiteDesign(SPWeb web, SiteDesignMetadataLoader siteDesignMetadataLoader, string triggerMethod)
	{
		ActionTrigger result = ActionTrigger.Default;
		if (!Enum.TryParse<ActionTrigger>(triggerMethod, out result))
		{
			result = ActionTrigger.Default;
		}
		if (_storageProvider == null)
		{
			_storageProvider = new StorageProvider(web.Site.SafeSubScriptionId);
		}
		if (_siteScriptManager == null)
		{
			_siteScriptManager = new SiteScriptManager(_storageProvider);
		}
		if (ProgressMonitor == null)
		{
			ProgressMonitor = new ProgressMonitor(new ProgressWriter(web));
		}
		if (_initializeRegistryDelegate == null)
		{
			ActionRegistry = _initializeRegistry(web, result);
		}
		else
		{
			ActionRegistry = new ActionRegistry();
			_initializeRegistryDelegate(ActionRegistry, web, result);
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.ExecutionEngine.RunSiteDesign", TaggingUtilities.ReserveTag(22111383u), TaggingUtilities.ReserveTag(22111384u), TaggingUtilities.ReserveTag(22111385u));
		SiteDesign siteDesign = _siteScriptManager.LoadSiteDesign(siteDesignMetadataLoader, ActionRegistry);
		if (siteDesign == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22816257u), "Unable to load implicit SiteDesign");
			return;
		}
		if (siteDesign.metadata == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22816256u), "Implicit SiteDesign has no metadata");
			return;
		}
		if (!SPKillSwitch.IsActivated(MaxStageCountKillSwitchGuid, "11/27/2017", "MaxStageCount"))
		{
			int num = 0;
			for (int i = 0; i < siteDesign.scripts.Count; i++)
			{
				SiteScript siteScript = siteDesign.scripts[i];
				for (int j = 0; j < siteScript.actions.Count; j++)
				{
					num += siteScript.actions[j].stages.Count;
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stages", num);
			if (web != null)
			{
				uint tag = TaggingUtilities.ReserveTag(34719174u);
				SPReliabilityMonitorBase.WriteUsageTag(tag, "ExecutionEngine.RunSiteDesign.WriteStageCount", null, web.Site.SafeSubScriptionId, dictionary);
			}
			if (num > 30)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25823255u), "Too many stages", dictionary);
				return;
			}
		}
		if (ProgressMonitor.ProgressWriter != null)
		{
			ProgressMonitor.ProgressWriter.WriteStages(siteDesign);
		}
		ULS.SendTraceTag(22410969u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.ExecutionEngine.RunSiteDesign: SiteDesign {0} has {1} SiteScripts associated with it", siteDesign.metadata.Id, siteDesign.scripts.Count);
		if (siteDesign.scripts.Count > 0)
		{
			SPSite sPSite = null;
			SPWeb web2 = null;
			using SPMonitoredScope sPMonitoredScope = EngineUtilities.GetMonitoredScope("WebTemplateExtensions.ExecutionEngine.RunSiteDesignScope", TraceSeverity.Medium);
			try
			{
				for (int k = 0; k < siteDesign.scripts.Count; k++)
				{
					SiteScript siteScript2 = siteDesign.scripts[k];
					for (int l = 0; l < siteScript2.actions.Count; l++)
					{
						if (sPSite == null && web != null)
						{
							sPSite = new SPSite(web.Url);
							web2 = sPSite.OpenWeb();
						}
						ScriptAction scriptAction = siteScript2.actions[l];
						scriptAction.actionHandler.Execute(web2, scriptAction, siteScript2.bindata, ProgressMonitor.CreateProgressUpdater(siteScript2, k, l));
						if (!scriptAction.actionHandler.IsWebReusable)
						{
							TryDisposeWebAndSite(web2, sPSite);
							web2 = null;
							sPSite = null;
						}
					}
				}
			}
			finally
			{
				TryDisposeWebAndSite(web2, sPSite);
			}
			if (sPMonitoredScope != null)
			{
				ULS.SendTraceTag(36500891u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.ExecutionEngine.RunSiteDesign: SQL Query Count: {0}, Time: {1}", sPMonitoredScope.m_SqlQueryCounter.TotalQueryCount, sPMonitoredScope.m_ExecutionTime.ElapsedTime.ToString());
				if (sPMonitoredScope.m_ExecutionTime.ElapsedTime.Seconds >= 12)
				{
					ULS.SendTraceTag(36500892u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.ExecutionEngine.RunSiteDesign: Run took very long");
				}
			}
		}
		else
		{
			ULS.SendTraceTag(22410973u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.ExecutionEngine.RunSiteDesign: SiteDesign {0} has no SiteScripts associated with it", siteDesign.metadata.Id);
		}
		sPReliabilityMonitor.Success();
	}

	private void TryDisposeWebAndSite(SPWeb web, SPSite site)
	{
		try
		{
			web?.Dispose();
		}
		finally
		{
			try
			{
				site?.Dispose();
			}
			catch
			{
			}
		}
	}

	private ActionRegistry _initializeRegistry(SPWeb web, ActionTrigger trigger)
	{
		ActionHandlerParameters actionHandlerParameters = new ActionHandlerParameters(web.Url, web.UICulture, trigger);
		return ActionRegistry.GetDefaultActionRegistry(actionHandlerParameters);
	}
}
