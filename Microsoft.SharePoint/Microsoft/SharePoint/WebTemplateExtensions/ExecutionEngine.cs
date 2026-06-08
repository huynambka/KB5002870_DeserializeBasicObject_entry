using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;
using Microsoft.SharePoint.WebTemplateExtensions.Actions;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions
{
	// Token: 0x020038F5 RID: 14581
	internal class ExecutionEngine : WebTemplateExtensionsFeatureReceiver.IExecutionEngine
	{
		// Token: 0x1700A98E RID: 43406
		// (get) Token: 0x06021C35 RID: 138293 RVA: 0x00BC69C4 File Offset: 0x00BC4BC4
		// (set) Token: 0x06021C36 RID: 138294 RVA: 0x00BC69CC File Offset: 0x00BC4BCC
		public ActionRegistry ActionRegistry { get; private set; }

		// Token: 0x1700A98F RID: 43407
		// (get) Token: 0x06021C37 RID: 138295 RVA: 0x00BC69D5 File Offset: 0x00BC4BD5
		// (set) Token: 0x06021C38 RID: 138296 RVA: 0x00BC69DD File Offset: 0x00BC4BDD
		public IProgressMonitor ProgressMonitor { get; private set; }

		// Token: 0x06021C39 RID: 138297 RVA: 0x00BC69E6 File Offset: 0x00BC4BE6
		public ExecutionEngine()
			: this(null, null, null, null)
		{
		}

		// Token: 0x06021C3A RID: 138298 RVA: 0x00BC69F2 File Offset: 0x00BC4BF2
		public ExecutionEngine(ISiteScriptManager siteScriptManager = null, IProgressMonitor progressMonitor = null, IStorageProvider storageProvider = null, Action<ActionRegistry, SPWeb, ActionTrigger> initializeRegistryDelegate = null)
		{
			this._storageProvider = storageProvider;
			this._siteScriptManager = siteScriptManager;
			this.ProgressMonitor = progressMonitor;
			this._initializeRegistryDelegate = initializeRegistryDelegate;
		}

		// Token: 0x06021C3B RID: 138299 RVA: 0x00BC6A27 File Offset: 0x00BC4C27
		public void RunSiteDesign(SPWeb web, SiteDesignMetadata siteDesignMetadata, string trigger)
		{
			this.RunSiteDesign(web, new SiteDesignMetadataLoader(siteDesignMetadata), trigger);
		}

		// Token: 0x06021C3C RID: 138300 RVA: 0x00BC6A37 File Offset: 0x00BC4C37
		public void RunSiteDesign(SPWeb web, Guid id, string trigger)
		{
			this.RunSiteDesign(web, new SiteDesignMetadataLoader(id), trigger);
		}

		// Token: 0x06021C3D RID: 138301 RVA: 0x00BC6A48 File Offset: 0x00BC4C48
		private void RunSiteDesign(SPWeb web, SiteDesignMetadataLoader siteDesignMetadataLoader, string triggerMethod)
		{
			ActionTrigger actionTrigger = ActionTrigger.Default;
			if (!Enum.TryParse<ActionTrigger>(triggerMethod, out actionTrigger))
			{
				actionTrigger = ActionTrigger.Default;
			}
			if (this._storageProvider == null)
			{
				this._storageProvider = new StorageProvider(web.Site.SafeSubScriptionId);
			}
			if (this._siteScriptManager == null)
			{
				this._siteScriptManager = new SiteScriptManager(this._storageProvider);
			}
			if (this.ProgressMonitor == null)
			{
				this.ProgressMonitor = new ProgressMonitor(new ProgressWriter(web));
			}
			if (this._initializeRegistryDelegate == null)
			{
				this.ActionRegistry = this._initializeRegistry(web, actionTrigger);
			}
			else
			{
				this.ActionRegistry = new ActionRegistry();
				this._initializeRegistryDelegate(this.ActionRegistry, web, actionTrigger);
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.ExecutionEngine.RunSiteDesign", TaggingUtilities.ReserveTag(22111383U), TaggingUtilities.ReserveTag(22111384U), TaggingUtilities.ReserveTag(22111385U), SPLogType.Engagement, null))
			{
				SiteDesign siteDesign = this._siteScriptManager.LoadSiteDesign(siteDesignMetadataLoader, this.ActionRegistry);
				if (siteDesign == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22816257U), "Unable to load implicit SiteDesign", null);
				}
				else if (siteDesign.metadata == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22816256U), "Implicit SiteDesign has no metadata", null);
				}
				else
				{
					if (!SPKillSwitch.IsActivated(this.MaxStageCountKillSwitchGuid, "11/27/2017", "MaxStageCount"))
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
							uint num2 = TaggingUtilities.ReserveTag(34719174U);
							SPReliabilityMonitorBase.WriteUsageTag(num2, "ExecutionEngine.RunSiteDesign.WriteStageCount", null, web.Site.SafeSubScriptionId, dictionary, null);
						}
						if (num > 30)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25823255U), "Too many stages", dictionary);
							return;
						}
					}
					if (this.ProgressMonitor.ProgressWriter != null)
					{
						this.ProgressMonitor.ProgressWriter.WriteStages(siteDesign);
					}
					ULS.SendTraceTag(22410969U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.ExecutionEngine.RunSiteDesign: SiteDesign {0} has {1} SiteScripts associated with it", new object[]
					{
						siteDesign.metadata.Id,
						siteDesign.scripts.Count
					});
					if (siteDesign.scripts.Count > 0)
					{
						SPSite spsite = null;
						SPWeb spweb = null;
						using (SPMonitoredScope monitoredScope = EngineUtilities.GetMonitoredScope("WebTemplateExtensions.ExecutionEngine.RunSiteDesignScope", TraceSeverity.Medium))
						{
							try
							{
								for (int k = 0; k < siteDesign.scripts.Count; k++)
								{
									SiteScript siteScript2 = siteDesign.scripts[k];
									for (int l = 0; l < siteScript2.actions.Count; l++)
									{
										if (spsite == null && web != null)
										{
											spsite = new SPSite(web.Url);
											spweb = spsite.OpenWeb();
										}
										ScriptAction scriptAction = siteScript2.actions[l];
										scriptAction.actionHandler.Execute(spweb, scriptAction, siteScript2.bindata, this.ProgressMonitor.CreateProgressUpdater(siteScript2, k, l));
										if (!scriptAction.actionHandler.IsWebReusable)
										{
											this.TryDisposeWebAndSite(spweb, spsite);
											spweb = null;
											spsite = null;
										}
									}
								}
							}
							finally
							{
								this.TryDisposeWebAndSite(spweb, spsite);
							}
							if (monitoredScope != null)
							{
								ULS.SendTraceTag(36500891U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.ExecutionEngine.RunSiteDesign: SQL Query Count: {0}, Time: {1}", new object[]
								{
									monitoredScope.m_SqlQueryCounter.TotalQueryCount,
									monitoredScope.m_ExecutionTime.ElapsedTime.ToString()
								});
								if (monitoredScope.m_ExecutionTime.ElapsedTime.Seconds >= 12)
								{
									ULS.SendTraceTag(36500892U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.ExecutionEngine.RunSiteDesign: Run took very long");
								}
							}
							goto IL_0416;
						}
					}
					ULS.SendTraceTag(22410973U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebTemplateExtensions.ExecutionEngine.RunSiteDesign: SiteDesign {0} has no SiteScripts associated with it", new object[] { siteDesign.metadata.Id });
					IL_0416:
					spreliabilityMonitor.Success(null);
				}
			}
		}

		// Token: 0x06021C3E RID: 138302 RVA: 0x00BC6ECC File Offset: 0x00BC50CC
		private void TryDisposeWebAndSite(SPWeb web, SPSite site)
		{
			try
			{
				if (web != null)
				{
					web.Dispose();
				}
			}
			finally
			{
				try
				{
					if (site != null)
					{
						site.Dispose();
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06021C3F RID: 138303 RVA: 0x00BC6F10 File Offset: 0x00BC5110
		private ActionRegistry _initializeRegistry(SPWeb web, ActionTrigger trigger)
		{
			ActionHandlerParameters actionHandlerParameters = new ActionHandlerParameters(web.Url, web.UICulture, trigger);
			return ActionRegistry.GetDefaultActionRegistry(actionHandlerParameters);
		}

		// Token: 0x0401B24B RID: 111179
		internal const int MAX_STAGE_COUNT = 30;

		// Token: 0x0401B24C RID: 111180
		private IStorageProvider _storageProvider;

		// Token: 0x0401B24D RID: 111181
		private ISiteScriptManager _siteScriptManager;

		// Token: 0x0401B24E RID: 111182
		private Action<ActionRegistry, SPWeb, ActionTrigger> _initializeRegistryDelegate;

		// Token: 0x0401B24F RID: 111183
		private readonly Guid MaxStageCountKillSwitchGuid = new Guid("5218e7f4-ee47-4e2e-99b6-83642d29007a");
	}
}
