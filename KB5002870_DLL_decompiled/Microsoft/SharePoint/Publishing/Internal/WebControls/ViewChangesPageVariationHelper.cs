using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal static class ViewChangesPageVariationHelper
{
	internal const string RequestScriptKey = "RequestViewChangesPageVariationUrl";

	internal const string ActionScriptKey = "ReceiveViewChangesPageVariationUrl";

	internal const string CallbackActionFnName = "ReceiveViewChangesPageVariationUrl";

	private const string SameVersions = "SameVersions";

	private static string viewChangesVariationPageQueryString = "?List={0}&ID={1}&ComparedVersionNo={2}&VersionNo={3}&Source={4}";

	internal static string GetCallbackActionScriptToRegister()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("function ReceiveViewChangesPageVariationUrl(returnValue)");
		stringBuilder.Append("{ ");
		stringBuilder.Append("if (returnValue == '') ");
		stringBuilder.Append(" { alert('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ViewChangesPageVariationErrorMessage"))));
		stringBuilder.Append("'); } ");
		stringBuilder.Append("else if (returnValue == '");
		stringBuilder.Append("SameVersions");
		stringBuilder.Append("') ");
		stringBuilder.Append(" { alert('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ViewChangesPageVariationMessageNoNewVersion"))));
		stringBuilder.Append("'); } ");
		stringBuilder.Append(" else ");
		stringBuilder.Append(" { window.top.open(returnValue, ''); };");
		stringBuilder.Append(" };");
		return stringBuilder.ToString();
	}

	internal static string GetViewChangesUrl(PublishingPage currentPage)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(currentPage, "currentPage");
		PublishingWeb publishingWeb = currentPage.PublishingWeb;
		CommonUtilities.ConcatUrls(publishingWeb.Url, currentPage.Url);
		CommonUtilities.ConcatUrls(publishingWeb.Web.ServerRelativeUrl, currentPage.Url);
		string variationGroupGuid = currentPage.VariationGroupId;
		string reconciledVersionString = currentPage.ReconciledSourcePageVersion;
		string currentVersionString = currentPage.CurrentSourcePageVersion;
		string navigateUrl = string.Empty;
		SPWeb sourceWeb = null;
		PublishingPage sourcePage = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val = new SPSite(currentPage.PublishingWeb.Url);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				try
				{
					CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(val);
					VariationLabel sourceLabel = cachedVariationSettings.SourceLabel;
					SPList relationshipList = RelationshipListUtility.GetRelationshipList(rootWeb);
					SPListItem relationshipListEntryWithGroupIdAndVariationLabel = RelationshipListUtility.GetRelationshipListEntryWithGroupIdAndVariationLabel(relationshipList, variationGroupGuid, sourceLabel);
					if (relationshipListEntryWithGroupIdAndVariationLabel != null)
					{
						string objectUrlProperty = RelationshipListUtility.GetObjectUrlProperty(relationshipListEntryWithGroupIdAndVariationLabel);
						sourcePage = PublishingPage.GetPublishingPage(objectUrlProperty, val, out sourceWeb);
					}
					if (sourcePage != null && sourceWeb != null && !string.IsNullOrEmpty(reconciledVersionString) && !string.IsNullOrEmpty(currentVersionString))
					{
						try
						{
							int num = int.Parse(currentVersionString, NumberFormatInfo.InvariantInfo);
							int num2 = int.Parse(reconciledVersionString, NumberFormatInfo.InvariantInfo);
							if (num != num2)
							{
								SPListItemVersionCollection versions = sourcePage.ListItem.Versions;
								SPListItemVersion versionFromID = versions.GetVersionFromID(num);
								SPListItemVersion versionFromID2 = versions.GetVersionFromID(num2);
								if (versionFromID != null && versionFromID2 != null)
								{
									string text = sourcePage.PublishingWeb.PagesListId.ToString();
									string text2 = Convert.ToString(((SPItem)sourcePage.ListItem).ID, CultureInfo.InvariantCulture);
									string pathAndQuery = CommonUtilities.CurrentUri.PathAndQuery;
									navigateUrl = SiteAdminUrls.GetUrl(SiteAdminPages.VersionDiff, sourceWeb) + string.Format(CultureInfo.InvariantCulture, viewChangesVariationPageQueryString, SPHttpUtility.UrlKeyValueEncode(text), SPHttpUtility.UrlKeyValueEncode(text2), SPHttpUtility.UrlKeyValueEncode(num2), SPHttpUtility.UrlKeyValueEncode(num), SPHttpUtility.UrlKeyValueEncode(pathAndQuery));
								}
							}
							else
							{
								navigateUrl = "SameVersions";
							}
						}
						catch (FormatException)
						{
						}
						catch (OverflowException)
						{
						}
					}
					if (sourceWeb != null)
					{
						sourceWeb.Close();
					}
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return navigateUrl;
	}
}
