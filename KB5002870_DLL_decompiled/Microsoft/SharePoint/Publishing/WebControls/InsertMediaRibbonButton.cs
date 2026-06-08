using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class InsertMediaRibbonButton : Control
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		Page.PreRenderComplete += PagePreRenderComplete;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private void PagePreRenderComplete(object sender, EventArgs e)
	{
		RegisterRequiredScripts();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private static bool IsInsertTabShowing(Page page)
	{
		SPRibbon current = SPRibbon.GetCurrent(page);
		if (current != null && ((Ribbon)(object)current).CommandUIVisible && (((Ribbon)(object)current).IsTabAvailable("Ribbon.EditingTools.CPInsert") || ((Ribbon)(object)current).IsTabAvailable("Ribbon.WebPartInsert.Tab")))
		{
			return true;
		}
		return false;
	}

	private void RegisterRequiredScripts()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			if (!IsInsertTabShowing(Page))
			{
				return;
			}
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			dictionary.Add("SP.Ribbon.js", value: false);
			dictionary.Add("SP.UI.Pub.Ribbon.js", value: false);
			dictionary.Add("SP.Publishing.Resources.resx", value: false);
			Dictionary<string, bool> dictionary2 = dictionary;
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				dictionary2.Add("SP.DocumentManagement.js", value: false);
				dictionary2.Add("AssetPickers.js", SPUtility.ContextCompatibilityLevel < 15);
			}
			PublishingRibbon.RegisterFilesOnDemand(Page, typeof(MediaWebPart), dictionary2, MediaWebPart.mediaPlayerEditModeScriptLoadingScriptKey, MediaWebPart.MediaPlayerEditModeScriptLoadingScript);
			string text = "if (!window.mediaPlayer) window.mediaPlayer = {};";
			if (ConsoleUtilities.CheckPermissions((SPBasePermissions)4))
			{
				text = text + " mediaPlayer.mediaWebPartInsertId = '" + MediaWebPart.WebPartAdderId + "';";
			}
			SPPageContentManager.RegisterStartupScript(Page, typeof(InsertMediaRibbonButton), "init", text);
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				SPPageContentManager.RegisterStartupScript(Page, typeof(InsertMediaRibbonButton), "MediaPlayerExtensions", "if (!window.mediaPlayer) window.mediaPlayer = {};\r\n                        mediaPlayer.mediaExtensions = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(MediaWebPart.MediaFileExtensions.Aggregate(string.Empty, (string extensions, string next) => extensions + next + ",")) + "';");
			}
		}
		catch (UnauthorizedAccessException)
		{
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
