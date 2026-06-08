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

namespace Microsoft.SharePoint;

internal sealed class SPClientSideScriptRender : IDeferredRenderWithControlledFlush, IDeferredRender
{
	private bool m_writeComponentIdsInWindow;

	private bool m_skipFlush = true;

	private DeferredRenderPriority m_priority = DeferredRenderPriority.Low;

	private Guid m_clientSideApplicationId;

	private Guid[] m_clientSideComponentIds;

	private IClientSideDevCookie m_devCookie;

	private static readonly string ClientSidePageGeneratorClassName = "ClientSidePageGenerator";

	private static readonly string ClientSideDevCookieClassName = "SPClientSideDevCookie";

	internal static readonly Guid RenderScriptKillSwitch = new Guid("{80CCF6F2-729B-4A68-B7A1-1AF110A03D39}");

	internal static readonly Guid InitializeDevCookieEarlyKillSwitch = new Guid("{61B33016-BD7C-436B-8E31-2A5A2FF7BAF8}");

	public DeferredRenderPriority Priority => m_priority;

	public SPClientSideScriptRender(Guid clientSideApplicationId, Guid[] clientSideComponentIds)
		: this(clientSideApplicationId, clientSideComponentIds, writeComponentIdsInWindow: false, skipFlush: true, DeferredRenderPriority.Low)
	{
	}

	public SPClientSideScriptRender(Guid clientSideApplicationId, Guid[] clientSideComponentIds, bool writeComponentIdsInWindow, bool skipFlush, DeferredRenderPriority priority)
	{
		m_writeComponentIdsInWindow = writeComponentIdsInWindow;
		m_skipFlush = skipFlush;
		m_priority = priority;
		m_clientSideApplicationId = clientSideApplicationId;
		m_clientSideComponentIds = clientSideComponentIds;
		if (!SPKillSwitch.IsActivated(InitializeDevCookieEarlyKillSwitch, "2017/6/28", "Initialize Dev Cookie before PostRender"))
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
			{
				m_devCookie = RacerUtility.Instantiate<IClientSideDevCookie>(ClientSideDevCookieClassName, "SPClientSideScriptRender");
			}
			else
			{
				m_devCookie = new SPClientSideDevCookie();
			}
		}
	}

	public bool SkipFlush()
	{
		return m_skipFlush;
	}

	public void PostRender(HtmlTextWriter writer)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPClientSideScriptRender.PostRender", TaggingUtilities.ReserveTag(22062230u), TaggingUtilities.ReserveTag(22062231u), TaggingUtilities.ReserveTag(22062232u));
		using (new SPMonitoredScope("SPClientSideScriptRenderMonitoredScope", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			try
			{
				if (m_clientSideApplicationId == Guid.Empty)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062233u), "Client side application Id is null or empty, can not render.");
					return;
				}
				try
				{
					WriteComponentIdsInWindow(writer);
					IClientSidePageGenerator clientSidePageGenerator = null;
					clientSidePageGenerator = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new ClientSidePageGenerator() : RacerUtility.Instantiate<IClientSidePageGenerator>(ClientSidePageGeneratorClassName, "SPClientSideScriptRender.PostRender"));
					if (!SPKillSwitch.IsActivated(InitializeDevCookieEarlyKillSwitch, "2017/6/28", "Initialize Dev Cookie before PostRender"))
					{
						clientSidePageGenerator.Initialize(m_clientSideApplicationId, m_clientSideComponentIds, null, m_devCookie);
					}
					else
					{
						clientSidePageGenerator.Initialize(m_clientSideApplicationId, m_clientSideComponentIds);
					}
					clientSidePageGenerator.RenderScript(writer);
					if (m_clientSideComponentIds == null || m_clientSideComponentIds.Length == 0)
					{
						ULS.SendTraceTag(22290657u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "SPClientSideScriptRender: no client-side component Ids provided");
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22290658u), "SPClientSideScriptRender: no client-side component Ids provided");
					}
					else
					{
						sPReliabilityMonitor.Success();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22290659u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "[SPClientSideScriptRender.PostRender] Failed to render SPFx code. Internal error: {0}", ex);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22290688u), "Failed to render SPFx code.");
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(22062238u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "RenderClientSideFramework encountered exception: {0}.", ex2);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062239u), ex2);
			}
		}
	}

	private void WriteComponentIdsInWindow(HtmlTextWriter writer)
	{
		List<Guid> list = new List<Guid>();
		list.Add(m_clientSideApplicationId);
		if (m_clientSideComponentIds != null && m_clientSideComponentIds.Length > 0)
		{
			list.AddRange(m_clientSideComponentIds);
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Script);
		writer.WriteLine("//<!--");
		if (m_writeComponentIdsInWindow)
		{
			string value = "window._spClientSideComponentIds=" + JsonConvert.SerializeObject((object)list) + ";";
			writer.Write(value);
		}
		writer.WriteLine("//-->");
		writer.RenderEndTag();
	}
}
