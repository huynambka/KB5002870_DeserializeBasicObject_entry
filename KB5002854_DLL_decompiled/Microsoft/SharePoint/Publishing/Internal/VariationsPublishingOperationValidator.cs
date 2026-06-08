using System;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class VariationsPublishingOperationValidator
{
	private VariationSettings variationSettings;

	private string fromWebUrl;

	private string fromWebServerRelativeUrl;

	private Guid destWebId;

	private VariationLabel fromLabel;

	private VariationLabel destWebLabel;

	private VariationLabel destWebHierarchyLabel;

	private bool isOnVariationTopWeb;

	private bool isOutOfSourceHierarchy;

	private bool isIntoVariationSourcePublishingWeb;

	private bool isOutOfSomeVariationHierarchy;

	internal bool IsOnVariationTopWeb => isOnVariationTopWeb;

	internal bool IsOutOfSourceHierarchy => isOutOfSourceHierarchy;

	internal bool IsIntoVariationSourcePublishingWeb => isIntoVariationSourcePublishingWeb;

	internal bool IsOutOfSomeVariationHierarchy => isOutOfSomeVariationHierarchy;

	internal VariationsPublishingOperationValidator(VariationSettings variationSettings, string fromWebUrl, Guid destWebId)
	{
		this.variationSettings = variationSettings;
		this.fromWebUrl = CommonUtilities.EnsureEndsWithPathSeparator(fromWebUrl);
		fromWebServerRelativeUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(fromWebUrl);
		fromWebServerRelativeUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(fromWebServerRelativeUrl);
		this.destWebId = destWebId;
	}

	internal void Examine()
	{
		EstablishLabels();
		if (fromLabel != null)
		{
			string siteRelativeUrlFromFullUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(fromLabel.TopWebUrl);
			siteRelativeUrlFromFullUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl);
			if (string.Compare(fromWebServerRelativeUrl, siteRelativeUrlFromFullUrl, StringComparison.OrdinalIgnoreCase) == 0)
			{
				isOnVariationTopWeb = true;
			}
			if (!fromLabel.IsEqual(destWebLabel) && !fromLabel.IsEqual(destWebHierarchyLabel))
			{
				isOutOfSomeVariationHierarchy = true;
				if (fromLabel.IsSource)
				{
					isOutOfSourceHierarchy = true;
				}
			}
		}
		if (destWebLabel != null && destWebLabel.IsSource)
		{
			isIntoVariationSourcePublishingWeb = true;
		}
	}

	private void EstablishLabels()
	{
		bool flag = false;
		PublishingWeb publishingWeb = null;
		try
		{
			publishingWeb = PublishingWeb.GetPublishingWeb(new Uri(fromWebUrl), variationSettings.Site);
			flag = !string.IsNullOrEmpty(publishingWeb.VariationGroupId);
		}
		catch (ArgumentException)
		{
		}
		finally
		{
			publishingWeb?.Close();
		}
		SPWeb val = null;
		try
		{
			bool flag2 = false;
			if (Guid.Empty != destWebId)
			{
				val = variationSettings.Site.OpenWeb(destWebId);
				if (PublishingWeb.IsPublishingWeb(val))
				{
					PublishingWeb publishingWeb2 = PublishingWeb.GetPublishingWeb(val);
					flag2 = !string.IsNullOrEmpty(publishingWeb2.VariationGroupId);
				}
			}
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			string text = ((val != null) ? CommonUtilities.EnsureUrlStartsAndEndsWithSlash(val.ServerRelativeUrl) : null);
			ReadOnlyCollection<VariationLabel> spawnedLabels = variationSettings.SpawnedLabels;
			foreach (VariationLabel item in spawnedLabels)
			{
				if (!string.IsNullOrEmpty(item.TopWebUrl))
				{
					string siteRelativeUrlFromFullUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(item.TopWebUrl);
					siteRelativeUrlFromFullUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl);
					if (flag && !flag3 && fromWebServerRelativeUrl.StartsWith(siteRelativeUrlFromFullUrl, StringComparison.OrdinalIgnoreCase))
					{
						fromLabel = item;
						flag3 = true;
					}
					if (text != null && !flag5 && text.StartsWith(siteRelativeUrlFromFullUrl, StringComparison.OrdinalIgnoreCase))
					{
						destWebHierarchyLabel = item;
						flag5 = true;
						if (flag2 && !flag4)
						{
							destWebLabel = item;
							flag4 = true;
						}
					}
				}
				if (flag3 && flag4 && flag5)
				{
					break;
				}
			}
		}
		finally
		{
			if (val != null)
			{
				val.Close();
			}
		}
	}
}
