using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001474 RID: 5236
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPFileFragment : IDisposable
	{
		// Token: 0x1700408E RID: 16526
		// (get) Token: 0x0600D396 RID: 54166 RVA: 0x0053E97F File Offset: 0x0053CB7F
		public SPFileFragmentPartition Partition
		{
			get
			{
				return this.m_part;
			}
		}

		// Token: 0x1700408F RID: 16527
		// (get) Token: 0x0600D397 RID: 54167 RVA: 0x0053E987 File Offset: 0x0053CB87
		public SPFileFragmentId Id
		{
			get
			{
				return this.m_Id;
			}
		}

		// Token: 0x17004090 RID: 16528
		// (get) Token: 0x0600D398 RID: 54168 RVA: 0x0053E98F File Offset: 0x0053CB8F
		public SPFileFragmentTag Tag
		{
			get
			{
				return this.m_tag;
			}
		}

		// Token: 0x17004091 RID: 16529
		// (get) Token: 0x0600D399 RID: 54169 RVA: 0x0053E997 File Offset: 0x0053CB97
		public Stream Data
		{
			get
			{
				return this.m_data;
			}
		}

		// Token: 0x17004092 RID: 16530
		// (get) Token: 0x0600D39A RID: 54170 RVA: 0x0053E99F File Offset: 0x0053CB9F
		public int Size
		{
			get
			{
				return this.m_size;
			}
		}

		// Token: 0x17004093 RID: 16531
		// (get) Token: 0x0600D39B RID: 54171 RVA: 0x0053E9A7 File Offset: 0x0053CBA7
		public int Offset
		{
			get
			{
				return this.m_offset;
			}
		}

		// Token: 0x17004094 RID: 16532
		// (get) Token: 0x0600D39C RID: 54172 RVA: 0x0053E9AF File Offset: 0x0053CBAF
		internal bool Disposed
		{
			get
			{
				return this.m_disposed;
			}
		}

		// Token: 0x0600D39D RID: 54173 RVA: 0x0053E9B8 File Offset: 0x0053CBB8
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
			if (size < 0 || offset < 0 || data.Length < (long)size || data.Length < (long)offset || (long)(offset + size) > data.Length || (offset != 0 && !data.CanSeek))
			{
				throw new ArgumentOutOfRangeException("size");
			}
			if (Id != null)
			{
				this.m_Id = new SPFileFragmentId(Id);
			}
			if (tag != null)
			{
				this.m_tag = new SPFileFragmentTag(tag);
			}
			this.m_part = part;
			this.m_data = data;
			this.m_size = size;
			this.m_offset = offset;
		}

		// Token: 0x0600D39E RID: 54174 RVA: 0x0053EA80 File Offset: 0x0053CC80
		public void Dispose()
		{
			if (!this.m_disposed)
			{
				if (this.m_data != null)
				{
					this.m_data.Dispose();
				}
				this.m_disposed = true;
			}
		}

		// Token: 0x04008637 RID: 34359
		private SPFileFragmentId m_Id;

		// Token: 0x04008638 RID: 34360
		private SPFileFragmentTag m_tag;

		// Token: 0x04008639 RID: 34361
		private Stream m_data;

		// Token: 0x0400863A RID: 34362
		private int m_size;

		// Token: 0x0400863B RID: 34363
		private int m_offset;

		// Token: 0x0400863C RID: 34364
		private bool m_disposed;

		// Token: 0x0400863D RID: 34365
		private SPFileFragmentPartition m_part;
	}
}
