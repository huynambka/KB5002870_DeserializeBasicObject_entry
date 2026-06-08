using System;

namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_Dsssssiii : ULSEvent
{
	public ULSEvent_Dsssssiii(uint value)
		: base(value)
	{
	}

	public void Send(DateTime DateTime0, string string1, string string2, string string3, string string4, string string5, int int6, int int7, int int8)
	{
		Send((object)DateTime0, (object)string1, (object)string2, (object)string3, (object)string4, (object)string5, (object)int6, (object)int7, (object)int8);
	}
}
