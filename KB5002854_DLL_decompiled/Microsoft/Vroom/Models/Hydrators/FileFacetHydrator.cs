using System;
using System.IO;
using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPListItem, FileFacet>))]
[SingletonLifetime]
internal class FileFacetHydrator : IModelHydrator<ISPListItem, FileFacet>
{
	public bool CanHydrateFrom(ISPListItem data)
	{
		return data?.IsFile ?? false;
	}

	public void Hydrate(FileFacet model, ISPListItem listItem, ODataQueryOptions queryOptions)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ObjectExtensions.ThrowIfArgumentNull((object)model, "model");
		ObjectExtensions.ThrowIfArgumentNull((object)listItem, "listItem");
		if (listItem.XorHash != null)
		{
			HashesFacet val = new HashesFacet();
			val.QuickXorHash = Convert.ToBase64String(listItem.XorHash);
			model.Hashes = val;
		}
		model.MimeType = SPUtility.GetMimeTypeFromExtension(Path.GetExtension(listItem.Name)) ?? "application/octet-stream";
	}
}
