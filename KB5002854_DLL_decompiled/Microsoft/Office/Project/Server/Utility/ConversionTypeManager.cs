using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Utility;

internal class ConversionTypeManager
{
	private static readonly IDictionary<ViewConstants.ViewType, IDictionary<string, ConversionType>> _nonViewFields = new Dictionary<ViewConstants.ViewType, IDictionary<string, ConversionType>>
	{
		{
			ViewConstants.ViewType.PROJECT,
			GetProjectNonViewFields()
		},
		{
			ViewConstants.ViewType.RESOURCEASSN,
			new Dictionary<string, ConversionType> { 
			{
				"ASSN_STOP_DATE",
				ConversionType.FinishDate
			} }
		},
		{
			ViewConstants.ViewType.ANALYSIS,
			new Dictionary<string, ConversionType>
			{
				{
					Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName,
					ConversionType.Guid
				},
				{
					Planner.StartDateColumnName,
					ConversionType.StartDate
				},
				{
					Planner.FinishDateColumnName,
					ConversionType.FinishDate
				}
			}
		},
		{
			ViewConstants.ViewType.MYWORK,
			new Dictionary<string, ConversionType>
			{
				{
					"AssignmentProcessStatus",
					ConversionType.String
				},
				{
					"AssignmentProcessStatusCode",
					ConversionType.Number
				},
				{
					"ASSN_STOP_DATE",
					ConversionType.FinishDate
				}
			}
		},
		{
			ViewConstants.ViewType.ENGAGEMENT,
			new Dictionary<string, ConversionType>
			{
				{
					"STATUS",
					ConversionType.EngagementStatus
				},
				{
					"START_DATE",
					ConversionType.StartDate
				},
				{
					"FINISH_DATE",
					ConversionType.FinishDateRoundedDown
				},
				{
					"COMMITTED_MAX_UNITS",
					ConversionType.Units
				},
				{
					"COMMITTED_WORK",
					ConversionType.Work
				},
				{
					"PROPOSED_MAX_UNITS",
					ConversionType.Units
				},
				{
					"PROPOSED_WORK",
					ConversionType.Work
				},
				{
					"PROPOSED_FINISH_DATE",
					ConversionType.FinishDateRoundedDown
				},
				{
					"COMMITTED_FINISH_DATE",
					ConversionType.FinishDateRoundedDown
				},
				{
					"PROPOSED_START_DATE",
					ConversionType.StartDate
				},
				{
					"COMMITTED_START_DATE",
					ConversionType.StartDate
				},
				{
					"MAX_UNITS",
					ConversionType.Units
				},
				{
					"WORK",
					ConversionType.Work
				}
			}
		},
		{
			ViewConstants.ViewType.NONE,
			new Dictionary<string, ConversionType>
			{
				{
					"MD_PROP_NAME",
					ConversionType.String
				},
				{
					"WEIGHT",
					ConversionType.PercentWithDecimals
				},
				{
					"MIN_VALUE",
					ConversionType.Number
				},
				{
					"MAX_VALUE",
					ConversionType.Number
				}
			}
		}
	};

	private static readonly IDictionary<string, ConversionType> _deprecatedNonViewFields = new Dictionary<string, ConversionType>
	{
		{
			"TASK_UID",
			ConversionType.Guid
		},
		{
			"ASSN_UID",
			ConversionType.Guid
		},
		{
			"RES_UID",
			ConversionType.Guid
		},
		{
			"PROJ_UID",
			ConversionType.Guid
		},
		{
			"CUSTOM_FIELD_UID",
			ConversionType.Guid
		},
		{
			"TASK_PARENT_UID",
			ConversionType.Guid
		},
		{
			"PREDS",
			ConversionType.Link
		},
		{
			"SUCCESSORS",
			ConversionType.String
		},
		{
			"WASSN_REMOVED_BY_RES",
			ConversionType.BOOL
		},
		{
			"TASK_OPTINDX",
			ConversionType.Double
		},
		{
			"TASK_IS_SUMMARY",
			ConversionType.BOOL
		},
		{
			"TASK_IS_MILESTONE",
			ConversionType.YesNo
		},
		{
			"TASK_IS_CRITICAL",
			ConversionType.BOOL
		},
		{
			"TASK_IS_MANUAL",
			ConversionType.TaskMode
		},
		{
			"TASK_IS_SUBPROJ",
			ConversionType.BOOL
		},
		{
			"TASK_IS_PROJECT_SUMMARY",
			ConversionType.BOOL
		},
		{
			"TASK_IS_EXTERNAL",
			ConversionType.BOOL
		},
		{
			"TASK_IS_ACTIVE",
			ConversionType.BOOL
		},
		{
			"TASK_COMPLETE_THROUGH",
			ConversionType.Date
		},
		{
			"TB_BASE_START",
			ConversionType.StartDate
		},
		{
			"TB_BASE_FINISH",
			ConversionType.FinishDate
		},
		{
			"TASK_COMMITMENT_TYPE",
			ConversionType.Long
		}
	};

