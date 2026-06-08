using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class BestBetPage : SearchAdminPageBase
{
	internal static string KeywordQueryParamenter = "k";

	internal static string PendingAddedBestBetsQueryParamenter = "a";

	internal static string BestBetUrlQueryParameter = "u";

	protected PageLevelError pageLevelError;

	protected InputFormSection chooseForm;

	protected InputFormRadioButton newBestBet;

	protected InputFormRadioButton existingBestBet;

	protected InputFormTextBox urlTextBox;

	protected InputFormTextBox titleTextBox;

	protected InputFormTextBox descriptionTextBox;

	protected InputFormCustomValidator urlError;

	protected InputFormTextBox filterTextBox;

	protected InputFormListBox lstBestBets;

	protected InputFormDynamicSection AddBestBet;

	protected InputFormDynamicSection SelectExistingBestBet;

	private Keywords specialTermManager;

	private ArrayList addedBestBets;

	protected TextBoxLoc bestBets;

	protected PageHeadTags pageTitle;

	private string editUrl;

	private string editTerm;

	private BestBet editBB;

	private void Page_PreRender(object sender, EventArgs e)
	{
		if (!((Page)(object)this).IsPostBack)
		{
			if (editUrl != null)
			{
				pageTitle.TitleLocId = Microsoft.SharePoint.Portal.WebControls.LocStringId.EditBestBet_PageTitle_Text;
				((Control)(object)chooseForm).Visible = false;
				((WebControl)(object)newBestBet).Style.Add("display", "none");
				((WebControl)(object)existingBestBet).Style.Add("display", "none");
				((TextBox)(object)descriptionTextBox).Rows = 9;
				((TextBox)(object)urlTextBox).Text = editBB.Url.ToString();
				((TextBox)(object)titleTextBox).Text = editBB.Title;
				((TextBox)(object)descriptionTextBox).Text = editBB.Description;
			}
			else
			{
				pageTitle.TitleLocId = Microsoft.SharePoint.Portal.WebControls.LocStringId.AddBestBet_PageTitle_Text;
			}
		}
	}

	private void Page_Init(object sender, EventArgs e)
	{
		try
		{
			string uriString = SPControl.GetContextSite(((Control)(object)this).Context).MakeFullUrl(HttpContext.Current.Request.RawUrl);
			specialTermManager = new Keywords((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), new Uri(uriString));
			addedBestBets = new ArrayList();
		}
		catch (UnauthorizedAccessException ex)
		{
			SPUtility.HandleAccessDenied((Exception)ex);
			return;
		}
		if (((Control)(object)this).Page.Request.QueryString[PendingAddedBestBetsQueryParamenter] != null)
		{
			((TextBox)(object)bestBets).Text = ((Control)(object)this).Page.Request.QueryString[PendingAddedBestBetsQueryParamenter];
		}
		if (((Control)(object)this).Page.Request.QueryString[KeywordQueryParamenter] != null)
		{
			editTerm = ((Control)(object)this).Page.Request.QueryString[KeywordQueryParamenter];
		}
		if (((Control)(object)this).Page.Request.QueryString[BestBetUrlQueryParameter] != null)
		{
			editUrl = ((Control)(object)this).Page.Request.QueryString[BestBetUrlQueryParameter];
			Uri url = new Uri(editUrl);
			BestBetCollection allBestBets = specialTermManager.GetAllBestBets();
			editBB = allBestBets[url];
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		string text = ((TextBox)(object)bestBets).Text;
		string[] array = text.Split(SearchCommon.m_csdelimsST);
		for (int i = 0; i + 2 < array.Length; i += 3)
		{
			if (Uri.TryCreate(array[i], UriKind.RelativeOrAbsolute, out var result))
			{
				addedBestBets.Add(result);
			}
		}
		if (!((Control)(object)this).Page.IsPostBack && editUrl == null)
		{
			((ListControl)(object)lstBestBets).Items.Clear();
			Keyword keyword = null;
			if (!string.IsNullOrEmpty(editTerm))
			{
				keyword = specialTermManager.AllKeywords[editTerm];
			}
			BestBetCollection allBestBets = specialTermManager.GetAllBestBets();
			foreach (BestBet item2 in allBestBets)
			{
				bool flag = true;
				if (keyword != null && keyword.BestBets.bestBets.ContainsKey(item2.Url))
				{
					flag = false;
				}
				else if (addedBestBets.Contains(item2.Url))
				{
					flag = false;
				}
				if (flag)
				{
					ListItem item = new ListItem(string.Format(CultureInfo.CurrentCulture, "{0} ({1})", new object[2]
					{
						item2.Title,
						item2.Url.ToString()
					}), HttpUtility.UrlEncode(item2.Url.ToString()));
					((ListControl)(object)lstBestBets).Items.Add(item);
				}
			}
			((Control)(object)urlTextBox).Focus();
			if (((ListControl)(object)lstBestBets).Items.Count == 0)
			{
				((Control)(object)chooseForm).Visible = false;
				((WebControl)(object)newBestBet).Style.Add("display", "none");
				((WebControl)(object)existingBestBet).Style.Add("display", "none");
				((TextBox)(object)descriptionTextBox).Rows = 9;
			}
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		string text = string.Empty;
		if (editUrl == null)
		{
			if (((CheckBox)(object)existingBestBet).Checked)
			{
				text = "[\"";
				foreach (ListItem item in ((ListControl)(object)lstBestBets).Items)
				{
					if (item.Selected)
					{
						string format = "{0};;;";
						text += SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, format, new object[1] { item.Value }));
					}
				}
				text += "\"]";
			}
			else
			{
				try
				{
					Uri uri = new Uri(((TextBox)(object)urlTextBox).Text);
					BestBetCollection allBestBets = specialTermManager.GetAllBestBets();
					if (allBestBets.TryGetBestBet(uri, out var _) || addedBestBets.Contains(uri))
					{
						urlError.ErrorMessage = StringResourceManager.GetString(LocStringId.BestBet_DuplicateError);
						((BaseValidator)(object)urlError).IsValid = false;
						return;
					}
				}
				catch (UriFormatException)
				{
					urlError.ErrorMessage = StringResourceManager.GetString(LocStringId.BestBet_InvalidUrl);
					((BaseValidator)(object)urlError).IsValid = false;
					return;
				}
				catch (Exception ex2)
				{
					SpecialTermUtil.HandleGenericException(ex2, urlError);
					return;
				}
				string str = ((TextBox)(object)descriptionTextBox).Text.Replace("\r\n", " ");
				string format2 = "[\"{0};{1};{2};\"]";
				text = string.Format(CultureInfo.CurrentCulture, format2, new object[3]
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(HttpUtility.UrlEncode(((TextBox)(object)urlTextBox).Text)),
					SPHttpUtility.EcmaScriptStringLiteralEncode(HttpUtility.UrlEncode(((TextBox)(object)titleTextBox).Text)),
					SPHttpUtility.EcmaScriptStringLiteralEncode(HttpUtility.UrlEncode(str))
				});
			}
		}
		else
		{
			Uri uri2 = null;
			try
			{
				uri2 = new Uri(((TextBox)(object)urlTextBox).Text);
				editBB.Url = uri2;
				editBB.Title = ((TextBox)(object)titleTextBox).Text;
				editBB.Description = ((TextBox)(object)descriptionTextBox).Text.Replace("\r\n", " ");
				editBB.Update();
			}
			catch (Exception ex3)
			{
				SpecialTermUtil.HandleGenericException(ex3, urlError);
				return;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "''";
		}
		((Page)(object)this).ClientScript.RegisterStartupScript(((object)this).GetType(), "__OKBUTTON__", "<script type='text/javascript'>if(null!=window.frameElement) window.frameElement.commonModalDialogClose(1, " + text + ");</script>");
	}

	protected void OnClickSearch(object sender, EventArgs e)
	{
		AddBestBet.Style = "display:none";
		SelectExistingBestBet.Style = "display:block";
		if (string.IsNullOrEmpty(((TextBox)(object)filterTextBox).Text))
		{
			return;
		}
		((ListControl)(object)lstBestBets).Items.Clear();
		BestBetCollection filteredBestBets = specialTermManager.GetFilteredBestBets(BestBetFilter.Both, ((TextBox)(object)filterTextBox).Text);
		foreach (BestBet item2 in filteredBestBets)
		{
			ListItem item = new ListItem(string.Format(CultureInfo.CurrentCulture, "{0} ({1})", new object[2]
			{
				item2.Title,
				item2.Url.ToString()
			}), HttpUtility.UrlEncode(item2.Url.ToString()));
			((ListControl)(object)lstBestBets).Items.Add(item);
		}
	}
}
