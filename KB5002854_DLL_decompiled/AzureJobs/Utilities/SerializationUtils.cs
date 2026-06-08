using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore;
using AzureJobs.Logging;
using AzureJobs.Messaging;
using AzureJobs.ReflectionUtils;
using AzureJobs.RemoteFunctions;
using AzureJobs.Results;

namespace AzureJobs.Utilities;

public class SerializationUtils
{
	private static SerializationUtils m_utils = new SerializationUtils();

	public readonly DataContractJsonSerializerSettings SerializerSettings;

	public static SerializationUtils Serializer => m_utils;

	private SerializationUtils()
	{
		SerializerSettings = new DataContractJsonSerializerSettings();
		SerializerSettings.EmitTypeInformation = EmitTypeInformation.Always;
		List<Type> list = new List<Type>();
		list.AddRange(typeof(RemoteFunction).GetDerivedTypes(Assembly.GetExecutingAssembly()));
		list.AddRange(typeof(AbstractMessage).GetDerivedTypes(Assembly.GetExecutingAssembly()));
		list.AddRange(typeof(RemoteFunctionResult).GetDerivedTypes(Assembly.GetExecutingAssembly()));
		SerializerSettings.KnownTypes = list;
		SerializerSettings.UseSimpleDictionaryFormat = true;
	}

	public T DeserializeJSON<T>(byte[] data)
	{
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T), SerializerSettings);
			using Stream stream = new MemoryStream(data);
			T result = (T)dataContractJsonSerializer.ReadObject(stream);
			AzureJobsLog.LogInformational("[AzureJobs Perf] Deserialization of size {0} took {1} ms", data.Length, stopwatch.ElapsedMilliseconds);
			return result;
		}
		catch (Exception ex)
		{
			if (ex is SerializationException)
			{
				ex.Data["FailedContent"] = Encoding.UTF8.GetString(data);
			}
			AzureJobsLog.LogException(ex);
			throw;
		}
	}

	public T DeserializeJSON<T>(string data)
	{
		T val = DeserializeJSON<T>(Encoding.UTF8.GetBytes(data));
		if (val == null)
		{
			AzureJobsLog.LogCritical("[Deserialize Failure] [String={0}]", data);
		}
		return val;
	}

	public string SerializeToString(object o)
	{
		if (o == null)
		{
			return null;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(o.GetType(), SerializerSettings);
		using MemoryStream memoryStream = new MemoryStream();
		try
		{
			dataContractJsonSerializer.WriteObject(memoryStream, o);
			AzureJobsLog.LogInformational("[AzureJobs Perf] Serialization of size {0} to string took {1} ms", memoryStream.Length, stopwatch.ElapsedMilliseconds);
			memoryStream.Position = 0L;
			using StreamReader streamReader = new StreamReader(memoryStream);
			return streamReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			if (ex is SerializationException)
			{
				ex.Data["FailedContent"] = o;
				if (o is Exception)
				{
					AzureJobsLog.LogWarning("[Failed to Serialize Exception] [Type={0}] [Exception={1}]", o.GetType().ToString(), ex.ToString());
				}
			}
			throw;
		}
	}

	public byte[] SerializeToBytes(object o)
	{
		if (o == null)
		{
			return null;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(o.GetType(), SerializerSettings);
		using MemoryStream memoryStream = new MemoryStream();
		try
		{
			dataContractJsonSerializer.WriteObject(memoryStream, o);
			AzureJobsLog.LogInformational("[AzureJobs Perf] Serialization to {0} bytes took {1} ms", memoryStream.Length, stopwatch.ElapsedMilliseconds);
			memoryStream.Position = 0L;
			return memoryStream.ToArray();
		}
		catch (Exception ex)
		{
			if (ex is SerializationException)
			{
				ex.Data["FailedContent"] = o;
				if (o is Exception)
				{
					AzureJobsLog.LogWarning("[Failed to Serialize Exception] [Type={0}] [Exception={1}]", o.GetType().ToString(), ex.ToString());
				}
			}
			throw;
		}
	}

	internal async Task<byte[]> CompressAsync(byte[] bytes, CancellationToken cancellationToken = default(CancellationToken))
	{
		using MemoryStream stream = new MemoryStream(bytes);
		using MemoryStream compressedStream = new MemoryStream();
		Stopwatch watch = Stopwatch.StartNew();
		await AbsCompression.CompressAsync(stream, compressedStream, new CompressionInfo(CompressionInfo.CompressionType.ZLib, 0u), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		byte[] compressedBytes = compressedStream.ToArray();
		AzureJobsLog.LogInformational("[AzureJobs Perf] Compression from {0} bytes to {1} bytes took {2} ms", bytes.Length, compressedBytes.Length, watch.ElapsedMilliseconds);
		return compressedBytes;
	}

	internal async Task<byte[]> DecompressAsync(byte[] compressed, CancellationToken cancellationToken = default(CancellationToken))
	{
		using MemoryStream compressedStream = new MemoryStream(compressed);
		using MemoryStream decompressedStream = new MemoryStream();
		Stopwatch watch = Stopwatch.StartNew();
		await AbsCompression.DecompressAsync(compressedStream, decompressedStream, new CompressionInfo(CompressionInfo.CompressionType.ZLib, 0u), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		byte[] decompressed = decompressedStream.ToArray();
		AzureJobsLog.LogInformational("[AzureJobs Perf] Decompression from {0} bytes to {1} bytes took {2} ms", compressed.Length, decompressed.Length, watch.ElapsedMilliseconds);
		return decompressed;
	}
}
