using System;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002309 RID: 8969
	public sealed class SPRibbonQueryCommand : SPRibbonCommand
	{
		// Token: 0x06016041 RID: 90177 RVA: 0x0086B1B8 File Offset: 0x008693B8
		public SPRibbonQueryCommand(string commandId, bool state)
			: this(commandId, state, null)
		{
		}

		// Token: 0x06016042 RID: 90178 RVA: 0x0086B1C3 File Offset: 0x008693C3
		public SPRibbonQueryCommand(string commandId, bool state, string enabledStatement)
			: base(commandId, null, enabledStatement)
		{
			base.HandlerStatement = "properties.On = " + (state ? "true" : "false");
		}
	}
}
