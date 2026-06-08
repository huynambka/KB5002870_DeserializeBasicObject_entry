using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

internal class SPAssemblyMetaDataColumn
{
	private SPAssemblyMetaDataTable table;

	private SPAssemblyMetaDataColumnType type;

	private string name;

	private SPAssemblyMetaDataTableId[] targetTableIndices;

	private int index;

	private int byteSize = -1;

	private SPCodedIndexType codedIndexType;

	public int Index
	{
		get
		{
			return index;
		}
		set
		{
			index = value;
		}
	}

	public SPAssemblyMetaDataColumnType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public SPCodedIndexType CodedIndexType
	{
		get
		{
			return codedIndexType;
		}
		set
		{
			codedIndexType = value;
			if (codedIndexType == SPCodedIndexType.None)
			{
				throw new InvalidOperationException();
			}
			switch (codedIndexType)
			{
			case SPCodedIndexType.TypeDefOrRef:
				targetTableIndices = new SPAssemblyMetaDataTableId[3];
				targetTableIndices[0] = SPAssemblyMetaDataTableId.TypeDef;
				targetTableIndices[1] = SPAssemblyMetaDataTableId.TypeRef;
				targetTableIndices[2] = SPAssemblyMetaDataTableId.TypeSpec;
				break;
			case SPCodedIndexType.HasConstant:
				targetTableIndices = new SPAssemblyMetaDataTableId[3];
				targetTableIndices[0] = SPAssemblyMetaDataTableId.Field;
				targetTableIndices[1] = SPAssemblyMetaDataTableId.Param;
				targetTableIndices[2] = SPAssemblyMetaDataTableId.Property;
				break;
			case SPCodedIndexType.HasCustomAttribute:
				targetTableIndices = new SPAssemblyMetaDataTableId[19];
				targetTableIndices[0] = SPAssemblyMetaDataTableId.MethodDef;
				targetTableIndices[1] = SPAssemblyMetaDataTableId.Field;
				targetTableIndices[2] = SPAssemblyMetaDataTableId.TypeRef;
				targetTableIndices[3] = SPAssemblyMetaDataTableId.TypeDef;
				targetTableIndices[4] = SPAssemblyMetaDataTableId.Param;
				targetTableIndices[5] = SPAssemblyMetaDataTableId.InterfaceImpl;
				targetTableIndices[6] = SPAssemblyMetaDataTableId.MemberRef;
				targetTableIndices[7] = SPAssemblyMetaDataTableId.Module;
				targetTableIndices[8] = SPAssemblyMetaDataTableId.DeclSecurity;
				targetTableIndices[9] = SPAssemblyMetaDataTableId.Property;
				targetTableIndices[10] = SPAssemblyMetaDataTableId.Event;
				targetTableIndices[11] = SPAssemblyMetaDataTableId.StandAloneSig;
				targetTableIndices[12] = SPAssemblyMetaDataTableId.ModuleRef;
				targetTableIndices[13] = SPAssemblyMetaDataTableId.TypeSpec;
				targetTableIndices[14] = SPAssemblyMetaDataTableId.Assembly;
				targetTableIndices[15] = SPAssemblyMetaDataTableId.AssemblyRef;
				targetTableIndices[16] = SPAssemblyMetaDataTableId.File;
				targetTableIndices[17] = SPAssemblyMetaDataTableId.ExportedType;
				targetTableIndices[18] = SPAssemblyMetaDataTableId.ManifestResource;
				break;
			case SPCodedIndexType.HasFieldMarshall:
				targetTableIndices = new SPAssemblyMetaDataTableId[2];
				targetTableIndices[0] = SPAssemblyMetaDataTableId.Field;
				targetTableIndices[1] = SPAssemblyMetaDataTableId.Param;
				break;
			case SPCodedIndexType.HasDeclSecurity:
				targetTableIndices = new SPAssemblyMetaDataTableId[3];
				targetTableIndices[0] = SPAssemblyMetaDataTableId.TypeDef;
				targetTableIndices[1] = SPAssemblyMetaDataTableId.MethodDef;
				targetTableIndices[2] = SPAssemblyMetaDataTableId.Assembly;
				break;
			case SPCodedIndexType.MemberRefParent:
				targetTableIndices = new SPAssemblyMetaDataTableId[5];
				targetTableIndices[0] = SPAssemblyMetaDataTableId.TypeDef;
				targetTableIndices[1] = SPAssemblyMetaDataTableId.TypeRef;
				targetTableIndices[2] = SPAssemblyMetaDataTableId.ModuleRef;
				targetTableIndices[3] = SPAssemblyMetaDataTableId.MethodDef;
				targetTableIndices[4] = SPAssemblyMetaDataTableId.TypeSpec;
				break;
			case SPCodedIndexType.HasSemantics:
				targetTableIndices = new SPAssemblyMetaDataTableId[2];
				targetTableIndices[0] = SPAssemblyMetaDataTableId.Event;
				targetTableIndices[1] = SPAssemblyMetaDataTableId.Property;
				break;
			case SPCodedIndexType.MethodDefOrRef:
				targetTableIndices = new SPAssemblyMetaDataTableId[2];
				targetTableIndices[0] = SPAssemblyMetaDataTableId.MethodDef;
				targetTableIndices[1] = SPAssemblyMetaDataTableId.MemberRef;
				break;
			case SPCodedIndexType.MemberForwarded:
				targetTableIndices = new SPAssemblyMetaDataTableId[2];
				targetTableIndices[0] = SPAssemblyMetaDataTableId.Field;
				targetTableIndices[1] = SPAssemblyMetaDataTableId.MethodDef;
				break;
			case SPCodedIndexType.Implementation:
				targetTableIndices = new SPAssemblyMetaDataTableId[3];
				targetTableIndices[0] = SPAssemblyMetaDataTableId.File;
				targetTableIndices[1] = SPAssemblyMetaDataTableId.AssemblyRef;
				targetTableIndices[2] = SPAssemblyMetaDataTableId.ExportedType;
				break;
			case SPCodedIndexType.CustomAttributeType:
				targetTableIndices = new SPAssemblyMetaDataTableId[5];
				targetTableIndices[0] = SPAssemblyMetaDataTableId.Unused;
				targetTableIndices[1] = SPAssemblyMetaDataTableId.Unused;
				targetTableIndices[2] = SPAssemblyMetaDataTableId.MethodDef;
				targetTableIndices[3] = SPAssemblyMetaDataTableId.MemberRef;
				targetTableIndices[4] = SPAssemblyMetaDataTableId.Unused;
				break;
			case SPCodedIndexType.ResolutionScope:
				targetTableIndices = new SPAssemblyMetaDataTableId[4];
				targetTableIndices[0] = SPAssemblyMetaDataTableId.Module;
				targetTableIndices[1] = SPAssemblyMetaDataTableId.ModuleRef;
				targetTableIndices[2] = SPAssemblyMetaDataTableId.AssemblyRef;
				targetTableIndices[3] = SPAssemblyMetaDataTableId.TypeRef;
				break;
			case SPCodedIndexType.TypeOrMethodDef:
				targetTableIndices = new SPAssemblyMetaDataTableId[2];
				targetTableIndices[0] = SPAssemblyMetaDataTableId.TypeDef;
				targetTableIndices[1] = SPAssemblyMetaDataTableId.MethodDef;
				break;
			}
		}
	}

