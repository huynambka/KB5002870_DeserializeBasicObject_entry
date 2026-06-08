using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.ExceptionServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.OData.Query;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Formatter.Serialization;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Results.ProviderResults;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Providers;

internal class ItemProvider : ItemProviderBase<ResourceHandle>
{
	private static readonly HttpMethod PatchMethod = new HttpMethod("PATCH");

	private static readonly string SpecialFolderNameGroup = "SpecialFolderNameGroup";

	private static readonly Regex SpecialFolderNameRegex = new Regex($"(name|id) eq '(?<{SpecialFolderNameGroup}>[A-Za-z]+?)'", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex SpecialFolderNameRegexKilled = new Regex($"(name|id) eq '(?<{SpecialFolderNameGroup}>[A-Za-z]+?)'", RegexOptions.Compiled);

	private static readonly Regex SpecialFolderFilterRegex = new Regex("^(((name|id) eq '[A-Za-z]+?')( or )?)+$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex SpecialFolderFilterRegexKilled = new Regex("^(((name|id) eq '[A-Za-z]+?')( or )?)+$", RegexOptions.Compiled);

	private readonly ISelma selma;

	private readonly ISPAppRequestContext appRequestContext;

	private readonly ICamlQueryProvider camlQueryProvider;

	private readonly IModelHydrator<ISPListItem, Item> itemHydrator;

	private readonly IUserProfileProvider userProfileProvider;

	private readonly IStringSerializer<DriveKey> driveKeySerializer;

	private readonly IStringSerializer<ItemKey, DriveKey> itemKeySerializer;

	private readonly ITracer tracer;

	private readonly IFeatureHelper featureHelper;

	public ItemProvider(ISelma selma, ICamlQueryProvider camlQueryProvider, IModelHydrator<ISPListItem, Item> itemHydrator, ISPAppRequestContext appRequestContext, IUserProfileProvider userProfileProvider, IStringSerializer<DriveKey> driveKeySerializer, IStringSerializer<ItemKey, DriveKey> itemKeySerializer, ITracer tracer, IFeatureHelper featureHelper)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		ObjectExtensions.ThrowIfArgumentNull((object)camlQueryProvider, "camlQueryProvider");
		ObjectExtensions.ThrowIfArgumentNull((object)itemHydrator, "itemHydrator");
		ObjectExtensions.ThrowIfArgumentNull((object)appRequestContext, "appRequestContext");
		ObjectExtensions.ThrowIfArgumentNull((object)userProfileProvider, "userProfileProvider");
		ObjectExtensions.ThrowIfArgumentNull((object)driveKeySerializer, "driveKeySerializer");
		ObjectExtensions.ThrowIfArgumentNull((object)itemKeySerializer, "itemKeySerializer");
		ObjectExtensions.ThrowIfArgumentNull((object)tracer, "tracer");
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		this.selma = selma;
		this.camlQueryProvider = camlQueryProvider;
		this.itemHydrator = itemHydrator;
		this.appRequestContext = appRequestContext;
		this.userProfileProvider = userProfileProvider;
		this.driveKeySerializer = driveKeySerializer;
		this.itemKeySerializer = itemKeySerializer;
		this.tracer = tracer;
		this.featureHelper = featureHelper;
	}

	protected override Task<Item> GetItemAsync(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions, IPreconditions preconditions)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		ISPListItem listItem = resourceHandle.GetListItem(queryOptions);
		preconditions.Validate((IAmPreconditioned)listItem);
		if (!featureHelper.IsKilled(VroomSPConstants.KillSwitches.ResolveUserIdForItemsKillSwitch, "20180401", "ResolveUserIdForItemsKillSwitch"))
		{
			userProfileProvider.RegisterForDirectoryIdResolution(listItem, (ODataQueryOptions)(object)queryOptions);
			userProfileProvider.ResolveDirectoryIds();
		}
		Item val = new Item();
		itemHydrator.Hydrate(val, listItem, (ODataQueryOptions)(object)queryOptions);
		return Task.FromResult<Item>(val);
	}

