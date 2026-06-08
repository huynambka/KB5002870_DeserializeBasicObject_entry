using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class WopiDoc2 : LayoutsPageBase
{
	private WopiDocHelper _helper;

	private bool? m_bClientRender = null;

	private SPWOPIAction m_action;

	public string WopiDocContextInfoJson => _helper.WopiDocContextInfoJson;

	public string EncodedWindowTitle => _helper.EncodedWindowTitle;

	public string WOPITarget => _helper.WOPITarget;

	public string WOPISrcUrl => _helper.WOPISrcUrl;

	public string WOPIFavIconTarget => _helper.WOPIFavIconTarget;

	public string HtmlEncodedWOPIAccessToken => _helper.HtmlEncodedWOPIAccessToken;

	public string WOPIAccessTokenName => _helper.WOPIAccessTokenName;

	public string HtmlEncodedWOPICorrelationId => _helper.HtmlEncodedWOPICorrelationId;

	public long WOPIAccessTokenTtl => _helper.WOPIAccessTokenTtl;

	public string WOPIAccessTokenTtlName => _helper.WOPIAccessTokenTtlName;

	public string MobileMetaTag => _helper.MobileMetaTag;

	public string FavIconUrlLink => _helper.FavIconUrlLink;

	public string WACBootJsUrl => _helper.WACBootJsUrl;

	public string MessageHandlerScriptTag => _helper.MessageHandlerScriptTag;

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
					ULS.SendTraceTag(22688726u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WopiDoc2: User does not have access to document. Mode is embed. Check for ClientRender Sign-in");
					if (SPWOPIHost.IsClientRenderEnabled(HttpContext.Current.Request.Params["QUERY_STRING"]))
					{
						ULS.SendTraceTag(22688727u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WopiDoc2: User does not have access to document. Mode is embed. ClientRender=1 confirmed.");
						m_bClientRender = true;
						HttpContext.Current.Items[SPRequestModule.AllowFramingFlag] = true;
					}
					m_action = SPWOPIHost.GetSPWopiAction(HttpContext.Current);
				}
			}
			return m_bClientRender.Value;
		}
	}

	protected string OpenExtension()
	{
		return _helper.OpenExtension;
	}

	protected override void TryToRedirectMobileAccess()
	{
	}

	public WopiDoc2()
	{
		_helper = new WopiDocHelper();
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("Doc2OnInit", TaggingUtilities.ReserveTag(22824668u), TaggingUtilities.ReserveTag(22824669u), TaggingUtilities.ReserveTag(22824670u), (Enum)(object)(SPComponentId)48, (Enum)(object)(SPFeatureId)137, (Enum)(object)(SPOperationId)1198, (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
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
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(22824674u), (Exception)ex, (Dictionary<string, object>)null);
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
		((LayoutsPageBase)this).OnLoad(e);
		if (!((DeltaPage)this).IsClientRenderBasedContent)
		{
			_helper.OnLoad(null);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("Doc2OnPreRender", TaggingUtilities.ReserveTag(22824704u), TaggingUtilities.ReserveTag(22824705u), TaggingUtilities.ReserveTag(22824706u), (Enum)(object)(SPComponentId)48, (Enum)(object)(SPFeatureId)137, (Enum)(object)(SPOperationId)1201, (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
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
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void RenderDeferredContent(HtmlTextWriter writer)
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocAspxSingleFlush) || _helper.IsCreateNew)
		{
			_helper.RenderDeferredHelper(writer, null, this);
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
