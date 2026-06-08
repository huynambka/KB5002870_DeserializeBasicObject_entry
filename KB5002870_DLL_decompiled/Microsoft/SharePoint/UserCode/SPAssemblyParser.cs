using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

internal class SPAssemblyParser
{
	private static class PEFileConstants
	{
		internal const int PESignatureOffsetLocation = 60;

		internal const int SizeofCOFFFileHeader = 20;

		internal const int SizeofOptionalHeaderStandardFields32 = 28;

		internal const int SizeofOptionalHeaderStandardFields64 = 24;

		internal const int SizeofOptionalHeaderNTAdditionalFields32 = 68;

		internal const int SizeofOptionalHeaderNTAdditionalFields64 = 88;

		internal const int NumberofOptionalHeaderDirectoryEntries = 16;

		internal const int SizeofOptionalHeaderDirectoriesEntries = 128;

		internal const int SizeofSectionHeader = 40;

		internal const int SizeofSectionName = 8;

		internal const int SizeofResourceDirectory = 16;

		internal const int SizeofResourceDirectoryEntry = 8;
	}

	private static class COR20HeaderConstants
	{
		internal const int TableDirectoryRelativeVirtualAddressOffset = 112;

		internal const int TableDirectorySizeOffset = 116;

		internal const int MetadataDirectoryRelativeVirtualAddressOffset = 8;

		internal const int MetadataDirectorySizeOffset = 12;
	}

	private enum PEMagic : ushort
	{
		PEMagic32 = 267,
		PEMagic64 = 523
	}

	private struct SectionHeader
	{
		internal string Name;

		internal uint VirtualSize;

		internal uint VirtualAddress;

		internal uint SizeOfRawData;

		internal uint OffsetToRawData;
	}

	private byte[] m_bytes;

	private string version;

	private Dictionary<long, string> stringsHeap;

	private List<SPAssemblyMetaDataTable> tables;

	private Dictionary<string, SPAssemblyMetaDataTable> tablesByName;

	private List<SectionHeader> sectionHeaders;

	private uint numberOfSections;

	private bool useFourByteStringHeapIndex;

	private bool useFourByteGuidHeapIndex;

	private bool useFourByteBlobHeapIndex;

	internal bool UseFourByteStringHeapIndex => useFourByteStringHeapIndex;

	internal bool UseFourByteGuidHeapIndex => useFourByteGuidHeapIndex;

	internal bool UseFourByteBlobHeapIndex => useFourByteBlobHeapIndex;

	internal IList<SPAssemblyMetaDataTable> Tables => tables;

	internal IDictionary<long, string> StringsHeap => stringsHeap;

	internal string Version => version;

	public byte[] GetAssemblyBytes()
	{
		return m_bytes;
	}

	public void SetAssemblyBytes(byte[] bytes)
	{
		m_bytes = bytes;
	}

	public SPAssemblyMetaDataTable GetTable(string name)
	{
		if (tablesByName == null)
		{
			tablesByName = new Dictionary<string, SPAssemblyMetaDataTable>();
			foreach (SPAssemblyMetaDataTable table in tables)
			{
				tablesByName.Add(table.Name, table);
			}
		}
		if (tablesByName.ContainsKey(name))
		{
			return tablesByName[name];
		}
		return null;
	}

