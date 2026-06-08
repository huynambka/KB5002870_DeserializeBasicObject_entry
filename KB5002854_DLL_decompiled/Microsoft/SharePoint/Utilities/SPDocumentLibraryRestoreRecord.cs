using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Utilities;

internal class SPDocumentLibraryRestoreRecord
{
	private const int currentVernsion = 1;

	private static char Comma = ',';

	private int Version { get; set; }

	public Guid RestoreId { get; set; }

	public SPDocumentLibraryRestoreWorkItemState State { get; set; }

	public DateTime TimeStamp { get; set; }

	private SPDocumentLibraryRestoreRecord(int version, Guid restoreId, SPDocumentLibraryRestoreWorkItemState state, DateTime timeStamp)
	{
		RestoreId = restoreId;
		State = state;
		TimeStamp = timeStamp;
	}

	public static SPDocumentLibraryRestoreRecord Parse(string recordString)
	{
		if (string.IsNullOrEmpty(recordString))
		{
			return new SPDocumentLibraryRestoreRecord(1, Guid.Empty, SPDocumentLibraryRestoreWorkItemState.UnKnown, DateTime.MinValue);
		}
		string[] array = recordString.Split(Comma);
		if (array.Length != 4)
		{
			throw new ArgumentException("Invalid record string.");
		}
		int version = int.Parse(array[0]);
		Guid restoreId = Guid.Parse(array[1]);
		SPDocumentLibraryRestoreWorkItemState state = (SPDocumentLibraryRestoreWorkItemState)Enum.Parse(typeof(SPDocumentLibraryRestoreWorkItemState), array[2]);
		DateTime timeStamp = DateTime.ParseExact(array[3], "u", CultureInfo.InvariantCulture);
		return new SPDocumentLibraryRestoreRecord(version, restoreId, state, timeStamp);
	}

	public static string GenerateRecordString(Guid restoreId, SPDocumentLibraryRestoreWorkItemState state, DateTime timeStamp)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(1);
		stringBuilder.Append(Comma);
		stringBuilder.Append(restoreId.ToString());
		stringBuilder.Append(Comma);
		stringBuilder.Append(state);
		stringBuilder.Append(Comma);
		stringBuilder.Append(timeStamp.ToString("u", CultureInfo.InvariantCulture));
		return stringBuilder.ToString();
	}
}
