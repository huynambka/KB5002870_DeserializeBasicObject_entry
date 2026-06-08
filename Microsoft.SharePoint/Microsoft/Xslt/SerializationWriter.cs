using System;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.Xslt
{
	// Token: 0x02002ED3 RID: 11987
	internal class SerializationWriter : BinaryWriter
	{
		// Token: 0x0601CFCD RID: 118733 RVA: 0x009EB524 File Offset: 0x009E9724
		public SerializationWriter(int signature)
			: base(new MemoryStream(32768))
		{
			this.Write(signature);
		}

		// Token: 0x0601CFCE RID: 118734 RVA: 0x009EB53D File Offset: 0x009E973D
		public void WriteInt32Encoded(int value)
		{
			base.Write7BitEncodedInt(value);
		}

		// Token: 0x0601CFCF RID: 118735 RVA: 0x009EB546 File Offset: 0x009E9746
		public void WriteGuid(Guid value)
		{
			if (value == Guid.Empty)
			{
				this.Write(false);
				return;
			}
			this.Write(true);
			this.Write(value.ToByteArray());
		}

		// Token: 0x0601CFD0 RID: 118736 RVA: 0x009EB574 File Offset: 0x009E9774
		public void WriteByteArray(byte[] array)
		{
			if (array == null)
			{
				base.Write7BitEncodedInt(0);
				return;
			}
			int num = array.Length;
			base.Write7BitEncodedInt(num + 1);
			if (num > 0)
			{
				base.Write(array);
			}
		}

		// Token: 0x0601CFD1 RID: 118737 RVA: 0x009EB5A4 File Offset: 0x009E97A4
		public void WriteStringArray(string[] array)
		{
			if (array == null)
			{
				base.Write7BitEncodedInt(0);
				return;
			}
			int num = array.Length;
			base.Write7BitEncodedInt(num + 1);
			foreach (string text in array)
			{
				this.Write(text);
			}
		}

		// Token: 0x0601CFD2 RID: 118738 RVA: 0x009EB5E4 File Offset: 0x009E97E4
		public void WriteTypeToken(int token)
		{
			base.Write7BitEncodedInt(Token.GetNumber(token));
		}

		// Token: 0x0601CFD3 RID: 118739 RVA: 0x009EB5F4 File Offset: 0x009E97F4
		public void WriteTypeTokenArray(int[] tokens)
		{
			if (tokens == null)
			{
				base.Write7BitEncodedInt(0);
				return;
			}
			int num = tokens.Length;
			base.Write7BitEncodedInt(num + 1);
			for (int i = 0; i < num; i++)
			{
				base.Write7BitEncodedInt(Token.GetNumber(tokens[i]));
			}
		}

		// Token: 0x0601CFD4 RID: 118740 RVA: 0x009EB634 File Offset: 0x009E9834
		public void WriteFixupArray(int[] fixup)
		{
			base.Write7BitEncodedInt(fixup.Length >> 1);
			int num = 0;
			for (int i = 0; i < fixup.Length; i += 2)
			{
				base.Write7BitEncodedInt(fixup[i] - num);
				num = fixup[i];
				base.Write7BitEncodedInt(Token.Encode(fixup[i + 1]));
			}
		}

		// Token: 0x0601CFD5 RID: 118741 RVA: 0x009EB67C File Offset: 0x009E987C
		public void WriteDeltaStatusArray(DeltaStatus[] array)
		{
			if (array == null)
			{
				base.Write7BitEncodedInt(0);
				return;
			}
			int num = array.Length;
			int i = 0;
			int num2 = num & -4;
			base.Write7BitEncodedInt(num + 1);
			while (i < num2)
			{
				int num3 = (int)(((int)array[i++] << 6) | ((int)array[i++] << 4) | ((int)array[i++] << 2) | array[i++]);
				this.Write((byte)num3);
			}
			while (i < num)
			{
				this.Write((byte)array[i++]);
			}
		}

		// Token: 0x0601CFD6 RID: 118742 RVA: 0x009EB6F0 File Offset: 0x009E98F0
		public void Flush(SerializationInfo info)
		{
			info.AddValue("B", ((MemoryStream)this.BaseStream).ToArray(), typeof(byte[]));
		}

		// Token: 0x040181F0 RID: 98800
		private const int InitialStreamCapacity = 32768;
	}
}
