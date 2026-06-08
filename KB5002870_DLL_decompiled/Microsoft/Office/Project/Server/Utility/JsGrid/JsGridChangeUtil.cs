using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class JsGridChangeUtil
{
	public static void FilterOutPropUpdatesNotInView(IPlatformContext ctx, ViewConstants.ViewType viewType, IList<Change> processedChanges, Predicate<string> shouldForceSerializeField)
	{
		foreach (Change processedChange in processedChanges)
		{
			processedChange.Updates = processedChange.Updates.OfType<Update>().Where(delegate(Update upd)
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				bool flag = (int)upd.Type != 2;
				if (!flag)
				{
					PropUpdate val = (PropUpdate)(object)((upd is PropUpdate) ? upd : null);
					flag = GanttManager.IsFieldNeededForGantt(val.FieldKey) || shouldForceSerializeField(val.FieldKey) || ctx.IsFieldInView(val.FieldKey, viewType);
					if (!flag && val.FieldKey.EndsWith("_GI"))
					{
						string sqlName = val.FieldKey.Substring(0, val.FieldKey.Length - 3);
						flag = ctx.IsFieldInView(sqlName, viewType);
					}
				}
				return flag;
			}).ToList();
		}
	}

	public static void FilterOutInitialChanges(IEnumerable<Change> initialChanges, IEnumerable<Change> changesToProcess, Predicate<Update> fnShouldSendUpdate)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Invalid comparison between Unknown and I4
		HashSet<KeyValuePair<Guid, UpdateType>> hashSet = (from upd in initialChanges.GetUpdates()
			where (int)upd.Type == 0 || (int)upd.Type == 3
			select upd).ToSet((Update upd) => new KeyValuePair<Guid, UpdateType>((Guid)upd.RecordKey, upd.Type));
		Dictionary<object, SortedDictionary<int, Update>> initialPropUpdates = new Dictionary<object, SortedDictionary<int, Update>>();
		foreach (Change chg in initialChanges)
		{
			chg.Updates.Where((Update upd) => (int)upd.Type == 2).Apply(delegate(Update upd)
			{
				object key2 = MakeKeyForUpdate(upd);
				if (!initialPropUpdates.ContainsKey(key2))
				{
					initialPropUpdates[key2] = new SortedDictionary<int, Update>();
				}
				if (!initialPropUpdates[key2].ContainsKey(chg.ChangeNumber))
				{
					initialPropUpdates[key2].Add(chg.ChangeNumber, upd);
				}
			});
		}
		foreach (Change item in changesToProcess)
		{
			HashSet<Update> toRemove = new HashSet<Update>();
			for (int num = 0; num < item.Updates.Count; num++)
			{
				Update val = item.Updates[num];
				if (hashSet.Contains(new KeyValuePair<Guid, UpdateType>((Guid)val.RecordKey, val.Type)) || (fnShouldSendUpdate != null && !fnShouldSendUpdate(val)))
				{
					toRemove.Add(val);
				}
				else
				{
					if ((int)val.Type != 2)
					{
						continue;
					}
					object key = MakeKeyForUpdate(val);
					if (!initialPropUpdates.ContainsKey(key))
					{
						continue;
					}
					Update val2 = null;
					foreach (int item2 in initialPropUpdates[key].Keys.ToList())
					{
						if (item.ChangeNumber == -1 || item.ChangeNumber >= item2)
						{
							val2 = initialPropUpdates[key][item2];
							initialPropUpdates[key].Remove(item2);
							continue;
						}
						break;
					}
					if (val2 != null && UpdatesEqual(val2, val))
					{
						toRemove.Add(val);
					}
				}
			}
			item.Updates = item.Updates.Where((Update upd) => !toRemove.Contains(upd)).ToList();
		}
	}

	private static bool UpdatesEqual(Update x, Update y)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		bool result = false;
		if (x.Type == y.Type)
		{
			if ((int)x.Type == 0 || (int)x.Type == 3)
			{
				result = x.RecordKey.Equals(y.RecordKey);
			}
			else if ((int)x.Type == 2)
			{
				PropUpdate val = (PropUpdate)(object)((x is PropUpdate) ? x : null);
				PropUpdate val2 = (PropUpdate)(object)((y is PropUpdate) ? y : null);
				result = string.Equals(val.FieldKey, val2.FieldKey, StringComparison.Ordinal) && val.NewProp.DataValue == null == (val2.NewProp.DataValue == null) && (val.NewProp.DataValue == null || val.NewProp.DataValue.Equals(val2.NewProp.DataValue)) && string.Equals(val.NewProp.LocalizedValue, val2.NewProp.LocalizedValue, StringComparison.Ordinal);
			}
		}
		return result;
	}

	public static void FilterChanges(IPlatformContext ctx, IEnumerable<Change> initialChanges, IList<Change> processedChanges, Predicate<string> shouldForceSerializeField, ViewConstants.ViewType viewType, Predicate<Update> fnShouldSendUpdate)
	{
		FilterOutPropUpdatesNotInView(ctx, viewType, processedChanges, shouldForceSerializeField);
		FilterOutInitialChanges(initialChanges, processedChanges, fnShouldSendUpdate);
	}

	private static object MakeKeyForUpdate(Update upd)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		object result = null;
		if ((int)upd.Type == 3 || (int)upd.Type == 0)
		{
			result = upd.RecordKey;
		}
		else if ((int)upd.Type == 2)
		{
			PropUpdate val = (PropUpdate)(object)((upd is PropUpdate) ? upd : null);
			result = new KeyValuePair<object, string>(((Update)val).RecordKey, val.FieldKey);
		}
		return result;
	}

	public static NormalizedGridChangeList GetNormalizedChanges(IPlatformContext ctx, string changesJson, ViewConstants.ViewType viewType, PJTextConvGenerator tcGen, Func<Guid, CustomFieldDefinition> localCfRetriever)
	{
		try
		{
			NormalizedGridChangeList normalizedGridChangeList = new NormalizedGridChangeList(ctx, viewType, tcGen);
			normalizedGridChangeList.PopulateFromJson(changesJson, localCfRetriever);
			return normalizedGridChangeList;
		}
		catch (SerializationException ex)
		{
			ULS.SendTraceTag(1155978u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Failed to deserialized json changes: {0}", PIIUtility.FormatForPIIScrub(changesJson));
			ULS.SendTraceTag(1155979u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "{0}", ex);
		}
		return null;
	}

	public static IEnumerable<Change> GetUserChangesFromJson(IPlatformContext context, string changesJson, ViewConstants.ViewType viewType)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		CellPropTypeIdRetriever val = null;
		try
		{
			object obj = (object)(ObjectBuilderFromSerialized)delegate(string propTypeId, string serializedValue, out object createdObject)
			{
				return ProjectGridSerializerPopulator.TryBuildObjectFromPropTypeIdAndSerializedValue(propTypeId, serializedValue, out createdObject);
			};
			if (val == null)
			{
				val = (CellPropTypeIdRetriever)((object recordKey, string fieldKey) => ConversionTypeManager.GetConversionType(context, fieldKey, viewType).ToString());
			}
			IEnumerable<Change> changesFromJson = GridSerializer.GetChangesFromJson<Guid>(changesJson, (IEnumerable<Type>)null, (ObjectBuilderFromSerialized)obj, val);
			Dictionary<int, Change> dictionary = changesFromJson.ToDictionary((Change chg) => chg.ChangeNumber);
			if (changesFromJson.Count() > dictionary.Count)
			{
				throw new InvalidOperationException("tried to add a change when there was already one with the same key present in the list.");
			}
			SortedList<int, Change> sortedList = new SortedList<int, Change>(dictionary);
			return sortedList.Values;
		}
		catch (SerializationException ex)
		{
			ULS.SendTraceTag(2209557u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Failed to deserialized json changes: {0}", PIIUtility.FormatForPIIScrub(changesJson));
			ULS.SendTraceTag(2209558u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "{0}", ex);
		}
		return null;
	}
}
