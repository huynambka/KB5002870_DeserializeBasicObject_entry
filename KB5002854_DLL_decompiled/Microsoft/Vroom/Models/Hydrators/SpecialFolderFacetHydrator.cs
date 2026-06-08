using System;
using System.Collections.Generic;
using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;
using WinLive.SkyShared.Infrastructure.Utilities;

namespace Microsoft.Vroom.Models.Hydrators;

[PerRequestLifetime]
[ServiceImplementation(typeof(IModelHydrator<ISPListItem, SpecialFolderFacet>))]
internal class SpecialFolderFacetHydrator : IModelHydrator<ISPListItem, SpecialFolderFacet>
{
	private readonly Dictionary<Guid, Dictionary<Guid, SpecialFolderHelper.SpecialFolderType>> listSpecialFolderMapping = new Dictionary<Guid, Dictionary<Guid, SpecialFolderHelper.SpecialFolderType>>();

	public bool CanHydrateFrom(ISPListItem data)
	{
		string specialFolderName;
		return TryGetSpecialFolderName(data, out specialFolderName);
	}

	public void Hydrate(SpecialFolderFacet model, ISPListItem data, ODataQueryOptions queryOptions)
	{
		if (TryGetSpecialFolderName(data, out var specialFolderName))
		{
			model.JumplinkName = specialFolderName;
		}
	}

	private bool TryGetSpecialFolderName(ISPListItem data, out string specialFolderName)
	{
		List<SpecialFolderHelper.SpecialFolderDescriptor> allDescriptors = SpecialFolderHelper.GetAllDescriptors();
		if (!listSpecialFolderMapping.TryGetValue(data.ParentList.Id, out var value))
		{
			value = new Dictionary<Guid, SpecialFolderHelper.SpecialFolderType>();
			foreach (SpecialFolderHelper.SpecialFolderDescriptor item in allDescriptors)
			{
				if (item.TryGetSpecialFolderId(data.ParentList, out var specialFolderId, checkExistsRoundTrip: false))
				{
					value[specialFolderId] = item.OneDriveSpecialFolderType;
				}
			}
			listSpecialFolderMapping[data.ParentList.Id] = value;
		}
		if (value.TryGetValue(data.UniqueId, out var value2))
		{
			specialFolderName = EnumerationHelper<SpecialFolderHelper.SpecialFolderType>.ToString(value2);
			return true;
		}
		specialFolderName = null;
		return false;
	}
}
