namespace Microsoft.SharePoint.Utilities;

internal class SPInterval
{
	private long m_offsetLeft;

	private long m_offsetRight;

	internal static SPInterval EmptyAtOrigin => EmptyAtPoint(0L);

	internal long OffsetLeft => m_offsetLeft;

	internal long OffsetRight => m_offsetRight;

	internal long Count => m_offsetRight - m_offsetLeft;

	internal bool IsEmpty => m_offsetLeft == m_offsetRight;

	private SPInterval(long offsetLeft, long offsetRight)
	{
		m_offsetLeft = offsetLeft;
		m_offsetRight = offsetRight;
	}

	internal static SPInterval FromOffsetCount(long offset, long count)
	{
		return new SPInterval(offset, offset + count);
	}

	internal static SPInterval FromEndpoints(long offsetLeft, long offsetRight)
	{
		return new SPInterval(offsetLeft, offsetRight);
	}

	internal static SPInterval EmptyAtPoint(long offset)
	{
		return FromEndpoints(offset, offset);
	}

	internal bool Intersects(SPInterval other)
	{
		if (OffsetLeft < other.OffsetRight)
		{
			return other.OffsetLeft < OffsetRight;
		}
		return false;
	}
}
