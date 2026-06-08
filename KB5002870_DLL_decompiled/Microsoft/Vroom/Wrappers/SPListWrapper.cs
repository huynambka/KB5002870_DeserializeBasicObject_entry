using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.OData.Query;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using OneDrive.DotNetUtilities.Extensions;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPList))]
internal class SPListWrapper : SPWrapperBase<SPList>, ISPList
{
	private readonly IFeatureHelper featureHelper;

	private readonly ISelma selma;

	private readonly Tracer tracer;

	private static readonly Guid DoNotUseIsSystemKillSwitch = Guid.Parse("4cb5f4f7-aea3-47f8-b8e2-18e85d5973d7");

	public string BaseTemplate => Get((SPList x) => ((object)x.BaseTemplate).ToString(), "BaseTemplate");

	public bool ContentTypesEnabled => Get<bool>(null, "ContentTypesEnabled");

	public DateTimeOffset? Created => Get((SPList list) => DateTime.SpecifyKind(list.Created, DateTimeKind.Utc), "Created");

	public ISPUser Creator => GetExpensive((SPList list) => Web.GetUserFromLookupId(list.AuthorLookupId), 1, "Creator");

	public string Description => Get<string>(null, "Description");

	public string ETag => Get((SPList list) => list.ID.ToString() + "," + list.Version, "ETag");

	public bool Hidden => Get<bool>(null, "Hidden");

	public bool IsPersonalSite => Web.WebTemplateId == 21;

	public bool IsSystemList
	{
		get
		{
			if (!featureHelper.IsKilled(DoNotUseIsSystemKillSwitch, "20180510", "DoNotUseIsSystemKillSwitch"))
			{
				return Get(delegate(SPList list)
				{
					//IL_001d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0022: Unknown result type (might be due to invalid IL or missing references)
					//IL_006d: Unknown result type (might be due to invalid IL or missing references)
					//IL_006f: Invalid comparison between Unknown and I4
					//IL_007e: Unknown result type (might be due to invalid IL or missing references)
					string text = string.Empty;
					string item = string.Empty;
					string text2 = BaseTemplate ?? string.Empty;
					SPBaseType baseType = list.BaseType;
					ISPFolder rootFolder2 = RootFolder;
					if (rootFolder2 != null)
					{
						ISPResourcePath webRelativePath2 = rootFolder2.WebRelativePath;
						if (webRelativePath2 != null)
						{
							text = webRelativePath2.DecodedUrl;
							item = FileNameHelper.GetLastSegment(webRelativePath2);
						}
					}
					bool flag = list.ExemptFromBlockDownloadOfNonViewableFiles || list.IsCatalogLibrary;
					bool flag2 = text2.EndsWith("Catalog", StringComparison.OrdinalIgnoreCase) || ((int)baseType == 1 && VroomSPConstants.SystemDocumentLibraryWebRelativePaths.Contains(text)) || ((int)baseType == 0 && VroomSPConstants.SystemGenericListNames.Contains(item));
					if (flag2 && !flag)
					{
						tracer.Report($"Name heuristic did not match flag heuristic ({text2},{text})").ID(TaggingUtilities.ReserveTag(37245012u));
					}
					return flag || flag2;
				}, "IsSystemList");
			}
			string decodedWebRelativePath = string.Empty;
			string listName = string.Empty;
			string template = BaseTemplate ?? string.Empty;
			ISPFolder rootFolder = RootFolder;
			if (rootFolder != null)
			{
				ISPResourcePath webRelativePath = rootFolder.WebRelativePath;
				if (webRelativePath != null)
				{
					decodedWebRelativePath = webRelativePath.DecodedUrl;
					listName = FileNameHelper.GetLastSegment(webRelativePath);
				}
			}
			return GetExpensive((SPList list) => list.IsCatalogLibrary || list.IsSystemList || template.EndsWith("Catalog", StringComparison.OrdinalIgnoreCase) || (template == "documentLibrary" && VroomSPConstants.SystemDocumentLibraryWebRelativePaths.Contains(decodedWebRelativePath)) || (template == "genericList" && VroomSPConstants.SystemGenericListNames.Contains(listName)), 1, "IsSystemList");
		}
	}

	public Guid Id => Get((SPList list) => list.ID, "Id");

