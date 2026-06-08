using System;
using System.Collections.Generic;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class WOPIHiddenFrame : LayoutsPageBase
{
	private static Guid ScriptChangeKillSwitch = new Guid("C517BEA9-CDDF-43B4-90C4-6857B47B1178");

	private SPRegionalSettings _spregionalSettings;

	private SPWeb _web;

	private bool _preauth;

	public string WOPIWordViewTarget => getTargetHelper("docx", "Word", (SPWOPIAction)15);

	public string WOPIWordEditTarget => getTargetHelper("docx", "Word", (SPWOPIAction)16);

	public string WOPIExcelViewTarget => getTargetHelper("xlsx", "Excel", (SPWOPIAction)15);

	public string WOPIExcelEditTarget => getTargetHelper("xlsx", "Excel", (SPWOPIAction)16);

	public string WOPIPPTViewTarget => getTargetHelper("pptx", "PowerPoint", (SPWOPIAction)15);

	public string WOPIPPTEditTarget => getTargetHelper("pptx", "PowerPoint", (SPWOPIAction)16);

	public string WOPIPPTUnifiedAppTarget
	{
		get
		{
			if (!SPKillSwitch.IsActivated(ScriptChangeKillSwitch, "9/28/2017", "USed as killswitch for all page script change."))
			{
				return string.Empty;
			}
			return getTargetHelper("pptx", "PowerPoint", (SPWOPIAction)19);
		}
	}

	public string WOPIOneNoteTarget => getTargetHelper("one", "OneNote.Notebook", (SPWOPIAction)16);

	public string preauth_switch
	{
		get
		{
			if (!_preauth)
			{
				return "";
			}
			return "hidden";
		}
	}

	public WOPIHiddenFrame()
	{
		_preauth = false;
		_web = SPContext.GetContext(HttpContext.Current).Web;
		if (_web == null)
		{
			ULS.SendTraceTag(19527771u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiHiddenFrame: web is null.");
		}
		else
		{
			_spregionalSettings = _web.RegionalSettings;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		try
		{
			if (SPWOPIHost.IsPreAuthRequest(HttpContext.Current.Request.Params["QUERY_STRING"]))
			{
				ULS.SendTraceTag(20324379u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WopHiddenFrame: preauth=1 confirmed.");
				_preauth = true;
			}
			((UnsecuredLayoutsPageBase)this).OnInit(e);
		}
		catch (ThreadAbortException ex)
		{
			ULS.SendTraceTag(20324380u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopHiddenFrame: preauth=1 handling ThreadAbortException {0}", new object[1] { ex.Message });
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPIHiddenFrame PreLoad-PreAuth", TaggingUtilities.ReserveTag(20324381u), TaggingUtilities.ReserveTag(20324382u), TaggingUtilities.ReserveTag(20324383u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			((LayoutsPageBase)this).OnLoad(e);
			ULS.SendTraceTag(19527772u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WopiHiddenFrame: WopiHiddenFrame OnLoad is called.");
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20324384u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WopiHiddenFrame: WopiHiddenFrame OnLoad failed {0}.", new object[1] { ex.Message });
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private string getTargetHelper(string ext, string progId, SPWOPIAction action)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (_preauth)
			{
				return string.Empty;
			}
			string wOPIPreloadTargetUrl = SPWOPIHost.GetWOPIPreloadTargetUrl(HttpContext.Current, _web, action, _spregionalSettings, ext, progId);
			if (string.IsNullOrEmpty(wOPIPreloadTargetUrl))
			{
				ULS.SendTraceTag(19527773u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiHiddenFrame: getTargetHelper: targetUrl is null for {0}/{1} and action {2}.", new object[3] { ext, progId, action });
			}
			return wOPIPreloadTargetUrl;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19711762u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WopiFrame: getTargetHelper with ext:{0}, progId:{1}, action: {2}. error: {3}", new object[4] { ext, progId, action, ex.Message });
			return string.Empty;
		}
	}
}
