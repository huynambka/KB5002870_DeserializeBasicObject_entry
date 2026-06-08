namespace Microsoft.Office.Project.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_s : ULSEvent
{
	public ULSEvent_s(uint value)
		: base(value)
	{
	}

	public void Send(string string0)
	{
		Send((object)string0);
	}
}
