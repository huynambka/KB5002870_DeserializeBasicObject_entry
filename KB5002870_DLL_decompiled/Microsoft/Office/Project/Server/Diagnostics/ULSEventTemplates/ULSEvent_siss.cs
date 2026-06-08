namespace Microsoft.Office.Project.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_siss : ULSEvent
{
	public ULSEvent_siss(uint value)
		: base(value)
	{
	}

	public void Send(string string0, int int1, string string2, string string3)
	{
		Send((object)string0, (object)int1, (object)string2, (object)string3);
	}
}
