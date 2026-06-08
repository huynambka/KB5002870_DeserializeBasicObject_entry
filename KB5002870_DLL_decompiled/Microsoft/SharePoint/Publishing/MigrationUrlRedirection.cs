using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.Administration;

namespace Microsoft.SharePoint.Publishing;

internal sealed class MigrationUrlRedirection
{
	internal class FieldNames
	{
		internal const string Source = "Source";

		internal const string Destination = "Destination";

		private FieldNames()
		{
		}
	}

	internal const string UrlRedirectListUrl = "CMSUrlRedirection";

	internal static string UrlRedirectListName => Resources.GetString("MigrationUrlRedirectListName");

	internal static SPList CreateUrlRedirectList(SPWeb web)
	{
		ULS.SendTraceTag(845901173u, ULSCat.msoulscat_CMS_Migration, ULSTraceLevel.Medium, "CreateUrlRedirectList: start.");
		CommonUtilities.ConfirmNotNull(web, "web");
		Guid guid = web.Lists.Add("CMSUrlRedirection", Resources.GetString("MigInfoUrlRedirectionListDescription"), (SPListTemplateType)100);
		SPList val = web.Lists[guid];
		val.Title = UrlRedirectListName;
		SPFieldCollection fields = val.Fields;
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("Source", "Source", (SPFieldType)2, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("Destination", "Destination", (SPFieldType)11, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		((SPSecurableObject)val).BreakRoleInheritance(false);
		val.Update();
		ULS.SendTraceTag(845901174u, ULSCat.msoulscat_CMS_Migration, ULSTraceLevel.Medium, "CreateUrlRedirectList: end.");
		return val;
	}

	internal static string GetSourceUrl(string rawSourceUrl, string sourceBaseUrl)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(rawSourceUrl, "rawSourceUrl");
		string url = ((!string.IsNullOrEmpty(sourceBaseUrl)) ? CommonUtilities.ConcatUrls("/Channels", sourceBaseUrl) : "/Channels");
		url = UrlHelper.EnsureSlash(url, isHead: false, hasSlash: true);
		if (rawSourceUrl.StartsWith(url, StringComparison.OrdinalIgnoreCase))
		{
			return rawSourceUrl.Substring(url.Length);
		}
		if (rawSourceUrl.Equals(UrlHelper.EnsureSlash(url, isHead: false, hasSlash: false), StringComparison.OrdinalIgnoreCase))
		{
			return "/";
		}
		throw new ArgumentOutOfRangeException("rawSourceUrl", Resources.GetFormattedString("MigErrorInvalidUrl", rawSourceUrl));
	}

	internal static string GetDestination(string sourceUrl, string destinationBaseUrl, string pagesListName)
	{
		return CommonUtilities.ConcatUrls(CommonUtilities.ConcatUrls(destinationBaseUrl, sourceUrl), pagesListName);
	}
}
