using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ColorFormula : FormulaBase
{
	internal static double backgndColorLumOff = 0.3;

	public ColorFormula()
	{
	}

	public ColorFormula(int tintOrShadePercent)
	{
		BufferPosition firstTokenPosition = FormulaBuffer.FirstTokenPosition;
		checked
		{
			base.Buffer.BasicBuffer.EnsureByteCount(firstTokenPosition.ByteOffset + 1 + 4);
			if (tintOrShadePercent > 0)
			{
				base.Buffer.BasicBuffer.WriteByte(0, firstTokenPosition.ByteOffset++);
			}
			else
			{
				base.Buffer.BasicBuffer.WriteByte(1, firstTokenPosition.ByteOffset++);
			}
			base.Buffer.BasicBuffer.WriteInt32(tintOrShadePercent, firstTokenPosition.ByteOffset);
		}
	}

	public static void AppendMod(FormulaBuffer buffer, ColorMod mod, double val)
	{
		BufferPosition bufferPosition = (buffer.BasicBuffer.IsEmpty ? FormulaBuffer.FirstTokenPosition : new BufferPosition(buffer.BasicBuffer.ByteCount, buffer.BasicBuffer.RefCount));
		buffer.BasicBuffer.EnsureByteCount(checked(bufferPosition.ByteOffset + 1 + 8));
		buffer.BasicBuffer.WriteByte((byte)mod, checked(bufferPosition.ByteOffset++));
		buffer.BasicBuffer.WriteDouble(val, bufferPosition.ByteOffset);
	}

	public static Color Evaluate(FormulaBase formula, Color color)
	{
		if (formula != null)
		{
			BufferPosition firstTokenPosition = FormulaBuffer.FirstTokenPosition;
			int byteCount = formula.Buffer.ByteCount;
			while (firstTokenPosition.ByteOffset < byteCount)
			{
				ColorMod colorMod = (ColorMod)formula.Buffer.BasicBuffer.ReadByte(firstTokenPosition.ByteOffset);
				checked
				{
					firstTokenPosition.ByteOffset++;
					double num = formula.Buffer.BasicBuffer.ReadDouble(firstTokenPosition.ByteOffset);
					firstTokenPosition.ByteOffset += 8;
					switch (colorMod)
					{
					case ColorMod.Tint:
						color = ColorHelper.ArtTint(color, num);
						break;
					case ColorMod.Shade:
						color = ColorHelper.ArtShade(color, num);
						break;
					case ColorMod.LumMod:
						color = ColorHelper.LumMod(color, (float)num);
						break;
					case ColorMod.SatMod:
						color = ColorHelper.SatMod(color, (float)num);
						break;
					case ColorMod.LumOff:
						color = ColorHelper.LumOff(color, (float)num);
						break;
					case ColorMod.SatOff:
						color = ColorHelper.SatOff(color, (float)num);
						break;
					}
				}
			}
		}
		return color;
	}

	public override FormulaToken Evaluate(EntryContext context)
	{
		throw new InvalidOperationException();
	}

	public override void IteratePredecessors(Action<PropertyRef> action, EntryContext context)
	{
		throw new InvalidOperationException();
	}
}
