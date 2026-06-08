using System;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.Xslt
{
	// Token: 0x02002ED4 RID: 11988
	internal class SerializationReader : BinaryReader
	{
		// Token: 0x0601CFD7 RID: 118743 RVA: 0x009EB717 File Offset: 0x009E9917
		public SerializationReader(SerializationInfo info, int signature)
			: base(new MemoryStream((byte[])info.GetValue("B", typeof(byte[]))))
		{
			if (this.ReadInt32() != signature)
			{
				throw new FormatException("Unrecognized format version.");
			}
		}

		// Token: 0x0601CFD8 RID: 118744 RVA: 0x009EB752 File Offset: 0x009E9952
		public int ReadInt32Encoded()
		{
			return base.Read7BitEncodedInt();
		}

		// Token: 0x0601CFD9 RID: 118745 RVA: 0x009EB75A File Offset: 0x009E995A
		public Guid ReadGuid()
		{
			if (!this.ReadBoolean())
			{
				return Guid.Empty;
			}
			return new Guid(this.ReadBytes(16));
		}

		// Token: 0x0601CFDA RID: 118746 RVA: 0x009EB778 File Offset: 0x009E9978
		public byte[] ReadByteArray()
		{
			int num = base.Read7BitEncodedInt();
			if (num > 1)
			{
				return this.ReadBytes(num - 1);
			}
			if (num != 1)
			{
				return null;
			}
			return new byte[0];
		}

		// Token: 0x0601CFDB RID: 118747 RVA: 0x009EB7A8 File Offset: 0x009E99A8
		public string[] ReadStringArray()
		{
			int num = base.Read7BitEncodedInt();
			if (num == 0)
			{
				return null;
			}
			string[] array = new string[--num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this.ReadString();
			}
			return array;
		}

		// Token: 0x0601CFDC RID: 118748 RVA: 0x009EB7E2 File Offset: 0x009E99E2
		public int ReadTypeToken()
		{
			return Token.CreateToken(TokenType.MemberRef, base.Read7BitEncodedInt());
		}

		// Token: 0x0601CFDD RID: 118749 RVA: 0x009EB7F0 File Offset: 0x009E99F0
		public int[] ReadTypeTokenArray()
		{
			int num = base.Read7BitEncodedInt();
			if (num == 0)
			{
				return null;
			}
			int[] array = new int[--num];
			for (int i = 0; i < num; i++)
			{
				array[i] = Token.CreateToken(TokenType.MemberRef, base.Read7BitEncodedInt());
			}
			return array;
		}

		// Token: 0x0601CFDE RID: 118750 RVA: 0x009EB830 File Offset: 0x009E9A30
		public int[] ReadFixupArray()
		{
			int[] array = new int[base.Read7BitEncodedInt() << 1];
			int num = 0;
			for (int i = 0; i < array.Length; i += 2)
			{
				num = (array[i] = num + base.Read7BitEncodedInt());
				array[i + 1] = Token.Decode(base.Read7BitEncodedInt());
			}
			return array;
		}

		// Token: 0x0601CFDF RID: 118751 RVA: 0x009EB87C File Offset: 0x009E9A7C
		public DeltaStatus[] ReadDeltaStatusArray()
		{
			int num = base.Read7BitEncodedInt();
			if (num == 0)
			{
				return null;
			}
			DeltaStatus[] array = new DeltaStatus[--num];
			int i = 0;
			int num2 = num & -4;
			while (i < num2)
			{
				int num3 = (int)this.ReadByte();
				array[i++] = (DeltaStatus)((num3 >> 6) & 3);
				array[i++] = (DeltaStatus)((num3 >> 4) & 3);
				array[i++] = (DeltaStatus)((num3 >> 2) & 3);
				array[i++] = (DeltaStatus)(num3 & 3);
			}
			while (i < num)
			{
				array[i++] = (DeltaStatus)this.ReadByte();
			}
			return array;
		}

		// Token: 0x0601CFE0 RID: 118752 RVA: 0x009EB8FB File Offset: 0x009E9AFB
		public bool EndOfStream()
		{
			return this.BaseStream.Position == this.BaseStream.Length;
		}
	}
}
