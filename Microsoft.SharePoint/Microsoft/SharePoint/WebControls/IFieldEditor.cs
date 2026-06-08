using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022C6 RID: 8902
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IFieldEditor
	{
		// Token: 0x170067F7 RID: 26615
		// (get) Token: 0x06015D8D RID: 89485
		bool DisplayAsNewSection { get; }

		// Token: 0x06015D8E RID: 89486
		void InitializeWithField(SPField field);

		// Token: 0x06015D8F RID: 89487
		void OnSaveChange(SPField field, bool isNewField);
	}
}
