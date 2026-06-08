namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ssisisiis : ULSEvent
{
	public ULSEvent_ssisisiis(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, int int2, string string3, int int4, string string5, int int6, int int7, string string8)
	{
		Send((object)string0, (object)string1, (object)int2, (object)string3, (object)int4, (object)string5, (object)int6, (object)int7, (object)string8);
	}
}
