namespace Microsoft.Office.Project.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_isi : ULSEvent
{
	public ULSEvent_isi(uint value)
		: base(value)
	{
	}

	public void Send(int int0, string string1, int int2)
	{
		Send((object)int0, (object)string1, (object)int2);
	}
}
