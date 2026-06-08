namespace Microsoft.Office.Project.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ssssss : ULSEvent
{
	public ULSEvent_ssssss(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, string string2, string string3, string string4, string string5)
	{
		Send((object)string0, (object)string1, (object)string2, (object)string3, (object)string4, (object)string5);
	}
}
