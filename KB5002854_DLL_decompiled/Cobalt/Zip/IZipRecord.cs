using System.IO;

namespace Cobalt.Zip;

public interface IZipRecord
{
	ZipRecordSignature Signature { get; }

	uint Length { get; }

	void Write(BinaryWriter writer);

	void Read(BinaryReader reader);
}
