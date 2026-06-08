namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_sxs : ULSEvent
{
	public ULSEvent_sxs(uint value)
		: base(value)
	{
	}

	public void Send(string string0, int int1, string string2)
	{
		Send((object)string0, (object)int1, (object)string2);
	}
}
