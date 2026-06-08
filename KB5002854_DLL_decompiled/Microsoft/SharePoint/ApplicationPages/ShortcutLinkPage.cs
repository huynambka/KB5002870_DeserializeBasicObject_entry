using System;
using System.Collections.Generic;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ShortcutLinkPage : LayoutsPageBase
{
	private SPPageReliabilityMonitor monitor;

	private static readonly Guid SupportPoundPercentKillSwitchId = new Guid("90BE24A2-2F44-4739-A038-3FF35FEACFC6");

	protected override void OnLoad(EventArgs e)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		monitor = new SPPageReliabilityMonitor("ShortcutLink.aspx", TaggingUtilities.ReserveTag(18424590u), TaggingUtilities.ReserveTag(18424591u), TaggingUtilities.ReserveTag(18424592u), TaggingUtilities.ReserveTag(18424593u), (SPLogType)0, (Dictionary<string, object>)null);
		((LayoutsPageBase)this).OnPreInit(e);
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShortcutLink2))
		{
			string text = null;
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "siteid", (SPRequestParameterSource)2);
			if (!string.IsNullOrEmpty(value))
			{
				string value2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "webid", (SPRequestParameterSource)2);
				string value3 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "uniqueid", (SPRequestParameterSource)2);
				text = ShortcutLink.GetUrlForItem(value, value2, value3, SPAlternateUrl.ContextUri.Query);
			}
			string value4 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "shortcut", (SPRequestParameterSource)2);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(18424594u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "ShortcutLink.aspx: unable to get item by site/web/unique id");
				ShortcutTargetInfo shortcutLink = ShortcutLink.GetShortcutLink(value4);
				text = shortcutLink.url;
			}
			if (!string.IsNullOrEmpty(text))
			{
				SPRedirectFlags val = (SPRedirectFlags)((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SupportPoundPercentKillSwitchId, "2/06/2017", "Support PoundPercent for shortcut", (FlightId)1)) ? 512 : 0);
				GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)65536);
				try
				{
					SPSite val3 = new SPSite(text);
					try
					{
						if (ShortcutLink.IsSameSubscriptionAsContext(val3))
						{
							val = (SPRedirectFlags)(val | 2);
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				SPUtility.Redirect(text, val, ((Control)(object)this).Context);
				if (!string.IsNullOrEmpty(value4))
				{
					SPUtility.Redirect(value4, val, ((Control)(object)this).Context);
					return;
				}
				((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(18424595u), "ShortcutLink.aspx: Target found but unable to redirect", (Dictionary<string, object>)null);
				throw new SPException(SPResource.GetString("ShortcutLink_UnableToRedirect", new object[0]));
			}
			((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(18424596u), "ShortcutLink.aspx: Unable to find the shortcut target", (Dictionary<string, object>)null);
			throw new SPException(SPResource.GetString("ShortcutLink_TargetNotFound", new object[0]));
		}
		((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(18424597u), "ShortcutLink.aspx: ShortcutLink flight is off", (Dictionary<string, object>)null);
		throw new SPExperimentalFeatureException();
	}

	protected override void OnUnload(EventArgs e)
	{
		monitor.ExpectRedirection(((Control)(object)this).Context);
		((Control)this).OnUnload(e);
	}

	public sealed override void Dispose()
	{
		((Control)this).Dispose();
		if (monitor != null)
		{
			((SPReliabilityMonitorBase)monitor).Dispose();
		}
	}
}
