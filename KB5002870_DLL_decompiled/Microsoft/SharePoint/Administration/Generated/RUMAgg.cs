using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class RUMAgg : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string HN { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string IT { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int TN { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int CN { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SD { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int MD { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SDNS { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SC { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NC { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SRQ { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SR { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int FTE { get; private set; }

	public RUMAgg(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("HN", out var value))
		{
			HN = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IT", out value))
		{
			IT = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TN", out value) && value is int)
		{
			TN = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CN", out value) && value is int)
		{
			CN = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SD", out value) && value is int)
		{
			SD = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("MD", out value) && value is int)
		{
			MD = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SDNS", out value) && value is int)
		{
			SDNS = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SC", out value) && value is int)
		{
			SC = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("NC", out value) && value is int)
		{
			NC = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SRQ", out value) && value is int)
		{
			SRQ = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SR", out value) && value is int)
		{
			SR = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("FTE", out value) && value is int)
		{
			FTE = (int)value;
		}
	}
}
