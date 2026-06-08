using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EFC RID: 12028
	internal sealed class SPEditorPartDateTimeProperty : SPEditorPartProperty
	{
		// Token: 0x0601D1B3 RID: 119219 RVA: 0x009F77B5 File Offset: 0x009F59B5
		public SPEditorPartDateTimeProperty(string name, string displayName, bool requiresDesignerPermission)
			: base(name, displayName, requiresDesignerPermission)
		{
		}

		// Token: 0x0601D1B4 RID: 119220 RVA: 0x009F77C0 File Offset: 0x009F59C0
		internal override SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs()
		{
			return new SPEditorPartDateTimePropertySyncChangesEventArgs();
		}
	}
}
