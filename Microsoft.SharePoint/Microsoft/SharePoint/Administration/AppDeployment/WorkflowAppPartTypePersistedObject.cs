using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D26 RID: 3366
	[Guid("0382064A-1583-45FA-A1EC-E81DEBDA40A2")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class WorkflowAppPartTypePersistedObject : SPPersistedObject
	{
		// Token: 0x06008F9D RID: 36765 RVA: 0x003E5661 File Offset: 0x003E3861
		public WorkflowAppPartTypePersistedObject()
		{
		}

		// Token: 0x06008F9E RID: 36766 RVA: 0x003E5669 File Offset: 0x003E3869
		public WorkflowAppPartTypePersistedObject(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		// Token: 0x17002B0F RID: 11023
		// (get) Token: 0x06008F9F RID: 36767 RVA: 0x003E5674 File Offset: 0x003E3874
		// (set) Token: 0x06008FA0 RID: 36768 RVA: 0x003E567C File Offset: 0x003E387C
		public string AppPartAssemblyQualifiedTypeName
		{
			get
			{
				return this.appPartAssemblyQualifiedTypeName;
			}
			set
			{
				this.appPartAssemblyQualifiedTypeName = value;
			}
		}

		// Token: 0x0400504A RID: 20554
		[Persisted]
		private string appPartAssemblyQualifiedTypeName;
	}
}
