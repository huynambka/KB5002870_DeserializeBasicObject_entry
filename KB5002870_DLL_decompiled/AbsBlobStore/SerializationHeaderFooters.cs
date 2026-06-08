using System;
using AbsBlobStore.BitTwiddle;

namespace AbsBlobStore;

public static class SerializationHeaderFooters
{
	public enum HeaderFooterType
	{
		ElementHeader,
		ElementFooter,
		ItemGroupHeader
	}

	public class ElementHeaderBase
	{
		public static readonly BitAccessor64.Field FieldConstant = new BitAccessor64.Field(2, 0);
	}

	public class ElementHeader8 : ElementHeaderBase
	{
		public const int Constant = 1;

		public static readonly BitAccessor64.Field FieldId = new BitAccessor64.Field(6, 2);
	}

	public class ElementHeader16 : ElementHeaderBase
	{
		public const int Constant = 3;

		public static readonly BitAccessor64.Field FieldId = new BitAccessor64.Field(14, 2);
	}

	public class FooterAndItemGroupBase
	{
		public static readonly BitAccessor64.Field FieldConstant = new BitAccessor64.Field(3, 0);
	}

	public class ElementFooter : FooterAndItemGroupBase
	{
		public const int Constant = 0;

		public static readonly BitAccessor64.Field FieldReserved = new BitAccessor64.Field(5, 3);
	}

	public class GroupIdHeader16 : FooterAndItemGroupBase
	{
		public const int Constant = 4;

		public static readonly BitAccessor64.Field FieldId = new BitAccessor64.Field(2, 3);

		public static readonly BitAccessor64.Field FieldLength = new BitAccessor64.Field(11, 5);
	}

	public class GroupIdHeader32 : FooterAndItemGroupBase
	{
		public const int Constant = 2;

		public static readonly BitAccessor64.Field FieldId = new BitAccessor64.Field(8, 3);

		public static readonly BitAccessor64.Field FieldLength = new BitAccessor64.Field(21, 11);
	}

	public static int ReadElementId(AbsBinaryReader reader)
	{
		reader.StartReadBits();
		reader.ReadBits(8);
		ulong num = reader[ElementHeaderBase.FieldConstant];
		if ((long)num <= 3L && (long)num >= 1L)
		{
			switch (num - 1)
			{
			case 0uL:
				return checked((int)reader[ElementHeader8.FieldId]);
			case 2uL:
				reader.ReadBits(8);
				return checked((int)reader[ElementHeader16.FieldId]);
			}
		}
		throw new ErrorException(ErrorCodes.InvalidSerialization);
	}

	public static void WriteElementHeader(AbsBinaryWriter writer, int elementId)
	{
		if (elementId < 0)
		{
			throw new ArgumentOutOfRangeException("elementId", "-ve not supported");
		}
		checked
		{
			if (elementId <= (int)Utils.MaxValueForBitCount(ElementHeader8.FieldId.BitLength))
			{
				BitAccessor64 bitAccessor = new BitAccessor64
				{
					[ElementHeaderBase.FieldConstant] = 1uL,
					[ElementHeader8.FieldId] = (ulong)elementId
				};
				writer.Write((byte)bitAccessor.Value);
				return;
			}
			if (elementId <= (int)Utils.MaxValueForBitCount(ElementHeader16.FieldId.BitLength))
			{
				BitAccessor64 bitAccessor2 = new BitAccessor64
				{
					[ElementHeaderBase.FieldConstant] = 3uL,
					[ElementHeader16.FieldId] = (ulong)elementId
				};
				writer.Write((ushort)bitAccessor2.Value);
				return;
			}
			throw new ArgumentOutOfRangeException("elementId", "Serialization does not support id of this size");
		}
	}

