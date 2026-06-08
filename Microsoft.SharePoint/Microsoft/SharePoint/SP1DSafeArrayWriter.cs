using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001513 RID: 5395
	internal class SP1DSafeArrayWriter : ISP1DSafeArrayWriter
	{
		// Token: 0x0600DC1C RID: 56348 RVA: 0x0056956B File Offset: 0x0056776B
		public void SetElementCount(int cElements)
		{
			if (cElements <= this.m_iElemsAlloc)
			{
				this.m_iElemsAlloc = cElements;
			}
		}

		// Token: 0x0600DC1D RID: 56349 RVA: 0x0056957D File Offset: 0x0056777D
		public void SetUTF8String(int iElem, IntPtr pvData, int cchData)
		{
			this.m_dataArray[iElem] = SPStringCallback.ConvertNativeUTF8String(pvData, cchData);
		}

		// Token: 0x0600DC1E RID: 56350 RVA: 0x00569590 File Offset: 0x00567790
		public unsafe void SetUTF16String(int iElem, IntPtr pvData, int cchData)
		{
			if (pvData == IntPtr.Zero || cchData == 0)
			{
				this.m_dataArray[iElem] = string.Empty;
				return;
			}
			char* ptr = (char*)(void*)pvData;
			this.m_dataArray[iElem] = new string(ptr, 0, cchData);
		}

		// Token: 0x0600DC1F RID: 56351 RVA: 0x005695D4 File Offset: 0x005677D4
		public void SetBytes(int iElem, IntPtr pvData, int cbData)
		{
			byte[] array = new byte[cbData];
			Marshal.Copy(pvData, array, 0, cbData);
			this.m_dataArray[iElem] = array;
		}

		// Token: 0x0600DC20 RID: 56352 RVA: 0x005695FC File Offset: 0x005677FC
		public void SetGuid(int iElem, IntPtr pvData)
		{
			byte[] array = new byte[16];
			Marshal.Copy(pvData, array, 0, 16);
			this.m_dataArray[iElem] = new Guid(array);
		}

		// Token: 0x0600DC21 RID: 56353 RVA: 0x00569630 File Offset: 0x00567830
		public unsafe void SetGuids(int iElem, int iCount, IntPtr pvData)
		{
			this.EnsurePosition(iElem + iCount - 1);
			byte[] array = new byte[16];
			byte* ptr = (byte*)(void*)pvData;
			for (int i = 0; i < iCount; i++)
			{
				Marshal.Copy((IntPtr)((void*)(ptr + (IntPtr)16 * (IntPtr)i)), array, 0, 16);
				this.m_dataArray[iElem + i] = new Guid(array);
			}
		}

		// Token: 0x0600DC22 RID: 56354 RVA: 0x0056968D File Offset: 0x0056788D
		public void SetBool(int iElem, byte bData)
		{
			this.m_dataArray[iElem] = bData != 0;
		}

		// Token: 0x0600DC23 RID: 56355 RVA: 0x005696A3 File Offset: 0x005678A3
		public void SetInt8(int iElem, sbyte bData)
		{
			this.m_dataArray[iElem] = bData;
		}

		// Token: 0x0600DC24 RID: 56356 RVA: 0x005696B3 File Offset: 0x005678B3
		public void SetUInt8(int iElem, byte ubData)
		{
			this.m_dataArray[iElem] = ubData;
		}

		// Token: 0x0600DC25 RID: 56357 RVA: 0x005696C3 File Offset: 0x005678C3
		public void SetInt16(int iElem, short sData)
		{
			this.m_dataArray[iElem] = sData;
		}

		// Token: 0x0600DC26 RID: 56358 RVA: 0x005696D3 File Offset: 0x005678D3
		public void SetUInt16(int iElem, ushort usData)
		{
			this.m_dataArray[iElem] = usData;
		}

		// Token: 0x0600DC27 RID: 56359 RVA: 0x005696E3 File Offset: 0x005678E3
		public void SetInt32(int iElem, int iData)
		{
			this.m_dataArray[iElem] = iData;
		}

		// Token: 0x0600DC28 RID: 56360 RVA: 0x005696F3 File Offset: 0x005678F3
		public void SetUInt32(int iElem, uint uiData)
		{
			this.m_dataArray[iElem] = uiData;
		}

		// Token: 0x0600DC29 RID: 56361 RVA: 0x00569703 File Offset: 0x00567903
		public void SetInt64(int iElem, long llData)
		{
			this.m_dataArray[iElem] = llData;
		}

		// Token: 0x0600DC2A RID: 56362 RVA: 0x00569713 File Offset: 0x00567913
		public void SetUInt64(int iElem, ulong ullData)
		{
			this.m_dataArray[iElem] = ullData;
		}

		// Token: 0x0600DC2B RID: 56363 RVA: 0x00569723 File Offset: 0x00567923
		public void SetDateTimeTicks(int iElem, long llData)
		{
			this.m_dataArray[iElem] = new DateTime(llData);
		}

		// Token: 0x0600DC2C RID: 56364 RVA: 0x00569738 File Offset: 0x00567938
		public void SetDouble(int iElem, double dData)
		{
			this.m_dataArray[iElem] = dData;
		}

		// Token: 0x0600DC2D RID: 56365 RVA: 0x00569748 File Offset: 0x00567948
		public void SetNull(int iElem)
		{
			this.m_dataArray[iElem] = null;
		}

		// Token: 0x0600DC2E RID: 56366 RVA: 0x00569753 File Offset: 0x00567953
		public void SetVariant(int iElem, object varData)
		{
			this.m_dataArray[iElem] = varData;
		}

		// Token: 0x0600DC2F RID: 56367 RVA: 0x00569760 File Offset: 0x00567960
		public void EnsurePosition(int iElem)
		{
			if (iElem >= this.m_iElemsUsed)
			{
				if (iElem >= this.m_iElemsAlloc)
				{
					this.m_iElemsAlloc = this.m_iElemsAlloc * 2 + 16;
					if (iElem >= this.m_iElemsAlloc)
					{
						this.m_iElemsAlloc = iElem + 1;
					}
					object[] array = new object[this.m_iElemsAlloc];
					if (this.m_dataArray != null)
					{
						Array.Copy(this.m_dataArray, array, this.m_iElemsUsed);
					}
					this.m_dataArray = array;
				}
				this.m_iElemsUsed = iElem + 1;
			}
		}

		// Token: 0x170043CA RID: 17354
		// (get) Token: 0x0600DC30 RID: 56368 RVA: 0x005697D8 File Offset: 0x005679D8
		public object[] DataArray
		{
			get
			{
				return this.m_dataArray;
			}
		}

		// Token: 0x170043CB RID: 17355
		// (get) Token: 0x0600DC31 RID: 56369 RVA: 0x005697E0 File Offset: 0x005679E0
		public int ElementCount
		{
			get
			{
				return this.m_iElemsUsed;
			}
		}

		// Token: 0x04008AE6 RID: 35558
		private object[] m_dataArray;

		// Token: 0x04008AE7 RID: 35559
		private int m_iElemsUsed;

		// Token: 0x04008AE8 RID: 35560
		private int m_iElemsAlloc;
	}
}
