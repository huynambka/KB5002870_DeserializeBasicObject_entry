using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002132 RID: 8498
	internal class SPDocumentLibraryRestoreRecord
	{
		// Token: 0x170063FB RID: 25595
		// (get) Token: 0x06014D61 RID: 85345 RVA: 0x00808B96 File Offset: 0x00806D96
		// (set) Token: 0x06014D62 RID: 85346 RVA: 0x00808B9E File Offset: 0x00806D9E
		private int Version { get; set; }

		// Token: 0x170063FC RID: 25596
		// (get) Token: 0x06014D63 RID: 85347 RVA: 0x00808BA7 File Offset: 0x00806DA7
		// (set) Token: 0x06014D64 RID: 85348 RVA: 0x00808BAF File Offset: 0x00806DAF
		public Guid RestoreId { get; set; }

		// Token: 0x170063FD RID: 25597
		// (get) Token: 0x06014D65 RID: 85349 RVA: 0x00808BB8 File Offset: 0x00806DB8
		// (set) Token: 0x06014D66 RID: 85350 RVA: 0x00808BC0 File Offset: 0x00806DC0
		public SPDocumentLibraryRestoreWorkItemState State { get; set; }

		// Token: 0x170063FE RID: 25598
		// (get) Token: 0x06014D67 RID: 85351 RVA: 0x00808BC9 File Offset: 0x00806DC9
		// (set) Token: 0x06014D68 RID: 85352 RVA: 0x00808BD1 File Offset: 0x00806DD1
		public DateTime TimeStamp { get; set; }

		// Token: 0x06014D69 RID: 85353 RVA: 0x00808BDA File Offset: 0x00806DDA
		private SPDocumentLibraryRestoreRecord(int version, Guid restoreId, SPDocumentLibraryRestoreWorkItemState state, DateTime timeStamp)
		{
			this.RestoreId = restoreId;
			this.State = state;
			this.TimeStamp = timeStamp;
		}

		// Token: 0x06014D6A RID: 85354 RVA: 0x00808BF8 File Offset: 0x00806DF8
		public static SPDocumentLibraryRestoreRecord Parse(string recordString)
		{
			if (string.IsNullOrEmpty(recordString))
			{
				return new SPDocumentLibraryRestoreRecord(1, Guid.Empty, SPDocumentLibraryRestoreWorkItemState.UnKnown, DateTime.MinValue);
			}
			string[] array = recordString.Split(new char[] { SPDocumentLibraryRestoreRecord.Comma });
			if (array.Length != 4)
			{
				throw new ArgumentException("Invalid record string.");
			}
			int num = int.Parse(array[0]);
			Guid guid = Guid.Parse(array[1]);
			SPDocumentLibraryRestoreWorkItemState spdocumentLibraryRestoreWorkItemState = (SPDocumentLibraryRestoreWorkItemState)Enum.Parse(typeof(SPDocumentLibraryRestoreWorkItemState), array[2]);
			DateTime dateTime = DateTime.ParseExact(array[3], "u", CultureInfo.InvariantCulture);
			return new SPDocumentLibraryRestoreRecord(num, guid, spdocumentLibraryRestoreWorkItemState, dateTime);
		}

		// Token: 0x06014D6B RID: 85355 RVA: 0x00808C94 File Offset: 0x00806E94
		public static string GenerateRecordString(Guid restoreId, SPDocumentLibraryRestoreWorkItemState state, DateTime timeStamp)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(1);
			stringBuilder.Append(SPDocumentLibraryRestoreRecord.Comma);
			stringBuilder.Append(restoreId.ToString());
			stringBuilder.Append(SPDocumentLibraryRestoreRecord.Comma);
			stringBuilder.Append(state);
			stringBuilder.Append(SPDocumentLibraryRestoreRecord.Comma);
			stringBuilder.Append(timeStamp.ToString("u", CultureInfo.InvariantCulture));
			return stringBuilder.ToString();
		}

		// Token: 0x0400D8D8 RID: 55512
		private const int currentVernsion = 1;

		// Token: 0x0400D8D9 RID: 55513
		private static char Comma = ',';
	}
}
