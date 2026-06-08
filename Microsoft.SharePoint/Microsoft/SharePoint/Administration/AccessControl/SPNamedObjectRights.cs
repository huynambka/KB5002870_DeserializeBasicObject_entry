using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x0200078D RID: 1933
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPNamedObjectRights : INamedAccessRights
	{
		// Token: 0x06004B4B RID: 19275 RVA: 0x0024B637 File Offset: 0x00249837
		internal SPNamedObjectRights(string name, SPObjectRights rights)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (rights == null)
			{
				throw new ArgumentNullException("rights");
			}
			this.m_Name = name;
			this.m_Rights = rights;
		}

		// Token: 0x06004B4C RID: 19276 RVA: 0x0024B669 File Offset: 0x00249869
		internal SPNamedObjectRights(SPStandardRightsName name, SPObjectRights rights)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (rights == null)
			{
				throw new ArgumentNullException("rights");
			}
			this.m_Name = name.ResourceId;
			this.m_IsResourceId = true;
			this.m_Rights = rights;
		}

		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x06004B4D RID: 19277 RVA: 0x0024B6A8 File Offset: 0x002498A8
		public virtual string Name
		{
			get
			{
				string text;
				if (this.m_IsResourceId)
				{
					text = SPResource.GetString(this.m_Name, new object[0]);
				}
				else
				{
					text = this.m_Name;
				}
				return text;
			}
		}

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x06004B4E RID: 19278 RVA: 0x0024B6D9 File Offset: 0x002498D9
		public virtual SPObjectRights Rights
		{
			get
			{
				return this.m_Rights;
			}
		}

		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x06004B4F RID: 19279 RVA: 0x0024B6E1 File Offset: 0x002498E1
		string INamedAccessRights.Name
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x06004B50 RID: 19280 RVA: 0x0024B6E9 File Offset: 0x002498E9
		IAccessRights INamedAccessRights.AccessRights
		{
			get
			{
				return this.Rights;
			}
		}

		// Token: 0x04002E98 RID: 11928
		private bool m_IsResourceId;

		// Token: 0x04002E99 RID: 11929
		private string m_Name;

		// Token: 0x04002E9A RID: 11930
		private SPObjectRights m_Rights;
	}
}
