using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.OData.Query;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.ModelBinders;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Providers;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models;

internal class ResourceHandle : IResourceHandle
{
	internal const string SelmaKey = "ResourceHandle";

	private static readonly Guid GetFolderKillswitch = new Guid("8D195625-3E99-4907-A6DC-2D969935F1CF");

	private readonly ISelma selma;

	private readonly ICamlQueryProvider camlQueryProvider;

	private readonly ISPAlternateUrl spAlternateUrl;

	private readonly IFeatureHelper featureHelper;

	private readonly ITracer tracer;

	private static readonly Guid NewParentFolderKillswitch = new Guid("928A1896-2114-485B-8160-21F71C8FD4CF");

	IDriveKey IResourceHandle.DriveKey { get; set; }

	IItemKey IResourceHandle.ItemKey { get; set; }

	[BindChildModel("listItemKey")]
	public ListItemKey ListItemKey { get; set; }

	public DriveKey DriveKey
	{
		get
		{
			return ((IResourceHandle)this).DriveKey as DriveKey;
		}
		set
		{
			((IResourceHandle)this).DriveKey = (IDriveKey)(object)value;
		}
	}

	public ItemKey ItemKey
	{
		get
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected O, but got Unknown
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected O, but got Unknown
			if (!(((IResourceHandle)this).ItemKey is ItemKey itemKey))
			{
				return null;
			}
			if (itemKey.ItemId != Guid.Empty)
			{
				return itemKey;
			}
			if (itemKey.SpecialKey == null)
			{
				throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Both the item id and the special key were not populated in the ItemKey"), TaggingUtilities.ReserveTag(25744729u));
			}
			SpecialFolderHelper.SpecialFolderDescriptor specialFolderDescriptor = SpecialFolderHelper.Parse(itemKey.SpecialKey.SpecialValue, ignoreCase: true);
			ISPList list = GetList();
			if (!specialFolderDescriptor.TryGetSpecialFolderId(list, out var specialFolderId))
			{
				string specialFolderUrl = specialFolderDescriptor.GetSpecialFolderUrl(list);
				SPFolder val = new SPFolder(SPWrapperBase<SPWeb>.Unwrap(list.Web), specialFolderUrl);
				specialFolderId = val.UniqueId;
			}
			itemKey.ItemId = specialFolderId;
			return itemKey;
		}
		set
		{
			((IResourceHandle)this).ItemKey = (IItemKey)(object)value;
		}
	}

	public ResourceHandle(ISelma selma, ICamlQueryProvider camlQueryProvider, ISPAlternateUrl spAlternateUrl, IFeatureHelper featureHelper, ITracer tracer)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		ObjectExtensions.ThrowIfArgumentNull((object)camlQueryProvider, "camlQueryProvider");
		ObjectExtensions.ThrowIfArgumentNull((object)spAlternateUrl, "spAlternateUrl");
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		ObjectExtensions.ThrowIfArgumentNull((object)tracer, "tracer");
		this.selma = selma;
		this.camlQueryProvider = camlQueryProvider;
		this.spAlternateUrl = spAlternateUrl;
		this.featureHelper = featureHelper;
		this.tracer = tracer;
	}

	internal ResourceHandle ForItemKey(ItemKey itemKey)
	{
		ResourceHandle resourceHandle = new ResourceHandle(selma, camlQueryProvider, spAlternateUrl, featureHelper, tracer);
		resourceHandle.DriveKey = DriveKey;
		resourceHandle.ItemKey = itemKey;
		return resourceHandle;
	}

	internal ISPSite GetSite(string name = "ResourceHandle")
	{
		return selma.Get<ISPSite>(name, (object)new
		{
			underlying = Selma.F<SPSite>((Func<SPSite>)GetSiteForResourceHandle)
		});
	}

	private SPSite GetSiteForResourceHandle()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (DriveKey == null)
		{
			throw FluentExtensions.ExposeMessageToPublic<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, "The drive was not found for the current context.")).ID<ItemNotFoundVroomException>(TaggingUtilities.ReserveTag(36444188u));
		}
		Guid siteId = DriveKey.SiteKey.SiteId;
		SPSite val = ((siteId == VroomSPConstants.RootSiteId) ? MultiGeoHelper.Open(() => new SPSite(SPFarm.Local, spAlternateUrl.ContextUri, true), spAlternateUrl.ContextUri)() : MultiGeoHelper.Open(() => new SPSite(siteId), siteId)());
		if (DriveKey.SiteKey.PathKey != null)
		{
			Guid webId = DriveKey.SiteKey.WebId;
			SPWeb val2 = ((webId == VroomSPConstants.RootWebId) ? val.OpenWeb() : val.OpenWeb(webId));
			string siteUrl = val2.Url.TrimEnd('/') + "/" + DriveKey.SiteKey.PathKey.PathValue.TrimStart('/');
			val2.Dispose();
			val.Dispose();
			val = MultiGeoHelper.Open(() => new SPSite(siteUrl), siteUrl)();
			selma.Get<ISPWeb>("ResourceHandle", (object)new
			{
				underlying = val.OpenWeb()
			});
		}
		return val;
	}

	internal ISPWeb GetWeb()
	{
		ISPSite site = GetSite();
		return site.OpenWeb(DriveKey.SiteKey.WebId, "ResourceHandle");
	}

	internal ISPList GetList(bool fetchMetadata = false)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		ISPWeb web = GetWeb();
		ISPList iSPList = ((!(DriveKey.ListKey.ListId == VroomSPConstants.DefaultDocumentLibraryListId) && !(DriveKey.ListKey.ListId == VroomSPConstants.MySiteDefaultListId)) ? ((DriveKey.ListKey.ListId != Guid.Empty) ? web.Lists.GetList(DriveKey.ListKey.ListId, fetchMetadata) : web.Lists.GetListByName(DriveKey.ListKey.ListTitle, shouldThrowIfNotFound: false)) : web.GetDefaultDocumentLibrary());
		if (iSPList == null)
		{
			throw FluentExtensions.ExposeMessageToPublic<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, "The specified list was not found")).ID<ItemNotFoundVroomException>(TaggingUtilities.ReserveTag(36227021u));
		}
		GetSite().SetListForElevationCheck(iSPList);
		return iSPList;
	}

	internal ISPFolder GetFolder()
	{
		if (ItemKey == null)
		{
			return null;
		}
		ISPWeb web = GetWeb();
		string text;
		if (ItemKey.ItemId == VroomSPConstants.RootFolderId)
		{
			ISPFolder rootFolder = GetList().RootFolder;
			if (ItemKey.IsRoot)
			{
				return rootFolder;
			}
			text = rootFolder.ServerRelativeUrl;
		}
		else
		{
			if (string.IsNullOrEmpty(ItemKey.RelativePath))
			{
				return web.GetFolder(ItemKey.ItemId);
			}
			text = web.GetServerRelativeUrlFromUniqueId(ItemKey.ItemId);
		}
		if (!string.IsNullOrEmpty(ItemKey.RelativePath))
		{
			text = SPUtility.ConcatUrls(text, ItemKey.RelativePath);
		}
		return web.GetFolder(SPResourcePath.FromDecodedUrl(text));
	}

	internal ISPFileOrFolder GetFileOrFolder()
	{
		if (ItemKey == null)
		{
			return null;
		}
		ISPWeb web = GetWeb();
		string text;
		if (ItemKey.ItemId == VroomSPConstants.RootFolderId)
		{
			ISPFolder rootFolder = GetList().RootFolder;
			if (ItemKey.IsRoot)
			{
				return rootFolder;
			}
			text = rootFolder.ServerRelativeUrl;
		}
		else
		{
			text = web.GetServerRelativeUrlFromUniqueId(ItemKey.ItemId);
		}
		if (!string.IsNullOrEmpty(ItemKey.RelativePath))
		{
			text = SPUtility.ConcatUrls(text, ItemKey.RelativePath);
		}
		return web.GetFileOrFolder(text);
	}

	internal ISPFolder GetParentFolder(bool createIfNotExist)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		if (!featureHelper.IsKilled(NewParentFolderKillswitch, "04/10/2018", "NewParentFolderKillswitch"))
		{
			if (ItemKey.IsRoot)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Cannot get the parent folder of the root folder")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794587u));
			}
			if (!string.IsNullOrEmpty(ItemKey.RelativePath))
			{
				ItemKey parentItemKey = ItemKey.GetParentItemKey();
				if (parentItemKey.IsRoot)
				{
					return GetList().RootFolder;
				}
			}
			ISPWeb web = GetWeb();
			string text = ((ItemKey.ItemId == VroomSPConstants.RootFolderId) ? GetList().RootFolder.ServerRelativeUrl : web.GetServerRelativeUrlFromUniqueId(ItemKey.ItemId));
			if (string.IsNullOrEmpty(text))
			{
				throw ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(36794588u));
			}
			if (string.IsNullOrEmpty(ItemKey.RelativePath))
			{
				int length;
				if ((length = text.LastIndexOf('/')) < 0)
				{
					throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Cannot get the parent folder of the root folder"), TaggingUtilities.ReserveTag(36794589u));
				}
				string text2 = text.Substring(0, length);
				return web.GetFolder(SPResourcePath.FromDecodedUrl(text2));
			}
			ISPFolder folder = web.GetFolder(SPResourcePath.FromDecodedUrl(text));
			if (!folder.Exists)
			{
				throw ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(34928290u));
			}
			string[] array = ItemKey.RelativePath.Split('/');
			IEnumerable<string> relativeFolderPath = array.Take(array.Length - 1);
			return InternalGetParentFolder(createIfNotExist, folder, relativeFolderPath);
		}
		if (string.IsNullOrEmpty(ItemKey.RelativePath))
		{
			if (ItemKey.IsRoot)
			{
				throw new ArgumentException("Cannot get the parent folder of the root folder");
			}
			ISPListItem listItem = GetListItem((IEnumerable<string>)new string[1] { "URL" });
			int length2;
			if ((length2 = listItem.Url.LastIndexOf('/')) < 0)
			{
				throw new ArgumentException("Cannot get the parent folder of the root folder");
			}
			ISPWeb web2 = GetWeb();
			string text3 = null;
			text3 = ((!featureHelper.IsKilled(VroomSPConstants.KillSwitches.UseSPResourcePathForUrls, "20180321", "UseSPResourcePathForUrls")) ? SPUrlUtility.CombineUrl(web2.Path.ToUri().AbsoluteUri, listItem.Url.Substring(0, length2)) : SPUrlUtility.CombineUrl(web2.Url, listItem.Url.Substring(0, length2)));
			return web2.GetFolder(SPResourcePath.FromDecodedUrl(text3));
		}
		ResourceHandle resourceHandle = ForItemKey(new ItemKey(ItemKey.ItemId));
		ISPFolder folder2 = resourceHandle.GetFolder();
		if (!folder2.Exists)
		{
			throw ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(36794590u));
		}
		string[] array2 = ItemKey.RelativePath.Split('/');
		IEnumerable<string> relativeFolderPath2 = array2.Take(array2.Length - 1);
		return InternalGetParentFolder(createIfNotExist, folder2, relativeFolderPath2);
	}

	internal ISPListItem GetListItem(IEnumerable<string> viewFields)
	{
		if (ItemKey == null)
		{
			return null;
		}
		if (ItemKey.IsRoot)
		{
			GetWeb().IncludeStorageMetrics = true;
			ISPFolder folder = GetFolder();
			return folder.Item;
		}
		ISPQuery query = camlQueryProvider.BuildQuery(this, viewFields);
		return GetList().GetItem(query);
	}

	internal ISPListItem GetListItem(ODataQueryOptions<Item> queryOptions)
	{
		if (ItemKey == null)
		{
			return null;
		}
		if (ItemKey.IsRoot)
		{
			GetWeb().IncludeStorageMetrics = true;
			ISPFolder folder = GetFolder();
			return folder.Item;
		}
		ISPQuery query = camlQueryProvider.BuildQuery(this, queryOptions);
		ISPList list = GetList();
		return list.GetItem(query);
	}

	internal ISPFile GetFile()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (ItemKey.IsRoot)
		{
			throw ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)1, "The root folder is an SPFolder, not an SPFile."), TaggingUtilities.ReserveTag(26007491u));
		}
		ISPWeb web = GetWeb();
		tracer.Report("ResourceHandle:: Getting file").ID(TaggingUtilities.ReserveTag(36282562u));
		if (string.IsNullOrEmpty(ItemKey.RelativePath))
		{
			return web.GetFile(ItemKey.ItemId);
		}
		string arg = ((ItemKey.ItemId == VroomSPConstants.RootFolderId) ? GetList().RootFolder.ServerRelativeUrl : web.GetServerRelativeUrlFromUniqueId(ItemKey.ItemId));
		return web.GetFile($"{arg}/{ItemKey.RelativePath}");
	}

	internal IEnumerable<ISPListItem> GetChildren(ODataQueryOptions<Item> queryOptions)
	{
		ISPQuery query = camlQueryProvider.BuildQueryForChildren(this, queryOptions);
		return GetList().GetItems(query, (ODataQueryOptions)(object)queryOptions);
	}

	internal ResourceHandle GetParentResourceHandle()
	{
		IResourceHandle val = (IResourceHandle)(object)new ResourceHandle(selma, camlQueryProvider, spAlternateUrl, featureHelper, tracer);
		val.DriveKey = (IDriveKey)(object)DriveKey;
		val.ItemKey = (IItemKey)(object)ItemKey.GetParentItemKey();
		return (ResourceHandle)(object)val;
	}

	private ISPFolder InternalGetParentFolder(bool createIfNotExist, ISPFolder knownParent, IEnumerable<string> relativeFolderPath)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		if (!knownParent.Exists)
		{
			throw new ArgumentException("The parent does not exist", "knownParent");
		}
		string[] array = relativeFolderPath.ToArray();
		if (array.Length == 0)
		{
			return knownParent;
		}
		string text = SPUrlUtility.CombineUrl(knownParent.ServerRelativeUrl, string.Join("/", array));
		ISPFolder folder = GetWeb().GetFolder(SPResourcePath.FromDecodedUrl(text));
		if (folder.Exists)
		{
			return folder;
		}
		if (!createIfNotExist)
		{
			throw new ArgumentException("The specified parent folder does not exist");
		}
		string text2 = array.Last();
		if (string.IsNullOrEmpty(text2))
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The provided path contains an empty segment")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(34928291u));
		}
		if (array.Length == 1)
		{
			return knownParent.SubFolders.Add(text2);
		}
		folder = InternalGetParentFolder(createIfNotExist, knownParent, array.Take(array.Length - 1));
		return folder.SubFolders.Add(text2);
	}
}
