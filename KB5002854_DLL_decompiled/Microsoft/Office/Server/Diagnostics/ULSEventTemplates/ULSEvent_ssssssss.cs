namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ssssssss : ULSEvent
{
	public ULSEvent_ssssssss(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, string string2, string string3, string string4, string string5, string string6, string string7)
	{
		Send((object)string0, (object)string1, (object)string2, (object)string3, (object)string4, (object)string5, (object)string6, (object)string7);
	}
}
