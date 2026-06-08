using System;
using System.Globalization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Utilities;

internal class FeatureUtility
{
	internal const string DocIdHandlerFullName = "Microsoft.Office.DocumentManagement.Internal.DocIdHandler";

	internal const string SiteAssignmentEnabled = "docid_enabled";

	internal static bool IsDocIdAssignmentEnabled(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.RootWeb == null || site.RootWeb.Properties == null)
		{
			throw new ArgumentException("site.RootWeb.Properties");
		}
		string text = site.RootWeb.AllProperties["docid_enabled"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			return int.Parse(text, CultureInfo.InvariantCulture) != 0;
		}
		return false;
	}
}
