using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class StorefrontPage : StorefrontBase
{
	internal override string PageName => "storefront.aspx";

	protected override void OnPreRender(EventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		task = GetFormParameter("task");
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.Storefront.js", false, true);
		StorefrontHugState val = (StorefrontHugState)(-1);
		if (string.CompareOrdinal(task, "OfficeRedirect") == 0)
		{
			if (!((Page)(object)this).IsPostBack)
			{
				string formParameter = GetFormParameter("Token");
				if (string.IsNullOrEmpty(formParameter))
				{
					string assetId = base.AssetId;
					string formParameter2 = GetFormParameter("bm");
					string formParameter3 = GetFormParameter("cm");
					StorefrontBase.RedirectToAppDetails(assetId, (SPAppMetadataCatalogType)0, formParameter2, formParameter3);
				}
				val = (StorefrontHugState)1;
			}
			else if (GetNumberFormParameter("PostHug") == 1)
			{
				task = "PostHug";
			}
			else if (GetFormParameter("ConfirmCancelPostBack") == "1")
			{
				string assetId2 = base.AssetId;
				string formParameter4 = GetFormParameter("bm");
				string formParameter5 = GetFormParameter("cm");
				StorefrontBase.RedirectToAppDetails(assetId2, (SPAppMetadataCatalogType)0, formParameter4, formParameter5);
				ULS.SendTraceTag(576275342u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)50, "Showing purchase confirm view to customer.");
			}
			else if (GetFormParameter("ConfirmPostBack") == "1")
			{
				val = OfficeRedirect();
				ULS.SendTraceTag(576275341u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)50, "Customer confirmed the process to buy the app.");
			}
			else
			{
				val = OfficeRedirectWithoutConfirm();
				if ((int)val != 0)
				{
					ULS.SendTraceTag(576275340u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, "Post app license acquisition did not result in a successful license import after confirming. HugState:{0} ", new object[1] { val });
				}
			}
		}
		if (!base.HasTask || base.HasRenderTask)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n{0}\r\n\r\nfunction _registerStorefrontScript()\r\n{{\r\n    SP.Storefront.StorefrontPublic.start();\r\n}}\r\n\r\nExecuteOrDelayUntilScriptLoaded(_registerStorefrontScript, 'sp.storefront.js');", new object[1] { WriteStorefrontContext(val) });
			SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "SPStorefrontAppMain", text);
			ULS.SendTraceTag(4522435u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)50, "Checking if user has install rights.");
			if (!SPAppAdministrationSecurityContext.CheckForInstallRights(SPContext.Current.Web))
			{
				ULS.SendTraceTag(4522436u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "User does NOT have install rights.");
			}
		}
	}

	internal override void WriteSpecificStorefrontContext(StorefrontHugState hugPostBack, StringBuilder contextBuilder, string keyValueFormat)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected I4, but got Unknown
		string formParameter = GetFormParameter("LC");
		string formParameter2 = GetFormParameter("PM");
		string assetId = base.AssetId;
		contextBuilder.AppendFormat(keyValueFormat, "Hug", (int)hugPostBack);
		contextBuilder.AppendFormat(keyValueFormat, "AppName", SPHttpUtility.EcmaScriptStringLiteralEncode(base.AppName));
		contextBuilder.AppendFormat(keyValueFormat, "AppId", SPHttpUtility.EcmaScriptStringLiteralEncode(assetId));
		contextBuilder.AppendFormat(keyValueFormat, "CM", SPHttpUtility.EcmaScriptStringLiteralEncode(formParameter));
		contextBuilder.AppendFormat(keyValueFormat, "PM", SPHttpUtility.EcmaScriptStringLiteralEncode(formParameter2));
		contextBuilder.AppendFormat(keyValueFormat, "IsPurchaseOn", IsUserAbleToPurchaseApps().ToString(CultureInfo.InvariantCulture));
		contextBuilder.AppendFormat(keyValueFormat, "IsCorporateCatalogSite", base.IsCorporateCatalogSite.ToString(CultureInfo.InvariantCulture));
		contextBuilder.AppendFormat(keyValueFormat, "UniqueCatalogId", SPHttpUtility.EcmaScriptStringLiteralEncode(SPMarketplaceSettings.GetUniqueCatalogId(SPContext.Current.Site)));
		contextBuilder.AppendFormat(keyValueFormat, "EnvNotice", SPHttpUtility.EcmaScriptStringLiteralEncode(OfficeProxySettings.EnvironmentNotice));
		contextBuilder.AppendFormat(keyValueFormat, "AssetId", SPHttpUtility.EcmaScriptStringLiteralEncode(base.AssetId));
		contextBuilder.AppendFormat(keyValueFormat, "PurchaseLC", SPHttpUtility.EcmaScriptStringLiteralEncode(base.PurchaseLC));
		contextBuilder.AppendFormat(keyValueFormat, "ProductId", SPHttpUtility.EcmaScriptStringLiteralEncode(base.ProductId));
		contextBuilder.AppendFormat(keyValueFormat, "PurchaseMarket", SPHttpUtility.EcmaScriptStringLiteralEncode(base.PurchaseMarket));
		contextBuilder.AppendFormat(keyValueFormat, "PurchaseReturnToken", SPHttpUtility.EcmaScriptStringLiteralEncode(base.PurchaseReturnToken));
	}
}
