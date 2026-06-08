using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace Microsoft.AnalysisServices.Streaming.Azure;

public sealed class DatabaseMonikerSerializationHelper
{
	private static class DbMonikerStreamSignature
	{
		private const string c_signatureString = "DB_MONIKER_SIGNATURE_)1234!@#$%^&*(";

		public static byte[] Bytes { get; private set; }

		static DbMonikerStreamSignature()
		{
			byte[] preamble = Encoding.Unicode.GetPreamble();
			byte[] bytes = Encoding.Unicode.GetBytes("DB_MONIKER_SIGNATURE_)1234!@#$%^&*(");
			byte[] array = new byte[preamble.Length + bytes.Length];
			preamble.CopyTo(array, 0);
			bytes.CopyTo(array, 2);
			Bytes = array;
		}
	}

	public static void WriteSignatureAndMoniker(Stream outStream, DatabaseMoniker moniker)
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(DatabaseMoniker));
		outStream.Write(DbMonikerStreamSignature.Bytes, 0, DbMonikerStreamSignature.Bytes.Length);
		using XmlWriter writer = XmlWriter.Create(outStream, new XmlWriterSettings
		{
			Encoding = Encoding.Unicode,
			CloseOutput = false
		});
		dataContractSerializer.WriteObject(writer, moniker);
	}

	public static bool TryGetMoniker(Stream inStream, out DatabaseMoniker moniker)
	{
		moniker = null;
		byte[] array = new byte[DbMonikerStreamSignature.Bytes.Length];
		int num = inStream.Read(array, 0, array.Length);
		if (num != array.Length)
		{
			throw new InvalidDataException($"Not enough bytes in stream for signature. Bytes read {num} required at least {DbMonikerStreamSignature.Bytes.Length}");
		}
		if (!array.SequenceEqual(DbMonikerStreamSignature.Bytes))
		{
			inStream.Seek(-array.LongLength, SeekOrigin.Current);
			return false;
		}
		StreamReader input = new StreamReader(inStream, Encoding.Unicode, detectEncodingFromByteOrderMarks: false);
		using (XmlReader reader = XmlReader.Create(input, new XmlReaderSettings
		{
			CloseInput = false
		}))
		{
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(DatabaseMoniker));
			moniker = (DatabaseMoniker)dataContractSerializer.ReadObject(reader);
		}
		if (!moniker.IsValid())
		{
			throw new InvalidDataContractException($"Invalid moniker {moniker}");
		}
		return true;
	}
}