	private void InitializeTables()
	{
		SPAssemblyMetaDataTable sPAssemblyMetaDataTable = null;
		tables = new List<SPAssemblyMetaDataTable>();
		sPAssemblyMetaDataTable = AddTable("Module", SPAssemblyMetaDataTableId.Module);
		sPAssemblyMetaDataTable.AddColumn("Generation", SPAssemblyMetaDataColumnType.TwoByteReservedShouldBe0);
		sPAssemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("Mvid", SPAssemblyMetaDataColumnType.GuidHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("EncId", SPAssemblyMetaDataColumnType.GuidHeapIndexReservedShouldBe0);
		sPAssemblyMetaDataTable.AddColumn("EncBaseId", SPAssemblyMetaDataColumnType.GuidHeapIndexReservedShouldBe0);
		sPAssemblyMetaDataTable = AddTable("TypeRef", SPAssemblyMetaDataTableId.TypeRef);
		sPAssemblyMetaDataTable.AddColumn("ResolutionScope", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.ResolutionScope);
		sPAssemblyMetaDataTable.AddColumn("TypeName", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("TypeNamespace", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable = AddTable("TypeDef", SPAssemblyMetaDataTableId.TypeDef);
		sPAssemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.FourByteFlags);
		sPAssemblyMetaDataTable.AddColumn("TypeName", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("TypeNamespace", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("Extends", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.TypeDefOrRef);
		sPAssemblyMetaDataTable.AddColumn("FieldList", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.Field);
		sPAssemblyMetaDataTable.AddColumn("MethodList", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.MethodDef);
		sPAssemblyMetaDataTable = AddTable("FieldPtr", SPAssemblyMetaDataTableId.FieldPtr);
		sPAssemblyMetaDataTable = AddTable("Field", SPAssemblyMetaDataTableId.Field);
		sPAssemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.TwoByteFlags);
		sPAssemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("Signature", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable = AddTable("MethodPtr", SPAssemblyMetaDataTableId.MethodPtr);
		sPAssemblyMetaDataTable = AddTable("MethodDef", SPAssemblyMetaDataTableId.MethodDef);
		sPAssemblyMetaDataTable.AddColumn("RVA", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable.AddColumn("ImplFlags", SPAssemblyMetaDataColumnType.TwoByteFlags);
		sPAssemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.TwoByteFlags);
		sPAssemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("Signature", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("ParamList", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.Param);
		sPAssemblyMetaDataTable = AddTable("ParamPtr", SPAssemblyMetaDataTableId.ParamPtr);
		sPAssemblyMetaDataTable = AddTable("Param", SPAssemblyMetaDataTableId.Param);
		sPAssemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.TwoByteFlags);
		sPAssemblyMetaDataTable.AddColumn("Sequence", SPAssemblyMetaDataColumnType.TwoByteConstant);
		sPAssemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable = AddTable("InterfaceImpl", SPAssemblyMetaDataTableId.InterfaceImpl);
		sPAssemblyMetaDataTable.AddColumn("Class", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
		sPAssemblyMetaDataTable.AddColumn("Interface", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.TypeDefOrRef);
		sPAssemblyMetaDataTable = AddTable("MemberRef", SPAssemblyMetaDataTableId.MemberRef);
		sPAssemblyMetaDataTable.AddColumn("Class", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.MemberRefParent);
		sPAssemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("Signature", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable = AddTable("Constant", SPAssemblyMetaDataTableId.Constant);
		sPAssemblyMetaDataTable.AddColumn("Type", SPAssemblyMetaDataColumnType.OneByteConstantOneBytePadding);
		sPAssemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.HasConstant);
		sPAssemblyMetaDataTable.AddColumn("Value", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable = AddTable("CustomAttribute", SPAssemblyMetaDataTableId.CustomAttribute);
		sPAssemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.HasCustomAttribute);
		sPAssemblyMetaDataTable.AddColumn("Type", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.CustomAttributeType);
		sPAssemblyMetaDataTable.AddColumn("Value", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable = AddTable("FieldMarshal", SPAssemblyMetaDataTableId.FieldMarshal);
		sPAssemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.HasFieldMarshall);
		sPAssemblyMetaDataTable.AddColumn("NativeType", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable = AddTable("DeclSecurity", SPAssemblyMetaDataTableId.DeclSecurity);
		sPAssemblyMetaDataTable.AddColumn("Action", SPAssemblyMetaDataColumnType.TwoByteConstant);
		sPAssemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.HasDeclSecurity);
		sPAssemblyMetaDataTable.AddColumn("PermissionSet", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable = AddTable("ClassLayout", SPAssemblyMetaDataTableId.ClassLayout);
		sPAssemblyMetaDataTable.AddColumn("PackingSize", SPAssemblyMetaDataColumnType.TwoByteConstant);
		sPAssemblyMetaDataTable.AddColumn("ClassSize", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
		sPAssemblyMetaDataTable = AddTable("FieldLayout", SPAssemblyMetaDataTableId.FieldLayout);
		sPAssemblyMetaDataTable.AddColumn("Offset", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable.AddColumn("Field", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.Field);
		sPAssemblyMetaDataTable = AddTable("StandAloneSig", SPAssemblyMetaDataTableId.StandAloneSig);
		sPAssemblyMetaDataTable.AddColumn("Signature", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable = AddTable("EventMap", SPAssemblyMetaDataTableId.EventMap);
		sPAssemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
		sPAssemblyMetaDataTable.AddColumn("EventList", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.Event);
		sPAssemblyMetaDataTable = AddTable("EventPtr", SPAssemblyMetaDataTableId.EventPtr);
		sPAssemblyMetaDataTable = AddTable("Event", SPAssemblyMetaDataTableId.Event);
		sPAssemblyMetaDataTable.AddColumn("EventFlags", SPAssemblyMetaDataColumnType.TwoByteFlags);
		sPAssemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("EventType", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.TypeDefOrRef);
		sPAssemblyMetaDataTable = AddTable("PropertyMap", SPAssemblyMetaDataTableId.PropertyMap);
		sPAssemblyMetaDataTable.AddColumn("Parent", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
		sPAssemblyMetaDataTable.AddColumn("PropertyList", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.Property);
		sPAssemblyMetaDataTable = AddTable("PropertyPtr", SPAssemblyMetaDataTableId.PropertyPtr);
		sPAssemblyMetaDataTable = AddTable("Property", SPAssemblyMetaDataTableId.Property);
		sPAssemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.TwoByteFlags);
		sPAssemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("Type", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable = AddTable("MethodSemantics", SPAssemblyMetaDataTableId.MethodSemantics);
		sPAssemblyMetaDataTable.AddColumn("Semantics", SPAssemblyMetaDataColumnType.TwoByteFlags);
		sPAssemblyMetaDataTable.AddColumn("Method", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.MethodDef);
		sPAssemblyMetaDataTable.AddColumn("Association", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.HasSemantics);
		sPAssemblyMetaDataTable = AddTable("MethodImpl", SPAssemblyMetaDataTableId.MethodImpl);
		sPAssemblyMetaDataTable.AddColumn("Class", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
		sPAssemblyMetaDataTable.AddColumn("MethodBody", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.MethodDefOrRef);
		sPAssemblyMetaDataTable.AddColumn("MethodDeclaration", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.MethodDefOrRef);
		sPAssemblyMetaDataTable = AddTable("ModuleRef", SPAssemblyMetaDataTableId.ModuleRef);
		sPAssemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable = AddTable("TypeSpec", SPAssemblyMetaDataTableId.TypeSpec);
		sPAssemblyMetaDataTable.AddColumn("Signature", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable = AddTable("ImplMap", SPAssemblyMetaDataTableId.ImplMap);
		sPAssemblyMetaDataTable.AddColumn("MappingFlags", SPAssemblyMetaDataColumnType.TwoByteFlags);
		sPAssemblyMetaDataTable.AddColumn("MemberForwarded", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.MemberForwarded);
		sPAssemblyMetaDataTable.AddColumn("ImportName", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("ImportScope", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.ModuleRef);
		sPAssemblyMetaDataTable = AddTable("FieldRVA", SPAssemblyMetaDataTableId.FieldRVA);
		sPAssemblyMetaDataTable.AddColumn("RVA", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable.AddColumn("Field", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.Field);
		sPAssemblyMetaDataTable = AddTable("ENCLog", SPAssemblyMetaDataTableId.ENCLog);
		sPAssemblyMetaDataTable = AddTable("ENCMap", SPAssemblyMetaDataTableId.ENCMap);
		sPAssemblyMetaDataTable = AddTable("Assembly", SPAssemblyMetaDataTableId.Assembly);
		sPAssemblyMetaDataTable.AddColumn("HashAlgId", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable.AddColumn("MajorVersion", SPAssemblyMetaDataColumnType.Int32);
		sPAssemblyMetaDataTable.AddColumn("MinorVersion", SPAssemblyMetaDataColumnType.Int32);
		sPAssemblyMetaDataTable.AddColumn("BuildNumber", SPAssemblyMetaDataColumnType.Int32);
		sPAssemblyMetaDataTable.AddColumn("RevisionNumber", SPAssemblyMetaDataColumnType.Int32);
		sPAssemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.FourByteFlags);
		sPAssemblyMetaDataTable.AddColumn("PublicKey", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("Culture", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable = AddTable("AssemblyProcessor", SPAssemblyMetaDataTableId.AssemblyProcessor);
		sPAssemblyMetaDataTable.AddColumn("Processor", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable = AddTable("AssemblyOS", SPAssemblyMetaDataTableId.AssemblyOS);
		sPAssemblyMetaDataTable.AddColumn("OSPlatformId", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable.AddColumn("OSMajorVersion", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable.AddColumn("OSMinorVersion", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable = AddTable("AssemblyRef", SPAssemblyMetaDataTableId.AssemblyRef);
		sPAssemblyMetaDataTable.AddColumn("MajorVersion", SPAssemblyMetaDataColumnType.Int32);
		sPAssemblyMetaDataTable.AddColumn("MinorVersion", SPAssemblyMetaDataColumnType.Int32);
		sPAssemblyMetaDataTable.AddColumn("BuildNumber", SPAssemblyMetaDataColumnType.Int32);
		sPAssemblyMetaDataTable.AddColumn("RevisionNumber", SPAssemblyMetaDataColumnType.Int32);
		sPAssemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.FourByteFlags);
		sPAssemblyMetaDataTable.AddColumn("PublicKeyOrToken", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("Culture", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("HashValue", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable = AddTable("AssemblyRefProcessor", SPAssemblyMetaDataTableId.AssemblyRefProcessor);
		sPAssemblyMetaDataTable.AddColumn("Processor", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable.AddColumn("AssemblyRef", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.AssemblyRef);
		sPAssemblyMetaDataTable = AddTable("AssemblyRefOS", SPAssemblyMetaDataTableId.AssemblyRefOS);
		sPAssemblyMetaDataTable.AddColumn("OSPlatformId", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable.AddColumn("OSMajorVersion", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable.AddColumn("OSMinorVersion", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable.AddColumn("AssemblyRef", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.AssemblyRef);
		sPAssemblyMetaDataTable = AddTable("File", SPAssemblyMetaDataTableId.File);
		sPAssemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.FourByteFlags);
		sPAssemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("HashValue", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable = AddTable("ExportedType", SPAssemblyMetaDataTableId.ExportedType);
		sPAssemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.FourByteFlags);
		sPAssemblyMetaDataTable.AddColumn("TypeDefId", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable.AddColumn("TypeName", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("TypeNamespace", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("Implementation", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.Implementation);
		sPAssemblyMetaDataTable = AddTable("ManifestResource", SPAssemblyMetaDataTableId.ManifestResource);
		sPAssemblyMetaDataTable.AddColumn("Offset", SPAssemblyMetaDataColumnType.FourByteConstant);
		sPAssemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.FourByteFlags);
		sPAssemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable.AddColumn("Implementation", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.Implementation);
		sPAssemblyMetaDataTable = AddTable("NestedClass", SPAssemblyMetaDataTableId.NestedClass);
		sPAssemblyMetaDataTable.AddColumn("NestedClass", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
		sPAssemblyMetaDataTable.AddColumn("EnclosingClass", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.TypeDef);
		sPAssemblyMetaDataTable = AddTable("GenericParam", SPAssemblyMetaDataTableId.GenericParam);
		sPAssemblyMetaDataTable.AddColumn("Number", SPAssemblyMetaDataColumnType.TwoByteConstant);
		sPAssemblyMetaDataTable.AddColumn("Flags", SPAssemblyMetaDataColumnType.TwoByteFlags);
		sPAssemblyMetaDataTable.AddColumn("Owner", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.TypeOrMethodDef);
		sPAssemblyMetaDataTable.AddColumn("Name", SPAssemblyMetaDataColumnType.StringHeapIndex);
		sPAssemblyMetaDataTable = AddTable("MethodSpec", SPAssemblyMetaDataTableId.MethodSpec);
		sPAssemblyMetaDataTable.AddColumn("Method", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.MethodDefOrRef);
		sPAssemblyMetaDataTable.AddColumn("Instantiation", SPAssemblyMetaDataColumnType.BlobHeapIndex);
		sPAssemblyMetaDataTable = AddTable("GenericParamConstraint", SPAssemblyMetaDataTableId.GenericParamConstraint);
		sPAssemblyMetaDataTable.AddColumn("Owner", SPAssemblyMetaDataColumnType.TableIndex, SPAssemblyMetaDataTableId.GenericParam);
		sPAssemblyMetaDataTable.AddColumn("Constraint", SPAssemblyMetaDataColumnType.CodedTableIndex, SPCodedIndexType.TypeDefOrRef);
	}

	private SPAssemblyMetaDataTable AddTable(string name, SPAssemblyMetaDataTableId id)
	{
		SPAssemblyMetaDataTable sPAssemblyMetaDataTable = new SPAssemblyMetaDataTable(this, id);
		sPAssemblyMetaDataTable.Name = name;
		tables.Add(sPAssemblyMetaDataTable);
		return sPAssemblyMetaDataTable;
	}

	private void ReadSectionHeaders(uint sectionHeaderOffset)
	{
		sectionHeaders = new List<SectionHeader>();
		for (uint num = 0u; num < numberOfSections; num++)
		{
			uint bytesRead;
			SectionHeader item = new SectionHeader
			{
				Name = ReadAsciiStringWithSize(sectionHeaderOffset, 8u, out bytesRead)
			};
			sectionHeaderOffset += 8;
			item.VirtualSize = ReadFourBytesAsUInt(sectionHeaderOffset, uint.MaxValue);
			sectionHeaderOffset += 4;
			item.VirtualAddress = ReadFourBytesAsUInt(sectionHeaderOffset, uint.MaxValue);
			sectionHeaderOffset += 4;
			item.SizeOfRawData = ReadFourBytesAsUInt(sectionHeaderOffset, (uint)m_bytes.Length);
			sectionHeaderOffset += 4;
			item.OffsetToRawData = ReadFourBytesAsUInt(sectionHeaderOffset, (uint)m_bytes.Length);
			sectionHeaderOffset += 20;
			sectionHeaders.Add(item);
		}
	}

	private uint GetOffsetInFileFromRelativeVirtualAddress(uint directoryRelativeVirtualAddress, uint directorySize)
	{
		uint num = 0u;
		for (int i = 0; i < numberOfSections; i++)
		{
			SectionHeader sectionHeader = sectionHeaders[i];
			checked
			{
				if (sectionHeader.VirtualAddress <= directoryRelativeVirtualAddress && directoryRelativeVirtualAddress < sectionHeader.VirtualAddress + sectionHeader.VirtualSize)
				{
					uint num2 = directoryRelativeVirtualAddress - sectionHeader.VirtualAddress;
					if (directorySize > sectionHeader.VirtualSize - num2)
					{
						SPUtility.ThrowSPExceptionWithTraceTag(2424931u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
					}
					num = sectionHeader.OffsetToRawData + num2;
					break;
				}
			}
		}
		if (num == 0)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2424960u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
		}
		return num;
	}

	private void EnsureBytesAtPosition(uint position, byte[] byteSequence)
	{
		if (m_bytes[position] != byteSequence[0])
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2424961u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
		}
		bool flag = true;
		for (int i = 0; i < byteSequence.Length; i++)
		{
			if (!flag)
			{
				break;
			}
			if (byteSequence[i] != m_bytes[position + i])
			{
				flag = false;
			}
		}
		if (!flag)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2424962u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
		}
	}

	public void Parse()
	{
		InitializeTables();
		uint num = 0u;
		uint num2 = (uint)m_bytes.Length;
		uint num3 = ReadTwoBytesAsUInt(60uL, num2);
		num += num3;
		byte[] byteSequence = new byte[4] { 80, 69, 0, 0 };
		EnsureBytesAtPosition(num, byteSequence);
		num += 4;
		numberOfSections = ReadTwoBytesAsUInt(num + 2, num2 / 40);
		num += 20;
		switch ((PEMagic)(ushort)ReadTwoBytesAsUInt(num, 523u))
		{
		case PEMagic.PEMagic32:
			num += 96;
			break;
		case PEMagic.PEMagic64:
			num += 112;
			break;
		default:
			SPUtility.ThrowSPExceptionWithTraceTag(2424963u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
			break;
		}
		uint directoryRelativeVirtualAddress = ReadFourBytesAsUInt(num + 112, uint.MaxValue);
		uint directorySize = ReadFourBytesAsUInt(num + 116, num2);
		num += 128;
		ReadSectionHeaders(num);
		uint offsetInFileFromRelativeVirtualAddress = GetOffsetInFileFromRelativeVirtualAddress(directoryRelativeVirtualAddress, directorySize);
		uint directoryRelativeVirtualAddress2 = ReadFourBytesAsUInt(offsetInFileFromRelativeVirtualAddress + 8, uint.MaxValue);
		uint directorySize2 = ReadFourBytesAsUInt(offsetInFileFromRelativeVirtualAddress + 12, num2);
		uint offsetInFileFromRelativeVirtualAddress2 = GetOffsetInFileFromRelativeVirtualAddress(directoryRelativeVirtualAddress2, directorySize2);
		byte[] array = new byte[12]
		{
			66, 83, 74, 66, 1, 0, 1, 0, 0, 0,
			0, 0
		};
		EnsureBytesAtPosition(offsetInFileFromRelativeVirtualAddress2, array);
		uint num4 = offsetInFileFromRelativeVirtualAddress2;
		num4 += (uint)array.Length;
		uint num5 = ReadFourBytesAsUInt(num4, 200u);
		num4 += 4;
		byte[] bytesAtRange = GetBytesAtRange(num4, num5);
		num4 += num5;
		version = Encoding.UTF8.GetString(bytesAtRange).Trim();
		if (num4 % 4 != 0)
		{
			num4 += 4 - num4 % 4;
		}
		num4 += 2;
		uint num6 = ReadTwoBytesAsUInt(num4, 5u);
		num4 += 2;
		for (uint num7 = 0u; num7 < num6; num7++)
		{
			SPAssemblyStream sPAssemblyStream = new SPAssemblyStream();
			sPAssemblyStream.Offset = ReadFourBytesAsUInt(num4, num2);
			num4 += 4;
			sPAssemblyStream.Size = ReadFourBytesAsUInt(num4, num2);
			num4 += 4;
			uint bytesRead = 0u;
			sPAssemblyStream.Name = ReadAsciiStringWithSize(num4, 32u, out bytesRead);
			num4 += bytesRead;
			num4 += 4 - num4 % 4;
			switch (sPAssemblyStream.Name)
			{
			case "#~":
				ReadTables(offsetInFileFromRelativeVirtualAddress2, sPAssemblyStream);
				break;
			case "#Strings":
				ReadStringsHeap(offsetInFileFromRelativeVirtualAddress2, sPAssemblyStream);
				break;
			}
		}
	}

	private void ReadTables(long metaDataRootStart, SPAssemblyStream astr)
	{
		long num = checked(metaDataRootStart + astr.Offset);
		long num2 = num;
		if (m_bytes[num2] != 0 || m_bytes[num2 + 1] != 0 || m_bytes[num2 + 2] != 0 || m_bytes[num2 + 3] != 0)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2424964u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
		}
		num2 += 4;
		if (m_bytes[num2] != 2 && m_bytes[num2] != 1)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2424965u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
		}
		num2++;
		if (m_bytes[num2] != 0)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2424966u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
		}
		num2++;
		byte b = m_bytes[num2];
		if ((b & 1) == 1)
		{
			useFourByteStringHeapIndex = true;
		}
		if ((b & 2) == 2)
		{
			useFourByteGuidHeapIndex = true;
		}
		if ((b & 4) == 4)
		{
			useFourByteBlobHeapIndex = true;
		}
		num2++;
		num2++;
		byte[] bytesAtRange = GetBytesAtRange(num2, 8u);
		uint num3 = 0u;
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				int num4 = i * 8 + j;
				bool flag = (bytesAtRange[i] & 1) == 1;
				if (flag)
				{
					num3++;
				}
				if (num4 < tables.Count && !flag)
				{
					tables[num4].IsValid = false;
				}
				bytesAtRange[i] >>= 1;
			}
		}
		num2 += 8;
		byte[] bytesAtRange2 = GetBytesAtRange(num2, 8u);
		for (int k = 0; k < 8; k++)
		{
			for (int l = 0; l < 8; l++)
			{
				int num5 = k * 8 + l;
				bool flag2 = (bytesAtRange2[k] & 1) == 1;
				if (num5 < tables.Count && !flag2)
				{
					tables[num5].IsSorted = false;
				}
				bytesAtRange2[k] <<= 1;
			}
		}
		num2 += 8;
		int m = 0;
		for (uint num6 = 0u; num6 < num3; num6++)
		{
			if (m >= tables.Count)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424967u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
			}
			for (; !tables[m].IsValid; m++)
			{
			}
			if (m >= tables.Count)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424968u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
			}
			tables[m].RowCount = ReadFourBytesAsUInt(num2, (uint)m_bytes.Length / 2u);
			m++;
			num2 += 4;
		}
		int count = tables.Count;
		for (int n = 0; n < count; n++)
		{
			SPAssemblyMetaDataTable sPAssemblyMetaDataTable = tables[n];
			if (sPAssemblyMetaDataTable.IsValid)
			{
				if (sPAssemblyMetaDataTable.Columns.Count == 0)
				{
					throw new InvalidOperationException("ReadingUndefinedTable");
				}
				for (uint num7 = 0u; num7 < sPAssemblyMetaDataTable.RowCount; num7++)
				{
					SPAssemblyMetaDataRow sPAssemblyMetaDataRow = sPAssemblyMetaDataTable.AddRow();
					int num8 = 0;
					foreach (SPAssemblyMetaDataColumn column in sPAssemblyMetaDataTable.Columns)
					{
						uint byteSize = (uint)column.ByteSize;
						byte[] bytesAtRange3 = GetBytesAtRange(num2, byteSize);
						sPAssemblyMetaDataRow.SetData(num8, column.GetDataValue(bytesAtRange3));
						num2 += byteSize;
						num8++;
					}
				}
			}
			ValidateTable(sPAssemblyMetaDataTable);
			if (sPAssemblyMetaDataTable.RowCount != sPAssemblyMetaDataTable.Rows.Count)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424969u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
			}
		}
	}

	private static void ValidateTable(SPAssemblyMetaDataTable table)
	{
		if (table.Id == SPAssemblyMetaDataTableId.Field)
		{
			foreach (SPAssemblyMetaDataRow row in table.Rows)
			{
				short int16Data = row.GetInt16Data("Flags");
				if ((int16Data & 0x4000) == 16384 || (int16Data & 8) == 8)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(2424970u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
				}
			}
			return;
		}
		if (table.Id == SPAssemblyMetaDataTableId.MethodDef)
		{
			foreach (SPAssemblyMetaDataRow row2 in table.Rows)
			{
				short int16Data2 = row2.GetInt16Data("ImplFlags");
				if ((int16Data2 & 0x100) == 256 || (int16Data2 & 0x200) == 512 || (int16Data2 & 0x400) == 1024 || (int16Data2 & 0x800) == 2048)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(2424971u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
				}
			}
			return;
		}
		if (table.Id != SPAssemblyMetaDataTableId.Param)
		{
			return;
		}
		foreach (SPAssemblyMetaDataRow row3 in table.Rows)
		{
			short int16Data3 = row3.GetInt16Data("Flags");
			if ((int16Data3 & 0x20) == 32 || (int16Data3 & 0x40) == 64 || (int16Data3 & 0x80) == 128 || (int16Data3 & 0x100) == 256 || (int16Data3 & 0x200) == 512 || (int16Data3 & 0x400) == 1024 || (int16Data3 & 0x800) == 2048 || (int16Data3 & 0x4000) == 16834 || (int16Data3 & 0x8000) == 32768)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424972u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
			}
		}
	}

	private void ReadStringsHeap(long metaDataRootStart, SPAssemblyStream astr)
	{
		long num = checked(metaDataRootStart + astr.Offset);
		long num2 = num;
		stringsHeap = new Dictionary<long, string>();
		uint bytesRead;
		for (; num2 < checked(num + astr.Size); num2 += bytesRead + 1)
		{
			bytesRead = 0u;
			string value = ReadUTF8String(num2, out bytesRead);
			stringsHeap.Add(num2 - num, value);
		}
		if (num2 != num + astr.Size)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2424973u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
		}
	}

	private string ReadAsciiStringWithSize(long index, uint size, out uint bytesRead)
	{
		bytesRead = 0u;
		uint num = 0u;
		while (m_bytes[index + bytesRead] != 0 && num < size)
		{
			bytesRead++;
			num++;
		}
		byte[] array = new byte[bytesRead];
		Array.Copy(m_bytes, index, array, 0L, bytesRead);
		return Encoding.ASCII.GetString(array).Trim();
	}

	private string ReadUTF8String(long index, out uint bytesRead)
	{
		bytesRead = 0u;
		while (m_bytes[index + bytesRead] != 0)
		{
			bytesRead++;
		}
		byte[] array = new byte[bytesRead];
		Array.Copy(m_bytes, index, array, 0L, bytesRead);
		return Encoding.UTF8.GetString(array).Trim();
	}

	private uint ReadFourBytesAsUInt(long bytePosition, uint maxValue)
	{
		uint num = (uint)(m_bytes[bytePosition] + m_bytes[bytePosition + 1] * 256 + m_bytes[bytePosition + 2] * 65536 + m_bytes[bytePosition + 3] * 16777216);
		if (num > maxValue)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2424974u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
		}
		return num;
	}

	private uint ReadTwoBytesAsUInt(ulong bytePosition, uint maxValue)
	{
		uint num = (uint)(m_bytes[bytePosition] + m_bytes[bytePosition + 1] * 256);
		if (num > maxValue)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2424975u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
		}
		return num;
	}

	private byte[] GetBytesAtRange(long from, uint length)
	{
		try
		{
			if (checked(from + length) > m_bytes.Length)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2424976u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
			}
		}
		catch (OverflowException)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2424977u, ULSCat.msoulscat_WSS_General, "InvalidAssemblyFormat");
		}
		byte[] array = new byte[length];
		Array.Copy(m_bytes, from, array, 0L, length);
		return array;
	}
}
