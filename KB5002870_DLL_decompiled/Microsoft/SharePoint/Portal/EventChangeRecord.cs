using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Social;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Portal;

internal class EventChangeRecord : Dictionary<Guid, NGenKeyValuePair<object, object>>
{
	public class Constants
	{
		public const string MembersList = "members";

		public const string DiscussionsList = "discusssions";

		public const string PropertiesList = "properties";

		public const string CategoriesList = "categories";

		public const string BadgesList = "badges";
	}

	private string hash;

	private SPEventReceiverType eventType;

	private static Dictionary<Guid, string> fieldMappings;

	private Dictionary<string, SPListItem> items;

	private Dictionary<string, SPList> lists;

	private Dictionary<string, SPFieldUserValue> users;

	private List<SPListItem> dirtyItems;

	private List<SPListItem> dirtyItemsNoVersion;

	private Guid propertiesListId;

	private static readonly Guid computerHashKillswitch = new Guid("481DA6BC-DFB5-4788-8E80-01454C64716B");

	private static readonly HashSet<Guid> dbGeneratedFields = new HashSet<Guid>(new Guid[6]
	{
		SPBuiltInFieldId.ParentFolderId,
		SPBuiltInFieldId.ID,
		SPBuiltInFieldId.Created,
		SPBuiltInFieldId.Author,
		SPBuiltInFieldId.LastReplyBy,
		SPBuiltInFieldId.DiscussionLastUpdated
	});

	public string Hash => hash;

	public SPSocialPostCreationData SocialPostCreationData { get; set; }

	public SPEventReceiverType EventType => eventType;

	public List<ItemCache> ChildItems { get; set; }

	public SPWeb Web { get; set; }

	public EventChangeRecord(SPWeb web)
	{
		items = new Dictionary<string, SPListItem>();
		lists = new Dictionary<string, SPList>();
		users = new Dictionary<string, SPFieldUserValue>();
		dirtyItems = new List<SPListItem>();
		dirtyItemsNoVersion = new List<SPListItem>();
		Web = web;
	}

