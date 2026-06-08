using System;
using System.Collections.Generic;
using System.IO;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.PackagingFda.Package;

namespace Cobalt;

public sealed class PackageReader : IDisposable
{
	private CobaltStream _stream;

	private StreamObjectParser _parserForDataElements;

	public bool IsPackage { get; private set; }

	public PackageMetadata Metadata { get; private set; }

	public PackageReader(ByteData data, bool okIfNotPackage)
	{
		try
		{
			using DisposalHolder<CobaltStream> disposalHolder = new DisposalHolder<CobaltStream>(data.GetAsStream());
			PackagingFormat.SkipHybridHeader(disposalHolder);
			CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(disposalHolder);
			ArrayGuid cellSchemaId = ArrayGuid.Empty;
			DataElementId storageIndexId = DataElementId.Nil;
			if (!cobaltBinaryReader.IsMoreDataAvailable(Math.Min(16, 16)) || cobaltBinaryReader.ReadGuid() != PackagingFormat.FileFormatTypeGuid)
			{
				if (!okIfNotPackage)
				{
					throw new ErrorExceptionTag(24478616u, ErrorValue.PackagingFdaFormatInvalid);
				}
				return;
			}
			ArrayGuid fileId = cobaltBinaryReader.ReadGuid();
			ArrayGuid fileVersion = cobaltBinaryReader.ReadGuid();
			ArrayGuid arrayGuid = cobaltBinaryReader.ReadGuid();
			cobaltBinaryReader.ReadUInt32();
			if (arrayGuid == PackagingFormat.FileFormatId)
			{
				StreamObjectParser streamObjectParser = new StreamObjectParser(cobaltBinaryReader, 122u, okIfNotAtomBased: true);
				while (_parserForDataElements == null && streamObjectParser.MoveNext())
				{
					switch (streamObjectParser.TypeIdOfCurrent)
					{
					case 122u:
					{
						PackagingSO packagingSO = streamObjectParser.Current<PackagingSO>();
						storageIndexId = packagingSO.StorageIndexId;
						cellSchemaId = packagingSO.CellSchemaId;
						break;
					}
					case 21u:
						_parserForDataElements = streamObjectParser;
						break;
					}
				}
				if (storageIndexId.IsNil || _parserForDataElements == null)
				{
					throw new ErrorExceptionTag(24478617u, ErrorValue.PackagingFdaFormatInvalid);
				}
				Metadata = new PackageMetadata(fileId, fileVersion, cellSchemaId, storageIndexId);
				IsPackage = true;
				_stream = disposalHolder;
				disposalHolder.CancelOwnership();
			}
			else if (!okIfNotPackage)
			{
				throw new ErrorExceptionTag(24478618u, ErrorValue.PackagingFdaFormatInvalid);
			}
		}
		catch (EndOfStreamException)
		{
			throw new ErrorExceptionTag(24478619u, ErrorValue.PackagingFdaFormatInvalid);
		}
	}

	public IEnumerable<DataElement> ReadDataElements()
	{
		if (_parserForDataElements == null)
		{
			throw new InvalidOperationException("Data elements have already been read");
		}
		foreach (DataElement item in DataElementCollectionSerialization.DeserializeIncremental(_parserForDataElements))
		{
			yield return item;
		}
		_parserForDataElements = null;
	}

	public void Dispose()
	{
		if (_stream != null)
		{
			_stream.Dispose();
		}
		_stream = null;
		_parserForDataElements = null;
	}
}
