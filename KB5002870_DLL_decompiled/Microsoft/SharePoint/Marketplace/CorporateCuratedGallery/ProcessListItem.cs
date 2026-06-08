using System.Collections.Generic;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal delegate bool ProcessListItem<T>(SPListItem listItem, ref List<T> resultList);