	protected override Task<ItemsFacet> GetChildrenAsync(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		ISPQuery query = camlQueryProvider.BuildQueryForChildren(resourceHandle, queryOptions);
		if (!featureHelper.IsKilled(VroomSPConstants.KillSwitches.ResolveUserIdForItemsKillSwitch, "20180401", "ResolveUserIdForItemsKillSwitch"))
		{
			ISPListItem[] source = resourceHandle.GetList().GetItems(query, (ODataQueryOptions)(object)queryOptions).Select(delegate(ISPListItem listItem)
			{
				userProfileProvider.RegisterForDirectoryIdResolution(listItem, (ODataQueryOptions)(object)queryOptions);
				return listItem;
			})
				.ToArray();
			userProfileProvider.ResolveDirectoryIds();
			return Task.FromResult<ItemsFacet>(new ItemsFacet(source.Select(delegate(ISPListItem spItem)
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Expected O, but got Unknown
				Item val = new Item();
				itemHydrator.Hydrate(val, spItem, (ODataQueryOptions)(object)queryOptions);
				return val;
			})));
		}
		IEnumerable<Item> enumerable = resourceHandle.GetList().GetItems(query, (ODataQueryOptions)(object)queryOptions).Select(delegate(ISPListItem spItem)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			Item val = new Item();
			itemHydrator.Hydrate(val, spItem, (ODataQueryOptions)(object)queryOptions);
			return val;
		});
		return Task.FromResult<ItemsFacet>(new ItemsFacet(enumerable));
	}

	protected override Task<ItemsFacet> QueryItemsAsync(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions)
	{
		throw new NotImplementedException();
	}

	protected override Task<ContentResult> GetItemContentAsync(ResourceHandle resourceHandle, ODataQueryOptions<Item> oDataQueryOptions, IPreconditions preconditions)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		throw new ApiNotFoundVroomException((ErrorType)0, (string)null);
	}

	protected override Task<SpecialsFacet> GetSpecialItemsAsync(ResourceHandle resourceHandle, ODataQueryOptions<Item> oDataQueryOptions)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Expected O, but got Unknown
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Expected O, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		if (((ODataQueryOptions)oDataQueryOptions).Filter == null || string.IsNullOrEmpty(((ODataQueryOptions)oDataQueryOptions).Filter.RawValue) || !Selma.Get<IFeatureHelper>().ChooseUsingKillSwitch(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureInvariantRegexKillSwitch", SpecialFolderFilterRegex, SpecialFolderFilterRegexKilled).IsMatch(((ODataQueryOptions)oDataQueryOptions).Filter.RawValue))
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The filter is not in the correct format or was not provided")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(26067598u));
		}
		if (!featureHelper.IsKilled(VroomSPConstants.KillSwitches.ResolveUserIdForItemsKillSwitch, "20180401", "ResolveUserIdForItemsKillSwitch"))
		{
			List<ISPListItem> list = new List<ISPListItem>();
			MatchCollection matchCollection = Selma.Get<IFeatureHelper>().ChooseUsingKillSwitch(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureInvariantRegexKillSwitch", SpecialFolderNameRegex, SpecialFolderNameRegexKilled).Matches(((ODataQueryOptions)oDataQueryOptions).Filter.RawValue);
			foreach (Match item in matchCollection)
			{
				Group obj = item.Groups[SpecialFolderNameGroup];
				if (obj.Success)
				{
					ResourceHandle resourceHandle2 = resourceHandle.ForItemKey(new ItemKey((ISpecialKey)(object)new SpecialKey(obj.Value)));
					ISPListItem listItem = resourceHandle2.GetListItem(oDataQueryOptions);
					userProfileProvider.RegisterForDirectoryIdResolution(listItem, (ODataQueryOptions)(object)oDataQueryOptions);
					list.Add(listItem);
				}
			}
			userProfileProvider.ResolveDirectoryIds();
			SpecialsFacet val = new SpecialsFacet(list.Select(delegate(ISPListItem iSPListItem)
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Expected O, but got Unknown
				Item val3 = new Item();
				itemHydrator.Hydrate(val3, iSPListItem, (ODataQueryOptions)(object)oDataQueryOptions);
				return val3;
			}));
			CollectionExtensions.SetFilteredBy<SpecialsFacet>(val, ((ODataQueryOptions)oDataQueryOptions).Filter);
			return Task.FromResult<SpecialsFacet>(val);
		}
		List<Item> list2 = new List<Item>();
		MatchCollection matchCollection2 = Selma.Get<IFeatureHelper>().ChooseUsingKillSwitch(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureInvariantRegexKillSwitch", SpecialFolderNameRegex, SpecialFolderNameRegexKilled).Matches(((ODataQueryOptions)oDataQueryOptions).Filter.RawValue);
		foreach (Match item2 in matchCollection2)
		{
			Group obj2 = item2.Groups[SpecialFolderNameGroup];
			if (obj2.Success)
			{
				ResourceHandle resourceHandle3 = resourceHandle.ForItemKey(new ItemKey((ISpecialKey)(object)new SpecialKey(obj2.Value)));
				ISPListItem listItem2 = resourceHandle3.GetListItem(oDataQueryOptions);
				Item val2 = new Item();
				itemHydrator.Hydrate(val2, listItem2, (ODataQueryOptions)(object)oDataQueryOptions);
				list2.Add(val2);
			}
		}
		return Task.FromResult<SpecialsFacet>(new SpecialsFacet((IEnumerable<Item>)list2));
	}

	protected override Task<WriteResult<Item>> CreateOrUpdateItemContentAsync(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions, AnnotatableStream contentStream, IPreconditions preconditions, WriteArguments writeArguments)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (resourceHandle.ItemKey.IsRoot)
		{
			throw FluentExtensions.ExposeMessageToPublic<NotAllowedVroomException>(new NotAllowedVroomException((ErrorType)0, "You cannot put content into the root folder")).ID<NotAllowedVroomException>(TaggingUtilities.ReserveTag(34928320u));
		}
		CreateOrUpdateItemContentInternal(ref resourceHandle, (Stream)(object)contentStream, preconditions, writeArguments, out var operationPerformed);
		ISPListItem listItem = resourceHandle.GetListItem(queryOptions);
		if (!featureHelper.IsKilled(VroomSPConstants.KillSwitches.ResolveUserIdForItemsKillSwitch, "20180401", "ResolveUserIdForItemsKillSwitch"))
		{
			userProfileProvider.RegisterForDirectoryIdResolution(listItem, (ODataQueryOptions)(object)queryOptions);
			userProfileProvider.ResolveDirectoryIds();
		}
		Item val = new Item();
		itemHydrator.Hydrate(val, listItem, (ODataQueryOptions)(object)queryOptions);
		return Task.FromResult<WriteResult<Item>>(new WriteResult<Item>(val, operationPerformed));
	}

	protected override Task<Uri> CopyItemAsync(ResourceHandle resourceHandle, string name, ItemReference parentReference, ODataQueryOptions<Item> queryOptions, IPreconditions preconditions, WriteArguments writeArguments)
	{
		throw new NotImplementedException();
	}

	protected override Task<ItemsDeltaResult> GetDelta(ResourceHandle resourceHandle, string token, ODataQueryOptions<Item> queryOptions)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Expected O, but got Unknown
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Expected O, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		ObjectExtensions.ThrowIfArgumentNull((object)resourceHandle, "resourceHandle");
		ObjectExtensions.ThrowIfArgumentNull((object)queryOptions, "queryOptions");
		ITrace val = tracer.CreateTrace("GetDelta").ID(TaggingUtilities.ReserveTag(36771862u));
		try
		{
			if (!resourceHandle.ItemKey.IsRoot)
			{
				tracer.Report("Delta call only supported on the root folder").ID(TaggingUtilities.ReserveTag(36771863u));
				throw FluentExtensions.ExposeMessageToPublic<NotSupportedVroomException>(new NotSupportedVroomException((ErrorType)0, "Delta can only be called on the root")).ID<NotSupportedVroomException>(TaggingUtilities.ReserveTag(36771864u));
			}
			List<Item> list = new List<Item>();
			int rowLimit = (int)((ODataQueryOptions)(object)queryOptions).GetRowLimit();
			IDeltaProvider deltaProvider = selma.Get<IDeltaProvider>();
			ISPList list2 = resourceHandle.GetList();
			SkySyncResult skySyncResult = deltaProvider.ExecuteSync(list2, token, rowLimit);
			switch (skySyncResult.Status)
			{
			case SkySyncStatus.Success:
			{
				Guid guid = list2.RootFolderUniqueId;
				foreach (SyncRecordBase record in skySyncResult.Records)
				{
					if (guid == Guid.Empty)
					{
						if (!VroomSPConstants.DeltaRootFolderName.Equals(SPResourcePath.GetDecodedUrlOrDefault(record.RelationshipName), StringComparison.OrdinalIgnoreCase))
						{
							tracer.Report("Delta root was not RootFolder").ID(TaggingUtilities.ReserveTag(36771865u));
							throw FluentExtensions.ExposeMessageToPublic<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "An error occured while trying to retrieve the root folder id")).ID<GeneralVroomException>(TaggingUtilities.ReserveTag(36771866u));
						}
						guid = Guid.Parse(record.UniqueKey);
					}
					Item val2 = new Item();
					SyncRecordBaseWrapper syncRecordBaseWrapper = selma.Get<SyncRecordBaseWrapper>((object)new
					{
						underlying = record,
						list = list2
					});
					if (syncRecordBaseWrapper.IsRoot)
					{
						ResourceHandle resourceHandle2 = resourceHandle.ForItemKey(new ItemKey(VroomSPConstants.RootFolderId));
						ISPListItem listItem = resourceHandle2.GetListItem(queryOptions);
						itemHydrator.Hydrate(val2, listItem, (ODataQueryOptions)(object)queryOptions);
					}
					else
					{
						itemHydrator.Hydrate(val2, (ISPListItem)syncRecordBaseWrapper, (ODataQueryOptions)(object)queryOptions);
					}
					list.Add(val2);
				}
				break;
			}
			case SkySyncStatus.ResyncRequired:
			{
				string text = SPUrlUtility.CombineUrl(new string[7]
				{
					resourceHandle.GetWeb().Path.ToUri().AbsoluteUri,
					"/_api/v2.1/",
					"drives",
					driveKeySerializer.Serialize(resourceHandle.DriveKey),
					"items",
					itemKeySerializer.Serialize(resourceHandle.ItemKey, resourceHandle.DriveKey),
					"/view.delta"
				});
				if (skySyncResult.ResyncAction == SkySyncResyncAction.DifferentialResync)
				{
					throw FluentExtensions.ExposeMessageToPublic<ResyncApplyDifferencesVroomException>(new ResyncApplyDifferencesVroomException((ErrorType)0, (Exception)null, text, (string)null)).ID<ResyncApplyDifferencesVroomException>(TaggingUtilities.ReserveTag(36771867u));
				}
				if (skySyncResult.ResyncAction == SkySyncResyncAction.ReuploadResync)
				{
					throw FluentExtensions.ExposeMessageToPublic<ResyncUploadDifferencesVroomException>(new ResyncUploadDifferencesVroomException((ErrorType)0, (Exception)null, text, (string)null)).ID<ResyncUploadDifferencesVroomException>(TaggingUtilities.ReserveTag(36771868u));
				}
				break;
			}
			case SkySyncStatus.Failed:
				ExceptionDispatchInfo.Capture(skySyncResult.Exception).Throw();
				break;
			}
			val.Success((SuccessType)1);
			return Task.FromResult<ItemsDeltaResult>(CollectionExtensions.SetTopApplied<ItemsDeltaResult>(new ItemsDeltaResult((IEnumerable<Item>)list, skySyncResult.HasMoreResults, skySyncResult.Token), ((ODataQueryOptions)queryOptions).Top));
		}
		catch (Exception arg)
		{
			tracer.Report($"GetDelta:: Exception occured: {arg}").ID(TaggingUtilities.ReserveTag(36771869u));
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override Task<WriteResult<Item>> CreateOrUpdateItemAsync(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions, Item item, IPreconditions preconditions, WriteArguments writeArguments)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected O, but got Unknown
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Invalid comparison between Unknown and I4
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected O, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Expected O, but got Unknown
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Expected O, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Invalid comparison between Unknown and I4
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Invalid comparison between Unknown and I4
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected O, but got Unknown
		//IL_0ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf0: Expected O, but got Unknown
		//IL_0d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Expected O, but got Unknown
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Invalid comparison between Unknown and I4
		//IL_0c8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c98: Expected O, but got Unknown
		//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5d: Invalid comparison between Unknown and I4
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Expected O, but got Unknown
		//IL_070a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Expected O, but got Unknown
		//IL_0b10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b24: Expected O, but got Unknown
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Expected O, but got Unknown
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Expected O, but got Unknown
		//IL_07b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Expected O, but got Unknown
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Expected O, but got Unknown
		//IL_0b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b53: Invalid comparison between Unknown and I4
		//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09be: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d2: Expected O, but got Unknown
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Expected O, but got Unknown
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Expected O, but got Unknown
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Expected O, but got Unknown
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Expected O, but got Unknown
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Expected O, but got Unknown
		ObjectExtensions.ThrowIfArgumentNull((object)resourceHandle, "resourceHandle");
		ObjectExtensions.ThrowIfArgumentNull((object)queryOptions, "queryOptions");
		ObjectExtensions.ThrowIfArgumentNull((object)item, "item");
		if (((VroomObject)item).SpecifiedProperties.Contains("listItem"))
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Cannot update a listItem via driveItem, patch the listItem directly")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794591u));
		}
		if (resourceHandle.ItemKey.IsRoot)
		{
			ISPList list = resourceHandle.GetList();
			if (!list.DoesUserHavePermissions((SPBasePermissions)4))
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "You do not have permission to update RootFolder")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(23077891u));
			}
			ISPListItem listItem = resourceHandle.GetListItem(queryOptions);
			preconditions.Validate((IAmPreconditioned)listItem);
			DynamicFacetCollectionHelper.UpdateDynamicFacetCollectionProperty(listItem, item);
			using (selma.Get<IGrantAdditionalPermissionsInScope>((object)new
			{
				underlying = Selma.F<GrantAdditionalPermissionsInScope>((Func<GrantAdditionalPermissionsInScope>)(() => new GrantAdditionalPermissionsInScope((SPBasePermissions)2048)))
			}))
			{
				listItem.UpdateItem();
			}
			Item val = new Item();
			itemHydrator.Hydrate(val, listItem, (ODataQueryOptions)(object)queryOptions);
			return Task.FromResult<WriteResult<Item>>(new WriteResult<Item>(val, (WriteOperationType)1));
		}
		ISPFileOrFolder iSPFileOrFolder = null;
		WriteOperationType operationPerformed = (WriteOperationType)1;
		if (item.Content != null)
		{
			if (item.Folder != null)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "You cannot add content to a folder")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794592u));
			}
			try
			{
				iSPFileOrFolder = resourceHandle.GetFileOrFolder();
			}
			catch (ItemNotFoundVroomException)
			{
			}
			if (iSPFileOrFolder is ISPFolder)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "You cannot add content to a folder")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794593u));
			}
			iSPFileOrFolder = CreateOrUpdateItemContentInternal(ref resourceHandle, item.Content, preconditions, writeArguments, out operationPerformed, iSPFileOrFolder as ISPFile);
			if ((int)operationPerformed == 0)
			{
				writeArguments.NameConflictBehavior = (WriteBehavior)3;
			}
		}
		else
		{
			try
			{
				iSPFileOrFolder = resourceHandle.GetFileOrFolder();
				if ((int)writeArguments.NameConflictBehavior == 1)
				{
					throw ExceptionExtensions.ID<NameAlreadyExistsVroomException>(new NameAlreadyExistsVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(36794594u));
				}
				if (((ODataQueryOptions)queryOptions).Request.Method == HttpMethod.Put || ((ODataQueryOptions)queryOptions).Request.Method == HttpMethod.Post)
				{
					if ((int)writeArguments.NameConflictBehavior == 2)
					{
						throw ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(36975305u));
					}
					if ((int)writeArguments.NameConflictBehavior == 3)
					{
						throw ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Replace is not allowed when doing PUT or POST"), TaggingUtilities.ReserveTag(36975306u));
					}
				}
			}
			catch (ItemNotFoundVroomException)
			{
				if (item.Folder == null)
				{
					if (((ODataQueryOptions)queryOptions).Request.Method == PatchMethod)
					{
						throw;
					}
					throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "You must provide a folder facet when creating a folder")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794595u));
				}
				operationPerformed = (WriteOperationType)0;
				string text = item.Name;
				if (string.IsNullOrEmpty(text))
				{
					if (string.IsNullOrEmpty(resourceHandle.ItemKey.RelativePath))
					{
						throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "You cannot create a folder without a name")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794624u));
					}
					text = resourceHandle.ItemKey.Filename;
				}
				ISPFolder parentFolder = resourceHandle.GetParentFolder(createIfNotExist: true);
				string validFileName = FileNameHelper.GetValidFileName(((int)writeArguments.NameConflictBehavior == 2) ? parentFolder.GetUniqueFileName(text) : text, resourceHandle.GetWeb());
				if (!validFileName.Equals(text))
				{
					resourceHandle = resourceHandle.ForItemKey(resourceHandle.ItemKey.GetParentItemKey());
					resourceHandle.ItemKey.ChildKey = new ChildKey(validFileName);
				}
				iSPFileOrFolder = parentFolder.SubFolders.Add(validFileName);
			}
			if (iSPFileOrFolder == null)
			{
				throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Unable to get the file or folder"), TaggingUtilities.ReserveTag(36794625u));
			}
			preconditions.Validate((IAmPreconditioned)(((int)operationPerformed == 1) ? iSPFileOrFolder : null));
		}
		ISPListItem listItem2 = resourceHandle.GetListItem(queryOptions);
		if (((ODataQueryOptions)queryOptions).Request.Method == PatchMethod && (item.ParentReference != null || !string.IsNullOrEmpty(item.Name)))
		{
			IEnumerable<PreferHeaderValue> enumerable = default(IEnumerable<PreferHeaderValue>);
			bool flag = HttpRequestHeadersExtensions.TryGetPreferHeaderValues(((ODataQueryOptions)queryOptions).Request.Headers, "respond-async", ref enumerable);
			DriveKey targetDriveKey = resourceHandle.DriveKey;
			ISPWeb iSPWeb = resourceHandle.GetWeb();
			string text2 = ((iSPFileOrFolder is ISPFile iSPFile) ? iSPFile.FullUrl : iSPWeb.GetFullUrlFromUrl(iSPFileOrFolder.ServerRelativePath.DecodedUrl));
			string text3 = text2.Substring(0, text2.LastIndexOf('/'));
			string text4 = text3;
			string text5 = item.Name ?? iSPFileOrFolder.Name;
			ISPList list2;
			string text7;
			if (item.ParentReference != null)
			{
				SharepointIdFacet sharepointIdFacet = null;
				if (((VroomObject)item.ParentReference).DynamicProperties.TryGetValue("sharepointIds", out var value))
				{
					sharepointIdFacet = value as SharepointIdFacet;
				}
				string text6 = null;
				Guid guid = Guid.Empty;
				if (sharepointIdFacet != null)
				{
					if (!string.IsNullOrEmpty(item.ParentReference.Id) || !string.IsNullOrEmpty(item.ParentReference.Path) || !string.IsNullOrEmpty(item.ParentReference.DriveId))
					{
						throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "If sharepointIds is provided in the parent reference, no other values can be provided")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794626u));
					}
					bool flag2 = false;
					Guid guid2 = Guid.Empty;
					if (sharepointIdFacet.SiteId != null)
					{
						guid2 = Guid.Parse(sharepointIdFacet.SiteId);
						if (guid2 != resourceHandle.DriveKey.SiteKey.SiteId && !flag)
						{
							throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Moving cross site is not supported without the respond-async prefer header")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794627u));
						}
						flag2 = true;
					}
					Guid guid3 = Guid.Empty;
					if (sharepointIdFacet.WebId != null)
					{
						guid3 = Guid.Parse(sharepointIdFacet.WebId);
						if (guid3 != resourceHandle.DriveKey.SiteKey.WebId && !flag)
						{
							throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Moving cross site is not supported without the respond-async prefer header")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794628u));
						}
						flag2 = true;
					}
					else if (flag2)
					{
						throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "If SiteId is provided, WebId must be provided.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794629u));
					}
					Guid guid4 = Guid.Empty;
					if (sharepointIdFacet.ListId != null)
					{
						guid4 = Guid.Parse(sharepointIdFacet.ListId);
						flag2 = true;
					}
					else if (flag2)
					{
						throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "If SiteId and WebId are provided, ListId must be provided.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794630u));
					}
					if (flag2)
					{
						targetDriveKey = new DriveKey((guid2 != Guid.Empty) ? guid2 : targetDriveKey.SiteKey.SiteId, (guid3 != Guid.Empty) ? guid3 : targetDriveKey.SiteKey.WebId, (guid4 != Guid.Empty) ? guid4 : targetDriveKey.ListKey.ListId);
					}
					if (sharepointIdFacet.ListItemUniqueId != null)
					{
						guid = Guid.Parse(sharepointIdFacet.ListItemUniqueId);
					}
					else if (flag2)
					{
						throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "If SiteId, WebId, and ListId are provided, ListItemUniqueId must be provided.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794631u));
					}
				}
				else
				{
					if (!string.IsNullOrEmpty(item.ParentReference.Path))
					{
						if (!string.IsNullOrEmpty(item.ParentReference.DriveId) || !string.IsNullOrEmpty(item.ParentReference.Id))
						{
							throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "If path is provided in the parent reference, no other values can be provided")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794632u));
						}
						text6 = VroomUrlBuilder.ConvertAbsolutePathToSPPath(item.ParentReference.Path, out var driveId, out var itemId);
						if (driveId.Equals("drive", StringComparison.OrdinalIgnoreCase))
						{
							throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The provided parent reference path must explicitly specify a drive ID")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794633u));
						}
						item.ParentReference.DriveId = driveId;
						item.ParentReference.Id = itemId;
					}
					if (!string.IsNullOrEmpty(item.ParentReference.DriveId))
					{
						if (string.IsNullOrEmpty(item.ParentReference.Id) && string.IsNullOrEmpty(text6))
						{
							throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "You must provide a parent folder ID if a drive ID is provided")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794634u));
						}
						DriveKey driveKey = driveKeySerializer.Deserialize(item.ParentReference.DriveId);
						if (targetDriveKey.SiteKey.SiteId != driveKey.SiteKey.SiteId || targetDriveKey.SiteKey.WebId != driveKey.SiteKey.WebId || targetDriveKey.ListKey.ListId != driveKey.ListKey.ListId)
						{
							targetDriveKey = driveKey;
						}
					}
					if (!string.IsNullOrEmpty(item.ParentReference.Id))
					{
						ItemKey itemKey = itemKeySerializer.Deserialize(item.ParentReference.Id, targetDriveKey);
						if (itemKey == null)
						{
							throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The provided parent folder ID is invalid")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794635u));
						}
						guid = itemKey.ItemId;
					}
				}
				if (resourceHandle.DriveKey != targetDriveKey)
				{
					ISPSite iSPSite = resourceHandle.GetSite();
					if (iSPSite.Id != targetDriveKey.SiteKey.SiteId)
					{
						iSPSite = selma.Get<ISPSite>((object)new
						{
							underlying = MultiGeoHelper.Open(() => new SPSite(targetDriveKey.SiteKey.SiteId), targetDriveKey.SiteKey.SiteId)
						});
					}
					ISPWeb iSPWeb2 = resourceHandle.GetWeb();
					if (iSPWeb2.Id != targetDriveKey.SiteKey.WebId)
					{
						iSPWeb2 = iSPSite.OpenWeb(targetDriveKey.SiteKey.WebId);
					}
					list2 = iSPWeb2.Lists.GetList(targetDriveKey.ListKey.ListId, fetchMetadata: false);
					iSPWeb = iSPWeb2;
				}
				else
				{
					list2 = resourceHandle.GetList();
				}
				if (guid == Guid.Empty)
				{
					throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Neither the targetParentUniqueId nor the targetParentPath were provided"), TaggingUtilities.ReserveTag(36794636u));
				}
				text7 = ((guid == VroomSPConstants.RootFolderId) ? list2.RootFolder.ServerRelativeUrl : iSPWeb.GetServerRelativeUrlFromUniqueId(guid));
				if (!string.IsNullOrEmpty(text6))
				{
					text7 = SPUrlUtility.CombineUrl(text7, text6);
				}
				text4 = iSPWeb.GetFullUrlFromUrl(text7);
			}
			else
			{
				text7 = iSPFileOrFolder.ServerRelativePath.DecodedUrl;
				list2 = resourceHandle.GetList();
			}
			string targetUrl = SPUtility.ConcatUrls(text4, text5);
			if (!targetUrl.Equals(text2, StringComparison.Ordinal))
			{
				if ((int)writeArguments.NameConflictBehavior == 2)
				{
					ISPFolder iSPFolder;
					if (text3.Equals(text4, StringComparison.Ordinal))
					{
						if (iSPFileOrFolder == null)
						{
							throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Unable to get the file or folder to patch"), TaggingUtilities.ReserveTag(36794637u));
						}
						iSPFolder = iSPFileOrFolder.ParentFolder;
					}
					else
					{
						iSPFolder = iSPWeb.GetFolder(SPResourcePath.FromDecodedUrl(text4));
					}
					text5 = FileNameHelper.GetValidFileName(iSPFolder.GetUniqueFileName(text5), resourceHandle.GetWeb());
					targetUrl = SPUtility.ConcatUrls(text4, text5);
				}
				ISPResourcePath targetPath = selma.Get<ISPResourcePath>((object)new
				{
					underlying = Selma.F<SPResourcePath>((Func<SPResourcePath>)(() => SPResourcePath.FromDecodedUrl(targetUrl)))
				});
				if (!targetUrl.StartsWith(list2.Url))
				{
					throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Target url does not start with the targetList url"), TaggingUtilities.ReserveTag(36794638u));
				}
				IMoveCopyHelper moveCopyHelper = selma.Get<IMoveCopyHelper>(flag ? null : "SynchronousMoveCopyHelper");
				MoveCopyJobId moveCopyJobId = moveCopyHelper.Move(listItem2, targetDriveKey, targetPath, (int)writeArguments.NameConflictBehavior == 3);
				if (moveCopyJobId != null)
				{
					UriBuilder uriBuilder = VroomUrlBuilder.BuildOperationUrlForMoveCopyRedirect(resourceHandle.GetWeb(), resourceHandle.DriveKey, moveCopyJobId.JobId, moveCopyJobId.GenerateContext(), iSPWeb, list2, targetDriveKey, text7, driveKeySerializer, featureHelper);
					throw new AcceptedVroomException(uriBuilder.Uri);
				}
				resourceHandle = resourceHandle.ForItemKey(new ItemKey(iSPFileOrFolder.UniqueId));
				listItem2 = resourceHandle.GetListItem(queryOptions);
			}
		}
		if (item.FileSystemInfo != null)
		{
			DateTime createdDateTime = (item.FileSystemInfo.CreatedDateTime.HasValue ? item.FileSystemInfo.CreatedDateTime.Value.UtcDateTime : DateTime.MinValue);
			DateTime lastModifiedDateTime = (item.FileSystemInfo.LastModifiedDateTime.HasValue ? item.FileSystemInfo.LastModifiedDateTime.Value.UtcDateTime : DateTime.MinValue);
			UpdateClientDateTimeValues(createdDateTime, lastModifiedDateTime, iSPFileOrFolder);
		}
		if (VroomSPConstants.FirstPartyApplications.OneNote.Contains(appRequestContext.ClientId) && item.Package != null)
		{
			if (item.Package.Type != "oneNote")
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Package type can only be set to oneNote")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36487264u));
			}
			listItem2.ProgId = "OneNote.Notebook";
		}
		if (!featureHelper.IsKilled(VroomSPConstants.KillSwitches.ResolveUserIdForItemsKillSwitch, "20180401", "ResolveUserIdForItemsKillSwitch"))
		{
			userProfileProvider.RegisterForDirectoryIdResolution(listItem2, (ODataQueryOptions)(object)queryOptions);
			userProfileProvider.ResolveDirectoryIds();
		}
		Item val2 = new Item();
		itemHydrator.Hydrate(val2, listItem2, (ODataQueryOptions)(object)queryOptions);
		WriteResult<Item> result = new WriteResult<Item>(val2, operationPerformed);
		return Task.FromResult<WriteResult<Item>>(result);
	}

	protected override Task DeleteItemAsync(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions, IPreconditions preconditions)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		if (resourceHandle.ItemKey.IsRoot)
		{
			throw FluentExtensions.ExposeMessageToPublic<NotAllowedVroomException>(new NotAllowedVroomException((ErrorType)0, "You cannot delete the root folder")).ID<NotAllowedVroomException>(TaggingUtilities.ReserveTag(36794639u));
		}
		ISPFileOrFolder fileOrFolder = resourceHandle.GetFileOrFolder();
		preconditions.Validate((IAmPreconditioned)fileOrFolder);
		if (fileOrFolder is ISPFile iSPFile)
		{
			iSPFile.Delete(preconditions.GetIfMatchETag());
		}
		else if (fileOrFolder is ISPFolder iSPFolder)
		{
			iSPFolder.Delete();
		}
		return Task.FromResult(0);
	}

	private ISPFile CreateOrUpdateItemContentInternal(ref ResourceHandle resourceHandle, Stream contentStream, IPreconditions preconditions, WriteArguments writeArguments, out WriteOperationType operationPerformed, ISPFile fileToUse = null)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected I4, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Invalid comparison between Unknown and I4
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Invalid comparison between Unknown and I4
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Expected O, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected O, but got Unknown
		if (contentStream == null)
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "You cannot create or update the specified file without content")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794640u));
		}
		StreamHelper.ValidateStreamLength(contentStream);
		ISPFileOrFolder iSPFileOrFolder = fileToUse;
		if (iSPFileOrFolder == null)
		{
			try
			{
				iSPFileOrFolder = resourceHandle.GetFileOrFolder();
			}
			catch (ItemNotFoundVroomException)
			{
			}
		}
		bool flag = true;
		ISPFile iSPFile = iSPFileOrFolder as ISPFile;
		ISPFolder iSPFolder = iSPFileOrFolder as ISPFolder;
		bool flag2 = iSPFile?.Exists ?? false;
		bool flag3 = iSPFolder?.Exists ?? false;
		if (flag2 || flag3)
		{
			if ((int)writeArguments.NameConflictBehavior == 1)
			{
				throw ExceptionExtensions.ID<NameAlreadyExistsVroomException>(new NameAlreadyExistsVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(36794641u));
			}
			preconditions.Validate((IAmPreconditioned)iSPFileOrFolder);
			if (flag2)
			{
				WriteBehavior nameConflictBehavior = writeArguments.NameConflictBehavior;
				switch (nameConflictBehavior - 2)
				{
				case 1:
					flag = false;
					iSPFile.SaveBinary(contentStream);
					break;
				default:
					throw ExceptionExtensions.ID<NameAlreadyExistsVroomException>(new NameAlreadyExistsVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(34928321u));
				case 0:
					break;
				}
			}
			else if (flag3 && (int)writeArguments.NameConflictBehavior != 2)
			{
				throw ExceptionExtensions.ID<NameAlreadyExistsVroomException>(new NameAlreadyExistsVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(36794642u));
			}
		}
		else
		{
			preconditions.Validate((IAmPreconditioned)null);
		}
		if (!flag)
		{
			operationPerformed = (WriteOperationType)1;
			return iSPFile;
		}
		operationPerformed = (WriteOperationType)0;
		if (string.IsNullOrEmpty(resourceHandle.ItemKey.Filename))
		{
			throw ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(34928322u));
		}
		ISPFolder parentFolder;
		if ((flag2 || flag3) && (int)writeArguments.NameConflictBehavior == 2)
		{
			parentFolder = iSPFileOrFolder.ParentFolder;
			string uniqueFileName = parentFolder.GetUniqueFileName(iSPFileOrFolder.Name);
			resourceHandle = resourceHandle.ForItemKey(new ItemKey(parentFolder.UniqueId)
			{
				ChildKey = new ChildKey(uniqueFileName)
			});
		}
		else
		{
			parentFolder = resourceHandle.GetParentFolder(createIfNotExist: true);
		}
		string fileName = FileNameHelper.GetValidFileName(resourceHandle.ItemKey.Filename, resourceHandle.GetWeb());
		if (fileName.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
		{
			string text = (parentFolder.CheckPermissions((SPBasePermissions)4) ? "FullControlPermissions" : string.Empty);
			using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope(text))
			{
				SPSite val = new SPSite(resourceHandle.DriveKey.SiteKey.SiteId);
				try
				{
					SPWeb val2 = val.OpenWeb(resourceHandle.DriveKey.SiteKey.WebId);
					try
					{
						SPFolder elevatedParentFolder = val2.GetFolder(parentFolder.UniqueId);
						return Selma.Get<ISPFile>((object)new
						{
							underlying = Selma.F<SPFile>((Func<SPFile>)delegate
							{
								//IL_0026: Unknown result type (might be due to invalid IL or missing references)
								//IL_002c: Expected O, but got Unknown
								SPFileCollection files2 = elevatedParentFolder.Files;
								SPResourcePath obj = SPResourcePath.FromDecodedUrl(fileName);
								Stream stream = contentStream;
								SPFileCollectionAddParameters val4 = new SPFileCollectionAddParameters();
								val4.Overwrite = true;
								return files2.Add(obj, stream, val4);
							})
						});
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		ISPFileCollection files = parentFolder.Files;
		SPResourcePath filePath = SPResourcePath.FromDecodedUrl(fileName);
		Stream contentStream2 = contentStream;
		SPFileCollectionAddParameters val3 = new SPFileCollectionAddParameters();
		val3.Overwrite = true;
		return files.Add(filePath, contentStream2, val3);
	}

	private static void UpdateClientDateTimeValues(DateTime createdDateTime, DateTime lastModifiedDateTime, ISPFileOrFolder fileOrFolder, bool suppressVersion = false)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		if (createdDateTime == DateTime.MinValue && lastModifiedDateTime == DateTime.MinValue)
		{
			return;
		}
		if (fileOrFolder is ISPFile iSPFile)
		{
			SPFileUpdateInformation val = new SPFileUpdateInformation();
			val.UpdateNoVersion = suppressVersion;
			SPFileUpdateInformation val2 = val;
			if (createdDateTime != DateTime.MinValue)
			{
				val2.UseIncomingCreatedTime = true;
				iSPFile.Properties["vti_timecreated"] = createdDateTime;
			}
			if (lastModifiedDateTime != DateTime.MinValue)
			{
				val2.UseIncomingLastModifiedTime = true;
				iSPFile.Properties["vti_timelastmodified"] = lastModifiedDateTime;
			}
			iSPFile.Properties.Remove("CreatedDateTime_Client");
			iSPFile.Properties.Remove("LastModifiedDateTime_Client");
			iSPFile.UpdateFile(val2);
		}
		if (fileOrFolder is ISPFolder iSPFolder)
		{
			SPFolderUpdateInformation val3 = new SPFolderUpdateInformation();
			val3.UpdateNoVersion = suppressVersion;
			SPFolderUpdateInformation val4 = val3;
			if (createdDateTime != DateTime.MinValue)
			{
				val4.UseIncomingCreatedTime = true;
				iSPFolder.Properties["vti_timecreated"] = createdDateTime;
				val4.UseIncomingLastModifiedTime = true;
				iSPFolder.Properties["vti_timelastmodified"] = ((IHaveModifiedDateTime)iSPFolder).LastModifiedDateTime;
			}
			if (lastModifiedDateTime != DateTime.MinValue)
			{
				val4.UseIncomingLastModifiedTime = true;
				iSPFolder.Properties["vti_timelastmodified"] = lastModifiedDateTime;
			}
			iSPFolder.UpdateFolder(val4);
		}
	}
}
