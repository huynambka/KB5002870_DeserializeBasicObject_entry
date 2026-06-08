using System;
using System.Collections;
using System.IO;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001470 RID: 5232
	internal class SPByteArray : IComparable, IEnumerable
	{
		// Token: 0x1700408C RID: 16524
		// (get) Token: 0x0600D373 RID: 54131 RVA: 0x0053E47E File Offset: 0x0053C67E
		public virtual int Length
		{
			get
			{
				return this.m_len;
			}
		}

		// Token: 0x1700408D RID: 16525
		public virtual byte this[int offset]
		{
			get
			{
				return this.ReadByte(offset);
			}
		}

		// Token: 0x0600D375 RID: 54133 RVA: 0x0053E490 File Offset: 0x0053C690
		public SPByteArray(byte[] bytes, int length, bool copy)
		{
			if (bytes == null || length < 0 || bytes.Length < length)
			{
				throw new ArgumentException();
			}
			this.m_len = length;
			if (copy)
			{
				this.m_bytes = new byte[this.m_len];
				for (int i = 0; i < this.m_len; i++)
				{
					this.m_bytes[i] = bytes[i];
				}
			}
			else
			{
				this.m_bytes = bytes;
			}
			for (int j = 0; j < this.m_len; j++)
			{
				this.m_hashCode += Convert.ToInt32(this.m_bytes[j]);
			}
		}

		// Token: 0x0600D376 RID: 54134 RVA: 0x0053E521 File Offset: 0x0053C721
		public override int GetHashCode()
		{
			return this.m_hashCode;
		}

		// Token: 0x0600D377 RID: 54135 RVA: 0x0053E529 File Offset: 0x0053C729
		public override bool Equals(object id)
		{
			return this.Equals(id as SPByteArray);
		}

		// Token: 0x0600D378 RID: 54136 RVA: 0x0053E538 File Offset: 0x0053C738
		public virtual bool Equals(SPByteArray id2)
		{
			if (id2 == null || id2.Length != this.Length)
			{
				return false;
			}
			for (int i = 0; i < this.Length; i++)
			{
				if (this.m_bytes[i] != id2.m_bytes[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600D379 RID: 54137 RVA: 0x0053E57E File Offset: 0x0053C77E
		public static bool operator <(SPByteArray a, SPByteArray b)
		{
			return a != null && b != null && a.CompareTo(b) < 0;
		}

		// Token: 0x0600D37A RID: 54138 RVA: 0x0053E592 File Offset: 0x0053C792
		public static bool operator ==(SPByteArray a, SPByteArray b)
		{
			return object.ReferenceEquals(a, b) || (a != null && b != null && a.Equals(b));
		}

		// Token: 0x0600D37B RID: 54139 RVA: 0x0053E5AE File Offset: 0x0053C7AE
		public static bool operator !=(SPByteArray a, SPByteArray b)
		{
			return !(a == b);
		}

		// Token: 0x0600D37C RID: 54140 RVA: 0x0053E5BA File Offset: 0x0053C7BA
		public static bool operator >(SPByteArray a, SPByteArray b)
		{
			return a != null && b != null && a.CompareTo(b) > 0;
		}

		// Token: 0x0600D37D RID: 54141 RVA: 0x0053E5D0 File Offset: 0x0053C7D0
		public virtual int CompareTo(object id)
		{
			SPByteArray spbyteArray = id as SPByteArray;
			if (spbyteArray == null)
			{
				return -1;
			}
			if (spbyteArray.Length > this.Length)
			{
				return -1;
			}
			if (spbyteArray.Length < this.Length)
			{
				return 1;
			}
			for (int i = this.Length - 1; i >= 0; i--)
			{
				if (this.m_bytes[i] < spbyteArray.m_bytes[i])
				{
					return -1;
				}
				if (this.m_bytes[i] > spbyteArray.m_bytes[i])
				{
					return 1;
				}
			}
			return 0;
		}

		// Token: 0x0600D37E RID: 54142 RVA: 0x0053E6F8 File Offset: 0x0053C8F8
		IEnumerator IEnumerable.GetEnumerator()
		{
			for (int i = 0; i < this.Length; i++)
			{
				yield return this[i];
			}
			yield break;
		}

		// Token: 0x0600D37F RID: 54143 RVA: 0x0053E714 File Offset: 0x0053C914
		public virtual byte ReadByte(int offset)
		{
			if (offset < 0 || offset >= this.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.m_bytes[offset];
		}

		// Token: 0x0600D380 RID: 54144 RVA: 0x0053E734 File Offset: 0x0053C934
		public virtual void CopyTo(byte[] array, int lenToCopy)
		{
			if (lenToCopy < 0 || lenToCopy > this.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			for (int i = 0; i < lenToCopy; i++)
			{
				array[i] = this.m_bytes[i];
			}
		}

		// Token: 0x0600D381 RID: 54145 RVA: 0x0053E76B File Offset: 0x0053C96B
		public virtual void WriteToWriter(BinaryWriter writer)
		{
			writer.Write(this.m_bytes);
		}

		// Token: 0x0600D382 RID: 54146 RVA: 0x0053E779 File Offset: 0x0053C979
		public virtual void WriteToWriter(BinaryWriter writer, int index, int count)
		{
			writer.Write(this.m_bytes, index, count);
		}

		// Token: 0x04008631 RID: 34353
		protected byte[] m_bytes;

		// Token: 0x04008632 RID: 34354
		protected int m_len;

		// Token: 0x04008633 RID: 34355
		protected int m_hashCode;
	}
}
