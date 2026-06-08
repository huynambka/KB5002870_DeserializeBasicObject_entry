using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Publishing;

internal class CachedListItem : CachedObject, ICachedListItem, ICachedObject, IDisposable, ICacheAble
{
	private class UriDescriptionPair
	{
		public Uri uri;

		public string description;
	}

	private const string CheckoutUserFieldName = "CheckoutUser";

	private SPBasePermissions draftViewRightsRequired = (SPBasePermissions)4;

	private int listItemId;

	private Guid listId;

	private string displayName;

	private FieldCache cachedFields;

	private Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<SPUrlZone, Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object>> renderedFields;

	private static readonly Guid ResourcePathKillSwitch = new Guid("26AD1F81-E90E-43F9-8192-59FA0DD26E68");

	private int renderedFieldsCacheSize;

	private DateTime renderedFieldsTimeStamp = DateTime.Now;

	private bool allFieldsCached;

	private bool isPublishingPage;

	private bool isCheckedOutVersion;

	private string parentListId;

	private bool moderationStatusHasValue;

	private SPModerationStatusType moderationStatus = (SPModerationStatusType)3;

	private bool hasFile;

	private int fileUIVersion;

	private string fileUIVersionLabel;

	private SPFileLevel level = (SPFileLevel)2;

	private SPResourcePath fileServerRelativePath;

	private string webUrl;

	private string checkedOutByUserLoginName;

	private string checkedOutByUserEmail;

	private bool isCheckedOut;

	private string saveSucceededField;

	private string saveSucceededRequestDigest;

	private bool propertySubSetLoadedFromFile;

	private bool isScheduledItem;

	private DateTime startDate;

	private DateTime endDate;

	private List<CachedWorkflow> cachedWorkflows = new List<CachedWorkflow>();

	private bool workflowInfoLoaded;

	private Guid defaultApprovalWorkflowId = Guid.Empty;

	private bool isMajorVersion;

	private bool hasMajorVersion;

	private bool hasMinorVersion;

	public object this[string index] => GetFieldContents(index, refetchIfFieldNotFound: true);

	public object this[Guid index] => this[index.ToString()];

	internal SPBasePermissions DraftViewRightsRequired => draftViewRightsRequired;

	public bool IsPublishingPage => isPublishingPage;

	public override string Audience => GetFieldContents(FieldId.AudienceTargeting, refetchIfFieldNotFound: false) as string;

	public bool IsCheckedOutVersion => isCheckedOutVersion;

	public ICachedList ParentList => base.ObjectFactory.CreateListFromId(parentListId);

	public bool ModerationStatusHasValue => moderationStatusHasValue;

