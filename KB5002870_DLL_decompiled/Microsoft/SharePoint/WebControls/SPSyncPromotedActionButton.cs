using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSyncPromotedActionButton : SPPromotedActionButton
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocumentLibraryQCB))
		{
			ID = "SyncPromotedAction";
			ThemeKey = "spcommon";
			ImageUrl = SPUtility.GetThemedImageUrl(SPUtility.ContextImagesRoot + "spcommon.png", "spcommon");
			OffsetX = 200;
			OffsetY = 66;
			HoverOffsetX = 197;
			HoverOffsetY = 102;
			Width = 16;
			Height = 16;
			Text = SPResource.GetString(CultureInfo.CurrentUICulture, "SyncActionButtonText");
			AlternateText = SPResource.GetString(CultureInfo.CurrentUICulture, "SyncActionButtonAltText");
			ToolTip = SPResource.GetString(CultureInfo.CurrentUICulture, "SyncActionButtonTooltip");
			Page.Items[typeof(SPSyncPromotedActionButton)] = this;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocumentLibraryQCB))
		{
			ScriptLink.RegisterOnDemand(Page, "offline.js", localizable: false);
			string format = "\r\n                var g_syncButtonUsePopup = {0};\r\n                ";
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), ClientID, string.Format(CultureInfo.InvariantCulture, format, new object[1] { (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SyncOfflinePopup)) ? "true" : "false" }));
			Visible = false;
			return;
		}
		SPWebPartManager sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(Page);
		bool flag = false;
		SPWeb sPWeb = null;
		SPList sPList = null;
		if (sPWebPartManager != null && sPWebPartManager.WebParts != null)
		{
			SPWeb sPWeb2 = null;
			SPList sPList2 = null;
			foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in sPWebPartManager.WebParts)
			{
				if (!(webPart is XsltListViewWebPart { SPList: var sPList3, Web: var web }))
				{
					continue;
				}
				if (web != null && web.WebTemplateId == 21 && sPList3 != null && sPList3.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
				{
					if (!flag)
					{
						flag = true;
						sPWeb = web;
						sPList = sPList3;
					}
				}
				else if (web != null && sPList3 != null && sPList3 is SPDocumentLibrary)
				{
					if (flag)
					{
						flag = false;
						sPWeb = null;
						sPList = null;
						break;
					}
					flag = true;
					sPWeb = web;
					sPList = sPList3;
				}
			}
		}
		if (!flag || sPList == null || sPList.EffectiveExcludeFromOfflineClient || sPWeb == null || sPWeb.EffectiveExcludeFromOfflineClient || TakeOfflineCommandHelpers.IsOfflineDisabledForList(sPList))
		{
			Visible = false;
			return;
		}
		ScriptLink.RegisterOnDemand(Page, "offline.js", localizable: false);
		string takeOfflineToClient = string.Empty;
		string takeOfflineDisabledScriptBooleanExpression = string.Empty;
		TakeOfflineCommandHelpers.GetScriptCode(sPWeb, sPList, SPContext.Current, out takeOfflineToClient, out takeOfflineDisabledScriptBooleanExpression);
		OnClientClick = takeOfflineToClient;
		string script = string.Format(CultureInfo.InvariantCulture, "\r\n                    _spBodyOnLoadFunctions.push(function(){{\r\n                        if ({0}) {{\r\n                            var clientID = \"{1}\";\r\n                            var syncPromotedActionButton = document.getElementById(clientID);\r\n                            if (syncPromotedActionButton) {{\r\n                                syncPromotedActionButton.style.display = 'none';\r\n                            }}\r\n                        }}\r\n                    }});\r\n                    ", new object[2]
		{
			takeOfflineDisabledScriptBooleanExpression,
			SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID)
		});
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), ClientID, script);
	}
}
