namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_i : ULSEvent
{
	public ULSEvent_i(uint value)
		: base(value)
	{
	}

	public void Send(int int0)
	{
		Send((object)int0);
	}
}
internal sealed class ULSEvent_I : ULSEvent
{
	public ULSEvent_I(uint value)
		: base(value)
	{
	}

	public void Send(uint uint0)
	{
		Send((object)uint0);
	}
}
