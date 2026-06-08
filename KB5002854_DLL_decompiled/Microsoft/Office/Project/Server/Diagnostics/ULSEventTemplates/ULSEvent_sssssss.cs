namespace Microsoft.Office.Project.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_sssssss : ULSEvent
{
	public ULSEvent_sssssss(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, string string2, string string3, string string4, string string5, string string6)
	{
		Send((object)string0, (object)string1, (object)string2, (object)string3, (object)string4, (object)string5, (object)string6);
	}
}
