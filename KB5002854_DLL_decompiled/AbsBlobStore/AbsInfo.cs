using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using AbsBlobStore.SerializationElements;
using AbsBlobStore.SerializationElements.AbsCompression;
using AbsBlobStore.SerializationElements.AbsCrypto;

namespace AbsBlobStore;

internal class AbsInfo
{
	private static readonly IdNamespace IdNamespace = new IdNamespace
	{
		{
			typeof(AbsInfoElement),
			1
		},
		{
			typeof(DecryptionInfoElement),
			3
		},
		{
			typeof(CompressionInfoElement),
			4
		}
	};

	internal ConcurrentBag<Tuple<string, string>> UriBag = new ConcurrentBag<Tuple<string, string>>();

	public int ContainerIndex { get; private set; }

	internal string ContainerIndexForLog => GetAccountIndexLocator(ContainerIndex);

	public DecryptionInfo DecryptionInfo { get; private set; }

	public CompressionInfo CompressionInfo { get; internal set; }

	public string SiteKeyId { get; internal set; }

	internal string ExtendedInfoForLog => string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2] { ShortIdForLog, ContainerIndexForLog });

	public string ShortIdForLog => string.Format(CultureInfo.InvariantCulture, "{0}|{1}", new object[2]
	{
		Partition,
		Utils.GetShortIdForLog(AbsId)
	});

	internal string AbsId { get; set; }

	internal string Partition { get; set; }

	internal DateTime? CreationTime { get; set; }

	internal bool UsingDRAltCreds { get; set; }

	internal bool UsingPrimaryAltCreds { get; set; }

	internal DateTime? LastModifiedTimeUtc { get; set; }

	internal string ContentMD5 { get; set; }

	internal AbsInfo(int containerIndex, DecryptionInfo decryptionInfo, CompressionInfo compressionInfo = null)
		: this(null, containerIndex, null, decryptionInfo, null, compressionInfo)
	{
	}

	internal AbsInfo(string partition, int containerIndex, string absId, DecryptionInfo decryptionInfo, string sitekeyId, CompressionInfo compressionInfo = null)
	{
		Partition = partition;
		ContainerIndex = containerIndex;
		AbsId = absId;
		DecryptionInfo = decryptionInfo;
		SiteKeyId = sitekeyId;
		if (!HostServices.Singleton.IsKillSwitchActivated(new Guid("5c1a0404-d1ba-4634-b15a-b3749eaf1fe6"), "8/28/2017", "Abs_EnableBlobCompression"))
		{
			CompressionInfo = compressionInfo;
		}
		else
		{
			compressionInfo = null;
		}
	}

	public static AbsInfo Deserialize(byte[] absInfoBytes)
	{
		using MemoryStream stream = new MemoryStream(absInfoBytes);
		return Deserialize(stream);
	}

	public static AbsInfo Deserialize(Stream stream)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			AbsInfoElement absInfoElement = Serialization.ReadElement<AbsInfoElement>(stream, 0uL);
			int containerIndex = checked((int)absInfoElement.ContainerIndex);
			DecryptionInfo decryptionInfo = null;
			CompressionInfo compressionInfo = null;
			foreach (SerializationElement child in absInfoElement.Children)
			{
				DecryptionInfoElement decryptionInfoElement = child as DecryptionInfoElement;
				CompressionInfoElement compressionInfoElement = child as CompressionInfoElement;
				if (decryptionInfoElement != null)
				{
					decryptionInfo = DecryptionInfo.Deserialize(decryptionInfoElement);
				}
				else if (compressionInfoElement != null)
				{
					compressionInfo = CompressionInfo.Deserialize(compressionInfoElement);
				}
			}
			if (string.IsNullOrWhiteSpace(absInfoElement.SiteKeyId))
			{
				absInfoElement.SiteKeyId = null;
			}
			return new AbsInfo(null, containerIndex, null, decryptionInfo, absInfoElement.SiteKeyId, compressionInfo);
		}
	}

	public byte[] SerializeToBytes()
	{
		using MemoryStream memoryStream = Serialize();
		return memoryStream.ToArray();
	}

	public MemoryStream Serialize()
	{
		using (new PushIdNamespace(IdNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			SerializationWriter serializationWriter = new SerializationWriter(memoryStream);
			AbsInfoElement absInfoElement = new AbsInfoElement();
			absInfoElement.ContainerIndex = checked((uint)ContainerIndex);
			absInfoElement.SiteKeyId = SiteKeyId;
			AbsInfoElement element = absInfoElement;
			serializationWriter.WriteStart(element);
			if (DecryptionInfo != null)
			{
				serializationWriter.Write(DecryptionInfo.CreateDecryptionInfoElement());
			}
			if (!CompressionInfo.IsNullOrEmpty(CompressionInfo))
			{
				CompressionInfo.CompressionType? type = CompressionInfo.Type;
				if (type.GetValueOrDefault() != CompressionInfo.CompressionType.None || !type.HasValue)
				{
					serializationWriter.Write(CompressionInfo.CreateCompressionInfoElement());
				}
			}
			serializationWriter.WriteEnd(element);
			serializationWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}
	}

	internal static string GetAccountIndexLocator(int storageAccountIndex)
	{
		return checked(storageAccountIndex + 1).ToString("D3", CultureInfo.InvariantCulture);
	}
}
