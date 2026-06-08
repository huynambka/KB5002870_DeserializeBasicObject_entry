using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001512 RID: 5394
	internal class SP2DSafeArrayWriter : ISP2DSafeArrayWriter
	{
		// Token: 0x0600DC00 RID: 56320 RVA: 0x005691A1 File Offset: 0x005673A1
		public void SetColumnCount(int cCols)
		{
			this.m_iCols = cCols;
		}

		// Token: 0x0600DC01 RID: 56321 RVA: 0x005691AA File Offset: 0x005673AA
		public void SetRowCount(int cRows)
		{
			if (cRows * this.m_iCols <= this.m_dataArray.Length)
			{
				this.m_iRowsUsed = cRows;
			}
		}

		// Token: 0x0600DC02 RID: 56322 RVA: 0x005691C8 File Offset: 0x005673C8
		public void SetUTF8String(int iRow, int iCol, IntPtr pvData, int cchData)
		{
			this.m_dataArray[iCol, iRow] = SPStringCallback.ConvertNativeUTF8String(pvData, cchData);
		}

		// Token: 0x0600DC03 RID: 56323 RVA: 0x005691E0 File Offset: 0x005673E0
		public unsafe void SetUTF16String(int iRow, int iCol, IntPtr pvData, int cchData)
		{
			if (pvData == IntPtr.Zero || cchData == 0)
			{
				this.m_dataArray[iCol, iRow] = string.Empty;
				return;
			}
			char* ptr = (char*)(void*)pvData;
			this.m_dataArray[iCol, iRow] = new string(ptr, 0, cchData);
		}

		// Token: 0x0600DC04 RID: 56324 RVA: 0x0056922E File Offset: 0x0056742E
		private void SetUTF16StringHelper(int iRow, int iCol, IntPtr pvData, int cchData)
		{
			if (cchData >= 0)
			{
				this.SetUTF16String(iRow, iCol, pvData, cchData);
			}
		}

		// Token: 0x0600DC05 RID: 56325 RVA: 0x00569240 File Offset: 0x00567440
		public unsafe void SetUTF16StringsForRow(int iRow, int iColStart, IntPtr pvData, IntPtr rgcchData, int cData)
		{
			int num = 0;
			char* ptr = (char*)(void*)pvData;
			this.EnsureRow(iRow);
			for (int i = 0; i < cData; i++)
			{
				int num2 = *(int*)((byte*)(void*)rgcchData + (IntPtr)i * 4);
				if (num2 < 0)
				{
					this.SetNull(iRow, i + iColStart);
				}
				else
				{
					this.SetUTF16String(iRow, i + iColStart, (IntPtr)((void*)ptr), num2);
					num += num2;
					ptr += num2;
				}
			}
		}

		// Token: 0x0600DC06 RID: 56326 RVA: 0x005692A4 File Offset: 0x005674A4
		public unsafe void SetUTF16StringsForRows(int iRowStart, int iRowEnd, IntPtr pvData, IntPtr rgcchData, int cData)
		{
			int num = 0;
			char* ptr = (char*)(void*)pvData;
			this.EnsureRow(iRowEnd);
			int* ptr2 = (int*)(void*)rgcchData;
			for (int i = iRowStart; i <= iRowEnd; i++)
			{
				for (int j = 0; j < this.m_iCols; j++)
				{
					int num2 = *(ptr2++);
					if (num2 < 0)
					{
						this.SetNull(i, j);
					}
					else
					{
						this.SetUTF16StringHelper(i, j, (IntPtr)((void*)ptr), num2);
						num += num2;
						ptr += num2;
					}
				}
			}
		}

		// Token: 0x0600DC07 RID: 56327 RVA: 0x00569320 File Offset: 0x00567520
		public void SetBytes(int iRow, int iCol, IntPtr pvData, int cbData)
		{
			byte[] array = new byte[cbData];
			Marshal.Copy(pvData, array, 0, cbData);
			this.m_dataArray[iCol, iRow] = array;
		}

		// Token: 0x0600DC08 RID: 56328 RVA: 0x00569350 File Offset: 0x00567550
		public void SetGuid(int iRow, int iCol, IntPtr pvData)
		{
			byte[] array = new byte[16];
			Marshal.Copy(pvData, array, 0, 16);
			this.m_dataArray[iCol, iRow] = new Guid(array);
		}

		// Token: 0x0600DC09 RID: 56329 RVA: 0x00569387 File Offset: 0x00567587
		public void SetBool(int iRow, int iCol, byte bData)
		{
			this.m_dataArray[iCol, iRow] = bData != 0;
		}

		// Token: 0x0600DC0A RID: 56330 RVA: 0x005693A2 File Offset: 0x005675A2
		public void SetInt8(int iRow, int iCol, sbyte bData)
		{
			this.m_dataArray[iCol, iRow] = bData;
		}

		// Token: 0x0600DC0B RID: 56331 RVA: 0x005693B7 File Offset: 0x005675B7
		public void SetUInt8(int iRow, int iCol, byte ubData)
		{
			this.m_dataArray[iCol, iRow] = ubData;
		}

		// Token: 0x0600DC0C RID: 56332 RVA: 0x005693CC File Offset: 0x005675CC
		public void SetInt16(int iRow, int iCol, short sData)
		{
			this.m_dataArray[iCol, iRow] = sData;
		}

		// Token: 0x0600DC0D RID: 56333 RVA: 0x005693E1 File Offset: 0x005675E1
		public void SetUInt16(int iRow, int iCol, ushort usData)
		{
			this.m_dataArray[iCol, iRow] = usData;
		}

		// Token: 0x0600DC0E RID: 56334 RVA: 0x005693F6 File Offset: 0x005675F6
		public void SetInt32(int iRow, int iCol, int iData)
		{
			this.m_dataArray[iCol, iRow] = iData;
		}

		// Token: 0x0600DC0F RID: 56335 RVA: 0x0056940B File Offset: 0x0056760B
		public void SetUInt32(int iRow, int iCol, uint uiData)
		{
			this.m_dataArray[iCol, iRow] = uiData;
		}

		// Token: 0x0600DC10 RID: 56336 RVA: 0x00569420 File Offset: 0x00567620
		public void SetInt64(int iRow, int iCol, long llData)
		{
			this.m_dataArray[iCol, iRow] = llData;
		}

		// Token: 0x0600DC11 RID: 56337 RVA: 0x00569435 File Offset: 0x00567635
		public void SetUInt64(int iRow, int iCol, ulong ullData)
		{
			this.m_dataArray[iCol, iRow] = ullData;
		}

		// Token: 0x0600DC12 RID: 56338 RVA: 0x0056944A File Offset: 0x0056764A
		public void SetDateTimeTicks(int iRow, int iCol, long llData)
		{
			this.m_dataArray[iCol, iRow] = new DateTime(llData);
		}

		// Token: 0x0600DC13 RID: 56339 RVA: 0x00569464 File Offset: 0x00567664
		public void SetDouble(int iRow, int iCol, double dData)
		{
			this.m_dataArray[iCol, iRow] = dData;
		}

		// Token: 0x0600DC14 RID: 56340 RVA: 0x00569479 File Offset: 0x00567679
		public void SetNull(int iRow, int iCol)
		{
			this.m_dataArray[iCol, iRow] = null;
		}

		// Token: 0x0600DC15 RID: 56341 RVA: 0x00569489 File Offset: 0x00567689
		public void SetVariant(int iRow, int iCol, object varData)
		{
			this.m_dataArray[iCol, iRow] = varData;
		}

		// Token: 0x0600DC16 RID: 56342 RVA: 0x0056949C File Offset: 0x0056769C
		public void EnsureRow(int iRow)
		{
			if (this.m_dataArray == null)
			{
				this.m_dataArray = new SPChunked2DObjectArray(this.m_iCols, 0);
			}
			if (iRow >= this.m_iRowsUsed)
			{
				if (iRow + 1 > this.m_dataArray.Dimension1Length)
				{
					this.m_dataArray.Resize(iRow + 1);
				}
				this.m_iRowsUsed = iRow + 1;
			}
		}

		// Token: 0x170043C6 RID: 17350
		// (get) Token: 0x0600DC17 RID: 56343 RVA: 0x005694F4 File Offset: 0x005676F4
		public object[,] DataArray
		{
			get
			{
				object[,] array = new object[this.m_iCols, this.m_iRowsUsed];
				for (int i = 0; i < this.m_iRowsUsed; i++)
				{
					for (int j = 0; j < this.m_iCols; j++)
					{
						array[j, i] = this.m_dataArray[j, i];
					}
				}
				return array;
			}
		}

		// Token: 0x170043C7 RID: 17351
		// (get) Token: 0x0600DC18 RID: 56344 RVA: 0x0056954B File Offset: 0x0056774B
		public SPChunked2DObjectArray ChunkedDataArray
		{
			get
			{
				return this.m_dataArray;
			}
		}

		// Token: 0x170043C8 RID: 17352
		// (get) Token: 0x0600DC19 RID: 56345 RVA: 0x00569553 File Offset: 0x00567753
		public int ColumnCount
		{
			get
			{
				return this.m_iCols;
			}
		}

		// Token: 0x170043C9 RID: 17353
		// (get) Token: 0x0600DC1A RID: 56346 RVA: 0x0056955B File Offset: 0x0056775B
		public int RowCount
		{
			get
			{
				return this.m_iRowsUsed;
			}
		}

		// Token: 0x04008AE3 RID: 35555
		private SPChunked2DObjectArray m_dataArray;

		// Token: 0x04008AE4 RID: 35556
		private int m_iRowsUsed;

		// Token: 0x04008AE5 RID: 35557
		private int m_iCols;
	}
}
