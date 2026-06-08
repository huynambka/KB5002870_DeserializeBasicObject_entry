namespace Microsoft.Office.Project.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ss : ULSEvent
{
	public ULSEvent_ss(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1)
	{
		Send((object)string0, (object)string1);
	}
}
