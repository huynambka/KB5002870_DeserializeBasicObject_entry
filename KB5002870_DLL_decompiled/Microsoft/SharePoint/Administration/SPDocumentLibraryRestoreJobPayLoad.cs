using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPDocumentLibraryRestoreJobPayLoad
{
	public const int currentVersion = 1;

	public int version = 1;

	public int coalesceEngineVersion;

	public DateTime jobCreatedUtcDateTime = DateTime.MinValue;

	public DateTime jobStartedUtcDateTime = DateTime.MinValue;

	public DateTime utcDateTimeToRestore = DateTime.MinValue;

	public DateTime lastHandledEventTimestamp = DateTime.MinValue;

	public SPDocumentLibraryRestoreWorkItemState status;

	public SPChangeToken startChangeToken;

	public SPChangeToken endChangeToken;

	public int lastHandledIndex;

	public bool attemptRestore;

	public long numOfTotalEvents;

	public long numOfFailedEvents;

	public bool logFileSizeThresholdExceeded;

	public double GetCurrentRestorePercentage()
	{
		if (lastHandledEventTimestamp == DateTime.MinValue)
		{
			return 0.0;
		}
		long value = jobCreatedUtcDateTime.Ticks - utcDateTimeToRestore.Ticks;
		long value2 = jobCreatedUtcDateTime.Ticks - lastHandledEventTimestamp.Ticks;
		double num = Convert.ToDouble(value);
		double num2 = Convert.ToDouble(value2);
		return num2 / num * 100.0;
	}

	public byte[] Serialize()
	{
		using MemoryStream memoryStream = new MemoryStream();
		using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(version);
		binaryWriter.Write(coalesceEngineVersion);
		binaryWriter.Write(jobCreatedUtcDateTime.ToString("u", CultureInfo.InvariantCulture));
		binaryWriter.Write(jobStartedUtcDateTime.ToString("u", CultureInfo.InvariantCulture));
		binaryWriter.Write(utcDateTimeToRestore.ToString("u", CultureInfo.InvariantCulture));
		binaryWriter.Write(lastHandledEventTimestamp.ToString("u", CultureInfo.InvariantCulture));
		binaryWriter.Write(status.ToString());
		binaryWriter.Write(startChangeToken.ToString());
		binaryWriter.Write(endChangeToken.ToString());
		binaryWriter.Write(lastHandledIndex);
		binaryWriter.Write(attemptRestore);
		binaryWriter.Write(numOfTotalEvents);
		binaryWriter.Write(numOfFailedEvents);
		return memoryStream.ToArray();
	}

	public static SPDocumentLibraryRestoreJobPayLoad Deserialize(byte[] input)
	{
		using MemoryStream input2 = new MemoryStream(input);
		using BinaryReader binaryReader = new BinaryReader(input2);
		SPDocumentLibraryRestoreJobPayLoad sPDocumentLibraryRestoreJobPayLoad = new SPDocumentLibraryRestoreJobPayLoad();
		sPDocumentLibraryRestoreJobPayLoad.version = binaryReader.ReadInt32();
		sPDocumentLibraryRestoreJobPayLoad.coalesceEngineVersion = binaryReader.ReadInt32();
		sPDocumentLibraryRestoreJobPayLoad.jobCreatedUtcDateTime = DateTime.ParseExact(binaryReader.ReadString(), "u", CultureInfo.InvariantCulture);
		sPDocumentLibraryRestoreJobPayLoad.jobStartedUtcDateTime = DateTime.ParseExact(binaryReader.ReadString(), "u", CultureInfo.InvariantCulture);
		sPDocumentLibraryRestoreJobPayLoad.utcDateTimeToRestore = DateTime.ParseExact(binaryReader.ReadString(), "u", CultureInfo.InvariantCulture);
		sPDocumentLibraryRestoreJobPayLoad.lastHandledEventTimestamp = DateTime.ParseExact(binaryReader.ReadString(), "u", CultureInfo.InvariantCulture);
		sPDocumentLibraryRestoreJobPayLoad.status = (SPDocumentLibraryRestoreWorkItemState)Enum.Parse(typeof(SPDocumentLibraryRestoreWorkItemState), binaryReader.ReadString());
		sPDocumentLibraryRestoreJobPayLoad.startChangeToken = new SPChangeToken(binaryReader.ReadString());
		sPDocumentLibraryRestoreJobPayLoad.endChangeToken = new SPChangeToken(binaryReader.ReadString());
		sPDocumentLibraryRestoreJobPayLoad.lastHandledIndex = binaryReader.ReadInt32();
		sPDocumentLibraryRestoreJobPayLoad.attemptRestore = binaryReader.ReadBoolean();
		sPDocumentLibraryRestoreJobPayLoad.numOfTotalEvents = binaryReader.ReadInt64();
		sPDocumentLibraryRestoreJobPayLoad.numOfFailedEvents = binaryReader.ReadInt64();
		return sPDocumentLibraryRestoreJobPayLoad;
	}
}
