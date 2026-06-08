namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_sssssx : ULSEvent
{
	public ULSEvent_sssssx(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, string string2, string string3, string string4, int int5)
	{
		Send((object)string0, (object)string1, (object)string2, (object)string3, (object)string4, (object)int5);
	}
}
