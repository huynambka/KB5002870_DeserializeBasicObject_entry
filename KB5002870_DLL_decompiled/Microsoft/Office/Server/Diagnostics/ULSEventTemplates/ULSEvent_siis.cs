namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_siis : ULSEvent
{
	public ULSEvent_siis(uint value)
		: base(value)
	{
	}

	public void Send(string string0, int int1, int int2, string string3)
	{
		Send((object)string0, (object)int1, (object)int2, (object)string3);
	}
}
