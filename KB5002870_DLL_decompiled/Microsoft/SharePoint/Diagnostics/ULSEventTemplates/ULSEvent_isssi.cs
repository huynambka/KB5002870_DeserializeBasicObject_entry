namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_isssi : ULSEvent
{
	public ULSEvent_isssi(uint value)
		: base(value)
	{
	}

	public void Send(int int0, string string1, string string2, string string3, int int4)
	{
		Send((object)int0, (object)string1, (object)string2, (object)string3, (object)int4);
	}
}
