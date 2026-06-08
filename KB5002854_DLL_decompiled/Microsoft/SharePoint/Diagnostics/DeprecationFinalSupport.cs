namespace Microsoft.SharePoint.Diagnostics;

internal sealed class DeprecationFinalSupport : SqlExtendedEvent
{
	public string Feature { get; set; }

	public string Message { get; set; }

	public override string EventName => "sqlserver.deprecation_final_support";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Feature = value;
			break;
		case 1:
			Message = value;
			break;
		}
	}
}
