using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CachedListItemByRequest : CachedObjectByRequest, ICachedListItem, ICachedObject, IDisposable, ICacheAble
{
	private class UriDescriptionPair
	{
		public Uri uri;

		public string description;
	}

	private const string CheckoutUserFieldName = "CheckoutUser";

	private string parentId;

	private ICachedList parent;

	private string description;

	private SPResourcePath path;

	private Guid? uniqueId = null;

	private Guid? scopeId = null;

	private DateTime? lastModified = null;

	private DateTime? createdDate = null;

	private string id;

	private CachedUserResource titleResource;

	private bool? isPublishingPage = null;

	private ICachedList parentList;

	private int? listItemId = null;

	private Guid? defaultApprovalWorkflowId = null;

	private IList<CachedWorkflow> cachedWorkflows;

	private bool? isMajorVersion = null;

	private bool? isCheckedOut = null;

	private SPFile file;

	private SPFileLevel? level = null;

	private int? fileUIVersion = null;

	private string fileUIVersionLabel;

	private SPResourcePath fileServerRelativePath;

	private string checkedOutByUserLoginName;

	private string checkedOutByUserEmail;

	private SPCustomizedPageStatus? fileCustomizedPageStatus = null;

	private SPLockType? fileLockType = null;

	private bool? hasFile = null;

	private bool? moderationStatusHasValue = null;

	private SPModerationStatusType? moderationStatus = null;

	private DateTime? startDate = null;

	private DateTime? endDate = null;

	private bool? isScheduledItem = null;

	private bool? isCheckedOutVersion = null;

	private int? checkedOutByUserId = null;

	private FieldCache cachedFields;

	private string displayName;

	private bool? hasMajorVersion = null;

	private bool? hasMinorVersion = null;

	private string checkedOutByUserName;

	private string saveSucceededField;

	private string saveSucceededRequestDigest;

	private bool? hasCheckedOutVersion = null;

	private static readonly Guid ResourcePathKillSwitch = new Guid("627102D2-10E0-4516-AA27-EE3C526ED564");

	internal SPListItem ListItem { get; private set; }

	private SPFile File
	{
		get
		{
			if (file == null)
			{
				file = ListItem.File;
			}
			return file;
		}
	}

	public override string ParentID
	{
		get
		{
			if (parentId == null)
			{
				parentId = ListItem.ListItems.List.Lists.Web.ServerRelativeUrl + "|" + ListItem.ListItems.List.ID.ToString();
			}
			return parentId;
		}
	}

	public override ICachedObject Parent
	{
		get
		{
			if (parent == null)
			{
				parent = base.ObjectFactory.CreateListFromId(ListItem.ParentList);
			}
			return parent;
		}
	}

	public override SPResourcePath Path
	{
		get
		{
			if (path == (SPResourcePath)null)
			{
				path = CachedListItemUtils.GetItemPath(ListItem);
			}
			return path;
		}
	}

	public override Guid UniqueId
	{
		get
		{
			if (!uniqueId.HasValue)
			{
				uniqueId = ListItem.UniqueId;
			}
			return uniqueId.Value;
		}
	}

	public override Guid ScopeId
	{
		get
		{
			if (!scopeId.HasValue)
			{
				scopeId = new Guid(((SPItem)ListItem)["ScopeId"].ToString());
			}
			return scopeId.Value;
		}
	}

	public override string Title => TitleResource.Resource;

	public override NodeTypes Type => NodeTypes.ListItem;

	public override string Description
	{
		get
		{
			if (description == null)
			{
				return string.Empty;
			}
			return description;
		}
	}

	public override DateTime LastModifiedDate
	{
		get
		{
			if (!lastModified.HasValue)
			{
				lastModified = CachedListItemUtils.GetDateTime(ListItem, SPBuiltInFieldId.Modified);
			}
			return lastModified.Value;
		}
	}

	public override string ID
	{
		get
		{
			if (id == null)
			{
				id = CachedListItemUtils.GetItemId(ListItem);
			}
			return id;
		}
	}

	public override DateTime CreatedDate
	{
		get
		{
			if (!createdDate.HasValue)
			{
				createdDate = CachedListItemUtils.GetDateTime(ListItem, SPBuiltInFieldId.Created);
			}
			return createdDate.Value;
		}
	}

	public override CachedUserResource TitleResource
	{
		get
		{
			if (titleResource == null)
			{
				string text = string.Empty;
				try
				{
					if (((SPItem)ListItem).Fields.ContainsFieldWithStaticName("Title"))
					{
						text = ListItem.Title;
					}
				}
				catch (ArgumentException)
				{
				}
				if (string.IsNullOrEmpty(text))
				{
					text = ListItem.Name;
				}
				titleResource = new CachedUserResource(null, null, text);
			}
			return titleResource;
		}
	}

	public bool IsPublishingPage
	{
		get
		{
			if (!isPublishingPage.HasValue)
			{
				isPublishingPage = PublishingPage.IsPublishingPage(ListItem);
			}
			return isPublishingPage.Value;
		}
	}

	public ICachedList ParentList
	{
		get
		{
			if (parentList == null)
			{
				SPList val = ListItem.ParentList;
				parentList = base.ObjectFactory.TryGetObject<ICachedList>(val.ID);
				if (parentList == null)
				{
					parentList = base.ObjectFactory.CreateListFromId(val);
				}
			}
			return parentList;
		}
	}

	public int ListItemId
	{
		get
		{
			if (!listItemId.HasValue)
			{
				listItemId = ((SPItem)ListItem).ID;
			}
			return listItemId.Value;
		}
	}

	public Guid DefaultApprovalWorkflowId
	{
		get
		{
			if (!defaultApprovalWorkflowId.HasValue)
			{
				defaultApprovalWorkflowId = ListItem.ParentList.DefaultContentApprovalWorkflowId;
			}
			return defaultApprovalWorkflowId.Value;
		}
	}

	public IList<CachedWorkflow> Workflows
	{
		get
		{
			if (cachedWorkflows == null)
			{
				PopulateWorkflowInfo();
			}
			return cachedWorkflows;
		}
	}

	public bool IsMajorVersion
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between Unknown and I4
			if (!isMajorVersion.HasValue)
			{
				isMajorVersion = (int)Level == 1;
			}
			return isMajorVersion.Value;
		}
	}

	public bool IsCheckedOutVersion
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Invalid comparison between Unknown and I4
			if (!isCheckedOutVersion.HasValue)
			{
				isCheckedOutVersion = (int)Level == 255;
			}
			return isCheckedOutVersion.Value;
		}
	}

	public SPCustomizedPageStatus FileCustomizedPageStatus
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!fileCustomizedPageStatus.HasValue)
			{
				PopulateFileStatus();
			}
			return fileCustomizedPageStatus.Value;
		}
	}

	public SPLockType FileLockType
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!fileLockType.HasValue)
			{
				PopulateFileStatus();
			}
			return fileLockType.Value;
		}
	}

	public bool HasFile
	{
		get
		{
			if (!hasFile.HasValue)
			{
				hasFile = ListItem[SPBuiltInFieldId.FileRef] != null;
			}
			return hasFile.Value;
		}
	}

	public SPFileLevel Level
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!level.HasValue)
			{
				PopulateFileStatus();
			}
			return level.Value;
		}
	}

	public bool ModerationStatusHasValue
	{
		get
		{
			if (!moderationStatusHasValue.HasValue)
			{
				PopulateModerationStatus();
			}
			return moderationStatusHasValue.Value;
		}
	}

	public SPModerationStatusType ModerationStatus
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!moderationStatus.HasValue)
			{
				PopulateModerationStatus();
			}
			return moderationStatus.Value;
		}
	}

	public DateTime StartDate
	{
		get
		{
			if (!startDate.HasValue)
			{
				PopulateScheduling();
			}
			return startDate.Value;
		}
	}

	public bool IsCheckedOut
	{
		get
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Invalid comparison between Unknown and I4
			if (!isCheckedOut.HasValue)
			{
				if (File == null)
				{
					isCheckedOut = false;
				}
				else
				{
					bool flag;
					try
					{
						flag = (int)((SPItem)ListItem)["Level"] == 255;
					}
					catch (Exception ex)
					{
						if (!(ex is ArgumentException))
						{
							ULS.SendTraceTag(7610561u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Getting level failed.  Exception: '{0}'", ex);
						}
						flag = (int)File.Level == 255;
					}
					isCheckedOut = flag || GetCheckedOutByUserWithoutPopulatingCache != 0;
				}
			}
			return isCheckedOut.Value;
		}
	}

	public int CheckedOutByUserId
	{
		get
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected O, but got Unknown
			if (!checkedOutByUserId.HasValue)
			{
				if (CachedFields.ContainsKey(SPBuiltInFieldId.CheckoutUser) && CachedFields[SPBuiltInFieldId.CheckoutUser] is string text)
				{
					SPFieldLookupValue val = new SPFieldLookupValue(text);
					checkedOutByUserId = val.LookupId;
					return checkedOutByUserId.Value;
				}
				checkedOutByUserId = 0;
			}
			return checkedOutByUserId.Value;
		}
	}

	private int GetCheckedOutByUserWithoutPopulatingCache
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected O, but got Unknown
			if (cachedFields != null)
			{
				return CheckedOutByUserId;
			}
			try
			{
				if (ListItem[SPBuiltInFieldId.CheckoutUser] is string text)
				{
					SPFieldLookupValue val = new SPFieldLookupValue(text);
					checkedOutByUserId = val.LookupId;
					return checkedOutByUserId.Value;
				}
				return 0;
			}
			catch (Exception ex)
			{
				if (!(ex is ArgumentException))
				{
					ULS.SendTraceTag(7610562u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Getting CheckedOutByUserId failed.  Exception: '{0}'", ex);
				}
				return CheckedOutByUserId;
			}
		}
	}

	internal FieldCache CachedFields
	{
		get
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected O, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Expected O, but got Unknown
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Expected O, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Expected O, but got Unknown
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected O, but got Unknown
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Expected O, but got Unknown
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			checked
			{
				if (cachedFields == null)
				{
					using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CachedListItemByRequest.CachedFields", TaggingUtilities.ReserveTag(24663938u), TaggingUtilities.ReserveTag(24663939u), TaggingUtilities.ReserveTag(24663940u), (SPLogType)0);
					SPMonitoredScope val = new SPMonitoredScope("CachedListItemByRequest.CachedFields", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[4]
					{
						(ISPScopedPerformanceMonitor)new SPRequestUsageCounter(),
						(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
						(ISPScopedPerformanceMonitor)new SPCPUCycleCounter(),
						(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter()
					});
					try
					{
						ULS.SendTraceTag(17093596u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Start building cached fields");
						StringCollection queryFieldNames = ListItem.ListItems.QueryFieldNames;
						int count = queryFieldNames.Count;
						int num = 0;
						SPMonitoredScope val2 = new SPMonitoredScope("CachedFields_GetFieldsCount", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
						try
						{
							num = ((SPBaseCollection)((SPItem)ListItem).Fields).Count;
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
						IList<FieldMetaData> list = new List<FieldMetaData>(count);
						bool flag = count == num;
						ULS.SendTraceTag(24663941u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CachedListItemByRequest.CachedFields: queryFieldNamesCount == {0}, listItemFieldCount == {1}, containsAllFields == {2}", count, num, flag);
						long num2 = DateTime.UtcNow.Ticks;
						long num3 = 0L;
						StringEnumerator enumerator = queryFieldNames.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								string current = enumerator.Current;
								FieldMetaData item = default(FieldMetaData);
								SPField fieldByInternalName = ((SPItem)ListItem).Fields.GetFieldByInternalName(current);
								item.id = fieldByInternalName.Id;
								item.title = ((fieldByInternalName.Title == null) ? string.Empty : fieldByInternalName.Title);
								item.type = fieldByInternalName.Type;
								item.internalName = ((fieldByInternalName.InternalName == null) ? string.Empty : fieldByInternalName.InternalName);
								item.guidAsString = fieldByInternalName.Id.ToString();
								item.containsAllFields = flag;
								list.Add(item);
								num3 = DateTime.UtcNow.Ticks;
								if (num3 - num2 > 500000)
								{
									ULS.SendTraceTag(17694809u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Building Field cache for: {0} took: {1} ms", item.id, Math.Round((double)(num3 - num2) / 10000.0, 2));
								}
								else
								{
									ULS.SendTraceTag(16815447u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Done building cache data for field:{0}", item.id);
								}
								num2 = num3;
							}
						}
						finally
						{
							if (enumerator is IDisposable disposable)
							{
								disposable.Dispose();
							}
						}
						cachedFields = new FieldCache(list.Count);
						foreach (FieldMetaData item2 in list)
						{
							try
							{
								if (((SPItem)ListItem).Fields[item2.id] is SummaryLinkField)
								{
									continue;
								}
							}
							catch (ArgumentException)
							{
								ULSCat msoulscat_CMS_Caching = ULSCat.msoulscat_CMS_Caching;
								object[] array = new object[1];
								Guid guid = item2.id;
								array[0] = guid.ToString();
								ULS.SendTraceTag(6369496u, msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Failed to retrieve field with invalid id: '{0}'", array);
							}
							object value = GetValueByIndex(item2);
							if (item2.id == SPBuiltInFieldId.MetaInfo)
							{
								value = string.Empty;
							}
							ULS.SendTraceTag(16815448u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Caching value for field:{0}", item2.guidAsString);
							cachedFields.SetValue(item2.guidAsString, item2.internalName, item2.title, value);
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					sPReliabilityMonitor.Success();
				}
				return cachedFields;
			}
		}
	}

	private SPBasePermissions PermissionRequired
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (HasMajorVersion)
			{
				return (SPBasePermissions)1;
			}
			return ParentList.DraftVisibility;
		}
	}

	public SPResourcePath FileServerRelativePath
	{
		get
		{
			if (fileServerRelativePath == (SPResourcePath)null)
			{
				PopulateFileStatus();
			}
			return fileServerRelativePath;
		}
	}

	public string FileUIVersionLabel
	{
		get
		{
			if (fileUIVersionLabel == null)
			{
				PopulateFileStatus();
			}
			return fileUIVersionLabel;
		}
	}

	public int FileUIVersion
	{
		get
		{
			if (!fileUIVersion.HasValue)
			{
				PopulateFileStatus();
			}
			return fileUIVersion.Value;
		}
	}

	public bool IsScheduledItem
	{
		get
		{
			if (!isScheduledItem.HasValue)
			{
				PopulateScheduling();
			}
			return isScheduledItem.Value;
		}
	}

	public DateTime EndDate
	{
		get
		{
			if (!endDate.HasValue)
			{
				PopulateScheduling();
			}
			return endDate.Value;
		}
	}

	public string DisplayName
	{
		get
		{
			if (displayName == null)
			{
				displayName = ListItem.Name;
			}
			return displayName;
		}
	}

	public bool HasMajorVersion
	{
		get
		{
			if (!hasMajorVersion.HasValue)
			{
				hasMajorVersion = ListItem.HasPublishedVersion;
			}
			return hasMajorVersion.Value;
		}
	}

	public bool HasMinorVersion
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between Unknown and I4
			if (!hasMinorVersion.HasValue)
			{
				hasMinorVersion = (int)Level == 2;
			}
			return hasMinorVersion.Value;
		}
	}

	public string CheckedOutByUserLoginName
	{
		get
		{
			if (checkedOutByUserLoginName == null)
			{
				PopulateFileStatus();
			}
			return checkedOutByUserLoginName;
		}
	}

	public string CheckedOutByUserName
	{
		get
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			if (checkedOutByUserName == null)
			{
				if (CachedFields.ContainsKey(SPBuiltInFieldId.CheckoutUser) && CachedFields[SPBuiltInFieldId.CheckoutUser] is string text)
				{
					SPFieldLookupValue val = new SPFieldLookupValue(text);
					if (val != null)
					{
						checkedOutByUserName = val.LookupValue;
						return checkedOutByUserName;
					}
				}
				checkedOutByUserName = string.Empty;
			}
			return checkedOutByUserName;
		}
	}

	public string CheckedOutByUserEmail
	{
		get
		{
			if (checkedOutByUserEmail == null)
			{
				PopulateFileStatus();
			}
			return checkedOutByUserEmail;
		}
	}

	public string SaveSucceededField
	{
		get
		{
			if (saveSucceededField == null)
			{
				saveSucceededField = ((ListItem.Properties["SBN_SaveSucceededField"] != null) ? ListItem.Properties["SBN_SaveSucceededField"].ToString() : string.Empty);
			}
			return saveSucceededField;
		}
	}

	public string SaveSucceededRequestDigest
	{
		get
		{
			if (saveSucceededRequestDigest == null)
			{
				saveSucceededRequestDigest = ((ListItem.Properties["SBN_SaveSucceededRequestDigest"] != null) ? ListItem.Properties["SBN_SaveSucceededRequestDigest"].ToString() : string.Empty);
			}
			return saveSucceededRequestDigest;
		}
	}

	public object this[string index] => GetFieldContents(index, refetchIfFieldNotFound: true);

	public object this[Guid index] => this[index.ToString()];

	public bool HasCheckedOutVersion
	{
		get
		{
			if (!hasCheckedOutVersion.HasValue)
			{
				hasCheckedOutVersion = false;
				if (CachedFields.ContainsKey("CheckoutUser"))
				{
					hasCheckedOutVersion = CachedFields["CheckoutUser"] != null;
				}
			}
			return hasCheckedOutVersion.Value;
		}
	}

	public CachedListItemByRequest(ICachedObjectFactory factory, SPListItem item)
		: base(factory, item.Web)
	{
		ListItem = item;
	}

	public override SPBasePermissions GetEffectivePermissions(SPWeb contextWeb)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!SPKillSwitch.IsActivated(new Guid("{F54FA5B0-D59A-48A5-99B7-F84139EA3EBC}"), "3/30/2017", "ByRequestPermCheck"))
		{
			return ((SPSecurableObject)ListItem).EffectiveBasePermissions;
		}
		return base.GetEffectivePermissions(contextWeb);
	}

	public override void Dispose()
	{
		if (parentList != null)
		{
			parentList.Dispose();
			parentList = null;
		}
		ListItem = null;
	}

	public override PortalSiteMapNode CreateSiteMapNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode)
	{
		return new PortalListItemSiteMapNode(webNode, this);
	}

	private void PopulateWorkflowInfo()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		cachedWorkflows = new List<CachedWorkflow>();
		SPWorkflowManager workflowManager = ListItem.Web.Site.WorkflowManager;
		SPWorkflowCollection itemActiveWorkflows = workflowManager.GetItemActiveWorkflows(ListItem);
		if (((SPBaseCollection)itemActiveWorkflows).Count <= 0)
		{
			return;
		}
		SPWorkflowTaskCollection tasks = ListItem.Tasks;
		Dictionary<Guid, SPWorkflow> dictionary = new Dictionary<Guid, SPWorkflow>();
		foreach (SPWorkflow item2 in (SPBaseCollection)itemActiveWorkflows)
		{
			SPWorkflow val = item2;
			dictionary.Add(val.InstanceId, val);
		}
		foreach (SPWorkflowTask item3 in (SPBaseCollection)tasks)
		{
			SPWorkflowTask val2 = item3;
			SPWorkflow value = null;
			if (dictionary.TryGetValue(val2.WorkflowId, out value))
			{
				CachedWorkflow cachedWorkflow = new CachedWorkflow(value);
				if (!(bool)((SPListItem)val2)[SPBuiltInFieldId.Completed])
				{
					ICachedWorkflowTask item = base.ObjectFactory.CreatedCachedWorkflowTask(val2);
					cachedWorkflow.Tasks.Add(item);
				}
				cachedWorkflows.Add(cachedWorkflow);
			}
		}
	}

	private void PopulateFileStatus()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		if (IsCheckedOut && HasFile)
		{
			level = File.Level;
			fileUIVersion = File.UIVersion;
			fileUIVersionLabel = File.UIVersionLabel;
			fileServerRelativePath = File.ServerRelativePath;
			if ((int)File.CheckOutType != 2)
			{
				isCheckedOut = true;
				SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
				try
				{
					SPUser checkedOutByUser = File.CheckedOutByUser;
					if (checkedOutByUser != null)
					{
						if (!string.IsNullOrEmpty(((SPPrincipal)checkedOutByUser).LoginName))
						{
							checkedOutByUserLoginName = ((SPPrincipal)checkedOutByUser).LoginName;
						}
						if (!string.IsNullOrEmpty(checkedOutByUser.Email))
						{
							checkedOutByUserEmail = checkedOutByUser.Email;
						}
					}
				}
				catch (SPException)
				{
					ULS.SendTraceTag(6369495u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "List item {0} is checked out by a deleted user", ID);
				}
				catch (UnauthorizedAccessException)
				{
					ULS.SendTraceTag(8221139u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "List item {0} is checked out by a hidden user", ID);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			fileCustomizedPageStatus = File.CustomizedPageStatus;
			fileLockType = File.LockType;
		}
		else
		{
			if (HasFile)
			{
				fileUIVersion = (int)ListItem[SPBuiltInFieldId._UIVersion];
				fileUIVersionLabel = (string)ListItem[SPBuiltInFieldId._UIVersionString];
				if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/28/2016", "CachedListItemByRequestResourcePath"))
				{
					fileServerRelativePath = SPUrlUtility.CombineUrl(ListItem.Web.ServerRelativePath, ListItem.Path);
				}
				else
				{
					fileServerRelativePath = SPResourcePath.FromDecodedUrl(CommonUtilities.EnsureEndsWithPathSeparator(ListItem.Web.ServerRelativeUrl) + ListItem.Url);
				}
			}
			else
			{
				fileUIVersion = 0;
				fileUIVersionLabel = string.Empty;
				fileServerRelativePath = SPResourcePath.FromDecodedUrl(string.Empty);
			}
			fileCustomizedPageStatus = (SPCustomizedPageStatus)0;
			fileLockType = (SPLockType)0;
			level = ListItem.Level;
		}
		if (checkedOutByUserLoginName == null)
		{
			checkedOutByUserLoginName = string.Empty;
		}
		if (checkedOutByUserEmail == null)
		{
			checkedOutByUserEmail = string.Empty;
		}
	}

	private void PopulateModerationStatus()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (ListItem.ModerationInformation == null)
		{
			moderationStatus = (SPModerationStatusType)0;
			moderationStatusHasValue = false;
		}
		else
		{
			moderationStatusHasValue = true;
			moderationStatus = ListItem.ModerationInformation.Status;
		}
	}

	private void PopulateScheduling()
	{
		if (ScheduledItem.IsScheduledItem(ListItem))
		{
			isScheduledItem = true;
			ScheduledItem scheduledItem = new ScheduledItem(ListItem, usedUtcQuery: false);
			startDate = scheduledItem.StartDate;
			endDate = scheduledItem.EndDate;
		}
		else
		{
			isScheduledItem = false;
			startDate = DateTime.MinValue;
			endDate = DateTime.MaxValue;
		}
	}

	public override bool UserHasRights(SPWeb contextWeb, SPBasePermissions permMask = (SPBasePermissions)1uL)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I8
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((long)permMask == 1)
		{
			permMask = PermissionRequired;
		}
		return base.UserHasRights(contextWeb, permMask);
	}

	internal object GetValueByIndex(FieldMetaData field)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		object obj = null;
		try
		{
			obj = ListItem[field.id];
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(6369497u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Can not find field \"{0}\" in list item with UniqueId of \"{1}\" to store in ICachedListItem.", field.title, ListItem.UniqueId.ToString());
		}
		if (!(obj is ValueType) && obj != null)
		{
			if ((int)field.type == 11)
			{
				string text = obj.ToString();
				string text2 = ListItem.ListItems.List.Lists.Web.Site.Url;
				if (!text2.EndsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text2 += "/";
				}
				if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
				{
					int num = text.IndexOf(", ", StringComparison.Ordinal);
					UriDescriptionPair uriDescriptionPair = new UriDescriptionPair();
					if (num >= 0)
					{
						uriDescriptionPair.uri = new Uri(text.Substring(0, num));
						uriDescriptionPair.description = text.Substring(checked(num + 2));
					}
					else
					{
						uriDescriptionPair.uri = new Uri(text);
						uriDescriptionPair.description = text;
					}
					return uriDescriptionPair;
				}
			}
			return obj.ToString();
		}
		return obj;
	}

	public object GetValueAsEnum(Guid fieldIndex, Type enumType, object defaultValue)
	{
		object obj = this[fieldIndex];
		if (obj != null)
		{
			string value = obj.ToString();
			if (!string.IsNullOrEmpty(value))
			{
				return Enum.Parse(enumType, value, ignoreCase: true);
			}
		}
		return defaultValue;
	}

	public object GetFieldContents(Guid index, bool refetchIfFieldNotFound)
	{
		return GetFieldContents(index.ToString(), refetchIfFieldNotFound);
	}

	public object GetFieldContents(string index, bool refetchIfFieldNotFound)
	{
		object value = null;
		if (CachedFields.TryGetValue(index, out value))
		{
			UriDescriptionPair uriDescriptionPair = value as UriDescriptionPair;
			if (value != null && uriDescriptionPair != null)
			{
				SPSite site = null;
				try
				{
					value = ListItem.Web.Site.MakeFullUrl(uriDescriptionPair.uri.PathAndQuery) + ", " + uriDescriptionPair.description;
				}
				finally
				{
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(site);
				}
			}
		}
		if (value is StringShrinker)
		{
			return value.ToString();
		}
		return value;
	}
}
