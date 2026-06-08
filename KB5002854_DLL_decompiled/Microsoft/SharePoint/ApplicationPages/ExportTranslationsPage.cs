using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ExportTranslationsPage : WebAdminPageBase
{
	protected Label LabelPrimaryLanguage;

	protected RadioButtonList SelectLanguagesList;

	protected HtmlInputRadioButton RadExportAll;

	protected HtmlInputRadioButton RadExportUntranslated;

	protected Button exportOkButton;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1073741824;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		base.OnLoad(e);
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPLanguageCollection installedLanguages = SPContext.Current.RegionalSettings.InstalledLanguages;
		if (contextWeb.IsMultilingual && ((SPBaseCollection)installedLanguages).Count > 1)
		{
			foreach (SPLanguage item in (SPBaseCollection)installedLanguages)
			{
				SPLanguage val = item;
				if (val.LCID == ((UnsecuredLayoutsPageBase)this).Web.Language)
				{
					ListItem listItem = new ListItem();
					listItem.Value = val.LCID.ToString(CultureInfo.InvariantCulture);
					string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("exporttranslations_primarylanguage", new object[0]);
					listItem.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, resourceString, new object[1] { val.DisplayName }));
					listItem.Selected = true;
					SelectLanguagesList.Items.Add(listItem);
					break;
				}
			}
			foreach (SPLanguage item2 in (SPBaseCollection)installedLanguages)
			{
				SPLanguage val2 = item2;
				if (contextWeb.AlternateUILcids.Contains(val2.LCID) && val2.LCID != ((UnsecuredLayoutsPageBase)this).Web.Language)
				{
					ListItem listItem2 = new ListItem();
					listItem2.Text = val2.DisplayName;
					listItem2.Value = val2.LCID.ToString(CultureInfo.InvariantCulture);
					listItem2.Selected = false;
					SelectLanguagesList.Items.Add(listItem2);
				}
			}
			RadExportAll.Disabled = true;
			RadExportUntranslated.Disabled = true;
		}
		else
		{
			SelectLanguagesList.Enabled = false;
			RadExportAll.Disabled = true;
			RadExportUntranslated.Disabled = true;
			exportOkButton.Enabled = false;
		}
	}

	protected void OkButtonClick(object sender, EventArgs e)
	{
	}
}
