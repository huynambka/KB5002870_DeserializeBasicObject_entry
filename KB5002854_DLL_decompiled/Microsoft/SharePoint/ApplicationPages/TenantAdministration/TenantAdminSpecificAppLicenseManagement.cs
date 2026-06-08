using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public class TenantAdminSpecificAppLicenseManagement : TenantAdminAppLicensingSpecificLicensePageBase, IPostBackEventHandler
{
	private delegate IEnumerable<SPAppLicenseUser> PersistUserDelegate(Guid licenseId, Guid productId, SPAppLicenseUser[] userIdentitiesArray);

	private const string SpecificAppLicenseManagementUrl = "TA_SpecificAppLicenseManagement.aspx?LicenseId={0}&ProductId={1}";

	private const string AllAppLicensesManagementUrl = "TA_AllAppLicensesManagement.aspx";

	private const string SpecificAppLicenseManagementUrlWithoutLicenseId = "TA_SpecificAppLicenseManagement.aspx?ProductId={0}";

	private const int MaxNumberOfOtherLicenses = 100;

	private const string LicenseIdParameterName = "LicenseId";

	private const int availableSeatsInAllUsersLicense = -1000;

	private const int MaxNumberOfLicenseDirectors = 30;

	private const string GapBetweenLicensedPeopleAndAppInformationDivisions = "40px";

	private const string GapBetweenLicensedPeopleAndTrialHeroTextDivisions = "30px";

	protected SPGridView userAssignmentsGridView;

	protected SPGridView licenseDirectorsGridView;

	protected EncodedLiteral title;

	protected EncodedLiteral titleInTitleArea;

	protected EncodedLiteral maxUserCount;

	protected EncodedLiteral currentUserCount;

	protected Literal cancelUserAssignmentAdd;

	protected Literal cancelLicenseDirectorAdd;

	protected HtmlInputHidden selectedUserAssignments;

	protected HtmlInputHidden userIdentityToRemove;

	protected HtmlInputHidden userKeyToRemove;

	protected HtmlInputHidden licenseIdForPostBack;

	protected HtmlInputHidden proposedUserForAddition;

	protected HtmlGenericControl trialOrSubscriptionHeroTextDivision;

	protected HtmlGenericControl licensedPeopleDivision;

	protected HtmlGenericControl noUserAssignmentManagementArea;

	protected HtmlGenericControl userAssignmentsManagementArea;

	protected HtmlGenericControl searchedUsersNotFoundArea;

	protected HtmlGenericControl licenseManagementArea;

	protected HtmlGenericControl actionsForUserAssignmentArea;

	protected HtmlGenericControl licenseDirectorsManagementArea;

	protected HtmlGenericControl actionsForLicenseDirectorsAssignmentArea;

	protected PeopleEditor userAssignmentsPicker;

	protected PeopleEditor licenseDirectorPicker;

	protected PeopleEditor searchUserPicker;

	protected DropDownList otherLicensesDropDown;

	protected HtmlTable licenseDirectorAddingArea;

	protected HtmlTable userAssignmentAddingArea;

	protected HtmlTable licenseDirectorAssignmentsTitleArea;

	protected ObjectDataSource userAssignmentsDS;

	protected LinkButton searchUserAssignmentsButton;

	protected LinkButton cancelSearchUserAssignmentsButton;

	protected Image imageForIconUrlVerification;

	protected ImageButton addLicenseDirectorImage;

	protected ImageButton addUserAssignmentImage;

	protected HtmlImage iconImageForDisplay;

	protected Label appNameForDisplay;

	protected Label providerNameForDisplay;

	protected Label labelForOtherLicensesDropDown;

	protected Label seatAvailabilityText;

	protected Label seatOrientedActionLinks;

	protected Label seatOrientedActionLinksAssignmentDisabled;

	protected Label addLicenseDirectorLink;

	protected Label addLicenseDirectorLinkDisabled;

	protected Label SearchedUsersNotFoundText;

	protected Label SearchedUserNotFoundText;

	protected Label trialOrSubscriptionHeroTextAndLink;

	protected Label ProposedUserText;

	protected Menu ActionsForAppLicense;

	protected MenuTemplate MenuTemplateActionsForAppLicense;

	protected MenuItemTemplate MenuItemViewInMarketplace;

	protected MenuItemTemplate MenuItemRefreshLicenseDetails;

	protected MenuItemTemplate MenuItemDeleteLicenseLink;

	private SPManageableAppLicense manageableAppLicense;

	private bool isSearch;

	private bool isPostBackForUserAddition;

	private Dictionary<string, string> searchedUsersInfo;

	public Guid LicenseId
	{
		get
		{
			Guid guidQueryParameter = GetGuidQueryParameter("LicenseId");
			if (guidQueryParameter != Guid.Empty)
			{
				return guidQueryParameter;
			}
			return new Guid(licenseIdForPostBack.Value);
		}
		set
		{
			licenseIdForPostBack.Value = value.ToString();
		}
	}

	public Dictionary<string, string> SearchedUsersInfo
	{
		get
		{
			if (searchedUsersInfo == null && isSearch && ((EntityEditor)searchUserPicker).IsValid)
			{
				searchedUsersInfo = new Dictionary<string, string>(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
				GetResolvedUserClaimTokens(searchUserPicker, searchedUsersInfo);
			}
			return searchedUsersInfo;
		}
	}

	public string[] SearchedUsers
	{
		get
		{
			if (SearchedUsersInfo != null)
			{
				return SearchedUsersInfo.Keys.ToArray();
			}
			return null;
		}
	}

	public string SelfLicenseDirectorDeletionConfirmation => SPResource.GetString(CultureInfo.CurrentUICulture, "SelfLicenseDirectorRemovalConfirmation", new object[0]);

	public string LicenseDirectorDeletionConfirmation => SPResource.GetString(CultureInfo.CurrentUICulture, "LicenseDirectorDeletionConfirmation", new object[0]);

	public string UserAssignmentDeletionConfirmation => SPResource.GetString(CultureInfo.CurrentUICulture, "UserAssignmentDeletionConfirmation", new object[0]);

	public int IsCurrentUser(string userKey)
	{
		string currentUserKey = SPAppLicenseManager.GetCurrentUserKey(((UnsecuredLayoutsPageBase)this).Web);
		if (!(currentUserKey == userKey))
		{
			return 0;
		}
		return 1;
	}

	public void AddLicenseDirectors(object sender, EventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			ULS.SendTraceTag(1438983u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Canary check failed for post back to specific app license management UI.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		PersistUsers(licenseDirectorPicker, LicenseId, base.ProductId, (PersistUserDelegate)base.LicenseManager.AddLicenseDirectors);
		if (!string.IsNullOrEmpty(((EntityEditor)licenseDirectorPicker).ErrorMessage))
		{
			licenseDirectorAddingArea.Style["display"] = "";
			addLicenseDirectorLink.Style["display"] = "none";
			addLicenseDirectorLinkDisabled.Style["display"] = "";
			addLicenseDirectorImage.Enabled = false;
		}
	}

	public void SearchUserAssignments(object sender, EventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			ULS.SendTraceTag(1438984u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Canary check failed for post back to specific app license management UI.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		if (((EntityEditor)searchUserPicker).IsValid && ((EntityEditor)searchUserPicker).ResolvedEntities.Count > 0)
		{
			isSearch = true;
			((GridView)(object)userAssignmentsGridView).PageIndex = 0;
			cancelSearchUserAssignmentsButton.Style["display"] = "";
		}
	}

	public void AddUserAssignments(object sender, EventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			ULS.SendTraceTag(1946633u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Canary check failed for post back to specific app license management UI.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		PersistUsers(userAssignmentsPicker, LicenseId, base.ProductId, (PersistUserDelegate)base.LicenseManager.AddUserLicenseAssignments);
		if (!string.IsNullOrEmpty(((EntityEditor)userAssignmentsPicker).ErrorMessage))
		{
			userAssignmentAddingArea.Style["display"] = "";
			seatOrientedActionLinks.Style["display"] = "none";
			seatOrientedActionLinksAssignmentDisabled.Style["display"] = "";
			addUserAssignmentImage.Enabled = false;
		}
	}

	public void ViewAppDetailsInMarketplace(object sender, EventArgs e)
	{
		string text = StorefrontUrl.ConstructWebRelativeBaseUrl();
		string text2 = SPAlternateUrl.ContextUri.ToString();
		string text3 = ((Literal)(object)title).Text;
		string assetId = ((SPAppLicense)manageableAppLicense).AssetId;
		string contentMarket = ((SPAppLicense)manageableAppLicense).ContentMarket;
		string text4 = StorefrontUrl.ConstructDetailsQueryString(text2, text3, assetId, (SPAppMetadataCatalogType)0, ((SPAppLicense)manageableAppLicense).BillingMarket, contentMarket);
		SPUtility.Redirect(text, (SPRedirectFlags)0, HttpContext.Current, text4);
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_022e: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected O, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest())
		{
			ULS.SendTraceTag(1148481u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Canary check failed for post back to specific app license management UI.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		switch (eventArgument)
		{
		case "RemoveLicenseDirector":
			if (!string.IsNullOrEmpty(userIdentityToRemove.Value) && !string.IsNullOrEmpty(userKeyToRemove.Value))
			{
				SPAppLicenseUser[] array2 = (SPAppLicenseUser[])(object)new SPAppLicenseUser[1]
				{
					new SPAppLicenseUser(userIdentityToRemove.Value, userKeyToRemove.Value)
				};
				base.LicenseManager.RemoveLicenseDirectors(LicenseId, base.ProductId, array2);
			}
			else
			{
				ULS.SendTraceTag(1438986u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "No user selection data can be retrieved.");
			}
			break;
		case "RemoveUserAssignment":
			if (!string.IsNullOrEmpty(userIdentityToRemove.Value) && !string.IsNullOrEmpty(userKeyToRemove.Value))
			{
				SPAppLicenseUser[] array = (SPAppLicenseUser[])(object)new SPAppLicenseUser[1]
				{
					new SPAppLicenseUser(userIdentityToRemove.Value, userKeyToRemove.Value)
				};
				base.LicenseManager.RemoveUserLicenseAssignments(LicenseId, base.ProductId, array);
			}
			else
			{
				ULS.SendTraceTag(1438987u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "No user selection data can be retrieved.");
			}
			break;
		case "RedirectToAppDetailsInStorefront":
			ViewAppDetailsInMarketplace(null, null);
			break;
		case "DeleteLicense":
			base.LicenseManager.DeleteLicense(base.ProductId, LicenseId);
			SPUtility.Redirect("TA_AllAppLicensesManagement.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
			break;
		case "ExpandUserAdditionDiv":
			isPostBackForUserAddition = true;
			isSearch = false;
			break;
		case "AddProposedNewUser":
			try
			{
				base.LicenseManager.AddUserLicenseAssignments(LicenseId, base.ProductId, (SPAppLicenseUser[])(object)new SPAppLicenseUser[1]
				{
					new SPAppLicenseUser(proposedUserForAddition.Value, SPUtility.GetFullUserKeyFromFullName(proposedUserForAddition.Value))
				});
				break;
			}
			catch (AppManagementServiceException ex)
			{
				AppManagementServiceException ex2 = ex;
				string text = "alert(\"" + ((Exception)(object)ex2).Message + "\");return false;";
				((Control)(object)this).Context.Response.Write("<script type=\"text/javascript\">" + text + "</script>");
				break;
			}
		}
	}

	protected override void OnLoad(EventArgs args)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected I4, but got Unknown
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Expected O, but got Unknown
		base.OnLoad(args);
		SetupPickersForClaims();
		AttachEventHandlersToGridViews();
		((WebControl)(object)userAssignmentsGridView).CssClass += " ms-licensing-usersgrid";
		((WebControl)(object)licenseDirectorsGridView).CssClass += " ms-licensing-managersgrid";
		if (!((Page)(object)this).IsPostBack)
		{
			bool forCurrentUser = (int)((UnsecuredLayoutsPageBase)this).Web.Site.AdministrationSiteType != 1 && !SPFarm.Local.CurrentUserIsAdministrator();
			SPAppLicenseCollection manageableAppLicensesForCurrentApp = GetManageableAppLicensesForCurrentApp(forCurrentUser);
			GetCurrentLicenseId(manageableAppLicensesForCurrentApp);
			int licenseIndex = 0;
			int indexToSelect = -1;
			Dictionary<string, string> userFullNameResolutionCache = new Dictionary<string, string>();
			InitializeLicensesDropDown(manageableAppLicensesForCurrentApp, ref licenseIndex, ref indexToSelect, userFullNameResolutionCache);
		}
		userAssignmentAddingArea.Style["display"] = "none";
		licenseDirectorAddingArea.Style["display"] = "none";
		cancelSearchUserAssignmentsButton.Style["display"] = "none";
		otherLicensesDropDown.SelectedIndexChanged += OtherLicensesDropDownSelectedIndexChanged;
		manageableAppLicense = base.LicenseManager.GetManageableLicenseById(LicenseId, base.ProductId);
		if (manageableAppLicense == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ManageableAppLicenseCannotBeFound", new object[0]));
		}
		if (((SPAppLicenseWithAppInfo)manageableAppLicense).LicensedAppInfo.IconUrl != null)
		{
			string text = ((SPAppLicenseWithAppInfo)manageableAppLicense).LicensedAppInfo.IconUrl.ToString();
			if (SPUrlUtility.IsProtocolAllowed(text))
			{
				imageForIconUrlVerification.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(text);
				imageForIconUrlVerification.ImageUrl = imageForIconUrlVerification.ImageUrl.TrimStart();
				if (SPAlternateUrl.ContextUri.AbsoluteUri.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && imageForIconUrlVerification.ImageUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
				{
					imageForIconUrlVerification.ImageUrl = "https://" + imageForIconUrlVerification.ImageUrl.Remove(0, "http://".Length);
				}
			}
			else
			{
				imageForIconUrlVerification.ImageUrl = null;
			}
		}
		else
		{
			imageForIconUrlVerification.ImageUrl = null;
		}
		AppSubscriptionStatus subscriptionStatus = ((SPAppLicense)manageableAppLicense).SubscriptionStatus;
		switch (subscriptionStatus - 1)
		{
		case 1:
		{
			string format = "var statusId = addStatus(\"\", \"{0}\", false); setStatusPriColor(statusId, \"yellow\");";
			string text2 = string.Format(CultureInfo.InvariantCulture, "<a class='{0}' target='{1}' href='{2}'>", new object[3]
			{
				"ms-link",
				"_blank",
				SPAppMetadataDetail.GetFailedPaymentUrl(((SPAppLicense)manageableAppLicense).AssetId, ((SPAppLicense)manageableAppLicense).ContentMarket)
			});
			string format2 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "LicenseFailedPaymentWarning", new object[0]));
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "statusScript", string.Format(CultureInfo.InvariantCulture, format, new object[1] { string.Format(CultureInfo.CurrentUICulture, format2, new object[2] { text2, "</a>" }) }));
			goto case 0;
		}
		case 0:
		{
			MenuItemTemplate val = new MenuItemTemplate();
			val.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "CancelLicenseLinkText", new object[0]);
			val.Description = SPResource.GetString(CultureInfo.CurrentUICulture, "CancelLicenseLinkText", new object[0]);
			val.ClientOnClickNavigateUrl = SPAppMetadataDetail.GetCancelSubscriptionUrl(((SPAppLicense)manageableAppLicense).AssetId, ((SPAppLicense)manageableAppLicense).ContentMarket);
			val.Sequence = 3;
			((Control)(object)MenuTemplateActionsForAppLicense).Controls.Add((Control)(object)val);
			break;
		}
		}
		if (((SPAppLicense)manageableAppLicense).IsTokenExpired)
		{
			ULS.SendTraceTag(7406541u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)50, "SPLicenseRenewalPreserveDeletedLicenses: Display resync message on licesne management page.");
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "sp.res.resx", true, false);
			string purchaseUrl = SPAppMetadataDetail.GetPurchaseUrl(((SPAppLicense)manageableAppLicense).AssetId, string.Empty, string.Empty, false, "sharepointreacquire", ((SPAppLicense)manageableAppLicense).BillingMarket, ((SPAppLicense)manageableAppLicense).ContentMarket);
			string text3 = string.Format(CultureInfo.InvariantCulture, "<a class='ms-link' href='{0}'>", new object[1] { purchaseUrl });
			string text4 = "</a>";
			string text5 = "SP.Res.storefront_AppDetails_ResyncMessage";
			string text6 = string.Format(CultureInfo.InvariantCulture, "var preservedStatusId = addStatus(\"\", \"{0}\" + {1} + \"{2}\", false); setStatusPriColor(preservedStatusId, \"yellow\");", new object[3] { text3, text5, text4 });
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "preservedStatusScript", text6);
		}
		MenuItemRefreshLicenseDetails.ClientOnClickNavigateUrl = SPAppMetadataDetail.GetPurchaseUrl(((SPAppLicense)manageableAppLicense).AssetId, string.Empty, string.Empty, false, "sharepointreacquire", ((SPAppLicense)manageableAppLicense).BillingMarket, ((SPAppLicense)manageableAppLicense).ContentMarket);
		appNameForDisplay.Text = SPHttpUtility.HtmlEncode(((SPAppLicenseWithAppInfo)manageableAppLicense).LicensedAppInfo.AppName);
		providerNameForDisplay.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ProviderNameDisplayText", new object[0]), new object[1] { ((SPAppLicenseWithAppInfo)manageableAppLicense).LicensedAppInfo.ProviderName }));
		labelForOtherLicensesDropDown.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "LabelForOtherLicensesDropDown", new object[0]);
		iconImageForDisplay.Attributes.Add("onload", "javascript:IconVerificationSuccessfulAction();");
		imageForIconUrlVerification.Attributes.Add("onload", "javascript:IconVerificationSuccessfulAction()");
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Invalid comparison between Unknown and I4
		if ((int)((SPAppLicense)manageableAppLicense).LicenseType == 0 || (int)((SPAppLicense)manageableAppLicense).LicenseType == 2)
		{
			userAssignmentsManagementArea.Style["display"] = "";
			noUserAssignmentManagementArea.Style["display"] = "none";
			searchedUsersNotFoundArea.Style["display"] = "none";
			seatOrientedActionLinks.Style["display"] = (isPostBackForUserAddition ? "none" : "");
			seatOrientedActionLinksAssignmentDisabled.Style["display"] = (isPostBackForUserAddition ? "" : "none");
			if (isPostBackForUserAddition)
			{
				addUserAssignmentImage.Attributes.Add("enabled", "false");
			}
			else
			{
				addUserAssignmentImage.Enabled = true;
			}
			((WebControl)(object)searchUserPicker).Style["display"] = "";
			searchUserAssignmentsButton.Style["display"] = "";
			if (isPostBackForUserAddition)
			{
				userAssignmentAddingArea.Style["display"] = "";
			}
			actionsForUserAssignmentArea.Style["display"] = "";
			if (!isSearch)
			{
				((EntityEditor)searchUserPicker).Entities.Clear();
				cancelSearchUserAssignmentsButton.Style["display"] = "none";
			}
			else
			{
				cancelSearchUserAssignmentsButton.Style["display"] = "";
			}
		}
		else
		{
			userAssignmentsManagementArea.Style["display"] = "none";
			noUserAssignmentManagementArea.Style["display"] = "";
			searchedUsersNotFoundArea.Style["display"] = "none";
			seatOrientedActionLinks.Style["display"] = "none";
			seatOrientedActionLinksAssignmentDisabled.Style["display"] = "";
			addUserAssignmentImage.Enabled = false;
			((WebControl)(object)searchUserPicker).Style["display"] = "none";
			searchUserAssignmentsButton.Style["display"] = "none";
			cancelSearchUserAssignmentsButton.Style["display"] = "none";
			actionsForUserAssignmentArea.Style["display"] = "none";
		}
		addLicenseDirectorLink.Style["display"] = "";
		addLicenseDirectorLinkDisabled.Style["display"] = "none";
		addLicenseDirectorImage.Enabled = true;
		((Literal)(object)title).Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppSpecificLicenseManagementTitle", new object[0]), new object[1] { ((SPAppLicenseWithAppInfo)manageableAppLicense).LicensedAppInfo.AppName }));
		if (((UnsecuredLayoutsPageBase)this).Web.UIVersion < 15)
		{
			((Literal)(object)titleInTitleArea).Text = ((Literal)(object)title).Text;
		}
		addUserAssignmentImage.OnClientClick = (isSearch ? "__doPostBack('__Page', 'ExpandUserAdditionDiv')" : "javascript:ShowAddNewUserAssignment();return false;");
		seatOrientedActionLinks.Text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SeatOrientedActionsText", new object[0]), isSearch ? "<a class=\"ms-heroCommandLink\" href=\"javascript:void(0);\" onclick=\"__doPostBack('__Page', 'ExpandUserAdditionDiv')\">" : "<a class=\"ms-heroCommandLink\" href=\"javascript:ShowAddNewUserAssignment();\">", "</a>", "<a class=\"ms-heroCommandLink\" href=\"javascript:void(0);\" onclick=\"__doPostBack('__Page', 'RedirectToAppDetailsInStorefront')\">", "</a>");
		seatOrientedActionLinksAssignmentDisabled.Text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SeatOrientedActionsText", new object[0]), "", "", "<a class=\"ms-heroCommandLink\" href=\"javascript:void(0);\" onclick=\"__doPostBack('__Page', 'RedirectToAppDetailsInStorefront')\">", "</a>");
		addLicenseDirectorLink.Text = string.Format(CultureInfo.InvariantCulture, "<a class=\"ms-heroCommandLink\" href=\"javascript:ShowAddNewLicenseDirector();\">" + SPResource.GetString(CultureInfo.CurrentUICulture, "AddLicenseDirectorText", new object[0]) + "</a>");
		addLicenseDirectorLinkDisabled.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AddLicenseDirectorText", new object[0]);
		cancelUserAssignmentAdd.Text = string.Format(CultureInfo.InvariantCulture, "<a class=\"ms-calloutLink\" href=\"javascript:HideAddNewUserAssignment();\">{0}</a>", new object[1] { SPResource.GetString(CultureInfo.CurrentUICulture, "AddUserItemCancelButtonText", new object[0]) });
		cancelLicenseDirectorAdd.Text = string.Format(CultureInfo.InvariantCulture, "<a class=\"ms-calloutLink\" href=\"javascript:HideAddNewLicenseDirector();\">{0}</a>", new object[1] { SPResource.GetString(CultureInfo.CurrentUICulture, "AddUserItemCancelButtonText", new object[0]) });
		bool flag = (int)((SPAppLicense)manageableAppLicense).LicenseType == 0 || (int)((SPAppLicense)manageableAppLicense).LicenseType == 1;
		if (flag && ((SPAppLicense)manageableAppLicense).ExpirationDate == DateTime.MaxValue)
		{
			trialOrSubscriptionHeroTextDivision.Style["display"] = "none";
			licensedPeopleDivision.Style["padding-top"] = "40px";
		}
		else
		{
			trialOrSubscriptionHeroTextDivision.Style["display"] = "";
			licensedPeopleDivision.Style["padding-top"] = "30px";
			if (((SPAppLicense)manageableAppLicense).IsUnlimitedTime)
			{
				trialOrSubscriptionHeroTextAndLink.Text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "UnlimitedTimeHeroText", new object[0]), new object[2] { "<a class=\"ms-heroCommandLink\" href=\"javascript:void(0);\" onclick=\"__doPostBack('__Page', 'RedirectToAppDetailsInStorefront')\">", "</a>" });
			}
			else if (((SPAppLicense)manageableAppLicense).IsLicenseExpired)
			{
				if (flag)
				{
					trialOrSubscriptionHeroTextAndLink.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "ExpiredSubscriptionHeroText", new object[0]);
				}
				else
				{
					trialOrSubscriptionHeroTextAndLink.Text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ExpiredLimitedTimeHeroText", new object[0]), new object[2] { "<a class=\"ms-heroCommandLink\" href=\"javascript:void(0);\" onclick=\"__doPostBack('__Page', 'RedirectToAppDetailsInStorefront')\">", "</a>" });
				}
			}
			else if (!flag)
			{
				trialOrSubscriptionHeroTextAndLink.Text = string.Format(CultureInfo.InvariantCulture, SPLocUtility.GetLocalizedCountValue(SPResource.GetString(CultureInfo.CurrentUICulture, "NonExpiredLimitedTimeHeroText", new object[0]), SPResource.GetString(CultureInfo.CurrentUICulture, "NonExpiredLimitedTimeHeroTextIntervals", new object[0]), ((SPAppLicense)manageableAppLicense).RemainingDays), new object[3]
				{
					((SPAppLicense)manageableAppLicense).RemainingDays,
					"<a class=\"ms-heroCommandLink\" href=\"javascript:void(0);\" onclick=\"__doPostBack('__Page', 'RedirectToAppDetailsInStorefront')\">",
					"</a>"
				});
			}
		}
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	private void InitializeLicensesDropDown(SPAppLicenseCollection appLicenses, ref int licenseIndex, ref int indexToSelect, Dictionary<string, string> userFullNameResolutionCache)
	{
		foreach (SPAppLicense item in (ReadOnlyCollection<SPAppLicense>)(object)appLicenses)
		{
			if (item.LicenseId == LicenseId)
			{
				indexToSelect = licenseIndex;
			}
			licenseIndex++;
			otherLicensesDropDown.Items.Add(new ListItem(SPHttpUtility.HtmlEncode(CreateOtherLicenseOption(item, userFullNameResolutionCache)), CreateOtherLicenseUrl(item)));
			if (licenseIndex == 100)
			{
				break;
			}
		}
		if (((ReadOnlyCollection<SPAppLicense>)(object)appLicenses).Count > 100)
		{
			otherLicensesDropDown.Items.Add(new ListItem(SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "OtherLicensesSeeMoreText", new object[0])), "TA_AllAppLicensesManagement.aspx"));
		}
		if (indexToSelect != -1)
		{
			otherLicensesDropDown.SelectedIndex = indexToSelect;
		}
	}

	private void GetCurrentLicenseId(SPAppLicenseCollection appLicenses)
	{
		if (GetGuidQueryParameter("LicenseId") == Guid.Empty)
		{
			LicenseId = ((ReadOnlyCollection<SPAppLicense>)(object)appLicenses)[0].LicenseId;
		}
	}

	private SPAppLicenseCollection GetManageableAppLicensesForCurrentApp(bool forCurrentUser)
	{
		SPAppLicenseCollection manageableAppLicensesForApp = base.LicenseManager.GetManageableAppLicensesForApp(forCurrentUser, base.ProductId, 101);
		if (manageableAppLicensesForApp == null || ((ReadOnlyCollection<SPAppLicense>)(object)manageableAppLicensesForApp).Count == 0)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementAppNotManageableError", new object[0])));
		}
		return manageableAppLicensesForApp;
	}

	private void AttachEventHandlersToGridViews()
	{
		((BaseDataBoundControl)(object)userAssignmentsGridView).DataBound += LicenseUsersDataBound;
		((BaseDataBoundControl)(object)licenseDirectorsGridView).DataBound += LicenseDirectorsDataBound;
		((GridView)(object)userAssignmentsGridView).RowDataBound += UserItemRowDataBound;
		((GridView)(object)licenseDirectorsGridView).RowDataBound += UserItemRowDataBound;
	}

	private void SetupPickersForClaims()
	{
		licenseDirectorPicker.ForceClaims = true;
		userAssignmentsPicker.ForceClaims = true;
		searchUserPicker.ForceClaims = true;
		licenseDirectorPicker.IsClaimsDisabled = false;
		userAssignmentsPicker.IsClaimsDisabled = false;
		searchUserPicker.IsClaimsDisabled = false;
	}

	private void UserItemRowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType == DataControlRowType.DataRow)
		{
			e.Row.Attributes.Add("onmouseover", "OnMouseOverGridViewRow(this);");
			e.Row.Attributes.Add("onmouseout", "OnMouseOutGridViewRow(this);");
			e.Row.Attributes.Add("onclick", "OnClientClickGridViewRow(this);");
		}
	}

	private void OtherLicensesDropDownSelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			ULS.SendTraceTag(1438988u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Canary check failed for post back to specific app license management UI.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		string value = otherLicensesDropDown.SelectedItem.Value;
		SPUtility.Redirect(value, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	private string CreateOtherLicenseUrl(SPAppLicense appLicense)
	{
		return string.Format(CultureInfo.InvariantCulture, "TA_SpecificAppLicenseManagement.aspx?LicenseId={0}&ProductId={1}", new object[2] { appLicense.LicenseId, appLicense.ProductId });
	}

	private void LicenseDirectorsDataBound(object sender, EventArgs e)
	{
		((EntityEditor)licenseDirectorPicker).Entities.Clear();
		if (((GridView)(object)licenseDirectorsGridView).Rows.Count == 30)
		{
			addLicenseDirectorLink.Style["display"] = "none";
			addLicenseDirectorLinkDisabled.Style["display"] = "";
			addLicenseDirectorImage.Enabled = false;
		}
	}

	private void LicenseUsersDataBound(object sender, EventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Invalid comparison between Unknown and I4
		((EntityEditor)userAssignmentsPicker).Entities.Clear();
		int num = ((!isSearch && ((int)((SPAppLicense)manageableAppLicense).LicenseType == 0 || (int)((SPAppLicense)manageableAppLicense).LicenseType == 2)) ? (((SPAppLicense)manageableAppLicense).MaxUserCount - ((GridView)(object)userAssignmentsGridView).Rows.Count) : ((!isSearch) ? (-1000) : (((SPAppLicense)manageableAppLicense).MaxUserCount - ((SPAppLicense)manageableAppLicense).CurrentUserCount)));
		if (num == 0)
		{
			seatOrientedActionLinks.Style["display"] = "none";
			seatOrientedActionLinksAssignmentDisabled.Style["display"] = "";
			addUserAssignmentImage.Enabled = false;
		}
		if (((GridView)(object)userAssignmentsGridView).PageCount > 1)
		{
			((GridView)(object)userAssignmentsGridView).AllowSorting = false;
		}
		if (SearchedUsersInfo != null && ((GridView)(object)userAssignmentsGridView).Rows.Count == 0 && ((int)((SPAppLicense)manageableAppLicense).LicenseType == 0 || (int)((SPAppLicense)manageableAppLicense).LicenseType == 2))
		{
			seatAvailabilityText.Text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SeatsAvailableText", new object[0]), new object[1] { num });
			searchedUsersNotFoundArea.Style["display"] = "";
			userAssignmentsManagementArea.Style["display"] = "none";
			noUserAssignmentManagementArea.Style["display"] = "none";
			if (SearchedUsersInfo.Count > 1)
			{
				SearchedUsersNotFoundText.Style["display"] = "";
				SearchedUserNotFoundText.Style["display"] = "none";
				ProposedUserText.Style["display"] = "none";
			}
			else if (SearchedUsersInfo.Count == 1)
			{
				SearchedUsersNotFoundText.Style["display"] = "none";
				SearchedUserNotFoundText.Style["display"] = "";
				if (num > 0)
				{
					ProposedUserText.Style["display"] = "";
					string text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "RecommendedUserAdditionText", new object[0]), new object[3]
					{
						"",
						"",
						SearchedUsersInfo.Values.First()
					});
					ProposedUserText.Text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "RecommendedUserAdditionText", new object[0]), new object[3]
					{
						string.Format(CultureInfo.InvariantCulture, "<a class=\"ms-hyperlink\" href=\"javascript:void(0);\" onclick=\"__doPostBack('__Page', 'AddProposedNewUser')\"><span class=\"ms-accessible\">{0}</span>", new object[1] { text }),
						"</a>",
						SearchedUsersInfo.Values.First()
					});
					proposedUserForAddition.Value = SearchedUsersInfo.Keys.First();
				}
				else
				{
					ProposedUserText.Style["display"] = "none";
				}
			}
		}
		if (num == -1000)
		{
			seatAvailabilityText.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "SeatsAvailableTextForAllUsersLicenses", new object[0]);
			return;
		}
		seatAvailabilityText.Text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SeatsAvailableText", new object[0]), new object[1] { num });
	}

	private static void PersistUsers(PeopleEditor picker, Guid licenseId, Guid productId, PersistUserDelegate persistUserDelegate)
	{
		//IL_0057: Expected O, but got Unknown
		List<string> list = null;
		Dictionary<string, string> userDisplayNameLookup = new Dictionary<string, string>(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		if (!((EntityEditor)picker).IsValid)
		{
			return;
		}
		list = GetResolvedUserClaimTokens(picker, userDisplayNameLookup);
		int count = ((EntityEditor)picker).ResolvedEntities.Count;
		if (count != 0 && ((EntityEditor)picker).Entities.Count == count)
		{
			bool flag = false;
			try
			{
				persistUserDelegate(licenseId, productId, SPAppLicenseManager.GetLicenseUsersFromUserIdentities((IEnumerable<string>)list));
				flag = true;
			}
			catch (AppManagementServiceException ex)
			{
				AppManagementServiceException ex2 = ex;
				((EntityEditor)picker).ErrorMessage = ((Exception)(object)ex2).Message;
				((EntityEditor)picker).IsValid = false;
			}
			if (flag)
			{
				((EntityEditor)picker).Entities.Clear();
			}
		}
	}

	private static List<string> GetResolvedUserClaimTokens(PeopleEditor picker, Dictionary<string, string> userDisplayNameLookup)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		List<string> list = new List<string>();
		foreach (PickerEntity resolvedEntity in ((EntityEditor)picker).ResolvedEntities)
		{
			PickerEntity val = resolvedEntity;
			string text = SPClaimProviderManager.Local.EncodeClaim(val.Claim);
			list.Add(text);
			userDisplayNameLookup.Add(text, val.DisplayText);
		}
		return list;
	}

	private static string CreateOtherLicenseOption(SPAppLicense appLicense, Dictionary<string, string> userFullNameResolutionCache)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected I4, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		string text2 = null;
		string text3 = null;
		if ((int)appLicense.LicenseType == 1 || (int)appLicense.LicenseType == 3)
		{
			text3 = SPResource.GetString(CultureInfo.CurrentUICulture, "OtherLicensesOptionAllUsersIndicator", new object[0]);
		}
		else if ((int)appLicense.LicenseType == 0 || (int)appLicense.LicenseType == 2)
		{
			text3 = string.Format(CultureInfo.CurrentUICulture, SPLocUtility.GetLocalizedCountValue(SPResource.GetString(CultureInfo.CurrentUICulture, "OtherLicensesOptionMultiUserIndicator", new object[0]), SPResource.GetString(CultureInfo.CurrentUICulture, "OtherLicensesOptionMultiUserIndicatorIntervals", new object[0]), appLicense.MaxUserCount), new object[1] { appLicense.MaxUserCount });
		}
		OfficeMarketplaceLicenseType omexLicenseType = appLicense.OmexLicenseType;
		switch ((int)omexLicenseType)
		{
		case 2:
			text = SPResource.GetString(CultureInfo.CurrentUICulture, "LicenseTypeTrialLowerCase", new object[0]);
			text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "OtherLicensesOptionAcquiredIndicator", new object[0]);
			break;
		case 1:
			text = SPResource.GetString(CultureInfo.CurrentUICulture, (appLicense.ExpirationDate == DateTime.MaxValue) ? "LicenseTypePaidLowerCase" : "LicenseTypeSubscriptionLowerCase", new object[0]);
			text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "OtherLicensesOptionPaidIndicator", new object[0]);
			break;
		case 0:
			text = SPResource.GetString(CultureInfo.CurrentUICulture, "LicenseTypeFreeLowerCase", new object[0]);
			text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "OtherLicensesOptionAcquiredIndicator", new object[0]);
			break;
		}
		return string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OtherLicensesOptionText", new object[0]), text3, text, text2, AppLicensingDataSource.ResolveUserFullNameCached(userFullNameResolutionCache, ((SPManageableAppLicense)appLicense).PurchaserSPIdentity));
	}
}
