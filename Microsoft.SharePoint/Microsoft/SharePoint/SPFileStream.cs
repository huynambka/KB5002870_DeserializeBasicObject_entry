using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001697 RID: 5783
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFileStream : Stream, IReleaseResource
	{
		// Token: 0x0600EAFE RID: 60158 RVA: 0x005BE8F4 File Offset: 0x005BCAF4
		public SPFileStream(SPWeb web, int sizeHint)
		{
			Microsoft.SharePoint.Library.IClose close = null;
			try
			{
				SPCoordinatedStreamBuffer spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateEmptyRaw((long)sizeHint);
				close = spcoordinatedStreamBuffer as Microsoft.SharePoint.Library.IClose;
				spcoordinatedStreamBuffer.SetFullFileFilled();
				this.m_ilb = spcoordinatedStreamBuffer.GetLockBytes();
				this.m_stm = spcoordinatedStreamBuffer.GetStream();
			}
			finally
			{
				if (close != null)
				{
					close.Close();
				}
			}
			this.m_web = web;
			this.m_bReadOnly = false;
			this.m_web.PinResource(this);
		}

		// Token: 0x0600EAFF RID: 60159 RVA: 0x005BE96C File Offset: 0x005BCB6C
		internal SPFileStream(ISPCoordinatedLockBytesSource ispcsb, SPWeb web, bool readOnly)
		{
			this.m_stm = ispcsb.GetStream();
			this.m_ilb = ispcsb.GetLockBytes();
			this.m_stm.Position = 0L;
			this.m_bReadOnly = readOnly;
			this.m_web = web;
			this.m_web.PinResource(this);
		}

		// Token: 0x0600EB00 RID: 60160 RVA: 0x005BE9BE File Offset: 0x005BCBBE
		internal SPFileStream(SPCoordinatedLockBytesBase clbb, SPWeb web, bool readOnly)
			: this(clbb.LockBytesSource, web, readOnly)
		{
		}

		// Token: 0x0600EB01 RID: 60161 RVA: 0x005BE9CE File Offset: 0x005BCBCE
		internal SPFileStream(Stream stm, SPWeb web, bool readOnly)
		{
			this.m_stm = stm;
			this.m_ilb = SPStreamUtils.LockBytesFromStream(this.m_stm);
			this.m_web = web;
			this.m_bReadOnly = readOnly;
			this.m_web.PinResource(this);
		}

		// Token: 0x0600EB02 RID: 60162 RVA: 0x005BEA08 File Offset: 0x005BCC08
		internal static SPFileStream CreateFromObj(object obj, SPWeb web, bool readOnly)
		{
			SPCoordinatedLockBytesBase spcoordinatedLockBytesBase = obj as SPCoordinatedLockBytesBase;
			CobaltStream cobaltStream = obj as CobaltStream;
			if (spcoordinatedLockBytesBase != null)
			{
				return new SPFileStream(spcoordinatedLockBytesBase, web, readOnly);
			}
			if (cobaltStream != null)
			{
				return new SPFileStream(cobaltStream.GetStream(), web, readOnly);
			}
			throw new ArgumentException();
		}

		// Token: 0x170047E1 RID: 18401
		// (get) Token: 0x0600EB03 RID: 60163 RVA: 0x005BEA45 File Offset: 0x005BCC45
		internal Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes LockBytes
		{
			get
			{
				return this.m_ilb;
			}
		}

		// Token: 0x170047E2 RID: 18402
		// (get) Token: 0x0600EB04 RID: 60164 RVA: 0x005BEA4D File Offset: 0x005BCC4D
		public override bool CanRead
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_stm.CanRead;
			}
		}

		// Token: 0x170047E3 RID: 18403
		// (get) Token: 0x0600EB05 RID: 60165 RVA: 0x005BEA5A File Offset: 0x005BCC5A
		public override bool CanWrite
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !this.m_bReadOnly && this.m_stm.CanWrite;
			}
		}

		// Token: 0x170047E4 RID: 18404
		// (get) Token: 0x0600EB06 RID: 60166 RVA: 0x005BEA71 File Offset: 0x005BCC71
		public override bool CanSeek
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_stm.CanSeek;
			}
		}

		// Token: 0x170047E5 RID: 18405
		// (get) Token: 0x0600EB07 RID: 60167 RVA: 0x005BEA7E File Offset: 0x005BCC7E
		public override long Length
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_stm.Length;
			}
		}

		// Token: 0x170047E6 RID: 18406
		// (get) Token: 0x0600EB08 RID: 60168 RVA: 0x005BEA8B File Offset: 0x005BCC8B
		// (set) Token: 0x0600EB09 RID: 60169 RVA: 0x005BEA98 File Offset: 0x005BCC98
		public override long Position
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_stm.Position;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_stm.Position = value;
			}
		}

		// Token: 0x0600EB0A RID: 60170 RVA: 0x005BEAA6 File Offset: 0x005BCCA6
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Close()
		{
			this.Release();
			this.m_web.UnpinResource(this);
		}

		// Token: 0x0600EB0B RID: 60171 RVA: 0x005BEABA File Offset: 0x005BCCBA
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Flush()
		{
			if (!this.CanWrite)
			{
				throw new InvalidOperationException();
			}
			this.m_stm.Flush();
		}

		// Token: 0x0600EB0C RID: 60172 RVA: 0x005BEAD5 File Offset: 0x005BCCD5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int Read([In] [Out] byte[] buffer, int offset, int count)
		{
			if (!this.CanRead)
			{
				throw new InvalidOperationException();
			}
			return this.m_stm.Read(buffer, offset, count);
		}

		// Token: 0x0600EB0D RID: 60173 RVA: 0x005BEAF3 File Offset: 0x005BCCF3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (!this.CanSeek)
			{
				throw new InvalidOperationException();
			}
			return this.m_stm.Seek(offset, origin);
		}

		// Token: 0x0600EB0E RID: 60174 RVA: 0x005BEB10 File Offset: 0x005BCD10
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void SetLength(long value)
		{
			if (!this.CanWrite)
			{
				throw new InvalidOperationException();
			}
			this.m_stm.SetLength(value);
		}

		// Token: 0x0600EB0F RID: 60175 RVA: 0x005BEB2C File Offset: 0x005BCD2C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (!this.CanWrite)
			{
				throw new InvalidOperationException();
			}
			this.m_stm.Write(buffer, offset, count);
		}

		// Token: 0x0600EB10 RID: 60176 RVA: 0x005BEB4A File Offset: 0x005BCD4A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Release()
		{
			if (this.m_stm != null)
			{
				this.m_stm.Close();
				this.m_stm = null;
			}
		}

		// Token: 0x040093BD RID: 37821
		private Stream m_stm;

		// Token: 0x040093BE RID: 37822
		private Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes m_ilb;

		// Token: 0x040093BF RID: 37823
		private bool m_bReadOnly;

		// Token: 0x040093C0 RID: 37824
		private SPWeb m_web;
	}
}
