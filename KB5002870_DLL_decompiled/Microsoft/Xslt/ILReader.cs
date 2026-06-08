using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace Microsoft.Xslt;

internal class ILReader : IEnumerable<ILInstruction>, IEnumerable
{
	private static Type RuntimeMethodInfoType;

	private static Type RuntimeConstructorInfoType;

	private static OpCode[] OneByteOpCodes;

	private static OpCode[] TwoByteOpCodes;

	private ITokenResolver resolver;

	private byte[] ilCode;

	private int position;

	static ILReader()
	{
		RuntimeMethodInfoType = Type.GetType("System.Reflection.RuntimeMethodInfo");
		RuntimeConstructorInfoType = Type.GetType("System.Reflection.RuntimeConstructorInfo");
		if (!BitConverter.IsLittleEndian)
		{
			throw new NotSupportedException("Cannot use BitConverter for reading IL on big-endian machines.");
		}
		OneByteOpCodes = new OpCode[256];
		TwoByteOpCodes = new OpCode[256];
		FieldInfo[] fields = typeof(OpCodes).GetFields(BindingFlags.Static | BindingFlags.Public);
		foreach (FieldInfo fieldInfo in fields)
		{
			OpCode opCode = (OpCode)fieldInfo.GetValue(null);
			ushort num = (ushort)opCode.Value;
			if (num < 256)
			{
				OneByteOpCodes[num] = opCode;
			}
			else if ((num & 0xFF00) == 65024)
			{
				TwoByteOpCodes[num & 0xFF] = opCode;
			}
		}
	}

	public ILReader(MethodBase method)
	{
		if (method == null)
		{
			throw new ArgumentNullException();
		}
		Type type = method.GetType();
		if (type != RuntimeMethodInfoType && type != RuntimeConstructorInfoType)
		{
			throw new ArgumentException("Argument must be RuntimeMethodInfo or RuntimeConstructorInfo.");
		}
		MethodBody methodBody = method.GetMethodBody();
		if (methodBody == null)
		{
			throw new ArgumentException("Method does not have a body.");
		}
		resolver = new TokenResolver(method);
		ilCode = methodBody.GetILAsByteArray();
	}

	public ILReader(byte[] ilCode, ITokenResolver tokenResolver)
	{
		if (ilCode == null)
		{
			throw new ArgumentNullException("ilCode");
		}
		resolver = tokenResolver;
		this.ilCode = ilCode;
	}

	public IEnumerator<ILInstruction> GetEnumerator()
	{
		while (position < ilCode.Length)
		{
			yield return Next();
		}
		position = 0;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private ILInstruction Next()
	{
		int offset = position;
		byte b = ReadByte();
		OpCode opCode = ((b != 254) ? OneByteOpCodes[b] : TwoByteOpCodes[ReadByte()]);
		switch (opCode.OperandType)
		{
		case OperandType.InlineBrTarget:
			return new InlineBrTargetInstruction(offset, opCode, ReadInt32());
		case OperandType.InlineField:
			return new InlineFieldInstruction(offset, opCode, ReadInt32(), resolver);
		case OperandType.InlineI:
			return new InlineIInstruction(offset, opCode, ReadInt32());
		case OperandType.InlineI8:
			return new InlineI8Instruction(offset, opCode, ReadInt64());
		case OperandType.InlineMethod:
			return new InlineMethodInstruction(offset, opCode, ReadInt32(), resolver);
		case OperandType.InlineNone:
			return new InlineNoneInstruction(offset, opCode);
		case OperandType.InlineR:
			return new InlineRInstruction(offset, opCode, ReadDouble());
		case OperandType.InlineSig:
			return new InlineSigInstruction(offset, opCode, ReadInt32(), resolver);
		case OperandType.InlineString:
			return new InlineStringInstruction(offset, opCode, ReadInt32(), resolver);
		case OperandType.InlineSwitch:
		{
			uint num = (uint)ReadInt32();
			int[] array = new int[num];
			for (uint num2 = 0u; num2 < num; num2++)
			{
				array[num2] = ReadInt32();
			}
			return new InlineSwitchInstruction(offset, opCode, array);
		}
		case OperandType.InlineTok:
			return new InlineTokInstruction(offset, opCode, ReadInt32(), resolver);
		case OperandType.InlineType:
			return new InlineTypeInstruction(offset, opCode, ReadInt32(), resolver);
		case OperandType.InlineVar:
			return new InlineVarInstruction(offset, opCode, ReadUInt16());
		case OperandType.ShortInlineBrTarget:
			return new ShortInlineBrTargetInstruction(offset, opCode, (sbyte)ReadByte());
		case OperandType.ShortInlineI:
			return new ShortInlineIInstruction(offset, opCode, (sbyte)ReadByte());
		case OperandType.ShortInlineR:
			return new ShortInlineRInstruction(offset, opCode, ReadSingle());
		case OperandType.ShortInlineVar:
			return new ShortInlineVarInstruction(offset, opCode, ReadByte());
		default:
			throw new BadImageFormatException("Unexpected OperandType.");
		}
	}

	private byte ReadByte()
	{
		return ilCode[position++];
	}

	private ushort ReadUInt16()
	{
		int startIndex = position;
		position += 2;
		return BitConverter.ToUInt16(ilCode, startIndex);
	}

	private int ReadInt32()
	{
		int startIndex = position;
		position += 4;
		return BitConverter.ToInt32(ilCode, startIndex);
	}

	private long ReadInt64()
	{
		int startIndex = position;
		position += 8;
		return BitConverter.ToInt64(ilCode, startIndex);
	}

	private float ReadSingle()
	{
		int startIndex = position;
		position += 4;
		return BitConverter.ToSingle(ilCode, startIndex);
	}

	private double ReadDouble()
	{
		int startIndex = position;
		position += 8;
		return BitConverter.ToDouble(ilCode, startIndex);
	}
}
