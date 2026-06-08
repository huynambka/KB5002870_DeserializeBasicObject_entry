using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200132B RID: 4907
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPCopyDestination
	{
		// Token: 0x0600C448 RID: 50248 RVA: 0x004F40D3 File Offset: 0x004F22D3
		private SPCopyDestination()
		{
		}

		// Token: 0x0600C449 RID: 50249 RVA: 0x004F40DC File Offset: 0x004F22DC
		internal SPCopyDestination(SPCopyDestinationCollection coll, string url, Guid id, SPCopyDestinationType t, string com, int cb, int mb)
		{
			if (url == null || url.Length == 0)
			{
				throw new ArgumentException();
			}
			SPCopy.EnsureValidUrl(url, false);
			this.m_url = url;
			this.m_id = id;
			this.m_comment = com;
			this.m_type = t;
			this.m_locColl = coll;
			this.m_modifiedById = mb;
			this.m_createdById = cb;
		}

		// Token: 0x0600C44A RID: 50250 RVA: 0x004F4140 File Offset: 0x004F2340
		private void OnModification()
		{
			SPWeb web = this.m_locColl.ParentListItem.ParentList.Lists.Web;
			this.m_modifiedById = web.CurrentUser.ID;
			this.m_locColl.MakeDirty();
		}

		// Token: 0x17003AEB RID: 15083
		// (get) Token: 0x0600C44B RID: 50251 RVA: 0x004F4184 File Offset: 0x004F2384
		// (set) Token: 0x0600C44C RID: 50252 RVA: 0x004F418C File Offset: 0x004F238C
		public string Url
		{
			get
			{
				return this.m_url;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				SPCopy.EnsureValidUrl(value, false);
				string text;
				string text2;
				SPCopy.SplitCopyDestUrl(this.m_url, out text, out text2);
				this.m_url = value;
				this.OnModification();
			}
		}

		// Token: 0x17003AEC RID: 15084
		// (get) Token: 0x0600C44D RID: 50253 RVA: 0x004F41C0 File Offset: 0x004F23C0
		public string LeafName
		{
			get
			{
				string text = null;
				string text2 = null;
				SPCopy.SplitCopyDestUrl(this.m_url, out text, out text2);
				return text2;
			}
		}

		// Token: 0x17003AED RID: 15085
		// (get) Token: 0x0600C44E RID: 50254 RVA: 0x004F41E4 File Offset: 0x004F23E4
		public string FolderUrl
		{
			get
			{
				string text;
				string text2;
				SPCopy.SplitCopyDestUrl(this.m_url, out text, out text2);
				return text;
			}
		}

		// Token: 0x17003AEE RID: 15086
		// (get) Token: 0x0600C44F RID: 50255 RVA: 0x004F4201 File Offset: 0x004F2401
		// (set) Token: 0x0600C450 RID: 50256 RVA: 0x004F4209 File Offset: 0x004F2409
		public SPCopyDestinationType Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
				this.OnModification();
			}
		}

		// Token: 0x17003AEF RID: 15087
		// (get) Token: 0x0600C451 RID: 50257 RVA: 0x004F4218 File Offset: 0x004F2418
		public int ModifiedBy
		{
			get
			{
				return this.m_modifiedById;
			}
		}

		// Token: 0x17003AF0 RID: 15088
		// (get) Token: 0x0600C452 RID: 50258 RVA: 0x004F4220 File Offset: 0x004F2420
		public int CreatedBy
		{
			get
			{
				return this.m_createdById;
			}
		}

		// Token: 0x17003AF1 RID: 15089
		// (get) Token: 0x0600C453 RID: 50259 RVA: 0x004F4228 File Offset: 0x004F2428
		public Guid Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17003AF2 RID: 15090
		// (get) Token: 0x0600C454 RID: 50260 RVA: 0x004F4230 File Offset: 0x004F2430
		// (set) Token: 0x0600C455 RID: 50261 RVA: 0x004F4238 File Offset: 0x004F2438
		public string Comment
		{
			get
			{
				return this.m_comment;
			}
			set
			{
				this.m_comment = value;
				this.OnModification();
			}
		}

		// Token: 0x17003AF3 RID: 15091
		// (get) Token: 0x0600C456 RID: 50262 RVA: 0x004F4247 File Offset: 0x004F2447
		public SPCopyDestinationCollection Collection
		{
			get
			{
				return this.m_locColl;
			}
		}

		// Token: 0x04007312 RID: 29458
		private SPCopyDestinationCollection m_locColl;

		// Token: 0x04007313 RID: 29459
		private string m_url;

		// Token: 0x04007314 RID: 29460
		private int m_modifiedById;

		// Token: 0x04007315 RID: 29461
		private int m_createdById;

		// Token: 0x04007316 RID: 29462
		private Guid m_id;

		// Token: 0x04007317 RID: 29463
		private SPCopyDestinationType m_type;

		// Token: 0x04007318 RID: 29464
		private string m_comment;
	}
}
