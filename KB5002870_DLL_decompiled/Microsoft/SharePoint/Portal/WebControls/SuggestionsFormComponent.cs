using System;
using System.Security.Permissions;
using System.ServiceModel;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SuggestionsFormComponent : FormComponent
{
	private const string RelatedItemsAssetPickerScript = "function RI_ShowRelatedItemsAssetPicker(sourceUrl, callback)\r\n            {\r\n                SP.SOD.executeFunc(\"assetpickers.js\", \"AssetPickerConfig\", function()\r\n\t            { \r\n                    var config = new AssetPickerConfig(\"RelatedItemsAPD\");\r\n                    config.ReturnCallback = function(assetUrl, assetText, config, asset)\r\n                    {\r\n                        if(callback)\r\n                        {\r\n                            if(asset)\r\n                            {\r\n                                callback(assetUrl);\r\n                            }\r\n                            callback(null);\r\n                        }\t\r\n                    };\r\n                    APD_LaunchAssetPicker(sourceUrl, \"RelatedItemsAPD\");\r\n                });\t\r\n            };\r\n            ExecuteOrDelayUntilScriptLoaded(function()\r\n            {\r\n                SP.UI.RelatedItems.ScriptApplicationManager.RelatedItemsPicker = RI_ShowRelatedItemsAssetPicker;\r\n            }, \"sp.ui.relateditems.js\");";

	private const string CBSClientType = "ContentSearchSuggestionsComponent";

	private const string OOBCBSClientTypePropertyName = "OOBCBSClientType";

	private ContentBySearchWebPart contentBySearchWebpart;

	public override bool ComponentRequiresPostback => false;

	private bool IsVisible()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		SPList list = SPContext.Current.List;
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
		SPWebPartManager val = (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
		if (list != null)
		{
			bool flag = "1".Equals(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "IsDlg"), StringComparison.OrdinalIgnoreCase);
			if (((int)list.BaseTemplate == 101 || (int)list.BaseTemplate == 171 || (int)list.BaseTemplate == 107 || (int)list.BaseTemplate == 150) && ((WebPartManager)(object)val).DisplayMode == WebPartManager.BrowseDisplayMode && !flag)
			{
				return (int)((FormComponent)this).ControlMode == 1;
			}
			return false;
		}
		return false;
	}

	[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		if (IsVisible())
		{
			try
			{
				ISearchServiceApplication proxy = SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
				SearchServiceApplicationProxy val = (SearchServiceApplicationProxy)(object)((proxy is SearchServiceApplicationProxy) ? proxy : null);
				if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
				{
					contentBySearchWebpart = new ContentBySearchWebPart();
					((Part)(object)contentBySearchWebpart).ChromeType = PartChromeType.None;
					Panel panel = new Panel();
					panel.CssClass = "ms-recommendations-panel";
					panel.Controls.Add((Control)(object)contentBySearchWebpart);
					((Control)(object)this).Controls.Add(panel);
					InitCBSForRecsAndFillin();
				}
			}
			catch (SearchServiceNotFoundException)
			{
			}
			catch (SPEndpointAddressNotFoundException)
			{
			}
			catch (TimeoutException)
			{
			}
			catch (EndpointNotFoundException)
			{
			}
		}
		SPPageContentManager.RegisterStartupScript((Control)(object)this, typeof(SuggestionsFormComponent), "RelatedItemsAssetPickerScript", "function RI_ShowRelatedItemsAssetPicker(sourceUrl, callback)\r\n            {\r\n                SP.SOD.executeFunc(\"assetpickers.js\", \"AssetPickerConfig\", function()\r\n\t            { \r\n                    var config = new AssetPickerConfig(\"RelatedItemsAPD\");\r\n                    config.ReturnCallback = function(assetUrl, assetText, config, asset)\r\n                    {\r\n                        if(callback)\r\n                        {\r\n                            if(asset)\r\n                            {\r\n                                callback(assetUrl);\r\n                            }\r\n                            callback(null);\r\n                        }\t\r\n                    };\r\n                    APD_LaunchAssetPicker(sourceUrl, \"RelatedItemsAPD\");\r\n                });\t\r\n            };\r\n            ExecuteOrDelayUntilScriptLoaded(function()\r\n            {\r\n                SP.UI.RelatedItems.ScriptApplicationManager.RelatedItemsPicker = RI_ShowRelatedItemsAssetPicker;\r\n            }, \"sp.ui.relateditems.js\");");
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "assetpickers.js", false);
	}

	private void InitCBSForRecsAndFillin()
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "callout.js", false);
		contentBySearchWebpart.BypassCBSFeatureCheck = true;
		contentBySearchWebpart.ShouldHideControlWhenEmpty = false;
		((DisplayScriptWebPart)contentBySearchWebpart).ActiveDataProvider.QueryTemplate = null;
		((DisplayScriptWebPart)contentBySearchWebpart).ActiveDataProvider.Properties["OOBCBSClientType"] = "ContentSearchSuggestionsComponent";
		((ResultScriptWebPart)contentBySearchWebpart).SelectedProperties = new string[6] { "ListItemID", "ListID", "FileExtension", "Path", "Author", "Title" };
		((ScriptWebPart)contentBySearchWebpart).RenderTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/System/Control_Recommendations.js";
		((ResultScriptWebPart)contentBySearchWebpart).ItemTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/System/Item_Recommendations.js";
		((DisplayScriptWebPart)contentBySearchWebpart).ActiveDataProvider.Properties["RecsURL"] = "{Page}";
		((DisplayScriptWebPart)contentBySearchWebpart).ActiveDataProvider.Properties["FillIn"] = "true";
		((DisplayScriptWebPart)contentBySearchWebpart).ActiveDataProvider.AsynchronousResultRetrieval = true;
		((DisplayScriptWebPart)contentBySearchWebpart).ActiveDataProvider.ScopeResultsToCurrentSite = true;
		((DisplayScriptWebPart)contentBySearchWebpart).ActiveDataProvider.EnableInterleaving = false;
		((ScriptWebPart)contentBySearchWebpart).AlternateErrorMessage = StringResourceManager.GetString((LocStringId)8329);
		((DisplayScriptWebPart)contentBySearchWebpart).ActiveDataProvider.SourceID = "5C069288-1D17-454A-8AC6-9C642A065F48";
		contentBySearchWebpart.NumberOfItems = 5;
	}
}
