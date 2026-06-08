using System;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal abstract class SPCoordinatedStreamBuffer : ISPCoordinatedStreamBuffer
{
	private AutoResetEvent m_are;

	private SPIntervalSet m_isUnneeded;

	private SPIntervalSet m_isFilled;

	private SPInterval m_iRequested;

	private long m_offsetMax;

	private SPBackgroundFileFiller m_bff;

	private event FilledInterval m_fi;

	internal event FilledInterval OnIntervalFilled
	{
		add
		{
			m_fi += value;
		}
		remove
		{
			m_fi -= value;
		}
	}

	internal SPCoordinatedStreamBuffer(long offsetMax)
	{
		m_are = null;
		m_isFilled = new SPIntervalSet();
		m_isUnneeded = new SPIntervalSet();
		m_offsetMax = offsetMax;
		m_iRequested = SPInterval.EmptyAtOrigin;
	}

	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal void RegisterBackgroundFiller(SPBackgroundFileFiller bff, bool startFilling)
	{
		if (bff != null)
		{
			m_are = new AutoResetEvent(initialState: false);
		}
		m_bff = bff;
		if (startFilling && SPFarm.CheckFlag((ServerDebugFlags)6))
		{
			startFilling = false;
		}
		if (m_bff != null && startFilling)
		{
			m_bff.Fill();
		}
	}

	internal void MarkUnneeded(SPInterval i)
	{
		lock (m_isUnneeded)
		{
			m_isUnneeded.AddInterval(i);
		}
	}

	internal void ResetUnneededNoFill()
	{
		SPIntervalSet isUnneeded = null;
		lock (m_isFilled)
		{
			isUnneeded = m_isFilled.Clone();
		}
		lock (m_isUnneeded)
		{
			m_isUnneeded = isUnneeded;
		}
	}

	internal void ResetUnneeded()
	{
		ResetUnneededNoFill();
		if (m_bff != null)
		{
			m_bff.Fill();
		}
	}

	internal void RestrictFillInterval(SPInterval i)
	{
		long offsetLeft = i.OffsetLeft;
		offsetLeft -= offsetLeft % 8040;
		long num = i.OffsetRight;
		long num2 = num % 8040;
		if (num2 > 0)
		{
			num2 = 8040 - num2;
			num = ((num <= m_offsetMax - num2) ? (num + num2) : m_offsetMax);
		}
		ResetUnneeded();
		MarkUnneeded(SPInterval.FromEndpoints(0L, offsetLeft));
		MarkUnneeded(SPInterval.FromEndpoints(num, m_offsetMax));
	}

	internal void MarkFilled(SPInterval i)
	{
		if (this.m_fi != null)
		{
			this.m_fi(i);
		}
		lock (m_isFilled)
		{
			m_isFilled.AddInterval(i);
			if (!m_iRequested.IsEmpty && CheckIntervalFilled(m_iRequested))
			{
				m_iRequested = SPInterval.EmptyAtPoint(i.OffsetRight);
				m_are.Set();
			}
		}
		MarkUnneeded(i);
	}

	internal void WakeForError()
	{
		lock (m_isFilled)
		{
			if (!m_iRequested.IsEmpty)
			{
				m_iRequested = SPInterval.EmptyAtPoint(m_iRequested.OffsetLeft);
				m_are.Set();
			}
		}
	}

	internal void WaitForIntervalFill(SPInterval i)
	{
		SPInterval sPInterval = SPInterval.FromEndpoints((i.OffsetLeft <= m_offsetMax) ? i.OffsetLeft : m_offsetMax, (i.OffsetRight <= m_offsetMax) ? i.OffsetRight : m_offsetMax);
		while (!CheckIntervalFilled(sPInterval))
		{
			lock (m_isFilled)
			{
				m_iRequested = sPInterval;
				if (m_bff == null)
				{
					throw new InvalidOperationException();
				}
				m_are.Reset();
			}
			m_bff.Fill();
			m_are.WaitOne();
		}
		lock (m_isFilled)
		{
			m_iRequested = SPInterval.EmptyAtPoint(sPInterval.OffsetRight);
		}
	}

	internal SPInterval GetNextNeededInterval(long alignment)
	{
		long num = 0L;
		lock (m_isFilled)
		{
			num = m_iRequested.OffsetLeft;
			if (alignment > 1)
			{
				num -= num % alignment;
			}
		}
		if (num > m_offsetMax)
		{
			num = m_offsetMax;
		}
		SPInterval nextNeededIntervalCore = GetNextNeededIntervalCore(SPInterval.FromEndpoints(num, m_offsetMax));
		if (nextNeededIntervalCore.IsEmpty && num > 0)
		{
			nextNeededIntervalCore = GetNextNeededIntervalCore(SPInterval.FromEndpoints(0L, num));
		}
		return nextNeededIntervalCore;
	}

	public virtual void WaitForFullFile()
	{
		SPInterval i = SPInterval.FromEndpoints(0L, m_offsetMax);
		WaitForIntervalFill(i);
	}

	public abstract void SetLength(long length);

	public void SetFullFileFilled()
	{
		SPInterval i = SPInterval.FromEndpoints(0L, m_offsetMax);
		MarkFilled(i);
	}

	private bool CheckIntervalFilled(SPInterval i)
	{
		lock (m_isFilled)
		{
			i = m_isFilled.FindFirstUnsetInterval(i);
		}
		if (!i.IsEmpty)
		{
			return i.OffsetLeft >= m_offsetMax;
		}
		return true;
	}

	private SPInterval GetNextNeededIntervalCore(SPInterval i)
	{
		lock (m_isUnneeded)
		{
			return m_isUnneeded.FindFirstUnsetInterval(i);
		}
	}

	public virtual long FillAtOffsetFromDataReader(long offsetLeft, SqlDataReader dr, int column)
	{
		byte[] array = new byte[64320];
		long bytes = dr.GetBytes(column, 0L, null, 0, 0);
		long num = 0L;
		long num2 = bytes;
		while (num2 > 0)
		{
			int num3 = array.Length;
			if (num2 < num3)
			{
				num3 = (int)num2;
			}
			dr.GetBytes(column, num, array, 0, num3);
			FillAtOffsetFromByteArray(offsetLeft + num, array, num3, 0);
			num += num3;
			num2 -= num3;
		}
		return bytes;
	}

	public void Shutdown()
	{
		if (m_bff != null)
		{
			m_bff.Dispose();
			m_bff = null;
		}
		else
		{
			DoneFilling();
		}
		if (m_are != null)
		{
			m_are.Close();
			m_are = null;
		}
	}

	internal virtual void DoneFilling()
	{
	}

	public abstract void FillAtOffsetFromByteArray(long offset, byte[] rgb, int length, int rgbOffset);

	public abstract ILockBytes GetLockBytes();

	public abstract Stream GetStream();

	[PreserveSig]
	public unsafe abstract int FillAtOffsetFromIntPtr(long offset, byte* data, uint length);

	public abstract void FillFromChunkedByteArray(SPChunkedArray<byte> chunkedarr);
}
