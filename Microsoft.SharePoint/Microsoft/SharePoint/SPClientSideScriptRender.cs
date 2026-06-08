using System;
using System.Collections.Generic;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Newtonsoft.Json;

namespace Microsoft.SharePoint
{
	// Token: 0x020012F2 RID: 4850
	internal sealed class SPClientSideScriptRender : IDeferredRenderWithControlledFlush, IDeferredRender
	{
		// Token: 0x0600BFC3 RID: 49091 RVA: 0x004D90CA File Offset: 0x004D72CA
		public SPClientSideScriptRender(Guid clientSideApplicationId, Guid[] clientSideComponentIds)
			: this(clientSideApplicationId, clientSideComponentIds, false, true, DeferredRenderPriority.Low)
		{
		}

		// Token: 0x0600BFC4 RID: 49092 RVA: 0x004D90DC File Offset: 0x004D72DC
		public SPClientSideScriptRender(Guid clientSideApplicationId, Guid[] clientSideComponentIds, bool writeComponentIdsInWindow, bool skipFlush, DeferredRenderPriority priority)
		{
			this.m_writeComponentIdsInWindow = writeComponentIdsInWindow;
			this.m_skipFlush = skipFlush;
			this.m_priority = priority;
			this.m_clientSideApplicationId = clientSideApplicationId;
			this.m_clientSideComponentIds = clientSideComponentIds;
			if (!SPKillSwitch.IsActivated(SPClientSideScriptRender.InitializeDevCookieEarlyKillSwitch, "2017/6/28", "Initialize Dev Cookie before PostRender"))
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
				{
					this.m_devCookie = RacerUtility.Instantiate<IClientSideDevCookie>(SPClientSideScriptRender.ClientSideDevCookieClassName, "SPClientSideScriptRender");
					return;
				}
				this.m_devCookie = new SPClientSideDevCookie();
			}
		}

		// Token: 0x17003990 RID: 14736
		// (get) Token: 0x0600BFC5 RID: 49093 RVA: 0x004D9169 File Offset: 0x004D7369
		public DeferredRenderPriority Priority
		{
			get
			{
				return this.m_priority;
			}
		}

		// Token: 0x0600BFC6 RID: 49094 RVA: 0x004D9171 File Offset: 0x004D7371
		public bool SkipFlush()
		{
			return this.m_skipFlush;
		}

		// Token: 0x0600BFC7 RID: 49095 RVA: 0x004D917C File Offset: 0x004D737C
		public void PostRender(HtmlTextWriter writer)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPClientSideScriptRender.PostRender", TaggingUtilities.ReserveTag(22062230U), TaggingUtilities.ReserveTag(22062231U), TaggingUtilities.ReserveTag(22062232U), SPLogType.Engagement, null))
			{
				using (new SPMonitoredScope("SPClientSideScriptRenderMonitoredScope", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(),
					new SPSqlQueryCounter()
				}))
				{
					try
					{
						if (this.m_clientSideApplicationId == Guid.Empty)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062233U), "Client side application Id is null or empty, can not render.", null);
						}
						else
						{
							try
							{
								this.WriteComponentIdsInWindow(writer);
								IClientSidePageGenerator clientSidePageGenerator;
								if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
								{
									clientSidePageGenerator = RacerUtility.Instantiate<IClientSidePageGenerator>(SPClientSideScriptRender.ClientSidePageGeneratorClassName, "SPClientSideScriptRender.PostRender");
								}
								else
								{
									clientSidePageGenerator = new ClientSidePageGenerator();
								}
								if (!SPKillSwitch.IsActivated(SPClientSideScriptRender.InitializeDevCookieEarlyKillSwitch, "2017/6/28", "Initialize Dev Cookie before PostRender"))
								{
									clientSidePageGenerator.Initialize(this.m_clientSideApplicationId, this.m_clientSideComponentIds, null, this.m_devCookie);
								}
								else
								{
									clientSidePageGenerator.Initialize(this.m_clientSideApplicationId, this.m_clientSideComponentIds, null, null);
								}
								clientSidePageGenerator.RenderScript(writer, false);
								if (this.m_clientSideComponentIds == null || this.m_clientSideComponentIds.Length == 0)
								{
									ULS.SendTraceTag(22290657U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "SPClientSideScriptRender: no client-side component Ids provided");
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22290658U), "SPClientSideScriptRender: no client-side component Ids provided", null);
								}
								else
								{
									spreliabilityMonitor.Success(null);
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(22290659U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "[SPClientSideScriptRender.PostRender] Failed to render SPFx code. Internal error: {0}", new object[] { ex });
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22290688U), "Failed to render SPFx code.", null);
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(22062238U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "RenderClientSideFramework encountered exception: {0}.", new object[] { ex2 });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062239U), ex2, null);
					}
				}
			}
		}

		// Token: 0x0600BFC8 RID: 49096 RVA: 0x004D93C8 File Offset: 0x004D75C8
		private void WriteComponentIdsInWindow(HtmlTextWriter writer)
		{
			List<Guid> list = new List<Guid>();
			list.Add(this.m_clientSideApplicationId);
			if (this.m_clientSideComponentIds != null && this.m_clientSideComponentIds.Length > 0)
			{
				list.AddRange(this.m_clientSideComponentIds);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Script);
			writer.WriteLine("//<!--");
			if (this.m_writeComponentIdsInWindow)
			{
				string text = "window._spClientSideComponentIds=" + JsonConvert.SerializeObject(list) + ";";
				writer.Write(text);
			}
			writer.WriteLine("//-->");
			writer.RenderEndTag();
		}

		// Token: 0x0400710C RID: 28940
		private bool m_writeComponentIdsInWindow;

		// Token: 0x0400710D RID: 28941
		private bool m_skipFlush = true;

		// Token: 0x0400710E RID: 28942
		private DeferredRenderPriority m_priority = DeferredRenderPriority.Low;

		// Token: 0x0400710F RID: 28943
		private Guid m_clientSideApplicationId;

		// Token: 0x04007110 RID: 28944
		private Guid[] m_clientSideComponentIds;

		// Token: 0x04007111 RID: 28945
		private IClientSideDevCookie m_devCookie;

		// Token: 0x04007112 RID: 28946
		private static readonly string ClientSidePageGeneratorClassName = "ClientSidePageGenerator";

		// Token: 0x04007113 RID: 28947
		private static readonly string ClientSideDevCookieClassName = "SPClientSideDevCookie";

		// Token: 0x04007114 RID: 28948
		internal static readonly Guid RenderScriptKillSwitch = new Guid("{80CCF6F2-729B-4A68-B7A1-1AF110A03D39}");

		// Token: 0x04007115 RID: 28949
		internal static readonly Guid InitializeDevCookieEarlyKillSwitch = new Guid("{61B33016-BD7C-436B-8E31-2A5A2FF7BAF8}");
	}
}
