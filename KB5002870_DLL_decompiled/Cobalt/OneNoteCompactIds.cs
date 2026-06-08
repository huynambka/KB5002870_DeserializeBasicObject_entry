using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public class OneNoteCompactIds
{
	public static void ParseCompactIds(Atom objectData, ImmutableList<ObjectId> objectRefs, ImmutableList<CellId> cellRefs, out uint[] compactObjectRefs, out uint[] compactCellRefs, out uint[] compactContextRefs)
	{
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(objectData);
		uint num = cobaltBinaryReader.ReadUInt32();
		uint num2 = num & 0xFFFFFF;
		bool flag = (num & 0x80000000u) == 0;
		bool flag2 = (num & 0x40000000) != 0;
		if (num2 < objectRefs.Count)
		{
			throw new ErrorExceptionTag(23659854u, ErrorValue.OneNoteCompactGuidError, "ParseObject: Fewer compact object refs than cobalt object refs");
		}
		compactObjectRefs = new uint[objectRefs.Count];
		int num3 = 0;
		checked
		{
			for (int i = 0; i < num2; i++)
			{
				uint num4 = cobaltBinaryReader.ReadUInt32();
				if (num4 != 0)
				{
					if (num3 >= compactObjectRefs.Count())
					{
						throw new ErrorExceptionTag(23659855u, ErrorValue.OneNoteCompactGuidError, "ParseObject: More compact object refs than cobalt object refs");
					}
					compactObjectRefs[num3] = num4 >> 8;
					if ((num4 & 0xFF) != objectRefs[num3].Value.Integer)
					{
						throw new ErrorExceptionTag(23659856u, ErrorValue.OneNoteCompactGuidError, "ParseObject: Compact/Cobalt object ref integers don't match.");
					}
					num3++;
				}
			}
			if (num3 != objectRefs.Count)
			{
				throw new ErrorExceptionTag(23659857u, ErrorValue.OneNoteCompactGuidError, "ParseObject: Fewer compact object refs than cobalt object refs after ignoring zero'd refs.");
			}
			uint num5 = 0u;
			if (flag)
			{
				num = cobaltBinaryReader.ReadUInt32();
				num5 = num & 0xFFFFFF;
				flag2 = (num & 0x40000000) != 0;
			}
			if (!flag2 && num5 != 0 && num5 < cellRefs.Count)
			{
				throw new ErrorExceptionTag(23659858u, ErrorValue.OneNoteCompactGuidError, "ParseObject: Fewer compact cell refs than cobalt cell refs");
			}
			List<uint> list = new List<uint>();
			num3 = 0;
			for (int j = 0; j < num5; j++)
			{
				uint num6 = cobaltBinaryReader.ReadUInt32();
				if (num6 != 0)
				{
					if (num3 >= cellRefs.Count)
					{
						throw new ErrorExceptionTag(23659859u, ErrorValue.OneNoteCompactGuidError, "ParseObject: More compact cell refs than cobalt cell refs");
					}
					list.Add(num6 >> 8);
					if ((num6 & 0xFF) != cellRefs[num3].Value.Integer)
					{
						throw new ErrorExceptionTag(23659860u, ErrorValue.OneNoteCompactGuidError, "ParseObject: Compact/Cobalt cell ref integers don't match.");
					}
					num3++;
				}
			}
			compactCellRefs = list.ToArray();
			int num7 = num3;
			if (!flag2 && num5 != 0 && num7 != cellRefs.Count)
			{
				throw new ErrorExceptionTag(23659861u, ErrorValue.OneNoteCompactGuidError, "ParseObject: Fewer compact cell refs than cobalt cell refs after ignoring zero'd refs");
			}
			uint num8 = 0u;
			if (flag2)
			{
				num = cobaltBinaryReader.ReadUInt32();
				num8 = num & 0xFFFFFF;
			}
			if (num8 != 0 && num8 < cellRefs.Count - num7)
			{
				throw new ErrorExceptionTag(23659862u, ErrorValue.OneNoteCompactGuidError, "ParseObject: Fewer compact cell or context refs than cobalt cell/context refs");
			}
			compactContextRefs = new uint[(num8 != 0) ? (cellRefs.Count - num7) : 0];
			num3 = 0;
			for (int k = 0; k < num8; k++)
			{
				uint num9 = cobaltBinaryReader.ReadUInt32();
				if (num9 != 0)
				{
					if (num3 >= compactContextRefs.Count())
					{
						throw new ErrorExceptionTag(23659863u, ErrorValue.OneNoteCompactGuidError, "ParseObject: More compact context refs than cobalt context refs");
					}
					compactContextRefs[num3] = num9 >> 8;
					if ((num9 & 0xFF) != cellRefs[num3 + num7].Context.Integer)
					{
						throw new ErrorExceptionTag(23659864u, ErrorValue.OneNoteCompactGuidError, "ParseObject: Compact/Cobalt context ref integers don't match.");
					}
					num3++;
				}
			}
			if (num8 != 0 && num3 + num7 != cellRefs.Count)
			{
				throw new ErrorExceptionTag(23659865u, ErrorValue.OneNoteCompactGuidError, "ParseObject: Fewer compact context refs than cobalt context refs after ignoring zero'd refs");
			}
		}
	}

	public static Atom UpdateObject(Atom objectData, ImmutableList<ObjectId> objectRefs, ImmutableList<CellId> cellRefs, IDictionary<ArrayGuid, uint> newMapping)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		CobaltRandomAccessBinaryReader cobaltRandomAccessBinaryReader = new CobaltRandomAccessBinaryReader(objectData, 0L);
		CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder);
		uint num = cobaltRandomAccessBinaryReader.ReadUInt32();
		cobaltBinaryWriter.Write(num);
		uint num2 = num & 0xFFFFFF;
		bool flag = (num & 0x80000000u) == 0;
		bool flag2 = (num & 0x40000000) != 0;
		if (num2 < objectRefs.Count)
		{
			throw new ErrorExceptionTag(23659866u, ErrorValue.OneNoteCompactGuidError, "UpdateObject: Fewer compact object refs than cobalt object refs");
		}
		int num3 = 0;
		checked
		{
			for (int i = 0; i < num2; i++)
			{
				if (cobaltRandomAccessBinaryReader.ReadUInt32() == 0)
				{
					cobaltBinaryWriter.Write(0u);
					continue;
				}
				if (num3 >= objectRefs.Count)
				{
					throw new ErrorExceptionTag(23659867u, ErrorValue.OneNoteCompactGuidError, "UpdateObject: More compact object refs than cobalt object refs");
				}
				uint num4 = newMapping[objectRefs[num3].Value.Guid];
				cobaltBinaryWriter.Write((num4 << 8) | objectRefs[num3].Value.Integer);
				num3++;
			}
			if (num3 != objectRefs.Count)
			{
				throw new ErrorExceptionTag(23659868u, ErrorValue.OneNoteCompactGuidError, "UpdateObject: Fewer compact object refs than cobalt object refs after ignoring zero'd refs.");
			}
			int num5 = 0;
			if (flag)
			{
				num = cobaltRandomAccessBinaryReader.ReadUInt32();
				cobaltBinaryWriter.Write(num);
				uint num6 = num & 0xFFFFFF;
				flag2 = (num & 0x40000000) != 0;
				if (!flag2 && num6 != 0 && num6 < cellRefs.Count)
				{
					throw new ErrorExceptionTag(23659869u, ErrorValue.OneNoteCompactGuidError, "UpdateObject: Fewer compact cell refs than cobalt cell refs");
				}
				num3 = 0;
				for (int j = 0; j < num6; j++)
				{
					uint num7 = cobaltRandomAccessBinaryReader.ReadUInt32();
					if (num7 == 0)
					{
						cobaltBinaryWriter.Write(num7);
						continue;
					}
					if (num3 >= cellRefs.Count)
					{
						throw new ErrorExceptionTag(23659870u, ErrorValue.OneNoteCompactGuidError, "UpdateObject: More compact cell refs than cobalt cell refs");
					}
					uint num8 = newMapping[cellRefs[num3].Value.Guid];
					if ((num7 & 0xFF) != cellRefs[num3].Value.Integer)
					{
						throw new ErrorExceptionTag(23659871u, ErrorValue.OneNoteCompactGuidError, "UpdateObject: Compact cell ref mismatch");
					}
					cobaltBinaryWriter.Write((num8 << 8) | cellRefs[num3].Value.Integer);
					num3++;
				}
				num5 = num3;
				if (!flag2 && num6 != 0 && num5 != cellRefs.Count)
				{
					throw new ErrorExceptionTag(23659872u, ErrorValue.OneNoteCompactGuidError, "UpdateObject: Fewer compact cell refs than cobalt cell refs after ignoring zero'd refs");
				}
			}
			if (flag2)
			{
				num = cobaltRandomAccessBinaryReader.ReadUInt32();
				cobaltBinaryWriter.Write(num);
				uint num9 = num & 0xFFFFFF;
				if (num9 != 0 && num9 < cellRefs.Count - num5)
				{
					throw new ErrorExceptionTag(23659873u, ErrorValue.OneNoteCompactGuidError, "UpdateObject: Fewer compact cell/context refs than cobalt cell/context refs");
				}
				num3 = num5;
				for (int k = 0; k < num9; k++)
				{
					uint num10 = cobaltRandomAccessBinaryReader.ReadUInt32();
					if (num10 == 0)
					{
						cobaltBinaryWriter.Write(num10);
						continue;
					}
					if (num3 >= cellRefs.Count)
					{
						throw new ErrorExceptionTag(23659874u, ErrorValue.OneNoteCompactGuidError, "UpdateObject: More compact cell/context refs than cobalt cell/context refs");
					}
					uint num11 = newMapping[cellRefs[num3].Context.Guid];
					if ((num10 & 0xFF) != cellRefs[num3].Context.Integer)
					{
						throw new ErrorExceptionTag(23659875u, ErrorValue.OneNoteCompactGuidError, "UpdateObject: Compact context ref mismatch");
					}
					cobaltBinaryWriter.Write((num11 << 8) | cellRefs[num3].Context.Integer);
					num3++;
				}
				if (num9 != 0 && num3 != cellRefs.Count)
				{
					throw new ErrorExceptionTag(23659904u, ErrorValue.OneNoteCompactGuidError, "UpdateObject: Fewer compact cell/context refs than cobalt cell/context refs after ignoring zero'd refs");
				}
			}
			cobaltBinaryWriter.Flush();
			atomBuilder.AppendAtom(objectData.MakeAtom(Range.CreateFromMinMax((ulong)cobaltRandomAccessBinaryReader.LogicalPosition, (ulong)cobaltRandomAccessBinaryReader.Length)));
			if (cobaltBinaryWriter.Position != objectData.Length)
			{
				throw new ErrorExceptionTag(23659905u, ErrorValue.OneNoteCompactGuidError, "UpdateObject: Written data doesn't match original");
			}
			return atomBuilder.FinishBuild();
		}
	}
}
