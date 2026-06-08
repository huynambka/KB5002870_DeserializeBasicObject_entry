using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EFE RID: 12030
	internal sealed class SPEditorPartBoolProperty : SPEditorPartProperty
	{
		// Token: 0x0601D1B7 RID: 119223 RVA: 0x009F77D9 File Offset: 0x009F59D9
		public SPEditorPartBoolProperty(string name, string displayName, bool requiresDesignerPermission)
			: base(name, displayName, requiresDesignerPermission)
		{
		}

		// Token: 0x0601D1B8 RID: 119224 RVA: 0x009F77E4 File Offset: 0x009F59E4
		internal override SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs()
		{
			return new SPEditorPartBoolPropertySyncChangesEventArgs();
		}
	}
}
