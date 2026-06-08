namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ssssssx : ULSEvent
{
	public ULSEvent_ssssssx(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, string string2, string string3, string string4, string string5, int int6)
	{
		Send((object)string0, (object)string1, (object)string2, (object)string3, (object)string4, (object)string5, (object)int6);
	}
}
