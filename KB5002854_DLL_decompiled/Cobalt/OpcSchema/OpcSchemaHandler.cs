using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.OpcSchema;

public class OpcSchemaHandler : PluggableSchemaHandler
{
	private static readonly ClassIdTable OpcClassIdTable = new ClassIdTable
	{
		{
			typeof(PackageRoot),
			1uL
		},
		{
			typeof(PartRoot),
			2uL
		},
		{
			typeof(InternalRelationship),
			3uL
		},
		{
			typeof(ExternalRelationship),
			4uL
		},
		{
			typeof(PluggableSchemaRootObjectNode),
			5uL
		}
	};

	private OpcZipWriter _opcZipWriter;

	private BytesFromOpcZipReader _bytesFromOpcZipReader;

	public override ClassIdTable OnDefineChildClassIdTable => OpcClassIdTable;

	public PackageRoot PackageRoot
	{
		get
		{
			PackageRoot packageRoot = base.SchemaRootObjectNode.Children.OfType<PackageRoot>().FirstOrDefault();
			if (packageRoot == null)
			{
				packageRoot = new PackageRoot();
				base.SchemaRootObjectNode.AddChild(packageRoot, 0uL);
			}
			return packageRoot;
		}
	}

	public OpcSchemaHandler(PluggableSchemaRootObjectNode schemaRootObjectNode)
		: base(schemaRootObjectNode)
	{
	}

	public override void OnLoadHandlerData(IEnumerable<SerializationElement> elements)
	{
	}

	public override void OnSaveHandlerData(SerializationWriter serializationWriter)
	{
	}

	public override Bytes GetBytesForRead()
	{
		if (_bytesFromOpcZipReader != null)
		{
			return _bytesFromOpcZipReader;
		}
		_bytesFromOpcZipReader = new BytesFromOpcZipReader(new OpcZipReader(PackageRoot));
		return _bytesFromOpcZipReader;
	}

	public override Bytes GetEncodedBytesForRead(out EncodingType encodingType)
	{
		encodingType = EncodingType.Plain;
		return GetBytesForRead();
	}

	private void SetStreamDataInternal(Bytes data)
	{
		if (_opcZipWriter == null)
		{
			_opcZipWriter = new OpcZipWriter(PackageRoot);
		}
		_opcZipWriter.SetData(data);
	}

	public override TranscodingResult SetEncodedStreamData(Bytes data, EncodingType currentEncodingType, EncodingType desiredEncodingType)
	{
		if (currentEncodingType != EncodingType.Plain)
		{
			throw new InvalidOperationException("Cannot read a \"compressed\" OPC Package. OPC Packages are not compressed; their constituent files/parts may be compressed.");
		}
		SetStreamDataInternal(data);
		return new TranscodingResult
		{
			NewEncodingType = EncodingType.Plain,
			PlainEncodingBytesChanged = true
		};
	}

	public override void EnsureValidBeforeCommit()
	{
	}

	public override AnalysisResult AnalyzeStreamData(Bytes data)
	{
		byte[] array = new byte[4] { 80, 75, 3, 4 };
		byte[] array2 = new byte[array.Length];
		BinaryReader binaryReader = new BinaryReader(new StreamFromBytes(data));
		int num = binaryReader.Read(array2, 0, array.Length);
		if (num < array2.Length)
		{
			return AnalysisResult.No;
		}
		for (int i = 0; i < array2.Length; i = checked(i + 1))
		{
			if (array2[i] != array[i])
			{
				return AnalysisResult.No;
			}
		}
		return AnalysisResult.Probably;
	}
}
