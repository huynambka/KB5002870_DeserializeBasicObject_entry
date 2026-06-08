using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ImportTranslationsPage : WebAdminPageBase
{
	protected HtmlInputFile InputFile;

	protected RadioButtonList Importlanguageslist;

	protected Button importOkButton;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1073741824;

	protected override void OnLoad(EventArgs e)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		base.OnLoad(e);
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPLanguageCollection installedLanguages = SPContext.Current.RegionalSettings.InstalledLanguages;
		if (contextWeb.IsMultilingual && ((SPBaseCollection)installedLanguages).Count > 1)
		{
			SortedList sortedList = new SortedList();
			foreach (SPLanguage item2 in (SPBaseCollection)installedLanguages)
			{
				SPLanguage val = item2;
				if (val.LCID != ((UnsecuredLayoutsPageBase)this).Web.Language)
				{
					ListItem listItem = new ListItem();
					listItem.Text = val.DisplayName;
					listItem.Value = val.LCID.ToString(CultureInfo.InvariantCulture);
					listItem.Selected = false;
					sortedList.Add(val.LCID, listItem);
				}
			}
			foreach (int alternateUILcid in contextWeb.AlternateUILcids)
			{
				if (sortedList.ContainsKey(alternateUILcid))
				{
					ListItem item = (ListItem)sortedList[alternateUILcid];
					Importlanguageslist.Items.Add(item);
				}
			}
			if (Importlanguageslist.Items.Count > 0)
			{
				Importlanguageslist.Items[0].Selected = true;
			}
		}
		else
		{
			InputFile.Disabled = true;
			Importlanguageslist.Enabled = false;
			importOkButton.Enabled = false;
		}
	}

	protected void ValidateFileName(object source, ServerValidateEventArgs args)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		CustomValidator customValidator = (CustomValidator)source;
		HtmlInputFile htmlInputFile = (HtmlInputFile)customValidator.FindControl(customValidator.ControlToValidate);
		FileInfo fileInfo = new FileInfo(htmlInputFile.PostedFile.FileName);
		args.IsValid = true;
		if (!fileInfo.Extension.Equals(".resx", StringComparison.OrdinalIgnoreCase))
		{
			args.IsValid = false;
		}
		else if (!SPUrlUtility.IsLegalFileName(fileInfo.Name))
		{
			args.IsValid = false;
		}
	}

	protected void OkButtonClick(object sender, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		if (((Control)(object)this).Page.IsValid)
		{
			int num = int.Parse(Importlanguageslist.SelectedValue, CultureInfo.InvariantCulture);
			((UnsecuredLayoutsPageBase)this).Web.ImportUserResources(num, InputFile.PostedFile.InputStream);
			SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}
}
