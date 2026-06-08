using System;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A94 RID: 6804
	internal abstract class SPCoordinatedStreamBuffer : ISPCoordinatedStreamBuffer
	{
		// Token: 0x1400004A RID: 74
		// (add) Token: 0x0601101F RID: 69663 RVA: 0x00694948 File Offset: 0x00692B48
		// (remove) Token: 0x06011020 RID: 69664 RVA: 0x00694980 File Offset: 0x00692B80
		private event FilledInterval m_fi;

		// Token: 0x06011021 RID: 69665 RVA: 0x006949B5 File Offset: 0x00692BB5
		internal SPCoordinatedStreamBuffer(long offsetMax)
		{
			this.m_are = null;
			this.m_isFilled = new SPIntervalSet();
			this.m_isUnneeded = new SPIntervalSet();
			this.m_offsetMax = offsetMax;
			this.m_iRequested = SPInterval.EmptyAtOrigin;
		}

		// Token: 0x06011022 RID: 69666 RVA: 0x006949EC File Offset: 0x00692BEC
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		internal void RegisterBackgroundFiller(SPBackgroundFileFiller bff, bool startFilling)
		{
			if (bff != null)
			{
				this.m_are = new AutoResetEvent(false);
			}
			this.m_bff = bff;
			if (startFilling && SPFarm.CheckFlag(ServerDebugFlags.DisableBackgroundFilling))
			{
				startFilling = false;
			}
			if (this.m_bff != null && startFilling)
			{
				this.m_bff.Fill();
			}
		}

		// Token: 0x06011023 RID: 69667 RVA: 0x00694A28 File Offset: 0x00692C28
		internal void MarkUnneeded(SPInterval i)
		{
			lock (this.m_isUnneeded)
			{
				this.m_isUnneeded.AddInterval(i);
			}
		}

		// Token: 0x06011024 RID: 69668 RVA: 0x00694A70 File Offset: 0x00692C70
		internal void ResetUnneededNoFill()
		{
			SPIntervalSet spintervalSet = null;
			lock (this.m_isFilled)
			{
				spintervalSet = this.m_isFilled.Clone();
			}
			lock (this.m_isUnneeded)
			{
				this.m_isUnneeded = spintervalSet;
			}
		}

		// Token: 0x06011025 RID: 69669 RVA: 0x00694AEC File Offset: 0x00692CEC
		internal void ResetUnneeded()
		{
			this.ResetUnneededNoFill();
			if (this.m_bff != null)
			{
				this.m_bff.Fill();
			}
		}

		// Token: 0x06011026 RID: 69670 RVA: 0x00694B08 File Offset: 0x00692D08
		internal void RestrictFillInterval(SPInterval i)
		{
			long num = i.OffsetLeft;
			num -= num % 8040L;
			long num2 = i.OffsetRight;
			long num3 = num2 % 8040L;
			if (num3 > 0L)
			{
				num3 = 8040L - num3;
				if (num2 > this.m_offsetMax - num3)
				{
					num2 = this.m_offsetMax;
				}
				else
				{
					num2 += num3;
				}
			}
			this.ResetUnneeded();
			this.MarkUnneeded(SPInterval.FromEndpoints(0L, num));
			this.MarkUnneeded(SPInterval.FromEndpoints(num2, this.m_offsetMax));
		}

		// Token: 0x06011027 RID: 69671 RVA: 0x00694B84 File Offset: 0x00692D84
		internal void MarkFilled(SPInterval i)
		{
			if (this.m_fi != null)
			{
				this.m_fi(i);
			}
			lock (this.m_isFilled)
			{
				this.m_isFilled.AddInterval(i);
				if (!this.m_iRequested.IsEmpty && this.CheckIntervalFilled(this.m_iRequested))
				{
					this.m_iRequested = SPInterval.EmptyAtPoint(i.OffsetRight);
					this.m_are.Set();
				}
			}
			this.MarkUnneeded(i);
		}

		// Token: 0x06011028 RID: 69672 RVA: 0x00694C20 File Offset: 0x00692E20
		internal void WakeForError()
		{
			lock (this.m_isFilled)
			{
				if (!this.m_iRequested.IsEmpty)
				{
					this.m_iRequested = SPInterval.EmptyAtPoint(this.m_iRequested.OffsetLeft);
					this.m_are.Set();
				}
			}
		}

		// Token: 0x06011029 RID: 69673 RVA: 0x00694C8C File Offset: 0x00692E8C
		internal void WaitForIntervalFill(SPInterval i)
		{
			SPInterval spinterval = SPInterval.FromEndpoints((i.OffsetLeft <= this.m_offsetMax) ? i.OffsetLeft : this.m_offsetMax, (i.OffsetRight <= this.m_offsetMax) ? i.OffsetRight : this.m_offsetMax);
			while (!this.CheckIntervalFilled(spinterval))
			{
				lock (this.m_isFilled)
				{
					this.m_iRequested = spinterval;
					if (this.m_bff == null)
					{
						throw new InvalidOperationException();
					}
					this.m_are.Reset();
				}
				this.m_bff.Fill();
				this.m_are.WaitOne();
			}
			lock (this.m_isFilled)
			{
				this.m_iRequested = SPInterval.EmptyAtPoint(spinterval.OffsetRight);
			}
		}

		// Token: 0x0601102A RID: 69674 RVA: 0x00694D84 File Offset: 0x00692F84
		internal SPInterval GetNextNeededInterval(long alignment)
		{
			long num = 0L;
			lock (this.m_isFilled)
			{
				num = this.m_iRequested.OffsetLeft;
				if (alignment > 1L)
				{
					num -= num % alignment;
				}
			}
			if (num > this.m_offsetMax)
			{
				num = this.m_offsetMax;
			}
			SPInterval spinterval = this.GetNextNeededIntervalCore(SPInterval.FromEndpoints(num, this.m_offsetMax));
			if (spinterval.IsEmpty && num > 0L)
			{
				spinterval = this.GetNextNeededIntervalCore(SPInterval.FromEndpoints(0L, num));
			}
			return spinterval;
		}

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x0601102B RID: 69675 RVA: 0x00694E18 File Offset: 0x00693018
		// (remove) Token: 0x0601102C RID: 69676 RVA: 0x00694E21 File Offset: 0x00693021
		internal event FilledInterval OnIntervalFilled
		{
			add
			{
				this.m_fi += value;
			}
			remove
			{
				this.m_fi -= value;
			}
		}

		// Token: 0x0601102D RID: 69677 RVA: 0x00694E2C File Offset: 0x0069302C
		public virtual void WaitForFullFile()
		{
			SPInterval spinterval = SPInterval.FromEndpoints(0L, this.m_offsetMax);
			this.WaitForIntervalFill(spinterval);
		}

		// Token: 0x0601102E RID: 69678
		public abstract void SetLength(long length);

		// Token: 0x0601102F RID: 69679 RVA: 0x00694E50 File Offset: 0x00693050
		public void SetFullFileFilled()
		{
			SPInterval spinterval = SPInterval.FromEndpoints(0L, this.m_offsetMax);
			this.MarkFilled(spinterval);
		}

		// Token: 0x06011030 RID: 69680 RVA: 0x00694E74 File Offset: 0x00693074
		private bool CheckIntervalFilled(SPInterval i)
		{
			lock (this.m_isFilled)
			{
				i = this.m_isFilled.FindFirstUnsetInterval(i);
			}
			return i.IsEmpty || i.OffsetLeft >= this.m_offsetMax;
		}

		// Token: 0x06011031 RID: 69681 RVA: 0x00694ED8 File Offset: 0x006930D8
		private SPInterval GetNextNeededIntervalCore(SPInterval i)
		{
			SPInterval spinterval;
			lock (this.m_isUnneeded)
			{
				spinterval = this.m_isUnneeded.FindFirstUnsetInterval(i);
			}
			return spinterval;
		}

		// Token: 0x06011032 RID: 69682 RVA: 0x00694F20 File Offset: 0x00693120
		public virtual long FillAtOffsetFromDataReader(long offsetLeft, SqlDataReader dr, int column)
		{
			byte[] array = new byte[64320];
			long bytes = dr.GetBytes(column, 0L, null, 0, 0);
			long num = 0L;
			int num3;
			for (long num2 = bytes; num2 > 0L; num2 -= (long)num3)
			{
				num3 = array.Length;
				if (num2 < (long)num3)
				{
					num3 = (int)num2;
				}
				dr.GetBytes(column, num, array, 0, num3);
				this.FillAtOffsetFromByteArray(offsetLeft + num, array, num3, 0);
				num += (long)num3;
			}
			return bytes;
		}

		// Token: 0x06011033 RID: 69683 RVA: 0x00694F87 File Offset: 0x00693187
		public void Shutdown()
		{
			if (this.m_bff != null)
			{
				this.m_bff.Dispose();
				this.m_bff = null;
			}
			else
			{
				this.DoneFilling();
			}
			if (this.m_are != null)
			{
				this.m_are.Close();
				this.m_are = null;
			}
		}

		// Token: 0x06011034 RID: 69684 RVA: 0x00694FC5 File Offset: 0x006931C5
		internal virtual void DoneFilling()
		{
		}

		// Token: 0x06011035 RID: 69685
		public abstract void FillAtOffsetFromByteArray(long offset, byte[] rgb, int length, int rgbOffset);

		// Token: 0x06011036 RID: 69686
		public abstract ILockBytes GetLockBytes();

		// Token: 0x06011037 RID: 69687
		public abstract Stream GetStream();

		// Token: 0x06011038 RID: 69688
		[PreserveSig]
		public unsafe abstract int FillAtOffsetFromIntPtr(long offset, byte* data, uint length);

		// Token: 0x06011039 RID: 69689
		public abstract void FillFromChunkedByteArray(SPChunkedArray<byte> chunkedarr);

		// Token: 0x0400AE59 RID: 44633
		private AutoResetEvent m_are;

		// Token: 0x0400AE5A RID: 44634
		private SPIntervalSet m_isUnneeded;

		// Token: 0x0400AE5B RID: 44635
		private SPIntervalSet m_isFilled;

		// Token: 0x0400AE5C RID: 44636
		private SPInterval m_iRequested;

		// Token: 0x0400AE5D RID: 44637
		private long m_offsetMax;

		// Token: 0x0400AE5F RID: 44639
		private SPBackgroundFileFiller m_bff;
	}
}
