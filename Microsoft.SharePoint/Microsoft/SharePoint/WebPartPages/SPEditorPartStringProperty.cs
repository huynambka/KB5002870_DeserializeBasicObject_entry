using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EFA RID: 12026
	internal sealed class SPEditorPartStringProperty : SPEditorPartProperty
	{
		// Token: 0x0601D1AE RID: 119214 RVA: 0x009F7734 File Offset: 0x009F5934
		public SPEditorPartStringProperty(string name, string displayName, bool requiresDesignerPermission)
			: base(name, displayName, requiresDesignerPermission)
		{
		}

		// Token: 0x0601D1AF RID: 119215 RVA: 0x009F773F File Offset: 0x009F593F
		internal override SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs()
		{
			return new SPEditorPartStringPropertySyncChangesEventArgs();
		}
	}
}
