using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Sharepoint.SPSearch.Admin;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchResultRemoval : SearchAdminPageBase
{
	protected const string queryPostProcessingParameter = "ResultsRemoval_PostProcessing";

	private readonly int MaxURLsToRemovePerExecution = 1000;

	protected InputFormTextBox removalList;

	protected InputFormCustomValidator addressesError;

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected Label removalStatusLabel;

	private static readonly Guid SPSearchRemovalKillSwitch = new Guid("101e5637-3203-4e2c-a94d-11c42e7a91e0");

	protected int removalOperationTimeout = 300;

	private SearchResultRemovalAdmin spsearchRemovalAdmin;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (((Page)(object)this).Request.QueryString["ResultsRemoval_PostProcessing"] != null)
		{
			((TextBox)(object)removalList).Text = string.Empty;
			if (((Page)(object)this).Request.QueryString["ResultsRemoval_PostProcessing"] == "success")
			{
				removalStatusLabel.Text = StringResourceManager.GetString(LocStringId.SSAAdmin_SearchResultRemovalPage_SearchResultRemovalSucceeded_Text);
				return;
			}
			removalStatusLabel.Text = StringResourceManager.GetString(LocStringId.SSAAdmin_SearchResultRemovalPage_SearchResultRemovalFailed_Text);
			((BaseValidator)(object)addressesError).IsValid = false;
			addressesError.ErrorMessage = StringResourceManager.GetString(LocStringId.SSAAdmin_SearchResultRemovalPage_SearchResultRemovalFailed_ErrorText);
		}
	}

	protected void OnClickRemove(object sender, EventArgs e)
	{
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Expected O, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected O, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Expected O, but got Unknown
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Expected O, but got Unknown
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Expected O, but got Unknown
		CodeToRunElevated val = null;
		CodeToRunElevated val2 = null;
		removalStatusLabel.Text = string.Empty;
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		string value = "*";
		char[] separator = new char[2] { '\n', '\r' };
		List<string> urlsToRemove = new List<string>();
		string[] array = ((TextBox)(object)removalList).Text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			string text2 = text.Trim();
			if (text2.Contains(value))
			{
				addressesError.ErrorMessage = string.Format(CultureInfo.CurrentCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchResultRemoval_AddressContainsAsterisk_Error), new object[1] { text2 });
				((BaseValidator)(object)addressesError).IsValid = false;
				return;
			}
			if (urlsToRemove.Contains(text2))
			{
				addressesError.ErrorMessage = string.Format(CultureInfo.CurrentCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchResultRemoval_DuplicateAddress_Error), new object[1] { text2 });
				((BaseValidator)(object)addressesError).IsValid = false;
				return;
			}
			urlsToRemove.Add(text2);
		}
		if (urlsToRemove.Count > MaxURLsToRemovePerExecution)
		{
			((BaseValidator)(object)addressesError).IsValid = false;
			addressesError.ErrorMessage = StringResourceManager.GetString(LocStringId.SSAAdmin_SearchResultRemovalPage_TooManyURLs_ErrorText);
			return;
		}
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException();
		}
		if (current.SiteSubscription == null || (SPSiteSubscriptionIdentifier)null == SPContext.Current.Site.SiteSubscription.Id)
		{
			throw new InvalidOperationException("No site subscription.");
		}
		Guid id = current.Site.SiteSubscription.Id.Id;
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		HashSet<DocumentIdentifier> documentsFoundSPSearch = new HashSet<DocumentIdentifier>();
		List<string> documentsNotFound = null;
		bool flag = false;
		if (!flag)
		{
			documentsNotFound = SearchAdminPageBase.CurrentSearchApplicationProxy.CheckURLsToRemove(id, urlsToRemove);
		}
		else
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					documentsNotFound = spsearchRemovalAdmin.CheckURLsToRemove(urlsToRemove);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		if (documentsNotFound.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string item in documentsNotFound)
			{
				string text3 = string.Empty;
				if (!item.StartsWith("*"))
				{
					text3 = "*";
				}
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { text3, item }));
			}
			foreach (string value2 in dictionary.Values)
			{
				stringBuilder.AppendLine(value2);
			}
			((TextBox)(object)removalList).Text = stringBuilder.ToString();
			removalStatusLabel.Text = StringResourceManager.GetString(LocStringId.SSAAdmin_SearchResultRemovalPage_URLsNotFound_Text);
			((BaseValidator)(object)addressesError).IsValid = false;
			addressesError.ErrorMessage = StringResourceManager.GetString(LocStringId.SSAAdmin_SearchResultRemovalPage_URLsNotFound_ErrorText);
			return;
		}
		if (!flag)
		{
			dictionary = SearchAdminPageBase.CurrentSearchApplicationProxy.GetDocIDsToRemove(id, urlsToRemove);
		}
		else
		{
			if (val2 == null)
			{
				val2 = (CodeToRunElevated)delegate
				{
					documentsFoundSPSearch = spsearchRemovalAdmin.GetDocsToRemove(urlsToRemove);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val2);
		}
		if (dictionary.Count == 0 && documentsFoundSPSearch.Count == 0)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (string item2 in urlsToRemove)
			{
				stringBuilder2.AppendLine(item2);
			}
			((TextBox)(object)removalList).Text = stringBuilder2.ToString();
			removalStatusLabel.Text = StringResourceManager.GetString(LocStringId.SSAAdmin_SearchResultRemovalPage_SearchResultRemovalSucceeded_Text);
			return;
		}
		SPLongOperation val3 = new SPLongOperation((Page)(object)this);
		try
		{
			CodeToRunElevated val4 = null;
			CodeToRunElevated val5 = null;
			List<string> failedToRemove = new List<string>();
			val3.Begin();
			try
			{
				if (!flag)
				{
					failedToRemove = SearchAdminPageBase.CurrentSearchApplicationProxy.RemoveDocumentsFromSearchResults(id, urlsToRemove);
				}
				else
				{
					if (val4 == null)
					{
						val4 = (CodeToRunElevated)delegate
						{
							failedToRemove = spsearchRemovalAdmin.RemoveDocumentsFromSearchResults(urlsToRemove);
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val4);
				}
			}
			catch (Exception)
			{
				if (!flag)
				{
					failedToRemove = GetFailedToRemoveDocuments(id, dictionary);
				}
				else
				{
					if (val5 == null)
					{
						val5 = (CodeToRunElevated)delegate
						{
							failedToRemove = GetFailedToRemoveDocumentsFromSPSearch(documentsFoundSPSearch);
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val5);
				}
			}
			string text4 = "success";
			if (failedToRemove.Count > 0)
			{
				text4 = "failure";
			}
			string originalServerRelativeRequestUrl = SPUtility.OriginalServerRelativeRequestUrl;
			originalServerRelativeRequestUrl = ((originalServerRelativeRequestUrl.IndexOf('?') == -1) ? (originalServerRelativeRequestUrl + "?ResultsRemoval_PostProcessing=" + text4) : (originalServerRelativeRequestUrl + "&ResultsRemoval_PostProcessing=" + text4));
			val3.End(originalServerRelativeRequestUrl, (SPRedirectFlags)65, HttpContext.Current, string.Empty);
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		SPUtility.Redirect("TA_searchadministration.aspx", (SPRedirectFlags)1, HttpContext.Current);
	}

	private void Page_PreRender(object sender, EventArgs e)
	{
		pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchResultRemoval_TenantAdmin_PageTitle_Label)));
		pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchResultRemoval_TenantAdmin_PageTitle_Label)));
	}

	private List<string> GetFailedToRemoveDocuments(Guid tenantID, Dictionary<int, string> documentsFound)
	{
		List<string> list = new List<string>();
		List<int> list2 = new List<int>(documentsFound.Keys);
		DateTime utcNow = DateTime.UtcNow;
		while ((DateTime.UtcNow - utcNow).TotalSeconds < (double)removalOperationTimeout)
		{
			List<int> list3 = SearchAdminPageBase.CurrentSearchApplicationProxy.CheckIfItemsRemoved(tenantID, list2);
			foreach (int item in list3)
			{
				list2.Remove(item);
			}
			if (list2.Count == 0)
			{
				break;
			}
			Thread.Sleep(10000);
		}
		if (list2.Count > 0)
		{
			list.Clear();
			foreach (int item2 in list2)
			{
				list.Add(documentsFound[item2]);
			}
		}
		return list;
	}

	private List<string> GetFailedToRemoveDocumentsFromSPSearch(HashSet<DocumentIdentifier> docsToRemove)
	{
		List<string> list = new List<string>();
		DateTime utcNow = DateTime.UtcNow;
		while ((DateTime.UtcNow - utcNow).TotalSeconds < (double)removalOperationTimeout)
		{
			HashSet<DocumentIdentifier> hashSet = spsearchRemovalAdmin.CheckIfItemsRemoved(docsToRemove);
			foreach (DocumentIdentifier item in hashSet)
			{
				docsToRemove.Remove(item);
			}
			if (docsToRemove.Count == 0)
			{
				break;
			}
			Thread.Sleep(10000);
		}
		if (docsToRemove.Count > 0)
		{
			list.Clear();
			foreach (DocumentIdentifier item2 in docsToRemove)
			{
				list.Add(item2.Url);
			}
		}
		return list;
	}
}
