using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026F9 RID: 9977
	internal class SPChunkedArrayList<T> : IEnumerable<T>, IEnumerable where T : new()
	{
		// Token: 0x06018057 RID: 98391 RVA: 0x00916BB7 File Offset: 0x00914DB7
		public SPChunkedArrayList(int size)
		{
			this.m_buf = new SPChunkedArray<T>(size);
			this.m_ichunk = 0;
			this.m_curchunk = this.m_buf.GetChunk(this.m_ichunk);
		}

		// Token: 0x170073FF RID: 29695
		// (get) Token: 0x06018058 RID: 98392 RVA: 0x00916BE9 File Offset: 0x00914DE9
		// (set) Token: 0x06018059 RID: 98393 RVA: 0x00916BF1 File Offset: 0x00914DF1
		public int Length
		{
			get
			{
				return this.m_length;
			}
			protected set
			{
				this.m_length = value;
			}
		}

		// Token: 0x17007400 RID: 29696
		// (get) Token: 0x0601805A RID: 98394 RVA: 0x00916BFA File Offset: 0x00914DFA
		public int Capacity
		{
			get
			{
				return this.m_buf.Length;
			}
		}

		// Token: 0x17007401 RID: 29697
		// (get) Token: 0x0601805B RID: 98395 RVA: 0x00916C07 File Offset: 0x00914E07
		public int NumberOfChunks
		{
			get
			{
				if (this.m_length != 0)
				{
					return (this.m_length - 1) / SPChunkedArray<T>.ChunkSize + 1;
				}
				return 0;
			}
		}

		// Token: 0x17007402 RID: 29698
		// (get) Token: 0x0601805C RID: 98396 RVA: 0x00916C23 File Offset: 0x00914E23
		public int LastChunkLength
		{
			get
			{
				if (this.m_length != 0)
				{
					return this.m_length - (this.NumberOfChunks - 1) * SPChunkedArray<T>.ChunkSize;
				}
				return 0;
			}
		}

		// Token: 0x17007403 RID: 29699
		// (get) Token: 0x0601805D RID: 98397 RVA: 0x00916C44 File Offset: 0x00914E44
		public static int ChunkSize
		{
			get
			{
				return SPChunkedArray<T>.ChunkSize;
			}
		}

		// Token: 0x17007404 RID: 29700
		// (get) Token: 0x0601805E RID: 98398 RVA: 0x00916D48 File Offset: 0x00914F48
		public IEnumerable<SPArrayChunk<T>> Chunks
		{
			get
			{
				for (int i = 0; i < this.NumberOfChunks; i++)
				{
					yield return this.GetChunk(i);
				}
				yield break;
			}
		}

		// Token: 0x17007405 RID: 29701
		public T this[int index]
		{
			get
			{
				if (index < this.m_length)
				{
					return this.m_buf[index];
				}
				throw new ArgumentOutOfRangeException("index");
			}
			set
			{
				if (index < this.m_length)
				{
					this.m_buf[index] = value;
					return;
				}
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x06018061 RID: 98401 RVA: 0x00916DAC File Offset: 0x00914FAC
		public SPArrayChunk<T> GetChunk(int index)
		{
			if (index < this.NumberOfChunks - 1)
			{
				return this.m_buf.GetChunk(index);
			}
			if (index == this.NumberOfChunks - 1)
			{
				return new SPArrayChunk<T>(this.m_buf.GetChunk(index).ArrayChunk, this.LastChunkLength);
			}
			return null;
		}

		// Token: 0x06018062 RID: 98402 RVA: 0x00916ED4 File Offset: 0x009150D4
		private IEnumerator<T> Enumerator()
		{
			int cLength = this.Length;
			for (int i = 0; i < cLength; i++)
			{
				if (cLength != this.Length)
				{
					throw new InvalidOperationException("The collection was modified during enumeration");
				}
				yield return this[i];
			}
			yield break;
		}

		// Token: 0x06018063 RID: 98403 RVA: 0x00916EF0 File Offset: 0x009150F0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Enumerator();
		}

		// Token: 0x06018064 RID: 98404 RVA: 0x00916EF8 File Offset: 0x009150F8
		public IEnumerator<T> GetEnumerator()
		{
			return this.Enumerator();
		}

		// Token: 0x17007406 RID: 29702
		// (get) Token: 0x06018065 RID: 98405 RVA: 0x00916F00 File Offset: 0x00915100
		protected SPArrayChunk<T> CurrentChunk
		{
			get
			{
				return this.m_curchunk;
			}
		}

		// Token: 0x06018066 RID: 98406 RVA: 0x00916F08 File Offset: 0x00915108
		protected void EnsureSize(int size)
		{
			if (this.m_buf.Length < size)
			{
				int num = ((size - 1) / SPChunkedArray<T>.ChunkSize + 1) * SPChunkedArray<T>.ChunkSize;
				this.m_buf.Resize(num);
				this.m_curchunk = this.m_buf.GetChunk(this.m_ichunk);
			}
		}

		// Token: 0x06018067 RID: 98407 RVA: 0x00916F58 File Offset: 0x00915158
		protected void MoveNext()
		{
			this.m_ichunk++;
			this.m_curchunk = this.m_buf.GetChunk(this.m_ichunk);
		}

		// Token: 0x06018068 RID: 98408 RVA: 0x00916F80 File Offset: 0x00915180
		protected int GetIndexAndUpdateCurrentChunk(int position)
		{
			int chunkIndex = SPChunkingUtililty.GetChunkIndex(position, SPChunkedArray<T>.ChunkSizeBitShift);
			if (this.m_ichunk != chunkIndex)
			{
				this.m_ichunk = chunkIndex;
				this.m_curchunk = this.m_buf.GetChunk(this.m_ichunk);
			}
			return SPChunkingUtililty.GetOffsetInChunk(position, SPChunkedArray<T>.ChunkSize);
		}

		// Token: 0x06018069 RID: 98409 RVA: 0x00916FCB File Offset: 0x009151CB
		public int Append(T[] buffer)
		{
			return this.Append(buffer, 0, buffer.Length);
		}

		// Token: 0x0601806A RID: 98410 RVA: 0x00916FD8 File Offset: 0x009151D8
		public int Append(T[] buffer, int index, int count)
		{
			return this.Write(buffer, index, this.m_length, count);
		}

		// Token: 0x0601806B RID: 98411 RVA: 0x00916FE9 File Offset: 0x009151E9
		public void Append(T value)
		{
			this.Write(value, this.Length);
		}

		// Token: 0x0601806C RID: 98412 RVA: 0x00916FF8 File Offset: 0x009151F8
		public void Write(T value, int position)
		{
			this.EnsureSize(position + 1);
			int indexAndUpdateCurrentChunk = this.GetIndexAndUpdateCurrentChunk(position);
			this.m_curchunk.ArrayChunk[indexAndUpdateCurrentChunk] = value;
			if (this.m_length < position + 1)
			{
				this.m_length = position + 1;
			}
		}

		// Token: 0x0601806D RID: 98413 RVA: 0x0091703C File Offset: 0x0091523C
		public int Write(T[] buffer, int index, int position, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException();
			}
			if (index < 0 || count < 0 || index + count > buffer.Length)
			{
				throw new ArgumentException();
			}
			this.EnsureSize(position + count);
			int indexAndUpdateCurrentChunk = this.GetIndexAndUpdateCurrentChunk(position);
			int num = this.WriteCore(buffer, index, count, ref this.m_curchunk, ref this.m_ichunk, indexAndUpdateCurrentChunk);
			if (this.m_length < position + num)
			{
				this.m_length = position + num;
			}
			return num;
		}

		// Token: 0x0601806E RID: 98414 RVA: 0x009170AC File Offset: 0x009152AC
		internal int WritePrivateChunk(T[] buffer, int index, int position, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException();
			}
			if (index < 0 || count < 0 || index + count > buffer.Length)
			{
				throw new ArgumentException();
			}
			if (this.m_length < position + count)
			{
				throw new ArgumentException();
			}
			int chunkIndex = SPChunkingUtililty.GetChunkIndex(position, SPChunkedArray<T>.ChunkSizeBitShift);
			SPArrayChunk<T> chunk = this.m_buf.GetChunk(chunkIndex);
			int offsetInChunk = SPChunkingUtililty.GetOffsetInChunk(position, SPChunkedArray<T>.ChunkSize);
			return this.WriteCore(buffer, index, count, ref chunk, ref chunkIndex, offsetInChunk);
		}

		// Token: 0x0601806F RID: 98415 RVA: 0x00917120 File Offset: 0x00915320
		private int WriteCore(T[] buffer, int index, int count, ref SPArrayChunk<T> curchunk, ref int ichunk, int iichunk)
		{
			int i;
			int num;
			for (i = 0; i < count; i += num)
			{
				num = Math.Min(curchunk.ArrayChunk.Length - iichunk, count - i);
				if (num < 0)
				{
					throw new ArgumentException();
				}
				Array.Copy(buffer, i + index, curchunk.ArrayChunk, iichunk, num);
				iichunk += num;
				if (iichunk >= SPChunkedArray<T>.ChunkSize)
				{
					iichunk -= SPChunkedArray<T>.ChunkSize;
					ichunk++;
					curchunk = this.m_buf.GetChunk(ichunk);
				}
			}
			return i;
		}

		// Token: 0x06018070 RID: 98416 RVA: 0x009171A0 File Offset: 0x009153A0
		public void FastCopyChunks(SPChunkedArray<T> srcChunkedArr)
		{
			if (srcChunkedArr == null)
			{
				throw new ArgumentNullException("srcChunkedArr");
			}
			if (this.m_buf.Length < srcChunkedArr.Length)
			{
				this.m_buf = srcChunkedArr;
			}
			else
			{
				SPChunkedArray<T>.FastCopyChunks(srcChunkedArr, this.m_buf);
			}
			if (this.m_length < srcChunkedArr.Length)
			{
				this.m_length = srcChunkedArr.Length;
			}
			this.m_curchunk = this.m_buf.GetChunk(this.m_ichunk);
			this.GetIndexAndUpdateCurrentChunk(srcChunkedArr.Length);
		}

		// Token: 0x06018071 RID: 98417 RVA: 0x00917224 File Offset: 0x00915424
		public int Read(T[] buffer, int index, int position, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException();
			}
			if (index < 0 || count < 0 || index + count > buffer.Length)
			{
				throw new ArgumentException();
			}
			if (position < 0)
			{
				throw new ArgumentException();
			}
			if (position >= this.m_length)
			{
				return 0;
			}
			count = Math.Min(count, this.m_length - position);
			int num = this.GetIndexAndUpdateCurrentChunk(position);
			int i;
			int num2;
			for (i = 0; i < count; i += num2)
			{
				num2 = Math.Min(this.m_curchunk.ArrayChunk.Length - num, count - i);
				Array.Copy(this.m_curchunk.ArrayChunk, num, buffer, i + index, num2);
				num += num2;
				if (num >= SPChunkedArray<T>.ChunkSize)
				{
					num -= SPChunkedArray<T>.ChunkSize;
					this.m_ichunk++;
					this.m_curchunk = this.m_buf.GetChunk(this.m_ichunk);
				}
			}
			return i;
		}

		// Token: 0x06018072 RID: 98418 RVA: 0x009172F8 File Offset: 0x009154F8
		public bool Read(int position, ref T value)
		{
			if (position >= this.m_length)
			{
				return false;
			}
			int indexAndUpdateCurrentChunk = this.GetIndexAndUpdateCurrentChunk(position);
			value = this.m_curchunk.ArrayChunk[indexAndUpdateCurrentChunk];
			return true;
		}

		// Token: 0x06018073 RID: 98419 RVA: 0x00917330 File Offset: 0x00915530
		public void SetLength(int length)
		{
			if (length < 0)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			if (length > this.m_length)
			{
				this.EnsureSize(length);
			}
			else if (length < this.m_length)
			{
				this.Shrink(length);
			}
			this.m_length = length;
		}

		// Token: 0x06018074 RID: 98420 RVA: 0x0091736A File Offset: 0x0091556A
		private void Shrink(int length)
		{
			this.m_buf.Resize(length);
			this.m_curchunk = this.m_buf.GetChunk(this.m_ichunk);
		}

		// Token: 0x0400F4E5 RID: 62693
		private SPChunkedArray<T> m_buf;

		// Token: 0x0400F4E6 RID: 62694
		private int m_ichunk;

		// Token: 0x0400F4E7 RID: 62695
		private SPArrayChunk<T> m_curchunk;

		// Token: 0x0400F4E8 RID: 62696
		private int m_length;
	}
}
