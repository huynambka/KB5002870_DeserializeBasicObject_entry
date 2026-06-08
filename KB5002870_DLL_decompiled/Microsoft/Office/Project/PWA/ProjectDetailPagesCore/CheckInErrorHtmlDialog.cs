using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class CheckInErrorHtmlDialog : HtmlErrorDialog
{
	private Guid projUid;

	public string CheckinErrorHtmlDialogForCallback => "r" + base.HtmlDialogContents;

	public static HtmlErrorDialog GetInstance(IValidationResults results, Guid projectUid)
	{
		if (results == null || results.IsSuccessful)
		{
			return null;
		}
		IValidationPage[] array = results.InvalidFieldPages();
		IValidationPage[] array2 = results.InvalidWebPartPages();
		IValidationPage invalidDriverPage = results.InvalidDriverPage;
		if ((array == null || array.Length == 0) && (array2 == null || array2.Length == 0) && results.InvalidDriverPage == null)
		{
			return null;
		}
		CheckInErrorHtmlDialog checkInErrorHtmlDialog = new CheckInErrorHtmlDialog(projectUid);
		checkInErrorHtmlDialog.CheckForErrors(array, invalidDriverPage, array2);
		return checkInErrorHtmlDialog;
	}

	protected CheckInErrorHtmlDialog(Guid projectUid)
	{
		projUid = projectUid;
		base.HtmlDialogContents = string.Empty;
	}

	public void CheckForErrors(IValidationPage[] invalidFieldPages, IValidationPage invalidDriverPage, IValidationPage[] incompleteWebParts)
	{
		base.HtmlDialogContents += FormatRequiredFieldsErrorString(invalidFieldPages);
		base.HtmlDialogContents += FormatRequiredDriverRatingsErrorString(invalidDriverPage);
		base.HtmlDialogContents += FormatIncompleteWebPartsErrorString(incompleteWebParts);
	}

	private string FormatRequiredDriverRatingsErrorString(IValidationPage invalidDriverPage)
	{
		if (invalidDriverPage == null)
		{
			return string.Empty;
		}
		StringBuilder failedItemsStringBuilder = new StringBuilder();
		if (IsEmptyPage(invalidDriverPage))
		{
			AddSectionHeaderIfNeeded(ref failedItemsStringBuilder, "WEBPARTS_PDPFEATURECTL_DRIVERS_HAVE_NO_VALUE_ALERT2");
		}
		else
		{
			AddSectionHeaderIfNeeded(ref failedItemsStringBuilder, "WEBPARTS_PDPFEATURECTL_SI_RATINGS_NOT_SET_ALERT");
			BeginPageGroup(ref failedItemsStringBuilder, invalidDriverPage);
		}
		AddPageFields(ref failedItemsStringBuilder, invalidDriverPage.FailingPageItems());
		if (!IsEmptyPage(invalidDriverPage))
		{
			EndPageGroup(ref failedItemsStringBuilder);
		}
		AddSectionTrailerIfNeeded(ref failedItemsStringBuilder, "");
		return failedItemsStringBuilder.ToString();
	}

	private static bool IsEmptyPage(IValidationPage page)
	{
		if (!string.IsNullOrEmpty(page.PageAspName))
		{
			return string.IsNullOrEmpty(page.PageName);
		}
		return true;
	}

	private string FormatRequiredFieldsErrorString(IValidationPage[] invalidPages)
	{
		if (invalidPages == null || invalidPages.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder failedItemsStringBuilder = new StringBuilder();
		StringBuilder failedItemsStringBuilder2 = new StringBuilder();
		List<IValidationPage> list = new List<IValidationPage>(invalidPages);
		list.Sort(new ValidationPageComparer());
		foreach (IValidationPage item in list)
		{
			if (!IsEmptyPage(item))
			{
				AddSectionHeaderIfNeeded(ref failedItemsStringBuilder2, "WEBPARTS_PDPFEATURECTL_REQUIRED_FIELDS_MISSING_VALUE_ALERT1");
				BeginPageGroup(ref failedItemsStringBuilder2, item);
				AddPageFields(ref failedItemsStringBuilder2, item.FailingPageItems());
				EndPageGroup(ref failedItemsStringBuilder2);
			}
			else
			{
				AddSectionHeaderIfNeeded(ref failedItemsStringBuilder, "WEBPARTS_PDPFEATURECTL_REQUIRED_FIELDS_MISSING_VALUE_ALERT2");
				AddPageFields(ref failedItemsStringBuilder, item.FailingPageItems());
			}
		}
		AddSectionTrailerIfNeeded(ref failedItemsStringBuilder, "<br />");
		AddSectionTrailerIfNeeded(ref failedItemsStringBuilder2, "");
		return failedItemsStringBuilder2.ToString() + failedItemsStringBuilder.ToString();
	}

	private string FormatIncompleteWebPartsErrorString(IValidationPage[] incompleteWebParts)
	{
		if (incompleteWebParts == null || incompleteWebParts.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder failedItemsStringBuilder = new StringBuilder();
		List<IValidationPage> list = new List<IValidationPage>(incompleteWebParts);
		list.Sort(new ValidationPageComparer());
		foreach (IValidationPage item in list)
		{
			AddSectionHeaderIfNeeded(ref failedItemsStringBuilder, "WEBPARTS_PDPFEATURECTL_WEB_PART_INCOMPLETE_VALUE_ALERT");
			BeginPageGroup(ref failedItemsStringBuilder, item);
			AddPageFields(ref failedItemsStringBuilder, item.FailingPageItems());
			EndPageGroup(ref failedItemsStringBuilder);
		}
		AddSectionTrailerIfNeeded(ref failedItemsStringBuilder, "");
		return failedItemsStringBuilder.ToString();
	}

	private static void EndPageGroup(ref StringBuilder pageStringBuilder)
	{
		pageStringBuilder.Append("</ul>");
	}

	private void BeginPageGroup(ref StringBuilder pageStringBuilder, IValidationPage page)
	{
		pageStringBuilder.Append("<li>");
		string text = BuildEscapedPageUrl(page);
		pageStringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<a href=\"#\" onclick=\"Nav_OnClick('{0}');\">{1}</a>", new object[2]
		{
			text,
			SPHttpUtility.HtmlEncode(page.PageName)
		});
		pageStringBuilder.Append("<ul>");
	}

	private string BuildEscapedPageUrl(IValidationPage page)
	{
		return SPHttpUtility.HtmlEncode($"{page.PageAspName}?ProjUid={projUid}".Replace("'", "\\'"));
	}

	private static void AddPageFields(ref StringBuilder failedItemsStringBuilder, string[] failingItems)
	{
		List<string> list = new List<string>(failingItems);
		list.Sort();
		foreach (string item in list)
		{
			failedItemsStringBuilder.Append("<li>");
			failedItemsStringBuilder.Append(SPHttpUtility.HtmlEncode(item));
		}
	}

	protected virtual string GetLocalizedString(string resourceId)
	{
		return PJUtility.GetLocalizedString(resourceId);
	}

	private void AddSectionHeaderIfNeeded(ref StringBuilder failedItemsStringBuilder, string resourceId)
	{
		if (failedItemsStringBuilder.Length <= 0)
		{
			failedItemsStringBuilder.Append(GetLocalizedString(resourceId));
			failedItemsStringBuilder.Append("<ul>");
		}
	}

	private static void AddSectionTrailerIfNeeded(ref StringBuilder failedItemsStringBuilder, string suffix)
	{
		if (failedItemsStringBuilder.Length > 0)
		{
			failedItemsStringBuilder.Append("</ul>");
			failedItemsStringBuilder.Append(suffix);
		}
	}
}
