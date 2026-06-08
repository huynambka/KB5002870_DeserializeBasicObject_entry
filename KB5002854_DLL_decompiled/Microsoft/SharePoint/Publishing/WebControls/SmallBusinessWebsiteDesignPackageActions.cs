using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SmallBusinessWebsiteDesignPackageActions : SmallBusinessWebsiteControlBase, IFormDelegateControlSource
{
	private struct PackageData
	{
		public Guid PackageGuid;

		public string PackageName;

		public string PackageVersion;
	}

	protected DVDropDownList ddlPackageVersions;

	protected LinkButton lnkUninstall;

	protected CssRegistration controls15CssRegistration;

	protected CssRegistration sbwCssRegistration;

	private DesignPackageInfo currentlyAppliedPackage;

	private HiddenField hiddenSelectedPackageName;

	private bool isCustomPackage;

	private static readonly Guid PackageGuidFieldId = FieldId.SBWPackageGuid;

	private static readonly Guid PackageNameFieldId = FieldId.SBWPackageName;

	private static readonly Guid PackageVersionFieldId = FieldId.SBWPackageVersion;

	private static readonly string PackageGroupUiSeparator = Resources.GetString("DesignGalleryPackageSelectorSeparator");

	private static readonly string UninstallLinkTitle = Resources.GetString("DesignPackageUninstallLinkLabel");

	private static readonly string AllDropdownItemStr = Resources.GetString("DesignGalleryPackageSelectorAll");

	private static readonly string SharepointLooksDropdownItemStr = Resources.GetString("DesignGallerySharepointOOBPackageDisplayName");

	private static readonly string SharepointLooksVersionStr = Resources.GetString("DesignGallerySharepointOOBPackageVersionDisplayName");

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		EnsureChildControls();
		base.OnInit(e);
		InitData();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		base.CreateChildControls();
		CssRegistration val = new CssRegistration();
		val.Name = "controls15.css";
		((Control)(object)val).EnableTheming = false;
		controls15CssRegistration = val;
		Controls.Add((Control)(object)controls15CssRegistration);
		CssRegistration val2 = new CssRegistration();
		val2.Name = "sbw.css";
		((Control)(object)val2).EnableTheming = false;
		sbwCssRegistration = val2;
		Controls.Add((Control)(object)sbwCssRegistration);
		InitPackageDropdown();
		InitUninstallLink();
		InitHiddenControls();
		Controls.Add((Control)(object)ddlPackageVersions);
		Controls.Add(lnkUninstall);
		Controls.Add(hiddenSelectedPackageName);
	}

	private void InitHiddenControls()
	{
		hiddenSelectedPackageName = new HiddenField();
	}

	private void InitPackageDropdown()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		DVDropDownList val = new DVDropDownList();
		((ListControl)(object)val).AppendDataBoundItems = true;
		((ListControl)(object)val).AutoPostBack = true;
		ddlPackageVersions = val;
		((ListControl)(object)ddlPackageVersions).Items.AddRange(new ListItem[2]
		{
			new ListItem(AllDropdownItemStr, string.Empty),
			new ListItem(SharepointLooksDropdownItemStr, Guid.Empty.ToString())
		});
	}

	private static LinkButton CreateLinkButton(string id, string text, EventHandler click)
	{
		LinkButton linkButton = new LinkButton();
		linkButton.ID = id;
		linkButton.CssClass = "ms-accentText2";
		linkButton.Visible = false;
		LinkButton linkButton2 = linkButton;
		linkButton2.Controls.Add(new LiteralControl(text));
		linkButton2.Click += click;
		return linkButton2;
	}

	private void InitUninstallLink()
	{
		lnkUninstall = CreateLinkButton("lnkUninstall", UninstallLinkTitle, lnkUninstall_Click);
		lnkUninstall.Visible = false;
	}

	private void RegisterScripts()
	{
		string text = "var packageVersionsDropdownId = '" + ((Control)(object)ddlPackageVersions).ClientID + "';";
		SPPageContentManager.RegisterStartupScript((Control)this, typeof(SmallBusinessWebsiteDesignPackageActions), "getclientsideids", text);
		if (((Control)(object)ddlPackageVersions).Visible)
		{
			ScriptLink.Register(Page, "select.js", false);
			string text2 = "new SP.UI.Select(document.getElementById(\"" + ((Control)(object)ddlPackageVersions).ClientID + "\"));";
			SPPageContentManager.RegisterStartupScript((Control)this, typeof(SmallBusinessWebsiteDesignPackageActions), "select", text2);
			string value = "var hdnPackageName = document.getElementById(\"" + hiddenSelectedPackageName.ClientID + "\"); var ddl = document.getElementById(packageVersionsDropdownId);" + "hdnPackageName.value = ddl.options[ddl.selectedIndex].text;" + "RefreshPageTo(event, '?PageFirstRow=1');return false;";
			((WebControl)(object)ddlPackageVersions).Attributes["onchange"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!Page.IsPostBack)
		{
			GetDesignGalleryList(web, out var designGalleryList, out var packageGuid, out var packageVersion, out var packageName);
			BindPackageVersionsDropdown(designGalleryList, packageGuid, packageVersion, packageName);
			((ListControl)(object)ddlPackageVersions).SelectedValue = Guid.Empty.ToString();
			((Control)(object)ddlPackageVersions).Visible = ((ListControl)(object)ddlPackageVersions).Items.Count > 2;
		}
		else
		{
			DesignPackageInfo selectedPackageInfo = GetSelectedPackageInfo();
			if (selectedPackageInfo != null && selectedPackageInfo.IsPackageAppliedInSmallBusinessWebsite(SPContext.Current.Site) && IsCurrentlyAppliedPackage(selectedPackageInfo, currentlyAppliedPackage))
			{
				lnkUninstall.OnClientClick = string.Format(CultureInfo.InvariantCulture, "window.alert('{0}'); return false;", new object[1] { Resources.GetString("DesignPackageUninstallCurrentlyAppliedPackageMessage") });
			}
			else
			{
				lnkUninstall.OnClientClick = string.Format(CultureInfo.InvariantCulture, "return window.confirm('{0}');", new object[1] { Resources.GetString("DesignPackageUninstallConfirmationMessage") });
			}
		}
		ToggleUninstallLinkVisibility(isCustomPackage);
		RegisterScripts();
	}

	private void BindPackageVersionsDropdown(SPList designGalleryList, SPField packageGuid, SPField packageName, SPField packageVersion)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "<OrderBy>\r\n                    <FieldRef Name='{0}' Ascending='True'/>\r\n                    <FieldRef Name='{1}' Ascending='True'/>\r\n                </Order By>", new object[2] { packageName.InternalName, packageVersion.InternalName });
		val.ViewFields = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name='{0}' /><FieldRef Name='{1}' /><FieldRef Name='{2}' />", new object[3] { packageGuid.InternalName, packageName.InternalName, packageVersion.InternalName });
		val.ViewFieldsOnly = true;
		SPListItemCollection items = designGalleryList.GetItems(val);
		IEnumerable<PackageData> source = from SPListItem listItem in (IEnumerable)items
			where listItem[PackageGuidFieldId] != null && listItem[PackageNameFieldId] != null && listItem[PackageVersionFieldId] != null
			select new PackageData
			{
				PackageGuid = new Guid(listItem[PackageGuidFieldId].ToString()),
				PackageName = listItem[PackageNameFieldId].ToString(),
				PackageVersion = listItem[PackageVersionFieldId].ToString()
			};
		IEnumerable<PackageData> source2 = from x in source
			group x by x.PackageGuid.ToString() + x.PackageVersion into x
			select x.First();
		foreach (PackageData item in source2.ToList())
		{
			((ListControl)(object)ddlPackageVersions).Items.Add(new ListItem(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { item.PackageName, PackageGroupUiSeparator, item.PackageVersion }), string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { item.PackageGuid, PackageGroupUiSeparator, item.PackageVersion })));
		}
	}

	protected void lnkUninstall_Click(object sender, EventArgs e)
	{
		DesignPackageInfo selectedPackageInfo = GetSelectedPackageInfo();
		if (!IsAllSelected(selectedPackageInfo) && !IsOOBSharepointPackageSelected(selectedPackageInfo))
		{
			ULS.SendTraceTag(1388821u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Uninstalling design package {0}", selectedPackageInfo.ToString());
			DesignPackage.UnInstall(SPContext.Current.Site, selectedPackageInfo);
			SPUtility.Redirect(CommonUtilities.CurrentUri.ToString(), (SPRedirectFlags)0, Context);
		}
	}

	protected void InitData()
	{
		currentlyAppliedPackage = DesignPackageUtilities.GetCurrentlyAppliedPackage(web.Site);
		GetDesignGalleryList(web, out var designGalleryList, out var packageGuid, out var packageVersion, out var packageName);
		string queryString;
		if (!Page.IsPostBack)
		{
			queryString = BuildQueryForEnterpriseThemes(packageGuid, packageVersion, packageName);
		}
		else
		{
			DesignPackageInfo selectedPackageInfo = GetSelectedPackageInfo();
			bool flag = IsAllSelected(selectedPackageInfo);
			bool flag2 = !flag && IsOOBSharepointPackageSelected(selectedPackageInfo);
			isCustomPackage = !flag2 && !flag;
			queryString = BuildQueryFromPackageSelection(selectedPackageVersion: (!isCustomPackage) ? SharepointLooksVersionStr : ("v" + selectedPackageInfo.MajorVersion + "." + selectedPackageInfo.MinorVersion), selectedPackageInfo: selectedPackageInfo, isAllSelected: flag, isOOBSharepointPackageSelected: flag2, packageName: packageName, packageVersion: packageVersion, packageGuid: packageGuid);
		}
		try
		{
			ExecuteQueryOnDesignGallery(designGalleryList, queryString);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2392480u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Change the look: ExecuteQueryOnDesignGallery() threw exception while updating the thumbnail view query string. Exception message: '{0}'", ex.Message);
		}
	}

	private void ToggleUninstallLinkVisibility(bool iscustomPackage)
	{
		lnkUninstall.Visible = iscustomPackage;
	}

	private static string BuildQueryFromPackageSelection(DesignPackageInfo selectedPackageInfo, bool isAllSelected, bool isOOBSharepointPackageSelected, SPField packageName, SPField packageVersion, SPField packageGuid, string selectedPackageVersion)
	{
		if (isAllSelected)
		{
			return string.Format(CultureInfo.InvariantCulture, "         \r\n                    <OrderBy>\r\n                        <FieldRef Name='DisplayOrder' Ascending='True'/>\r\n                        <FieldRef Name='{0}' Ascending='True'/>\r\n                        <FieldRef Name='{1}' Ascending='True'/>\r\n                        <FieldRef Name='{2}' Ascending='True'/>\r\n                    </OrderBy>", new object[3] { packageName.InternalName, packageVersion.InternalName, packageGuid.InternalName });
		}
		if (isOOBSharepointPackageSelected)
		{
			return BuildQueryForEnterpriseThemes(packageGuid, packageVersion, packageName);
		}
		return string.Format(CultureInfo.InvariantCulture, "\r\n                    <Where>\r\n                        <Or>                           \r\n                            <And>\r\n                                <Eq>\r\n                                    <FieldRef Name='{0}' /><Value Type='Guid'>{2}</Value>\r\n                                </Eq>\r\n                                <Eq>    \r\n                                    <FieldRef Name='{1}' /><Value Type='Text'>{3}</Value>\r\n                                </Eq>\r\n                            </And>\r\n                            <Eq>\r\n                                <FieldRef Name='DisplayOrder' /><Value Type='Number'>0</Value>\r\n                            </Eq>\r\n                        </Or>\r\n                    </Where>\r\n                    <OrderBy>\r\n                        <FieldRef Name='DisplayOrder' Ascending='True'/>\r\n                        <FieldRef Name='{4}' Ascending='True'/>                      \r\n                    </OrderBy>", packageGuid.InternalName, packageVersion.InternalName, selectedPackageInfo.PackageGuid.ToString("D").ToUpper(CultureInfo.InvariantCulture), selectedPackageVersion, packageName.InternalName);
	}

	private static string BuildQueryForEnterpriseThemes(SPField packageGuid, SPField packageVersion, SPField packageName)
	{
		return string.Format(CultureInfo.InvariantCulture, " \r\n                     <Where>\r\n                        <Or>                       \r\n                            <Eq>\r\n                                <FieldRef Name='DisplayOrder' /><Value Type='Number'>0</Value>\r\n                            </Eq>\r\n                            <And>\r\n                                <And>\r\n                                    <IsNull>\r\n                                        <FieldRef Name='{0}' />\r\n                                    </IsNull>\r\n                                    <IsNull>    \r\n                                        <FieldRef Name='{1}' />\r\n                                    </IsNull>\r\n                                </And>  \r\n                                <IsNull>    \r\n                                    <FieldRef Name='{2}' />\r\n                                </IsNull>\r\n                            </And>\r\n                        </Or>\r\n                    </Where>\r\n                    <OrderBy>\r\n                        <FieldRef Name='DisplayOrder' Ascending='True'/>\r\n                    </OrderBy>", new object[3] { packageGuid.InternalName, packageVersion.InternalName, packageName.InternalName });
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((Control)(object)controls15CssRegistration).RenderControl(writer);
		((Control)(object)sbwCssRegistration).RenderControl(writer);
		writer.Write("<div>");
		if (((Control)(object)ddlPackageVersions).Visible)
		{
			writer.Write("<div class=\"ms-select\">");
			hiddenSelectedPackageName.RenderControl(writer);
			((Control)(object)ddlPackageVersions).RenderControl(writer);
			writer.Write("</div>");
		}
		writer.Write("<div class=\"sbw-themes-actions\">");
		if (lnkUninstall.Visible)
		{
			writer.Write("<h2 class=\"sbw-themes-remove\">");
			lnkUninstall.RenderControl(writer);
			writer.Write("</h2>");
		}
		writer.Write("</div></div>");
	}

	private DesignPackageInfo GetSelectedPackageInfo()
	{
		string text = Page.Request.Form[((Control)(object)ddlPackageVersions).UniqueID];
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (Guid.TryParse(text, out var result) && result == Guid.Empty)
		{
			return new DesignPackageInfo();
		}
		int length = text.IndexOf(PackageGroupUiSeparator, StringComparison.OrdinalIgnoreCase);
		string input = text.Substring(0, length);
		if (!Guid.TryParse(input, out result))
		{
			return null;
		}
		string text2 = Page.Request.Form[hiddenSelectedPackageName.UniqueID];
		int num = text2.IndexOf(PackageGroupUiSeparator, StringComparison.OrdinalIgnoreCase);
		string name = text2.Substring(0, num);
		string text3 = text2.Substring(checked(num + PackageGroupUiSeparator.Length));
		Version version = Version.Parse(text3.Replace("v", string.Empty));
		return new DesignPackageInfo(name, result, version.Major, version.Minor);
	}

	private static bool IsAllSelected(DesignPackageInfo selectedPackageInfo)
	{
		return selectedPackageInfo == null;
	}

	private static bool IsOOBSharepointPackageSelected(DesignPackageInfo selectedPackageInfo)
	{
		return selectedPackageInfo.PackageGuid.Equals(Guid.Empty);
	}

	private static bool IsCurrentlyAppliedPackage(DesignPackageInfo selectedPackage, DesignPackageInfo currentlyAppliedPackage)
	{
		return selectedPackage.Equals(currentlyAppliedPackage);
	}

	private void ExecuteQueryOnDesignGallery(SPList designGalleryList, string queryString)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		SPView thumbnailView = null;
		foreach (SPView item in (SPBaseCollection)designGalleryList.Views)
		{
			SPView val = item;
			if (val.BaseViewID == "2")
			{
				thumbnailView = val;
				break;
			}
		}
		if (thumbnailView != null)
		{
			SPQuery val2 = new SPQuery();
			val2.Query = queryString;
			thumbnailView.Query = val2.Query.ToString();
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(web, delegate
			{
				ULS.SendTraceTag(2152602u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Update view query on Composed Looks list (_catalogs/design). New query = '{0}'", queryString);
				thumbnailView.Update();
			});
			ULS.SendTraceTag(2392481u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DesignGalleryWebPart View was updated. New query = '{0}'", queryString);
		}
	}

	private static void GetDesignGalleryList(SPWeb currentWeb, out SPList designGalleryList, out SPField packageGuid, out SPField packageVersion, out SPField packageName)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		designGalleryList = currentWeb.GetCatalog((SPListTemplateType)124);
		if (designGalleryList == null)
		{
			ULS.SendTraceTag(1388822u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Could not find Composed Looks list (_catalogs/design)");
			throw new SPException(Resources.GetString("CouldNotFindComposedLooksList"));
		}
		packageGuid = designGalleryList.Fields[PackageGuidFieldId];
		packageVersion = designGalleryList.Fields[PackageVersionFieldId];
		packageName = designGalleryList.Fields[PackageNameFieldId];
	}

	public void OnFormInit(object objOfInterest)
	{
		ULS.SendTraceTag(2126273u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SmallBusinessWebsiteDesignPackageActions: OnFormInit invoked.");
		if (!(objOfInterest is Tuple<SPWeb, StateBag> { Item1: var item } tuple))
		{
			ULS.SendTraceTag(2126274u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "objOfInterest was either null or an invalid type in SmallBusinessWebsiteDesignPackageActions.OnFormInit");
		}
		else if (item != null)
		{
			StateBag item2 = tuple.Item2;
			if (item2 == null)
			{
				ULS.SendTraceTag(2126275u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "ViewState was null in SmallBusinessWebsiteDesignPackageActions.OnFormInit");
				return;
			}
			item2["__OverrideThemesLocation"] = true;
			item2["__NewThemesLocation"] = "Installed Designs";
			ULS.SendTraceTag(2126276u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ViewState was updated in SmallBusinessWebsiteDesignPackageActions.OnFormInit");
		}
	}

	public void OnFormSave(object objOfInterest)
	{
	}
}
