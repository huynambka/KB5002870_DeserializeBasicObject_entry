using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db
{
	// Token: 0x02003768 RID: 14184
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class DbLobStream : Stream
	{
		// Token: 0x06020D9C RID: 134556 RVA: 0x00B60618 File Offset: 0x00B5E818
		internal DbLobStream(IDataRecord dataRecord, DbLobStream.StreamType streamType)
		{
			if ((dataRecord.GetFieldType(0).Equals(typeof(char[])) && streamType != DbLobStream.StreamType.Character) || (dataRecord.GetFieldType(0).Equals(typeof(byte[])) && streamType != DbLobStream.StreamType.Byte))
			{
				throw new InvalidCastException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbLobStream_StreamCastInvalid"), new object[]
				{
					dataRecord.GetFieldType(0).Name,
					streamType.ToString()
				}));
			}
			this.dataRecord = dataRecord;
			this.position = 0L;
			this.streamType = streamType;
		}

		// Token: 0x1700A72C RID: 42796
		// (get) Token: 0x06020D9D RID: 134557 RVA: 0x00B606BC File Offset: 0x00B5E8BC
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700A72D RID: 42797
		// (get) Token: 0x06020D9E RID: 134558 RVA: 0x00B606BF File Offset: 0x00B5E8BF
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700A72E RID: 42798
		// (get) Token: 0x06020D9F RID: 134559 RVA: 0x00B606C2 File Offset: 0x00B5E8C2
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06020DA0 RID: 134560 RVA: 0x00B606C8 File Offset: 0x00B5E8C8
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (origin == SeekOrigin.Begin)
			{
				this.Position = offset;
				return this.Position;
			}
			if (origin == SeekOrigin.Current)
			{
				this.Position += offset;
				return this.Position;
			}
			if (origin == SeekOrigin.End)
			{
				this.Position = this.Length + offset;
				return this.Position;
			}
			throw new InvalidProgramException();
		}

		// Token: 0x1700A72F RID: 42799
		// (get) Token: 0x06020DA1 RID: 134561 RVA: 0x00B6071D File Offset: 0x00B5E91D
		// (set) Token: 0x06020DA2 RID: 134562 RVA: 0x00B60728 File Offset: 0x00B5E928
		public override long Position
		{
			get
			{
				return this.position;
			}
			set
			{
				if (value < this.position || value > this.Length)
				{
					throw new ArgumentOutOfRangeException("value", Resources.ResourceManager.GetString("ApplicationRegistry_DbLobStream_ReverseSeek"));
				}
				if (value % 2L != 0L)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_DbLobStream_CharStreamMisalignedAccess"), "value");
				}
				this.position = value;
			}
		}

		// Token: 0x1700A730 RID: 42800
		// (get) Token: 0x06020DA3 RID: 134563 RVA: 0x00B6078C File Offset: 0x00B5E98C
		public override long Length
		{
			get
			{
				if (this.streamType == DbLobStream.StreamType.Byte)
				{
					return this.dataRecord.GetBytes(0, this.position, null, 0, 0);
				}
				if (this.streamType == DbLobStream.StreamType.Character)
				{
					return this.dataRecord.GetChars(0, this.position / 2L, null, 0, 0) * 2L;
				}
				throw new InvalidProgramException();
			}
		}

		// Token: 0x06020DA4 RID: 134564 RVA: 0x00B607E1 File Offset: 0x00B5E9E1
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06020DA5 RID: 134565 RVA: 0x00B607E8 File Offset: 0x00B5E9E8
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06020DA6 RID: 134566 RVA: 0x00B607F0 File Offset: 0x00B5E9F0
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (this.streamType == DbLobStream.StreamType.Byte)
			{
				int num = Convert.ToInt32(this.dataRecord.GetBytes(0, this.position, buffer, offset, count));
				this.position += (long)num;
				return num;
			}
			if (this.streamType != DbLobStream.StreamType.Character)
			{
				throw new InvalidProgramException();
			}
			if (buffer.Length % 2 != 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_DbLobStream_CharStreamMisalignedAccess"), "buffer");
			}
			if (offset % 2 != 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_DbLobStream_CharStreamMisalignedAccess"), "offset");
			}
			if (count % 2 != 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_DbLobStream_CharStreamMisalignedAccess"), "count");
			}
			char[] array = new char[buffer.Length / 2];
			int num2 = Convert.ToInt32(this.dataRecord.GetChars(0, this.position / 2L, array, offset / 2, count / 2) * 2L);
			this.position += (long)num2;
			Encoding.Unicode.GetBytes(array, offset / 2, count / 2, buffer, offset);
			return num2;
		}

		// Token: 0x06020DA7 RID: 134567 RVA: 0x00B60904 File Offset: 0x00B5EB04
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0401AB20 RID: 109344
		private IDataRecord dataRecord;

		// Token: 0x0401AB21 RID: 109345
		private long position;

		// Token: 0x0401AB22 RID: 109346
		private DbLobStream.StreamType streamType;

		// Token: 0x02003769 RID: 14185
		public enum StreamType
		{
			// Token: 0x0401AB24 RID: 109348
			Byte,
			// Token: 0x0401AB25 RID: 109349
			Character
		}
	}
}
