namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ssx : ULSEvent
{
	public ULSEvent_ssx(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, int int2)
	{
		Send((object)string0, (object)string1, (object)int2);
	}
}