	public DateTimeOffset? LastItemModifiedDate => Get((SPList list) => DateTimeExtensions.EnsureKind(list.LastItemModifiedDate, DateTimeKind.Utc), "LastItemModifiedDate");

	public DateTimeOffset? Modified => Get((SPList list) => DateTime.SpecifyKind((DateTime)Properties["vti_timelastmodified"], DateTimeKind.Utc), "Modified");

	public ISPUser Modifier => GetExpensive(delegate
	{
		string text = (string)Properties["vti_modifiedby"];
		return string.IsNullOrEmpty(text) ? null : Web.GetUserFromLoginName(text);
	}, 1, "Modifier");

	public string PeekTitle => Get<string>(null, "PeekTitle");

	public Hashtable Properties => Get((SPList list) => RootFolder.Properties, "Properties");

	public ISPFolder RootFolder
	{
		get
		{
			ISPFolder wrapper = GetWrapper<ISPFolder, SPFolder>((SPList list) => list.RootFolder, null, "RootFolder");
			wrapper.ParentList = this;
			return wrapper;
		}
	}

	public Guid RootFolderUniqueId => Get<Guid>(null, "RootFolderUniqueId");

	public string Title => Get<string>(null, "Title");

	public string Url => Get(delegate(SPList list)
	{
		string text = list.ParentWeb.Site.MakeFullUrl(list.RootFolder.ServerRelativeUrl);
		if (SPUtility.NeedsClientFileRestore(text))
		{
			text = SPUtility.GetOriginalClientFilename(text, false);
		}
		return SPHttpUtility.UrlPathEncode(text, false, true, true);
	}, "Url");

	public ISPWeb Web
	{
		get
		{
			return GetWrapper<ISPWeb, SPWeb>((SPList list) => list.ParentWeb, null, "Web");
		}
		set
		{
			SetWrapper<ISPWeb, SPWeb>(value, null, null, "Web");
		}
	}

	public SPChangeToken CurrentChangeToken => Get((SPList list) => list.CurrentChangeToken, "CurrentChangeToken");

	public SPListWrapper(SPList underlying, ISelma selma, IFeatureHelper featureHelper, Tracer tracer)
		: base(underlying, selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		ObjectExtensions.ThrowIfArgumentNull((object)tracer, "tracer");
		this.featureHelper = featureHelper;
		this.selma = selma;
		this.tracer = tracer;
	}

	public bool DoesUserHavePermissions(SPBasePermissions permissions)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((SPSecurableObject)base.Underlying).DoesUserHavePermissions(permissions);
	}

	public ISPListItem GetItem(ISPQuery query)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		SPListItemCollection items = base.Underlying.GetItems(SPWrapperBase<SPQuery>.Unwrap(query));
		if (((SPBaseCollection)items).Count < 1)
		{
			throw ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(24971223u));
		}
		SPListItem val = items[0];
		if (query.ResourceHandle != null && query.ResourceHandle.ItemKey != null && query.ResourceHandle.ItemKey.RelativePath != null)
		{
			string text = val.GetValue("FileRef").ToString();
			if (!text.EndsWith(query.ResourceHandle.ItemKey.RelativePath, StringComparison.CurrentCultureIgnoreCase))
			{
				throw new ItemNotFoundVroomException((ErrorType)0, "The specified item name is incompatible with a similar name on an existing item.");
			}
		}
		ISPListItem iSPListItem = selma.Get<ISPListItem>((object)new
		{
			underlying = val
		});
		iSPListItem.ParentList = this;
		return iSPListItem;
	}

	public IEnumerable<ISPListItem> GetItems(ISPQuery query, ODataQueryOptions queryOptions)
	{
		SPListItemCollection items = base.Underlying.GetItems(SPWrapperBase<SPQuery>.Unwrap(query));
		if (queryOptions != null && items.ListItemCollectionPosition != null)
		{
			ODataQueryOptionsExtensions.SetResponseSkipToken(queryOptions, items.ListItemCollectionPosition.CreateSkipToken());
		}
		return from SPListItem item in (IEnumerable)items
			where !string.Equals("TRUE", (string)item.Properties["vti_bitsstubfile"], StringComparison.OrdinalIgnoreCase)
			select selma.Get<ISPListItem>((object)new
			{
				underlying = item
			});
	}
}
