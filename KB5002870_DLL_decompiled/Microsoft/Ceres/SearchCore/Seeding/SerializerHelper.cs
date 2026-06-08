using Microsoft.Ceres.Common.IOBuffer.Buffer;
using Microsoft.Ceres.Common.Utils.IO;
using Microsoft.Ceres.CoreServices.Services.Storage;
using Microsoft.Ceres.SearchCore.Services.Seeding;

namespace Microsoft.Ceres.SearchCore.Seeding;

internal static class SerializerHelper
{
	private const int NullSize = -1;

	internal static byte[] Serialize(SeedChunkInfo seedChunkInfo)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		int num = WriteSize(seedChunkInfo);
		byte[] array = new byte[num];
		DataBuffer val = DataBuffer.Wrap(array);
		DataBufferUtils.StringToBuffer(val, seedChunkInfo.FileName);
		val.PutInt64(seedChunkInfo.Offset);
		val.PutInt64(seedChunkInfo.Size);
		if (seedChunkInfo.Offset == 0)
		{
			SerializeMetaData(seedChunkInfo.StaticMetaData, val);
			SerializeMetaData(seedChunkInfo.DynamicMetaData, val);
			Serialize(val, seedChunkInfo.Format);
		}
		val.PutInt32(seedChunkInfo.SourceFragmentIndex);
		return array;
	}

	private static void SerializeMetaData(byte[] metadata, DataBuffer buffer)
	{
		if (metadata == null)
		{
			buffer.PutInt32(-1);
			return;
		}
		buffer.PutInt32(metadata.Length);
		buffer.PutBytes(metadata);
	}

	internal static void Serialize(DataBuffer buffer, FileFormat format)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		DataBufferUtils.StringToBuffer(buffer, ((FileFormat)(ref format)).FormatType);
		FileVersion fileVersion = ((FileFormat)(ref format)).FileVersion;
		buffer.PutInt32(((FileVersion)(ref fileVersion)).Major);
		FileVersion fileVersion2 = ((FileFormat)(ref format)).FileVersion;
		buffer.PutInt32(((FileVersion)(ref fileVersion2)).Minor);
		FileVersion fileVersion3 = ((FileFormat)(ref format)).FileVersion;
		buffer.PutInt32(((FileVersion)(ref fileVersion3)).Micro);
	}

	internal static int WriteSize(SeedChunkInfo seedChunkInfo)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int num = DataBufferUtils.StringToBufferSize(seedChunkInfo.FileName);
		num += 16;
		if (seedChunkInfo.Offset == 0)
		{
			num += WriteSizeMetaData(seedChunkInfo.StaticMetaData);
			num += WriteSizeMetaData(seedChunkInfo.DynamicMetaData);
			num += WriteSize(seedChunkInfo.Format);
		}
		return num + 4;
	}

	private static int WriteSizeMetaData(byte[] metadata)
	{
		return 4 + ((metadata != null) ? metadata.Length : 0);
	}

	internal static int WriteSize(FileFormat fileFormat)
	{
		return DataBufferUtils.StringToBufferSize(((FileFormat)(ref fileFormat)).FormatType) + 12;
	}

	internal static SeedChunkInfo Deserialize(byte[] rawBuffer)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		DataBuffer val = DataBuffer.Wrap(rawBuffer);
		SeedChunkInfo val2 = new SeedChunkInfo();
		val2.FileName = DataBufferUtils.StringFromBuffer(val);
		val2.Offset = val.GetInt64();
		val2.Size = val.GetInt64();
		if (val2.Offset == 0)
		{
			val2.StaticMetaData = DeserializeMetadata(val);
			val2.DynamicMetaData = DeserializeMetadata(val);
			val2.Format = DeserializeFormat(val);
		}
		if (val.Residual >= 4)
		{
			val2.SourceFragmentIndex = val.GetInt32();
		}
		return val2;
	}

	private static byte[] DeserializeMetadata(DataBuffer buffer)
	{
		int @int = buffer.GetInt32();
		if (@int == -1)
		{
			return null;
		}
		byte[] array = new byte[@int];
		buffer.GetBytes(array, 0, @int);
		return array;
	}

	internal static FileFormat DeserializeFormat(DataBuffer buffer)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		string text = DataBufferUtils.StringFromBuffer(buffer);
		int @int = buffer.GetInt32();
		int int2 = buffer.GetInt32();
		int int3 = buffer.GetInt32();
		if (@int == 0 && int2 == 0 && int3 == 0)
		{
			return new FileFormat(text, default(FileVersion));
		}
		return new FileFormat(text, new FileVersion(@int, int2, int3));
	}
}
