using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class RUMRaw : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string HN { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FN { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ST { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int RES { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int REE { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int FS { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int DLS { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int DLE { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int CS { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int CE { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SCS { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int RQS { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int RS { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int RE { get; private set; }

	public RUMRaw(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("HN", out var value))
		{
			HN = value as string;
		}
		if (entry.CustomProperties.TryGetValue("FN", out value))
		{
			FN = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ST", out value) && value is int)
		{
			ST = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("RES", out value) && value is int)
		{
			RES = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("REE", out value) && value is int)
		{
			REE = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("FS", out value) && value is int)
		{
			FS = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("DLS", out value) && value is int)
		{
			DLS = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("DLE", out value) && value is int)
		{
			DLE = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CS", out value) && value is int)
		{
			CS = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CE", out value) && value is int)
		{
			CE = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SCS", out value) && value is int)
		{
			SCS = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("RQS", out value) && value is int)
		{
			RQS = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("RS", out value) && value is int)
		{
			RS = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("RE", out value) && value is int)
		{
			RE = (int)value;
		}
	}
}
