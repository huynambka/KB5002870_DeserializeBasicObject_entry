using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFileStream : Stream, IReleaseResource
{
	private Stream m_stm;

	private ILockBytes m_ilb;

	private bool m_bReadOnly;

	private SPWeb m_web;

	internal ILockBytes LockBytes => m_ilb;

	public override bool CanRead
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_stm.CanRead;
		}
	}

	public override bool CanWrite
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!m_bReadOnly)
			{
				return m_stm.CanWrite;
			}
			return false;
		}
	}

	public override bool CanSeek
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_stm.CanSeek;
		}
	}

	public override long Length
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_stm.Length;
		}
	}

	public override long Position
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_stm.Position;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_stm.Position = value;
		}
	}

	public SPFileStream(SPWeb web, int sizeHint)
	{
		IClose val = null;
		try
		{
			SPCoordinatedStreamBuffer sPCoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateEmptyRaw(sizeHint);
			val = (IClose)(object)((sPCoordinatedStreamBuffer is IClose) ? sPCoordinatedStreamBuffer : null);
			sPCoordinatedStreamBuffer.SetFullFileFilled();
			m_ilb = sPCoordinatedStreamBuffer.GetLockBytes();
			m_stm = sPCoordinatedStreamBuffer.GetStream();
		}
		finally
		{
			if (val != null)
			{
				val.Close();
			}
		}
		m_web = web;
		m_bReadOnly = false;
		m_web.PinResource(this);
	}

	internal SPFileStream(ISPCoordinatedLockBytesSource ispcsb, SPWeb web, bool readOnly)
	{
		m_stm = ispcsb.GetStream();
		m_ilb = ispcsb.GetLockBytes();
		m_stm.Position = 0L;
		m_bReadOnly = readOnly;
		m_web = web;
		m_web.PinResource(this);
	}

	internal SPFileStream(SPCoordinatedLockBytesBase clbb, SPWeb web, bool readOnly)
		: this(clbb.LockBytesSource, web, readOnly)
	{
	}

	internal SPFileStream(Stream stm, SPWeb web, bool readOnly)
	{
		m_stm = stm;
		m_ilb = SPStreamUtils.LockBytesFromStream(m_stm);
		m_web = web;
		m_bReadOnly = readOnly;
		m_web.PinResource(this);
	}

	internal static SPFileStream CreateFromObj(object obj, SPWeb web, bool readOnly)
	{
		SPCoordinatedLockBytesBase sPCoordinatedLockBytesBase = obj as SPCoordinatedLockBytesBase;
		CobaltStream cobaltStream = obj as CobaltStream;
		if (sPCoordinatedLockBytesBase != null)
		{
			return new SPFileStream(sPCoordinatedLockBytesBase, web, readOnly);
		}
		if (cobaltStream != null)
		{
			return new SPFileStream(cobaltStream.GetStream(), web, readOnly);
		}
		throw new ArgumentException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Close()
	{
		Release();
		m_web.UnpinResource(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Flush()
	{
		if (!CanWrite)
		{
			throw new InvalidOperationException();
		}
		m_stm.Flush();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int Read([In][Out] byte[] buffer, int offset, int count)
	{
		if (!CanRead)
		{
			throw new InvalidOperationException();
		}
		return m_stm.Read(buffer, offset, count);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override long Seek(long offset, SeekOrigin origin)
	{
		if (!CanSeek)
		{
			throw new InvalidOperationException();
		}
		return m_stm.Seek(offset, origin);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void SetLength(long value)
	{
		if (!CanWrite)
		{
			throw new InvalidOperationException();
		}
		m_stm.SetLength(value);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Write(byte[] buffer, int offset, int count)
	{
		if (!CanWrite)
		{
			throw new InvalidOperationException();
		}
		m_stm.Write(buffer, offset, count);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Release()
	{
		if (m_stm != null)
		{
			m_stm.Close();
			m_stm = null;
		}
	}
}
