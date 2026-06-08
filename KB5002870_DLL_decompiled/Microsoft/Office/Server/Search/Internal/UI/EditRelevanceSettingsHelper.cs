using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal class EditRelevanceSettingsHelper
{
	private const float authorityLevel1 = 0f;

	private const float authorityLevel2 = 1f;

	private const float authorityLevel3 = 2f;

	private string authorityPagesLevel1;

	private string authorityPagesLevel2;

	private string authorityPagesLevel3;

	private string demotedSitesText;

	private RankingManager ranking;

	private IEditRelevanceSettings page;

	private string applicationName;

	private bool fCentralAdmin;

	public bool QuerySuggestionEnabled
	{
		get
		{
			return ranking.QuerySuggestionsEnabled;
		}
		set
		{
			ranking.QuerySuggestionsEnabled = value;
		}
	}

	public EditRelevanceSettingsHelper(RankingManager ranking, IEditRelevanceSettings page, string applicationName, bool fCentralAdmin)
	{
		this.ranking = ranking;
		this.page = page;
		this.applicationName = applicationName;
		this.fCentralAdmin = fCentralAdmin;
	}

	public void LoadSettings()
	{
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected I4, but got Unknown
		string text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_PageTitle_Text), new object[1] { applicationName }));
		page.PageTitle.Text = text;
		page.PageHeader.Text = text;
		this.ranking.AuthorityPages.Refresh();
		authorityPagesLevel1 = RetrieveAuthorityPages(0f);
		((TextBox)(object)page.Level1Pages).Text = authorityPagesLevel1;
		((Control)(object)page.Level1Pages).Focus();
		authorityPagesLevel2 = RetrieveAuthorityPages(1f);
		((TextBox)(object)page.Level2Pages).Text = authorityPagesLevel2;
		authorityPagesLevel3 = RetrieveAuthorityPages(2f);
		((TextBox)(object)page.Level3Pages).Text = authorityPagesLevel3;
		demotedSitesText = RetrieveDemotedSites();
		((TextBox)(object)page.DemotedSites).Text = demotedSitesText;
		bool flag;
		if (fCentralAdmin)
		{
			Ranking ranking = (Ranking)this.ranking;
			int progress = ranking.Progress;
			string arg = ((progress == 100 || progress == 0) ? string.Empty : (" - " + progress.ToString() + '%'));
			string arg2 = string.Empty;
			flag = true;
			AnalysisState status = ranking.Status;
			switch ((int)status)
			{
			case 0:
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_Stopped_Text);
				break;
			case 1:
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_Stopping_Text);
				flag = false;
				break;
			case 2:
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_Starting_Text);
				flag = false;
				break;
			case 3:
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_Running_Text);
				flag = false;
				break;
			case 4:
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_Paused_Text);
				flag = false;
				break;
			case 5:
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_EnginePaused_Text);
				flag = false;
				break;
			case 6:
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_Pausing_Text);
				flag = false;
				break;
			case 7:
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_Failed_Text);
				break;
			case 8:
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_Clearing_Text);
				flag = false;
				break;
			case 9:
				flag = false;
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_Resetting_Text);
				break;
			case 10:
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_FailModel_Text);
				break;
			case 11:
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_DiskFull_Text);
				flag = false;
				break;
			case 12:
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_Backup_Text);
				flag = false;
				break;
			case 13:
				arg2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_Restore_Text);
				flag = false;
				break;
			}
			page.AnalyticsStatus.LabelText = string.Format(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_AnalyticsStatus_Text), arg2, arg);
		}
		else
		{
			flag = false;
		}
		((WebControl)(object)page.RefreshNow).Enabled = flag;
		((CheckBox)(object)page.RefreshNow).Checked = flag;
	}

	public bool SaveSettings()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = true;
		Dictionary<Uri, float> dictionary = new Dictionary<Uri, float>();
		Dictionary<Uri, int> dictionary2 = new Dictionary<Uri, int>();
		if (authorityPagesLevel1 != ((TextBox)(object)page.Level1Pages).Text || authorityPagesLevel2 != ((TextBox)(object)page.Level2Pages).Text || authorityPagesLevel3 != ((TextBox)(object)page.Level3Pages).Text)
		{
			flag = true;
			flag3 &= ParseAuthorityPages(dictionary, 0f, ((TextBox)(object)page.Level1Pages).Text, page.Level1PagesError);
			flag3 &= ParseAuthorityPages(dictionary, 1f, ((TextBox)(object)page.Level2Pages).Text, page.Level2PagesError);
			flag3 &= ParseAuthorityPages(dictionary, 2f, ((TextBox)(object)page.Level3Pages).Text, page.Level3PagesError);
		}
		if (demotedSitesText != ((TextBox)(object)page.DemotedSites).Text)
		{
			flag2 = true;
			flag3 &= ParseUrls(dictionary2, ((TextBox)(object)page.DemotedSites).Text, page.DemotedSitesError);
		}
		if (flag && flag3)
		{
			flag3 = UpdateAuthorityPages(dictionary);
		}
		if (flag2 && flag3)
		{
			flag3 = UpdateDemotedSites(dictionary2);
		}
		if (((CheckBox)(object)page.RefreshNow).Checked && flag3)
		{
			try
			{
				((Ranking)ranking).StartRankingUpdate(RankingUpdateType.QueryIndependentRankRefresh);
			}
			catch (Exception ex)
			{
				page.RefreshNowError.ErrorMessage = string.Format(StringResourceManager.GetString(LocStringId.FailedToStartRankingUpdate), ex.Message);
				((BaseValidator)(object)page.RefreshNowError).IsValid = false;
				flag3 = false;
			}
		}
		return flag3;
	}

	private static bool ParseUrls(Dictionary<Uri, int> incomingUrls, string urls, InputFormCustomValidator validator)
	{
		char[] separator = new char[2] { '\n', '\r' };
		string text = string.Empty;
		try
		{
			string[] array = urls.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text2 in array)
			{
				text = text2.Trim();
				if (text.Length > 0)
				{
					incomingUrls.Add(new Uri(text), 0);
				}
			}
		}
		catch (UriFormatException)
		{
			string format = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_InvalidUrl_Error);
			validator.ErrorMessage = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text });
			((BaseValidator)(object)validator).IsValid = false;
			return false;
		}
		catch (ArgumentException)
		{
			string format2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_DuplicateUrl_Error);
			validator.ErrorMessage = string.Format(CultureInfo.InvariantCulture, format2, new object[1] { text });
			((BaseValidator)(object)validator).IsValid = false;
			return false;
		}
		return true;
	}

	private static bool ParseAuthorityPages(Dictionary<Uri, float> incomingPages, float level, string urls, InputFormCustomValidator validator)
	{
		char[] separator = new char[2] { '\n', '\r' };
		string text = string.Empty;
		try
		{
			string[] array = urls.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text2 in array)
			{
				text = text2.Trim();
				if (text.Length > 0)
				{
					incomingPages.Add(new Uri(text), level);
				}
			}
		}
		catch (UriFormatException)
		{
			string format = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_InvalidUrl_Error);
			validator.ErrorMessage = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text });
			((BaseValidator)(object)validator).IsValid = false;
			return false;
		}
		catch (ArgumentException)
		{
			string format2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditRelevanceSettings_DuplicateUrl_Error);
			validator.ErrorMessage = string.Format(CultureInfo.InvariantCulture, format2, new object[1] { text });
			((BaseValidator)(object)validator).IsValid = false;
			return false;
		}
		return true;
	}

	private static bool AuthorityLevelEquals(float pageLevel, float level)
	{
		return (double)pageLevel > (double)level - 0.005 && (double)pageLevel < (double)level + 0.005;
	}

	private void SetValidatorOnException(float level, Exception ex)
	{
		InputFormCustomValidator val = (AuthorityLevelEquals(level, 0f) ? page.Level1PagesError : ((!AuthorityLevelEquals(level, 1f)) ? page.Level3PagesError : page.Level2PagesError));
		val.ErrorMessage = ex.Message;
		((BaseValidator)(object)val).IsValid = false;
	}

	private string RetrieveAuthorityPages(float level)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (AuthorityPage authorityPage in ranking.AuthorityPages)
		{
			if (AuthorityLevelEquals(authorityPage.Level, level))
			{
				stringBuilder.Append(authorityPage.Url.ToString());
				stringBuilder.Append("\n");
			}
		}
		return stringBuilder.ToString();
	}

	private bool UpdateAuthorityPages(Dictionary<Uri, float> incommingAuthorityPages)
	{
		List<AuthorityPage> list = new List<AuthorityPage>();
		foreach (AuthorityPage authorityPage in ranking.AuthorityPages)
		{
			if (incommingAuthorityPages.ContainsKey(authorityPage.Url))
			{
				float num = incommingAuthorityPages[authorityPage.Url];
				if (num != authorityPage.Level)
				{
					list.Add(authorityPage);
				}
				else
				{
					incommingAuthorityPages.Remove(authorityPage.Url);
				}
			}
			else
			{
				list.Add(authorityPage);
			}
		}
		foreach (AuthorityPage item in list)
		{
			try
			{
				item.Delete();
			}
			catch (Exception ex)
			{
				SetValidatorOnException(item.Level, ex);
				return false;
			}
		}
		foreach (KeyValuePair<Uri, float> incommingAuthorityPage in incommingAuthorityPages)
		{
			try
			{
				ranking.AuthorityPages.Create(incommingAuthorityPage.Key, incommingAuthorityPage.Value);
			}
			catch (Exception ex2)
			{
				SetValidatorOnException(incommingAuthorityPage.Value, ex2);
				return false;
			}
		}
		return true;
	}

	private string RetrieveDemotedSites()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DemotedSite demotedSite in ranking.DemotedSites)
		{
			stringBuilder.Append(demotedSite.Url.ToString());
			stringBuilder.Append("\n");
		}
		return stringBuilder.ToString();
	}

	private bool UpdateDemotedSites(Dictionary<Uri, int> incommingDemotedSites)
	{
		List<DemotedSite> list = new List<DemotedSite>();
		foreach (DemotedSite demotedSite in ranking.DemotedSites)
		{
			if (incommingDemotedSites.ContainsKey(demotedSite.Url))
			{
				incommingDemotedSites.Remove(demotedSite.Url);
			}
			else
			{
				list.Add(demotedSite);
			}
		}
		foreach (DemotedSite item in list)
		{
			try
			{
				item.Delete();
			}
			catch (Exception ex)
			{
				page.DemotedSitesError.ErrorMessage = ex.Message;
				((BaseValidator)(object)page.DemotedSitesError).IsValid = false;
				return false;
			}
		}
		foreach (KeyValuePair<Uri, int> incommingDemotedSite in incommingDemotedSites)
		{
			try
			{
				ranking.DemotedSites.Create(incommingDemotedSite.Key);
			}
			catch (Exception ex2)
			{
				page.DemotedSitesError.ErrorMessage = ex2.Message;
				((BaseValidator)(object)page.DemotedSitesError).IsValid = false;
				return false;
			}
		}
		return true;
	}
}
