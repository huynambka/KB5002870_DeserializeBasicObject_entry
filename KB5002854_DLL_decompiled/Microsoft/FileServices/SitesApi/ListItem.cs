using System;
using System.Collections.Generic;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "listItem", RequiredRight = ResourceRight.None, ServerTypeId = "4E4AE756-298E-48FA-85D1-7455018E998F", ClientLibraryTargets = ClientLibraryTargets.RESTful, DeleteMethodClientName = "Delete", EntityKeyPropertyNames = "Id", ETagPropertyName = "ETagWithoutQuotes", ObjectUrlPathPropertyName = "UrlPath", PatchUpdateMethodClientName = "Update")]
internal class ListItem : BaseItem, IEntityTagComparer
{
	private FieldValueSet m_cachedFieldValues;

	private AnalyticsItem m_analyticsItem;

	[ClientCallableProperty(Name = "analytics", RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true, RequiredRight = ResourceRight.None)]
	public AnalyticsItem Analytics
	{
		get
		{
			if (m_analyticsItem == null)
			{
				Dictionary<string, object> properties = new Dictionary<string, object>();
				AnalyticsHelper.InitializeProperties(ref properties, this);
				string encodedItemId = FileServiceHelper.EncodeId(new Guid(SharePointIds.SiteId), new Guid(SharePointIds.WebId), new Guid(SharePointIds.ListItemUniqueId));
				m_analyticsItem = new AnalyticsItem(string.Empty, SharePointIds.SiteId, SharePointIds.WebId, SharePointIds.ListId, encodedItemId, string.Empty, SharePointIds.TenantId, (DriveItem != null) ? DriveItem.Name : null, isSiteApi: true, List.Site.WebWrapper.TemplateId, properties, CreatedDateTime.GetValueOrDefault(), List.Site.SiteWrapper.GroupId);
			}
			return m_analyticsItem;
		}
		set
		{
			m_analyticsItem = value;
		}
	}

