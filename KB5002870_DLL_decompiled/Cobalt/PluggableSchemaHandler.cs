using System;
using System.Collections.Generic;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public abstract class PluggableSchemaHandler
{
	public enum AnalysisResult
	{
		No,
		Probably,
		Yes
	}

	private readonly PluggableSchemaRootObjectNode _schemaRootObjectNode;

	public abstract ClassIdTable OnDefineChildClassIdTable { get; }

	protected PluggableSchemaRootObjectNode SchemaRootObjectNode => _schemaRootObjectNode;

	protected PluggableSchemaHandler(PluggableSchemaRootObjectNode schemaRootObjectNode)
	{
		_schemaRootObjectNode = schemaRootObjectNode;
	}

	public abstract void OnLoadHandlerData(IEnumerable<SerializationElement> elements);

	public abstract void OnSaveHandlerData(SerializationWriter serializationWriter);

	public abstract Bytes GetBytesForRead();

	public virtual Atom GetAtomForRead()
	{
		throw new NotSupportedException("This schema handler does not provide immutable bytes for reading.");
	}

	public abstract Bytes GetEncodedBytesForRead(out EncodingType encodingType);

	public virtual Atom GetEncodedAtomForRead(out EncodingType encodingType)
	{
		throw new NotSupportedException("This schema handler does not provide immutable bytes for reading.");
	}

	public TranscodingResult SetStreamData(Bytes data)
	{
		return SetEncodedStreamData(data, EncodingType.Plain, EncodingType.DeflateNormal);
	}

	public abstract TranscodingResult SetEncodedStreamData(Bytes data, EncodingType currentEncodingType, EncodingType desiredEncodingType);

	public virtual Bytes GetBytesForWrite()
	{
		throw new NotSupportedException("Schema handler does not support sub-file writing.");
	}

	public abstract void EnsureValidBeforeCommit();

	public abstract AnalysisResult AnalyzeStreamData(Bytes data);

	public static PluggableSchemaId FindSchemaHandler(Bytes data, PluggableSchemaId schemaIdAvoid = PluggableSchemaId.Nil)
	{
		return PluggableSchemaId.SimpleBlob;
	}
}
