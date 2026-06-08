namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_lssss : ULSEvent
{
	public ULSEvent_lssss(uint value)
		: base(value)
	{
	}

	public void Send(long long0, string string1, string string2, string string3, string string4)
	{
		Send((object)long0, (object)string1, (object)string2, (object)string3, (object)string4);
	}
}
