using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

internal abstract class CustomFieldValueBase : PJClientCallable, ICustomFieldValue
{
	protected const string CSOMLookupTableSeparator = ";#";

	protected CustomFieldDataSet.CustomFieldsRow _customField;

	protected IEnumerable<DataRow> CustomFieldRows { get; set; }

	protected abstract DataColumn NumberColumn { get; }

	protected abstract DataColumn DateColumn { get; }

	protected abstract DataColumn DurationColumn { get; }

	protected abstract DataColumn DurationFormatColumn { get; }

	protected abstract DataColumn FlagColumn { get; }

	protected abstract DataColumn TextColumn { get; }

	protected abstract DataColumn CodesColumn { get; }

	protected virtual LookupTableCollection _lookupTables => LookupTableCollection.Instance;

	private decimal? NumberValue
	{
		get
		{
			decimal? result = null;
			DataRow dataRow = CustomFieldRows.FirstOrDefault();
			if (dataRow != null && !dataRow.IsNull(NumberColumn))
			{
				result = (decimal)dataRow[NumberColumn];
			}
			return result;
		}
		set
		{
			CreateCustomFieldRows(value.HasValue ? 1 : 0);
			if (value.HasValue)
			{
				DataRow dataRow = CustomFieldRows.First();
				dataRow[NumberColumn] = value.Value;
			}
		}
	}

	private DateTime? DateValue
	{
		get
		{
			DateTime? result = null;
			DataRow dataRow = CustomFieldRows.FirstOrDefault();
			if (dataRow != null && !dataRow.IsNull(DateColumn))
			{
				result = (DateTime)dataRow[DateColumn];
			}
			return result;
		}
		set
		{
			CreateCustomFieldRows(value.HasValue ? 1 : 0);
			if (value.HasValue)
			{
				DataRow dataRow = CustomFieldRows.First();
				dataRow[DateColumn] = value.Value;
			}
		}
	}

	private IDuration DurationValue
	{
		get
		{
			IDuration result = null;
			DataRow dataRow = CustomFieldRows.FirstOrDefault();
			if (dataRow != null && !dataRow.IsNull(DurationColumn))
			{
				DurationFormatType format = DurationFormatType.Days;
				if (!dataRow.IsNull(DurationFormatColumn))
				{
					byte b = (byte)dataRow[DurationFormatColumn];
					if (Enum.IsDefined(typeof(DurationFormatType), (int)b))
					{
						format = (DurationFormatType)b;
					}
				}
				result = DurationConverter.CreateDuration((int)dataRow[DurationColumn], format);
			}
			return result;
		}
		set
		{
			CreateCustomFieldRows((value != null) ? 1 : 0);
			if (value != null)
			{
				DataRow dataRow = CustomFieldRows.First();
				dataRow[DurationColumn] = value.Value;
				dataRow[DurationFormatColumn] = (byte)(value.Format & (DurationFormatType)(-33));
			}
		}
	}

	private bool? FlagValue
	{
		get
		{
			bool? result = null;
			DataRow dataRow = CustomFieldRows.FirstOrDefault();
			if (dataRow != null && !dataRow.IsNull(FlagColumn))
			{
				result = (bool)dataRow[FlagColumn];
			}
			return result;
		}
		set
		{
			CreateCustomFieldRows(value.HasValue ? 1 : 0);
			if (value.HasValue)
			{
				DataRow dataRow = CustomFieldRows.First();
				dataRow[FlagColumn] = value.Value;
			}
		}
	}

	private string TextValue
	{
		get
		{
			string result = null;
			DataRow dataRow = CustomFieldRows.FirstOrDefault();
			if (dataRow != null && !dataRow.IsNull(TextColumn))
			{
				result = (string)dataRow[TextColumn];
			}
			return result;
		}
		set
		{
			CreateCustomFieldRows((value != null) ? 1 : 0);
			if (value != null)
			{
				DataRow dataRow = CustomFieldRows.First();
				dataRow[TextColumn] = value;
			}
		}
	}

	private ReadOnlyCollection<Guid> CodeValues
	{
		get
		{
			ReadOnlyCollection<Guid> result = null;
			List<Guid> list = (from r in CustomFieldRows
				where !r.IsNull(CodesColumn)
				select (Guid)r[CodesColumn]).ToList();
			if (list.Count > 0)
			{
				result = new ReadOnlyCollection<Guid>(list);
			}
			return result;
		}
		set
		{
			CreateCustomFieldRows(value?.Count ?? 0);
			if (value != null)
			{
				List<DataRow> list = CustomFieldRows.ToList();
				for (int i = 0; i < value.Count; i++)
				{
					list[i][CodesColumn] = value[i];
				}
			}
		}
	}

	public abstract CustomFieldDataSet.CustomFieldsRow FieldRow { get; }

