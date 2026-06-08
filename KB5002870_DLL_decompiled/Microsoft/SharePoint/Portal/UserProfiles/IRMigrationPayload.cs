using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Office.Server.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[Serializable]
public class IRMigrationPayload
{
	internal static SerializationBinder safeSerializationBinder = new SafeSerialization.ExplicitReferenceSerializationBinder<IRMigrationPayload>("IRMigrationPayload Deserialization");

	public string UserLoginName { get; set; }

	public string MySiteUrl { get; set; }

	public byte[] Serialize()
	{
		byte[] array = null;
		using MemoryStream memoryStream = new MemoryStream();
		new BinaryFormatter().Serialize(memoryStream, this);
		return memoryStream.ToArray();
	}

	public static IRMigrationPayload Deserialize(byte[] payloadData)
	{
		IRMigrationPayload iRMigrationPayload = null;
		if (payloadData == null || payloadData.Length == 0)
		{
			throw new SerializationException("Failed to deserialize.");
		}
		using MemoryStream serializationStream = new MemoryStream(payloadData, 0, payloadData.Length);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Binder = safeSerializationBinder;
		return binaryFormatter.Deserialize(serializationStream) as IRMigrationPayload;
	}
}
