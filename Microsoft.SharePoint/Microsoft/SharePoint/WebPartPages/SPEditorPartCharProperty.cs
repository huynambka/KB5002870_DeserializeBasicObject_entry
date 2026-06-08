using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EFD RID: 12029
	internal sealed class SPEditorPartCharProperty : SPEditorPartProperty
	{
		// Token: 0x0601D1B5 RID: 119221 RVA: 0x009F77C7 File Offset: 0x009F59C7
		public SPEditorPartCharProperty(string name, string displayName, bool requiresDesignerPermission)
			: base(name, displayName, requiresDesignerPermission)
		{
		}

		// Token: 0x0601D1B6 RID: 119222 RVA: 0x009F77D2 File Offset: 0x009F59D2
		internal override SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs()
		{
			return new SPEditorPartCharPropertySyncChangesEventArgs();
		}
	}
}
