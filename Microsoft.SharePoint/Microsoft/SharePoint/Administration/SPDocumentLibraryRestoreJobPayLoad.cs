using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020002C1 RID: 705
	internal class SPDocumentLibraryRestoreJobPayLoad
	{
		// Token: 0x0600231A RID: 8986 RVA: 0x001E7404 File Offset: 0x001E5604
		public double GetCurrentRestorePercentage()
		{
			if (this.lastHandledEventTimestamp == DateTime.MinValue)
			{
				return 0.0;
			}
			long num = this.jobCreatedUtcDateTime.Ticks - this.utcDateTimeToRestore.Ticks;
			long num2 = this.jobCreatedUtcDateTime.Ticks - this.lastHandledEventTimestamp.Ticks;
			double num3 = Convert.ToDouble(num);
			double num4 = Convert.ToDouble(num2);
			return num4 / num3 * 100.0;
		}

		// Token: 0x0600231B RID: 8987 RVA: 0x001E7478 File Offset: 0x001E5678
		public byte[] Serialize()
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					binaryWriter.Write(this.version);
					binaryWriter.Write(this.coalesceEngineVersion);
					binaryWriter.Write(this.jobCreatedUtcDateTime.ToString("u", CultureInfo.InvariantCulture));
					binaryWriter.Write(this.jobStartedUtcDateTime.ToString("u", CultureInfo.InvariantCulture));
					binaryWriter.Write(this.utcDateTimeToRestore.ToString("u", CultureInfo.InvariantCulture));
					binaryWriter.Write(this.lastHandledEventTimestamp.ToString("u", CultureInfo.InvariantCulture));
					binaryWriter.Write(this.status.ToString());
					binaryWriter.Write(this.startChangeToken.ToString());
					binaryWriter.Write(this.endChangeToken.ToString());
					binaryWriter.Write(this.lastHandledIndex);
					binaryWriter.Write(this.attemptRestore);
					binaryWriter.Write(this.numOfTotalEvents);
					binaryWriter.Write(this.numOfFailedEvents);
					array = memoryStream.ToArray();
				}
			}
			return array;
		}

		// Token: 0x0600231C RID: 8988 RVA: 0x001E75D0 File Offset: 0x001E57D0
		public static SPDocumentLibraryRestoreJobPayLoad Deserialize(byte[] input)
		{
			SPDocumentLibraryRestoreJobPayLoad spdocumentLibraryRestoreJobPayLoad;
			using (MemoryStream memoryStream = new MemoryStream(input))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					spdocumentLibraryRestoreJobPayLoad = new SPDocumentLibraryRestoreJobPayLoad
					{
						version = binaryReader.ReadInt32(),
						coalesceEngineVersion = binaryReader.ReadInt32(),
						jobCreatedUtcDateTime = DateTime.ParseExact(binaryReader.ReadString(), "u", CultureInfo.InvariantCulture),
						jobStartedUtcDateTime = DateTime.ParseExact(binaryReader.ReadString(), "u", CultureInfo.InvariantCulture),
						utcDateTimeToRestore = DateTime.ParseExact(binaryReader.ReadString(), "u", CultureInfo.InvariantCulture),
						lastHandledEventTimestamp = DateTime.ParseExact(binaryReader.ReadString(), "u", CultureInfo.InvariantCulture),
						status = (SPDocumentLibraryRestoreWorkItemState)Enum.Parse(typeof(SPDocumentLibraryRestoreWorkItemState), binaryReader.ReadString()),
						startChangeToken = new SPChangeToken(binaryReader.ReadString()),
						endChangeToken = new SPChangeToken(binaryReader.ReadString()),
						lastHandledIndex = binaryReader.ReadInt32(),
						attemptRestore = binaryReader.ReadBoolean(),
						numOfTotalEvents = binaryReader.ReadInt64(),
						numOfFailedEvents = binaryReader.ReadInt64()
					};
				}
			}
			return spdocumentLibraryRestoreJobPayLoad;
		}

		// Token: 0x04001772 RID: 6002
		public const int currentVersion = 1;

		// Token: 0x04001773 RID: 6003
		public int version = 1;

		// Token: 0x04001774 RID: 6004
		public int coalesceEngineVersion;

		// Token: 0x04001775 RID: 6005
		public DateTime jobCreatedUtcDateTime = DateTime.MinValue;

		// Token: 0x04001776 RID: 6006
		public DateTime jobStartedUtcDateTime = DateTime.MinValue;

		// Token: 0x04001777 RID: 6007
		public DateTime utcDateTimeToRestore = DateTime.MinValue;

		// Token: 0x04001778 RID: 6008
		public DateTime lastHandledEventTimestamp = DateTime.MinValue;

		// Token: 0x04001779 RID: 6009
		public SPDocumentLibraryRestoreWorkItemState status;

		// Token: 0x0400177A RID: 6010
		public SPChangeToken startChangeToken;

		// Token: 0x0400177B RID: 6011
		public SPChangeToken endChangeToken;

		// Token: 0x0400177C RID: 6012
		public int lastHandledIndex;

		// Token: 0x0400177D RID: 6013
		public bool attemptRestore;

		// Token: 0x0400177E RID: 6014
		public long numOfTotalEvents;

		// Token: 0x0400177F RID: 6015
		public long numOfFailedEvents;

		// Token: 0x04001780 RID: 6016
		public bool logFileSizeThresholdExceeded;
	}
}
