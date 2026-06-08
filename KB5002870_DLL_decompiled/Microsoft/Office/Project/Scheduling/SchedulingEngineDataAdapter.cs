using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms;
using Microsoft.Office.Project.Library;

namespace Microsoft.Office.Project.Scheduling;

internal class SchedulingEngineDataAdapter : DataAdapter
{
	private SchedulingEngineData m_data;

	private Schema m_schema;

	public SchedulingEngineData SchedulingEngineData => m_data;

	public Schema Schema => m_schema;

	public SchedulingEngineDataAdapter(SchedulingEngineData data)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		m_data = data;
		m_schema = new Schema();
	}

	public SchedulingEngineDataAdapter(SchedulingEngineData data, Schema schema)
	{
		m_data = data;
		m_schema = schema;
	}

	public SchedulingEngineDataAdapter(SchedulingEngineData data, ISchedulingDataTypeInfo info, bool initSqlCache)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		m_data = data;
		m_schema = new Schema(info, initSqlCache);
	}

	[ReflectionPermission(SecurityAction.Demand, Unrestricted = true)]
	public override int Fill(DataSet dataSet)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I8
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I8
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I8
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Invalid comparison between Unknown and I8
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I8
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I8
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I8
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I8
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Invalid comparison between Unknown and I8
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I8
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I8
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I8
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		DataTableMapping mapping = null;
		for (int i = 0; i < m_schema.SchedulingTypeCount; i++)
		{
			SchedulingDataTypes val = m_schema.SchedulingType(i);
			DataTable dataTable = FindDataTable(dataSet, val, ref mapping);
			if (dataTable == null)
			{
				continue;
			}
			IEnumerator enumerator = null;
			SchedulingDataTypes val2 = val;
			if ((long)val2 <= 32L)
			{
				if ((long)val2 <= 8L)
				{
					if ((long)val2 <= 4L)
					{
						if ((long)val2 < 1L)
						{
							goto IL_0197;
						}
						switch (val2 - 1)
						{
						case 0:
							enumerator = ((IEnumerable)m_data.Projects).GetEnumerator();
							goto IL_0197;
						case 3:
							enumerator = ((IEnumerable)m_data.Resources).GetEnumerator();
							goto IL_0197;
						case 1:
							enumerator = ((IEnumerable)m_data.Tasks).GetEnumerator();
							goto IL_0197;
						case 2:
							goto IL_0197;
						}
					}
					if ((long)val2 == 8)
					{
						enumerator = ((IEnumerable)m_data.Assignments).GetEnumerator();
					}
				}
				else if ((long)val2 != 16)
				{
					if ((long)val2 == 32)
					{
						enumerator = ((IEnumerable)m_data.Dependencies).GetEnumerator();
					}
				}
				else
				{
					enumerator = ((IEnumerable)m_data.Calendars).GetEnumerator();
				}
			}
			else if ((long)val2 <= 128L)
			{
				if ((long)val2 != 64)
				{
					if ((long)val2 == 128)
					{
						enumerator = ((IEnumerable)m_data.ResourcePools).GetEnumerator();
					}
				}
				else
				{
					enumerator = ((IEnumerable)m_data.RateTables).GetEnumerator();
				}
			}
			else if ((long)val2 != 256)
			{
				if ((long)val2 == 512)
				{
					enumerator = ((IEnumerable)m_data.Relations).GetEnumerator();
				}
			}
			else
			{
				enumerator = ((IEnumerable)m_data.Skills).GetEnumerator();
			}
			goto IL_0197;
			IL_0197:
			if (enumerator != null)
			{
				num += FillTable(val, enumerator, dataTable, mapping);
			}
		}
		if (base.AcceptChangesDuringFill)
		{
			dataSet.AcceptChanges();
		}
		return num;
	}

	public override DataTable[] FillSchema(DataSet dataSet, SchemaType schemaType)
	{
		SchedulingDataTypes[] array = (SchedulingDataTypes[])Enum.GetValues(typeof(SchedulingDataTypes));
		DataTable[] array2 = new DataTable[array.Length];
		DataTableMapping mapping = null;
		for (int i = 0; i < array.Length; i++)
		{
			if ((long)array[i] == 0)
			{
				continue;
			}
			string tableName = m_schema.SchedulingTypeName(array[i]);
			DataTable dataTable = NewDataTable(tableName, schemaType, ref mapping);
			PropertyNameList val = m_schema.PropertyNames(array[i]);
			if (val != null)
			{
				for (int j = 0; j < val.Count; j++)
				{
					string text = val[j];
					PropertyInfo property = m_schema.Property(array[i], text);
					dataTable.Columns.Add(NewDataColumn(text, property, mapping, schemaType));
				}
			}
			dataSet.Tables.Add(dataTable);
			array2[i] = dataTable;
		}
		return array2;
	}

	public override IDataParameter[] GetFillParameters()
	{
		return new IDataParameter[0];
	}

	public override int Update(DataSet dataSet)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I8
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		DataTableMapping mapping = null;
		string tableName = "";
		for (int i = 0; i < dataSet.Tables.Count; i++)
		{
			DataTable dataTable = dataSet.Tables[i];
			FindSchedulingDataTableName(dataSet, dataTable, ref mapping, ref tableName);
			SchedulingDataTypes val;
			try
			{
				val = (SchedulingDataTypes)Enum.Parse(typeof(SchedulingDataTypes), tableName, ignoreCase: true);
			}
			catch (Exception)
			{
				continue;
			}
			if ((long)val == 0)
			{
				continue;
			}
			for (int j = 0; j < dataTable.Rows.Count; j++)
			{
				DataRow dataRow = dataTable.Rows[j];
				try
				{
					switch (dataTable.Rows[j].RowState)
					{
					case DataRowState.Added:
						Insert(val, dataTable, dataRow, mapping);
						num++;
						break;
					case DataRowState.Deleted:
						Delete(val, dataTable, dataRow, mapping);
						num++;
						break;
					case DataRowState.Modified:
						Update(val, dataTable, dataRow, mapping);
						num++;
						break;
					}
				}
				catch (InvalidOperationException ex2)
				{
					if (base.ContinueUpdateOnError)
					{
						dataRow.RowError = ex2.Message;
						continue;
					}
					throw;
				}
			}
		}
		return num;
	}

	[ReflectionPermission(SecurityAction.Demand, Unrestricted = true)]
	private int FillTable(SchedulingDataTypes type, IEnumerator items, DataTable dataTable, DataTableMapping mapping)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (dataTable != null && items != null)
		{
			PropertyInfo[] propertiesFromType = GetPropertiesFromType(type, dataTable, mapping);
			items.Reset();
			while (items.MoveNext())
			{
				if (items.Current == null)
				{
					continue;
				}
				DataRow dataRow = dataTable.NewRow();
				for (int i = 0; i < propertiesFromType.Length; i++)
				{
					if (propertiesFromType[i] != null)
					{
						object value = propertiesFromType[i].GetValue(items.Current, BindingFlags.GetProperty, null, null, CultureInfo.CurrentCulture);
						value = ConvertItem(value, dataTable.Columns[i].DataType);
						dataRow[i] = ((value == null) ? DBNull.Value : value);
					}
				}
				dataTable.Rows.Add(dataRow);
				num++;
			}
		}
		return num;
	}

	[ReflectionPermission(SecurityAction.Demand, Unrestricted = true)]
	private void UpdateObject(SchedulingDataTypes type, DataTable dataTable, DataRow row, DataTableMapping mapping, object item)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (dataTable == null)
		{
			return;
		}
		PropertyInfo[] propertiesFromTable = GetPropertiesFromTable(type, dataTable, mapping);
		for (int i = 0; i < propertiesFromTable.Length; i++)
		{
			if (propertiesFromTable[i] != null && row[i] != DBNull.Value)
			{
				object value = ConvertItem(row[i], propertiesFromTable[i].PropertyType);
				propertiesFromTable[i].SetValue(item, value, null);
			}
		}
	}

	private void Insert(SchedulingDataTypes type, DataTable dataTable, DataRow row, DataTableMapping mapping)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I8
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I8
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I8
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I8
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I8
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I8
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I8
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I8
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I8
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I8
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I8
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I8
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected O, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Expected O, but got Unknown
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		if ((long)type <= 32L)
		{
			if ((long)type <= 8L)
			{
				if ((long)type <= 4L)
				{
					if ((long)type < 1L)
					{
						goto IL_021a;
					}
					switch (type - 1)
					{
					case 0:
					{
						IProject val3 = (IProject)new ProjectExternalData();
						UpdateObject(type, dataTable, row, mapping, val3);
						m_data.Projects.Insert(val3);
						return;
					}
					case 3:
					{
						IResource val2 = (IResource)new ResourceExternalData();
						UpdateObject(type, dataTable, row, mapping, val2);
						m_data.Resources.Insert(val2);
						return;
					}
					case 1:
					{
						ITask val = (ITask)new TaskExternalData();
						UpdateObject(type, dataTable, row, mapping, val);
						m_data.Tasks.Insert(val);
						return;
					}
					case 2:
						goto IL_021a;
					}
				}
				if ((long)type == 8)
				{
					IAssignment val4 = (IAssignment)new AssignmentExternalData();
					UpdateObject(type, dataTable, row, mapping, val4);
					m_data.Assignments.Insert(val4);
					return;
				}
			}
			else
			{
				if ((long)type == 16)
				{
					ICalendar val5 = (ICalendar)new CalendarExternalData();
					UpdateObject(type, dataTable, row, mapping, val5);
					m_data.Calendars.Insert(val5);
					return;
				}
				if ((long)type == 32)
				{
					IDependency val6 = (IDependency)new DependencyExternalData();
					UpdateObject(type, dataTable, row, mapping, val6);
					m_data.Dependencies.Insert(val6);
					return;
				}
			}
		}
		else if ((long)type <= 128L)
		{
			if ((long)type == 64)
			{
				IRateTable val7 = (IRateTable)new CostRateTableExternalData();
				UpdateObject(type, dataTable, row, mapping, val7);
				m_data.RateTables.Insert(val7);
				return;
			}
			if ((long)type == 128)
			{
				IResourcePool val8 = (IResourcePool)new ResourcePoolExternalData();
				UpdateObject(type, dataTable, row, mapping, val8);
				m_data.ResourcePools.Insert(val8);
				return;
			}
		}
		else
		{
			if ((long)type == 256)
			{
				ISkill val9 = (ISkill)new SkillExternalData();
				UpdateObject(type, dataTable, row, mapping, val9);
				m_data.Skills.Insert(val9);
				return;
			}
			if ((long)type == 512)
			{
				IRelation val10 = (IRelation)new RelationExternalData();
				UpdateObject(type, dataTable, row, mapping, val10);
				m_data.Relations.Insert(val10);
				return;
			}
		}
		goto IL_021a;
		IL_021a:
		throw new SchedulingException("Unsupported type.");
	}

	private void Update(SchedulingDataTypes type, DataTable dataTable, DataRow row, DataTableMapping mapping)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I8
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I8
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I8
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I8
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I8
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I8
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I8
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I8
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I8
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I8
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I8
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I8
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		object obj = null;
		Guid uID = GetUID(type, dataTable, row, mapping);
		if ((long)type <= 32L)
		{
			if ((long)type <= 8L)
			{
				if ((long)type <= 4L)
				{
					if ((long)type < 1L)
					{
						goto IL_016e;
					}
					switch (type - 1)
					{
					case 0:
						goto IL_00df;
					case 3:
						goto IL_011e;
					case 1:
						goto IL_015a;
					case 2:
						goto IL_016e;
					}
				}
				if ((long)type != 8)
				{
					goto IL_016e;
				}
				obj = m_data.Assignments[uID];
			}
			else if ((long)type != 16)
			{
				if ((long)type != 32)
				{
					goto IL_016e;
				}
				obj = m_data.Dependencies[uID];
			}
			else
			{
				obj = m_data.Calendars[uID];
			}
		}
		else if ((long)type <= 128L)
		{
			if ((long)type != 64)
			{
				if ((long)type != 128)
				{
					goto IL_016e;
				}
				obj = m_data.ResourcePools[uID];
			}
			else
			{
				obj = m_data.RateTables[uID];
			}
		}
		else if ((long)type != 256)
		{
			if ((long)type != 512)
			{
				goto IL_016e;
			}
			obj = m_data.Relations[uID];
		}
		else
		{
			obj = m_data.Skills[uID];
		}
		goto IL_0179;
		IL_011e:
		obj = m_data.Resources[uID];
		goto IL_0179;
		IL_00df:
		obj = m_data.Projects[uID];
		goto IL_0179;
		IL_0179:
		UpdateObject(type, dataTable, row, mapping, obj);
		return;
		IL_015a:
		obj = m_data.Tasks[uID];
		goto IL_0179;
		IL_016e:
		throw new SchedulingException("Unsupported type.");
	}

	private void Delete(SchedulingDataTypes type, DataTable dataTable, DataRow row, DataTableMapping mapping)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I8
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I8
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I8
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I8
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I8
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I8
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I8
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I8
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I8
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I8
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I8
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I8
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		row.RejectChanges();
		try
		{
			Guid uID = GetUID(type, dataTable, row, mapping);
			if ((long)type <= 32L)
			{
				if ((long)type <= 8L)
				{
					if ((long)type <= 4L)
					{
						if ((long)type < 1L)
						{
							goto IL_0165;
						}
						switch (type - 1)
						{
						case 0:
							m_data.Projects.Delete(uID);
							return;
						case 3:
							m_data.Resources.Delete(uID);
							return;
						case 1:
							m_data.Tasks.Delete(uID);
							return;
						case 2:
							goto IL_0165;
						}
					}
					if ((long)type == 8)
					{
						m_data.Assignments.Delete(uID);
						return;
					}
				}
				else
				{
					if ((long)type == 16)
					{
						m_data.Calendars.Delete(uID);
						return;
					}
					if ((long)type == 32)
					{
						m_data.Dependencies.Delete(uID);
						return;
					}
				}
			}
			else if ((long)type <= 128L)
			{
				if ((long)type == 64)
				{
					m_data.RateTables.Delete(uID);
					return;
				}
				if ((long)type == 128)
				{
					m_data.ResourcePools.Delete(uID);
					return;
				}
			}
			else
			{
				if ((long)type == 256)
				{
					m_data.Skills.Delete(uID);
					return;
				}
				if ((long)type == 512)
				{
					m_data.Relations.Delete(uID);
					return;
				}
			}
			goto IL_0165;
			IL_0165:
			throw new SchedulingException("Unsupported type.");
		}
		finally
		{
			row.Delete();
		}
	}

	private PropertyInfo[] GetPropertiesFromTable(SchedulingDataTypes type, DataTable dataTable, DataTableMapping mapping)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		PropertyInfo[] array = new PropertyInfo[dataTable.Columns.Count];
		string schedulingDataName = null;
		for (int i = 0; i < array.Length; i++)
		{
			FindPropertyName(dataTable.Columns[i], mapping, ref schedulingDataName);
			if (schedulingDataName != null)
			{
				array[i] = m_schema.Property(type, schedulingDataName);
			}
		}
		return array;
	}

	private PropertyInfo[] GetPropertiesFromType(SchedulingDataTypes type, DataTable table, DataTableMapping mapping)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		PropertyNameList val = m_schema.PropertyNames(type);
		if (val == null)
		{
			throw new ArgumentException(string.Concat("Invalid or unsupported type ", type, ".  If ISchedulingDataTypeInfo was passed to the constructor, be sure that it contains this type."));
		}
		PropertyInfo[] array = new PropertyInfo[val.Count];
		for (int i = 0; i < val.Count; i++)
		{
			DataColumn dataColumn = FindDataColumn(table, type, val[i], mapping);
			if (dataColumn != null)
			{
				array[dataColumn.Ordinal] = m_schema.Property(type, val[i]);
			}
		}
		return array;
	}

	private DataTable FindDataTable(DataSet dataSet, SchedulingDataTypes type, ref DataTableMapping mapping)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = null;
		string text = ((object)type).ToString();
		if (!base.TableMappings.Contains(text))
		{
			mapping = null;
			switch (base.MissingSchemaAction)
			{
			case MissingSchemaAction.Error:
				throw new InvalidOperationException("The table mapping for '" + text + "' is missing.  Add the mapping or change MissingMappingAction to Ignore or Passthrough.");
			case MissingSchemaAction.Ignore:
				dataTable = dataSet.Tables[text];
				break;
			case MissingSchemaAction.Add:
			case MissingSchemaAction.AddWithKey:
				if (!dataSet.Tables.Contains(text))
				{
					dataTable = new DataTable(text);
					dataSet.Tables.Add(dataTable);
				}
				else
				{
					dataTable = dataSet.Tables[text];
				}
				break;
			default:
				throw new InvalidOperationException("Invalid MissingSchemaAction.");
			}
		}
		else
		{
			mapping = base.TableMappings[text];
			dataTable = dataSet.Tables[mapping.DataSetTable];
		}
		return dataTable;
	}

	private DataColumn FindDataColumn(DataTable dataTable, SchedulingDataTypes type, string propertyName, DataTableMapping mapping)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		DataColumn dataColumn = null;
		if (mapping == null || !mapping.ColumnMappings.Contains(propertyName))
		{
			switch (base.MissingSchemaAction)
			{
			case MissingSchemaAction.Error:
				throw new InvalidOperationException("The column mapping for '" + propertyName + "' is missing.  Add the mapping or change MissingMappingAction to Ignore or Passthrough.");
			case MissingSchemaAction.Ignore:
				dataColumn = dataTable.Columns[propertyName];
				break;
			case MissingSchemaAction.Add:
			case MissingSchemaAction.AddWithKey:
				if (!dataTable.Columns.Contains(propertyName))
				{
					PropertyInfo property = m_schema.Property(type, propertyName);
					dataColumn = NewDataColumn(propertyName, property, mapping, SchemaType.Source);
					dataTable.Columns.Add(dataColumn);
				}
				else
				{
					dataColumn = dataTable.Columns[propertyName];
				}
				break;
			default:
				throw new InvalidOperationException("Invalid MissingSchemaAction.");
			}
		}
		else
		{
			dataColumn = dataTable.Columns[mapping.ColumnMappings[propertyName].DataSetColumn];
		}
		return dataColumn;
	}

	private void FindSchedulingDataTableName(DataSet dataSet, DataTable dataTable, ref DataTableMapping mapping, ref string tableName)
	{
		tableName = dataTable.TableName;
		int num = base.TableMappings.IndexOfDataSetTable(tableName);
		if (num != -1)
		{
			mapping = base.TableMappings[num];
			tableName = mapping.SourceTable;
			return;
		}
		mapping = null;
		switch (base.MissingMappingAction)
		{
		case MissingMappingAction.Error:
			throw new InvalidOperationException("The table mapping for '" + tableName + "' is missing.  Add the mapping or change MissingMappingAction to Ignore or Passthrough.");
		case MissingMappingAction.Ignore:
			dataTable = dataSet.Tables[tableName];
			break;
		case MissingMappingAction.Passthrough:
			if (!dataSet.Tables.Contains(tableName))
			{
				dataTable = new DataTable(tableName);
				dataSet.Tables.Add(dataTable);
			}
			else
			{
				dataTable = dataSet.Tables[tableName];
			}
			break;
		default:
			throw new InvalidOperationException("Invalid MissingMappingAction.");
		}
	}

	private void FindPropertyName(DataColumn column, DataTableMapping mapping, ref string schedulingDataName)
	{
		schedulingDataName = null;
		int num = mapping?.ColumnMappings.IndexOfDataSetColumn(column.ColumnName) ?? (-1);
		if (num != -1)
		{
			schedulingDataName = mapping.ColumnMappings[num].SourceColumn;
			return;
		}
		switch (base.MissingMappingAction)
		{
		case MissingMappingAction.Error:
			throw new InvalidOperationException("The column mapping for '" + column.ColumnName + "' is missing.  Add the mapping or change MissingMappingAction to Ignore or Passthrough.");
		case MissingMappingAction.Ignore:
			schedulingDataName = null;
			break;
		case MissingMappingAction.Passthrough:
			schedulingDataName = column.ColumnName;
			break;
		default:
			throw new InvalidOperationException("Invalid MissingMappingAction.");
		}
	}

	private DataTable NewDataTable(string tableName, SchemaType schemaType, ref DataTableMapping mapping)
	{
		int num = base.TableMappings.IndexOf(tableName);
		if (schemaType == SchemaType.Mapped && num != -1)
		{
			mapping = base.TableMappings[num];
			tableName = mapping.DataSetTable;
		}
		else
		{
			mapping = null;
		}
		return new DataTable(tableName);
	}

	private DataColumn NewDataColumn(string columnName, PropertyInfo property, DataTableMapping mapping, SchemaType schemaType)
	{
		bool unique = m_schema.IsPrimaryKey(columnName);
		if (schemaType == SchemaType.Mapped && mapping != null)
		{
			int num = mapping.ColumnMappings.IndexOf(columnName);
			if (num != -1)
			{
				columnName = mapping.ColumnMappings[num].DataSetColumn;
			}
		}
		DataColumn dataColumn = new DataColumn(columnName, property.PropertyType);
		dataColumn.AllowDBNull = true;
		dataColumn.AutoIncrement = false;
		dataColumn.ReadOnly = false;
		dataColumn.Unique = unique;
		return dataColumn;
	}

	private Guid GetUID(SchedulingDataTypes type, DataTable dataTable, DataRow row, DataTableMapping mapping)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		string text = m_schema.PrimaryKeyPropertyName(type);
		int num = mapping?.ColumnMappings.IndexOf(text) ?? (-1);
		if (num != -1)
		{
			text = mapping.ColumnMappings[num].DataSetColumn;
		}
		object obj = row[dataTable.Columns[text]];
		if (obj is string)
		{
			return new Guid(obj as string);
		}
		return (Guid)obj;
	}

	private object ConvertItem(object item, Type expectedType)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		if (expectedType == typeof(AbsDateTime))
		{
			if (item is DateTime)
			{
				return (object)new AbsDateTime((DateTime)item);
			}
		}
		else if (expectedType == typeof(DateTime))
		{
			if (item is AbsDateTime val)
			{
				return ((AbsDateTime)(ref val)).ToDateTime();
			}
		}
		else if (expectedType == typeof(RelTime))
		{
			if (item is TimeSpan)
			{
				return (object)new RelTime((TimeSpan)item);
			}
			if (item is int)
			{
				return (object)new RelTime((int)item);
			}
			if (item is RelTime)
			{
				return item;
			}
		}
		else if (expectedType == typeof(TimeSpan) && item is RelTime val2)
		{
			return ((RelTime)(ref val2)).ToTimeSpan();
		}
		if (item is RelTime)
		{
			item = ((RelTime)item).Units;
		}
		if (expectedType == typeof(int))
		{
			return Convert.ToInt32(item);
		}
		if (expectedType == typeof(long))
		{
			return Convert.ToInt64(item);
		}
		if (expectedType == typeof(float))
		{
			return Convert.ToSingle(item);
		}
		if (expectedType == typeof(double))
		{
			return Convert.ToDouble(item);
		}
		if (expectedType == typeof(DependencyType))
		{
			if (item is int)
			{
				return (object)(DependencyType)item;
			}
		}
		else if (expectedType == typeof(TaskType))
		{
			if (item is int)
			{
				return (object)(TaskType)item;
			}
		}
		else if (expectedType == typeof(ResourceType))
		{
			if (item is int)
			{
				return (object)(ResourceType)item;
			}
		}
		else if (expectedType == typeof(Accrual))
		{
			if (item is int)
			{
				return (object)(Accrual)item;
			}
		}
		else if (item is ByteArray && expectedType == typeof(string))
		{
			if (item == null)
			{
				return null;
			}
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			string rtf = uTF8Encoding.GetString(((ByteArray)item).Data);
			RichTextBox richTextBox = new RichTextBox();
			richTextBox.Rtf = rtf;
			return richTextBox.Text;
		}
		return item;
	}
}
