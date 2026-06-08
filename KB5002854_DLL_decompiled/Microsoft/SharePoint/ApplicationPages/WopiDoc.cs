using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class WopiDoc : UnsecuredLayoutsPageBase
{
	private WopiDocHelper _helper;

	public string WopiDocContextInfoJson => _helper.WopiDocContextInfoJson;

	public string EncodedWindowTitle => _helper.EncodedWindowTitle;

	public string WOPITarget => _helper.WOPITarget;

	public string WOPISrcUrl => _helper.WOPISrcUrl;

	public string WOPIFavIconTarget => _helper.WOPIFavIconTarget;

	public string HtmlEncodedWOPIAccessToken => _helper.HtmlEncodedWOPIAccessToken;

	public string HtmlEncodedWOPICorrelationId => _helper.HtmlEncodedWOPICorrelationId;

	public string WOPIAccessTokenName => _helper.WOPIAccessTokenName;

	public long WOPIAccessTokenTtl => _helper.WOPIAccessTokenTtl;

	public string WOPIAccessTokenTtlName => _helper.WOPIAccessTokenTtlName;

	public string MobileMetaTag => _helper.MobileMetaTag;

	public string FavIconUrlLink => _helper.FavIconUrlLink;

	public string WACBootJsUrl => _helper.WACBootJsUrl;

	public string MobileScriptTag => _helper.MobileScriptTag;

	public string MessageHandlerScriptTag => _helper.MessageHandlerScriptTag;

	protected override bool AllowAnonymousAccess => true;

	protected string OpenExtension()
	{
		return _helper.OpenExtension;
	}

	protected override void TryToRedirectMobileAccess()
	{
	}

	public WopiDoc()
	{
		_helper = new WopiDocHelper();
	}

	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("OnInit", TaggingUtilities.ReserveTag(22824659u), TaggingUtilities.ReserveTag(22824660u), TaggingUtilities.ReserveTag(22824661u), (Enum)(object)(SPComponentId)48, (Enum)(object)(SPFeatureId)137, (Enum)(object)(SPOperationId)1203, (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			try
			{
				((UnsecuredLayoutsPageBase)this).OnInit(e);
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			}
			catch (ThreadAbortException ex)
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(22688710u), (Exception)ex, (Dictionary<string, object>)null);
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
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		_helper.OnLoad(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("OnPreRender", TaggingUtilities.ReserveTag(22824662u), TaggingUtilities.ReserveTag(22824663u), TaggingUtilities.ReserveTag(22824664u), (Enum)(object)(SPComponentId)48, (Enum)(object)(SPFeatureId)137, (Enum)(object)(SPOperationId)1206, (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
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
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void RenderDeferredContent(HtmlTextWriter writer)
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocAspxSingleFlush) || _helper.IsCreateNew)
		{
			_helper.RenderDeferredHelper(writer, this, null);
		}
	}

	public string appName()
	{
		return _helper.appName;
	}

	public bool IsCreateNew()
	{
		return _helper.IsCreateNew;
	}

	public bool IsMySite()
	{
		return _helper.IsMySite;
	}

	public string env()
	{
		return _helper.env;
	}

	public bool ScriptChangeKillSwitchActivated()
	{
		return _helper.ScriptChangeKillSwitchActivated;
	}

	public bool StartWacEarlySessionKillSwitchActivated()
	{
		return _helper.StartWacEarlySessionKillSwitchActivated;
	}
}
