namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ssxsis : ULSEvent
{
	public ULSEvent_ssxsis(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, int int2, string string3, int int4, string string5)
	{
		Send((object)string0, (object)string1, (object)int2, (object)string3, (object)int4, (object)string5);
	}
}
