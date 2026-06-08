using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal;

internal sealed class EventCache
{
	private static readonly object sync = new object();

	private static EventCache instance;

	private readonly object instanceSync = new object();

	private BaseCommunityEventHandler[] handlers;

	private Guid[] fields;

	private Dictionary<string, EventChangeRecord> eventChangeRecords;

	public static EventCache Instance
	{
		get
		{
			if (instance == null)
			{
				lock (sync)
				{
					if (instance == null)
					{
						instance = new EventCache();
					}
				}
			}
			return instance;
		}
	}

	private EventCache()
	{
		eventChangeRecords = new Dictionary<string, EventChangeRecord>();
		InitializeHandlers();
		AggregateFields();
	}

	private void InitializeHandlers()
	{
		handlers = new BaseCommunityEventHandler[6]
		{
			new DiscussionListCommunityEventHandler(),
			new CategoriesListCommunityEventHandler(),
			new ReputationCommunityEventHandler(),
			new MembersListCommunityEventHandler(),
			new BadgesListCommunityEventHandler(),
			new CommunityNotificationsEventHandler()
		};
	}

	private void AggregateFields()
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		hashSet.Add(SPBuiltInFieldId.ID);
		BaseCommunityEventHandler[] array = handlers;
		foreach (BaseCommunityEventHandler baseCommunityEventHandler in array)
		{
			Guid[] requiredFields = baseCommunityEventHandler.RequiredFields;
			foreach (Guid item in requiredFields)
			{
				hashSet.Add(item);
			}
		}
		fields = new Guid[hashSet.Count];
		hashSet.CopyTo(fields);
	}

	public EventChangeRecord RecordChange(SPWeb web, SPItemEventProperties properties)
	{
		ULS.SendTraceTag(139279u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListEventReceiver.RecordChange: begin");
		EventChangeRecord eventChangeRecord = new EventChangeRecord(web, properties, fields);
		string hash = eventChangeRecord.Hash;
		ULS.SendTraceTag(139280u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListEventReceiver.RecordChange: cache add - list: " + properties.ListId.ToString("D") + ", hash: " + hash);
		lock (instanceSync)
		{
			eventChangeRecords.Add(hash, eventChangeRecord);
		}
		ULS.SendTraceTag(139281u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListEventReceiver.RecordChange: end");
		return eventChangeRecord;
	}

	public EventChangeRecord HandleChange(SPWeb web, SPItemEventProperties properties)
	{
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Invalid comparison between I4 and Unknown
		ULS.SendTraceTag(139282u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListEventReceiver.HandleChange: begin");
		EventChangeRecord value = null;
		SPList val = null;
		lock (instanceSync)
		{
			foreach (EventChangeRecord value2 in eventChangeRecords.Values)
			{
				val = value2.GetList("properties");
				if (val == null || !(val.ID == properties.ListId))
				{
					val = null;
					continue;
				}
				break;
			}
		}
		bool flag = false;
		string text = null;
		if (val != null)
		{
			text = EventChangeRecord.ComputeHash(val, properties, fields);
			lock (instanceSync)
			{
				flag = eventChangeRecords.TryGetValue(text, out value);
				if (flag)
				{
					eventChangeRecords.Remove(text);
				}
			}
		}
		if (flag)
		{
			value.Web = web;
			object significantValue = BaseCommunityEventHandler.GetSignificantValue(value[SPBuiltInFieldId.ID]);
			int num = BaseCommunityEventHandler.ParseAsInt(significantValue);
			if (num != 0)
			{
				ULS.SendTraceTag(139283u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListEventReceiver.HandleChange: cache hit - list: " + properties.ListId.ToString("D") + ", item: " + num.ToString(CultureInfo.InvariantCulture));
			}
			value.AddPostEventFieldValues(properties, fields);
			BaseCommunityEventHandler[] array = handlers;
			foreach (BaseCommunityEventHandler baseCommunityEventHandler in array)
			{
				if (baseCommunityEventHandler.HandledTemplateType == (int)val.BaseTemplate || baseCommunityEventHandler.HandledTemplateType == BaseCommunityEventHandler.HandleAllTemplateTypes)
				{
					baseCommunityEventHandler.HandleEvent(properties, value);
				}
			}
			value.UpdateDirtyItems();
		}
		else
		{
			ULS.SendTraceTag(139284u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListEventReceiver.HandleChange: cache miss - list: " + properties.ListId.ToString("D") + ", hash: " + text);
		}
		ULS.SendTraceTag(139285u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListEventReceiver.HandleChange: end");
		return value;
	}

	public void HandlePreChange(EventChangeRecord record, SPItemEventProperties properties)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between I4 and Unknown
		ULS.SendTraceTag(1872151u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListEventReceiver.HandlePreChange: begin");
		SPList list = record.GetList("properties", () => properties.List);
		if (list != null)
		{
			SPListTemplateType baseTemplate = list.BaseTemplate;
			BaseCommunityEventHandler[] array = handlers;
			foreach (BaseCommunityEventHandler baseCommunityEventHandler in array)
			{
				if (baseCommunityEventHandler.HandledTemplateType == (int)baseTemplate || baseCommunityEventHandler.HandledTemplateType == BaseCommunityEventHandler.HandleAllTemplateTypes)
				{
					baseCommunityEventHandler.HandlePreEvent(record, properties);
				}
			}
			record.UpdateDirtyItems();
			record.RemoveListItem(list, properties.ListItemId);
		}
		ULS.SendTraceTag(1872152u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListEventReceiver.HandlePreChange: end");
	}
}
