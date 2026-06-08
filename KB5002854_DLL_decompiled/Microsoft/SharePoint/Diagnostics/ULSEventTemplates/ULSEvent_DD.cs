using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_DD : ULSEvent
{
	public ULSEvent_DD(uint value)
		: base(value)
	{
	}

	public void Send(DateTime DateTime0, DateTime DateTime1)
	{
		Send((object)DateTime0, (object)DateTime1);
	}
}
