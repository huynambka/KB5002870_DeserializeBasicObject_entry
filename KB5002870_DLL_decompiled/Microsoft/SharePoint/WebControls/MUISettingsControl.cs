using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MUISettingsControl : UserControl
{
	protected Label LblDefaultLanguage;

	protected CheckBoxList CblAlternateLanguages;

	protected HtmlInputRadioButton RadOverwriteMUIYes;

	protected HtmlInputRadioButton RadOverwriteMUINo;

	protected InputFormSection AlternateLanguagesSection;

	protected InputFormSection OverwriteTranslationsSection;

	public string AlternateLanguages
	{
		get
		{
			string[] array = new string[CblAlternateLanguages.Items.Count];
			int num = 0;
			for (int i = 0; i < CblAlternateLanguages.Items.Count; i++)
			{
				if (CblAlternateLanguages.Items[i].Selected)
				{
					array[num] = CblAlternateLanguages.Items[i].Value.ToString();
					num++;
				}
			}
			if (num > 0)
			{
				string[] array2 = new string[num];
				for (int j = 0; j < num; j++)
				{
					array2[j] = array[j];
				}
				return SPUtilityInternal.ArrayToDelimitedString(array2, ";");
			}
			return string.Empty;
		}
	}

	public bool OverwriteTranslations => RadOverwriteMUIYes.Checked;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Page.IsPostBack)
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		SPLanguageCollection installedLanguages = SPContext.Current.RegionalSettings.InstalledLanguages;
		if (installedLanguages.Count > 1)
		{
			SortedList sortedList = new SortedList();
			foreach (SPLanguage item in installedLanguages)
			{
				int lCID = item.LCID;
				if (lCID == contextWeb.Language)
				{
					LblDefaultLanguage.Text = item.DisplayName;
					continue;
				}
				string displayName = item.DisplayName;
				ListItem listItem = new ListItem(displayName, lCID.ToString(CultureInfo.InvariantCulture));
				listItem.Selected = false;
				sortedList.Add(lCID, listItem);
			}
			if (!string.IsNullOrEmpty(contextWeb.AlternateUICultures))
			{
				string[] array = contextWeb.AlternateUICultures.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					int num = Convert.ToInt32(array[i], CultureInfo.InvariantCulture);
					if (sortedList.ContainsKey(num))
					{
						ListItem listItem2 = (ListItem)sortedList[num];
						listItem2.Selected = true;
						CblAlternateLanguages.Items.Add(listItem2);
						sortedList.Remove(num);
					}
				}
			}
			for (int j = 0; j < sortedList.Count; j++)
			{
				CblAlternateLanguages.Items.Add((ListItem)sortedList.GetByIndex(j));
			}
			RadOverwriteMUIYes.Checked = contextWeb.OverwriteTranslationsOnChange;
			RadOverwriteMUINo.Checked = !contextWeb.OverwriteTranslationsOnChange;
		}
		else
		{
			LblDefaultLanguage.Text = installedLanguages[0].DisplayName;
			AlternateLanguagesSection.Visible = false;
			OverwriteTranslationsSection.Visible = false;
		}
	}
}