	public SPModerationStatusType ModerationStatus
	{
		get
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			if (!ModerationStatusHasValue)
			{
				ULS.SendTraceTag(6369618u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "ModerationStatus property value is invalid when ModerationStatusHasValue is not true in list item with UniqueId of \"{0}\" in ICachedListItem.", base.UniqueId.ToString());
				throw new InvalidOperationException();
			}
			return moderationStatus;
		}
	}

	public bool HasFile => hasFile;

	public int FileUIVersion => fileUIVersion;

	public string FileUIVersionLabel => fileUIVersionLabel;

	public SPFileLevel Level => level;

	public SPResourcePath FileServerRelativePath => fileServerRelativePath;

	public string WebUrl => webUrl;

	public SPCustomizedPageStatus FileCustomizedPageStatus { get; private set; }

	public SPLockType FileLockType { get; private set; }

	public int CheckedOutByUserId
	{
		get
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			if (cachedFields.ContainsKey(SPBuiltInFieldId.CheckoutUser) && cachedFields[SPBuiltInFieldId.CheckoutUser] is string text)
			{
				SPFieldLookupValue val = new SPFieldLookupValue(text);
				if (val != null)
				{
					return val.LookupId;
				}
			}
			return 0;
		}
	}

	public string CheckedOutByUserName
	{
		get
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			if (cachedFields.ContainsKey(SPBuiltInFieldId.CheckoutUser) && cachedFields[SPBuiltInFieldId.CheckoutUser] is string text)
			{
				SPFieldLookupValue val = new SPFieldLookupValue(text);
				if (val != null)
				{
					return val.LookupValue;
				}
			}
			return null;
		}
	}

	public string CheckedOutByUserLoginName
	{
		get
		{
			if (!propertySubSetLoadedFromFile)
			{
				ULS.SendTraceTag(6369619u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "The CheckedOutByUserLoginName property value is invalid when PropertySubSetLoadedFromFile is not true in list item with UniqueId of \"{0}\" in ICachedListItem.", base.UniqueId.ToString());
				throw new InvalidOperationException();
			}
			return checkedOutByUserLoginName;
		}
	}

	public string CheckedOutByUserEmail
	{
		get
		{
			if (!propertySubSetLoadedFromFile)
			{
				ULS.SendTraceTag(6369620u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "The CheckedOutByUserEmail property value is invalid when PropertySubSetLoadedFromFile is not true in list item with UniqueId of \"{0}\" in ICachedListItem.", base.UniqueId.ToString());
				throw new InvalidOperationException();
			}
			return checkedOutByUserEmail;
		}
	}

	public bool IsCheckedOut => isCheckedOut;

	public string SaveSucceededField => saveSucceededField;

	public string SaveSucceededRequestDigest => saveSucceededRequestDigest;

	public bool IsScheduledItem => isScheduledItem;

	public DateTime StartDate => startDate;

	public DateTime EndDate => endDate;

	public IList<CachedWorkflow> Workflows
	{
		get
		{
			EnsureWorkflowInfoLoaded();
			return cachedWorkflows;
		}
	}

	public Guid DefaultApprovalWorkflowId
	{
		get
		{
			EnsureWorkflowInfoLoaded();
			return defaultApprovalWorkflowId;
		}
	}

	public string DisplayName => displayName;

	public int ListItemId => listItemId;

	public bool IsMajorVersion => isMajorVersion;

	public bool HasMajorVersion => hasMajorVersion;

	public bool HasMinorVersion => hasMinorVersion;

	public bool HasCheckedOutVersion
	{
		get
		{
			bool result = false;
			if (cachedFields.ContainsKey("CheckoutUser"))
			{
				result = cachedFields["CheckoutUser"] != null;
			}
			return result;
		}
	}

	private SPBasePermissions PermissionRequired
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (HasMajorVersion)
			{
				return (SPBasePermissions)1;
			}
			return draftViewRightsRequired;
		}
	}

	private Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object> RenderedFields
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			SPUrlZone key = (SPUrlZone)0;
			if (SPContext.Current != null)
			{
				key = SPContext.Current.Site.Zone;
			}
			checked
			{
				if (renderedFields[key] == null)
				{
					renderedFields[key] = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object>();
					AdjustEstimatedSize(250L, updateCacheTotal: false);
					renderedFieldsCacheSize += 250;
				}
				return renderedFields[key];
			}
		}
	}

	public static object GetValueByIndex(SPListItem item, FieldMetaData field)
	{
		TryGetValueByIndex(item, field, out var value);
		return value;
	}

	private static bool TryGetValueByIndex(SPListItem item, FieldMetaData field, out object value)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		value = null;
		try
		{
			value = item[field.id];
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(6369614u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Can not find field \"{0}\" in list item with UniqueId of \"{1}\" to store in ICachedListItem.", field.title, item.UniqueId.ToString());
			return false;
		}
		if (!(value is ValueType) && value != null)
		{
			if ((int)field.type == 11)
			{
				string text = value.ToString();
				string text2 = item.ListItems.List.Lists.Web.Site.Url;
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
					value = uriDescriptionPair;
					return true;
				}
			}
			value = value.ToString();
			return true;
		}
		return true;
	}

	public object GetFieldContents(Guid index, bool refetchIfFieldNotFound)
	{
		return GetFieldContents(index.ToString(), refetchIfFieldNotFound);
	}

	public object GetFieldContents(string index, bool refetchIfFieldNotFound)
	{
		object value = null;
		if (cachedFields.TryGetValue(index, out value))
		{
			UriDescriptionPair uriDescriptionPair = value as UriDescriptionPair;
			if (value != null && uriDescriptionPair != null)
			{
				SPSite val = null;
				try
				{
					val = factory.SuperReaderSite;
					value = val.MakeFullUrl(uriDescriptionPair.uri.PathAndQuery) + ", " + uriDescriptionPair.description;
				}
				finally
				{
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val);
				}
			}
		}
		else if (refetchIfFieldNotFound && !allFieldsCached)
		{
			FetchAllFields();
			value = this[index];
		}
		if (value is StringShrinker)
		{
			return value.ToString();
		}
		return value;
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

	public static ICachedListItem CreateCachedListItem(SPListItem item, SPListItem alternateItem, bool parentIsWeb, ICachedObjectFactory factory, ref List<FieldMetaData> fieldInfo)
	{
		if (PublishingPage.IsPublishingPage(item))
		{
			return CachedPage.CreateCachedPage(new PublishingPage(item), factory, ref fieldInfo);
		}
		string text = (parentIsWeb ? CachedAreaUtils.GetAreaId(item.ListItems.List.Lists.Web) : (item.ListItems.List.Lists.Web.ServerRelativeUrl + "|" + item.ListItems.List.ID.ToString()));
		string text2 = string.Empty;
		try
		{
			if (((SPItem)item).Fields.ContainsFieldWithStaticName("Title"))
			{
				text2 = item.Title;
			}
		}
		catch (ArgumentException)
		{
		}
		if (string.IsNullOrEmpty(text2))
		{
			text2 = item.Name;
		}
		CachedUserResource cachedUserResource = new CachedUserResource(null, null, text2);
		return new CachedListItem(item, alternateItem, NodeTypes.ListItem, CachedListItemUtils.GetItemId(item), text, cachedUserResource, CachedListItemUtils.GetItemPath(item), null, factory, ref fieldInfo);
	}

	protected CachedListItem(SPListItem item, SPListItem alternateItem, NodeTypes nodeType, string id, string parentId, CachedUserResource title, SPResourcePath path, CachedUserResource description, ICachedObjectFactory factory, ref List<FieldMetaData> fieldInfo)
		: base(factory, item.ParentList.ParentWeb, nodeType, id, parentId, title, path, description)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Expected I4, but got Unknown
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Invalid comparison between Unknown and I4
		uniqueId = item.UniqueId;
		listId = item.ParentList.ID;
		try
		{
			scopeId = new Guid(((SPItem)item)["ScopeId"].ToString());
		}
		catch (ArgumentException)
		{
			if (((SPItem)item).ID > 0)
			{
				if (((SPSecurableObject)item).HasUniqueRoleAssignments)
				{
					scopeId = ((SPSecurableObject)item).RoleAssignments.Id;
				}
				else
				{
					scopeId = ((SPSecurableObject)item).FirstUniqueAncestor.RoleAssignments.Id;
				}
			}
			else
			{
				scopeId = ((SPSecurableObject)item.File.ParentFolder.Item).RoleAssignments.Id;
			}
		}
		webUrl = item.ParentList.ParentWeb.ServerRelativeUrl;
		parentListId = CachedObjectFactory.GenerateCachedListId(item.ListItems.List);
		if (item.ModerationInformation != null)
		{
			moderationStatusHasValue = true;
			moderationStatus = item.ModerationInformation.Status;
		}
		if (ScheduledItem.IsScheduledItem(item))
		{
			isScheduledItem = true;
			ScheduledItem scheduledItem = new ScheduledItem(item, usedUtcQuery: false);
			startDate = scheduledItem.StartDate;
			endDate = scheduledItem.EndDate;
		}
		else
		{
			startDate = DateTime.MinValue;
			endDate = DateTime.MaxValue;
		}
		createdDate = CachedListItemUtils.GetDateTime(item, SPBuiltInFieldId.Created);
		lastModifiedDate = CachedListItemUtils.GetDateTime(item, SPBuiltInFieldId.Modified);
		listItemId = ((SPItem)item).ID;
		AdjustEstimatedSize(listItemId);
		displayName = item.Name;
		AdjustEstimatedSize(displayName);
		EnsureFieldInfo(ref fieldInfo, item);
		allFieldsCached = fieldInfo[0].containsAllFields;
		cachedFields = new FieldCache(fieldInfo.Count);
		foreach (FieldMetaData item2 in fieldInfo)
		{
			try
			{
				if (((SPItem)item).Fields[item2.id] is SummaryLinkField)
				{
					allFieldsCached = false;
					continue;
				}
			}
			catch (ArgumentException)
			{
				ULSCat msoulscat_CMS_Caching = ULSCat.msoulscat_CMS_Caching;
				object[] array = new object[1];
				Guid guid = item2.id;
				array[0] = guid.ToString();
				ULS.SendTraceTag(6369615u, msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Failed to retrieve field with invalid id: '{0}'", array);
			}
			if (TryGetValueByIndex(item, item2, out var value))
			{
				string text = value as string;
				if (item2.id == SPBuiltInFieldId.MetaInfo)
				{
					text = string.Empty;
				}
				if (text != null)
				{
					value = StringShrinker.ShrinkString(text);
				}
				cachedFields.SetValue(item2.guidAsString, item2.internalName, item2.title, value);
			}
		}
		AdjustEstimatedSize(cachedFields.EstimatedMemorySize, updateCacheTotal: false);
		renderedFields = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<SPUrlZone, Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object>>();
		AdjustEstimatedSize(50L, updateCacheTotal: false);
		if (item[SPBuiltInFieldId.FileRef] != null)
		{
			hasFile = true;
		}
		GetVersionInfo(item, alternateItem);
		AdjustEstimatedSize(isMajorVersion);
		AdjustEstimatedSize(isCheckedOutVersion);
		AdjustEstimatedSize(hasMajorVersion);
		AdjustEstimatedSize(hasMinorVersion);
		level = item.Level;
		ProcessFileProperties(item);
		saveSucceededField = ((item.Properties["SBN_SaveSucceededField"] != null) ? item.Properties["SBN_SaveSucceededField"].ToString() : null);
		saveSucceededRequestDigest = ((item.Properties["SBN_SaveSucceededRequestDigest"] != null) ? item.Properties["SBN_SaveSucceededRequestDigest"].ToString() : null);
		AdjustEstimatedSize(saveSucceededField);
		AdjustEstimatedSize(saveSucceededRequestDigest);
		DraftVisibilityType draftVersionVisibility = item.ListItems.List.DraftVersionVisibility;
		DraftVisibilityType val = draftVersionVisibility;
		switch ((int)val)
		{
		case 2:
			draftViewRightsRequired = (SPBasePermissions)16;
			break;
		case 1:
			draftViewRightsRequired = (SPBasePermissions)4;
			break;
		case 0:
			draftViewRightsRequired = (SPBasePermissions)1;
			break;
		}
		AdjustEstimatedSize(draftViewRightsRequired);
		if (SPContext.Current == null || (SPContext.Current.ListId == item.ParentList.ID && SPContext.Current.ItemId == ((SPItem)item).ID) || (int)item.Level == 255)
		{
			GetWorkflowInfo(item);
		}
		isPublishingPage = PublishingPage.IsPublishingPage(item);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	private void ProcessFileProperties(SPListItem item)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		if (CheckedOutByUserId != 0)
		{
			isCheckedOut = true;
		}
		if (IsCheckedOut && hasFile)
		{
			SPFile file = item.File;
			if (file == null)
			{
				hasFile = false;
				ULS.SendTraceTag(6369616u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "SPListItem[SPBuiltInFieldId.FileRef] shows that the item has a file yet the File property is null.");
			}
			else
			{
				level = file.Level;
				fileUIVersion = file.UIVersion;
				fileUIVersionLabel = file.UIVersionLabel;
				fileServerRelativePath = file.ServerRelativePath;
				if ((int)file.CheckOutType != 2)
				{
					isCheckedOut = true;
					try
					{
						SPUser checkedOutByUser = file.CheckedOutByUser;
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
						ULS.SendTraceTag(6369617u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "List item {0} is checked out by a deleted user", id);
					}
				}
				FileCustomizedPageStatus = file.CustomizedPageStatus;
				FileLockType = file.LockType;
				propertySubSetLoadedFromFile = true;
			}
		}
		if (!propertySubSetLoadedFromFile && hasFile)
		{
			fileUIVersion = (int)item[SPBuiltInFieldId._UIVersion];
			fileUIVersionLabel = (string)item[SPBuiltInFieldId._UIVersionString];
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/28/2016", "CachedListItemResourcePath"))
			{
				fileServerRelativePath = SPUrlUtility.CombineUrl(item.Web.ServerRelativePath, item.Path);
			}
			else
			{
				fileServerRelativePath = SPResourcePath.FromDecodedUrl(CommonUtilities.EnsureEndsWithPathSeparator(item.Web.ServerRelativeUrl) + item.Url);
			}
		}
	}

	private static void EnsureFieldInfo(ref List<FieldMetaData> fieldInfo, SPListItem item)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		string key = "FIELDINFO_CONTEXT" + item.ParentList.ID.ToString();
		if (fieldInfo != null)
		{
			return;
		}
		if (HttpContext.Current != null && CommonUtility.TryGetCurrentContextSite() != null && HttpContext.Current.Items.Contains(key))
		{
			fieldInfo = HttpContext.Current.Items[key] as List<FieldMetaData>;
			return;
		}
		fieldInfo = new List<FieldMetaData>();
		bool containsAllFields = item.ListItems.QueryFieldNames.Count == ((SPBaseCollection)((SPItem)item).Fields).Count;
		StringEnumerator enumerator = item.ListItems.QueryFieldNames.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				FieldMetaData item2 = default(FieldMetaData);
				SPField fieldByInternalName = ((SPItem)item).Fields.GetFieldByInternalName(current);
				item2.id = fieldByInternalName.Id;
				item2.title = string.Intern(fieldByInternalName.Title);
				item2.type = fieldByInternalName.Type;
				item2.internalName = string.Intern(fieldByInternalName.InternalName);
				item2.guidAsString = string.Intern(fieldByInternalName.Id.ToString());
				item2.containsAllFields = containsAllFields;
				fieldInfo.Add(item2);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		if (HttpContext.Current != null && CommonUtility.TryGetCurrentContextSite() != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexGenericUnexperiment1))
		{
			HttpContext.Current.Items[key] = fieldInfo;
		}
	}

	private void FetchAllFields()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		if (allFieldsCached)
		{
			return;
		}
		lock (objectLock)
		{
			SPListItem val = null;
			if (allFieldsCached)
			{
				return;
			}
			if (HttpContext.Current != null && SPContext.Current != null && ((string.Compare(CommonUtilities.CurrentUri.AbsolutePath, base.ID, StringComparison.OrdinalIgnoreCase) == 0 && IsMajorVersion && (int)SPContext.Current.FileLevel == 1) || (IsCheckedOutVersion && (int)SPContext.Current.FileLevel == 255) || (!IsMajorVersion && !isCheckedOutVersion && (int)SPContext.Current.FileLevel == 2)))
			{
				val = SPContext.Current.ListItem;
			}
			SPSite val2 = null;
			SPWeb val3 = null;
			try
			{
				if (val == null)
				{
					bool isSuperUser;
					if (IsMajorVersion)
					{
						val2 = base.ObjectFactory.SuperReaderSite;
						isSuperUser = false;
					}
					else
					{
						val2 = base.ObjectFactory.SuperUserSite;
						isSuperUser = true;
					}
					val3 = CachedArea.GetIdentityWeb(base.WebId, val2, isSuperUser);
					val = val3.Lists[listId].GetItemById(ListItemId);
				}
				int estimatedMemorySize = cachedFields.EstimatedMemorySize;
				FieldCache fieldCache = new FieldCache(((SPBaseCollection)((SPItem)val).Fields).Count);
				foreach (SPField item in (SPBaseCollection)((SPItem)val).Fields)
				{
					SPField val4 = item;
					FieldMetaData field = new FieldMetaData
					{
						id = val4.Id,
						internalName = string.Intern(val4.InternalName),
						title = string.Intern(val4.Title),
						type = val4.Type,
						guidAsString = string.Intern(val4.Id.ToString())
					};
					object obj = GetValueByIndex(val, field);
					if (obj is string value)
					{
						obj = StringShrinker.ShrinkString(value);
					}
					fieldCache.SetValue(field.guidAsString, field.internalName, field.title, obj);
				}
				AdjustEstimatedSize(checked(fieldCache.EstimatedMemorySize - estimatedMemorySize), updateCacheTotal: true);
				cachedFields = fieldCache;
				allFieldsCached = true;
			}
			finally
			{
				CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val3);
				CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val2);
			}
		}
	}

	public static bool IsCheckedOutToCurrentUser(ICachedListItem item)
	{
		if (item != null && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && item.CheckedOutByUserId == ((SPMember)SPContext.Current.Web.CurrentUser).ID)
		{
			return true;
		}
		return false;
	}

	public static bool IsCheckedOutToCurrentUser(SPListItem item)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		if (item != null && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && ((SPItem)item).Fields.Contains(SPBuiltInFieldId.CheckoutUser) && item[SPBuiltInFieldId.CheckoutUser] is string text)
		{
			SPFieldLookupValue val = new SPFieldLookupValue(text);
			return val.LookupId == ((SPMember)SPContext.Current.Web.CurrentUser).ID;
		}
		return false;
	}

	private void GetVersionInfo(SPListItem item, SPListItem alternateItem)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		if ((int)item.Level == 1)
		{
			isMajorVersion = true;
		}
		if ((int)item.Level == 2)
		{
			hasMinorVersion = true;
		}
		if ((int)item.Level == 255)
		{
			isCheckedOutVersion = true;
		}
		if (alternateItem != null)
		{
			if ((int)alternateItem.Level == 1)
			{
				hasMajorVersion = true;
			}
			if ((int)alternateItem.Level == 2)
			{
				hasMinorVersion = true;
			}
		}
		if (!hasMajorVersion)
		{
			hasMajorVersion = item.HasPublishedVersion;
		}
	}

	private void EnsureWorkflowInfoLoaded()
	{
		if (!workflowInfoLoaded)
		{
			GetWorkflowInfo();
		}
	}

	private void GetWorkflowInfo()
	{
		SPSite val = null;
		SPWeb val2 = null;
		SPListItem val3 = null;
		try
		{
			bool isSuperUser;
			if (IsMajorVersion)
			{
				val = base.ObjectFactory.SuperReaderSite;
				isSuperUser = false;
			}
			else
			{
				val = base.ObjectFactory.SuperUserSite;
				isSuperUser = true;
			}
			val2 = CachedArea.GetIdentityWeb(base.WebId, val, isSuperUser);
			val3 = val2.Lists[listId].GetItemById(ListItemId);
			GetWorkflowInfo(val3);
		}
		finally
		{
			CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val2);
			CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val);
		}
	}

	private void GetWorkflowInfo(SPListItem item)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		if (workflowInfoLoaded)
		{
			return;
		}
		lock (objectLock)
		{
			if (workflowInfoLoaded)
			{
				return;
			}
			defaultApprovalWorkflowId = item.ParentList.DefaultContentApprovalWorkflowId;
			SPWorkflowManager workflowManager = item.Web.Site.WorkflowManager;
			SPWorkflowCollection itemActiveWorkflows = workflowManager.GetItemActiveWorkflows(item);
			if (((SPBaseCollection)itemActiveWorkflows).Count > 0)
			{
				SPWorkflowTaskCollection tasks = item.Tasks;
				Dictionary<Guid, SPWorkflow> dictionary = new Dictionary<Guid, SPWorkflow>();
				foreach (SPWorkflow item3 in (SPBaseCollection)itemActiveWorkflows)
				{
					SPWorkflow val = item3;
					dictionary.Add(val.InstanceId, val);
				}
				foreach (SPWorkflowTask item4 in (SPBaseCollection)tasks)
				{
					SPWorkflowTask val2 = item4;
					SPWorkflow value = null;
					if (dictionary.TryGetValue(val2.WorkflowId, out value))
					{
						CachedWorkflow cachedWorkflow = new CachedWorkflow(value);
						bool flag = (bool)((SPListItem)val2)[SPBuiltInFieldId.Completed];
						List<FieldMetaData> fieldInfo = null;
						if (!flag)
						{
							CachedWorkflowTask item2 = new CachedWorkflowTask((SPListItem)(object)val2, null, NodeTypes.Custom, ((SPListItem)val2).UniqueId.ToString(), CachedAreaUtils.GetAreaId(((SPListItem)val2).Web), ((SPListItem)val2).Title, ((SPListItem)val2).Path, null, base.ObjectFactory, ref fieldInfo);
							cachedWorkflow.Tasks.Add(item2);
						}
						cachedWorkflows.Add(cachedWorkflow);
					}
				}
			}
			workflowInfoLoaded = true;
		}
	}

	public override bool UserHasRights(SPWeb contextWeb, SPBasePermissions permMask = (SPBasePermissions)1uL)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I8
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions permMask2 = permMask;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPPPLATNavOnPremWork) && (long)permMask == 1)
		{
			permMask2 = PermissionRequired;
		}
		return base.UserHasRights(contextWeb, permMask2);
	}

	public bool UserHasRights(SPWeb web)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return base.UserHasRights(web, PermissionRequired);
	}

	public override PortalSiteMapNode CreateSiteMapNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode)
	{
		return new PortalListItemSiteMapNode(webNode, this);
	}

	private void FlushRenderedFields()
	{
		AdjustEstimatedSize(checked(-renderedFieldsCacheSize));
		renderedFieldsCacheSize = 0;
		renderedFields = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<SPUrlZone, Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object>>();
		renderedFieldsTimeStamp = factory.CacheManager.RootWebTime;
	}

	public bool TryGetRenderedFieldValue(string key, out string value)
	{
		value = null;
		if (factory.CacheManager.RootWebTime != renderedFieldsTimeStamp)
		{
			lock (objectLock)
			{
				if (factory.CacheManager.RootWebTime != renderedFieldsTimeStamp)
				{
					FlushRenderedFields();
				}
			}
		}
		object value2;
		bool flag = RenderedFields.TryGetValue(key, out value2);
		if (flag && value2 != null)
		{
			value = value2.ToString();
		}
		return flag;
	}

	public void SetRenderedFieldValue(string key, string value)
	{
		checked
		{
			lock (objectLock)
			{
				Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object> threadSafeCache = RenderedFields;
				if (threadSafeCache.ContainsKey(key))
				{
					int num = CachedObjectUtils.EstimateSize(threadSafeCache[key]);
					AdjustEstimatedSize(-num);
					renderedFieldsCacheSize -= num;
				}
				object value2 = StringShrinker.ShrinkString(value);
				RenderedFields[key] = value2;
				AdjustEstimatedSize(value2);
				renderedFieldsCacheSize += CachedObjectUtils.EstimateSize(value2);
				AdjustEstimatedSize(35L, updateCacheTotal: true);
				renderedFieldsCacheSize += 35;
			}
		}
	}
}
