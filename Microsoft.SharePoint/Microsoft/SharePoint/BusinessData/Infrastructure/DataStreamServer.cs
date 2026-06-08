using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003600 RID: 13824
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal abstract class DataStreamServer : Stream
	{
		// Token: 0x0602026D RID: 131693 RVA: 0x00B21C3A File Offset: 0x00B1FE3A
		protected DataStreamServer()
		{
			this.buffer = new LinkedList<byte[]>();
			this.bufferIndex = 0;
		}

		// Token: 0x1700A4CD RID: 42189
		// (get) Token: 0x0602026E RID: 131694 RVA: 0x00B21C54 File Offset: 0x00B1FE54
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700A4CE RID: 42190
		// (get) Token: 0x0602026F RID: 131695 RVA: 0x00B21C57 File Offset: 0x00B1FE57
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700A4CF RID: 42191
		// (get) Token: 0x06020270 RID: 131696 RVA: 0x00B21C5A File Offset: 0x00B1FE5A
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06020271 RID: 131697 RVA: 0x00B21C5D File Offset: 0x00B1FE5D
		public override void Flush()
		{
		}

		// Token: 0x1700A4D0 RID: 42192
		// (get) Token: 0x06020272 RID: 131698 RVA: 0x00B21C5F File Offset: 0x00B1FE5F
		public override long Length
		{
			get
			{
				return -1L;
			}
		}

		// Token: 0x1700A4D1 RID: 42193
		// (get) Token: 0x06020273 RID: 131699 RVA: 0x00B21C63 File Offset: 0x00B1FE63
		// (set) Token: 0x06020274 RID: 131700 RVA: 0x00B21C67 File Offset: 0x00B1FE67
		public override long Position
		{
			get
			{
				return -1L;
			}
			set
			{
			}
		}

		// Token: 0x06020275 RID: 131701 RVA: 0x00B21C69 File Offset: 0x00B1FE69
		public void PushData(byte[] data)
		{
			this.buffer.AddLast(data);
		}

		// Token: 0x06020276 RID: 131702
		protected abstract void CheckBuffer();

		// Token: 0x06020277 RID: 131703 RVA: 0x00B21C78 File Offset: 0x00B1FE78
		private void MoveToNextSegment()
		{
			if (this.buffer.Count > 0)
			{
				this.buffer.RemoveFirst();
				this.bufferIndex = 0;
				this.CheckBuffer();
			}
		}

		// Token: 0x1700A4D2 RID: 42194
		// (get) Token: 0x06020278 RID: 131704 RVA: 0x00B21CA0 File Offset: 0x00B1FEA0
		private bool EOS
		{
			get
			{
				if (this.buffer.Count == 0)
				{
					this.CheckBuffer();
				}
				return this.buffer.Count == 0;
			}
		}

		// Token: 0x06020279 RID: 131705 RVA: 0x00B21CC4 File Offset: 0x00B1FEC4
		public override int Read(byte[] inbuffer, int offset, int count)
		{
			if (this.EOS)
			{
				return 0;
			}
			int num = this.buffer.First.Value.Length - this.bufferIndex;
			int num2 = 0;
			while (count != 0 && !this.EOS)
			{
				if (num >= count)
				{
					Array.Copy(this.buffer.First.Value, this.bufferIndex, inbuffer, offset, count);
					num2 += count;
					this.bufferIndex += count;
					if (num == count)
					{
						this.CheckBuffer();
						this.MoveToNextSegment();
					}
					count = 0;
				}
				else
				{
					Array.Copy(this.buffer.First.Value, this.bufferIndex, inbuffer, offset, num);
					num2 += num;
					count -= num;
					offset += num;
					this.MoveToNextSegment();
					if (!this.EOS)
					{
						num = this.buffer.First.Value.Length;
					}
				}
			}
			return num2;
		}

		// Token: 0x0602027A RID: 131706 RVA: 0x00B21DA1 File Offset: 0x00B1FFA1
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0602027B RID: 131707 RVA: 0x00B21DA8 File Offset: 0x00B1FFA8
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0602027C RID: 131708 RVA: 0x00B21DB0 File Offset: 0x00B1FFB0
		public override void Write(byte[] bufferToReadFrom, int offset, int count)
		{
			if (count == 0)
			{
				return;
			}
			byte[] array = new byte[count];
			Array.Copy(bufferToReadFrom, offset, array, 0, count);
			this.PushData(array);
		}

		// Token: 0x0602027D RID: 131709
		public abstract void SetStreamData(object[] data, IParameterCollection p);

		// Token: 0x0401A4B2 RID: 107698
		private LinkedList<byte[]> buffer;

		// Token: 0x0401A4B3 RID: 107699
		private int bufferIndex;
	}
}
