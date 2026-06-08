using System;

namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_GsGGsi : ULSEvent
{
	public ULSEvent_GsGGsi(uint value)
		: base(value)
	{
	}

	public void Send(Guid Guid0, string string1, Guid Guid2, Guid Guid3, string string4, int int5)
	{
		Send((object)Guid0, (object)string1, (object)Guid2, (object)Guid3, (object)string4, (object)int5);
	}
}