	public static void Read(AbsBinaryReader reader, out HeaderFooterType headerFooterType, out int id, out ulong length)
	{
		reader.StartReadBits();
		reader.ReadBits(8);
		ulong num = reader[ElementHeaderBase.FieldConstant];
		if ((long)num <= 3L && (long)num >= 1L)
		{
			switch (num - 1)
			{
			case 0uL:
				headerFooterType = HeaderFooterType.ElementHeader;
				id = checked((int)reader[ElementHeader8.FieldId]);
				length = 0uL;
				return;
			case 2uL:
				reader.ReadBits(8);
				headerFooterType = HeaderFooterType.ElementHeader;
				id = checked((int)reader[ElementHeader16.FieldId]);
				length = 0uL;
				return;
			}
		}
		ulong num2 = reader[FooterAndItemGroupBase.FieldConstant];
		if ((long)num2 <= 4L && (long)num2 >= 0L)
		{
			checked
			{
				switch (num2)
				{
				case 0uL:
					headerFooterType = HeaderFooterType.ElementFooter;
					id = -1;
					length = 0uL;
					return;
				case 4uL:
					reader.ReadBits(8);
					headerFooterType = HeaderFooterType.ItemGroupHeader;
					id = (int)reader[GroupIdHeader16.FieldId];
					length = reader[GroupIdHeader16.FieldLength];
					return;
				case 2uL:
					reader.ReadBits(24);
					headerFooterType = HeaderFooterType.ItemGroupHeader;
					id = (int)reader[GroupIdHeader32.FieldId];
					length = reader[GroupIdHeader32.FieldLength];
					if (length == Utils.MaxValueForBitCount(GroupIdHeader32.FieldLength.BitLength))
					{
						length = reader.ReadUInt64();
					}
					return;
				}
			}
		}
		throw new ErrorException(ErrorCodes.InvalidSerialization);
	}

	public static void WriteElementFooter(AbsBinaryWriter writer)
	{
		BitAccessor64 bitAccessor = new BitAccessor64
		{
			[FooterAndItemGroupBase.FieldConstant] = 0uL,
			[ElementFooter.FieldReserved] = 0uL
		};
		writer.Write(checked((byte)bitAccessor.Value));
	}

	public static void WriteItemGroupId(AbsBinaryWriter writer, int itemGroupId, ulong itemGroupLength)
	{
		if (itemGroupId < 0)
		{
			throw new ArgumentOutOfRangeException("itemGroupId");
		}
		checked
		{
			if (itemGroupId <= (int)Utils.MaxValueForBitCount(GroupIdHeader16.FieldId.BitLength) && itemGroupLength < Utils.MaxValueForBitCount(GroupIdHeader16.FieldLength.BitLength))
			{
				BitAccessor64 bitAccessor = new BitAccessor64
				{
					[FooterAndItemGroupBase.FieldConstant] = 4uL,
					[GroupIdHeader16.FieldId] = (ulong)itemGroupId,
					[GroupIdHeader16.FieldLength] = itemGroupLength
				};
				writer.Write((ushort)bitAccessor.Value);
				return;
			}
			if (itemGroupId > (int)Utils.MaxValueForBitCount(GroupIdHeader32.FieldId.BitLength))
			{
				throw new ArgumentOutOfRangeException("itemGroupId", "Serialization does not support id of this size");
			}
			BitAccessor64 bitAccessor2 = new BitAccessor64
			{
				[FooterAndItemGroupBase.FieldConstant] = 2uL,
				[GroupIdHeader32.FieldId] = (ulong)itemGroupId
			};
			if (itemGroupLength < Utils.MaxValueForBitCount(GroupIdHeader32.FieldLength.BitLength))
			{
				bitAccessor2[GroupIdHeader32.FieldLength] = itemGroupLength;
				writer.Write((uint)bitAccessor2.Value);
			}
			else
			{
				bitAccessor2[GroupIdHeader32.FieldLength] = Utils.MaxValueForBitCount(GroupIdHeader32.FieldLength.BitLength);
				writer.Write((uint)bitAccessor2.Value);
				writer.Write(itemGroupLength);
			}
		}
	}
}
