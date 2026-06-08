using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F83 RID: 8067
	internal class SPAssemblyParser
	{
		// Token: 0x1700600F RID: 24591
		// (get) Token: 0x06013E6A RID: 81514 RVA: 0x007B3C87 File Offset: 0x007B1E87
		internal bool UseFourByteStringHeapIndex
		{
			get
			{
				return this.useFourByteStringHeapIndex;
			}
		}

		// Token: 0x17006010 RID: 24592
		// (get) Token: 0x06013E6B RID: 81515 RVA: 0x007B3C8F File Offset: 0x007B1E8F
		internal bool UseFourByteGuidHeapIndex
		{
			get
			{
				return this.useFourByteGuidHeapIndex;
			}
		}

		// Token: 0x17006011 RID: 24593
		// (get) Token: 0x06013E6C RID: 81516 RVA: 0x007B3C97 File Offset: 0x007B1E97
		internal bool UseFourByteBlobHeapIndex
		{
			get
			{
				return this.useFourByteBlobHeapIndex;
			}
		}

		// Token: 0x17006012 RID: 24594
		// (get) Token: 0x06013E6D RID: 81517 RVA: 0x007B3C9F File Offset: 0x007B1E9F
		internal IList<SPAssemblyMetaDataTable> Tables
		{
			get
			{
				return this.tables;
			}
		}

		// Token: 0x17006013 RID: 24595
		// (get) Token: 0x06013E6E RID: 81518 RVA: 0x007B3CA7 File Offset: 0x007B1EA7
		internal IDictionary<long, string> StringsHeap
		{
			get
			{
				return this.stringsHeap;
			}
		}

		// Token: 0x17006014 RID: 24596
		// (get) Token: 0x06013E6F RID: 81519 RVA: 0x007B3CAF File Offset: 0x007B1EAF
		internal string Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x06013E70 RID: 81520 RVA: 0x007B3CB7 File Offset: 0x007B1EB7
		public byte[] GetAssemblyBytes()
		{
			return this.m_bytes;
		}

		// Token: 0x06013E71 RID: 81521 RVA: 0x007B3CBF File Offset: 0x007B1EBF
		public void SetAssemblyBytes(byte[] bytes)
		{
			this.m_bytes = bytes;
		}

		// Token: 0x06013E73 RID: 81523 RVA: 0x007B3CD0 File Offset: 0x007B1ED0
		public SPAssemblyMetaDataTable GetTable(string name)
		{
			if (this.tablesByName == null)
			{
				this.tablesByName = new Dictionary<string, SPAssemblyMetaDataTable>();
				foreach (SPAssemblyMetaDataTable spassemblyMetaDataTable in this.tables)
				{
					this.tablesByName.Add(spassemblyMetaDataTable.Name, spassemblyMetaDataTable);
				}
			}
			if (this.tablesByName.ContainsKey(name))
			{
				return this.tablesByName[name];
			}
			return null;
		}

		// Token: 0x06013E74 RID: 81524 RVA: 0x007B3D60 File Offset: 0x007B1F60
		private void InitializeTables()
		{
			this.tables = new List<SPAssemblyMetaDataTable>();
			SPAssemblyMetaDataTable spassemblyMetaDataTable = this.AddTable("Module", SPAssemblyMetaDataTableId.Module);
			spassemblyMetaDataTable.AddColumn("Generation", SPAssemblyMetaDataColumnType.TwoByteReservedShouldBe0);
			spassemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("Mvid", SPAssemblyMetaDataColumnType.GuidHeapIndex);
			spassemblyMetaDataTable.AddColumn("EncId", SPAssemblyMetaDataColumnType.GuidHeapIndexReservedShouldBe0);
			spassemblyMetaDataTable.AddColumn("EncBaseId", SPAssemblyMetaDataColumnType.GuidHeapIndexReservedShouldBe0);
			spassemblyMetaDataTable = this.AddTable("TypeRef", SPAssemblyMetaDataTableId.TypeRef);
			spassemblyMetaDataTable.AddColumn("ResolutionScope", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.ResolutionScope);
			spassemblyMetaDataTable.AddColumn("TypeName", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("TypeNamespace", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable = this.AddTable("TypeDef", SPAssemblyMetaDataTableId.TypeDef);
			spassemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.FourByteFlags);
			spassemblyMetaDataTable.AddColumn("TypeName", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("TypeNamespace", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("Extends", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.TypeDefOrRef);
			spassemblyMetaDataTable.AddColumn("FieldList", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.Field);
			spassemblyMetaDataTable.AddColumn("MethodList", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.MethodDef);
			spassemblyMetaDataTable = this.AddTable("FieldPtr", SPAssemblyMetaDataTableId.FieldPtr);
			spassemblyMetaDataTable = this.AddTable("Field", SPAssemblyMetaDataTableId.Field);
			spassemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.TwoByteFlags);
			spassemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("Signature", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable = this.AddTable("MethodPtr", SPAssemblyMetaDataTableId.MethodPtr);
			spassemblyMetaDataTable = this.AddTable("MethodDef", SPAssemblyMetaDataTableId.MethodDef);
			spassemblyMetaDataTable.AddColumn("RVA", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable.AddColumn("ImplFlags", SPAssemblyMetaDataColumnType.TwoByteFlags);
			spassemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.TwoByteFlags);
			spassemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("Signature", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable.AddColumn("ParamList", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.Param);
			spassemblyMetaDataTable = this.AddTable("ParamPtr", SPAssemblyMetaDataTableId.ParamPtr);
			spassemblyMetaDataTable = this.AddTable("Param", SPAssemblyMetaDataTableId.Param);
			spassemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.TwoByteFlags);
			spassemblyMetaDataTable.AddColumn("Sequence", SPAssemblyMetaDataColumnType.TwoByteConstant);
			spassemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable = this.AddTable("InterfaceImpl", SPAssemblyMetaDataTableId.InterfaceImpl);
			spassemblyMetaDataTable.AddColumn("Class", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
			spassemblyMetaDataTable.AddColumn("Interface", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.TypeDefOrRef);
			spassemblyMetaDataTable = this.AddTable("MemberRef", SPAssemblyMetaDataTableId.MemberRef);
			spassemblyMetaDataTable.AddColumn("Class", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.MemberRefParent);
			spassemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("Signature", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable = this.AddTable("Constant", SPAssemblyMetaDataTableId.Constant);
			spassemblyMetaDataTable.AddColumn("Type", SPAssemblyMetaDataColumnType.OneByteConstantOneBytePadding);
			spassemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.HasConstant);
			spassemblyMetaDataTable.AddColumn("Value", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable = this.AddTable("CustomAttribute", SPAssemblyMetaDataTableId.CustomAttribute);
			spassemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.HasCustomAttribute);
			spassemblyMetaDataTable.AddColumn("Type", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.CustomAttributeType);
			spassemblyMetaDataTable.AddColumn("Value", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable = this.AddTable("FieldMarshal", SPAssemblyMetaDataTableId.FieldMarshal);
			spassemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.HasFieldMarshall);
			spassemblyMetaDataTable.AddColumn("NativeType", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable = this.AddTable("DeclSecurity", SPAssemblyMetaDataTableId.DeclSecurity);
			spassemblyMetaDataTable.AddColumn("Action", SPAssemblyMetaDataColumnType.TwoByteConstant);
			spassemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.HasDeclSecurity);
			spassemblyMetaDataTable.AddColumn("PermissionSet", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable = this.AddTable("ClassLayout", SPAssemblyMetaDataTableId.ClassLayout);
			spassemblyMetaDataTable.AddColumn("PackingSize", SPAssemblyMetaDataColumnType.TwoByteConstant);
			spassemblyMetaDataTable.AddColumn("ClassSize", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
			spassemblyMetaDataTable = this.AddTable("FieldLayout", SPAssemblyMetaDataTableId.FieldLayout);
			spassemblyMetaDataTable.AddColumn("Offset", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable.AddColumn("Field", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.Field);
			spassemblyMetaDataTable = this.AddTable("StandAloneSig", SPAssemblyMetaDataTableId.StandAloneSig);
			spassemblyMetaDataTable.AddColumn("Signature", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable = this.AddTable("EventMap", SPAssemblyMetaDataTableId.EventMap);
			spassemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
			spassemblyMetaDataTable.AddColumn("EventList", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.Event);
			spassemblyMetaDataTable = this.AddTable("EventPtr", SPAssemblyMetaDataTableId.EventPtr);
			spassemblyMetaDataTable = this.AddTable("Event", SPAssemblyMetaDataTableId.Event);
			spassemblyMetaDataTable.AddColumn("EventFlags", SPAssemblyMetaDataColumnType.TwoByteFlags);
			spassemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("EventType", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.TypeDefOrRef);
			spassemblyMetaDataTable = this.AddTable("PropertyMap", SPAssemblyMetaDataTableId.PropertyMap);
			spassemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
			spassemblyMetaDataTable.AddColumn("PropertyList", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.Property);
			spassemblyMetaDataTable = this.AddTable("PropertyPtr", SPAssemblyMetaDataTableId.PropertyPtr);
			spassemblyMetaDataTable = this.AddTable("Property", SPAssemblyMetaDataTableId.Property);
			spassemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.TwoByteFlags);
			spassemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("Type", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable = this.AddTable("MethodSemantics", SPAssemblyMetaDataTableId.MethodSemantics);
			spassemblyMetaDataTable.AddColumn("Semantics", SPAssemblyMetaDataColumnType.TwoByteFlags);
			spassemblyMetaDataTable.AddColumn("Method", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.MethodDef);
			spassemblyMetaDataTable.AddColumn("Association", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.HasSemantics);
			spassemblyMetaDataTable = this.AddTable("MethodImpl", SPAssemblyMetaDataTableId.MethodImpl);
			spassemblyMetaDataTable.AddColumn("Class", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
			spassemblyMetaDataTable.AddColumn("MethodBody", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.MethodDefOrRef);
			spassemblyMetaDataTable.AddColumn("MethodDeclaration", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.MethodDefOrRef);
			spassemblyMetaDataTable = this.AddTable("ModuleRef", SPAssemblyMetaDataTableId.ModuleRef);
			spassemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable = this.AddTable("TypeSpec", SPAssemblyMetaDataTableId.TypeSpec);
			spassemblyMetaDataTable.AddColumn("Signature", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable = this.AddTable("ImplMap", SPAssemblyMetaDataTableId.ImplMap);
			spassemblyMetaDataTable.AddColumn("MappingFlags", SPAssemblyMetaDataColumnType.TwoByteFlags);
			spassemblyMetaDataTable.AddColumn("MemberForwarded", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.MemberForwarded);
			spassemblyMetaDataTable.AddColumn("ImportName", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("ImportScope", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.ModuleRef);
			spassemblyMetaDataTable = this.AddTable("FieldRVA", SPAssemblyMetaDataTableId.FieldRVA);
			spassemblyMetaDataTable.AddColumn("RVA", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable.AddColumn("Field", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.Field);
			spassemblyMetaDataTable = this.AddTable("ENCLog", SPAssemblyMetaDataTableId.ENCLog);
			spassemblyMetaDataTable = this.AddTable("ENCMap", SPAssemblyMetaDataTableId.ENCMap);
			spassemblyMetaDataTable = this.AddTable("Assembly", SPAssemblyMetaDataTableId.Assembly);
			spassemblyMetaDataTable.AddColumn("HashAlgId", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable.AddColumn("MajorVersion", SPAssemblyMetaDataColumnType.Int32);
			spassemblyMetaDataTable.AddColumn("MinorVersion", SPAssemblyMetaDataColumnType.Int32);
			spassemblyMetaDataTable.AddColumn("BuildNumber", SPAssemblyMetaDataColumnType.Int32);
			spassemblyMetaDataTable.AddColumn("RevisionNumber", SPAssemblyMetaDataColumnType.Int32);
			spassemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.FourByteFlags);
			spassemblyMetaDataTable.AddColumn("PublicKey", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("Culture", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable = this.AddTable("AssemblyProcessor", SPAssemblyMetaDataTableId.AssemblyProcessor);
			spassemblyMetaDataTable.AddColumn("Processor", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable = this.AddTable("AssemblyOS", SPAssemblyMetaDataTableId.AssemblyOS);
			spassemblyMetaDataTable.AddColumn("OSPlatformId", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable.AddColumn("OSMajorVersion", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable.AddColumn("OSMinorVersion", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable = this.AddTable("AssemblyRef", SPAssemblyMetaDataTableId.AssemblyRef);
			spassemblyMetaDataTable.AddColumn("MajorVersion", SPAssemblyMetaDataColumnType.Int32);
			spassemblyMetaDataTable.AddColumn("MinorVersion", SPAssemblyMetaDataColumnType.Int32);
			spassemblyMetaDataTable.AddColumn("BuildNumber", SPAssemblyMetaDataColumnType.Int32);
			spassemblyMetaDataTable.AddColumn("RevisionNumber", SPAssemblyMetaDataColumnType.Int32);
			spassemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.FourByteFlags);
			spassemblyMetaDataTable.AddColumn("PublicKeyOrToken", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("Culture", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("HashValue", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable = this.AddTable("AssemblyRefProcessor", SPAssemblyMetaDataTableId.AssemblyRefProcessor);
			spassemblyMetaDataTable.AddColumn("Processor", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable.AddColumn("AssemblyRef", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.AssemblyRef);
			spassemblyMetaDataTable = this.AddTable("AssemblyRefOS", SPAssemblyMetaDataTableId.AssemblyRefOS);
			spassemblyMetaDataTable.AddColumn("OSPlatformId", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable.AddColumn("OSMajorVersion", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable.AddColumn("OSMinorVersion", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable.AddColumn("AssemblyRef", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.AssemblyRef);
			spassemblyMetaDataTable = this.AddTable("File", SPAssemblyMetaDataTableId.File);
			spassemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.FourByteFlags);
			spassemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("HashValue", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable = this.AddTable("ExportedType", SPAssemblyMetaDataTableId.ExportedType);
			spassemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.FourByteFlags);
			spassemblyMetaDataTable.AddColumn("TypeDefId", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable.AddColumn("TypeName", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("TypeNamespace", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("Implementation", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.Implementation);
			spassemblyMetaDataTable = this.AddTable("ManifestResource", SPAssemblyMetaDataTableId.ManifestResource);
			spassemblyMetaDataTable.AddColumn("Offset", SPAssemblyMetaDataColumnType.FourByteConstant);
			spassemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.FourByteFlags);
			spassemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable.AddColumn("Implementation", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.Implementation);
			spassemblyMetaDataTable = this.AddTable("NestedClass", SPAssemblyMetaDataTableId.NestedClass);
			spassemblyMetaDataTable.AddColumn("NestedClass", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
			spassemblyMetaDataTable.AddColumn("EnclosingClass", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
			spassemblyMetaDataTable = this.AddTable("GenericParam", SPAssemblyMetaDataTableId.GenericParam);
			spassemblyMetaDataTable.AddColumn("Number", SPAssemblyMetaDataColumnType.TwoByteConstant);
			spassemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.TwoByteFlags);
			spassemblyMetaDataTable.AddColumn("Owner", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.TypeOrMethodDef);
			spassemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
			spassemblyMetaDataTable = this.AddTable("MethodSpec", SPAssemblyMetaDataTableId.MethodSpec);
			spassemblyMetaDataTable.AddColumn("Method", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.MethodDefOrRef);
			spassemblyMetaDataTable.AddColumn("Instantiation", SPAssemblyMetaDataColumnType.BlobHeapIndex);
			spassemblyMetaDataTable = this.AddTable("GenericParamConstraint", SPAssemblyMetaDataTableId.GenericParamConstraint);
			spassemblyMetaDataTable.AddColumn("Owner", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.GenericParam);
			spassemblyMetaDataTable.AddColumn("Constraint", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.TypeDefOrRef);
		}

		// Token: 0x06013E75 RID: 81525 RVA: 0x007B469C File Offset: 0x007B289C
		private SPAssemblyMetaDataTable AddTable(string name, SPAssemblyMetaDataTableId id)
		{
			SPAssemblyMetaDataTable spassemblyMetaDataTable = new SPAssemblyMetaDataTable(this, id);
			spassemblyMetaDataTable.Name = name;
			this.tables.Add(spassemblyMetaDataTable);
			return spassemblyMetaDataTable;
		}

		// Token: 0x06013E76 RID: 81526 RVA: 0x007B46C8 File Offset: 0x007B28C8
		private void ReadSectionHeaders(uint sectionHeaderOffset)
		{
			this.sectionHeaders = new List<SPAssemblyParser.SectionHeader>();
			for (uint num = 0U; num < this.numberOfSections; num += 1U)
			{
				SPAssemblyParser.SectionHeader sectionHeader = default(SPAssemblyParser.SectionHeader);
				uint num2;
				sectionHeader.Name = this.ReadAsciiStringWithSize((long)((ulong)sectionHeaderOffset), 8U, out num2);
				sectionHeaderOffset += 8U;
				sectionHeader.VirtualSize = this.ReadFourBytesAsUInt((long)((ulong)sectionHeaderOffset), uint.MaxValue);
				sectionHeaderOffset += 4U;
				sectionHeader.VirtualAddress = this.ReadFourBytesAsUInt((long)((ulong)sectionHeaderOffset), uint.MaxValue);
				sectionHeaderOffset += 4U;
				sectionHeader.SizeOfRawData = this.ReadFourBytesAsUInt((long)((ulong)sectionHeaderOffset), (uint)this.m_bytes.Length);
				sectionHeaderOffset += 4U;
				sectionHeader.OffsetToRawData = this.ReadFourBytesAsUInt((long)((ulong)sectionHeaderOffset), (uint)this.m_bytes.Length);
				sectionHeaderOffset += 20U;
				this.sectionHeaders.Add(sectionHeader);
			}
		}

		// Token: 0x06013E77 RID: 81527 RVA: 0x007B4788 File Offset: 0x007B2988
		private uint GetOffsetInFileFromRelativeVirtualAddress(uint directoryRelativeVirtualAddress, uint directorySize)
		{
			uint num = 0U;
			int num2 = 0;
			while ((long)num2 < (long)((ulong)this.numberOfSections))
			{
				SPAssemblyParser.SectionHeader sectionHeader = this.sectionHeaders[num2];
				checked
				{
					if (sectionHeader.VirtualAddress <= directoryRelativeVirtualAddress && directoryRelativeVirtualAddress < sectionHeader.VirtualAddress + sectionHeader.VirtualSize)
					{
						uint num3 = directoryRelativeVirtualAddress - sectionHeader.VirtualAddress;
						if (directorySize > sectionHeader.VirtualSize - num3)
						{
							SPUtility.ThrowSPExceptionWithTraceTag(2424931U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
						}
						num = sectionHeader.OffsetToRawData + num3;
						break;
					}
				}
				num2++;
			}
			if (num == 0U)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424960U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
			}
			return num;
		}

		// Token: 0x06013E78 RID: 81528 RVA: 0x007B4830 File Offset: 0x007B2A30
		private void EnsureBytesAtPosition(uint position, byte[] byteSequence)
		{
			if (this.m_bytes[(int)((UIntPtr)position)] != byteSequence[0])
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424961U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
			}
			bool flag = true;
			int num = 0;
			while (num < byteSequence.Length && flag)
			{
				checked
				{
					if (byteSequence[num] != this.m_bytes[(int)((IntPtr)(unchecked((ulong)position + (ulong)((long)num))))])
					{
						flag = false;
					}
				}
				num++;
			}
			if (!flag)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424962U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
			}
		}

		// Token: 0x06013E79 RID: 81529 RVA: 0x007B48BC File Offset: 0x007B2ABC
		public void Parse()
		{
			this.InitializeTables();
			uint num = 0U;
			uint num2 = (uint)this.m_bytes.Length;
			uint num3 = this.ReadTwoBytesAsUInt(60UL, num2);
			num += num3;
			byte[] array = new byte[4];
			array[0] = 80;
			array[1] = 69;
			byte[] array2 = array;
			this.EnsureBytesAtPosition(num, array2);
			num += 4U;
			this.numberOfSections = this.ReadTwoBytesAsUInt((ulong)(num + 2U), num2 / 40U);
			num += 20U;
			SPAssemblyParser.PEMagic pemagic = (SPAssemblyParser.PEMagic)this.ReadTwoBytesAsUInt((ulong)num, 523U);
			SPAssemblyParser.PEMagic pemagic2 = pemagic;
			if (pemagic2 != SPAssemblyParser.PEMagic.PEMagic32)
			{
				if (pemagic2 != SPAssemblyParser.PEMagic.PEMagic64)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(2424963U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
				}
				else
				{
					num += 112U;
				}
			}
			else
			{
				num += 96U;
			}
			uint num4 = this.ReadFourBytesAsUInt((long)((ulong)(num + 112U)), uint.MaxValue);
			uint num5 = this.ReadFourBytesAsUInt((long)((ulong)(num + 116U)), num2);
			num += 128U;
			this.ReadSectionHeaders(num);
			uint offsetInFileFromRelativeVirtualAddress = this.GetOffsetInFileFromRelativeVirtualAddress(num4, num5);
			uint num6 = this.ReadFourBytesAsUInt((long)((ulong)(offsetInFileFromRelativeVirtualAddress + 8U)), uint.MaxValue);
			uint num7 = this.ReadFourBytesAsUInt((long)((ulong)(offsetInFileFromRelativeVirtualAddress + 12U)), num2);
			uint offsetInFileFromRelativeVirtualAddress2 = this.GetOffsetInFileFromRelativeVirtualAddress(num6, num7);
			byte[] array3 = new byte[]
			{
				66, 83, 74, 66, 1, 0, 1, 0, 0, 0,
				0, 0
			};
			this.EnsureBytesAtPosition(offsetInFileFromRelativeVirtualAddress2, array3);
			uint num8 = offsetInFileFromRelativeVirtualAddress2;
			num8 += (uint)array3.Length;
			uint num9 = this.ReadFourBytesAsUInt((long)((ulong)num8), 200U);
			num8 += 4U;
			byte[] bytesAtRange = this.GetBytesAtRange((long)((ulong)num8), num9);
			num8 += num9;
			this.version = Encoding.UTF8.GetString(bytesAtRange).Trim();
			if (num8 % 4U != 0U)
			{
				num8 += 4U - num8 % 4U;
			}
			num8 += 2U;
			uint num10 = this.ReadTwoBytesAsUInt((ulong)num8, 5U);
			num8 += 2U;
			for (uint num11 = 0U; num11 < num10; num11 += 1U)
			{
				SPAssemblyStream spassemblyStream = new SPAssemblyStream();
				spassemblyStream.Offset = this.ReadFourBytesAsUInt((long)((ulong)num8), num2);
				num8 += 4U;
				spassemblyStream.Size = this.ReadFourBytesAsUInt((long)((ulong)num8), num2);
				num8 += 4U;
				uint num12 = 0U;
				spassemblyStream.Name = this.ReadAsciiStringWithSize((long)((ulong)num8), 32U, out num12);
				num8 += num12;
				num8 += 4U - num8 % 4U;
				string name;
				if ((name = spassemblyStream.Name) != null)
				{
					if (!(name == "#~"))
					{
						if (name == "#Strings")
						{
							this.ReadStringsHeap((long)((ulong)offsetInFileFromRelativeVirtualAddress2), spassemblyStream);
						}
					}
					else
					{
						this.ReadTables((long)((ulong)offsetInFileFromRelativeVirtualAddress2), spassemblyStream);
					}
				}
			}
		}

		// Token: 0x06013E7A RID: 81530 RVA: 0x007B4B24 File Offset: 0x007B2D24
		private void ReadTables(long metaDataRootStart, SPAssemblyStream astr)
		{
			long num2;
			checked
			{
				long num = metaDataRootStart + (long)(unchecked((ulong)astr.Offset));
				num2 = num;
				if (this.m_bytes[(int)((IntPtr)num2)] != 0 || this.m_bytes[(int)((IntPtr)(unchecked(num2 + 1L)))] != 0 || this.m_bytes[(int)((IntPtr)(unchecked(num2 + 2L)))] != 0 || this.m_bytes[(int)((IntPtr)(unchecked(num2 + 3L)))] != 0)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(2424964U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
				}
			}
			num2 += 4L;
			if (checked(this.m_bytes[(int)((IntPtr)num2)] != 2 && this.m_bytes[(int)((IntPtr)num2)] != 1))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424965U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
			}
			num2 += 1L;
			if (this.m_bytes[(int)(checked((IntPtr)num2))] != 0)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424966U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
			}
			num2 += 1L;
			byte b = this.m_bytes[(int)(checked((IntPtr)num2))];
			if ((b & 1) == 1)
			{
				this.useFourByteStringHeapIndex = true;
			}
			if ((b & 2) == 2)
			{
				this.useFourByteGuidHeapIndex = true;
			}
			if ((b & 4) == 4)
			{
				this.useFourByteBlobHeapIndex = true;
			}
			num2 += 1L;
			num2 += 1L;
			byte[] bytesAtRange = this.GetBytesAtRange(num2, 8U);
			uint num3 = 0U;
			for (int i = 0; i < 8; i++)
			{
				for (int j = 0; j < 8; j++)
				{
					int num4 = i * 8 + j;
					bool flag = (bytesAtRange[i] & 1) == 1;
					if (flag)
					{
						num3 += 1U;
					}
					if (num4 < this.tables.Count && !flag)
					{
						this.tables[num4].IsValid = false;
					}
					byte[] array = bytesAtRange;
					int num5 = i;
					array[num5] = (byte)(array[num5] >> 1);
				}
			}
			num2 += 8L;
			byte[] bytesAtRange2 = this.GetBytesAtRange(num2, 8U);
			for (int k = 0; k < 8; k++)
			{
				for (int l = 0; l < 8; l++)
				{
					int num6 = k * 8 + l;
					bool flag2 = (bytesAtRange2[k] & 1) == 1;
					if (num6 < this.tables.Count && !flag2)
					{
						this.tables[num6].IsSorted = false;
					}
					byte[] array2 = bytesAtRange2;
					int num7 = k;
					array2[num7] = (byte)(array2[num7] << 1);
				}
			}
			num2 += 8L;
			int num8 = 0;
			for (uint num9 = 0U; num9 < num3; num9 += 1U)
			{
				if (num8 >= this.tables.Count)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(2424967U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
				}
				while (!this.tables[num8].IsValid)
				{
					num8++;
				}
				if (num8 >= this.tables.Count)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(2424968U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
				}
				this.tables[num8].RowCount = (long)((ulong)this.ReadFourBytesAsUInt(num2, (uint)(this.m_bytes.Length / 2)));
				num8++;
				num2 += 4L;
			}
			int count = this.tables.Count;
			for (int m = 0; m < count; m++)
			{
				SPAssemblyMetaDataTable spassemblyMetaDataTable = this.tables[m];
				if (spassemblyMetaDataTable.IsValid)
				{
					if (spassemblyMetaDataTable.Columns.Count == 0)
					{
						throw new InvalidOperationException("ReadingUndefinedTable");
					}
					uint num10 = 0U;
					while ((ulong)num10 < (ulong)spassemblyMetaDataTable.RowCount)
					{
						SPAssemblyMetaDataRow spassemblyMetaDataRow = spassemblyMetaDataTable.AddRow();
						int num11 = 0;
						foreach (SPAssemblyMetaDataColumn spassemblyMetaDataColumn in spassemblyMetaDataTable.Columns)
						{
							uint byteSize = (uint)spassemblyMetaDataColumn.ByteSize;
							byte[] bytesAtRange3 = this.GetBytesAtRange(num2, byteSize);
							spassemblyMetaDataRow.SetData(num11, spassemblyMetaDataColumn.GetDataValue(bytesAtRange3));
							num2 += (long)((ulong)byteSize);
							num11++;
						}
						num10 += 1U;
					}
				}
				SPAssemblyParser.ValidateTable(spassemblyMetaDataTable);
				if (spassemblyMetaDataTable.RowCount != (long)spassemblyMetaDataTable.Rows.Count)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(2424969U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
				}
			}
		}

		// Token: 0x06013E7B RID: 81531 RVA: 0x007B4F14 File Offset: 0x007B3114
		private static void ValidateTable(SPAssemblyMetaDataTable table)
		{
			if (table.Id == SPAssemblyMetaDataTableId.Field)
			{
				using (IEnumerator<SPAssemblyMetaDataRow> enumerator = table.Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPAssemblyMetaDataRow spassemblyMetaDataRow = enumerator.Current;
						short int16Data = spassemblyMetaDataRow.GetInt16Data("Flags");
						if ((int16Data & 16384) == 16384 || (int16Data & 8) == 8)
						{
							SPUtility.ThrowSPExceptionWithTraceTag(2424970U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
						}
					}
					return;
				}
			}
			if (table.Id == SPAssemblyMetaDataTableId.MethodDef)
			{
				using (IEnumerator<SPAssemblyMetaDataRow> enumerator2 = table.Rows.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						SPAssemblyMetaDataRow spassemblyMetaDataRow2 = enumerator2.Current;
						short int16Data2 = spassemblyMetaDataRow2.GetInt16Data("ImplFlags");
						if ((int16Data2 & 256) == 256 || (int16Data2 & 512) == 512 || (int16Data2 & 1024) == 1024 || (int16Data2 & 2048) == 2048)
						{
							SPUtility.ThrowSPExceptionWithTraceTag(2424971U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
						}
					}
					return;
				}
			}
			if (table.Id == SPAssemblyMetaDataTableId.Param)
			{
				foreach (SPAssemblyMetaDataRow spassemblyMetaDataRow3 in table.Rows)
				{
					short int16Data3 = spassemblyMetaDataRow3.GetInt16Data("Flags");
					if ((int16Data3 & 32) == 32 || (int16Data3 & 64) == 64 || (int16Data3 & 128) == 128 || (int16Data3 & 256) == 256 || (int16Data3 & 512) == 512 || (int16Data3 & 1024) == 1024 || (int16Data3 & 2048) == 2048 || (int16Data3 & 16384) == 16834 || ((int)int16Data3 & 32768) == 32768)
					{
						SPUtility.ThrowSPExceptionWithTraceTag(2424972U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
					}
				}
			}
		}

		// Token: 0x06013E7C RID: 81532 RVA: 0x007B513C File Offset: 0x007B333C
		private void ReadStringsHeap(long metaDataRootStart, SPAssemblyStream astr)
		{
			long num;
			long num2;
			checked
			{
				num = metaDataRootStart + (long)(unchecked((ulong)astr.Offset));
				num2 = num;
				this.stringsHeap = new Dictionary<long, string>();
				while (num2 < num + (long)(unchecked((ulong)astr.Size)))
				{
					uint num3 = 0U;
					string text = this.ReadUTF8String(num2, out num3);
					unchecked
					{
						this.stringsHeap.Add(num2 - num, text);
						num2 += (long)((ulong)(num3 + 1U));
					}
				}
			}
			if (num2 != num + (long)((ulong)astr.Size))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424973U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
			}
		}

		// Token: 0x06013E7D RID: 81533 RVA: 0x007B51B8 File Offset: 0x007B33B8
		private string ReadAsciiStringWithSize(long index, uint size, out uint bytesRead)
		{
			bytesRead = 0U;
			uint num = 0U;
			while (this.m_bytes[(int)(checked((IntPtr)(unchecked(index + (long)((ulong)bytesRead)))))] != 0 && num < size)
			{
				bytesRead += 1U;
				num += 1U;
			}
			byte[] array = new byte[bytesRead];
			Array.Copy(this.m_bytes, index, array, 0L, (long)((ulong)bytesRead));
			return Encoding.ASCII.GetString(array).Trim();
		}

		// Token: 0x06013E7E RID: 81534 RVA: 0x007B5214 File Offset: 0x007B3414
		private string ReadUTF8String(long index, out uint bytesRead)
		{
			bytesRead = 0U;
			while (this.m_bytes[(int)(checked((IntPtr)(unchecked(index + (long)((ulong)bytesRead)))))] != 0)
			{
				bytesRead += 1U;
			}
			byte[] array = new byte[bytesRead];
			Array.Copy(this.m_bytes, index, array, 0L, (long)((ulong)bytesRead));
			return Encoding.UTF8.GetString(array).Trim();
		}

		// Token: 0x06013E7F RID: 81535 RVA: 0x007B5268 File Offset: 0x007B3468
		private uint ReadFourBytesAsUInt(long bytePosition, uint maxValue)
		{
			uint num = (uint)this.m_bytes[(int)(checked((IntPtr)bytePosition))] + (uint)this.m_bytes[(int)(checked((IntPtr)(unchecked(bytePosition + 1L))))] * 256U + (uint)this.m_bytes[(int)(checked((IntPtr)(unchecked(bytePosition + 2L))))] * 65536U + (uint)this.m_bytes[(int)(checked((IntPtr)(unchecked(bytePosition + 3L))))] * 16777216U;
			if (num > maxValue)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424974U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
			}
			return num;
		}

		// Token: 0x06013E80 RID: 81536 RVA: 0x007B52D8 File Offset: 0x007B34D8
		private uint ReadTwoBytesAsUInt(ulong bytePosition, uint maxValue)
		{
			uint num = (uint)this.m_bytes[(int)(checked((IntPtr)bytePosition))] + (uint)this.m_bytes[(int)(checked((IntPtr)(unchecked(bytePosition + 1UL))))] * 256U;
			if (num > maxValue)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424975U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
			}
			return num;
		}

		// Token: 0x06013E81 RID: 81537 RVA: 0x007B5324 File Offset: 0x007B3524
		private byte[] GetBytesAtRange(long from, uint length)
		{
			try
			{
				if (checked(from + (long)(unchecked((ulong)length))) > (long)this.m_bytes.Length)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(2424976U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
				}
			}
			catch (OverflowException)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424977U, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat", new object[0]);
			}
			byte[] array = new byte[length];
			Array.Copy(this.m_bytes, from, array, 0L, (long)((ulong)length));
			return array;
		}

		// Token: 0x0400D0DC RID: 53468
		private byte[] m_bytes;

		// Token: 0x0400D0DD RID: 53469
		private string version;

		// Token: 0x0400D0DE RID: 53470
		private Dictionary<long, string> stringsHeap;

		// Token: 0x0400D0DF RID: 53471
		private List<SPAssemblyMetaDataTable> tables;

		// Token: 0x0400D0E0 RID: 53472
		private Dictionary<string, SPAssemblyMetaDataTable> tablesByName;

		// Token: 0x0400D0E1 RID: 53473
		private List<SPAssemblyParser.SectionHeader> sectionHeaders;

		// Token: 0x0400D0E2 RID: 53474
		private uint numberOfSections;

		// Token: 0x0400D0E3 RID: 53475
		private bool useFourByteStringHeapIndex;

		// Token: 0x0400D0E4 RID: 53476
		private bool useFourByteGuidHeapIndex;

		// Token: 0x0400D0E5 RID: 53477
		private bool useFourByteBlobHeapIndex;

		// Token: 0x02001F84 RID: 8068
		private static class PEFileConstants
		{
			// Token: 0x0400D0E6 RID: 53478
			internal const int PESignatureOffsetLocation = 60;

			// Token: 0x0400D0E7 RID: 53479
			internal const int SizeofCOFFFileHeader = 20;

			// Token: 0x0400D0E8 RID: 53480
			internal const int SizeofOptionalHeaderStandardFields32 = 28;

			// Token: 0x0400D0E9 RID: 53481
			internal const int SizeofOptionalHeaderStandardFields64 = 24;

			// Token: 0x0400D0EA RID: 53482
			internal const int SizeofOptionalHeaderNTAdditionalFields32 = 68;

			// Token: 0x0400D0EB RID: 53483
			internal const int SizeofOptionalHeaderNTAdditionalFields64 = 88;

			// Token: 0x0400D0EC RID: 53484
			internal const int NumberofOptionalHeaderDirectoryEntries = 16;

			// Token: 0x0400D0ED RID: 53485
			internal const int SizeofOptionalHeaderDirectoriesEntries = 128;

			// Token: 0x0400D0EE RID: 53486
			internal const int SizeofSectionHeader = 40;

			// Token: 0x0400D0EF RID: 53487
			internal const int SizeofSectionName = 8;

			// Token: 0x0400D0F0 RID: 53488
			internal const int SizeofResourceDirectory = 16;

			// Token: 0x0400D0F1 RID: 53489
			internal const int SizeofResourceDirectoryEntry = 8;
		}

		// Token: 0x02001F85 RID: 8069
		private static class COR20HeaderConstants
		{
			// Token: 0x0400D0F2 RID: 53490
			internal const int TableDirectoryRelativeVirtualAddressOffset = 112;

			// Token: 0x0400D0F3 RID: 53491
			internal const int TableDirectorySizeOffset = 116;

			// Token: 0x0400D0F4 RID: 53492
			internal const int MetadataDirectoryRelativeVirtualAddressOffset = 8;

			// Token: 0x0400D0F5 RID: 53493
			internal const int MetadataDirectorySizeOffset = 12;
		}

		// Token: 0x02001F86 RID: 8070
		private enum PEMagic : ushort
		{
			// Token: 0x0400D0F7 RID: 53495
			PEMagic32 = 267,
			// Token: 0x0400D0F8 RID: 53496
			PEMagic64 = 523
		}

		// Token: 0x02001F87 RID: 8071
		private struct SectionHeader
		{
			// Token: 0x0400D0F9 RID: 53497
			internal string Name;

			// Token: 0x0400D0FA RID: 53498
			internal uint VirtualSize;

			// Token: 0x0400D0FB RID: 53499
			internal uint VirtualAddress;

			// Token: 0x0400D0FC RID: 53500
			internal uint SizeOfRawData;

			// Token: 0x0400D0FD RID: 53501
			internal uint OffsetToRawData;
		}
	}
}
