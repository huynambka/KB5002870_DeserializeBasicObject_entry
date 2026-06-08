namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_issi : ULSEvent
{
	public ULSEvent_issi(uint value)
		: base(value)
	{
	}

	public void Send(int int0, string string1, string string2, int int3)
	{
		Send((object)int0, (object)string1, (object)string2, (object)int3);
	}
}
