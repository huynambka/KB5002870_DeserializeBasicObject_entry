using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages;

internal class BaseXsltInfo
{
	public STransform baseXslt;

	public BinaryFormatter delterFormatter;

	public string hashKey;

	public STransform DeserializeCustomXsl(byte[] deltaCompilationCustomXslBinary)
	{
		MemoryStream memoryStream = new MemoryStream();
		STransform sTransform = null;
		using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(deltaCompilationCustomXslBinary);
		binaryWriter.Flush();
		memoryStream.Position = 0L;
		return (STransform)delterFormatter.Deserialize(memoryStream);
	}
}
