using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal sealed class SPFileFragment : IDisposable
{
	private SPFileFragmentId m_Id;

	private SPFileFragmentTag m_tag;

	private Stream m_data;

	private int m_size;

	private int m_offset;

	private bool m_disposed;

	private SPFileFragmentPartition m_part;

	public SPFileFragmentPartition Partition => m_part;

	public SPFileFragmentId Id => m_Id;

	public SPFileFragmentTag Tag => m_tag;

	public Stream Data => m_data;

	public int Size => m_size;

	public int Offset => m_offset;

	internal bool Disposed => m_disposed;

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPFileFragment(SPFileFragmentId Id, SPFileFragmentTag tag, SPFileFragmentPartition part, Stream data, int size, int offset)
	{
		if (part == null)
		{
			throw SPUtility.GetStandardArgumentNullException("part");
		}
		if (data == null)
		{
			throw SPUtility.GetStandardArgumentNullException("data");
		}
		if (size < 0 || offset < 0 || data.Length < size || data.Length < offset || offset + size > data.Length || (offset != 0 && !data.CanSeek))
		{
			throw new ArgumentOutOfRangeException("size");
		}
		if (Id != null)
		{
			m_Id = new SPFileFragmentId(Id);
		}
		if (tag != null)
		{
			m_tag = new SPFileFragmentTag(tag);
		}
		m_part = part;
		m_data = data;
		m_size = size;
		m_offset = offset;
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			if (m_data != null)
			{
				m_data.Dispose();
			}
			m_disposed = true;
		}
	}
}
