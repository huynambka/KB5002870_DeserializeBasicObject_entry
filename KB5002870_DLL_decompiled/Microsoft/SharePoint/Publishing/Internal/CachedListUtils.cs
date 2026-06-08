using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class CachedListUtils
{
	internal const string MetadataNavigationSettingsPropName = "client_MOSS_MetadataNavigationSettings";

	public static string GetMetadataNavSettingsXmlNoCache(SPList sourceList)
	{
		if (CacheManagerFactory.ObjectCachePerRequestEnabled())
		{
			return CachedListByRequest.GetMetadataNavSettingsXmlNoCache(sourceList);
		}
		return CachedList.GetMetadataNavSettingsXmlNoCache(sourceList);
	}

	public static void PopulateListForms(SPList list, out SPResourcePath newFormPath, out SPResourcePath editFormPath, out SPResourcePath displayFormPath)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected I4, but got Unknown
		CommonUtilities.ConfirmNotNull(list, "list");
		newFormPath = null;
		editFormPath = null;
		displayFormPath = null;
		SPFormCollection forms = list.Forms;
		if (forms == null)
		{
			return;
		}
		foreach (SPForm item in (SPBaseCollection)forms)
		{
			SPForm val = item;
			try
			{
				PAGETYPE type = val.Type;
				switch (type - 4)
				{
				case 4:
					newFormPath = SPResourcePath.FromDecodedUrl(val.Url);
					break;
				case 2:
					editFormPath = SPResourcePath.FromDecodedUrl(val.Url);
					break;
				case 0:
					displayFormPath = SPResourcePath.FromDecodedUrl(val.Url);
					break;
				case 1:
				case 3:
					break;
				}
			}
			catch (ArgumentException)
			{
			}
		}
	}
}
