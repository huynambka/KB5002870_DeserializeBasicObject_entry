using Cobalt.Base.IO;

namespace Cobalt;

public interface IStreamObjectRoot
{
	Bytes GetBytesForRead();

	Atom GetAtomForRead();

	Bytes GetEncodedBytesForRead(out EncodingType encodingType);

	Atom GetEncodedAtomForRead(out EncodingType encodingType);

	TranscodingResult SetStreamData(Bytes data, PluggableSchemaId schemaIdAvoid = PluggableSchemaId.Nil);

	TranscodingResult SetEncodedStreamData(Bytes data, EncodingType currentEncodingType, EncodingType requestedEncodingType, PluggableSchemaId schemaIdAvoid = PluggableSchemaId.Nil);

	Bytes GetBytesForWrite();

	void EnsureValidBeforeCommit();
}