	public int ByteSize
	{
		get
		{
			if (byteSize < 1)
			{
				switch (Type)
				{
				case SPAssemblyMetaDataColumnType.TwoByteReservedShouldBe0:
					byteSize = 2;
					break;
				case SPAssemblyMetaDataColumnType.FourByteFlags:
					byteSize = 4;
					break;
				case SPAssemblyMetaDataColumnType.TwoByteFlags:
					byteSize = 2;
					break;
				case SPAssemblyMetaDataColumnType.Int64:
					byteSize = 4;
					break;
				case SPAssemblyMetaDataColumnType.OneByteConstantOneBytePadding:
					byteSize = 2;
					break;
				case SPAssemblyMetaDataColumnType.Int32:
					byteSize = 2;
					break;
				case SPAssemblyMetaDataColumnType.FourByteConstant:
					byteSize = 4;
					break;
				case SPAssemblyMetaDataColumnType.TwoByteConstant:
					byteSize = 2;
					break;
				case SPAssemblyMetaDataColumnType.BlobHeapIndex:
					if (table.Parser.UseFourByteBlobHeapIndex)
					{
						byteSize = 4;
					}
					else
					{
						byteSize = 2;
					}
					break;
				case SPAssemblyMetaDataColumnType.BlobHeapIndexReservedShouldBe0:
					if (table.Parser.UseFourByteBlobHeapIndex)
					{
						byteSize = 4;
					}
					else
					{
						byteSize = 2;
					}
					break;
				case SPAssemblyMetaDataColumnType.StringHeapIndex:
					if (table.Parser.UseFourByteStringHeapIndex)
					{
						byteSize = 4;
					}
					else
					{
						byteSize = 2;
					}
					break;
				case SPAssemblyMetaDataColumnType.StringHeapIndexReservedShouldBe0:
					if (table.Parser.UseFourByteStringHeapIndex)
					{
						byteSize = 4;
					}
					else
					{
						byteSize = 2;
					}
					break;
				case SPAssemblyMetaDataColumnType.GuidHeapIndex:
					if (table.Parser.UseFourByteGuidHeapIndex)
					{
						byteSize = 4;
					}
					else
					{
						byteSize = 2;
					}
					break;
				case SPAssemblyMetaDataColumnType.GuidHeapIndexReservedShouldBe0:
					if (table.Parser.UseFourByteGuidHeapIndex)
					{
						byteSize = 4;
					}
					else
					{
						byteSize = 2;
					}
					break;
				case SPAssemblyMetaDataColumnType.TableIndex:
					if (table.Parser.Tables[(int)targetTableIndices[0]].RowCount > int.MaxValue)
					{
						byteSize = 4;
					}
					else
					{
						byteSize = 2;
					}
					break;
				case SPAssemblyMetaDataColumnType.CodedTableIndex:
				{
					int maxSmallCodedIndexValue = GetMaxSmallCodedIndexValue();
					byteSize = 2;
					SPAssemblyMetaDataTableId[] array = targetTableIndices;
					for (int i = 0; i < array.Length; i++)
					{
						int num = (int)array[i];
						if (num < 100 && table.Parser.Tables[num].RowCount > maxSmallCodedIndexValue)
						{
							byteSize = 4;
						}
					}
					break;
				}
				default:
					throw new InvalidOperationException();
				}
			}
			return byteSize;
		}
	}

