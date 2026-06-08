using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Ceres.Common.IOBuffer.Buffer;
using Microsoft.Ceres.Common.Utils.IO;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding;

internal sealed class BackupListing
{
	internal sealed class BackupFileInfo
	{
		public string FileName { get; set; }

		public long Size { get; set; }
	}

	private const int MagicNumber = 1993165071;

	public const string DefaultFileName = "backup.list";

	public DateTime SnapshotTime { get; set; }

	public UniqueGeneration Generation { get; set; }

	public long Size { get; set; }

	public List<BackupFileInfo> Files { get; set; }

	public Version IndexVersion { get; set; }

	public BackupListing()
	{
		Files = new List<BackupFileInfo>();
	}

	public static BackupListing Deserialize(ISeedIo io, IPath file)
	{
		MemoryStream memoryStream = new MemoryStream();
		IInputStream val = io.OpenInputStream(file, 0L, -1L, (OpenFlag)0);
		try
		{
			val.CopyTo(io.CreateMemoryOutputStream(memoryStream, -1L), false);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		byte[] array = memoryStream.ToArray();
		DataBuffer val2 = DataBuffer.Wrap(array);
		if (val2.GetInt32() != 1993165071)
		{
			throw new IOException("Unknown file format");
		}
		BackupListing backupListing = new BackupListing();
		backupListing.SnapshotTime = DateTime.FromBinary(val2.GetInt64());
		backupListing.Generation = UniqueGeneration.Get(val2);
		backupListing.Size = val2.GetInt64();
		int @int = val2.GetInt32();
		for (int i = 0; i < @int; i++)
		{
			backupListing.Files.Add(new BackupFileInfo
			{
				FileName = DataBufferUtils.StringFromBuffer(val2),
				Size = val2.GetInt64()
			});
		}
		if (val2.Residual > 0)
		{
			int int2 = val2.GetInt32();
			int int3 = val2.GetInt32();
			int int4 = val2.GetInt32();
			int int5 = val2.GetInt32();
			Version indexVersion = null;
			if (int2 != -1)
			{
				indexVersion = ((int4 == -1) ? new Version(int2, int3) : ((int5 == -1) ? new Version(int2, int3, int4) : new Version(int2, int3, int4, int5)));
			}
			backupListing.IndexVersion = indexVersion;
		}
		return backupListing;
	}

	public void Serialize(ISeedIo io, IPath filePath)
	{
		byte[] array = new byte[WriteSize()];
		DataBuffer val = DataBuffer.Wrap(array);
		val.PutInt32(1993165071);
		val.PutInt64(SnapshotTime.ToBinary());
		Generation.Put(val);
		val.PutInt64(Size);
		val.PutInt32(Files.Count);
		foreach (BackupFileInfo file in Files)
		{
			DataBufferUtils.StringToBuffer(val, file.FileName);
			val.PutInt64(file.Size);
		}
		if (IndexVersion == null)
		{
			val.PutInt32(-1);
			val.PutInt32(-1);
			val.PutInt32(-1);
			val.PutInt32(-1);
		}
		else
		{
			val.PutInt32(IndexVersion.Major);
			val.PutInt32(IndexVersion.Minor);
			val.PutInt32(IndexVersion.Build);
			val.PutInt32(IndexVersion.Revision);
		}
		IOutputStream val2 = io.OpenOutputStream(filePath, 0L, -1L, (OpenFlag)0);
		try
		{
			io.CreateMemoryInputStream(array).CopyTo(val2, false);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public int WriteSize()
	{
		return 12 + Generation.WriteSize() + 8 + 4 + 16 + Files.Sum((BackupFileInfo x) => DataBufferUtils.StringToBufferSize(x.FileName) + 8);
	}
}