	public object Value
	{
		get
		{
			object result = null;
			Microsoft.Office.Project.Server.Library.CustomField.Type mD_PROP_TYPE_ENUM = (Microsoft.Office.Project.Server.Library.CustomField.Type)FieldRow.MD_PROP_TYPE_ENUM;
			if (FieldRow.IsMD_LOOKUP_TABLE_UIDNull())
			{
				switch (mD_PROP_TYPE_ENUM)
				{
				case Microsoft.Office.Project.Server.Library.CustomField.Type.COST:
				case Microsoft.Office.Project.Server.Library.CustomField.Type.NUMBER:
				{
					decimal? numberValue = NumberValue;
					if (numberValue.HasValue)
					{
						decimal num = ((mD_PROP_TYPE_ENUM == Microsoft.Office.Project.Server.Library.CustomField.Type.COST) ? ((decimal)CostConverter.CostMultiplier) : 1.0m);
						result = numberValue.Value / num;
					}
					break;
				}
				case Microsoft.Office.Project.Server.Library.CustomField.Type.DATE:
				case Microsoft.Office.Project.Server.Library.CustomField.Type.FINISHDATE:
				{
					DateTime? dateValue = DateValue;
					if (dateValue.HasValue)
					{
						result = dateValue.Value;
					}
					break;
				}
				case Microsoft.Office.Project.Server.Library.CustomField.Type.DURATION:
				{
					IDuration durationValue = DurationValue;
					if (durationValue != null)
					{
						result = base.Converter.Duration.ToString(durationValue);
					}
					break;
				}
				case Microsoft.Office.Project.Server.Library.CustomField.Type.FLAG:
				{
					bool? flagValue = FlagValue;
					if (flagValue.HasValue)
					{
						result = flagValue.Value;
					}
					break;
				}
				case Microsoft.Office.Project.Server.Library.CustomField.Type.TEXT:
					result = TextValue;
					break;
				}
			}
			else
			{
				ReadOnlyCollection<Guid> codeValues = CodeValues;
				if (codeValues != null)
				{
					LookupTable table = _lookupTables.GetByGuid(FieldRow.MD_LOOKUP_TABLE_UID);
					if (table != null)
					{
						result = (from id in CodeValues
							where table.Entries.GetByGuid(id) != null
							select table.Entries.GetByGuid(id).InternalName).ToArray();
					}
				}
			}
			return result;
		}
		set
		{
			Microsoft.Office.Project.Server.Library.CustomField.Type mD_PROP_TYPE_ENUM = (Microsoft.Office.Project.Server.Library.CustomField.Type)FieldRow.MD_PROP_TYPE_ENUM;
			if (FieldRow.IsMD_LOOKUP_TABLE_UIDNull())
			{
				switch (mD_PROP_TYPE_ENUM)
				{
				case Microsoft.Office.Project.Server.Library.CustomField.Type.COST:
				{
					if (value != null && !(value is decimal) && base.Converter.Cost.TryParse((value as string) ?? base.Converter.Cost.ToString(value), out var result4))
					{
						value = (decimal)result4;
					}
					decimal num = CostConverter.CostMultiplier;
					NumberValue = ((value is decimal) ? new decimal?((decimal)value * num) : ((decimal?)null));
					break;
				}
				case Microsoft.Office.Project.Server.Library.CustomField.Type.NUMBER:
				{
					if (value != null && !(value is decimal) && base.Converter.Number.TryParse((value as string) ?? base.Converter.Number.ToString(value), out var result2))
					{
						value = (decimal)result2;
					}
					NumberValue = value as decimal?;
					break;
				}
				case Microsoft.Office.Project.Server.Library.CustomField.Type.DATE:
				case Microsoft.Office.Project.Server.Library.CustomField.Type.FINISHDATE:
				{
					if (value is string && base.Converter.Date.TryParse((string)value, MissingTimeAction.None, out var result5))
					{
						value = result5;
					}
					DateValue = ((value is DateTime) ? new DateTime?((DateTime)value) : ((DateTime?)null));
					break;
				}
				case Microsoft.Office.Project.Server.Library.CustomField.Type.DURATION:
				{
					IDuration result3 = null;
					if (value is string)
					{
						if (!base.Converter.Duration.TryParse((string)value, out result3))
						{
							result3 = null;
						}
					}
					else if (value is int)
					{
						result3 = DurationValue;
						if (result3 == null)
						{
							result3 = DurationConverter.CreateDuration((int)value, DurationFormatType.Days);
						}
						else
						{
							result3.Value = (int)value;
						}
					}
					DurationValue = result3;
					break;
				}
				case Microsoft.Office.Project.Server.Library.CustomField.Type.FLAG:
				{
					if (value is string && bool.TryParse(((string)value).ToLower(CultureInfo.InvariantCulture), out var result))
					{
						value = result;
					}
					FlagValue = ((value is bool) ? new bool?((bool)value) : ((bool?)null));
					break;
				}
				case Microsoft.Office.Project.Server.Library.CustomField.Type.TEXT:
					TextValue = value as string;
					break;
				}
				return;
			}
			string[] array = value as string[];
			if (array == null)
			{
				array = ((value is object[] source) ? source.OfType<string>().ToArray() : ((RESTfulOperationContext.Current == null) ? new string[0] : ParseLTValuesSentViaRestAPI(value.ToString())));
			}
			LookupTable table;
			if (KillSwitch.SetCFValueFromLocalLT_IsActivated)
			{
				table = LookupTableCollection.Instance.GetByGuid(FieldRow.MD_LOOKUP_TABLE_UID);
			}
			else
			{
				table = _lookupTables.GetByGuid(FieldRow.MD_LOOKUP_TABLE_UID);
			}
			Guid result6;
			Guid[] array2 = (from name in array
				select (!Guid.TryParse(name, out result6)) ? (table.Entries.FirstOrDefault((LookupEntry e) => e.InternalName == name)?.Id ?? Guid.Empty) : result6 into code
				where code != Guid.Empty
				select code).Distinct().ToArray();
			int val = (FieldRow.IsMD_PROP_MAX_VALUESNull() ? 1 : FieldRow.MD_PROP_MAX_VALUES);
			int count = Math.Min(array2.Length, val);
			CodeValues = new ReadOnlyCollection<Guid>(array2.Take(count).ToList());
		}
	}

	protected abstract void CreateCustomFieldRows(int count);

	protected CustomFieldValueBase(CustomFieldDataSet.CustomFieldsRow customField)
	{
		_customField = customField;
	}

	internal static string[] ParseLTValuesSentViaRestAPI(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return new string[0];
		}
		return value.Split(new string[1] { ";#" }, StringSplitOptions.RemoveEmptyEntries);
	}
}