	public SPAssemblyMetaDataTableId[] GetTargetTableIndexes()
	{
		return targetTableIndices;
	}

	public void SetTargetTableIndexes(SPAssemblyMetaDataTableId[] tableIndexes)
	{
		targetTableIndices = tableIndexes;
	}

	public SPAssemblyMetaDataColumn(SPAssemblyMetaDataTable table)
	{
		this.table = table;
	}

	internal int GetMaxSmallCodedIndexValue()
	{
		int num = 65536;
		int numberOfCodedIndexBits = GetNumberOfCodedIndexBits();
		for (int i = 0; i < numberOfCodedIndexBits; i++)
		{
			num /= 2;
		}
		return num;
	}

	internal int GetNumberOfCodedIndexBits()
	{
		return codedIndexType switch
		{
			SPCodedIndexType.TypeDefOrRef => 2, 
			SPCodedIndexType.HasConstant => 2, 
			SPCodedIndexType.HasCustomAttribute => 5, 
			SPCodedIndexType.HasFieldMarshall => 1, 
			SPCodedIndexType.HasDeclSecurity => 2, 
			SPCodedIndexType.MemberRefParent => 3, 
			SPCodedIndexType.HasSemantics => 1, 
			SPCodedIndexType.MethodDefOrRef => 1, 
			SPCodedIndexType.MemberForwarded => 1, 
			SPCodedIndexType.Implementation => 2, 
			SPCodedIndexType.CustomAttributeType => 3, 
			SPCodedIndexType.ResolutionScope => 2, 
			SPCodedIndexType.TypeOrMethodDef => 1, 
			_ => throw new InvalidOperationException(), 
		};
	}

