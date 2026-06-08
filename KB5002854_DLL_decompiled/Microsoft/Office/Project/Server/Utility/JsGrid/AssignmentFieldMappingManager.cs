using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal static class AssignmentFieldMappingManager
{
	private class MappedField
	{
		private string _mappedFieldKey;

		public string FieldKey { get; set; }

		public string MappedFieldKey
		{
			get
			{
				if (_mappedFieldKey != null)
				{
					return _mappedFieldKey;
				}
				return FieldKey;
			}
			set
			{
				_mappedFieldKey = value;
			}
		}

		public Func<INodeConsistencyQueryInterface, Guid, object> GetMappedValue { get; set; }

		public ProjectTableType TableType { get; set; }

		public uint? PropertyId { get; set; }

		public bool NotSupported { get; set; }
	}

	private static readonly IEnumerable<MappedField> MappedFields = new MappedField[20]
	{
		new MappedField
		{
			FieldKey = "TASK_PHY_PCT_COMP",
			TableType = ProjectTableType.Task,
			PropertyId = 36u
		},
		new MappedField
		{
			FieldKey = "TASK_ACT_DUR",
			TableType = ProjectTableType.Task,
			PropertyId = 30u
		},
		new MappedField
		{
			FieldKey = "TASK_PCT_COMP",
			TableType = ProjectTableType.Task,
			PropertyId = 34u
		},
		new MappedField
		{
			FieldKey = "TASK_IS_CRITICAL",
			TableType = ProjectTableType.Task
		},
		new MappedField
		{
			FieldKey = "TASK_IS_MILESTONE",
			TableType = ProjectTableType.Task,
			PropertyId = 184549430u
		},
		new MappedField
		{
			FieldKey = "TASK_PARENT_UID",
			MappedFieldKey = "TASK_SUMMARY_NAME",
			NotSupported = true
		},
		new MappedField
		{
			FieldKey = "TaskCVP",
			TableType = ProjectTableType.Task,
			NotSupported = true
		},
		new MappedField
		{
			FieldKey = "TaskSVP",
			TableType = ProjectTableType.Task,
			NotSupported = true
		},
		new MappedField
		{
			FieldKey = "RES_NAME",
			TableType = ProjectTableType.Resource,
			PropertyId = 201326623u
		},
		new MappedField
		{
			FieldKey = "RES_BOOKING_TYPE",
			TableType = ProjectTableType.Resource,
			PropertyId = 201326628u
		},
		new MappedField
		{
			FieldKey = "MATERIAL_LABEL",
			TableType = ProjectTableType.Resource,
			GetMappedValue = GetMaterialLabel
		},
		new MappedField
		{
			FieldKey = "RES_TYPE",
			MappedFieldKey = "ResourceIsGeneric",
			NotSupported = true
		},
		new MappedField
		{
			FieldKey = "RES_TYPE",
			NotSupported = true
		},
		new MappedField
		{
			FieldKey = "RES_GROUP",
			TableType = ProjectTableType.Resource,
			NotSupported = true
		},
		new MappedField
		{
			FieldKey = "RES_ID",
			TableType = ProjectTableType.Resource,
			NotSupported = true
		},
		new MappedField
		{
			FieldKey = "RES_HYPERLINK_FRIENDLY_NAME",
			TableType = ProjectTableType.Resource,
			NotSupported = true
		},
		new MappedField
		{
			FieldKey = "RES_DEF_ASSN_OWNER",
			MappedFieldKey = "RES_DEF_ASSN_OWNER_NAME",
			TableType = ProjectTableType.Resource,
			NotSupported = true
		},
		new MappedField
		{
			FieldKey = "ASSN_OWNER_NAME",
			TableType = ProjectTableType.Resource,
			NotSupported = true
		},
		new MappedField
		{
			FieldKey = "ASSN_STATUS_MANAGER_NAME",
			TableType = ProjectTableType.Resource,
			NotSupported = true
		},
		new MappedField
		{
			FieldKey = "RES_IS_TEAM",
			TableType = ProjectTableType.Resource,
			NotSupported = true
		}
	};

	private static readonly IDictionary<string, IEnumerable<MappedField>> MappedFieldIdx = (from field in MappedFields
		group field by field.FieldKey).ToDictionary((Func<IGrouping<string, MappedField>, string>)((IGrouping<string, MappedField> grp) => grp.Key), (Func<IGrouping<string, MappedField>, IEnumerable<MappedField>>)((IGrouping<string, MappedField> grp) => grp));

	private static object GetMaterialLabel(INodeConsistencyQueryInterface qi, Guid key)
	{
		string text = null;
		if (PSUtility.TryGetObjectAsType<int?>(qi.GetValue(2, key, 201326640u), out var created) && created.Value == 1)
		{
			text = (string)qi.GetValue(2, key, 201326632u);
			if (text == null)
			{
				text = " ";
			}
		}
		return text;
	}

	private static Tuple<string, object> GetMappedValueFromNCCore(Guid entityUid, MappedField field, INodeConsistencyQueryInterface queryInterface, bool clearIfInvalid)
	{
		Tuple<string, object> result = null;
		if (field.NotSupported && clearIfInvalid)
		{
			result = new Tuple<string, object>(field.MappedFieldKey, null);
		}
		else if (field.GetMappedValue != null)
		{
			result = new Tuple<string, object>(field.MappedFieldKey, field.GetMappedValue(queryInterface, entityUid));
		}
		else if (field.PropertyId.HasValue)
		{
			result = new Tuple<string, object>(field.MappedFieldKey, queryInterface.GetValue((field.TableType == ProjectTableType.Task) ? 1 : 2, entityUid, field.PropertyId.Value));
		}
		return result;
	}

	public static IEnumerable<Tuple<string, object>> GetMappedValueFromNC(Guid entityUid, string fieldKey, INodeConsistencyQueryInterface queryInterface)
	{
		List<Tuple<string, object>> list = null;
		if (MappedFieldIdx.TryGetValue(fieldKey, out var value))
		{
			list = new List<Tuple<string, object>>();
			foreach (MappedField item in value)
			{
				Tuple<string, object> mappedValueFromNCCore = GetMappedValueFromNCCore(entityUid, item, queryInterface, clearIfInvalid: true);
				if (mappedValueFromNCCore != null)
				{
					list.Add(mappedValueFromNCCore);
				}
			}
		}
		return list;
	}

	public static IDictionary<string, object> GetAllInitialMappedValuesFromNC(Guid taskUid, Guid resUid, INodeConsistencyQueryInterface queryInterface)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (MappedField mappedField in MappedFields)
		{
			Tuple<string, object> mappedValueFromNCCore = GetMappedValueFromNCCore((mappedField.TableType == ProjectTableType.Task) ? taskUid : resUid, mappedField, queryInterface, clearIfInvalid: false);
			if (mappedValueFromNCCore != null)
			{
				dictionary[mappedValueFromNCCore.Item1] = mappedValueFromNCCore.Item2;
			}
		}
		return dictionary;
	}

	public static bool ShouldCopyValueFromDataRow(string fieldKey)
	{
		if (MappedFieldIdx.TryGetValue(fieldKey, out var value))
		{
			return value.Where((MappedField f) => f.MappedFieldKey == fieldKey && !f.PropertyId.HasValue && f.GetMappedValue == null).Any();
		}
		return false;
	}
}
