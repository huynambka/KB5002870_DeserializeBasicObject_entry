using System;

namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_GsGGs : ULSEvent
{
	public ULSEvent_GsGGs(uint value)
		: base(value)
	{
	}

	public void Send(Guid Guid0, string string1, Guid Guid2, Guid Guid3, string string4)
	{
		Send((object)Guid0, (object)string1, (object)Guid2, (object)Guid3, (object)string4);
	}
}