	public EventChangeRecord(SPWeb web, SPItemEventProperties properties, Guid[] fields)
		: this(web)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		propertiesListId = properties.ListId;
		SPList list = GetList("properties");
		hash = ComputeHash(list, properties, fields);
		eventType = ((SPEventPropertiesBase)properties).EventType;
		SPListItem val = null;
		val = (((int)eventType == 1) ? properties.ListItem : GetListItem(list, properties.ListItemId));
		foreach (Guid guid in fields)
		{
			object key = null;
			if (val != null)
			{
				try
				{
					key = val[guid];
				}
				catch (ArgumentException)
				{
				}
			}
			Add(guid, new NGenKeyValuePair<object, object>(key, null));
		}
		if ((int)((SPEventPropertiesBase)properties).EventType != 3 || properties.ListItem.Folder == null || ((SPItem)properties.ListItem).ID != ((SPItem)properties.ListItem.Folder.Item).ID)
		{
			return;
		}
		ChildItems = new List<ItemCache>();
		SPQuery val2 = new SPQuery();
		val2.Folder = properties.ListItem.Folder;
		SPListItemCollection val3 = properties.ListItem.ParentList.GetItems(val2);
		foreach (SPListItem item in (SPBaseCollection)val3)
		{
			SPListItem val4 = item;
			object author = ((!((SPItem)val4).Fields.Contains(SPBuiltInFieldId.Author)) ? null : val4[SPBuiltInFieldId.Author]);
			int likesCount = (((SPItem)val4).Fields.Contains(CommunitiesConstants.ContentReputation_LikesCount_FieldId) ? BaseCommunityEventHandler.ParseAsInt(val4[CommunitiesConstants.ContentReputation_LikesCount_FieldId]) : 0);
			string ratings = ((!((SPItem)val4).Fields.Contains(RatingsFeatureConstants.RatingsFieldGuid_Ratings)) ? string.Empty : BaseCommunityEventHandler.ParseAsString(val4[RatingsFeatureConstants.RatingsFieldGuid_Ratings]));
			ChildItems.Add(new ItemCache(author, likesCount, ratings));
		}
	}

	internal void AddPostEventFieldValues(SPItemEventProperties properties, Guid[] fieldIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Invalid comparison between Unknown and I4
		eventType = ((SPEventPropertiesBase)properties).EventType;
		propertiesListId = properties.ListId;
		if ((int)((SPEventPropertiesBase)properties).EventType == 10003)
		{
			return;
		}
		SPList list = GetList("properties");
		SPListItem listItem = GetListItem(list, properties.ListItemId);
		if (listItem != null)
		{
			Dictionary<string, NGenKeyValuePair<Guid, bool>> dictionary = new Dictionary<string, NGenKeyValuePair<Guid, bool>>();
			foreach (Guid guid in fieldIds)
			{
				string fieldName = GetFieldName(list, guid);
				if (!string.IsNullOrEmpty(fieldName))
				{
					dictionary[fieldName] = new NGenKeyValuePair<Guid, bool>(guid, value: false);
				}
			}
			bool flag = false;
			foreach (DictionaryEntry afterProperty in properties.AfterProperties)
			{
				flag = true;
				string key = (string)afterProperty.Key;
				if (dictionary.ContainsKey(key))
				{
					Guid key2 = dictionary[key].Key;
					dictionary[key] = new NGenKeyValuePair<Guid, bool>(key2, value: true);
					base[key2] = new NGenKeyValuePair<object, object>(base[key2].Key, afterProperty.Value);
				}
			}
			if ((int)((SPEventPropertiesBase)properties).EventType == 10001 && !flag)
			{
				SPListItem val = listItem;
				foreach (Guid guid2 in fieldIds)
				{
					string fieldName2 = GetFieldName(list, guid2);
					if (!string.IsNullOrEmpty(fieldName2))
					{
						dictionary[fieldName2] = new NGenKeyValuePair<Guid, bool>(guid2, value: true);
						object value = ((FunctionalityEnablers.TryGetField(((SPItem)val).Fields, guid2) != null) ? val[guid2] : null);
						base[guid2] = new NGenKeyValuePair<object, object>(base[guid2].Key, value);
					}
				}
			}
			{
				foreach (NGenKeyValuePair<Guid, bool> value3 in dictionary.Values)
				{
					Guid key3 = value3.Key;
					if (!value3.Value)
					{
						object obj = null;
						object value2 = null;
						if (((SPItem)listItem).Fields.Contains(key3))
						{
							obj = base[key3].Key;
							value2 = (IsDBGeneratedField(key3) ? listItem[key3] : obj);
						}
						base[key3] = new NGenKeyValuePair<object, object>(obj, value2);
					}
				}
				return;
			}
		}
		ULS.SendTraceTag(139275u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListEventReceiver.AddPostEventFieldValues: unexpected null item received");
	}

	public static string ComputeHash(SPList list, SPItemEventProperties properties, Guid[] fields)
	{
		return ComputeHashHelper(list, properties, fields);
	}

	public SPList GetList(string key)
	{
		if (!lists.TryGetValue(key, out var value) && key == "properties")
		{
			value = Web.Lists[propertiesListId];
			lists.Add(key, value);
		}
		return value;
	}

	public SPList GetList(string key, SPListProvider provider)
	{
		if (!lists.TryGetValue(key, out var value))
		{
			value = provider();
			lists.Add(key, value);
		}
		return value;
	}

	public SPListItem GetListItem(SPList list, int listItemId)
	{
		return GetListItem(list, listItemId, () => (listItemId > 0) ? list.GetItemById(listItemId) : null);
	}

	public SPListItem GetListItem(SPList list, int listItemId, SPListItemProvider provider)
	{
		string key = listItemId.ToString(CultureInfo.InvariantCulture) + ":" + list.ID.ToString("B");
		if (!items.TryGetValue(key, out var value))
		{
			value = provider();
			items.Add(key, value);
		}
		return value;
	}

	public void RemoveListItem(SPList list, int listItemId)
	{
		if (listItemId > 0)
		{
			string key = listItemId.ToString(CultureInfo.InvariantCulture) + ":" + list.ID.ToString("B");
			items.Remove(key);
		}
	}

	public SPFieldUserValue GetUser(string userId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_002a: Expected O, but got Unknown
		if (!users.TryGetValue(userId, out var value))
		{
			Dictionary<string, SPFieldUserValue> dictionary = users;
			SPFieldUserValue val = new SPFieldUserValue(Web, userId);
			value = val;
			dictionary.Add(userId, val);
		}
		return value;
	}

	public void AddDirtyItem(SPListItem item, bool incrementListItemVersion = true)
	{
		if (!dirtyItems.Contains(item))
		{
			dirtyItems.Add(item);
			if (!incrementListItemVersion)
			{
				dirtyItemsNoVersion.Add(item);
			}
		}
		else if (incrementListItemVersion && dirtyItemsNoVersion.Contains(item))
		{
			dirtyItemsNoVersion.Remove(item);
		}
	}

	public void UpdateDirtyItems()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			ULS.SendTraceTag(4788684u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "UpdateDirtyItems start");
			foreach (SPListItem dirtyItem in dirtyItems)
			{
				FunctionalityEnablers.CommunityListType communityListType = FunctionalityEnablers.CommunityListType.None;
				try
				{
					communityListType = FunctionalityEnablers.GetCommunityListType(dirtyItem);
					dirtyItem.SystemUpdate(!dirtyItemsNoVersion.Contains(dirtyItem));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4788685u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Unexpected, "UpdateDirtyItems(): Exception while updating item ID: {0}, list type: {1}, exception: {2}", ((SPItem)dirtyItem).ID, communityListType, ex);
					stringBuilder.AppendFormat("item ID: {0}, list type: {1};", ((SPItem)dirtyItem).ID, communityListType);
				}
			}
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				ULS.SendTraceTag(4788686u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "UpdateDirtyItems failure: {0}", stringBuilder);
			}
			else
			{
				ULS.SendTraceTag(4788687u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "UpdateDirtyItems success");
			}
		}
		finally
		{
			dirtyItems.Clear();
			dirtyItemsNoVersion.Clear();
		}
	}

	private static bool IsDBGeneratedField(Guid fieldId)
	{
		return dbGeneratedFields.Contains(fieldId);
	}

	private static string GetFieldName(SPList list, Guid guid)
	{
		if (fieldMappings == null)
		{
			fieldMappings = new Dictionary<Guid, string>();
		}
		if (!fieldMappings.TryGetValue(guid, out var value))
		{
			try
			{
				SPField val = list.Fields[guid];
				if (val != null)
				{
					value = val.InternalName;
				}
				if (!string.IsNullOrEmpty(value))
				{
					fieldMappings.Add(guid, value);
				}
				else
				{
					ULS.SendTraceTag(139276u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListEventReceiver.GetFieldName: unexpected field name: {0}, for given guid : {1}", value, guid.ToString("D"));
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(139277u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListEventReceiver.GetFieldName: unexpected field guid received. id: " + guid.ToString("D") + ".error: " + ex.ToString());
			}
		}
		return value;
	}

	private static void AppendHash(StringBuilder builder, string str)
	{
		builder.AppendFormat("{0}:{1}_", str.Length.ToString(CultureInfo.InvariantCulture), (str != null) ? (">" + str + "<") : "<null>");
	}

	private static string GetEventName(SPEventReceiverType eventType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected I4, but got Unknown
		string text = null;
		switch (eventType - 1)
		{
		default:
			switch (eventType - 10001)
			{
			case 0:
				return "ItemAdded";
			case 1:
				return "ItemUpdated";
			case 2:
				return "ItemDeleted";
			default:
				ULS.SendTraceTag(139278u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListEventReceiver.GetEventName: unexpected list event received");
				return "Unexpected event";
			}
		case 0:
			return "ItemAdded";
		case 1:
			return "ItemUpdated";
		case 2:
			return "ItemDeleted";
		}
	}

	private static bool HasItemId(SPEventReceiverType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if ((int)type != 2 && (int)type != 10002 && (int)type != 3)
		{
			return (int)type == 10003;
		}
		return true;
	}

	private static bool HasAfterProperties(SPEventReceiverType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if ((int)type != 1 && (int)type != 10001 && (int)type != 2)
		{
			return (int)type == 10002;
		}
		return true;
	}

	private static string ComputeHashHelper(SPList list, SPItemEventProperties properties, Guid[] fieldIds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		AppendHash(stringBuilder, properties.ListId.ToString("D"));
		AppendHash(stringBuilder, GetEventName(((SPEventPropertiesBase)properties).EventType));
		SPEventReceiverType type = ((SPEventPropertiesBase)properties).EventType;
		if (HasItemId(type))
		{
			AppendHash(stringBuilder, properties.ListItemId.ToString(CultureInfo.InvariantCulture));
		}
		checked
		{
			if (HasAfterProperties(type))
			{
				if (!SPKillSwitch.IsActivated(computerHashKillswitch, "2017/07/07", "ComputerHashKillswitch"))
				{
					List<string> list2 = new List<string>();
					for (int i = 0; i < fieldIds.Length; i++)
					{
						string fieldName = GetFieldName(list, fieldIds[i]);
						if (!string.IsNullOrEmpty(fieldName))
						{
							list2.Add(fieldName);
						}
					}
					for (int j = 0; j < list2.Count; j++)
					{
						if (properties.AfterProperties[list2[j]] != null)
						{
							AppendHash(stringBuilder, list2[j]);
							string str = properties.AfterProperties[list2[j]].ToString();
							AppendHash(stringBuilder, str);
						}
					}
				}
				else
				{
					Dictionary<string, Guid> dictionary = new Dictionary<string, Guid>();
					foreach (Guid guid in fieldIds)
					{
						string fieldName2 = GetFieldName(list, guid);
						if (!string.IsNullOrEmpty(fieldName2))
						{
							dictionary[fieldName2] = guid;
						}
					}
					foreach (DictionaryEntry afterProperty in properties.AfterProperties)
					{
						string text = (string)afterProperty.Key;
						if (dictionary.ContainsKey(text))
						{
							AppendHash(stringBuilder, text);
							string str2 = afterProperty.Value.ToString();
							AppendHash(stringBuilder, str2);
						}
					}
				}
			}
			return stringBuilder.ToString();
		}
	}
}
