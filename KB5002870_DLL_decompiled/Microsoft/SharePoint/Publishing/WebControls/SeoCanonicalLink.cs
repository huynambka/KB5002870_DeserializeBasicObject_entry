using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[MdsCompliant(IsCompliant = true)]
internal sealed class SeoCanonicalLink : SeoBaseControl
{
	private const int MaxCanonicalLength = 15;

	private const int QueryKey = 0;

	private const int QueryValue = 1;

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void Render(HtmlTextWriter writer)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		string url = string.Empty;
		SPMonitoredScope val = new SPMonitoredScope("SeoCanonicalLink.OnPreRender", 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(0) });
		try
		{
			string text = CatalogSearchContext.Current.GetContextValue("CanonicalURLWithParameters");
			if (string.IsNullOrWhiteSpace(text))
			{
				text = HttpContext.Current.Items["CanonicalURLWithParameters"] as string;
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				SPWeb web = SPContext.Current.Web;
				SPListItem listItem = SPContext.Current.ListItem;
				if (listItem != null)
				{
					if (CommonUtilities.GetBooleanValueFromField(listItem, FieldId.IsFurlPage))
					{
						IList<NavigationTerm> friendlyUrlsForListItem = TaxonomyNavigation.GetFriendlyUrlsForListItem(listItem, includeInheritedSettings: true);
						if (friendlyUrlsForListItem != null && friendlyUrlsForListItem.Count == 1)
						{
							text = CommonUtilities.ConcatUrls(web.Url, friendlyUrlsForListItem[0].GetWebRelativeFriendlyUrl() + CommonUtilities.CurrentUri.Query);
						}
					}
					if (string.IsNullOrWhiteSpace(text))
					{
						string targetForRootFriendlyUrl = TaxonomyNavigation.GetTargetForRootFriendlyUrl(web);
						if (!string.IsNullOrWhiteSpace(targetForRootFriendlyUrl) && string.Equals(CommonUtilities.CurrentUri.AbsolutePath, targetForRootFriendlyUrl, StringComparison.OrdinalIgnoreCase))
						{
							text = web.Url + CommonUtilities.CurrentUri.Query;
						}
					}
					if (string.IsNullOrWhiteSpace(text))
					{
						text = CommonUtilities.ConcatUrls(web.Url, listItem.Url + CommonUtilities.CurrentUri.Query);
					}
				}
				else
				{
					text = CommonUtilities.CurrentUri.AbsoluteUri.ToLowerInvariant();
				}
			}
			using SeoSettings seoSettings = SeoSettingsFactory.CreateSeoSettings(SPContext.Current.Site, SPContext.Current);
			text = text.Replace(SPContext.Current.Site.Url, seoSettings.PublicSiteUrl);
			if (HttpUrlBuilder.TryCreate(text, out var builder))
			{
				builder.RemoveExtraSlashes();
				if (seoSettings.CanonicalLinkParametersEnabled)
				{
					HttpUrlQueryBuilder query = builder.Query;
					HashSet<string> hashSet = new HashSet<string>(seoSettings.CanonicalLinkParameterArray, StringComparer.OrdinalIgnoreCase);
					IList<int> list = new List<int>();
					int num = 0;
					foreach (KeyValuePair<string, string> pair in query.Pairs)
					{
						if (!hashSet.Contains(pair.Key))
						{
							list.Add(num);
						}
						num = checked(num + 1);
					}
					foreach (int item in list.Reverse())
					{
						query.Pairs.RemoveAt(item);
					}
				}
				url = builder.ToString();
			}
			else
			{
				url = text;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!string.IsNullOrEmpty(url))
		{
			Sitemap.TryEncodeUrl(ref url);
			writer.Write("<link rel=\"canonical\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(url) + "\" />");
		}
	}
}
