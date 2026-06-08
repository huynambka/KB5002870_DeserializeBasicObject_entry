using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrFilestreamUndoInplaceUpdate : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public int RootId { get; set; }

	public string TransactionId { get; set; }

	public string FilePath { get; set; }

	public override string EventName => "sqlserver.hadr_filestream_undo_inplace_update";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RootId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TransactionId = value;
			break;
		case 3:
			FilePath = value;
			break;
		}
	}
}
