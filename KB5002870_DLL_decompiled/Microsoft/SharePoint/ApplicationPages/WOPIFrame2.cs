using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class WOPIFrame2 : LayoutsPageBase
{
	private WOPIFrameHelper _helper;

	private bool? m_bClientRender = null;

	private SPWOPIAction m_action;

	public string EncodedWindowTitle => _helper.EncodedWindowTitle;

	public string WOPITarget => _helper.WOPITarget;

	public string WOPIFavIconTarget => _helper.WOPIFavIconTarget;

	public string HtmlEncodedWOPIAccessToken => _helper.HtmlEncodedWOPIAccessToken;

	public string WOPIAccessTokenName => _helper.WOPIAccessTokenName;

	public string HtmlEncodedWOPICorrelationId => _helper.HtmlEncodedWOPICorrelationId;

	public string UserId => _helper.UserId;

	public long WOPIAccessTokenTtl => _helper.WOPIAccessTokenTtl;

	public string WopiServerUrl => _helper.WopiServerUrl;

	public string WOPIAccessTokenTtlName => _helper.WOPIAccessTokenTtlName;

	public string MobileMetaTag => _helper.MobileMetaTag;

	public string FavIconUrlLink => _helper.FavIconUrlLink;

	public string MobileScriptTag => _helper.MobileScriptTag;

	public string TopStatusBarScriptTag => _helper.TopStatusBarScriptTag;

	public string WebAppIframePosition => _helper.WebAppIframePosition;

	public string NonMobileScriptTag => _helper.NonMobileScriptTag;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)65536;

	protected override bool RequireDefaultLayoutsRights => false;

	protected override bool IsClientRenderBasedContent
	{
		get
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			if (!m_bClientRender.HasValue)
			{
				m_bClientRender = false;
				if (HttpContext.Current != null && HttpContext.Current.Request != null)
				{
					ULS.SendTraceTag(19219415u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WopiFrame2: User does not have access to document. Mode is embed. Check for ClientRender Sign-in");
					if (SPWOPIHost.IsClientRenderEnabled(HttpContext.Current.Request.Params["QUERY_STRING"]))
					{
						ULS.SendTraceTag(19219416u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WopiFrame2: User does not have access to document. Mode is embed. ClientRender=1 confirmed.");
						m_bClientRender = true;
						HttpContext.Current.Items[SPRequestModule.AllowFramingFlag] = true;
					}
					m_action = SPWOPIHost.GetSPWopiAction(HttpContext.Current);
				}
			}
			return m_bClientRender.Value;
		}
	}

	protected override void TryToRedirectMobileAccess()
	{
	}

	public WOPIFrame2()
	{
		_helper = new WOPIFrameHelper();
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((DeltaPage)this).IsClientRenderBasedContent)
		{
			_helper.OnLoad(null);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		SPReliabilityMonitor val = (_helper.IsMySite ? new SPReliabilityMonitor("OneDriveWOPIFrame2OnPreRender", TaggingUtilities.ReserveTag(6350800u), TaggingUtilities.ReserveTag(6326212u), TaggingUtilities.ReserveTag(6326213u), (SPLogType)0, (Dictionary<string, object>)null) : new SPReliabilityMonitor("TeamSiteWOPIFrame2OnPreRender", TaggingUtilities.ReserveTag(4532416u), TaggingUtilities.ReserveTag(4532417u), TaggingUtilities.ReserveTag(6326214u), (SPLogType)0, (Dictionary<string, object>)null));
		try
		{
			((UnsecuredLayoutsPageBase)this).OnPreRender(e);
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
			throw;
		}
		finally
		{
			((SPReliabilityMonitorBase)val).Dispose();
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		bool isMySite = _helper.IsMySite;
		SPReliabilityMonitor val = (isMySite ? new SPReliabilityMonitor("OneDriveWOPIFrame2OnInit", TaggingUtilities.ReserveTag(6326215u), TaggingUtilities.ReserveTag(6326216u), TaggingUtilities.ReserveTag(6326217u), (SPLogType)0, (Dictionary<string, object>)null) : new SPReliabilityMonitor("TeamSiteWOPIFrame2OnInit", TaggingUtilities.ReserveTag(4532418u), TaggingUtilities.ReserveTag(4532419u), TaggingUtilities.ReserveTag(6326218u), (SPLogType)0, (Dictionary<string, object>)null));
		try
		{
			if (!((DeltaPage)this).IsClientRenderBasedContent)
			{
				_helper.AddScriptManagerTag(((Control)(object)this).Page);
			}
			((UnsecuredLayoutsPageBase)this).OnInit(e);
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (ThreadAbortException ex)
		{
			if (!isMySite)
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(6326219u), (Exception)ex, (Dictionary<string, object>)null);
			}
			else
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(6350801u), (Exception)ex, (Dictionary<string, object>)null);
			}
			throw;
		}
		catch (Exception ex2)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex2, (Dictionary<string, object>)null);
			throw;
		}
		finally
		{
			((SPReliabilityMonitorBase)val).Dispose();
		}
	}

	protected bool IsWOPIInlineSharingEnabled()
	{
		return _helper.IsWOPIInlineSharingEnabled();
	}

	protected bool RumOneEnabled()
	{
		return _helper.RumOneOn;
	}

	protected string OpenExtension()
	{
		return _helper.OpenExtension;
	}

	public bool ScriptChangeKillSwitchActivated()
	{
		return _helper.ScriptChangeKillSwitchActivated;
	}

	protected bool IsWOPIMessagingEnabled()
	{
		return SPWOPIHostUtility.IsWOPIMessagingEnabled();
	}
}
