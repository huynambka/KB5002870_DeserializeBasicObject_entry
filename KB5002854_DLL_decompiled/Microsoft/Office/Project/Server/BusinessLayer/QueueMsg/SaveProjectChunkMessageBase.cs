using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

internal abstract class SaveProjectChunkMessageBase
{
	private const int NumberOfLeadingZeroes = 20;

	private static readonly Dictionary<byte, Type> MessageTypes = new Dictionary<byte, Type>
	{
		{
			1,
			typeof(SaveProjectChunkMessage)
		},
		{
			2,
			typeof(SaveProjectFinalChunkMessage)
		}
	};

	protected static Type[] ExpectedTypes = new Type[15]
	{
		typeof(SerializableProjectSaveData),
		typeof(bool),
		typeof(short),
		typeof(int),
		typeof(string),
		typeof(byte[]),
		typeof(Guid),
		typeof(DateTime),
		typeof(SerializableProjectPostSaveData),
		typeof(Row),
		typeof(Dictionary<string, Column>),
		typeof(EqualityComparer<string>).Assembly.GetType("System.Collections.Generic.GenericEqualityComparer`1[[System.String]]"),
		typeof(KeyValuePair<string, Column>),
		typeof(Column),
		Type.GetType("System.UnitySerializationHolder")
	};

	public abstract Guid ProjectGuid { get; }

	public abstract string ProjectName { get; }

	protected abstract void Serialize(Stream stream);

	public byte[] Serialize()
	{
		MemoryStream memoryStream;
		using (memoryStream = new MemoryStream())
		{
			for (int i = 0; i < 20; i++)
			{
				memoryStream.WriteByte(0);
			}
			byte key = MessageTypes.Where((KeyValuePair<byte, Type> item) => item.Value == GetType()).Single().Key;
			memoryStream.WriteByte(key);
			byte value = 1;
			memoryStream.WriteByte(value);
			Serialize(memoryStream);
		}
		return memoryStream.ToArray();
	}

	public static SaveProjectChunkMessageBase Deserialize(byte[] bytes)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException("bytes");
		}
		if (bytes.Length < 20)
		{
			throw new ArgumentException("bytes too short");
		}
		for (int i = 0; i < 20; i++)
		{
			if (bytes[i] != 0)
			{
				throw new ArgumentException("leading bytes must be empty");
			}
		}
		byte key = bytes[20];
		byte b = bytes[21];
		if (b != 1)
		{
			throw new ArgumentException("unrecognized version");
		}
		int num = 22;
		using MemoryStream memoryStream = new MemoryStream(bytes);
		memoryStream.Seek(num, SeekOrigin.Begin);
		Type type = MessageTypes[key];
		if (type == typeof(SaveProjectChunkMessage))
		{
			return SaveProjectChunkMessage.Deserialize(memoryStream);
		}
		if (type == typeof(SaveProjectFinalChunkMessage))
		{
			return SaveProjectFinalChunkMessage.Deserialize(memoryStream);
		}
		throw new InvalidOperationException("Unrecognized type");
	}

	internal abstract void Dispatch(WinProjTraceContext traceContext);

	internal static bool IsSaveProjectChunkMessage(Message msg)
	{
		byte[] messageBytes = msg.MessageBytes;
		if (messageBytes.Length < 20)
		{
			return false;
		}
		for (int i = 0; i < 20; i++)
		{
			if (messageBytes[i] != 0)
			{
				return false;
			}
		}
		return true;
	}
}
