using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class Login : SqlDenaliExtendedEvent
{
	public bool IsCached { get; set; }

	public bool IsDac { get; set; }

	public uint DatabaseId { get; set; }

	public uint PacketSize { get; set; }

	public byte[] Options { get; set; }

	public string OptionsText { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.login";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			IsCached = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IsDac = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PacketSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Options = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 5:
			OptionsText = value;
			break;
		case 6:
			DatabaseName = value;
			break;
		}
	}
}
