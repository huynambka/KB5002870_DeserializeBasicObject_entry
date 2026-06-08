using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class PerformanceMarker
{
	internal static readonly string InitializationScript = "<script>var spfxPerfMarks = {}; var markPerfStage=function(key) {if(window.performance && typeof window.performance.now === 'function'){spfxPerfMarks[key]=window.performance.now();} else{spfxPerfMarks[key]=Date.now();} if (window.performance && typeof window.performance.mark === 'function') {window.performance.mark(key);}};</script>";

	internal static readonly string csp_InitializationScript = "<script {0}>var spfxPerfMarks = {{}}; var markPerfStage=function(key) {{if(window.performance && typeof window.performance.now === 'function'){{spfxPerfMarks[key]=window.performance.now();}} else{{spfxPerfMarks[key]=Date.now();}} if (window.performance && typeof window.performance.mark === 'function') {{window.performance.mark(key);}}}};</script>";

	private bool isInitialized;

	internal void StartPerfMark(HtmlTextWriter writer, string markerName, bool onlyJs = false)
	{
		PerfMark(writer, markerName + "Start", onlyJs);
	}

	internal void EndPerfMark(HtmlTextWriter writer, string markerName, bool onlyJs = false)
	{
		PerfMark(writer, markerName + "End", onlyJs);
	}

	internal void PerfMark(HtmlTextWriter writer, string markerName, bool onlyJs = false)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("Input argument writer is null");
		}
		if (!isInitialized)
		{
			ULS.SendTraceTag(23664653u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "PerformanceMarker API Called without initialization. It definately will cause runtime error in browser.");
		}
		else if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
		{
			writer.Write(onlyJs ? ("(typeof markPerfStage === 'function' && markPerfStage('" + markerName + "'));") : ("<script " + CSPHelpers.FullScriptNonceAttribute + ">typeof markPerfStage === 'function' && markPerfStage('" + markerName + "');</script>"));
		}
		else
		{
			writer.Write(onlyJs ? ("(typeof markPerfStage === 'function' && markPerfStage('" + markerName + "'));") : ("<script>typeof markPerfStage === 'function' && markPerfStage('" + markerName + "');</script>"));
		}
	}

	internal void InitializePerfMarker(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("Inpur argument writer is null");
		}
		if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
		{
			writer.Write(string.Format(CultureInfo.InvariantCulture, csp_InitializationScript, new object[1] { CSPHelpers.FullScriptNonceAttribute }));
		}
		else
		{
			writer.Write(InitializationScript);
		}
		isInitialized = true;
	}
}
