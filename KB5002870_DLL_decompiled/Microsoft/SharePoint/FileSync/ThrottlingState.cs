using System;
using System.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class ThrottlingState
{
	private const int c_version = 1;

	private const int c_defaultRetriedTimes = 0;

	internal int RetriedTimes { get; private set; }

	internal ThrottlingState(int retriedTimes)
	{
		RetriedTimes = retriedTimes;
	}

	internal static ThrottlingState GetDefault()
	{
		return new ThrottlingState(0);
	}

	internal ThrottlingState NextThrottlingState()
	{
		return new ThrottlingState(RetriedTimes + 1);
	}

	internal string Serialize()
	{
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
			{
				binaryWriter.Write(1);
				binaryWriter.Write(RetriedTimes);
			}
			return Convert.ToBase64String(memoryStream.ToArray());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20709460u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ThrottlingState|Serialize|Exception:{0}", ex.ToString());
			return string.Empty;
		}
	}

	internal static ThrottlingState DeserializeThrottlingState(string src)
	{
		if (string.IsNullOrEmpty(src))
		{
			return GetDefault();
		}
		try
		{
			using MemoryStream input = new MemoryStream(Convert.FromBase64String(src));
			using BinaryReader binaryReader = new BinaryReader(input);
			int num = binaryReader.ReadInt32();
			if (num != 1)
			{
				ULS.SendTraceTag(20709461u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ThrottlingState|DeserializeThrottlingState: Version number mismatched.");
				return GetDefault();
			}
			int retriedTimes = binaryReader.ReadInt32();
			return new ThrottlingState(retriedTimes);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20709462u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ThrottlingState|DeserializeThrottlingState|Exception:{0}", ex.ToString());
			return GetDefault();
		}
	}
}
