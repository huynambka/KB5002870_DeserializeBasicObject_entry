namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_Lss : ULSEvent
{
	public ULSEvent_Lss(uint value)
		: base(value)
	{
	}

	public void Send(ulong ulong0, string string1, string string2)
	{
		Send((object)ulong0, (object)string1, (object)string2);
	}
}
internal sealed class ULSEvent_lss : ULSEvent
{
	public ULSEvent_lss(uint value)
		: base(value)
	{
	}

	public void Send(long long0, string string1, string string2)
	{
		Send((object)long0, (object)string1, (object)string2);
	}
}
