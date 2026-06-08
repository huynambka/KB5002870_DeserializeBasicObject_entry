using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class WOPIFrame : UnsecuredLayoutsPageBase
{
	private WOPIFrameHelper _helper;

	public string EncodedWindowTitle => _helper.EncodedWindowTitle;

	public string WOPITarget => _helper.WOPITarget;

	public string WOPIFavIconTarget => _helper.WOPIFavIconTarget;

	public string HtmlEncodedWOPIAccessToken => _helper.HtmlEncodedWOPIAccessToken;

	public string HtmlEncodedWOPICorrelationId => _helper.HtmlEncodedWOPICorrelationId;

	public string UserId => _helper.UserId;

	public string WOPIAccessTokenName => _helper.WOPIAccessTokenName;

	public long WOPIAccessTokenTtl => _helper.WOPIAccessTokenTtl;

	public string WopiServerUrl => _helper.WopiServerUrl;

	public string WOPIAccessTokenTtlName => _helper.WOPIAccessTokenTtlName;

	public string MobileMetaTag => _helper.MobileMetaTag;

	public string FavIconUrlLink => _helper.FavIconUrlLink;

	public string MobileScriptTag => _helper.MobileScriptTag;

	public string TopStatusBarScriptTag => _helper.TopStatusBarScriptTag;

	public string WebAppIframePosition => _helper.WebAppIframePosition;

	public string NonMobileScriptTag => _helper.NonMobileScriptTag;

	protected override bool AllowAnonymousAccess => true;

	protected override void TryToRedirectMobileAccess()
	{
	}

	public WOPIFrame()
	{
		_helper = new WOPIFrameHelper();
	}

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		_helper.OnLoad(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		SPReliabilityMonitor val = (_helper.IsMySite ? new SPReliabilityMonitor("OneDriveWOPIFrameOnPreRender", TaggingUtilities.ReserveTag(6326176u), TaggingUtilities.ReserveTag(6326177u), TaggingUtilities.ReserveTag(6326178u), (SPLogType)0, (Dictionary<string, object>)null) : new SPReliabilityMonitor("TeamSiteWOPIFrameOnPreRender", TaggingUtilities.ReserveTag(4532382u), TaggingUtilities.ReserveTag(4532383u), TaggingUtilities.ReserveTag(6326179u), (SPLogType)0, (Dictionary<string, object>)null));
		try
		{
			_helper.AddScriptManagerTag(((Control)(object)this).Page);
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
		SPReliabilityMonitor val = (isMySite ? new SPReliabilityMonitor("OneDriveWOPIFrameOnInit", TaggingUtilities.ReserveTag(6326208u), TaggingUtilities.ReserveTag(6326209u), TaggingUtilities.ReserveTag(6326210u), (SPLogType)0, (Dictionary<string, object>)null) : new SPReliabilityMonitor("TeamSiteWOPIFrameOnInit", TaggingUtilities.ReserveTag(4532384u), TaggingUtilities.ReserveTag(4532385u), TaggingUtilities.ReserveTag(5017934u), (SPLogType)0, (Dictionary<string, object>)null));
		try
		{
			((UnsecuredLayoutsPageBase)this).OnInit(e);
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (ThreadAbortException ex)
		{
			if (!isMySite)
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(6326211u), (Exception)ex, (Dictionary<string, object>)null);
			}
			else
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(6350799u), (Exception)ex, (Dictionary<string, object>)null);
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

	protected bool IsWOPIMessagingEnabled()
	{
		return SPWOPIHostUtility.IsWOPIMessagingEnabled();
	}

	public bool RumOneEnabled()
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
}
