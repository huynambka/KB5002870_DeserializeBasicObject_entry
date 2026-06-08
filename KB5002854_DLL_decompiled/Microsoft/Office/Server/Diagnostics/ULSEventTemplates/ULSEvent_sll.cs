namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_sll : ULSEvent
{
	public ULSEvent_sll(uint value)
		: base(value)
	{
	}

	public void Send(string string0, long long1, long long2)
	{
		Send((object)string0, (object)long1, (object)long2);
	}
}
