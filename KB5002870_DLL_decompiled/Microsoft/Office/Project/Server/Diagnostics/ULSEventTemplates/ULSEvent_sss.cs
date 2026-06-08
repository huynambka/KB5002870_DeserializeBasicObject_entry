namespace Microsoft.Office.Project.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_sss : ULSEvent
{
	public ULSEvent_sss(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, string string2)
	{
		Send((object)string0, (object)string1, (object)string2);
	}
}
