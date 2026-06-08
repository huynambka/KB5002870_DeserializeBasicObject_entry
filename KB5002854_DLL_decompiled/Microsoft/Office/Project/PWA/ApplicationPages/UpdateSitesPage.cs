using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class UpdateSitesPage : PJWebPage
{
	protected Button UpdateButtonTop;

	protected Button UpdateButtonBottom;

	protected Button CancelButtonTop;

	protected Button CancelButtonBottom;

	protected PWADropdown PreviousSiteWebAppDropDown;

	protected TextBox PreviousSiteUrl;

	protected HtmlGenericControl PreviousSitePathDiv;

	protected PWADropdown NewSiteWebAppDropDown;

	protected TextBox NewSiteUrl;

	protected CheckBox UpdateContentTypes;

	protected CheckBox SynchronizeSitePerms;

	protected InputFormSection ProjectSitePermissionsSection;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.UpdateSites;
		}
	}

	public override bool CheckPagePermission()
	{
		try
		{
			return base.PjContext.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageWindowsSharePointServices);
		}
		catch (SoapException)
		{
			return false;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!base.PjContext.IsCentralAdmin)
		{
			throw new SPException("GENERAL_ERROR_GENERIC_ACCESS_DENIED_PAGE");
		}
		InitButtons();
		InitDropDowns();
		SetControlWidths();
		AddClientIDReferences();
		if (base.PjContext.Security.PermissionMode == Security.PermissionMode.SharePoint)
		{
			((Control)(object)ProjectSitePermissionsSection).Visible = false;
		}
		LogUserEngagement("UpdateSites");
	}

	private void InitButtons()
	{
		UpdateButtonTop.Click += UpdateButton_Click;
		UpdateButtonBottom.Click += UpdateButton_Click;
		CancelButtonBottom.Click += CancelButton_Click;
		CancelButtonTop.Click += CancelButton_Click;
	}

	private void InitDropDowns()
	{
		PopulatePreviousServerDropdown(base.PjContext.InProc.WssInterop.ElevatedReadProjectSiteBaseUrls());
		NewSiteWebAppDropDown.DataSource = base.PjContext.InProc.WssInterop.ElevatedReadWssServerInfo().WssServers;
		NewSiteWebAppDropDown.DataTextField = "WSS_SERVER_URL";
		NewSiteWebAppDropDown.DataValueField = "WSTS_SERVER_UID";
		NewSiteWebAppDropDown.DataBind();
	}

	private void PopulatePreviousServerDropdown(WssServersDataSet previousServers)
	{
		int previousSitePathDivText = 0;
		if (PreviousSiteWebAppDropDown.Items.Count > 0)
		{
			previousSitePathDivText = PreviousSiteWebAppDropDown.SelectedIndex;
			PreviousSiteWebAppDropDown.Items.Clear();
		}
		if (previousServers.WssServers.Count > 0)
		{
			Guid[] webApplicationsNotInFarm = GetWebApplicationsNotInFarm(previousServers);
			Dictionary<Guid, HashSet<string>> dictionary = GenerateSubwebHashSet(webApplicationsNotInFarm);
			char separatorChar = PJContext.Current.InProc.Admin.ElevatedReadServerListSeparator();
			foreach (WssServersDataSet.WssServersRow wssServer in previousServers.WssServers)
			{
				PWADropdownItem pWADropdownItem = new PWADropdownItem();
				pWADropdownItem.Value = wssServer.WSTS_SERVER_UID.ToString();
				pWADropdownItem.Text = ((!wssServer.IsWSS_SERVER_URLNull()) ? wssServer.WSS_SERVER_URL.ToString() : wssServer.WSTS_SERVER_UID.ToString());
				if (dictionary.ContainsKey(wssServer.WSTS_SERVER_UID))
				{
					pWADropdownItem.Attributes.Add("SUBWEB_LIST", GetSubwebListString(dictionary[wssServer.WSTS_SERVER_UID], separatorChar));
				}
				PreviousSiteWebAppDropDown.Items.Add(pWADropdownItem);
			}
		}
		else
		{
			PWADropdownItem pWADropdownItem2 = new PWADropdownItem();
			pWADropdownItem2.Text = string.Empty;
			pWADropdownItem2.Value = Guid.Empty.ToString();
			PreviousSiteWebAppDropDown.Items.Add(pWADropdownItem2);
		}
		SetPreviousSitePathDivText(previousSitePathDivText);
	}

	private static Guid[] GetWebApplicationsNotInFarm(WssServersDataSet previousServers)
	{
		ArrayList arrayList = new ArrayList();
		foreach (WssServersDataSet.WssServersRow wssServer in previousServers.WssServers)
		{
			if (wssServer.IsWSS_SERVER_URLNull())
			{
				arrayList.Add(wssServer.WSTS_SERVER_UID);
			}
		}
		return (Guid[])arrayList.ToArray(typeof(Guid));
	}

	private static Dictionary<Guid, HashSet<string>> GenerateSubwebHashSet(Guid[] unknownServers)
	{
		DataSet dataSet = PJContext.Current.InProc.PWA.ElevatedAdminReadSubwebNames(unknownServers);
		Dictionary<Guid, HashSet<string>> dictionary = new Dictionary<Guid, HashSet<string>>();
		DataColumn column = dataSet.Tables[0].Columns["WSTS_SERVER_UID"];
		DataColumn column2 = dataSet.Tables[0].Columns["WPROJ_STS_SUBWEB_NAME"];
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			Guid key = (Guid)row[column];
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, new HashSet<string>());
			}
			string text = row[column2].ToString();
			int num = text.LastIndexOf("/");
			string item = ((num >= 0) ? text.Substring(0, num) : string.Empty);
			if (!dictionary[key].Contains(item))
			{
				dictionary[key].Add(item);
			}
		}
		return dictionary;
	}

	private static string GetSubwebListString(HashSet<string> subwebSites, char separatorChar)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string subwebSite in subwebSites)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.AppendFormat("{0} ", separatorChar);
			}
			stringBuilder.Append(subwebSite);
		}
		return string.Format(PJUtility.GetLocalizedString("ADMIN_UPDATESITES_PREVIOUS_SITE_URLS_INCLUDE_TEXT"), stringBuilder.ToString());
	}

	private void SetPreviousSitePathDivText(int previousSelectedIndex)
	{
		if (previousSelectedIndex < 0 || previousSelectedIndex >= PreviousSiteWebAppDropDown.Items.Count)
		{
			previousSelectedIndex = 0;
		}
		PreviousSiteWebAppDropDown.SelectedIndex = previousSelectedIndex;
		if (!string.IsNullOrEmpty(PreviousSiteWebAppDropDown.Items[previousSelectedIndex].Attributes["SUBWEB_LIST"]))
		{
			PreviousSitePathDiv.InnerText = PreviousSiteWebAppDropDown.Items[previousSelectedIndex].Attributes["SUBWEB_LIST"];
		}
	}

	private void SetControlWidths()
	{
		Unit width = new Unit(100.0, UnitType.Percentage);
		PreviousSiteWebAppDropDown.Width = width;
		PreviousSiteUrl.Width = width;
		NewSiteWebAppDropDown.Width = width;
		NewSiteUrl.Width = width;
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(PreviousSiteWebAppDropDown);
		AddClientIDReference(PreviousSitePathDiv);
	}

	protected void UpdateButton_Click(object sender, EventArgs e)
	{
		try
		{
			if (!string.IsNullOrEmpty(PreviousSiteWebAppDropDown.SelectedItem.Value) && PreviousSiteWebAppDropDown.SelectedItem.Value != Guid.Empty.ToString())
			{
				base.PjContext.InProc.WssInterop.UpdateProjectSitePaths(new Guid(PreviousSiteWebAppDropDown.SelectedItem.Value), PreviousSiteUrl.Text, new Guid(NewSiteWebAppDropDown.SelectedItem.Value), NewSiteUrl.Text, UpdateContentTypes.Checked, SynchronizeSitePerms.Checked);
			}
			base.PjContext.RedirectPWAPage("Admin/Admin.aspx?" + base.PjContext.SiteIdParameter);
		}
		catch (SoapException e2)
		{
			PSClientError pSClientError = new PSClientError(e2);
			PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
			OverrideWssWebDoesNotExistErrorMessage(allErrors);
			AddPageError(pSClientError);
		}
	}

	private void OverrideWssWebDoesNotExistErrorMessage(PSErrorInfo[] errors)
	{
		foreach (PSErrorInfo pSErrorInfo in errors)
		{
			if (pSErrorInfo.ErrId != PSErrorID.WSSWebDoesNotExist)
			{
				continue;
			}
			bool flag = false;
			string[] array = pSErrorInfo.ErrorAttributeNames();
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] == "wssFullUrl")
				{
					AddPageError(PJUtility.GetLocalizedString("ADMIN_UPDATESITES_SITE_DOES_NOT_EXIST_ERROR_TXT").Replace("{0}", HttpUtility.HtmlEncode(pSErrorInfo.ErrorAttributes[j])));
					OverrideError(PSErrorID.WSSWebDoesNotExist, null);
					flag = true;
				}
			}
			if (!flag)
			{
				OverrideError(PSErrorID.WSSWebDoesNotExist, PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_WEB_HIERARCHY_DOES_NOT_EXIST"));
			}
		}
	}

	private void CancelButton_Click(object sender, EventArgs e)
	{
		base.PjContext.RedirectPWAPage("Admin/Admin.aspx?" + base.PjContext.SiteIdParameter);
	}
}
