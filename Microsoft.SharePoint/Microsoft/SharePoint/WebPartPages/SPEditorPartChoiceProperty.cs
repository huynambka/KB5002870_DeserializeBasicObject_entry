using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F00 RID: 12032
	internal sealed class SPEditorPartChoiceProperty : SPEditorPartProperty
	{
		// Token: 0x0601D1BC RID: 119228 RVA: 0x009F7811 File Offset: 0x009F5A11
		public SPEditorPartChoiceProperty(string name, string displayName, bool requiresDesignerPermission, SPEditorPartChoicePropertyItem[] items)
			: base(name, displayName, requiresDesignerPermission)
		{
			this.m_Items = items;
		}

		// Token: 0x17009664 RID: 38500
		// (get) Token: 0x0601D1BD RID: 119229 RVA: 0x009F7824 File Offset: 0x009F5A24
		internal SPEditorPartChoicePropertyItem[] SPEditorPartChoicePropertyItems
		{
			get
			{
				return this.m_Items;
			}
		}

		// Token: 0x0601D1BE RID: 119230 RVA: 0x009F782C File Offset: 0x009F5A2C
		internal override SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs()
		{
			return new SPEditorPartChoicePropertySyncChangesEventArgs();
		}

		// Token: 0x04018776 RID: 100214
		internal SPEditorPartChoicePropertyItem[] m_Items;
	}
}
