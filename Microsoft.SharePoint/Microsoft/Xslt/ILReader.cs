using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace Microsoft.Xslt
{
	// Token: 0x02002E2D RID: 11821
	internal class ILReader : IEnumerable<ILInstruction>, IEnumerable
	{
		// Token: 0x0601C95E RID: 117086 RVA: 0x009C1814 File Offset: 0x009BFA14
		static ILReader()
		{
			if (!BitConverter.IsLittleEndian)
			{
				throw new NotSupportedException("Cannot use BitConverter for reading IL on big-endian machines.");
			}
			ILReader.OneByteOpCodes = new OpCode[256];
			ILReader.TwoByteOpCodes = new OpCode[256];
			foreach (FieldInfo fieldInfo in typeof(OpCodes).GetFields(BindingFlags.Static | BindingFlags.Public))
			{
				OpCode opCode = (OpCode)fieldInfo.GetValue(null);
				ushort num = (ushort)opCode.Value;
				if (num < 256)
				{
					ILReader.OneByteOpCodes[(int)num] = opCode;
				}
				else if ((num & 65280) == 65024)
				{
					ILReader.TwoByteOpCodes[(int)(num & 255)] = opCode;
				}
			}
		}

		// Token: 0x0601C95F RID: 117087 RVA: 0x009C18F0 File Offset: 0x009BFAF0
		public ILReader(MethodBase method)
		{
			if (method == null)
			{
				throw new ArgumentNullException();
			}
			Type type = method.GetType();
			if (type != ILReader.RuntimeMethodInfoType && type != ILReader.RuntimeConstructorInfoType)
			{
				throw new ArgumentException("Argument must be RuntimeMethodInfo or RuntimeConstructorInfo.");
			}
			MethodBody methodBody = method.GetMethodBody();
			if (methodBody == null)
			{
				throw new ArgumentException("Method does not have a body.");
			}
			this.resolver = new TokenResolver(method);
			this.ilCode = methodBody.GetILAsByteArray();
		}

		// Token: 0x0601C960 RID: 117088 RVA: 0x009C196B File Offset: 0x009BFB6B
		public ILReader(byte[] ilCode, ITokenResolver tokenResolver)
		{
			if (ilCode == null)
			{
				throw new ArgumentNullException("ilCode");
			}
			this.resolver = tokenResolver;
			this.ilCode = ilCode;
		}

		// Token: 0x0601C961 RID: 117089 RVA: 0x009C1A30 File Offset: 0x009BFC30
		public IEnumerator<ILInstruction> GetEnumerator()
		{
			while (this.position < this.ilCode.Length)
			{
				yield return this.Next();
			}
			this.position = 0;
			yield break;
		}

		// Token: 0x0601C962 RID: 117090 RVA: 0x009C1A4C File Offset: 0x009BFC4C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0601C963 RID: 117091 RVA: 0x009C1A54 File Offset: 0x009BFC54
		private ILInstruction Next()
		{
			int num = this.position;
			byte b = this.ReadByte();
			OpCode opCode = ((b != 254) ? ILReader.OneByteOpCodes[(int)b] : ILReader.TwoByteOpCodes[(int)this.ReadByte()]);
			switch (opCode.OperandType)
			{
			case OperandType.InlineBrTarget:
				return new InlineBrTargetInstruction(num, opCode, this.ReadInt32());
			case OperandType.InlineField:
				return new InlineFieldInstruction(num, opCode, this.ReadInt32(), this.resolver);
			case OperandType.InlineI:
				return new InlineIInstruction(num, opCode, this.ReadInt32());
			case OperandType.InlineI8:
				return new InlineI8Instruction(num, opCode, this.ReadInt64());
			case OperandType.InlineMethod:
				return new InlineMethodInstruction(num, opCode, this.ReadInt32(), this.resolver);
			case OperandType.InlineNone:
				return new InlineNoneInstruction(num, opCode);
			case OperandType.InlineR:
				return new InlineRInstruction(num, opCode, this.ReadDouble());
			case OperandType.InlineSig:
				return new InlineSigInstruction(num, opCode, this.ReadInt32(), this.resolver);
			case OperandType.InlineString:
				return new InlineStringInstruction(num, opCode, this.ReadInt32(), this.resolver);
			case OperandType.InlineSwitch:
			{
				uint num2 = (uint)this.ReadInt32();
				int[] array = new int[num2];
				for (uint num3 = 0U; num3 < num2; num3 += 1U)
				{
					array[(int)((UIntPtr)num3)] = this.ReadInt32();
				}
				return new InlineSwitchInstruction(num, opCode, array);
			}
			case OperandType.InlineTok:
				return new InlineTokInstruction(num, opCode, this.ReadInt32(), this.resolver);
			case OperandType.InlineType:
				return new InlineTypeInstruction(num, opCode, this.ReadInt32(), this.resolver);
			case OperandType.InlineVar:
				return new InlineVarInstruction(num, opCode, this.ReadUInt16());
			case OperandType.ShortInlineBrTarget:
				return new ShortInlineBrTargetInstruction(num, opCode, (sbyte)this.ReadByte());
			case OperandType.ShortInlineI:
				return new ShortInlineIInstruction(num, opCode, (sbyte)this.ReadByte());
			case OperandType.ShortInlineR:
				return new ShortInlineRInstruction(num, opCode, this.ReadSingle());
			case OperandType.ShortInlineVar:
				return new ShortInlineVarInstruction(num, opCode, this.ReadByte());
			}
			throw new BadImageFormatException("Unexpected OperandType.");
		}

		// Token: 0x0601C964 RID: 117092 RVA: 0x009C1C40 File Offset: 0x009BFE40
		private byte ReadByte()
		{
			return this.ilCode[this.position++];
		}

		// Token: 0x0601C965 RID: 117093 RVA: 0x009C1C68 File Offset: 0x009BFE68
		private ushort ReadUInt16()
		{
			int num = this.position;
			this.position += 2;
			return BitConverter.ToUInt16(this.ilCode, num);
		}

		// Token: 0x0601C966 RID: 117094 RVA: 0x009C1C98 File Offset: 0x009BFE98
		private int ReadInt32()
		{
			int num = this.position;
			this.position += 4;
			return BitConverter.ToInt32(this.ilCode, num);
		}

		// Token: 0x0601C967 RID: 117095 RVA: 0x009C1CC8 File Offset: 0x009BFEC8
		private long ReadInt64()
		{
			int num = this.position;
			this.position += 8;
			return BitConverter.ToInt64(this.ilCode, num);
		}

		// Token: 0x0601C968 RID: 117096 RVA: 0x009C1CF8 File Offset: 0x009BFEF8
		private float ReadSingle()
		{
			int num = this.position;
			this.position += 4;
			return BitConverter.ToSingle(this.ilCode, num);
		}

		// Token: 0x0601C969 RID: 117097 RVA: 0x009C1D28 File Offset: 0x009BFF28
		private double ReadDouble()
		{
			int num = this.position;
			this.position += 8;
			return BitConverter.ToDouble(this.ilCode, num);
		}

		// Token: 0x04017D10 RID: 97552
		private static Type RuntimeMethodInfoType = Type.GetType("System.Reflection.RuntimeMethodInfo");

		// Token: 0x04017D11 RID: 97553
		private static Type RuntimeConstructorInfoType = Type.GetType("System.Reflection.RuntimeConstructorInfo");

		// Token: 0x04017D12 RID: 97554
		private static OpCode[] OneByteOpCodes;

		// Token: 0x04017D13 RID: 97555
		private static OpCode[] TwoByteOpCodes;

		// Token: 0x04017D14 RID: 97556
		private ITokenResolver resolver;

		// Token: 0x04017D15 RID: 97557
		private byte[] ilCode;

		// Token: 0x04017D16 RID: 97558
		private int position;
	}
}
