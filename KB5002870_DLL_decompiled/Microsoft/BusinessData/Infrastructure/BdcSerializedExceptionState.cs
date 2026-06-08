using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Office.Server.Security;

namespace Microsoft.BusinessData.Infrastructure;

[DataContract]
public class BdcSerializedExceptionState
{
	[DataMember]
	internal byte[] SerializedException;

	public static BdcSerializedExceptionState GetState(BdcException exception)
	{
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		BdcSerializedExceptionState bdcSerializedExceptionState = new BdcSerializedExceptionState();
		using MemoryStream memoryStream = new MemoryStream();
		binaryFormatter.Serialize(memoryStream, exception);
		bdcSerializedExceptionState.SerializedException = memoryStream.GetBuffer();
		return bdcSerializedExceptionState;
	}

	public void Rethrow()
	{
		if (SerializedException == null)
		{
			throw new InvalidOperationException();
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		BdcException ex;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			byte[] serializedException = SerializedException;
			memoryStream.Write(serializedException, 0, serializedException.Length);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			binaryFormatter.Binder = new SafeSerialization.ExplicitReferenceSerializationBinder<BdcException>("BdcSerializedExceptionState");
			ex = binaryFormatter.Deserialize(memoryStream) as BdcException;
		}
		throw ex;
	}
}
