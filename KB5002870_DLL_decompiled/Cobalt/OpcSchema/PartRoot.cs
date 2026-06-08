using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.OpcSchema.PartRoot;

namespace Cobalt.OpcSchema;

public class PartRoot : RelationshipSource, IDiagnosticDumpable
{
	private enum ChildId : ulong
	{
		Data = 1uL
	}

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(PartRootSerializationElement),
		1
	} };

	private PartUri _uri;

	private string _contentType = string.Empty;

	private CompressionOption _compressionOption;

	private uint _crc;

	private long _uncompressedDataSize;

	public PartUri Uri
	{
		get
		{
			return _uri;
		}
		set
		{
			_uri = value;
			SetDirty();
		}
	}

	public string ContentType
	{
		get
		{
			return _contentType;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value != string.Empty && !value.Contains('/'))
			{
				throw new ArgumentException("Invalid content type.");
			}
			_contentType = value;
			SetDirty();
		}
	}

	public CompressionOption CompressionOption => _compressionOption;

	public uint Crc => _crc;

	public long UncompressedDataSize => _uncompressedDataSize;

	public FormattedString DiagnosticDumpName => "Part Root";

	public Bytes GetData()
	{
		return GetPartDataRoot().GetBytesForRead();
	}

	public Atom GetDataAsAtom()
	{
		return GetPartDataRoot().GetAtomForRead();
	}

	public Bytes GetCompressedData()
	{
		EncodingType encodingType;
		return GetPartDataRoot().GetEncodedBytesForRead(out encodingType);
	}

	public Atom GetCompressedDataAsAtom()
	{
		EncodingType encodingType;
		return GetPartDataRoot().GetEncodedAtomForRead(out encodingType);
	}

	public void SetData(Bytes uncompressedData)
	{
		ZipCrc32 zipCrc = new ZipCrc32();
		uint uncompressedDataCrc = zipCrc.ComputeChecksum(uncompressedData);
		SetDataInternal(uncompressedData, CompressionOption.NotCompressed, CompressionOption.Normal, uncompressedData.Length, uncompressedDataCrc);
	}

	public void SetData(Bytes uncompressedData, CompressionOption desiredCompression)
	{
		ZipCrc32 zipCrc = new ZipCrc32();
		uint uncompressedDataCrc = zipCrc.ComputeChecksum(uncompressedData);
		SetDataInternal(uncompressedData, CompressionOption.NotCompressed, desiredCompression, uncompressedData.Length, uncompressedDataCrc);
	}

	public void SetCompressedData(Bytes compressedData, CompressionOption currentCompression, long uncompressedDataSize, uint uncompressedDataCrc)
	{
		SetDataInternal(compressedData, currentCompression, currentCompression, uncompressedDataSize, uncompressedDataCrc);
	}

	private void SetDataInternal(Bytes data, CompressionOption currentCompression, CompressionOption desiredCompression, long uncompressedDataSize, uint uncompressedDataCrc)
	{
		EncodingType currentEncodingType = MapToPluggableSchemaCompressionType(currentCompression);
		EncodingType desiredEncodingType = MapToPluggableSchemaCompressionType(desiredCompression);
		TranscodingResult transcodingResult = GetPartDataRoot().SetEncodedStreamData(data, currentEncodingType, desiredEncodingType);
		_compressionOption = MapToOpcCompressionOption(transcodingResult.NewEncodingType);
		_uncompressedDataSize = uncompressedDataSize;
		_crc = uncompressedDataCrc;
		SetDirty();
		if (transcodingResult.PlainEncodingBytesChanged)
		{
			throw new CatastrophicBugException("The uncompressed byte representation of an OPC Part changed. The OPC FDA cannot handle this.");
		}
	}

	public PartRoot()
		: this(ObjectId.New())
	{
	}

	public PartRoot(ObjectId objectId)
		: base(objectId)
	{
	}

	public override string ToString()
	{
		return Uri.ToString();
	}

	public override bool OnIsOkChild(CellGraphNode node)
	{
		if (node is PluggableSchemaRootObjectNode)
		{
			return GetChildObjectWithId(1uL) == null;
		}
		return node is Relationship;
	}

	protected override void OnDerivedLoadNodeState(IEnumerable<SerializationElement> elements)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			if (!(elements.FirstOrDefault() is PartRootSerializationElement partRootSerializationElement))
			{
				throw new ErrorExceptionTag(23660418u, ErrorValue.FdaSchemaInvalid);
			}
			Uri = PartUri.Create(partRootSerializationElement.Uri);
			ContentType = partRootSerializationElement.ContentType;
			_compressionOption = partRootSerializationElement.CompressionOption;
			_crc = partRootSerializationElement.Crc;
			_uncompressedDataSize = checked((long)partRootSerializationElement.UncompressedDataSize);
		}
	}

	protected override void OnDerivedSave(SerializationWriter serializationWriter)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			PartRootSerializationElement partRootSerializationElement = new PartRootSerializationElement();
			partRootSerializationElement.Uri = Uri.ToString();
			partRootSerializationElement.ContentType = ContentType;
			partRootSerializationElement.CompressionOption = _compressionOption;
			partRootSerializationElement.Crc = Crc;
			partRootSerializationElement.UncompressedDataSize = checked((ulong)UncompressedDataSize);
			PartRootSerializationElement element = partRootSerializationElement;
			serializationWriter.Write(element);
		}
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("OPC Type", "PartRoot");
		diagnosticDumpTable.AddRow("ObjectId", base.ObjectId);
		diagnosticDumpTable.AddRow("URI", Uri.ToString());
		diagnosticDumpTable.AddRow("Content Type", ContentType);
		diagnosticDumpTable.AddRow("Compression Option", _compressionOption);
		diagnosticDumpTable.AddRow("CRC", Crc);
		diagnosticDumpTable.AddRow("Uncompressed Data Size", UncompressedDataSize);
		return diagnosticDumpTable;
	}

	private PluggableSchemaRootObjectNode GetPartDataRoot()
	{
		ObjectNode childObjectWithId = GetChildObjectWithId(1uL);
		PluggableSchemaRootObjectNode pluggableSchemaRootObjectNode;
		if (childObjectWithId == null)
		{
			pluggableSchemaRootObjectNode = new PluggableSchemaRootObjectNode(ObjectId.New());
			pluggableSchemaRootObjectNode.SetSchema(PluggableSchemaId.SimpleBlob);
			AddChild(pluggableSchemaRootObjectNode, 1uL);
		}
		else
		{
			pluggableSchemaRootObjectNode = childObjectWithId as PluggableSchemaRootObjectNode;
			if (pluggableSchemaRootObjectNode == null)
			{
				throw new ErrorExceptionTag(23660419u, ErrorValue.FdaSchemaInvalid);
			}
		}
		return pluggableSchemaRootObjectNode;
	}

	private CompressionOption MapToOpcCompressionOption(EncodingType encodingType)
	{
		return (CompressionOption)encodingType;
	}

	private EncodingType MapToPluggableSchemaCompressionType(CompressionOption compressionOption)
	{
		return (EncodingType)compressionOption;
	}
}
