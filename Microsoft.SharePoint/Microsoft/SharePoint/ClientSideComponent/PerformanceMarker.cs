using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010B6 RID: 4278
	internal class PerformanceMarker
	{
		// Token: 0x0600AC59 RID: 44121 RVA: 0x0045543F File Offset: 0x0045363F
		internal void StartPerfMark(HtmlTextWriter writer, string markerName, bool onlyJs = false)
		{
			this.PerfMark(writer, markerName + "Start", onlyJs);
		}

		// Token: 0x0600AC5A RID: 44122 RVA: 0x00455454 File Offset: 0x00453654
		internal void EndPerfMark(HtmlTextWriter writer, string markerName, bool onlyJs = false)
		{
			this.PerfMark(writer, markerName + "End", onlyJs);
		}

		// Token: 0x0600AC5B RID: 44123 RVA: 0x0045546C File Offset: 0x0045366C
		internal void PerfMark(HtmlTextWriter writer, string markerName, bool onlyJs = false)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("Input argument writer is null");
			}
			if (!this.isInitialized)
			{
				ULS.SendTraceTag(23664653U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "PerformanceMarker API Called without initialization. It definately will cause runtime error in browser.");
				return;
			}
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				writer.Write(onlyJs ? ("(typeof markPerfStage === 'function' && markPerfStage('" + markerName + "'));") : string.Concat(new string[]
				{
					"<script ",
					CSPHelpers.FullScriptNonceAttribute,
					">typeof markPerfStage === 'function' && markPerfStage('",
					markerName,
					"');</script>"
				}));
				return;
			}
			writer.Write(onlyJs ? ("(typeof markPerfStage === 'function' && markPerfStage('" + markerName + "'));") : ("<script>typeof markPerfStage === 'function' && markPerfStage('" + markerName + "');</script>"));
		}

		// Token: 0x0600AC5C RID: 44124 RVA: 0x00455534 File Offset: 0x00453734
		internal void InitializePerfMarker(HtmlTextWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("Inpur argument writer is null");
			}
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				writer.Write(string.Format(CultureInfo.InvariantCulture, PerformanceMarker.csp_InitializationScript, new object[] { CSPHelpers.FullScriptNonceAttribute }));
			}
			else
			{
				writer.Write(PerformanceMarker.InitializationScript);
			}
			this.isInitialized = true;
		}

		// Token: 0x040062EE RID: 25326
		internal static readonly string InitializationScript = "<script>var spfxPerfMarks = {}; var markPerfStage=function(key) {if(window.performance && typeof window.performance.now === 'function'){spfxPerfMarks[key]=window.performance.now();} else{spfxPerfMarks[key]=Date.now();} if (window.performance && typeof window.performance.mark === 'function') {window.performance.mark(key);}};</script>";

		// Token: 0x040062EF RID: 25327
		internal static readonly string csp_InitializationScript = "<script {0}>var spfxPerfMarks = {{}}; var markPerfStage=function(key) {{if(window.performance && typeof window.performance.now === 'function'){{spfxPerfMarks[key]=window.performance.now();}} else{{spfxPerfMarks[key]=Date.now();}} if (window.performance && typeof window.performance.mark === 'function') {{window.performance.mark(key);}}}};</script>";

		// Token: 0x040062F0 RID: 25328
		private bool isInitialized;
	}
}
