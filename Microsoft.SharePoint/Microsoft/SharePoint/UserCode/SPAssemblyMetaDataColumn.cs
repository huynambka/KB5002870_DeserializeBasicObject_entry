using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F7E RID: 8062
	internal class SPAssemblyMetaDataColumn
	{
		// Token: 0x17005FFD RID: 24573
		// (get) Token: 0x06013E36 RID: 81462 RVA: 0x007B2CC5 File Offset: 0x007B0EC5
		// (set) Token: 0x06013E37 RID: 81463 RVA: 0x007B2CCD File Offset: 0x007B0ECD
		public int Index
		{
			get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		// Token: 0x17005FFE RID: 24574
		// (get) Token: 0x06013E38 RID: 81464 RVA: 0x007B2CD6 File Offset: 0x007B0ED6
		// (set) Token: 0x06013E39 RID: 81465 RVA: 0x007B2CDE File Offset: 0x007B0EDE
		public SPAssemblyMetaDataColumnType Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x17005FFF RID: 24575
		// (get) Token: 0x06013E3A RID: 81466 RVA: 0x007B2CE7 File Offset: 0x007B0EE7
		// (set) Token: 0x06013E3B RID: 81467 RVA: 0x007B2CEF File Offset: 0x007B0EEF
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x06013E3C RID: 81468 RVA: 0x007B2CF8 File Offset: 0x007B0EF8
		public SPAssemblyMetaDataTableId[] GetTargetTableIndexes()
		{
			return this.targetTableIndices;
		}

		// Token: 0x06013E3D RID: 81469 RVA: 0x007B2D00 File Offset: 0x007B0F00
		public void SetTargetTableIndexes(SPAssemblyMetaDataTableId[] tableIndexes)
		{
			this.targetTableIndices = tableIndexes;
		}

		// Token: 0x17006000 RID: 24576
		// (get) Token: 0x06013E3E RID: 81470 RVA: 0x007B2D09 File Offset: 0x007B0F09
		// (set) Token: 0x06013E3F RID: 81471 RVA: 0x007B2D14 File Offset: 0x007B0F14
		public SPCodedIndexType CodedIndexType
		{
			get
			{
				return this.codedIndexType;
			}
			set
			{
				this.codedIndexType = value;
				if (this.codedIndexType == SPCodedIndexType.None)
				{
					throw new InvalidOperationException();
				}
				switch (this.codedIndexType)
				{
				case SPCodedIndexType.TypeDefOrRef:
					this.targetTableIndices = new SPAssemblyMetaDataTableId[3];
					this.targetTableIndices[0] = SPAssemblyMetaDataTableId.TypeDef;
					this.targetTableIndices[1] = SPAssemblyMetaDataTableId.TypeRef;
					this.targetTableIndices[2] = SPAssemblyMetaDataTableId.TypeSpec;
					return;
				case SPCodedIndexType.HasConstant:
					this.targetTableIndices = new SPAssemblyMetaDataTableId[3];
					this.targetTableIndices[0] = SPAssemblyMetaDataTableId.Field;
					this.targetTableIndices[1] = SPAssemblyMetaDataTableId.Param;
					this.targetTableIndices[2] = SPAssemblyMetaDataTableId.Property;
					return;
				case SPCodedIndexType.HasCustomAttribute:
					this.targetTableIndices = new SPAssemblyMetaDataTableId[19];
					this.targetTableIndices[0] = SPAssemblyMetaDataTableId.MethodDef;
					this.targetTableIndices[1] = SPAssemblyMetaDataTableId.Field;
					this.targetTableIndices[2] = SPAssemblyMetaDataTableId.TypeRef;
					this.targetTableIndices[3] = SPAssemblyMetaDataTableId.TypeDef;
					this.targetTableIndices[4] = SPAssemblyMetaDataTableId.Param;
					this.targetTableIndices[5] = SPAssemblyMetaDataTableId.InterfaceImpl;
					this.targetTableIndices[6] = SPAssemblyMetaDataTableId.MemberRef;
					this.targetTableIndices[7] = SPAssemblyMetaDataTableId.Module;
					this.targetTableIndices[8] = SPAssemblyMetaDataTableId.DeclSecurity;
					this.targetTableIndices[9] = SPAssemblyMetaDataTableId.Property;
					this.targetTableIndices[10] = SPAssemblyMetaDataTableId.Event;
					this.targetTableIndices[11] = SPAssemblyMetaDataTableId.StandAloneSig;
					this.targetTableIndices[12] = SPAssemblyMetaDataTableId.ModuleRef;
					this.targetTableIndices[13] = SPAssemblyMetaDataTableId.TypeSpec;
					this.targetTableIndices[14] = SPAssemblyMetaDataTableId.Assembly;
					this.targetTableIndices[15] = SPAssemblyMetaDataTableId.AssemblyRef;
					this.targetTableIndices[16] = SPAssemblyMetaDataTableId.File;
					this.targetTableIndices[17] = SPAssemblyMetaDataTableId.ExportedType;
					this.targetTableIndices[18] = SPAssemblyMetaDataTableId.ManifestResource;
					return;
				case SPCodedIndexType.HasFieldMarshall:
					this.targetTableIndices = new SPAssemblyMetaDataTableId[2];
					this.targetTableIndices[0] = SPAssemblyMetaDataTableId.Field;
					this.targetTableIndices[1] = SPAssemblyMetaDataTableId.Param;
					return;
				case SPCodedIndexType.HasDeclSecurity:
					this.targetTableIndices = new SPAssemblyMetaDataTableId[3];
					this.targetTableIndices[0] = SPAssemblyMetaDataTableId.TypeDef;
					this.targetTableIndices[1] = SPAssemblyMetaDataTableId.MethodDef;
					this.targetTableIndices[2] = SPAssemblyMetaDataTableId.Assembly;
					return;
				case SPCodedIndexType.MemberRefParent:
					this.targetTableIndices = new SPAssemblyMetaDataTableId[5];
					this.targetTableIndices[0] = SPAssemblyMetaDataTableId.TypeDef;
					this.targetTableIndices[1] = SPAssemblyMetaDataTableId.TypeRef;
					this.targetTableIndices[2] = SPAssemblyMetaDataTableId.ModuleRef;
					this.targetTableIndices[3] = SPAssemblyMetaDataTableId.MethodDef;
					this.targetTableIndices[4] = SPAssemblyMetaDataTableId.TypeSpec;
					return;
				case SPCodedIndexType.HasSemantics:
					this.targetTableIndices = new SPAssemblyMetaDataTableId[2];
					this.targetTableIndices[0] = SPAssemblyMetaDataTableId.Event;
					this.targetTableIndices[1] = SPAssemblyMetaDataTableId.Property;
					return;
				case SPCodedIndexType.MethodDefOrRef:
					this.targetTableIndices = new SPAssemblyMetaDataTableId[2];
					this.targetTableIndices[0] = SPAssemblyMetaDataTableId.MethodDef;
					this.targetTableIndices[1] = SPAssemblyMetaDataTableId.MemberRef;
					return;
				case SPCodedIndexType.MemberForwarded:
					this.targetTableIndices = new SPAssemblyMetaDataTableId[2];
					this.targetTableIndices[0] = SPAssemblyMetaDataTableId.Field;
					this.targetTableIndices[1] = SPAssemblyMetaDataTableId.MethodDef;
					return;
				case SPCodedIndexType.Implementation:
					this.targetTableIndices = new SPAssemblyMetaDataTableId[3];
					this.targetTableIndices[0] = SPAssemblyMetaDataTableId.File;
					this.targetTableIndices[1] = SPAssemblyMetaDataTableId.AssemblyRef;
					this.targetTableIndices[2] = SPAssemblyMetaDataTableId.ExportedType;
					return;
				case SPCodedIndexType.CustomAttributeType:
					this.targetTableIndices = new SPAssemblyMetaDataTableId[5];
					this.targetTableIndices[0] = SPAssemblyMetaDataTableId.Unused;
					this.targetTableIndices[1] = SPAssemblyMetaDataTableId.Unused;
					this.targetTableIndices[2] = SPAssemblyMetaDataTableId.MethodDef;
					this.targetTableIndices[3] = SPAssemblyMetaDataTableId.MemberRef;
					this.targetTableIndices[4] = SPAssemblyMetaDataTableId.Unused;
					return;
				case SPCodedIndexType.ResolutionScope:
					this.targetTableIndices = new SPAssemblyMetaDataTableId[4];
					this.targetTableIndices[0] = SPAssemblyMetaDataTableId.Module;
					this.targetTableIndices[1] = SPAssemblyMetaDataTableId.ModuleRef;
					this.targetTableIndices[2] = SPAssemblyMetaDataTableId.AssemblyRef;
					this.targetTableIndices[3] = SPAssemblyMetaDataTableId.TypeRef;
					return;
				case SPCodedIndexType.TypeOrMethodDef:
					this.targetTableIndices = new SPAssemblyMetaDataTableId[2];
					this.targetTableIndices[0] = SPAssemblyMetaDataTableId.TypeDef;
					this.targetTableIndices[1] = SPAssemblyMetaDataTableId.MethodDef;
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x06013E40 RID: 81472 RVA: 0x007B303A File Offset: 0x007B123A
		public SPAssemblyMetaDataColumn(SPAssemblyMetaDataTable table)
		{
			this.table = table;
		}

		// Token: 0x17006001 RID: 24577
		// (get) Token: 0x06013E41 RID: 81473 RVA: 0x007B3050 File Offset: 0x007B1250
		public int ByteSize
		{
			get
			{
				if (this.byteSize < 1)
				{
					switch (this.Type)
					{
					case SPAssemblyMetaDataColumnType.TwoByteFlags:
						this.byteSize = 2;
						break;
					case SPAssemblyMetaDataColumnType.FourByteFlags:
						this.byteSize = 4;
						break;
					case SPAssemblyMetaDataColumnType.TwoByteConstant:
						this.byteSize = 2;
						break;
					case SPAssemblyMetaDataColumnType.OneByteConstantOneBytePadding:
						this.byteSize = 2;
						break;
					case SPAssemblyMetaDataColumnType.FourByteConstant:
						this.byteSize = 4;
						break;
					case SPAssemblyMetaDataColumnType.Int32:
						this.byteSize = 2;
						break;
					case SPAssemblyMetaDataColumnType.Int64:
						this.byteSize = 4;
						break;
					case SPAssemblyMetaDataColumnType.TwoByteReservedShouldBe0:
						this.byteSize = 2;
						break;
					case SPAssemblyMetaDataColumnType.BlobHeapIndex:
						if (this.table.Parser.UseFourByteBlobHeapIndex)
						{
							this.byteSize = 4;
						}
						else
						{
							this.byteSize = 2;
						}
						break;
					case SPAssemblyMetaDataColumnType.BlobHeapIndexReservedShouldBe0:
						if (this.table.Parser.UseFourByteBlobHeapIndex)
						{
							this.byteSize = 4;
						}
						else
						{
							this.byteSize = 2;
						}
						break;
					case SPAssemblyMetaDataColumnType.StringHeapIndex:
						if (this.table.Parser.UseFourByteStringHeapIndex)
						{
							this.byteSize = 4;
						}
						else
						{
							this.byteSize = 2;
						}
						break;
					case SPAssemblyMetaDataColumnType.StringHeapIndexReservedShouldBe0:
						if (this.table.Parser.UseFourByteStringHeapIndex)
						{
							this.byteSize = 4;
						}
						else
						{
							this.byteSize = 2;
						}
						break;
					case SPAssemblyMetaDataColumnType.GuidHeapIndex:
						if (this.table.Parser.UseFourByteGuidHeapIndex)
						{
							this.byteSize = 4;
						}
						else
						{
							this.byteSize = 2;
						}
						break;
					case SPAssemblyMetaDataColumnType.GuidHeapIndexReservedShouldBe0:
						if (this.table.Parser.UseFourByteGuidHeapIndex)
						{
							this.byteSize = 4;
						}
						else
						{
							this.byteSize = 2;
						}
						break;
					case SPAssemblyMetaDataColumnType.TableIndex:
						if (this.table.Parser.Tables[(int)this.targetTableIndices[0]].RowCount > 2147483647L)
						{
							this.byteSize = 4;
						}
						else
						{
							this.byteSize = 2;
						}
						break;
					case SPAssemblyMetaDataColumnType.CodedTableIndex:
					{
						int maxSmallCodedIndexValue = this.GetMaxSmallCodedIndexValue();
						this.byteSize = 2;
						foreach (int num in this.targetTableIndices)
						{
							if (num < 100 && this.table.Parser.Tables[num].RowCount > (long)maxSmallCodedIndexValue)
							{
								this.byteSize = 4;
							}
						}
						break;
					}
					default:
						throw new InvalidOperationException();
					}
				}
				return this.byteSize;
			}
		}

		// Token: 0x06013E42 RID: 81474 RVA: 0x007B32BC File Offset: 0x007B14BC
		internal int GetMaxSmallCodedIndexValue()
		{
			int num = 65536;
			int numberOfCodedIndexBits = this.GetNumberOfCodedIndexBits();
			for (int i = 0; i < numberOfCodedIndexBits; i++)
			{
				num /= 2;
			}
			return num;
		}

		// Token: 0x06013E43 RID: 81475 RVA: 0x007B32E8 File Offset: 0x007B14E8
		internal int GetNumberOfCodedIndexBits()
		{
			switch (this.codedIndexType)
			{
			case SPCodedIndexType.TypeDefOrRef:
				return 2;
			case SPCodedIndexType.HasConstant:
				return 2;
			case SPCodedIndexType.HasCustomAttribute:
				return 5;
			case SPCodedIndexType.HasFieldMarshall:
				return 1;
			case SPCodedIndexType.HasDeclSecurity:
				return 2;
			case SPCodedIndexType.MemberRefParent:
				return 3;
			case SPCodedIndexType.HasSemantics:
				return 1;
			case SPCodedIndexType.MethodDefOrRef:
				return 1;
			case SPCodedIndexType.MemberForwarded:
				return 1;
			case SPCodedIndexType.Implementation:
				return 2;
			case SPCodedIndexType.CustomAttributeType:
				return 3;
			case SPCodedIndexType.ResolutionScope:
				return 2;
			case SPCodedIndexType.TypeOrMethodDef:
				return 1;
			default:
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06013E44 RID: 81476 RVA: 0x007B335C File Offset: 0x007B155C
		internal object GetDataValue(byte[] bytes)
		{
			if (this.type == SPAssemblyMetaDataColumnType.GuidHeapIndex || this.type == SPAssemblyMetaDataColumnType.GuidHeapIndexReservedShouldBe0 || this.type == SPAssemblyMetaDataColumnType.StringHeapIndex || this.type == SPAssemblyMetaDataColumnType.StringHeapIndexReservedShouldBe0 || this.type == SPAssemblyMetaDataColumnType.BlobHeapIndex || this.type == SPAssemblyMetaDataColumnType.BlobHeapIndexReservedShouldBe0)
			{
				if (bytes.Length == 4)
				{
					long num = (long)((int)bytes[0] + (int)bytes[1] * 256 + (int)bytes[2] * 65536 + (int)bytes[3] * 16777216);
					return num;
				}
				if (bytes.Length == 2)
				{
					int num2 = (int)bytes[0] + (int)bytes[1] * 256;
					return num2;
				}
			}
			else
			{
				if (this.type == SPAssemblyMetaDataColumnType.TableIndex)
				{
					SPAssemblyMetaDataTableLookup spassemblyMetaDataTableLookup = new SPAssemblyMetaDataTableLookup(this.table);
					spassemblyMetaDataTableLookup.TableId = this.targetTableIndices[0];
					if (bytes.Length == 4)
					{
						spassemblyMetaDataTableLookup.Index = (long)((int)bytes[0] + (int)bytes[1] * 256 + (int)bytes[2] * 65536 + (int)bytes[3] * 16777216);
					}
					else if (bytes.Length == 2)
					{
						spassemblyMetaDataTableLookup.Index = (long)((int)bytes[0] + (int)bytes[1] * 256);
					}
					this.TestLookupIfPossible(spassemblyMetaDataTableLookup);
					return spassemblyMetaDataTableLookup;
				}
				if (this.Type == SPAssemblyMetaDataColumnType.CodedTableIndex)
				{
					int num3 = 0;
					long num4 = 0L;
					byte b = bytes[0];
					int num5 = 1;
					int numberOfCodedIndexBits = this.GetNumberOfCodedIndexBits();
					for (int i = 0; i < numberOfCodedIndexBits; i++)
					{
						if ((b & 1) == 1)
						{
							num3 += num5;
						}
						b = (byte)(b >> 1);
						num5 *= 2;
					}
					num4 += (long)((ulong)b);
					num4 += (long)((int)bytes[1] * (256 >> numberOfCodedIndexBits));
					if (bytes.Length == 4)
					{
						num4 += (long)((int)bytes[2] * (65536 >> numberOfCodedIndexBits));
						num4 += (long)((int)bytes[3] * (16777216 >> numberOfCodedIndexBits));
					}
					SPAssemblyMetaDataTableLookup spassemblyMetaDataTableLookup2 = new SPAssemblyMetaDataTableLookup(this.table);
					spassemblyMetaDataTableLookup2.Index = num4;
					if (num3 < this.targetTableIndices.Length)
					{
						spassemblyMetaDataTableLookup2.TableId = this.targetTableIndices[num3];
					}
					else
					{
						spassemblyMetaDataTableLookup2.TableId = SPAssemblyMetaDataTableId.Unused;
						SPUtility.ThrowSPExceptionWithTraceTag(2424929U, ULSCat.msoulscat_WSS_General, "InvalidLookup", new object[0]);
					}
					this.TestLookupIfPossible(spassemblyMetaDataTableLookup2);
					return spassemblyMetaDataTableLookup2;
				}
			}
			if (this.type == SPAssemblyMetaDataColumnType.None)
			{
				throw new InvalidOperationException();
			}
			return bytes;
		}

		// Token: 0x06013E45 RID: 81477 RVA: 0x007B3574 File Offset: 0x007B1774
		private void TestLookupIfPossible(SPAssemblyMetaDataTableLookup lookup)
		{
			if (lookup.TableId < this.table.Id)
			{
				SPAssemblyMetaDataTable spassemblyMetaDataTable = this.table.Parser.Tables[(int)lookup.TableId];
				if (lookup.Index > spassemblyMetaDataTable.RowCount)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(2424930U, ULSCat.msoulscat_WSS_General, "LookupOutOfBounds", new object[0]);
				}
			}
		}

		// Token: 0x0400D097 RID: 53399
		private SPAssemblyMetaDataTable table;

		// Token: 0x0400D098 RID: 53400
		private SPAssemblyMetaDataColumnType type;

		// Token: 0x0400D099 RID: 53401
		private string name;

		// Token: 0x0400D09A RID: 53402
		private SPAssemblyMetaDataTableId[] targetTableIndices;

		// Token: 0x0400D09B RID: 53403
		private int index;

		// Token: 0x0400D09C RID: 53404
		private int byteSize = -1;

		// Token: 0x0400D09D RID: 53405
		private SPCodedIndexType codedIndexType;
	}
}
