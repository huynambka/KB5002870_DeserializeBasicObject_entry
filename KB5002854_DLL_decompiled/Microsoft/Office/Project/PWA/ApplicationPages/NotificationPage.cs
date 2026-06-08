using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class NotificationPage : PJWebPage
{
	protected SortedList listTimeChoices;

	protected SortedList listTimeChoicesSingular;

	protected SortedList listFreqValues;

	protected SortedList listLanguages;

	protected ListBox idLanguageChoice;

	protected Label idLblEmailAddress;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.SelfNotification;
		}
	}

	public override bool CheckPagePermission()
	{
		if (base.PjContext.IsDelegate)
		{
			return false;
		}
		return base.CheckPagePermission();
	}

	protected static void InitCombo(SortedList listValues, ListControl idListCtrl)
	{
		if (idListCtrl == null)
		{
			throw new ArgumentNullException("idListCtrl");
		}
		idListCtrl.DataSource = listValues;
		idListCtrl.DataTextField = "Value";
		idListCtrl.DataValueField = "Key";
		idListCtrl.DataBind();
	}

	protected void InitComboLists()
	{
		listTimeChoices = new SortedList();
		listTimeChoices.Add(1, GetLocalizedString("NOTIF_FREQ_PERIOD1"));
		listTimeChoices.Add(2, GetLocalizedString("NOTIF_FREQ_PERIOD2"));
		listTimeChoices.Add(3, GetLocalizedString("NOTIF_FREQ_PERIOD3"));
		listTimeChoicesSingular = new SortedList();
		listTimeChoicesSingular.Add(1, GetLocalizedString("NOTIF_FREQ_PERIOD1_SINGULAR"));
		listTimeChoicesSingular.Add(2, GetLocalizedString("NOTIF_FREQ_PERIOD2_SINGULAR"));
		listTimeChoicesSingular.Add(3, GetLocalizedString("NOTIF_FREQ_PERIOD3_SINGULAR"));
		listFreqValues = new SortedList();
		listFreqValues.Add(1, GetLocalizedString("NOTIF_FREQ_VALUE1"));
		listFreqValues.Add(2, GetLocalizedString("NOTIF_FREQ_VALUE2"));
		listFreqValues.Add(3, GetLocalizedString("NOTIF_FREQ_VALUE3"));
		listFreqValues.Add(4, GetLocalizedString("NOTIF_FREQ_VALUE4"));
	}

	protected void InitEmailAddressLabel()
	{
		ResourceDataSet resourceDataSet = base.PjContext.PSI.PWAWebService.ResourceReadCurrentUserSummary();
		if (resourceDataSet.Resources.Rows.Count > 0 && !resourceDataSet.Resources[0].IsWRES_EMAILNull())
		{
			idLblEmailAddress.Text = HttpUtility.HtmlEncode(resourceDataSet.Resources[0].WRES_EMAIL);
		}
	}

	protected void InitLanguageList()
	{
		HashSet<int> hashSet = base.PjContext.PSI.AdminWebService.ListInstalledLanguages().ToSet((int x) => LanguageUtility.GetDisplayLcid(x));
		listLanguages = new SortedList();
		foreach (int item in hashSet)
		{
			string text = item.ToString(CultureInfo.InvariantCulture);
			string languageNameToken = LanguageUtility.GetLanguageNameToken(item);
			string value = (string.IsNullOrEmpty(languageNameToken) ? text : PSResourceManager.Administration.GetString(languageNameToken));
			listLanguages.Add(text, value);
		}
		InitCombo(listLanguages, idLanguageChoice);
	}

	protected static void LoadOneAlertData(AlertSubscriptionInfoDataSet.AlertSubscriptionInfoRow drAlert, HtmlInputCheckBox chkControl)
	{
		if (drAlert == null)
		{
			throw new ArgumentNullException("drAlert");
		}
		if (chkControl == null)
		{
			throw new ArgumentNullException("chkControl");
		}
		chkControl.Checked = drAlert.IsSubscribed;
	}

	protected void CancelBtn_OnClick(object sender, EventArgs e)
	{
		base.PjContext.RedirectPWAPage("Admin/Admin.aspx");
	}

	protected void GetResourceEmailLanguage()
	{
		int lcid = base.PjContext.PSI.PWAWebService.AdminGetResourceEmailLanguage();
		lcid = LanguageUtility.GetDisplayLcid(lcid);
		idLanguageChoice.SelectedValue = lcid.ToString(CultureInfo.InvariantCulture);
	}

	protected void SaveEmailLanguage()
	{
		string empty = string.Empty;
		if (((Page)(object)this).Request[idLanguageChoice.UniqueID] != null)
		{
			empty = ((Page)(object)this).Request[idLanguageChoice.UniqueID].ToString(CultureInfo.InvariantCulture);
			int displayLcid = Convert.ToInt32(empty, CultureInfo.InvariantCulture);
			displayLcid = LanguageUtility.GetInternalLcid(displayLcid, base.PjContext);
			base.PjContext.PSI.PWAWebService.AdminSetResourceEmailLanguage(displayLcid);
		}
	}
}
