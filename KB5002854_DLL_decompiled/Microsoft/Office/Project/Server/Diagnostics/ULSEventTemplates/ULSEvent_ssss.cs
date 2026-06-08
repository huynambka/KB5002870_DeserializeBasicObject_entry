namespace Microsoft.Office.Project.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ssss : ULSEvent
{
	public ULSEvent_ssss(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, string string2, string string3)
	{
		Send((object)string0, (object)string1, (object)string2, (object)string3);
	}
}
