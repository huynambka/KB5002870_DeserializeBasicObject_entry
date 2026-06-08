using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class BaseListItemPublishingPage : BasePublishingPage
{
	private const string PageQueryStringParam = "Page";

	protected Button buttonOkUpdatePage;

	protected TextBox urlNameTextBox;

	protected Button buttonCancel;

	protected TextBox titleTextBox;

	protected TextBox descriptionTextBox;

	private PublishingPage currentPage;

	internal string PageName => urlNameTextBox.Text.Trim() + ".aspx";

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			LoadValues();
		}
	}

	protected virtual bool SavePage(PublishingPage page, bool nameChanged, string newName)
	{
		if (!ValidatePageSettings())
		{
			return false;
		}
		SPUser val = null;
		try
		{
			val = page.ListItem.File.CheckedOutByUser;
		}
		catch (SPException)
		{
		}
		if (val == null || ((SPMember)val).ID != ((SPMember)page.PublishingWeb.Web.CurrentUser).ID)
		{
			page.ListItem.File.CheckOut();
		}
		return true;
	}

	protected virtual void UpdateNotificationValidators()
	{
	}

	protected bool ValidatePageSettings()
	{
		UpdateNotificationValidators();
		if (!((Control)(object)this).Page.IsValid)
		{
			return false;
		}
		return true;
	}

	internal abstract void LoadValues();

	protected virtual bool NameChanged(string originalName, out string newName)
	{
		newName = "";
		return false;
	}

	internal void SetBasePageProperties(PublishingPage page)
	{
		page.Title = titleTextBox.Text.Trim();
		page.Description = descriptionTextBox.Text.Trim();
	}

	protected virtual string GetNameFromPage(PublishingPage page)
	{
		return page.Name;
	}

	protected void ButtonOkUpdatePage_Click(object sender, EventArgs e)
	{
		buttonOkUpdatePage.Enabled = false;
		PublishingPage currentPublishingPage = GetCurrentPublishingPage();
		string nameFromPage = GetNameFromPage(currentPublishingPage);
		string newName = nameFromPage;
		bool flag = false;
		flag = NameChanged(nameFromPage, out newName);
		if (SavePage(currentPublishingPage, flag, newName))
		{
			if (((Page)(object)this).Request.QueryString["IsDlg"] == "1")
			{
				CloseDialog();
				return;
			}
			if (string.IsNullOrEmpty(FinishUrl))
			{
				FinishUrl = base.CurrentPublishingWeb.Web.ServerRelativeUrl;
			}
			string text = FinishUrl;
			if (flag)
			{
				text = CalculateDestinationUrl(text, nameFromPage, newName);
			}
			SPUtility.Redirect(text, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
		else
		{
			buttonOkUpdatePage.Enabled = true;
		}
	}

	private static string CalculateDestinationUrl(string originalDestinationUrl, string originalPageName, string newName)
	{
		int num = originalDestinationUrl.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
		int num2 = -1;
		if (num >= 0)
		{
			num2 = originalDestinationUrl.IndexOf("?", num, StringComparison.OrdinalIgnoreCase);
		}
		string strA = "";
		string value = "";
		checked
		{
			if (num >= 0 && num2 > 0)
			{
				int length = num2 - num - 1;
				strA = originalDestinationUrl.Substring(num + 1, length);
				value = originalDestinationUrl.Substring(num2);
			}
			else if (num >= 0)
			{
				strA = originalDestinationUrl.Substring(num + 1);
				value = "";
			}
			if (string.Compare(strA, originalPageName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(originalDestinationUrl.Substring(0, num + 1));
				stringBuilder.Append(newName);
				stringBuilder.Append(value);
				return stringBuilder.ToString();
			}
			return originalDestinationUrl;
		}
	}

	protected void ButtonCancel_Click(object sender, EventArgs e)
	{
		HandleCancelButtonClick(sender, e);
	}

	protected virtual PublishingPage GetCurrentPublishingPage()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (currentPage == null)
		{
			string value = SPHttpUtility.UrlKeyValueDecode(((Page)(object)this).Request.QueryString["Page"]);
			if (string.IsNullOrEmpty(value))
			{
				throw new SPException(Resources.GetString("ErrorInvalidPageIdentifier"));
			}
			try
			{
				int id = Convert.ToInt32(value, 10);
				currentPage = base.CurrentPublishingWeb.GetPublishingPage(id);
			}
			catch (ArgumentException)
			{
				throw new SPException(Resources.GetString("ErrorInvalidPageIdentifier"));
			}
		}
		return currentPage;
	}
}
