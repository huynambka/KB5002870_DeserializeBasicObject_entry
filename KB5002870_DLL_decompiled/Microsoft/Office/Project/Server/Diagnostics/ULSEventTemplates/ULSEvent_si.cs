namespace Microsoft.Office.Project.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_si : ULSEvent
{
	public ULSEvent_si(uint value)
		: base(value)
	{
	}

	public void Send(string string0, int int1)
	{
		Send((object)string0, (object)int1);
	}
}
