using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FiletableNsoError : SqlDenaliExtendedEvent
{
	public int Hresult { get; set; }

	public uint LineNumber { get; set; }

	public string FileName { get; set; }

	public string FunctionName { get; set; }

	public string ErrorString { get; set; }

	public override string EventName => "filestream.filetable_nso_error";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LineNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			FileName = value;
			break;
		case 3:
			FunctionName = value;
			break;
		case 4:
			ErrorString = value;
			break;
		}
	}
}
