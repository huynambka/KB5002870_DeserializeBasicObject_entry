using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ResultTableInternal : IDataReader
{
	private int m_RowLength;

	private int m_resultsReturned;

	private int m_totalHits;

	private bool m_totalExact;

	private ResultType m_resultType;

	private string[] m_colNames;

	private Type[] m_DataTypes;

	private int[] m_colPids;

	private unsafe IMSSDataReader* m_pDataReader;

	private unsafe IMSSSummarizer* m_pSummarizer;

	private object m_comObjectWrapper;

	private unsafe tagPROPVARIANT* m_pVar;

	private unsafe ushort* m_pvtTypes;

	private DataTable m_schema;

	private QueryInternal m_pQuery;

	private Dictionary<string, int> m_pHitHighlightedProperties;

	private StringBuilder m_pHitHighlightedContent;

	private int m_HitHighlightedPropertiesColumnOrdinal;

	private int m_currentCount;

	public virtual object this[int i]
	{
		get
		{
			_CheckBounds(i);
			return GetValue(i);
		}
	}

	public virtual object this[string name]
	{
		get
		{
			int ordinal = GetOrdinal(name);
			return GetValue(ordinal);
		}
	}

	public virtual int FieldCount => m_RowLength;

	public virtual int RecordsAffected => -1;

	public virtual bool IsClosed
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return m_comObjectWrapper == null;
		}
	}

	public virtual int Depth => 0;

	public virtual bool IsTotalRowsExact
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return m_totalExact;
		}
	}

	public virtual int TotalRows => m_totalHits;

	public virtual int RowCount => m_resultsReturned;

	public virtual ResultType ResultType => m_resultType;

	private void _007EResultTableInternal()
	{
		Close();
	}

	public unsafe void Close()
	{
		//IL_0012: Expected I, but got I8
		//IL_001a: Expected I, but got I8
		object comObjectWrapper = m_comObjectWrapper;
		if (comObjectWrapper != null)
		{
			m_pDataReader = null;
			m_pSummarizer = null;
			Marshal.ReleaseComObject(comObjectWrapper);
			m_comObjectWrapper = null;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool NextResult()
	{
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool Read()
	{
		//IL_0016: Expected I, but got I8
		//IL_0037: Expected I, but got I8
		//IL_0055: Expected I, but got I8
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected I, but got I8
		//IL_0141: Expected I, but got I8
		//IL_0190: Expected I, but got I8
		//IL_01a0: Expected I, but got I8
		IMSSDataReader* pDataReader = m_pDataReader;
		IMSSDataReader* intPtr = pDataReader;
		int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 56)))((nint)intPtr);
		if (265926 == num)
		{
			return false;
		}
		if (num < 0)
		{
			throw new SPException("Failed to Read from m_pDataReader");
		}
		tagPROPVARIANT* pVar = null;
		uint num2 = 0u;
		pDataReader = m_pDataReader;
		num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagPROPVARIANT**, uint*, int>)(*(ulong*)(*(long*)pDataReader + 64)))((nint)pDataReader, &pVar, &num2);
		if (265926 == num)
		{
			return false;
		}
		if (num < 0)
		{
			throw new SPException("Failed to GetItems from m_pDataReader");
		}
		m_pVar = pVar;
		int currentCount = m_currentCount;
		if (currentCount < m_pQuery.QueryProperties.RowsPerPage)
		{
			ULS.SendTraceTag(data: new object[2]
			{
				currentCount,
				m_pQuery.QueryProperties.RowsPerPage
			}, tagID: 0u, categoryID: ULSCat.msoulscat_SEARCH_Query, level: ULSTraceLevel.Verbose, output: "highlighting item number:{0}. Items per page:{1}");
			_ClearHitHighlightedContent();
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<int> list3 = new List<int>();
			int num3 = 0;
			if (0 < m_RowLength)
			{
				long num4 = 0L;
				do
				{
					string text = m_colNames[num3];
					if (m_pHitHighlightedProperties.ContainsKey(text))
					{
						tagPROPVARIANT* ptr = (tagPROPVARIANT*)((nint)m_pVar + num4);
						ushort num5 = *(ushort*)ptr;
						if (31 == num5)
						{
							string text2 = new string((char*)(*(ulong*)((ulong)(nint)ptr + 8uL)));
							if (!string.IsNullOrEmpty(text2))
							{
								list.Add(text2);
								list2.Add(text);
								list3.Add(m_colPids[num3]);
							}
						}
						else if (num5 == 4127)
						{
							int num6 = 0;
							if (0 < *(int*)((ulong)(nint)ptr + 8uL))
							{
								tagPROPVARIANT* ptr2 = (tagPROPVARIANT*)((ulong)(nint)ptr + 16uL);
								long num7 = 0L;
								do
								{
									string text3 = new string((char*)(*(ulong*)(num7 + *(long*)ptr2)));
									if (!string.IsNullOrEmpty(text3))
									{
										list.Add(text3);
										list2.Add(text);
										list3.Add(m_colPids[num3]);
									}
									num6++;
									num7 += 8;
								}
								while (num6 < *(int*)((ulong)(nint)ptr + 8uL));
							}
						}
						else
						{
							SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, "Skipping non string type hit highlight column '{0}'...", text, false);
						}
					}
					num3++;
					num4 += 24;
				}
				while (num3 < m_RowLength);
			}
			if (list.Count != list2.Count)
			{
				string text4 = string.Format(CultureInfo.InvariantCulture, "Number of values to highlight '{0}' doesn't match number of column names '{1}'", list.Count, list2.Count);
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, text4);
				throw new InvalidOperationException(text4);
			}
			if (list.Count > 0)
			{
				HighlightedString[] array = m_pQuery.HighlightStringValue(list.ToArray(), (uint[])(object)list3.ToArray(), fLastTermByPrefix: false, fQuerySuggestions: false, fAllTermsByPrefix: false, m_pSummarizer);
				if ((nint)array.LongLength != list.Count)
				{
					string text5 = string.Format(CultureInfo.InvariantCulture, "Number of highlighted value '{0}' doesn't match number of values to highlight '{1}'", array.Length, list.Count);
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, text5);
					throw new InvalidOperationException(text5);
				}
				int num8 = 0;
				if (0 < list2.Count)
				{
					do
					{
						string text6 = list2[num8];
						HighlightedString val = array[num8];
						if (!string.IsNullOrEmpty(val.Value) && !string.IsNullOrEmpty(text6))
						{
							_AppendHitHighlightedContent(text6, val.Value, Convert.ToString(val.HighlightCount, CultureInfo.InvariantCulture));
						}
						num8++;
					}
					while (num8 < list2.Count);
				}
			}
		}
		m_currentCount++;
		return true;
	}

	public unsafe DataTable GetSchemaTable()
	{
		DataTable schema = m_schema;
		if (schema != null)
		{
			return schema;
		}
		(m_schema = new DataTable("SchemaTable")).MinimumCapacity = m_RowLength;
		DataColumn column = new DataColumn("ColumnName", typeof(string));
		DataColumn dataColumn = new DataColumn("ColumnOrdinal", typeof(int));
		DataColumn column2 = new DataColumn("ColumnSize", typeof(int));
		DataColumn column3 = new DataColumn("NumericPrecision", typeof(short));
		DataColumn column4 = new DataColumn("NumericScale", typeof(short));
		DataColumn column5 = new DataColumn("DataType", typeof(Type));
		DataColumn column6 = new DataColumn("ProviderType", typeof(int));
		DataColumn dataColumn2 = new DataColumn("IsLong", typeof(bool));
		DataColumn column7 = new DataColumn("AllowDBNull", typeof(bool));
		DataColumn column8 = new DataColumn("IsReadOnly", typeof(bool));
		DataColumn column9 = new DataColumn("IsRowVersion", typeof(bool));
		DataColumn column10 = new DataColumn("IsUnique", typeof(bool));
		DataColumn column11 = new DataColumn("IsKey", typeof(bool));
		DataColumn column12 = new DataColumn("IsAutoIncrement", typeof(bool));
		DataColumn column13 = new DataColumn("BaseSchemaName", typeof(string));
		DataColumn column14 = new DataColumn("BaseCatalogName", typeof(string));
		DataColumn column15 = new DataColumn("BaseTableName", typeof(string));
		DataColumn column16 = new DataColumn("BaseColumnName", typeof(string));
		dataColumn.DefaultValue = 0;
		dataColumn2.DefaultValue = false;
		DataColumnCollection columns = m_schema.Columns;
		columns.Add(column);
		columns.Add(dataColumn);
		columns.Add(column2);
		columns.Add(column3);
		columns.Add(column4);
		columns.Add(column5);
		columns.Add(column6);
		columns.Add(dataColumn2);
		columns.Add(column7);
		columns.Add(column8);
		columns.Add(column9);
		columns.Add(column10);
		columns.Add(column11);
		columns.Add(column12);
		columns.Add(column13);
		columns.Add(column14);
		columns.Add(column15);
		columns.Add(column16);
		int num = 0;
		if (0 < m_RowLength)
		{
			long num2 = 0L;
			do
			{
				DataRow dataRow = m_schema.NewRow();
				dataRow[column] = m_colNames[num];
				dataRow[dataColumn] = num;
				dataRow[column2] = -1;
				dataRow[column3] = 0;
				dataRow[column4] = 0;
				dataRow[column5] = m_DataTypes[num];
				dataRow[column6] = *(ushort*)((nint)m_pvtTypes + num2);
				int num3 = ((*(ushort*)((nint)m_pvtTypes + num2) == 65) ? 1 : 0);
				dataRow[dataColumn2] = (byte)num3 != 0;
				dataRow[column7] = true;
				dataRow[column8] = false;
				dataRow[column9] = false;
				dataRow[column10] = false;
				dataRow[column11] = false;
				dataRow[column12] = false;
				m_schema.Rows.Add(dataRow);
				num++;
				num2 += 2;
			}
			while (num < m_RowLength);
		}
		int num4 = 0;
		if (0 < columns.Count)
		{
			do
			{
				columns[num4].ReadOnly = true;
				num4++;
			}
			while (num4 < columns.Count);
		}
		return m_schema;
	}

	public string GetName(int i)
	{
		return m_colNames[i];
	}

	public string GetDataTypeName(int i)
	{
		return m_DataTypes[i].FullName;
	}

	public Type GetFieldType(int i)
	{
		return m_DataTypes[i];
	}

	public unsafe object GetValue(int i)
	{
		//IL_0015: Expected I, but got I8
		//IL_00ed: Expected I, but got I8
		//IL_02a5: Expected I, but got I8
		//IL_025a: Expected I, but got I8
		//IL_0215: Expected I, but got I8
		//IL_01cb: Expected I, but got I8
		//IL_01df: Expected I, but got I8
		//IL_0155: Expected I, but got I8
		//IL_0091: Expected I, but got I8
		_CheckBounds(i);
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((long)i * 24L + (nint)m_pVar);
		switch (*(ushort*)ptr)
		{
		case 64:
		{
			long num7 = (long)(uint)(*(int*)((ulong)(nint)ptr + 12uL)) * 4294967296L + (uint)(*(int*)((ulong)(nint)ptr + 8uL));
			if (num7 > 0)
			{
				return DateTime.FromFileTimeUtc(num7);
			}
			return DateTime.MinValue;
		}
		case 31:
		{
			string text = new string((char*)(*(ulong*)((ulong)(nint)ptr + 8uL)));
			if (_ShouldInjectHitHighlightedContent(i))
			{
				return text + _GetHitHighlightedContent();
			}
			return text;
		}
		case 20:
			return *(long*)((ulong)(nint)ptr + 8uL);
		case 11:
			return *(short*)((ulong)(nint)ptr + 8uL) == -1;
		case 5:
			return *(double*)((ulong)(nint)ptr + 8uL);
		case 0:
			return null;
		case 65:
		{
			byte[] array5 = new byte[*(int*)((ulong)(nint)ptr + 8uL)];
			IntPtr source = new IntPtr((void*)(*(ulong*)((ulong)(nint)ptr + 16uL)));
			Marshal.Copy(source, array5, 0, *(int*)((ulong)(nint)ptr + 8uL));
			return array5;
		}
		default:
			throw new InvalidCastException();
		case 4160:
		{
			uint num = *(uint*)((ulong)(nint)ptr + 8uL);
			DateTime[] array3 = new DateTime[num];
			int num8 = 0;
			if (0 < (int)num)
			{
				tagPROPVARIANT* ptr4 = (tagPROPVARIANT*)((ulong)(nint)ptr + 16uL);
				long num9 = 0L;
				do
				{
					DateTime dateTime = default(DateTime);
					long num10 = num9 + *(long*)ptr4;
					dateTime = DateTime.FromFileTimeUtc((long)(uint)(*(int*)(num10 + 4)) * 4294967296L + (uint)(*(int*)num10));
					array3[num8] = dateTime;
					num8++;
					num9 += 8;
				}
				while (num8 < *(int*)((ulong)(nint)ptr + 8uL));
			}
			return array3;
		}
		case 4127:
		{
			uint num = *(uint*)((ulong)(nint)ptr + 8uL);
			string[] array6 = new string[num];
			int num13 = 0;
			if (0 < (int)num)
			{
				tagPROPVARIANT* ptr6 = (tagPROPVARIANT*)((ulong)(nint)ptr + 16uL);
				long num14 = 0L;
				do
				{
					array6[num13] = new string((char*)(*(ulong*)(num14 + *(long*)ptr6)));
					num13++;
					num14 += 8;
				}
				while (num13 < *(int*)((ulong)(nint)ptr + 8uL));
			}
			return array6;
		}
		case 4116:
		{
			uint num = *(uint*)((ulong)(nint)ptr + 8uL);
			long[] array4 = new long[num];
			int num11 = 0;
			if (0 < (int)num)
			{
				tagPROPVARIANT* ptr5 = (tagPROPVARIANT*)((ulong)(nint)ptr + 16uL);
				long num12 = 0L;
				do
				{
					array4[num11] = *(long*)(num12 + *(long*)ptr5);
					num11++;
					num12 += 8;
				}
				while (num11 < *(int*)((ulong)(nint)ptr + 8uL));
			}
			return array4;
		}
		case 4107:
		{
			uint num = *(uint*)((ulong)(nint)ptr + 8uL);
			bool[] array2 = new bool[num];
			int num4 = 0;
			if (0 < (int)num)
			{
				tagPROPVARIANT* ptr3 = (tagPROPVARIANT*)((ulong)(nint)ptr + 16uL);
				long num5 = 0L;
				do
				{
					int num6 = ((*(short*)(num5 + *(long*)ptr3) == -1) ? 1 : 0);
					array2[num4] = (byte)num6 != 0;
					num4++;
					num5 += 2;
				}
				while (num4 < *(int*)((ulong)(nint)ptr + 8uL));
			}
			return array2;
		}
		case 4101:
		{
			uint num = *(uint*)((ulong)(nint)ptr + 8uL);
			double[] array = new double[num];
			int num2 = 0;
			if (0 < (int)num)
			{
				tagPROPVARIANT* ptr2 = (tagPROPVARIANT*)((ulong)(nint)ptr + 16uL);
				long num3 = 0L;
				do
				{
					array[num2] = *(double*)(num3 + *(long*)ptr2);
					num2++;
					num3 += 8;
				}
				while (num2 < *(int*)((ulong)(nint)ptr + 8uL));
			}
			return array;
		}
		}
	}

	public int GetValues(object[] values)
	{
		int num = values.Length;
		int rowLength = m_RowLength;
		int num2 = ((rowLength > num) ? num : rowLength);
		int num3 = 0;
		if (0 < num2)
		{
			do
			{
				object value = GetValue(num3);
				values[num3] = value;
				num3++;
			}
			while (num3 < num2);
		}
		return num2;
	}

	public int GetOrdinal(string name)
	{
		int num = _FindOrdinal(name);
		if (num == -1)
		{
			throw new ArgumentOutOfRangeException("name");
		}
		return num;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool GetBoolean(int i)
	{
		//IL_0015: Expected I, but got I8
		_CheckBounds(i);
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((long)i * 24L + (nint)m_pVar);
		if (11 == *(ushort*)ptr)
		{
			return -1 == *(short*)((ulong)(nint)ptr + 8uL);
		}
		return Convert.ToBoolean(GetValue(i), CultureInfo.InvariantCulture);
	}

	public unsafe byte GetByte(int i)
	{
		//IL_0015: Expected I, but got I8
		_CheckBounds(i);
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((long)i * 24L + (nint)m_pVar);
		if (20 == *(ushort*)ptr)
		{
			return Convert.ToByte(*(long*)((ulong)(nint)ptr + 8uL));
		}
		return Convert.ToByte(GetValue(i), CultureInfo.InvariantCulture);
	}

	public unsafe long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
	{
		//IL_0015: Expected I, but got I8
		//IL_0036: Expected I, but got I8
		_CheckBounds(i);
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((long)i * 24L + (nint)m_pVar);
		switch (*(ushort*)ptr)
		{
		case 65:
		{
			if (buffer == null)
			{
				return (uint)(*(int*)((ulong)(nint)ptr + 8uL));
			}
			IntPtr source = new IntPtr((void*)(*(long*)((ulong)(nint)ptr + 16uL) + fieldOffset));
			Marshal.Copy(source, buffer, bufferoffset, length);
			long num = (uint)(*(int*)((ulong)(nint)ptr + 8uL)) - fieldOffset;
			long num2 = length;
			return (num2 < num) ? num2 : num;
		}
		case 0:
			return 0L;
		default:
			throw new InvalidCastException();
		}
	}

	[return: MarshalAs(UnmanagedType.U2)]
	public unsafe char GetChar(int i)
	{
		//IL_0015: Expected I, but got I8
		_CheckBounds(i);
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((long)i * 24L + (nint)m_pVar);
		if (20 == *(ushort*)ptr)
		{
			return Convert.ToChar(*(long*)((ulong)(nint)ptr + 8uL));
		}
		return Convert.ToChar(GetValue(i), CultureInfo.InvariantCulture);
	}

	public long GetChars(int A_0, long A_1, char[] A_2, int A_3, int A_4)
	{
		throw new NotSupportedException("GetChars not supported.");
	}

	public Guid GetGuid(int A_0)
	{
		throw new NotSupportedException();
	}

	public unsafe short GetInt16(int i)
	{
		//IL_0015: Expected I, but got I8
		_CheckBounds(i);
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((long)i * 24L + (nint)m_pVar);
		if (20 == *(ushort*)ptr)
		{
			return Convert.ToInt16(*(long*)((ulong)(nint)ptr + 8uL));
		}
		return Convert.ToInt16(GetValue(i), CultureInfo.InvariantCulture);
	}

	public unsafe int GetInt32(int i)
	{
		//IL_0015: Expected I, but got I8
		_CheckBounds(i);
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((long)i * 24L + (nint)m_pVar);
		if (20 == *(ushort*)ptr)
		{
			return Convert.ToInt32(*(long*)((ulong)(nint)ptr + 8uL));
		}
		return Convert.ToInt32(GetValue(i), CultureInfo.InvariantCulture);
	}

	public unsafe long GetInt64(int i)
	{
		//IL_0015: Expected I, but got I8
		_CheckBounds(i);
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((long)i * 24L + (nint)m_pVar);
		if (20 == *(ushort*)ptr)
		{
			return *(long*)((ulong)(nint)ptr + 8uL);
		}
		return Convert.ToInt64(GetValue(i), CultureInfo.InvariantCulture);
	}

	public unsafe float GetFloat(int i)
	{
		//IL_0015: Expected I, but got I8
		_CheckBounds(i);
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((long)i * 24L + (nint)m_pVar);
		if (5 == *(ushort*)ptr)
		{
			return (float)(*(double*)((ulong)(nint)ptr + 8uL));
		}
		return (float)Convert.ToDouble(GetValue(i), CultureInfo.InvariantCulture);
	}

	public unsafe double GetDouble(int i)
	{
		//IL_0015: Expected I, but got I8
		_CheckBounds(i);
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((long)i * 24L + (nint)m_pVar);
		if (5 == *(ushort*)ptr)
		{
			return *(double*)((ulong)(nint)ptr + 8uL);
		}
		return Convert.ToDouble(GetValue(i), CultureInfo.InvariantCulture);
	}

	public unsafe string GetString(int i)
	{
		//IL_0015: Expected I, but got I8
		//IL_0025: Expected I, but got I8
		_CheckBounds(i);
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((long)i * 24L + (nint)m_pVar);
		string text = ((31 != *(ushort*)ptr) ? Convert.ToString(GetValue(i), CultureInfo.InvariantCulture) : new string((char*)(*(ulong*)((ulong)(nint)ptr + 8uL))));
		if (_ShouldInjectHitHighlightedContent(i))
		{
			return text + _GetHitHighlightedContent();
		}
		return text;
	}

	public decimal GetDecimal(int i)
	{
		_CheckBounds(i);
		return Convert.ToDecimal(GetValue(i), CultureInfo.InvariantCulture);
	}

	public unsafe DateTime GetDateTime(int i)
	{
		//IL_0015: Expected I, but got I8
		_CheckBounds(i);
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((long)i * 24L + (nint)m_pVar);
		if (*(ushort*)ptr == 64)
		{
			long num = (long)(uint)(*(int*)((ulong)(nint)ptr + 12uL)) * 4294967296L + (uint)(*(int*)((ulong)(nint)ptr + 8uL));
			if (num > 0)
			{
				return DateTime.FromFileTimeUtc(num);
			}
			return DateTime.MinValue;
		}
		return Convert.ToDateTime(GetValue(i), CultureInfo.InvariantCulture);
	}

	public IDataReader GetData(int A_0)
	{
		throw new NotSupportedException();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool IsDBNull(int i)
	{
		_CheckBounds(i);
		return 0 == *(ushort*)((long)i * 24L + (nint)m_pVar);
	}

	internal unsafe ResultTableInternal(IMSSDataReader* pDataReader, int iResultsReturned, int iTotalResults, [MarshalAs(UnmanagedType.U1)] bool fTotalExact, QueryInternal query)
	{
		//IL_00e5: Expected I, but got I8
		//IL_011c: Expected I, but got I8
		//IL_00f8: Expected I, but got I8
		//IL_014c: Expected I, but got I8
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected I, but got I8
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected I, but got I8
		//IL_0261: Expected I, but got I8
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		m_pQuery = query;
		if (query.QueryProperties == null)
		{
			throw new ArgumentNullException("query->QueryProperties");
		}
		StringCollection hitHighlightedProperties = query.QueryProperties.HitHighlightedProperties;
		if (hitHighlightedProperties == null)
		{
			throw new ArgumentNullException("query->QueryProperties->HitHighlightedProperties");
		}
		m_pHitHighlightedProperties = new Dictionary<string, int>(hitHighlightedProperties.Count, StringComparer.CurrentCultureIgnoreCase);
		StringEnumerator enumerator = hitHighlightedProperties.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				if (!m_pHitHighlightedProperties.ContainsKey(enumerator.Current))
				{
					m_pHitHighlightedProperties.Add(enumerator.Current, 0);
				}
			}
			while (enumerator.MoveNext());
		}
		m_pHitHighlightedContent = new StringBuilder();
		m_pDataReader = pDataReader;
		IntPtr pUnk = new IntPtr(pDataReader);
		m_comObjectWrapper = Marshal.GetObjectForIUnknown(pUnk);
		IMSSDataReader* pDataReader2 = m_pDataReader;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out IMSSSummarizer* ptr);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, global::_GUID*, void**, int>)(*(ulong*)(*(ulong*)pDataReader2)))((nint)pDataReader2, (global::_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._GUID_6952b97f_531f_4c50_b2f7_717023b9e720), (void**)(&ptr));
		if (ptr != null)
		{
			IMSSSummarizer* intPtr = ptr;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)intPtr + 16)))((nint)intPtr);
		}
		m_pSummarizer = ptr;
		uint rowLength = 0u;
		pDataReader2 = m_pDataReader;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out char** ptr2);
		int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char***, uint*, int>)(*(ulong*)(*(long*)pDataReader2 + 40)))((nint)pDataReader2, &ptr2, &rowLength);
		if (num < 0)
		{
			throw new SPException("Failed to GetColumnNames from m_pDataReader");
		}
		m_RowLength = (int)rowLength;
		pDataReader2 = m_pDataReader;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out uint* ptr3);
		num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint**, uint*, int>)(*(ulong*)(*(long*)pDataReader2 + 72)))((nint)pDataReader2, &ptr3, &rowLength);
		if (num < 0)
		{
			throw new SPException("Failed to GetColumnPids from m_pDataReader");
		}
		int rowLength2 = m_RowLength;
		m_colNames = new string[rowLength2];
		m_colPids = new int[rowLength2];
		int num2 = 0;
		if (0 < rowLength2)
		{
			long num3 = 0L;
			long num4 = 0L;
			do
			{
				m_colNames[num2] = new string((char*)(*(ulong*)(num4 + (nint)ptr2)));
				ref int reference = ref m_colPids[num2];
				reference = *(int*)(num3 + (nint)ptr3);
				num2++;
				num4 += 8;
				num3 += 4;
			}
			while (num2 < m_RowLength);
		}
		pDataReader2 = m_pDataReader;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort* pvtTypes);
		num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ushort**, uint*, int>)(*(ulong*)(*(long*)pDataReader2 + 48)))((nint)pDataReader2, &pvtTypes, &rowLength);
		if (num < 0)
		{
			throw new SPException("Failed to get RowsetType from m_pDataReader");
		}
		m_pvtTypes = pvtTypes;
		rowLength2 = m_RowLength;
		m_DataTypes = new Type[rowLength2];
		int num5 = 0;
		if (0 < rowLength2)
		{
			long num6 = 0L;
			do
			{
				m_DataTypes[num5] = GetTypeFromVartype(*(ushort*)((nint)m_pvtTypes + num6));
				num5++;
				num6 += 2;
			}
			while (num5 < m_RowLength);
		}
		tagMSSRequestedType tagMSSRequestedType = (tagMSSRequestedType)0;
		pDataReader2 = m_pDataReader;
		num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagMSSRequestedType*, int>)(*(ulong*)(*(long*)pDataReader2 + 24)))((nint)pDataReader2, &tagMSSRequestedType);
		if (num < 0)
		{
			throw new SPException("Failed to get RowsetType from m_pDataReader");
		}
		m_resultType = (ResultType)tagMSSRequestedType;
		m_resultsReturned = iResultsReturned;
		m_totalHits = ((tagMSSRequestedType == (tagMSSRequestedType)1) ? iTotalResults : iResultsReturned);
		m_totalExact = tagMSSRequestedType != (tagMSSRequestedType)1 || fTotalExact;
		m_schema = null;
		m_HitHighlightedPropertiesColumnOrdinal = _FindOrdinal("hithighlightedproperties");
	}

	internal Type GetTypeFromVartype(ushort type)
	{
		return (int)type switch
		{
			64 => typeof(DateTime), 
			31 => typeof(string), 
			20 => typeof(long), 
			11 => typeof(bool), 
			5 => typeof(double), 
			65 => typeof(byte[]), 
			4160 => typeof(DateTime[]), 
			4127 => typeof(string[]), 
			4116 => typeof(long[]), 
			4107 => typeof(bool[]), 
			4101 => typeof(double[]), 
			_ => throw new InvalidCastException(), 
		};
	}

	private int _FindOrdinal(string name)
	{
		int num = 0;
		if (0 < m_RowLength)
		{
			do
			{
				if (string.Compare(name, m_colNames[num], ignoreCase: true, CultureInfo.InvariantCulture) != 0)
				{
					num++;
					continue;
				}
				return num;
			}
			while (num < m_RowLength);
		}
		return -1;
	}

	private void _AppendHitHighlightedContent(string columnName, string content, string hitHighlightCount)
	{
		string value = columnName.ToLower(CultureInfo.CurrentUICulture);
		m_pHitHighlightedContent.Append("<");
		m_pHitHighlightedContent.Append(value);
		m_pHitHighlightedContent.Append(" hashh=\"");
		m_pHitHighlightedContent.Append(hitHighlightCount);
		m_pHitHighlightedContent.Append("\">");
		string text = content.Replace("<b>", "<c0>");
		text = text.Replace("<B>", "<c0>");
		text = text.Replace("</b>", "</c0>");
		text = text.Replace("</B>", "</c0>");
		m_pHitHighlightedContent.Append(text);
		m_pHitHighlightedContent.Append("</");
		m_pHitHighlightedContent.Append(value);
		m_pHitHighlightedContent.Append(">");
	}

	private void _ClearHitHighlightedContent()
	{
		m_pHitHighlightedContent.Remove(0, m_pHitHighlightedContent.Length);
	}

	private string _GetHitHighlightedContent()
	{
		return m_pHitHighlightedContent.ToString();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool _ShouldInjectHitHighlightedContent(int ordinal)
	{
		int num = ((m_pHitHighlightedProperties.Count > 0 && m_HitHighlightedPropertiesColumnOrdinal == ordinal) ? 1 : 0);
		return (byte)num != 0;
	}

	private void _CheckBounds(int i)
	{
		if (i < 0 || i >= m_RowLength)
		{
			throw new IndexOutOfRangeException("The requested column index exceeds the number of columns in the result table");
		}
	}

	protected void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007EResultTableInternal();
		}
		else
		{
			base.Finalize();
		}
	}

	public sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}
}
