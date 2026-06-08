using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SP1DSafeArrayWriter : ISP1DSafeArrayWriter
{
	private object[] m_dataArray;

	private int m_iElemsUsed;

	private int m_iElemsAlloc;

	public object[] DataArray => m_dataArray;

	public int ElementCount => m_iElemsUsed;

	public void SetElementCount(int cElements)
	{
		if (cElements <= m_iElemsAlloc)
		{
			m_iElemsAlloc = cElements;
		}
	}

	public void SetUTF8String(int iElem, IntPtr pvData, int cchData)
	{
		m_dataArray[iElem] = SPStringCallback.ConvertNativeUTF8String(pvData, cchData);
	}

	public unsafe void SetUTF16String(int iElem, IntPtr pvData, int cchData)
	{
		if (pvData == IntPtr.Zero || cchData == 0)
		{
			m_dataArray[iElem] = string.Empty;
			return;
		}
		char* value = (char*)(void*)pvData;
		m_dataArray[iElem] = new string(value, 0, cchData);
	}

	public void SetBytes(int iElem, IntPtr pvData, int cbData)
	{
		byte[] array = new byte[cbData];
		Marshal.Copy(pvData, array, 0, cbData);
		m_dataArray[iElem] = array;
	}

	public void SetGuid(int iElem, IntPtr pvData)
	{
		byte[] array = new byte[16];
		Marshal.Copy(pvData, array, 0, 16);
		m_dataArray[iElem] = new Guid(array);
	}

	public unsafe void SetGuids(int iElem, int iCount, IntPtr pvData)
	{
		EnsurePosition(iElem + iCount - 1);
		byte[] array = new byte[16];
		byte* ptr = (byte*)(void*)pvData;
		for (int i = 0; i < iCount; i++)
		{
			Marshal.Copy((IntPtr)(ptr + (nint)16 * (nint)i), array, 0, 16);
			m_dataArray[iElem + i] = new Guid(array);
		}
	}

	public void SetBool(int iElem, byte bData)
	{
		m_dataArray[iElem] = ((bData != 0) ? true : false);
	}

	public void SetInt8(int iElem, sbyte bData)
	{
		m_dataArray[iElem] = bData;
	}

	public void SetUInt8(int iElem, byte ubData)
	{
		m_dataArray[iElem] = ubData;
	}

	public void SetInt16(int iElem, short sData)
	{
		m_dataArray[iElem] = sData;
	}

	public void SetUInt16(int iElem, ushort usData)
	{
		m_dataArray[iElem] = usData;
	}

	public void SetInt32(int iElem, int iData)
	{
		m_dataArray[iElem] = iData;
	}

	public void SetUInt32(int iElem, uint uiData)
	{
		m_dataArray[iElem] = uiData;
	}

	public void SetInt64(int iElem, long llData)
	{
		m_dataArray[iElem] = llData;
	}

	public void SetUInt64(int iElem, ulong ullData)
	{
		m_dataArray[iElem] = ullData;
	}

	public void SetDateTimeTicks(int iElem, long llData)
	{
		m_dataArray[iElem] = new DateTime(llData);
	}

	public void SetDouble(int iElem, double dData)
	{
		m_dataArray[iElem] = dData;
	}

	public void SetNull(int iElem)
	{
		m_dataArray[iElem] = null;
	}

	public void SetVariant(int iElem, object varData)
	{
		m_dataArray[iElem] = varData;
	}

	public void EnsurePosition(int iElem)
	{
		if (iElem < m_iElemsUsed)
		{
			return;
		}
		if (iElem >= m_iElemsAlloc)
		{
			m_iElemsAlloc = m_iElemsAlloc * 2 + 16;
			if (iElem >= m_iElemsAlloc)
			{
				m_iElemsAlloc = iElem + 1;
			}
			object[] array = new object[m_iElemsAlloc];
			if (m_dataArray != null)
			{
				Array.Copy(m_dataArray, array, m_iElemsUsed);
			}
			m_dataArray = array;
		}
		m_iElemsUsed = iElem + 1;
	}
}
