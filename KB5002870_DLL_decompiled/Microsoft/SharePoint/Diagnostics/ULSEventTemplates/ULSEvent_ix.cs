namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ix : ULSEvent
{
	public ULSEvent_ix(uint value)
		: base(value)
	{
	}

	public void Send(int int0, int int1)
	{
		Send((object)int0, (object)int1);
	}
}
