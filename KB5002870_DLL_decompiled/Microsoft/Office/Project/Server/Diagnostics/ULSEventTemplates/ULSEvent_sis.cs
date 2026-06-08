namespace Microsoft.Office.Project.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_sis : ULSEvent
{
	public ULSEvent_sis(uint value)
		: base(value)
	{
	}

	public void Send(string string0, int int1, string string2)
	{
		Send((object)string0, (object)int1, (object)string2);
	}
}
