using System;

namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_Gsssssi : ULSEvent
{
	public ULSEvent_Gsssssi(uint value)
		: base(value)
	{
	}

	public void Send(Guid Guid0, string string1, string string2, string string3, string string4, string string5, int int6)
	{
		Send((object)Guid0, (object)string1, (object)string2, (object)string3, (object)string4, (object)string5, (object)int6);
	}
}
