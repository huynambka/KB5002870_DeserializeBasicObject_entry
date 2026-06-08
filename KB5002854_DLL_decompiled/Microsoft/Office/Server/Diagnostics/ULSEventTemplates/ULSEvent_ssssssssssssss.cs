namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ssssssssssssss : ULSEvent
{
	public ULSEvent_ssssssssssssss(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, string string2, string string3, string string4, string string5, string string6, string string7, string string8, string string9, string string10, string string11, string string12, string string13)
	{
		Send((object)string0, (object)string1, (object)string2, (object)string3, (object)string4, (object)string5, (object)string6, (object)string7, (object)string8, (object)string9, (object)string10, (object)string11, (object)string12, (object)string13);
	}
}
