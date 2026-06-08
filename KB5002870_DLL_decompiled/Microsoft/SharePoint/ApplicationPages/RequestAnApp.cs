using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RequestAnApp : StorefrontDialogBase
{
	private const string AssetIdKey = "AssetId";

	private const string ContentMarketKey = "ContentMarket";

	private const string BillingMarketKey = "BillingMarket";

	private const string NeedTAApprovalKey = "needta";

	private const string NeedPurchasingApprovalKey = "needp";

	private const string ProductIdKey = "ProductId";

	protected InputFormSection RequestedUserSeatsInputFormSection;

	protected InputFormRadioButton RadioMultiUserLicense;

	protected InputFormRadioButton RadioSiteLicense;

	protected TextBox TextBoxRequestedSeats;

	protected InputFormRequiredFieldValidator RequestedSeatsValidator;

	protected InputFormRangeValidator RequestedSeatsRangeValidator;

	protected InputFormTextBox RequestJustification;

	protected EncodedLiteral PageTitle;

	private string assetId;

	private string productId;

	private string contentMarket;

	private string billingMarket;

	private int? requestedSeats = null;

	private bool? isSiteLicense = null;

	private SPAppMetadataDetail appMetadataDetail;

	private bool? IsSiteLicense
	{
		get
		{
			if (!isSiteLicense.HasValue)
			{
				string formParameter = GetFormParameter("sl");
				if (!string.IsNullOrWhiteSpace(formParameter))
				{
					int result = 0;
					if (!int.TryParse(formParameter, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
					{
						result = 0;
					}
					isSiteLicense = result == 1;
				}
			}
			return isSiteLicense;
		}
	}

	private int? RequestedSeats
	{
		get
		{
			if (!requestedSeats.HasValue)
			{
				string formParameter = GetFormParameter("Seats");
				if (!string.IsNullOrWhiteSpace(formParameter) && int.TryParse(formParameter, out var result) && result > 0)
				{
					requestedSeats = result;
				}
			}
			return requestedSeats;
		}
	}

	private string AssetId
	{
		get
		{
			if (assetId == null)
			{
				assetId = GetFormParameter("AssetID");
			}
			return assetId;
		}
	}

	private string BillingMarket
	{
		get
		{
			if (billingMarket == null)
			{
				billingMarket = GetFormParameter("bm");
			}
			return billingMarket;
		}
	}

	private string ContentMarket
	{
		get
		{
			if (contentMarket == null)
			{
				contentMarket = GetFormParameter("cm");
			}
			return contentMarket;
		}
	}

	private string ProductId
	{
		get
		{
			if (productId == null)
			{
				productId = GetFormParameter("productId");
			}
			return productId;
		}
	}

	private bool NeedsTenantAdminApproval => "1" == GetFormParameter("needta");

	private bool NeedsPurchasingApproval
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Invalid comparison between Unknown and I4
			if ("1" == GetFormParameter("needp") && AppMetadataDetail != null)
			{
				return (int)AppMetadataDetail.BasicDetails.Catalog == 0;
			}
			return false;
		}
	}

	private SPAppMetadataDetail AppMetadataDetail
	{
		get
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			if (appMetadataDetail == null)
			{
				if (!string.IsNullOrEmpty(AssetId))
				{
					OfficeProxy.GetAppDetails(BillingMarket, ContentMarket, AssetId, ref appMetadataDetail);
				}
				else if (SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(((UnsecuredLayoutsPageBase)this).Web))
				{
					SPTenantCorporateCatalogAccessor val = new SPTenantCorporateCatalogAccessor(((UnsecuredLayoutsPageBase)this).Web);
					try
					{
						if (Guid.TryParse(ProductId, out var result))
						{
							appMetadataDetail = ((SPCorporateCatalogAccessorBase)val).GetAppDetailsByProductID(result);
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
			return appMetadataDetail;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SQM.DpIncrementOne((SQMDP)11334);
		if (NeedsPurchasingApproval)
		{
			if (!((Page)(object)this).IsPostBack)
			{
				if (IsSiteLicense.HasValue && IsSiteLicense.Value)
				{
					((CheckBox)(object)RadioSiteLicense).Checked = true;
				}
				else if (RequestedSeats.HasValue)
				{
					TextBoxRequestedSeats.Text = RequestedSeats.Value.ToString(CultureInfo.CurrentCulture);
				}
			}
			TextBoxRequestedSeats.Enabled = ((CheckBox)(object)RadioMultiUserLicense).Checked;
			((WebControl)(object)RequestedSeatsValidator).Enabled = ((CheckBox)(object)RadioMultiUserLicense).Checked;
			((WebControl)(object)RequestedSeatsRangeValidator).Enabled = ((CheckBox)(object)RadioMultiUserLicense).Checked;
		}
		else
		{
			((Control)(object)RequestedUserSeatsInputFormSection).Visible = false;
		}
		((Literal)(object)PageTitle).Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequests_RequestAnApp_PageTitle", new object[1] { AppMetadataDetail.BasicDetails.Title });
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected void ButtonRequest_Click(object sender, EventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		ValidateFormDigest();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected O, but got Unknown
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected O, but got Unknown
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Expected O, but got Unknown
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Expected I4, but got Unknown
			SPAppRequestsAccessor val = new SPAppRequestsAccessor(SPContext.Current.Web);
			try
			{
				string empty = string.Empty;
				if (NeedsPurchasingApproval)
				{
					int seats = int.Parse(TextBoxRequestedSeats.Text, CultureInfo.CurrentCulture);
					SPAppRequest val2 = new SPAppRequest();
					val2.AssetID = AssetId;
					val2.ContentMarket = contentMarket;
					val2.BillingMarket = BillingMarket;
					val2.RequestedBy = SPContext.Current.Web.CurrentUser;
					val2.Title = AppMetadataDetail.BasicDetails.Title;
					val2.ThumbnailUrl = appMetadataDetail.BasicDetails.ThumbnailUrl;
					val2.ProductID = appMetadataDetail.BasicDetails.ProductId;
					val2.IsSiteLicense = ((CheckBox)(object)RadioSiteLicense).Checked;
					val2.Seats = seats;
					val2.Justification = ((TextBox)(object)RequestJustification).Text;
					SPAppRequest val3 = val2;
					SQM.DpIncrementOne((SQMDP)11325);
					SPUserEngagement.WriteLog("AppPurchaseRequestCreate", (Dictionary<string, object>)null);
					Guid guid = val.AddRequest(val3);
					empty = val.GetAppRequestStorePurchaseUrl(guid);
					SPAppApprovalUtility.SendAppRequestEmail(((UnsecuredLayoutsPageBase)this).Web, AppMetadataDetail, ((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).Name, ((TextBox)(object)RequestJustification).Text, empty, (SPAppRequestType)0);
				}
				if (NeedsTenantAdminApproval && SPAppApprovalUtility.IsAppPermissionRequestFlowEnabled(SPContext.Current))
				{
					SPAppRequest val4 = new SPAppRequest();
					val4.AssetID = AssetId;
					val4.ContentMarket = contentMarket;
					val4.BillingMarket = BillingMarket;
					val4.RequestedBy = SPContext.Current.Web.CurrentUser;
					val4.Title = AppMetadataDetail.BasicDetails.Title;
					val4.ThumbnailUrl = appMetadataDetail.BasicDetails.ThumbnailUrl;
					val4.ProductID = appMetadataDetail.BasicDetails.ProductId;
					val4.IsSiteLicense = ((CheckBox)(object)RadioSiteLicense).Checked;
					val4.Seats = 0;
					val4.Justification = ((TextBox)(object)RequestJustification).Text;
					val4.Status = (SPAppRequestStatus)128;
					val4.PermissionXml = AppMetadataDetail.BasicDetails.PermissionsXML;
					val4.InstallationSiteId = ((UnsecuredLayoutsPageBase)this).Web.Site.ID;
					val4.InstallationWebId = ((UnsecuredLayoutsPageBase)this).Web.ID;
					val4.Catalog = (int)AppMetadataDetail.BasicDetails.Catalog;
					SPAppRequest val5 = val4;
					SQM.DpIncrementOne((SQMDP)11328);
					SPUserEngagement.WriteLog("AppPermissionRequestCreate", (Dictionary<string, object>)null);
					Guid guid2 = val.AddRequest(val5);
					empty = val.GetAppRequestApproveRejectPageUrlForRequest(guid2);
					SPAppApprovalUtility.SendAppRequestEmail(((UnsecuredLayoutsPageBase)this).Web, AppMetadataDetail, ((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).Name, ((TextBox)(object)RequestJustification).Text, empty, (SPAppRequestType)1);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			string s = "<script type=\"text/javascript\">window.frameElement.commonModalDialogClose(1, null);</script>";
			((Page)(object)this).Response.Clear();
			((Page)(object)this).Response.Write(s);
			((Page)(object)this).Response.End();
		}
		else
		{
			SPUtility.Redirect("addanapp.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
	}

	private string GetFormParameter(string parameterKey)
	{
		return ((Control)(object)this).Page.Request[parameterKey];
	}

	private static void ValidateFormDigest()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
	}
}
