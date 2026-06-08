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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022EF RID: 8943
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MUISettingsControl : UserControl
	{
		// Token: 0x06015F49 RID: 89929 RVA: 0x008665B0 File Offset: 0x008647B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!this.Page.IsPostBack)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				SPLanguageCollection installedLanguages = SPContext.Current.RegionalSettings.InstalledLanguages;
				if (installedLanguages.Count > 1)
				{
					SortedList sortedList = new SortedList();
					foreach (object obj in installedLanguages)
					{
						SPLanguage splanguage = (SPLanguage)obj;
						int lcid = splanguage.LCID;
						if ((long)lcid == (long)((ulong)contextWeb.Language))
						{
							this.LblDefaultLanguage.Text = splanguage.DisplayName;
						}
						else
						{
							string displayName = splanguage.DisplayName;
							ListItem listItem = new ListItem(displayName, lcid.ToString(CultureInfo.InvariantCulture));
							listItem.Selected = false;
							sortedList.Add(lcid, listItem);
						}
					}
					if (!string.IsNullOrEmpty(contextWeb.AlternateUICultures))
					{
						string[] array = contextWeb.AlternateUICultures.Split(new char[] { ';' });
						for (int i = 0; i < array.Length; i++)
						{
							int num = Convert.ToInt32(array[i], CultureInfo.InvariantCulture);
							if (sortedList.ContainsKey(num))
							{
								ListItem listItem2 = (ListItem)sortedList[num];
								listItem2.Selected = true;
								this.CblAlternateLanguages.Items.Add(listItem2);
								sortedList.Remove(num);
							}
						}
					}
					for (int j = 0; j < sortedList.Count; j++)
					{
						this.CblAlternateLanguages.Items.Add((ListItem)sortedList.GetByIndex(j));
					}
					this.RadOverwriteMUIYes.Checked = contextWeb.OverwriteTranslationsOnChange;
					this.RadOverwriteMUINo.Checked = !contextWeb.OverwriteTranslationsOnChange;
					return;
				}
				this.LblDefaultLanguage.Text = installedLanguages[0].DisplayName;
				this.AlternateLanguagesSection.Visible = false;
				this.OverwriteTranslationsSection.Visible = false;
			}
		}

		// Token: 0x170068C0 RID: 26816
		// (get) Token: 0x06015F4A RID: 89930 RVA: 0x008667C8 File Offset: 0x008649C8
		public string AlternateLanguages
		{
			get
			{
				string[] array = new string[this.CblAlternateLanguages.Items.Count];
				int num = 0;
				for (int i = 0; i < this.CblAlternateLanguages.Items.Count; i++)
				{
					if (this.CblAlternateLanguages.Items[i].Selected)
					{
						array[num] = this.CblAlternateLanguages.Items[i].Value.ToString();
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

		// Token: 0x170068C1 RID: 26817
		// (get) Token: 0x06015F4B RID: 89931 RVA: 0x00866876 File Offset: 0x00864A76
		public bool OverwriteTranslations
		{
			get
			{
				return this.RadOverwriteMUIYes.Checked;
			}
		}

		// Token: 0x0400E12C RID: 57644
		protected Label LblDefaultLanguage;

		// Token: 0x0400E12D RID: 57645
		protected CheckBoxList CblAlternateLanguages;

		// Token: 0x0400E12E RID: 57646
		protected HtmlInputRadioButton RadOverwriteMUIYes;

		// Token: 0x0400E12F RID: 57647
		protected HtmlInputRadioButton RadOverwriteMUINo;

		// Token: 0x0400E130 RID: 57648
		protected InputFormSection AlternateLanguagesSection;

		// Token: 0x0400E131 RID: 57649
		protected InputFormSection OverwriteTranslationsSection;
	}
}
