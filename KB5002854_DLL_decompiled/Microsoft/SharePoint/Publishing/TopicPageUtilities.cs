using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing;

internal static class TopicPageUtilities
{
	internal static bool IsFeatureActive(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		return web.Features[FeatureIds.RollupPages] != null;
	}

	internal static bool DoesListContainTaxonomyFields(SPList list)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		bool result = false;
		if (list != null)
		{
			foreach (SPField item in (SPBaseCollection)list.Fields)
			{
				SPField val = item;
				if (val is TaxonomyField)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}
}
