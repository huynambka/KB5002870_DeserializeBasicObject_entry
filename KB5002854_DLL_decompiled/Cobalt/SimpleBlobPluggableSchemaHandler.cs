using System.Collections.Generic;
using Cobalt.Base.IO;
using Cobalt.Compression;
using Cobalt.Serialization;
using Cobalt.SerializationElements.SimpleBlobPluggableSchemaHandler;

namespace Cobalt;

public class SimpleBlobPluggableSchemaHandler : PluggableSchemaHandler
{
	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ObjectSerializationElement),
		1
	} };

	private Atom _loadedData;

	private Atom _pendingChanges;

	private AtomBuilderFromExistingAtom _atomBuilderPendingChanges;

	private EncodingType _internalEncodingType;

	public override ClassIdTable OnDefineChildClassIdTable => null;

	private Bytes DataForRead
	{
		get
		{
			if (_atomBuilderPendingChanges != null)
			{
				return new ReadOnlyBytes(_atomBuilderPendingChanges.Bytes);
			}
			if (_pendingChanges != null)
			{
				return _pendingChanges;
			}
			return _loadedData;
		}
	}

	private Bytes DataForWrite
	{
		get
		{
			EnsureAtomBuilder();
			return new ReadOnlyBytes(_atomBuilderPendingChanges.Bytes, allowDataWrites: true);
		}
	}

	public SimpleBlobPluggableSchemaHandler(PluggableSchemaRootObjectNode schemaRootObjectNode)
		: base(schemaRootObjectNode)
	{
		_loadedData = Atom.Empty;
	}

	public override void OnLoadHandlerData(IEnumerable<SerializationElement> elements)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ObjectSerializationElement objectSerializationElement = null;
			foreach (SerializationElement element in elements)
			{
				if (element is ObjectSerializationElement objectSerializationElement2)
				{
					if (objectSerializationElement != null)
					{
						throw new ErrorExceptionTag(23660433u, ErrorValue.FdaSchemaInvalid);
					}
					objectSerializationElement = objectSerializationElement2;
				}
			}
			if (objectSerializationElement == null)
			{
				throw new ErrorExceptionTag(23660434u, ErrorValue.FdaSchemaInvalid);
			}
			_loadedData = objectSerializationElement.Data;
			_internalEncodingType = objectSerializationElement.InternalEncodingType;
		}
	}

	public override void OnSaveHandlerData(SerializationWriter serializationWriter)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			FinishBuildingPendingChanges();
			serializationWriter.Write(new ObjectSerializationElement
			{
				Data = (_pendingChanges ?? _loadedData),
				InternalEncodingType = _internalEncodingType
			});
		}
	}

	public override Bytes GetBytesForRead()
	{
		EncodingType encodingType;
		Bytes encodedBytesForRead = GetEncodedBytesForRead(out encodingType);
		if (IsDeflateEncoding(encodingType))
		{
			return DeflateCompression.Decompress(encodedBytesForRead);
		}
		if (encodingType == EncodingType.Plain)
		{
			return encodedBytesForRead;
		}
		throw new CatastrophicBugException("Invalid internal encoding detected in Simple Blob pluggable object. Are you trying to add a new encoding type?");
	}

	public override Atom GetAtomForRead()
	{
		EncodingType encodingType;
		Bytes encodedBytesForRead = GetEncodedBytesForRead(out encodingType);
		if (IsDeflateEncoding(encodingType))
		{
			return DeflateCompression.Decompress(encodedBytesForRead);
		}
		if (encodingType == EncodingType.Plain)
		{
			return GetEncodedAtomForRead(out encodingType);
		}
		throw new CatastrophicBugException("Invalid internal encoding detected in Simple Blob pluggable object. Are you trying to add a new encoding type?");
	}

	public override Bytes GetEncodedBytesForRead(out EncodingType encodingType)
	{
		encodingType = _internalEncodingType;
		return DataForRead;
	}

	public override Atom GetEncodedAtomForRead(out EncodingType encodingType)
	{
		encodingType = _internalEncodingType;
		FinishBuildingPendingChanges();
		return _pendingChanges ?? _loadedData;
	}

	public override TranscodingResult SetEncodedStreamData(Bytes data, EncodingType currentEncodingType, EncodingType desiredEncodingType)
	{
		TranscodingResult result;
		Bytes bytes = CompressDataIfNeeded(data, currentEncodingType, desiredEncodingType, out result);
		_atomBuilderPendingChanges = null;
		_pendingChanges = Atom.CreateFromBytesCopy(bytes);
		_internalEncodingType = result.NewEncodingType;
		base.SchemaRootObjectNode.SetDirty();
		return result;
	}

	public override Bytes GetBytesForWrite()
	{
		return DataForWrite;
	}

	public override void EnsureValidBeforeCommit()
	{
	}

	public override AnalysisResult AnalyzeStreamData(Bytes data)
	{
		return AnalysisResult.Yes;
	}

	private void EnsureAtomBuilder()
	{
		if (_atomBuilderPendingChanges == null)
		{
			Atom initialState = _pendingChanges ?? _loadedData;
			_atomBuilderPendingChanges = new AtomBuilderFromExistingAtom(initialState);
			base.SchemaRootObjectNode.SetDirty();
		}
	}

	private void FinishBuildingPendingChanges()
	{
		if (_atomBuilderPendingChanges != null)
		{
			_pendingChanges = _atomBuilderPendingChanges.FinishBuild();
			_atomBuilderPendingChanges = null;
		}
	}

	private Bytes CompressDataIfNeeded(Bytes data, EncodingType currentEncodingType, EncodingType requestedEncodingType, out TranscodingResult result)
	{
		result = default(TranscodingResult);
		Bytes result2;
		if (currentEncodingType != EncodingType.Plain || requestedEncodingType == EncodingType.Plain)
		{
			result2 = data;
			result.NewEncodingType = currentEncodingType;
			result.PlainEncodingBytesChanged = false;
			return result2;
		}
		result2 = DeflateCompression.Compress(data);
		result.NewEncodingType = EncodingType.DeflateMaximum;
		result.PlainEncodingBytesChanged = false;
		return result2;
	}

	private static bool IsDeflateEncoding(EncodingType encodingType)
	{
		switch (encodingType)
		{
		case EncodingType.DeflateNormal:
		case EncodingType.DeflateMaximum:
		case EncodingType.DeflateFast:
		case EncodingType.DeflateSuperFast:
			return true;
		default:
			return false;
		}
	}
}
