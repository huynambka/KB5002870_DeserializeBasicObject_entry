using System;

namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_Dssiiiissssss : ULSEvent
{
	public ULSEvent_Dssiiiissssss(uint value)
		: base(value)
	{
	}

	public void Send(DateTime DateTime0, string string1, string string2, int int3, int int4, int int5, int int6, string string7, string string8, string string9, string string10, string string11, string string12)
	{
		Send((object)DateTime0, (object)string1, (object)string2, (object)int3, (object)int4, (object)int5, (object)int6, (object)string7, (object)string8, (object)string9, (object)string10, (object)string11, (object)string12);
	}
}
