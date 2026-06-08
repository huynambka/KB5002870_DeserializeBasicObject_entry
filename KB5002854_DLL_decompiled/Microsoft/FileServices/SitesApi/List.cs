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
using Microsoft.Vroom;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "list", RequiredRight = ResourceRight.None, ServerTypeId = "917BB072-C134-4857-9AF1-61191C8D5ECB", ClientLibraryTargets = ClientLibraryTargets.RESTful, DeleteMethodClientName = "Delete", EntityKeyPropertyNames = "Id", ETagPropertyName = "ETagWithoutQuotes", ObjectUrlPathPropertyName = "UrlPath", PatchUpdateMethodClientName = "Update")]
internal class List : BaseItem, IEntityTagComparer
{
	[ClientCallableProperty(Name = "columns", ExcludeFromDefaultRetrieve = true, RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public ColumnDefinitionEntitySet Columns => new ColumnDefinitionEntitySet(UrlPath, ListWrapper);

	[ClientCallableProperty(Name = "contentTypes", RequiredRight = ResourceRight.None)]
	public ListContentTypeEntitySet ContentTypes => new ListContentTypeEntitySet(this);

	[ClientCallableProperty(Name = "displayName", RequiredRight = ResourceRight.None)]
	public string DisplayName { get; set; }

	[ClientCallableProperty(Name = "drive", RequiredRight = ResourceRight.None, SetProperty = false)]
	public Drive Drive
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			ISPWebWrapper web = ListWrapper.Web;
			ISPSiteWrapper site = web.Site;
			if ((int)ListWrapper.BaseType != 1)
			{
				string message = "Cannot request drive for list that is not a document library";
				throw new InvalidRequestFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
			}
			return new Drive((ISPSiteWrapper)(SPSiteWrapper)site, (ISPWebWrapper)(SPWebWrapper)web, (ISPListWrapper)(SPListWrapper)ListWrapper, isDefault: false);
		}
	}

	[ClientCallableProperty(Name = "items", RequiredRight = ResourceRight.None, SetProperty = false)]
	public ListItemEntitySet Items
	{
		get
		{
			using (new AzureTelemetryMonitoredScope("List.Items"))
			{
				return new ListItemEntitySet(this);
			}
		}
	}

	[ClientCallableProperty(Name = "list", RequiredRight = ResourceRight.None)]
	public ListInfoFacet ListInfo { get; set; }

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "sharepointIds", RequiredRight = ResourceRight.None, SetProperty = false)]
	public SharepointIdFacet SharePointIds { get; private set; }

	[ClientCallable(Name = "system", RequiredRight = ResourceRight.None)]
	public SystemFacet System { get; set; }

	public Uri UrlPath { get; private set; }

	internal ISPListWrapper ListWrapper { get; private set; }

	internal Site Site { get; private set; }

	[ClientCallableProperty(Name = "activities", ClientLibraryTargets = ClientLibraryTargets.RESTful, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	internal ActivityEntitySet Activities
	{
		get
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Expected O, but got Unknown
			if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomListActivities))
			{
				return null;
			}
			SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ListActivitiesMonitoringData.APIName, TaggingUtilities.ReserveTag(24381149u), TaggingUtilities.ReserveTag(24381150u), TaggingUtilities.ReserveTag(24381151u), (Enum)(object)(SPComponentId)51, (Enum)(object)(SPFeatureId)150, (Enum)(object)(SPOperationId)1229, (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				ActivityEntitySet result = null;
				try
				{
					if (ListWrapper is SPListWrapper sPListWrapper)
					{
						SPList val2 = null;
						val2 = sPListWrapper.WrappedList;
						if (val2 != null)
						{
							result = new ActivityEntitySet(val2);
							((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24381152u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "List.Activities: Exception while getting List Activities. Exception: [{0}]", new object[1] { ex });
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

	public List()
	{
	}

	public List(Site site, ISPListWrapper spListWrapper)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (spListWrapper == null)
		{
			throw new ArgumentNullException("listWrapper");
		}
		ListWrapper = spListWrapper;
		Site = site;
		Description = spListWrapper.Description;
		DisplayName = spListWrapper.Title;
		ETag = spListWrapper.ETag;
		Id = spListWrapper.Id.ToString();
		Name = FileServiceHelper.GetDecodedLastSegment(spListWrapper.Url);
		ListInfo = new ListInfoFacet(spListWrapper);
		ISPUserWrapper creator = spListWrapper.Creator;
		if (creator != null)
		{
			CreatedBy = new IdentitySet(creator);
		}
		CreatedDateTime = spListWrapper.Created;
		ISPUserWrapper modifier = spListWrapper.Modifier;
		if (modifier != null)
		{
			LastModifiedBy = new IdentitySet(modifier);
		}
		LastModifiedDateTime = spListWrapper.Modified;
		ParentReference = new ItemReference
		{
			SiteId = site.Id
		};
		SharePointIds = new SharepointIdFacet(site.SharePointIds)
		{
			ListId = spListWrapper.Id.ToString()
		};
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.AlignSystemDefinitionWithVroomKillSwitch, "20180406", "AlignSystemDefinitionWithVroomKillSwitch"))
		{
			if (ListWrapper.IsSystemList)
			{
				System = new SystemFacet();
			}
		}
		else if (ListInfo.Template != null && ((ListInfo.Template == "documentLibrary" && VroomSPConstants.SystemDocumentLibraryWebRelativePaths.Contains(spListWrapper.WebRelativePath.DecodedUrl)) || (ListInfo.Template == "genericList" && VroomSPConstants.SystemGenericListNames.Contains(Name)) || ListInfo.Template.EndsWith("Catalog")))
		{
			System = new SystemFacet();
		}
		if (site.UrlPath != null)
		{
			UrlPath = new Uri(SPUrlUtility.CombineUrl(new string[3]
			{
				site.UrlPath.OriginalString,
				"lists",
				Id
			}), UriKind.Relative);
		}
		WebUrl = spListWrapper.Url;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RemoveThisObjectFromParentCollection = true, RequiredRight = ResourceRight.None)]
	public void Delete()
	{
		using ISPReliabilityMonitorWrapper monitor = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.DeleteListMonitoringData.APIName, TaggingUtilities.ReserveTag(22577555u), TaggingUtilities.ReserveTag(22577556u), TaggingUtilities.ReserveTag(22577557u));
		try
		{
			ListWrapper.Delete();
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.DeleteListMonitoringData, e, monitor);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public List Update(List list)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.UpdateListMonitoringData.APIName, TaggingUtilities.ReserveTag(22586138u), TaggingUtilities.ReserveTag(22586139u), TaggingUtilities.ReserveTag(22586140u));
		try
		{
			bool flag = false;
			if (list.Description != null)
			{
				ListWrapper.Description = list.Description;
				flag = true;
			}
			if (list.DisplayName != null)
			{
				ListWrapper.Title = list.DisplayName;
				flag = true;
			}
			if (list.ListInfo != null)
			{
				if (list.ListInfo.ContentTypesEnabledSpecified)
				{
					ListWrapper.ContentTypesEnabled = list.ListInfo.ContentTypesEnabled;
					flag = true;
				}
				if (list.ListInfo.HiddenSpecified)
				{
					ListWrapper.Hidden = list.ListInfo.Hidden;
					flag = true;
				}
			}
			List result = this;
			if (flag)
			{
				ListWrapper.Update();
				result = new List(Site, ListWrapper);
			}
			iSPReliabilityMonitorWrapper.Success();
			return result;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.DeleteListMonitoringData, e, iSPReliabilityMonitorWrapper);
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
