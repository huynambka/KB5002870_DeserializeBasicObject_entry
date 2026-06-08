using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Excel.WebUI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SPAddDashboard : SPAddReportPage
{
	private const string HorizontalFilterZone = "H";

	private const string VerticalFilterZoneOneColumn = "V1";

	private const string VerticalFilterZoneTwoColumn = "V2";

	protected Button okButton;

	protected InputFormTextBox TextBoxTitle;

	protected DropDownList LocationLibraryDropDown;

	protected IndentingDropDownList LocationFolderDropDown;

	protected RadioButton CreateNavBarLinkYesRadioButton;

	protected RadioButton CreateNavBarLinkNoRadioButton;

	protected DropDownList NavBarLinkTargetsDropDown;

	protected ListBox FilterZoneDropDown;

	protected RadioButton createKPIListRadioButton;

	protected RadioButton selectKPIListLaterRadioButton;

	protected RadioButton dontCreateKPIListRadioButton;

	private SPDocumentLibrary currentDocLib;

	protected override SPDocumentLibrary CurrentDocLib
	{
		get
		{
			if (currentDocLib == null && LocationLibraryDropDown.SelectedIndex >= 0)
			{
				ref SPDocumentLibrary reference = ref currentDocLib;
				SPList obj = SPContext.Current.Web.Lists[new Guid(LocationLibraryDropDown.SelectedValue)];
				reference = (SPDocumentLibrary)(object)((obj is SPDocumentLibrary) ? obj : null);
			}
			return currentDocLib;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		LocationLibraryDropDown.SelectedIndexChanged += LocationLibraryDropDown_SelectedIndexChanged;
		base.OnLoad(e);
	}

	private void LocationLibraryDropDown_SelectedIndexChanged(object sender, EventArgs e)
	{
		LocationFolderDropDown.Items.Clear();
		SPList val = (SPList)(object)CurrentDocLib;
		AddFolderToDropDownRecursive(LocationFolderDropDown, val.RootFolder, 0);
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = SPContext.Current.Web;
		if (LocationLibraryDropDown.Items.Count == 0)
		{
			SPList val = null;
			foreach (SPList item in (SPBaseCollection)web.Lists)
			{
				SPList val2 = item;
				if (!(val2 is SPDocumentLibrary))
				{
					continue;
				}
				bool flag = false;
				foreach (SPContentType item2 in (SPBaseCollection)val2.ContentTypes)
				{
					SPContentType val3 = item2;
					SPContentTypeId id = val3.Id;
					if (((SPContentTypeId)(ref id)).IsChildOf(DashboardPage.DashboardContentTypeId))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					LocationLibraryDropDown.Items.Add(new ListItem(val2.Title, val2.ID.ToString()));
					if (val == null)
					{
						val = val2;
					}
				}
			}
			if (LocationLibraryDropDown.Items.Count == 1)
			{
				LocationLibraryDropDown.Enabled = false;
			}
			bool flag2 = false;
			SPDocumentLibrary listFromQueryString = GetListFromQueryString(throwIfNotFound: false);
			if (listFromQueryString != null)
			{
				val = (SPList)(object)listFromQueryString;
			}
			else if ((val = (SPList)(object)GetListFromCookie()) != null)
			{
				flag2 = true;
			}
			else
			{
				val = (SPList)(object)CurrentDocLib;
			}
			if (val == null)
			{
				LocationLibraryDropDown.Enabled = false;
				LocationFolderDropDown.Enabled = false;
				okButton.Enabled = false;
			}
			else
			{
				ListItem listItem = LocationLibraryDropDown.Items.FindByValue(val.ID.ToString());
				if (listItem != null)
				{
					listItem.Selected = true;
				}
				LocationFolderDropDown.Items.Clear();
				AddFolderToDropDownRecursive(LocationFolderDropDown, val.RootFolder, 0);
				string text = null;
				text = ((!flag2) ? SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "RootFolder") : GetFolderFromCookie());
				ListItem listItem2 = LocationFolderDropDown.Items.FindByValue(text);
				if (listItem2 != null)
				{
					listItem2.Selected = true;
				}
			}
		}
		bool flag3 = false;
		if (((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)262144))
		{
			try
			{
				if (NavBarLinkTargetsDropDown.Items.Count == 0)
				{
					foreach (SPNavigationNode item3 in (SPBaseCollection)web.Navigation.QuickLaunch)
					{
						SPNavigationNode val4 = item3;
						ListItem listItem3 = new ListItem(val4.Title, val4.Id.ToString(CultureInfo.InvariantCulture));
						if (string.Compare(val4.Title, StringResourceManager.GetString((LocStringId)2433), StringComparison.CurrentCultureIgnoreCase) == 0)
						{
							listItem3.Selected = true;
						}
						NavBarLinkTargetsDropDown.Items.Add(listItem3);
					}
				}
				flag3 = true;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(930116151u, ULSCat.msoulscat_SPS_BusinessData, ex, "Could not retrieve the contents of the QuickLaunch.");
				NavBarLinkTargetsDropDown.Items.Clear();
			}
		}
		if (!flag3)
		{
			CreateNavBarLinkNoRadioButton.Checked = true;
			CreateNavBarLinkNoRadioButton.Enabled = false;
			CreateNavBarLinkYesRadioButton.Enabled = false;
			NavBarLinkTargetsDropDown.Enabled = false;
		}
		if (NavBarLinkTargetsDropDown.Items.Count == 0)
		{
			CreateNavBarLinkNoRadioButton.Enabled = true;
			CreateNavBarLinkNoRadioButton.Checked = true;
			CreateNavBarLinkYesRadioButton.Enabled = false;
			CreateNavBarLinkYesRadioButton.Checked = false;
			NavBarLinkTargetsDropDown.Enabled = false;
		}
		else
		{
			CreateNavBarLinkNoRadioButton.Attributes.Add("onclick", "document.getElementById('" + NavBarLinkTargetsDropDown.ClientID + "').disabled=true");
			CreateNavBarLinkYesRadioButton.Attributes.Add("onclick", "document.getElementById('" + NavBarLinkTargetsDropDown.ClientID + "').disabled=false");
		}
		if (FilterZoneDropDown.Items.Count == 0)
		{
			FilterZoneDropDown.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2429), "H"));
			FilterZoneDropDown.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2430), "V1"));
			FilterZoneDropDown.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2431), "V2"));
			FilterZoneDropDown.SelectedIndex = 2;
		}
		if (!((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)2048))
		{
			createKPIListRadioButton.Checked = false;
			createKPIListRadioButton.Enabled = false;
			selectKPIListLaterRadioButton.Checked = true;
		}
		else
		{
			createKPIListRadioButton.Checked = true;
			createKPIListRadioButton.Enabled = true;
		}
	}

	private void AddFolderToDropDownRecursive(DropDownList dropDown, SPFolder folder, int step)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		checked
		{
			string text;
			if (step == 0)
			{
				text = StringResourceManager.GetString((LocStringId)2427);
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(50);
				for (int i = 0; i < step; i++)
				{
					stringBuilder.Append("  ");
				}
				stringBuilder.Append(folder.Name);
				text = stringBuilder.ToString();
			}
			dropDown.Items.Add(new ListItem(text, folder.ServerRelativeUrl));
			SortedDictionary<string, SPFolder> sortedDictionary = new SortedDictionary<string, SPFolder>(StringComparer.OrdinalIgnoreCase);
			foreach (SPFolder item in (SPBaseCollection)folder.SubFolders)
			{
				SPFolder val = item;
				if (string.Compare(val.Name, "Forms", StringComparison.CurrentCultureIgnoreCase) != 0)
				{
					sortedDictionary.Add(val.Name, val);
				}
			}
			foreach (SPFolder value in sortedDictionary.Values)
			{
				AddFolderToDropDownRecursive(dropDown, value, step + 1);
			}
			if (step == 0)
			{
				dropDown.Enabled = sortedDictionary.Count > 0;
			}
		}
	}

	protected override string CreateReportPage()
	{
		//IL_0161: Expected O, but got Unknown
		DashboardPage.DashboardLayout dashboardLayout = FilterZoneDropDown.SelectedValue switch
		{
			"H" => DashboardPage.DashboardLayout.ThreeColumnHorizontal, 
			"V1" => DashboardPage.DashboardLayout.OneColumnVertical, 
			_ => DashboardPage.DashboardLayout.TwoColumnVertical, 
		};
		DashboardPage.KpiListCreation kpiListCreation = DashboardPage.KpiListCreation.CreateNew;
		if (selectKPIListLaterRadioButton.Checked)
		{
			kpiListCreation = DashboardPage.KpiListCreation.SelectExistingLater;
		}
		else if (dontCreateKPIListRadioButton.Checked)
		{
			kpiListCreation = DashboardPage.KpiListCreation.DoNotCreate;
		}
		int? navNodeId = ((CreateNavBarLinkNoRadioButton.Checked || NavBarLinkTargetsDropDown.SelectedIndex == -1) ? ((int?)null) : new int?(int.Parse(NavBarLinkTargetsDropDown.SelectedValue, NumberStyles.Any, CultureInfo.InvariantCulture)));
		string newKpiListUrl = null;
		SPFile val;
		try
		{
			val = DashboardPage.CreateDashboard(dashboardLayout, ((TextBox)(object)TextBoxFileName).Text, LocationFolderDropDown.SelectedValue, navNodeId, ((TextBox)(object)TextBoxTitle).Text, ((TextBox)(object)TextBoxDescription).Text, (SPList)(object)CurrentDocLib, kpiListCreation, out newKpiListUrl);
		}
		catch (Exception ex)
		{
			SPException ex2 = (SPException)(object)((ex is SPException) ? ex : null);
			if (ex2 == null || ex2.ErrorCode != -2130575257)
			{
				ULS.SendExceptionTag(930116152u, ULSCat.msoulscat_SPS_BusinessData, ex, "Error updating dashboard: {0}.", ((TextBox)(object)TextBoxFileName).Text);
			}
			throw new ArgumentException(ex.Message);
		}
		SPWeb web = SPContext.Current.Web;
		try
		{
			CreateDefaultWebParts(web, val.Url, dashboardLayout, kpiListCreation, newKpiListUrl);
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			val.Delete();
			ULS.SendExceptionTag(930116153u, ULSCat.msoulscat_SPS_BusinessData, (Exception)(object)ex4, "Exception thrown trying to create new Dashboard.");
			throw new ArgumentException(((Exception)(object)ex4).Message);
		}
		catch (ArgumentException ex5)
		{
			val.Delete();
			ULS.SendExceptionTag(930116193u, ULSCat.msoulscat_SPS_BusinessData, ex5, "Exception thrown trying to create new Dashboard.");
			throw new ArgumentException(ex5.Message);
		}
		catch (Exception ex6)
		{
			val.Delete();
			ULS.SendExceptionTag(930116194u, ULSCat.msoulscat_SPS_BusinessData, ex6, "Exception thrown trying to create new Dashboard.");
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)5446));
		}
		SaveListAndFolderToCookies(((SPList)CurrentDocLib).ID.ToString(), LocationFolderDropDown.SelectedValue);
		return web.Url + "/" + val.Url;
	}

	private void CreateDefaultWebParts(SPWeb web, string fileUrl, DashboardPage.DashboardLayout dashBoardLayout, DashboardPage.KpiListCreation createOption, string newKpiListUrl)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected O, but got Unknown
		SPSite site = SPContext.Current.Site;
		SPLimitedWebPartManager limitedWebPartManager = web.GetLimitedWebPartManager(fileUrl, PersonalizationScope.Shared);
		ApplyFiltersWebPart applyFiltersWebPart = (ApplyFiltersWebPart)(object)AddWebPart("filteractions.dwp", site, limitedWebPartManager, "FilterZone");
		if (applyFiltersWebPart != null)
		{
			((Part)(object)applyFiltersWebPart).ChromeType = PartChromeType.None;
			applyFiltersWebPart.Align = ApplyFiltersButtonAlign.Center;
			limitedWebPartManager.SaveChanges((WebPart)(object)applyFiltersWebPart);
		}
		ContactFieldControl contactFieldControl = (ContactFieldControl)(object)AddWebPart("contactwp.dwp", site, limitedWebPartManager, "TopRightZone");
		if (contactFieldControl != null)
		{
			contactFieldControl.Contact = ((SPMember)SPControl.GetContextWeb(((Control)(object)this).Context).CurrentUser).ID;
			((Part)(object)contactFieldControl).ChromeType = PartChromeType.TitleOnly;
			limitedWebPartManager.SaveChanges((WebPart)(object)contactFieldControl);
		}
		ContentEditorWebPart val = (ContentEditorWebPart)AddWebPart("mscontenteditor.dwp", site, limitedWebPartManager, "TopLeftZone");
		if (val != null)
		{
			((Part)(object)val).Title = StringResourceManager.GetString((LocStringId)2435);
			((Part)(object)val).ChromeType = PartChromeType.None;
			limitedWebPartManager.SaveChanges((WebPart)(object)val);
		}
		if (createOption != DashboardPage.KpiListCreation.DoNotCreate)
		{
			string kpiZone = DashboardPage.GetKpiZone(dashBoardLayout);
			KPIListWebPart kPIListWebPart = (KPIListWebPart)(object)AddWebPart("KpiListWebPart.dwp", site, limitedWebPartManager, kpiZone);
			if (kPIListWebPart != null)
			{
				((Part)(object)kPIListWebPart).ChromeType = PartChromeType.TitleOnly;
				kPIListWebPart.AlwaysShowFullToolbar = true;
				if (createOption == DashboardPage.KpiListCreation.CreateNew && !string.IsNullOrEmpty(newKpiListUrl))
				{
					kPIListWebPart.ListURL = newKpiListUrl;
					int length = newKpiListUrl.LastIndexOf('/');
					((WebPart)(object)kPIListWebPart).TitleUrl = newKpiListUrl.Substring(0, length);
				}
				limitedWebPartManager.SaveChanges((WebPart)(object)kPIListWebPart);
			}
		}
		string relatedLinksZone = DashboardPage.GetRelatedLinksZone(dashBoardLayout);
		if (!string.IsNullOrEmpty(relatedLinksZone))
		{
			WebPart webPart = AddWebPart("summarylink.webpart", site, limitedWebPartManager, relatedLinksZone);
			if (webPart != null)
			{
				webPart.Title = StringResourceManager.GetString((LocStringId)2447);
				limitedWebPartManager.SaveChanges(webPart);
			}
		}
		relatedLinksZone = DashboardPage.GetEwr1Zone(dashBoardLayout);
		if (!string.IsNullOrEmpty(relatedLinksZone))
		{
			ExcelWebRenderer val2 = (ExcelWebRenderer)AddWebPart("Microsoft.Office.Excel.WebUI.dwp", site, limitedWebPartManager, relatedLinksZone);
			if (val2 != null)
			{
				((Part)(object)val2).ChromeType = PartChromeType.TitleOnly;
				limitedWebPartManager.SaveChanges((WebPart)(object)val2);
			}
		}
		relatedLinksZone = DashboardPage.GetEwr2Zone(dashBoardLayout);
		if (!string.IsNullOrEmpty(relatedLinksZone))
		{
			ExcelWebRenderer val3 = (ExcelWebRenderer)AddWebPart("Microsoft.Office.Excel.WebUI.dwp", site, limitedWebPartManager, relatedLinksZone);
			if (val3 != null)
			{
				((Part)(object)val3).ChromeType = PartChromeType.TitleOnly;
				limitedWebPartManager.SaveChanges((WebPart)(object)val3);
			}
		}
	}
}
