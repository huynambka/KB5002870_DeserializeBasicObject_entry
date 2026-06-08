using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web.OData;
using System.Web.OData.Query;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Formatter.Serialization;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Providers;

internal class DriveProvider : DriveProviderBase<ResourceHandle>
{
	private readonly IStringSerializer<DriveKey> driveKeySerializer;

	private readonly IFeatureHelper featureHelper;

	private readonly IItemProvider itemProvider;

	private readonly IModelHydrator<ISPList, Drive> listDriveHydrator;

	private readonly ISelma selma;

	private readonly IUserProfileProvider userProfileProvider;

	public DriveProvider(IItemProvider itemProvider, IUserProfileProvider userProfileProvider, IStringSerializer<DriveKey> driveKeySerializer, IModelHydrator<ISPList, Drive> listDriveHydrator, IFeatureHelper featureHelper, ISelma selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)itemProvider, "itemProvider");
		ObjectExtensions.ThrowIfArgumentNull((object)userProfileProvider, "userProfileProvider");
		ObjectExtensions.ThrowIfArgumentNull((object)driveKeySerializer, "driveKeySerializer");
		ObjectExtensions.ThrowIfArgumentNull((object)listDriveHydrator, "listDriveHydrator");
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		this.itemProvider = itemProvider;
		this.userProfileProvider = userProfileProvider;
		this.driveKeySerializer = driveKeySerializer;
		this.listDriveHydrator = listDriveHydrator;
		this.featureHelper = featureHelper;
		this.selma = selma;
	}

	protected override async Task<Drive> GetDriveAsync(ResourceHandle resourceHandle, ODataQueryOptions<Drive> queryOptions)
	{
		ISPSite site = resourceHandle.GetSite();
		ISPWeb web = resourceHandle.GetWeb();
		web.IncludeStorageMetrics = true;
		ISPList list = resourceHandle.GetList();
		userProfileProvider.RegisterForDirectoryIdResolution(site, (ODataQueryOptions)(object)queryOptions);
		userProfileProvider.RegisterForDirectoryIdResolution(list, (ODataQueryOptions)(object)queryOptions);
		userProfileProvider.ResolveDirectoryIds();
		Drive val = new Drive();
		val.Id = driveKeySerializer.Serialize(resourceHandle.DriveKey);
		Drive drive = val;
		listDriveHydrator.Hydrate(drive, list, (ODataQueryOptions)(object)queryOptions);
		if (ODataQueryOptionsExtensions.IsPropertyExpanded((ODataQueryOptions)(object)queryOptions, "root"))
		{
			ResourceHandle rootResourceHandle = resourceHandle.ForItemKey(new ItemKey(VroomSPConstants.RootFolderId));
			ODataQueryOptions<Item> rootQueryOptions = ODataQueryOptionsExtensions.AsPropertyOptions<Item>((ODataQueryOptions)(object)queryOptions, "root");
			Drive obj = drive;
			TaskAwaiter<Item> taskAwaiter = itemProvider.GetItemAsync((IResourceHandle)(object)rootResourceHandle, rootQueryOptions, (IPreconditions)(object)new Preconditions(HttpMethod.Get)).GetAwaiter();
			if (!taskAwaiter.IsCompleted)
			{
				Drive val2 = obj;
				object obj2 = val2;
				await taskAwaiter;
				Drive val3 = (Drive)obj2;
				obj = val3;
				TaskAwaiter<Item> taskAwaiter2 = default(TaskAwaiter<Item>);
				taskAwaiter = taskAwaiter2;
			}
			obj.Root = taskAwaiter.GetResult();
			VroomObjectExtensions.SetExpandedOn<Drive>(drive, new string[1] { "root" });
		}
		if (ODataQueryOptionsExtensions.IsPropertyExpanded((ODataQueryOptions)(object)queryOptions, "special"))
		{
			ResourceHandle specialResourceHandle = resourceHandle.ForItemKey(null);
			ODataQueryOptions<Item> specialQueryOptions = ODataQueryOptionsExtensions.AsPropertyOptions<Item>((ODataQueryOptions)(object)queryOptions, "special");
			Drive obj3 = drive;
			TaskAwaiter<SpecialsFacet> taskAwaiter3 = itemProvider.GetSpecialItemsAsync((IResourceHandle)(object)specialResourceHandle, specialQueryOptions).GetAwaiter();
			if (!taskAwaiter3.IsCompleted)
			{
				Drive val4 = obj3;
				object obj2 = val4;
				await taskAwaiter3;
				Drive val5 = (Drive)obj2;
				obj3 = val5;
				TaskAwaiter<SpecialsFacet> taskAwaiter4 = default(TaskAwaiter<SpecialsFacet>);
				taskAwaiter3 = taskAwaiter4;
			}
			obj3.Special = taskAwaiter3.GetResult();
			VroomObjectExtensions.SetExpandedOn<Drive>(drive, new string[1] { "special" });
		}
		return drive;
	}

	protected override Task<ItemsFacet> GetRecentItemsAsync(ResourceHandle resourceHandle, ODataQueryOptions<Drive> queryOptions)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		if (featureHelper.IsEnabled(ExpFeatureId.VroomRecentItems))
		{
			if (!resourceHandle.GetList().DoesUserHavePermissions((SPBasePermissions)1))
			{
				throw FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException((ErrorType)0, (string)null)).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(37524890u));
			}
			ISPSite site = resourceHandle.GetSite();
			site.ThrowIfCurrentUserIsNotSiteOwner();
			List<Item> mruItems = RemoteItemHelper.GetMruItems(queryOptions);
			return Task.FromResult<ItemsFacet>(new ItemsFacet((IEnumerable<Item>)mruItems));
		}
		return null;
	}

	protected override Task<ItemsFacet> GetSharedWithMeItemsAsync(ResourceHandle resourceHandle, ODataQueryOptions<Drive> queryOptions)
	{
		ItemsFacet sharedWithMeItems = selma.Get<ISharedWithMeProvider>().GetSharedWithMeItems();
		return Task.FromResult<ItemsFacet>(sharedWithMeItems);
	}

	protected override Task<DriveCollection> GetDrivesAsync(ResourceHandle resourceHandle, ODataQueryOptions<Drive> queryOptions)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		ISPListCollection listsOfType = resourceHandle.GetWeb().GetListsOfType((SPBaseType)1);
		List<ISPList> list = new List<ISPList>();
		foreach (ISPList allList in listsOfType.GetAllLists(ODataQueryOptionsExtensions.IsPropertySelected((ODataQueryOptions)(object)queryOptions, "system", true)))
		{
			list.Add(allList);
			userProfileProvider.RegisterForDirectoryIdResolution(allList, (ODataQueryOptions)(object)queryOptions);
		}
		userProfileProvider.ResolveDirectoryIds();
		DriveCollection val = new DriveCollection();
		foreach (ISPList item in list)
		{
			DriveKey instance = new DriveKey(resourceHandle.DriveKey.SiteKey.SiteId, resourceHandle.DriveKey.SiteKey.WebId, item.Id);
			Drive val2 = new Drive();
			val2.Id = driveKeySerializer.Serialize(instance);
			Drive val3 = val2;
			listDriveHydrator.Hydrate(val3, item, (ODataQueryOptions)(object)queryOptions);
			((Collection<Drive>)(object)val).Add(val3);
		}
		return Task.FromResult<DriveCollection>(val);
	}

	protected override Task<Operation> RestoreToDateAsync(ResourceHandle resourceHandle, ODataActionParameters parameters)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		DateTime utcDateTime = ((DateTimeOffset)((Dictionary<string, object>)(object)parameters)[VroomSPConstants.RestoreToParameterKey]).UtcDateTime;
		Guid guid = SPDocumentLibraryRestoreUtility.CreateRestoreWorkItem(SPWrapperBase<SPList>.Unwrap(resourceHandle.GetList()), utcDateTime, true);
		Operation val = new Operation();
		val.Id = guid.ToString();
		val.ResourceLocation = VroomUrlBuilder.BuildOperationUrl(resourceHandle.GetWeb(), resourceHandle.DriveKey, guid.ToString(), driveKeySerializer, featureHelper).ToString();
		Operation result = val;
		return Task.FromResult<Operation>(result);
	}
}
