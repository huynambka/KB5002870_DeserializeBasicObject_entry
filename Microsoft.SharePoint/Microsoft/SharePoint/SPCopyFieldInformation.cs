using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001325 RID: 4901
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPCopyFieldInformation
	{
		// Token: 0x17003AE2 RID: 15074
		// (get) Token: 0x0600C410 RID: 50192 RVA: 0x004F2315 File Offset: 0x004F0515
		// (set) Token: 0x0600C411 RID: 50193 RVA: 0x004F231D File Offset: 0x004F051D
		public string DisplayName
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x17003AE3 RID: 15075
		// (get) Token: 0x0600C412 RID: 50194 RVA: 0x004F2326 File Offset: 0x004F0526
		// (set) Token: 0x0600C413 RID: 50195 RVA: 0x004F232E File Offset: 0x004F052E
		public string InternalName
		{
			get
			{
				return this.m_internalName;
			}
			set
			{
				this.m_internalName = value;
			}
		}

		// Token: 0x17003AE4 RID: 15076
		// (get) Token: 0x0600C414 RID: 50196 RVA: 0x004F2337 File Offset: 0x004F0537
		// (set) Token: 0x0600C415 RID: 50197 RVA: 0x004F233F File Offset: 0x004F053F
		public Guid Id
		{
			get
			{
				return this.m_id;
			}
			set
			{
				this.m_id = value;
			}
		}

		// Token: 0x17003AE5 RID: 15077
		// (get) Token: 0x0600C416 RID: 50198 RVA: 0x004F2348 File Offset: 0x004F0548
		// (set) Token: 0x0600C417 RID: 50199 RVA: 0x004F2350 File Offset: 0x004F0550
		public object Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.m_value = value;
			}
		}

		// Token: 0x17003AE6 RID: 15078
		// (get) Token: 0x0600C418 RID: 50200 RVA: 0x004F2359 File Offset: 0x004F0559
		// (set) Token: 0x0600C419 RID: 50201 RVA: 0x004F2361 File Offset: 0x004F0561
		public SPFieldType Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x17003AE7 RID: 15079
		// (get) Token: 0x0600C41A RID: 50202 RVA: 0x004F236A File Offset: 0x004F056A
		// (set) Token: 0x0600C41B RID: 50203 RVA: 0x004F2372 File Offset: 0x004F0572
		public bool ReadOnlyField
		{
			get
			{
				return this.m_readOnly;
			}
			set
			{
				this.m_readOnly = value;
			}
		}

		// Token: 0x040072F4 RID: 29428
		private string m_name;

		// Token: 0x040072F5 RID: 29429
		private string m_internalName;

		// Token: 0x040072F6 RID: 29430
		private Guid m_id;

		// Token: 0x040072F7 RID: 29431
		private object m_value;

		// Token: 0x040072F8 RID: 29432
		private SPFieldType m_type;

		// Token: 0x040072F9 RID: 29433
		private bool m_readOnly;
	}
}
