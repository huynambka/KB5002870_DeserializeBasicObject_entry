using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Application.Formatter.Serialization;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models.Edm;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPListItem, Item>))]
[SingletonLifetime]
internal class ItemHydrator : ModelHydratorBase<Item>, IModelHydrator<ISPListItem, Item>
{
	private static readonly Guid MediaTAFacetsKillSwitch = new Guid("3CE7E698-1B1D-4825-ABCE-9662D7C646EF");

	private readonly IStringSerializer<DriveKey> driveKeySerializer;

	private readonly IStringSerializer<ItemKey, DriveKey> itemKeySerializer;

	private readonly IFeatureHelper featureHelper;

	public ItemHydrator(ISelma selma, IEdmModelFactory edmModelFactory, IStringSerializer<DriveKey> driveKeySerializer, IStringSerializer<ItemKey, DriveKey> itemKeySerializer, IFeatureHelper featureHelper)
		: base(selma, edmModelFactory)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)driveKeySerializer, "driveKeySerializer");
		ObjectExtensions.ThrowIfArgumentNull((object)itemKeySerializer, "itemKeySerializer");
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		this.driveKeySerializer = driveKeySerializer;
		this.itemKeySerializer = itemKeySerializer;
		this.featureHelper = featureHelper;
	}

	public bool CanHydrateFrom(ISPListItem data)
	{
		return data != null;
	}

	public void Hydrate(Item model, ISPListItem listItem, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)model, "model");
		ObjectExtensions.ThrowIfArgumentNull((object)listItem, "data");
		ISPList list = listItem.ParentList;
		ISPWeb web = list.Web;
		ISPSite site = web.Site;
		Guid guid = listItem.UniqueId;
		if (guid == list.RootFolderUniqueId)
		{
			guid = VroomSPConstants.RootFolderId;
		}
		ItemKey instance = new ItemKey(guid);
		DriveKey driveKey = new DriveKey(site.Id, web.Id, list.Id);
		model.Id = itemKeySerializer.Serialize(instance, driveKey);
		ICollection<SelectedProperty> requestedProperties = base.GetRequestedProperties(queryOptions);
		base.SetIfRequested<DateTimeOffset?>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, DateTimeOffset?>>)((Item i) => i.CreatedDateTime), (Func<DateTimeOffset?>)(() => listItem.CreatedDateTime));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, string>>)((Item i) => i.CTag), (Func<string>)(() => ((IHaveCTag)listItem).CTag));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, string>>)((Item i) => i.Description), (Func<string>)(() => listItem.Description));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, string>>)((Item i) => i.ETag), (Func<string>)(() => ((IHaveETag)listItem).ETag));
		base.SetIfRequested<DateTimeOffset?>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, DateTimeOffset?>>)((Item i) => i.LastModifiedDateTime), (Func<DateTimeOffset?>)(() => ((IHaveModifiedDateTime)listItem).LastModifiedDateTime));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, string>>)((Item i) => i.Name), (Func<string>)(() => listItem.Name));
		base.SetIfRequested<ItemReference>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, ItemReference>>)((Item i) => i.ParentReference), (Func<ItemReference>)(() => GetParentReference(listItem, driveKey)));
		base.SetIfRequested<long?>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, long?>>)((Item i) => i.Size), (Func<long?>)(() => listItem.Size));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, string>>)((Item i) => i.WebDavUrl), (Func<string>)(() => listItem.WebDavUrl));
		base.SetIfRequested<string>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, string>>)((Item i) => i.WebUrl), (Func<string>)(() => listItem.WebUrl));
		base.SetIfRequested<FileSystemInfoFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, FileSystemInfoFacet>>)((Item i) => i.FileSystemInfo), (Func<FileSystemInfoFacet>)delegate
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			FileSystemInfoFacet val = new FileSystemInfoFacet();
			val.CreatedDateTime = listItem.CreatedDateTime;
			val.LastModifiedDateTime = ((IHaveModifiedDateTime)listItem).LastModifiedDateTime;
			return val;
		});
		base.HydrateIfRequested<ISPUser, IdentitySet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, IdentitySet>>)((Item i) => i.CreatedBy), (Func<ISPUser>)(() => listItem.CreatedBy), queryOptions);
		base.HydrateIfRequested<ISPListItem, FileFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, FileFacet>>)((Item i) => i.File), (Func<ISPListItem>)(() => listItem), queryOptions);
		base.HydrateIfRequested<ISPListItem, FolderFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, FolderFacet>>)((Item i) => i.Folder), (Func<ISPListItem>)(() => listItem), queryOptions);
		base.HydrateIfRequested<ISPListItem, ImageFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, ImageFacet>>)((Item i) => i.Image), (Func<ISPListItem>)(() => listItem), queryOptions);
		base.HydrateIfRequested<ISPUser, IdentitySet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, IdentitySet>>)((Item i) => i.LastModifiedBy), (Func<ISPUser>)(() => listItem.LastModifiedBy), queryOptions);
		base.HydrateIfRequested<ISPListItem, PackageFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, PackageFacet>>)((Item i) => i.Package), (Func<ISPListItem>)(() => listItem), queryOptions);
		base.HydrateIfRequested<ISPListItem, PhotoFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, PhotoFacet>>)((Item i) => i.Photo), (Func<ISPListItem>)(() => listItem), queryOptions);
		base.HydrateIfRequested<ISPListItem, RootFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, RootFacet>>)((Item i) => i.Root), (Func<ISPListItem>)(() => listItem), queryOptions);
		base.HydrateIfRequested<ISPListItem, SpecialFolderFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, (Expression<Func<Item, SpecialFolderFacet>>)((Item i) => i.SpecialFolder), (Func<ISPListItem>)(() => listItem), queryOptions);
		if (!featureHelper.IsKilled(MediaTAFacetsKillSwitch, "3/23/2018", "MediaTAFacets"))
		{
			base.HydrateIfRequested<ISPListItem, ComplianceFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, "compliance", (Func<ISPListItem>)(() => listItem), queryOptions);
			base.HydrateIfRequested<ISPListItem, MediaServiceFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, "mediaService", (Func<ISPListItem>)(() => listItem), queryOptions);
			base.HydrateIfRequested<ISPListItem, MetaInfoFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, "metaInfo", (Func<ISPListItem>)(() => listItem), queryOptions);
		}
		base.HydrateIfRequested<ISPSite, ISPWeb, ISPList, ISPListItem, SharepointIdFacet>(model, (IEnumerable<SelectedProperty>)requestedProperties, "sharepointIds", (Func<ISPSite>)(() => site), (Func<ISPWeb>)(() => web), (Func<ISPList>)(() => list), (Func<ISPListItem>)(() => listItem), queryOptions);
		ISPListItem item = listItem;
		IDictionary<string, object> dynamicProperties = ((VroomObject)model).DynamicProperties;
		DynamicFacetCollectionHelper.DeserializeDynamicFacetCollection(item, (DynamicFacetCollection)((dynamicProperties is DynamicFacetCollection) ? dynamicProperties : null));
	}

	private ItemReference GetParentReference(ISPListItem listItem, DriveKey driveKey)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		ISPList parentList = listItem.ParentList;
		ItemReference val = new ItemReference();
		val.DriveId = driveKeySerializer.Serialize(driveKey);
		((VroomObject)val).DynamicProperties.Add("driveType", DriveHydrator.GenerateType(parentList));
		ItemReference val2 = val;
		if (listItem.ParentUniqueId != Guid.Empty)
		{
			ISPFolder rootFolder = parentList.RootFolder;
			Guid guid = listItem.ParentUniqueId;
			if (guid == rootFolder.UniqueId)
			{
				guid = VroomSPConstants.RootFolderId;
			}
			val2.Id = itemKeySerializer.Serialize(new ItemKey(guid), driveKey);
			string parentUrl = listItem.ParentUrl;
			if (parentUrl != null)
			{
				string arg = parentUrl.Substring(rootFolder.Url.Length);
				string arg2 = driveKeySerializer.Serialize(driveKey);
				val2.Path = $"/drives/{arg2}/root:{arg}";
			}
		}
		return val2;
	}
}
