using System;
using System.IO;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class CustomBinaryFormatter
{
	private const int StreamSize = 1024;

	internal static byte[] ToByteArray(object graph)
	{
		return ToByteArray(graph, null);
	}

	internal static byte[] ToByteArray(object graph, ICustomSerializationMapper mapper)
	{
		using MemoryStream memoryStream = new MemoryStream(1024);
		if (!Serialize(memoryStream, graph, mapper))
		{
			return null;
		}
		return memoryStream.ToArray();
	}

	internal static object FromByteArray(byte[] buffer)
	{
		if (buffer == null || buffer.Length == 0)
		{
			return null;
		}
		return FromByteArray(buffer, null);
	}

	internal static object FromByteArray(byte[] buffer, ICustomSerializationMapper mapper)
	{
		if (buffer == null || buffer.Length == 0)
		{
			return null;
		}
		using MemoryStream stream = new MemoryStream(buffer);
		return Deserialize(stream, mapper);
	}

	internal static bool Serialize(Stream stream, object graph, ICustomSerializationMapper mapper)
	{
		bool result = false;
		using (CustomBinaryWriter customBinaryWriter = new CustomBinaryWriter(stream, Encoding.UTF8, mapper))
		{
			try
			{
				customBinaryWriter.WriteObject(graph);
				result = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1903649634u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "CustomBinaryFormatter.Serialize: Failed to serialize. Stack trace: {0}", ex);
			}
		}
		return result;
	}

	internal static bool Serialize(Stream stream, object graph)
	{
		return Serialize(stream, graph, null);
	}

	internal static object Deserialize(Stream stream, ICustomSerializationMapper mapper)
	{
		using CustomBinaryReader customBinaryReader = new CustomBinaryReader(stream, Encoding.UTF8, mapper);
		try
		{
			return customBinaryReader.ReadObject();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1903649639u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "CustomBinaryFormatter.Deserialize: Failed to deserialize. Stack trace: {0}", ex);
			throw;
		}
	}

	internal static object Deserialize(Stream stream)
	{
		return Deserialize(stream, null);
	}
}
