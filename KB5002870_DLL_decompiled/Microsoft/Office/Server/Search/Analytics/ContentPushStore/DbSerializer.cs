using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Ceres.ContentEngine.Services.ContentPush;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Manager;

namespace Microsoft.Office.Server.Search.Analytics.ContentPushStore;

internal static class DbSerializer
{
	private const int GuidByteLength = 16;

	private static InheritIDictionaryBinder inheritIDictionaryBinder = new InheritIDictionaryBinder();

	internal static byte[] Serialize(ProcessingDocument doc)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected I4, but got Unknown
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		byte[] buffer = doc.ExternalId.Tenant.ToByteArray();
		binaryWriter.Write(buffer);
		binaryWriter.Write(doc.ExternalId.Identifier);
		binaryWriter.Write(doc.InternalId);
		binaryWriter.Write((int)doc.Operation);
		using (MemoryStream memoryStream2 = new MemoryStream())
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(memoryStream2, doc.Values);
			byte[] array = memoryStream2.ToArray();
			binaryWriter.Write(array.Length);
			binaryWriter.Write(array);
		}
		return memoryStream.ToArray();
	}

	internal static ProcessingDocument Deserialize(Stream stream)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		BinaryReader binaryReader = new BinaryReader(stream);
		Document val = new Document();
		Guid guid = new Guid(binaryReader.ReadBytes(16));
		string text = binaryReader.ReadString();
		val.Key = new ExternalKey(guid, text);
		long num = binaryReader.ReadInt64();
		Operation operation = (Operation)binaryReader.ReadInt32();
		val.Operation = operation;
		int count = binaryReader.ReadInt32();
		byte[] buffer = binaryReader.ReadBytes(count);
		using (MemoryStream serializationStream = new MemoryStream(buffer, writable: false))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Binder = inheritIDictionaryBinder;
			IDictionary<string, object> values = (IDictionary<string, object>)binaryFormatter.Deserialize(serializationStream);
			val.Values = values;
		}
		return new ProcessingDocument(num, val);
	}
}
