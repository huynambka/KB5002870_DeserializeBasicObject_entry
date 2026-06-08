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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200225F RID: 8799
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPSyncPromotedActionButton : SPPromotedActionButton
	{
		// Token: 0x060158A2 RID: 88226 RVA: 0x00844AE8 File Offset: 0x00842CE8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocumentLibraryQCB))
			{
				return;
			}
			this.ID = "SyncPromotedAction";
			this.ThemeKey = "spcommon";
			this.ImageUrl = SPUtility.GetThemedImageUrl(SPUtility.ContextImagesRoot + "spcommon.png", "spcommon");
			this.OffsetX = 200;
			this.OffsetY = 66;
			this.HoverOffsetX = 197;
			this.HoverOffsetY = 102;
			this.Width = 16;
			this.Height = 16;
			this.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "SyncActionButtonText", new object[0]);
			this.AlternateText = SPResource.GetString(CultureInfo.CurrentUICulture, "SyncActionButtonAltText", new object[0]);
			this.ToolTip = SPResource.GetString(CultureInfo.CurrentUICulture, "SyncActionButtonTooltip", new object[0]);
			this.Page.Items[typeof(SPSyncPromotedActionButton)] = this;
		}

		// Token: 0x060158A3 RID: 88227 RVA: 0x00844BF4 File Offset: 0x00842DF4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocumentLibraryQCB))
			{
				ScriptLink.RegisterOnDemand(this.Page, "offline.js", false);
				string text = "\r\n                var g_syncButtonUsePopup = {0};\r\n                ";
				SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), this.ClientID, string.Format(CultureInfo.InvariantCulture, text, new object[] { (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SyncOfflinePopup)) ? "true" : "false" }));
				this.Visible = false;
				return;
			}
			SPWebPartManager spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this.Page);
			bool flag = false;
			SPWeb spweb = null;
			SPList splist = null;
			if (spwebPartManager != null && spwebPartManager.WebParts != null)
			{
				foreach (object obj in spwebPartManager.WebParts)
				{
					global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
					XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
					if (xsltListViewWebPart != null)
					{
						SPList splist2 = xsltListViewWebPart.SPList;
						SPWeb web = xsltListViewWebPart.Web;
						if (web != null && web.WebTemplateId == 21 && splist2 != null && splist2.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
						{
							if (!flag)
							{
								flag = true;
								spweb = web;
								splist = splist2;
							}
						}
						else if (web != null && splist2 != null && splist2 is SPDocumentLibrary)
						{
							if (flag)
							{
								flag = false;
								spweb = null;
								splist = null;
								break;
							}
							flag = true;
							spweb = web;
							splist = splist2;
						}
					}
				}
			}
			if (!flag || splist == null || splist.EffectiveExcludeFromOfflineClient || spweb == null || spweb.EffectiveExcludeFromOfflineClient || TakeOfflineCommandHelpers.IsOfflineDisabledForList(splist))
			{
				this.Visible = false;
				return;
			}
			ScriptLink.RegisterOnDemand(this.Page, "offline.js", false);
			string empty = string.Empty;
			string empty2 = string.Empty;
			TakeOfflineCommandHelpers.GetScriptCode(spweb, splist, SPContext.Current, out empty, out empty2);
			this.OnClientClick = empty;
			string text2 = string.Format(CultureInfo.InvariantCulture, "\r\n                    _spBodyOnLoadFunctions.push(function(){{\r\n                        if ({0}) {{\r\n                            var clientID = \"{1}\";\r\n                            var syncPromotedActionButton = document.getElementById(clientID);\r\n                            if (syncPromotedActionButton) {{\r\n                                syncPromotedActionButton.style.display = 'none';\r\n                            }}\r\n                        }}\r\n                    }});\r\n                    ", new object[]
			{
				empty2,
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID)
			});
			SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), this.ClientID, text2);
		}
	}
}
