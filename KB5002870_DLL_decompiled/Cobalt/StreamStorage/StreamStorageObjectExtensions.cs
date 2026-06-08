using System.Text;
using Cobalt.Base.IO;

namespace Cobalt.StreamStorage;

public static class StreamStorageObjectExtensions
{
	public static IStreamStorageObject Set(this IStreamStorageObject streamStorageObject, string text, Encoding encoding = null)
	{
		streamStorageObject.SetStreamData(Atom.CreateFromString(text, encoding));
		return streamStorageObject;
	}

	public static string GetAsString(this IStreamStorageObject streamStorageObject, Encoding encoding = null)
	{
		Atom streamData = streamStorageObject.GetStreamData();
		using CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(streamData);
		byte[] bytes = cobaltBinaryReader.ReadBytes(checked((int)streamData.Length));
		encoding = encoding ?? Encoding.Default;
		return encoding.GetString(bytes);
	}
}
