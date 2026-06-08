using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000CDB RID: 3291
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class DatabaseProviderTypePersistedObject : SPPersistedObject
	{
		// Token: 0x06008D50 RID: 36176 RVA: 0x003E02EE File Offset: 0x003DE4EE
		public DatabaseProviderTypePersistedObject()
		{
		}

		// Token: 0x06008D51 RID: 36177 RVA: 0x003E02F6 File Offset: 0x003DE4F6
		public DatabaseProviderTypePersistedObject(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		// Token: 0x17002A4F RID: 10831
		// (get) Token: 0x06008D52 RID: 36178 RVA: 0x003E0301 File Offset: 0x003DE501
		// (set) Token: 0x06008D53 RID: 36179 RVA: 0x003E0309 File Offset: 0x003DE509
		public string ProviderAssemblyQualifiedTypeName
		{
			get
			{
				return this.providerAssemblyQualifiedTypeName;
			}
			set
			{
				this.providerAssemblyQualifiedTypeName = value;
			}
		}

		// Token: 0x17002A50 RID: 10832
		// (get) Token: 0x06008D54 RID: 36180 RVA: 0x003E0312 File Offset: 0x003DE512
		// (set) Token: 0x06008D55 RID: 36181 RVA: 0x003E031A File Offset: 0x003DE51A
		public string WindowsAzureProviderAssemblyQualifiedTypeName
		{
			get
			{
				return this.publicAzureProviderAssemblyQualifiedTypeName;
			}
			set
			{
				this.publicAzureProviderAssemblyQualifiedTypeName = value;
			}
		}

		// Token: 0x04004F18 RID: 20248
		[Persisted]
		private string providerAssemblyQualifiedTypeName;

		// Token: 0x04004F19 RID: 20249
		[Persisted]
		private string publicAzureProviderAssemblyQualifiedTypeName;
	}
}