	[ClientCallableProperty(Name = "activities", ClientLibraryTargets = ClientLibraryTargets.RESTful, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	internal ActivityEntitySet Activities
	{
		get
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Expected O, but got Unknown
			if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomListItemActivities))
			{
				return null;
			}
			SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ListItemActivitiesMonitoringData.APIName, TaggingUtilities.ReserveTag(24381153u), TaggingUtilities.ReserveTag(24381154u), TaggingUtilities.ReserveTag(24381155u), (Enum)(object)(SPComponentId)51, (Enum)(object)(SPFeatureId)151, (Enum)(object)(SPOperationId)1230, (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				ActivityEntitySet result = null;
				try
				{
					if (ListItemWrapper is SPListItemWrapper sPListItemWrapper)
					{
						SPListItem val2 = null;
						val2 = sPListItemWrapper.WrappedListItem;
						if (val2 != null)
						{
							result = ((val2.Folder == null) ? new ActivityEntitySet(val2) : new ActivityEntitySet(val2.Folder));
							((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24381184u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ListItem.Activities: Exception while getting ListItem Activities. Exception: [{0}]", new object[1] { ex });
					Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.DriveActivitiesMonitoringData, ex, val);
					if (ex2 != null)
					{
						throw ex2;
					}
					throw;
				}
				return result;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	[ClientCallableProperty(Name = "contentType", RequiredRight = ResourceRight.None)]
	public ContentTypeFacet ContentType { get; set; }

	[ClientCallableProperty(Name = "fields", RequiredRight = ResourceRight.None, SetProperty = false)]
	public FieldValueSet Fields
	{
		get
		{
			if (m_cachedFieldValues == null)
			{
				m_cachedFieldValues = new FieldValueSet(ListItemWrapper);
			}
			return m_cachedFieldValues;
		}
	}

	[ClientCallableProperty(Name = "driveItem", RequiredRight = ResourceRight.None, SetProperty = false)]
	public FileSystemItem DriveItem
	{
		get
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Invalid comparison between Unknown and I4
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Expected O, but got Unknown
			ISPWebWrapper web = List.ListWrapper.Web;
			ISPSiteWrapper site = web.Site;
			if ((int)List.ListWrapper.BaseType != 1)
			{
				string message = "Cannot request driveItem for an item that is not in a document library";
				throw new InvalidRequestFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
			}
			Drive drive = new Drive((ISPSiteWrapper)(SPSiteWrapper)site, (ISPWebWrapper)(SPWebWrapper)web, (ISPListWrapper)(SPListWrapper)List.ListWrapper, isDefault: false);
			SPFolder spFolder = ((SPListWrapper)List.ListWrapper).WrappedList.RootFolder;
			SPListItem val = null;
			if (ListItemWrapper is SPListItemWrapper sPListItemWrapper)
			{
				val = sPListItemWrapper.WrappedListItem;
				spFolder = new SPFolder(drive.Web, FileServiceHelper.GetParentFolderUrl(val.Url), true, val.ParentUniqueId);
			}
			return new FileSystemItem(drive, ((SPListWrapper)List.ListWrapper).WrappedList, val, SharePointIds.ListItemUniqueId, ((SPListWrapper)List.ListWrapper).WrappedList.RootFolderUniqueId == ListItemWrapper.UniqueId, new ItemEntitySet(drive, ((SPListWrapper)List.ListWrapper).WrappedList, ((SPListWrapper)List.ListWrapper).WrappedList.RootFolder.ServerRelativeUrl, string.Empty, FileSystemItemIdType.CompositeId, FileSystemItem.GetFolderItemReference(drive, spFolder, site.ID, web.ID), ((SPListWrapper)List.ListWrapper).WrappedList.RootFolder));
		}
	}

	[ClientCallableProperty(Name = "versions", RequiredRight = ResourceRight.None, SetProperty = false)]
	public ListItemVersionEntitySet Versions => new ListItemVersionEntitySet(ListItemWrapper);

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "sharepointIds", RequiredRight = ResourceRight.None, SetProperty = false)]
	public SharepointIdFacet SharePointIds { get; private set; }

	public Uri UrlPath { get; private set; }

	internal string ETagWithoutQuotes
	{
		get
		{
			if (ETag != null)
			{
				return ETag.Replace("\"", "");
			}
			return null;
		}
	}

	internal List List { get; private set; }

	internal ISPListItemWrapper ListItemWrapper { get; private set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ListItem()
	{
	}

	internal ListItem(string id, string siteId, string webId, string listId, string listItemUniqueId, string listItemId, string fileName, string url, string siteUrl, DateTime lastModifiedDateTime, DateTime createdDateTime, string createdBy, string modifiedBy)
	{
		Guid siteId2 = new Guid(siteId);
		Guid webId2 = new Guid(webId);
		Guid listId2 = new Guid(listId);
		Guid listItemUniqueId2 = new Guid(listItemUniqueId);
		Id = id;
		Name = fileName;
		WebUrl = url;
		LastModifiedDateTime = lastModifiedDateTime;
		CreatedDateTime = createdDateTime;
		SharePointIds = new SharepointIdFacet(siteId2, webId2, listId2, listItemUniqueId2, listItemId, siteUrl);
		if (!string.IsNullOrEmpty(createdBy))
		{
			CreatedBy = new IdentitySet
			{
				User = new Identity
				{
					Name = createdBy
				}
			};
		}
		if (!string.IsNullOrEmpty(modifiedBy))
		{
			LastModifiedBy = new IdentitySet
			{
				User = new Identity
				{
					Name = modifiedBy
				}
			};
		}
	}

	public ListItem(List list, ISPListItemWrapper spListItemWrapper)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (spListItemWrapper == null)
		{
			throw new ArgumentNullException("spListItemWrapper");
		}
		FieldValueSet.SetAutoExpandFields();
		string contentTypeId = spListItemWrapper.ContentTypeId;
		if (contentTypeId != null)
		{
			ContentType = new ContentTypeFacet
			{
				Id = contentTypeId,
				Name = spListItemWrapper.ContentType
			};
		}
		ISPUserWrapper creator = spListItemWrapper.Creator;
		if (creator != null)
		{
			CreatedBy = new IdentitySet(creator);
		}
		CreatedDateTime = spListItemWrapper.Created;
		ETag = spListItemWrapper.ETag;
		Id = spListItemWrapper.Id.ToString();
		ISPUserWrapper modifier = spListItemWrapper.Modifier;
		if (modifier != null)
		{
			LastModifiedBy = new IdentitySet(modifier);
		}
		LastModifiedDateTime = spListItemWrapper.Modified;
		ParentReference = new ItemReference
		{
			SiteId = list.Site.Id,
			ListId = list.Id,
			Id = ((spListItemWrapper.ParentUniqueId != Guid.Empty) ? spListItemWrapper.ParentUniqueId.ToString() : null)
		};
		SharePointIds = new SharepointIdFacet(list.SharePointIds)
		{
			ListItemId = spListItemWrapper.Id.ToString(),
			ListItemUniqueId = spListItemWrapper.UniqueId.ToString()
		};
		if (list.UrlPath != null)
		{
			UrlPath = new Uri(SPUrlUtility.CombineUrl(new string[3]
			{
				list.UrlPath.OriginalString,
				"items",
				Id
			}), UriKind.Relative);
		}
		WebUrl = spListItemWrapper.Url;
		List = list;
		ListItemWrapper = spListItemWrapper;
	}

	[ClientCallableMethod(Name = "getAnalyticsByInterval", OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	public ActivityStatEntitySet GetAnalyticsByInterval(string startDateTime, string endDateTime, string interval)
	{
		if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomFileAnalytics))
		{
			ULS.SendTraceTag(23626582u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "GetAnalyticsByInterval::VroomFileAnalytics Flight not enabled");
			return null;
		}
		Dictionary<string, object> properties = new Dictionary<string, object>();
		AnalyticsHelper.InitializeProperties(ref properties, this);
		string text = FileServiceHelper.EncodeId(new Guid(SharePointIds.SiteId), new Guid(SharePointIds.WebId), new Guid(SharePointIds.ListItemUniqueId));
		AnalyticsHelper.UpdateProperties(ref properties, "EncodedId", text);
		List<ActivityStat> analyticsByInterval = AnalyticsHelper.GetAnalyticsByInterval(startDateTime, endDateTime, interval, SharePointIds.SiteId, SharePointIds.WebId, SharePointIds.ListId, text, string.Empty, SharePointIds.TenantId, (DriveItem != null) ? DriveItem.Name : null, isSiteApi: true, List.Site.WebWrapper.TemplateId, properties, CreatedDateTime.GetValueOrDefault(), List.Site.SiteWrapper.GroupId);
		return new ActivityStatEntitySet(analyticsByInterval);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RemoveThisObjectFromParentCollection = true, RequiredRight = ResourceRight.None)]
	public void Delete()
	{
		using ISPReliabilityMonitorWrapper monitor = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.DeleteListItemMonitoringData.APIName, TaggingUtilities.ReserveTag(19931153u), TaggingUtilities.ReserveTag(19931154u), TaggingUtilities.ReserveTag(19931155u));
		try
		{
			ListItemWrapper.Delete();
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.DeleteListItemMonitoringData, e, monitor);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ListItem Update(IDictionary<string, object> listItem)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.UpdateListItemMonitoringData.APIName, TaggingUtilities.ReserveTag(23400984u), TaggingUtilities.ReserveTag(23400985u), TaggingUtilities.ReserveTag(23400986u));
		try
		{
			if (listItem.TryGetValue("contentType", out var value))
			{
				ContentTypeFacet contentTypeFacet = (ContentTypeFacet)value;
				if (contentTypeFacet != null && contentTypeFacet.Id != null)
				{
					ListItemWrapper.ContentTypeId = contentTypeFacet.Id;
				}
			}
			if (listItem.TryGetValue("fields", out var value2))
			{
				List<Dictionary<string, IClientValue>> list = (List<Dictionary<string, IClientValue>>)value2;
				FieldValueSet fieldValueSet = new FieldValueSet(ListItemWrapper);
				fieldValueSet.Update(new DictionaryAdapter<string, IClientValue, object>(list[0]));
			}
			ListItemWrapper.Update();
			ListItem result = new ListItem(List, ListItemWrapper);
			iSPReliabilityMonitorWrapper.Success();
			return result;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.UpdateListItemMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	bool IEntityTagComparer.Matches(string currentETag)
	{
		string expectedETag;
		return ((IEntityTagComparer)this).Matches(currentETag, out expectedETag);
	}

	bool IEntityTagComparer.Matches(string currentETag, out string expectedETag)
	{
		expectedETag = ETag;
		return currentETag == expectedETag;
	}
}
