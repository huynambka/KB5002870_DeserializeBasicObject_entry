using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SP2DSafeArrayWriter : ISP2DSafeArrayWriter
{
	private SPChunked2DObjectArray m_dataArray;

	private int m_iRowsUsed;

	private int m_iCols;

	public object[,] DataArray
	{
		get
		{
			object[,] array = new object[m_iCols, m_iRowsUsed];
			for (int i = 0; i < m_iRowsUsed; i++)
			{
				for (int j = 0; j < m_iCols; j++)
				{
					array[j, i] = m_dataArray[j, i];
				}
			}
			return array;
		}
	}

	public SPChunked2DObjectArray ChunkedDataArray => m_dataArray;

	public int ColumnCount => m_iCols;

	public int RowCount => m_iRowsUsed;

	public void SetColumnCount(int cCols)
	{
		m_iCols = cCols;
	}

	public void SetRowCount(int cRows)
	{
		if (cRows * m_iCols <= m_dataArray.Length)
		{
			m_iRowsUsed = cRows;
		}
	}

	public void SetUTF8String(int iRow, int iCol, IntPtr pvData, int cchData)
	{
		m_dataArray[iCol, iRow] = SPStringCallback.ConvertNativeUTF8String(pvData, cchData);
	}

	public unsafe void SetUTF16String(int iRow, int iCol, IntPtr pvData, int cchData)
	{
		if (pvData == IntPtr.Zero || cchData == 0)
		{
			m_dataArray[iCol, iRow] = string.Empty;
			return;
		}
		char* value = (char*)(void*)pvData;
		m_dataArray[iCol, iRow] = new string(value, 0, cchData);
	}

	private void SetUTF16StringHelper(int iRow, int iCol, IntPtr pvData, int cchData)
	{
		if (cchData >= 0)
		{
			SetUTF16String(iRow, iCol, pvData, cchData);
		}
	}

	public unsafe void SetUTF16StringsForRow(int iRow, int iColStart, IntPtr pvData, IntPtr rgcchData, int cData)
	{
		int num = 0;
		char* ptr = (char*)(void*)pvData;
		EnsureRow(iRow);
		for (int i = 0; i < cData; i++)
		{
			int num2 = ((int*)(void*)rgcchData)[i];
			if (num2 < 0)
			{
				SetNull(iRow, i + iColStart);
				continue;
			}
			SetUTF16String(iRow, i + iColStart, (IntPtr)ptr, num2);
			num += num2;
			ptr += num2;
		}
	}

	public unsafe void SetUTF16StringsForRows(int iRowStart, int iRowEnd, IntPtr pvData, IntPtr rgcchData, int cData)
	{
		int num = 0;
		char* ptr = (char*)(void*)pvData;
		EnsureRow(iRowEnd);
		int* ptr2 = (int*)(void*)rgcchData;
		for (int i = iRowStart; i <= iRowEnd; i++)
		{
			for (int j = 0; j < m_iCols; j++)
			{
				int num2 = *(ptr2++);
				if (num2 < 0)
				{
					SetNull(i, j);
					continue;
				}
				SetUTF16StringHelper(i, j, (IntPtr)ptr, num2);
				num += num2;
				ptr += num2;
			}
		}
	}

	public void SetBytes(int iRow, int iCol, IntPtr pvData, int cbData)
	{
		byte[] array = new byte[cbData];
		Marshal.Copy(pvData, array, 0, cbData);
		m_dataArray[iCol, iRow] = array;
	}

	public void SetGuid(int iRow, int iCol, IntPtr pvData)
	{
		byte[] array = new byte[16];
		Marshal.Copy(pvData, array, 0, 16);
		m_dataArray[iCol, iRow] = new Guid(array);
	}

	public void SetBool(int iRow, int iCol, byte bData)
	{
		m_dataArray[iCol, iRow] = ((bData != 0) ? true : false);
	}

	public void SetInt8(int iRow, int iCol, sbyte bData)
	{
		m_dataArray[iCol, iRow] = bData;
	}

	public void SetUInt8(int iRow, int iCol, byte ubData)
	{
		m_dataArray[iCol, iRow] = ubData;
	}

	public void SetInt16(int iRow, int iCol, short sData)
	{
		m_dataArray[iCol, iRow] = sData;
	}

	public void SetUInt16(int iRow, int iCol, ushort usData)
	{
		m_dataArray[iCol, iRow] = usData;
	}

	public void SetInt32(int iRow, int iCol, int iData)
	{
		m_dataArray[iCol, iRow] = iData;
	}

	public void SetUInt32(int iRow, int iCol, uint uiData)
	{
		m_dataArray[iCol, iRow] = uiData;
	}

	public void SetInt64(int iRow, int iCol, long llData)
	{
		m_dataArray[iCol, iRow] = llData;
	}

	public void SetUInt64(int iRow, int iCol, ulong ullData)
	{
		m_dataArray[iCol, iRow] = ullData;
	}

	public void SetDateTimeTicks(int iRow, int iCol, long llData)
	{
		m_dataArray[iCol, iRow] = new DateTime(llData);
	}

	public void SetDouble(int iRow, int iCol, double dData)
	{
		m_dataArray[iCol, iRow] = dData;
	}

	public void SetNull(int iRow, int iCol)
	{
		m_dataArray[iCol, iRow] = null;
	}

	public void SetVariant(int iRow, int iCol, object varData)
	{
		m_dataArray[iCol, iRow] = varData;
	}

	public void EnsureRow(int iRow)
	{
		if (m_dataArray == null)
		{
			m_dataArray = new SPChunked2DObjectArray(m_iCols, 0);
		}
		if (iRow >= m_iRowsUsed)
		{
			if (iRow + 1 > m_dataArray.Dimension1Length)
			{
				m_dataArray.Resize(iRow + 1);
			}
			m_iRowsUsed = iRow + 1;
		}
	}
}
