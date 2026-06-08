namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_sxsss : ULSEvent
{
	public ULSEvent_sxsss(uint value)
		: base(value)
	{
	}

	public void Send(string string0, int int1, string string2, string string3, string string4)
	{
		Send((object)string0, (object)int1, (object)string2, (object)string3, (object)string4);
	}
}
