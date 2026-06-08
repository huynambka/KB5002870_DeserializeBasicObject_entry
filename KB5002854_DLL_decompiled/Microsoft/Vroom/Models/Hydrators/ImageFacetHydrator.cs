using System;
using System.Collections.Generic;
using System.IO;
using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPListItem, ImageFacet>))]
[SingletonLifetime]
internal class ImageFacetHydrator : IModelHydrator<ISPListItem, ImageFacet>
{
	private static readonly HashSet<string> ImageExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".gif", ".jpeg", ".jpe", ".jpg", ".bmp", ".png", ".tiff", ".tif", ".ico" };

	public bool CanHydrateFrom(ISPListItem data)
	{
		if (data != null)
		{
			if (!ImageExtensions.Contains(Path.GetExtension(data.Name)))
			{
				return data.DatePictureTaken.HasValue;
			}
			return true;
		}
		return false;
	}

	public void Hydrate(ImageFacet model, ISPListItem data, ODataQueryOptions queryOptions)
	{
	}
}
