using System;

namespace Microsoft.Office.Server.Data;

internal class SPChunked2DObjectArray : SPChunkedArray<object>
{
	private int m_nDim0;

	private int m_nDim1;

	public object this[int index0, int index1]
	{
		get
		{
			if (index0 >= m_nDim0)
			{
				throw new ArgumentOutOfRangeException("index0");
			}
			return base[checked(index1 * m_nDim0 + index0)];
		}
		set
		{
			if (index0 >= m_nDim0)
			{
				throw new ArgumentOutOfRangeException("index0");
			}
			base[checked(index1 * m_nDim0 + index0)] = value;
		}
	}

	public int Dimension0Length => m_nDim0;

	public int Dimension1Length => m_nDim1;

	public SPChunked2DObjectArray(int nDim0, int nDim1)
		: base(checked(nDim0 * nDim1))
	{
		m_nDim0 = nDim0;
		m_nDim1 = nDim1;
	}

	public override void Resize(int newDimension1Length)
	{
		if (newDimension1Length < 0)
		{
			throw new ArgumentOutOfRangeException("newDimension1Length");
		}
		checked
		{
			if (newDimension1Length < m_nDim1)
			{
				m_nDim1 = newDimension1Length;
				base.Resize(newDimension1Length * m_nDim0);
			}
			else if (newDimension1Length == m_nDim1 || newDimension1Length * m_nDim0 <= base.Length)
			{
				m_nDim1 = newDimension1Length;
			}
			else
			{
				int size = SPChunkedArray<object>.GetNumberOfChunks(newDimension1Length * m_nDim0) * SPChunkedArray<object>.ChunkSize;
				m_nDim1 = newDimension1Length;
				base.Resize(size);
			}
		}
	}
}
