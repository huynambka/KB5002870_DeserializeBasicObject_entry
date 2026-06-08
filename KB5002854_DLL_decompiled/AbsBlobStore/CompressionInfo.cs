using System;
using AbsBlobStore.SerializationElements.AbsCompression;

namespace AbsBlobStore;

public class CompressionInfo : IEquatable<CompressionInfo>
{
	public enum CompressionType
	{
		None,
		ZLib,
		ZStd
	}

	public CompressionType? Type { get; private set; }

	public uint? Level { get; private set; }

	public int? CompressedSize { get; internal set; }

	public string CompressorVersion { get; internal set; }

	internal CompressionInfo(CompressionType type, uint level, string compressorversion = null)
	{
		Type = type;
		Level = level;
		CompressorVersion = compressorversion;
	}

	internal CompressionInfo()
	{
		Type = CompressionType.None;
		Level = 0u;
		CompressorVersion = null;
	}

	internal static bool IsNullOrEmpty(CompressionInfo compressionInfo)
	{
		if (compressionInfo != null && compressionInfo.Type.HasValue)
		{
			return !compressionInfo.Level.HasValue;
		}
		return true;
	}

	internal static CompressionInfo Deserialize(CompressionInfoElement element)
	{
		return new CompressionInfo((CompressionType)checked((int)element.Type), element.Level, element.CompressorVersion);
	}

	internal CompressionInfoElement CreateCompressionInfoElement()
	{
		CompressionInfoElement compressionInfoElement = new CompressionInfoElement();
		compressionInfoElement.Type = checked((uint)Type.Value);
		compressionInfoElement.Level = Level.Value;
		compressionInfoElement.CompressorVersion = CompressorVersion;
		return compressionInfoElement;
	}

	public bool Equals(CompressionInfo other)
	{
		if (other != null)
		{
			CompressionType? type = Type;
			CompressionType? type2 = other.Type;
			if (type.GetValueOrDefault() == type2.GetValueOrDefault() && type.HasValue == type2.HasValue && Level == other.Level)
			{
				return CompressorVersion == other.CompressorVersion;
			}
		}
		return false;
	}
}
