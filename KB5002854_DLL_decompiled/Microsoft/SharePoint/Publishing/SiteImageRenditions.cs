using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "324675A4-AA0D-47DB-A937-C2E5DC53457E", Name = "SiteImageRenditions", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public static class SiteImageRenditions
{
	internal static bool IsGeneratingRenditions
	{
		get
		{
			BlobCache blobCache = BlobCache.CurrentBlobCache();
			if (blobCache != null)
			{
				if (blobCache.EnabledPerConfig)
				{
					return blobCache.IsValid;
				}
				return false;
			}
			return false;
		}
	}

	public static ImageRenditionCollection GetRenditions(SPSite site)
	{
		return GetRenditions(site.ID);
	}

	[ClientCallable(Name = "GetRenditions", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal static List<ImageRendition> GetRenditionsCsom()
	{
		return GetRenditions(SPContext.Current.Site).ToList();
	}

	[ClientCallable(Name = "SetRenditions", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal static void SetRenditionsCsom(List<ImageRendition> renditions)
	{
		ImageRenditionCollection.SetRenditionsCsom(renditions);
	}

	internal static ImageRenditionCollection GetRenditions(Guid siteId)
	{
		return ImageRenditionCollection.GetRenditions(siteId);
	}

	internal static ImageRenditionCollection GetRenditionsCached(Guid siteId)
	{
		BlobCache blobCache = BlobCache.CurrentBlobCache();
		if (blobCache != null)
		{
			return blobCache.GetCachedImageRenditions(siteId);
		}
		return ImageRenditionCollection.GetRenditions(siteId);
	}
}