	private static IDictionary<string, ConversionType> GetProjectNonViewFields()
	{
		Dictionary<string, ConversionType> dictionary = new Dictionary<string, ConversionType>();
		dictionary.Add("TASK_SCHED_START_PREVIOUS", ConversionType.StartDate);
		dictionary.Add("TASK_SCHED_FINISH_PREVIOUS", ConversionType.FinishDate);
		dictionary.Add("TASK_PCT_COMP_PREVIOUS", ConversionType.Percent);
		dictionary.Add("TASK_DUR_PREVIOUS", ConversionType.Duration);
		dictionary.Add("TASK_COMPLETE_THROUGH_PREVIOUS", ConversionType.FinishDate);
		dictionary.Add("ASSN_STOP_DATE", ConversionType.FinishDate);
		Dictionary<string, ConversionType> dictionary2 = dictionary;
		foreach (string stateFieldKey in NodeConsistencyStateFields.StateFieldKeys)
		{
			dictionary2[stateFieldKey] = NodeConsistencyStateFields.GetConversionTypeForStateField(stateFieldKey);
		}
		return dictionary2;
	}

	private static bool IsTimephasedField(string fieldName)
	{
		if (!string.IsNullOrEmpty(fieldName))
		{
			return fieldName.StartsWith("TPD_", StringComparison.Ordinal);
		}
		return false;
	}

	private static bool IsGraphicalIndicator(string fieldName)
	{
		if (!string.IsNullOrEmpty(fieldName))
		{
			return fieldName.EndsWith("_GI", StringComparison.Ordinal);
		}
		return false;
	}

	internal static ConversionType? GetConversionType(IPlatformContext context, string fieldName, ViewConstants.ViewType type)
	{
		if (_nonViewFields.ContainsKey(type) && _nonViewFields[type].ContainsKey(fieldName))
		{
			return _nonViewFields[type][fieldName];
		}
		if (_deprecatedNonViewFields.ContainsKey(fieldName))
		{
			return _deprecatedNonViewFields[fieldName];
		}
		if (IsTimephasedField(fieldName))
		{
			return ConversionType.Work;
		}
		if (IsGraphicalIndicator(fieldName))
		{
			return ConversionType.Number;
		}
		return context.GetFieldConversionType(fieldName, type);
	}

	private static void ConvertCostColumn(IEnumerable<DataRow> rows, DataColumn dc, bool toInternal)
	{
		if (rows == null || dc == null)
		{
			return;
		}
		decimal num = (decimal)(toInternal ? 100.0 : 0.01);
		bool readOnly = dc.ReadOnly;
		dc.ReadOnly = false;
		foreach (DataRow row in rows)
		{
			if (row.RowState != DataRowState.Deleted && !row.IsNull(dc))
			{
				Type type = row[dc].GetType();
				if (type == typeof(decimal))
				{
					row[dc] = Math.Round((decimal)row[dc] * num, 2);
				}
				else if (type == typeof(double))
				{
					row[dc] = Math.Round((double)row[dc] * (double)num, 2);
				}
				else
				{
					row[dc] = System.Convert.ChangeType(Math.Round((decimal)System.Convert.ChangeType(row[dc], typeof(decimal), CultureInfo.InvariantCulture) * num, 2), type, CultureInfo.InvariantCulture);
				}
			}
		}
		dc.ReadOnly = readOnly;
	}

	internal static void ConvertCostColumns(DataTable table, bool toInternal, IPlatformContext context, ViewConstants.ViewType viewType)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ConvertCostColumns");
		try
		{
			if (table == null)
			{
				return;
			}
			IEnumerable<DataColumn> enumerable = from col in table.Columns.OfType<DataColumn>()
				where GetConversionType(context, col.ColumnName, viewType) == ConversionType.Cost
				select col;
			DataRow[] rows = table.Rows.OfType<DataRow>().ToArray();
			foreach (DataColumn item in enumerable)
			{
				ConvertCostColumn(rows, item, toInternal);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void ConvertCostColumns(DataTable table, bool toInternal, Entity entity, string tableName)
	{
		if (table == null)
		{
			return;
		}
		IEnumerable<DataColumn> enumerable = table.Columns.OfType<DataColumn>();
		DataRow[] rows = table.Rows.OfType<DataRow>().ToArray();
		foreach (DataColumn item in enumerable)
		{
			string name = tableName + "." + item.ColumnName;
			Property property = entity.GetProperty(name);
			if (property != null && property.Type == PropertyType.CostEng96)
			{
				ConvertCostColumn(rows, item, toInternal);
			}
		}
	}

	internal static void ConvertCustomFieldCosts(DataTable table, bool toInternal)
	{
		if (table != null)
		{
			DataColumn cfTypeCol = table.Columns["FIELD_TYPE_ENUM"];
			IEnumerable<DataRow> rows = from dr in table.Rows.OfType<DataRow>()
				where dr.RowState != DataRowState.Deleted && (byte)dr[cfTypeCol] == 9
				select dr;
			ConvertCostColumn(rows, table.Columns["NUM_VALUE"], toInternal);
		}
	}
}
