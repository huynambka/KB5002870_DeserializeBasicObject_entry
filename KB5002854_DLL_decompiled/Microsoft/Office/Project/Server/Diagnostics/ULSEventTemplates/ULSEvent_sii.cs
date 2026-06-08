namespace Microsoft.Office.Project.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_sii : ULSEvent
{
	public ULSEvent_sii(uint value)
		: base(value)
	{
	}

	public void Send(string string0, int int1, int int2)
	{
		Send((object)string0, (object)int1, (object)int2);
	}
}