	internal object GetDataValue(byte[] bytes)
	{
		if (type == SPAssemblyMetaDataColumnType.GuidHeapIndex || type == SPAssemblyMetaDataColumnType.GuidHeapIndexReservedShouldBe0 || type == SPAssemblyMetaDataColumnType.StringHeapIndex || type == SPAssemblyMetaDataColumnType.StringHeapIndexReservedShouldBe0 || type == SPAssemblyMetaDataColumnType.BlobHeapIndex || type == SPAssemblyMetaDataColumnType.BlobHeapIndexReservedShouldBe0)
		{
			if (bytes.Length == 4)
			{
				long num = bytes[0] + bytes[1] * 256 + bytes[2] * 65536 + bytes[3] * 16777216;
				return num;
			}
			if (bytes.Length == 2)
			{
				int num2 = bytes[0] + bytes[1] * 256;
				return num2;
			}
		}
		else
		{
			if (type == SPAssemblyMetaDataColumnType.TableIndex)
			{
				SPAssemblyMetaDataTableLookup sPAssemblyMetaDataTableLookup = new SPAssemblyMetaDataTableLookup(table);
				sPAssemblyMetaDataTableLookup.TableId = targetTableIndices[0];
				if (bytes.Length == 4)
				{
					sPAssemblyMetaDataTableLookup.Index = bytes[0] + bytes[1] * 256 + bytes[2] * 65536 + bytes[3] * 16777216;
				}
				else if (bytes.Length == 2)
				{
					sPAssemblyMetaDataTableLookup.Index = bytes[0] + bytes[1] * 256;
				}
				TestLookupIfPossible(sPAssemblyMetaDataTableLookup);
				return sPAssemblyMetaDataTableLookup;
			}
			if (Type == SPAssemblyMetaDataColumnType.CodedTableIndex)
			{
				int num3 = 0;
				long num4 = 0L;
				byte b = bytes[0];
				int num5 = 1;
				int numberOfCodedIndexBits = GetNumberOfCodedIndexBits();
				for (int i = 0; i < numberOfCodedIndexBits; i++)
				{
					if ((b & 1) == 1)
					{
						num3 += num5;
					}
					b >>= 1;
					num5 *= 2;
				}
				num4 += b;
				num4 += bytes[1] * (256 >> numberOfCodedIndexBits);
				if (bytes.Length == 4)
				{
					num4 += bytes[2] * (65536 >> numberOfCodedIndexBits);
					num4 += bytes[3] * (16777216 >> numberOfCodedIndexBits);
				}
				SPAssemblyMetaDataTableLookup sPAssemblyMetaDataTableLookup2 = new SPAssemblyMetaDataTableLookup(table);
				sPAssemblyMetaDataTableLookup2.Index = num4;
				if (num3 < targetTableIndices.Length)
				{
					sPAssemblyMetaDataTableLookup2.TableId = targetTableIndices[num3];
				}
				else
				{
					sPAssemblyMetaDataTableLookup2.TableId = SPAssemblyMetaDataTableId.Unused;
					SPUtility.ThrowSPExceptionWithTraceTag(2424929u, ULSCat.msoulscat_WSS_General, "InvalidLookup");
				}
				TestLookupIfPossible(sPAssemblyMetaDataTableLookup2);
				return sPAssemblyMetaDataTableLookup2;
			}
		}
		if (type == SPAssemblyMetaDataColumnType.None)
		{
			throw new InvalidOperationException();
		}
		return bytes;
	}

	private void TestLookupIfPossible(SPAssemblyMetaDataTableLookup lookup)
	{
		if (lookup.TableId < table.Id)
		{
			SPAssemblyMetaDataTable sPAssemblyMetaDataTable = table.Parser.Tables[(int)lookup.TableId];
			if (lookup.Index > sPAssemblyMetaDataTable.RowCount)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424930u, ULSCat.msoulscat_WSS_General, "LookupOutOfBounds");
			}
		}
	}
}
