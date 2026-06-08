using System;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000877 RID: 2167
	[Guid("A37630D9-3D77-448f-BA5B-8F0117DA9656")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPDataRetrievalProvider : SPAutoSerializingObject
	{
		// Token: 0x170018E9 RID: 6377
		// (get) Token: 0x06005900 RID: 22784 RVA: 0x002ACA1D File Offset: 0x002AAC1D
		// (set) Token: 0x06005901 RID: 22785 RVA: 0x002ACA25 File Offset: 0x002AAC25
		public bool Enabled
		{
			get
			{
				return this.m_Enabled;
			}
			set
			{
				this.m_Enabled = value;
			}
		}

		// Token: 0x170018EA RID: 6378
		// (get) Token: 0x06005902 RID: 22786 RVA: 0x002ACA2E File Offset: 0x002AAC2E
		// (set) Token: 0x06005903 RID: 22787 RVA: 0x002ACA36 File Offset: 0x002AAC36
		public int MaximumResponseSize
		{
			get
			{
				return this.m_MaxResponseSize;
			}
			set
			{
				this.m_MaxResponseSize = value;
			}
		}

		// Token: 0x170018EB RID: 6379
		// (get) Token: 0x06005904 RID: 22788 RVA: 0x002ACA3F File Offset: 0x002AAC3F
		// (set) Token: 0x06005905 RID: 22789 RVA: 0x002ACA47 File Offset: 0x002AAC47
		public bool UpdateAllowed
		{
			get
			{
				return this.m_Update;
			}
			set
			{
				this.m_Update = value;
			}
		}

		// Token: 0x170018EC RID: 6380
		// (get) Token: 0x06005906 RID: 22790 RVA: 0x002ACA50 File Offset: 0x002AAC50
		// (set) Token: 0x06005907 RID: 22791 RVA: 0x002ACA58 File Offset: 0x002AAC58
		public int RequestTimeout
		{
			get
			{
				return this.m_Timeout;
			}
			set
			{
				this.m_Timeout = value;
			}
		}

		// Token: 0x170018ED RID: 6381
		// (get) Token: 0x06005908 RID: 22792 RVA: 0x002ACA61 File Offset: 0x002AAC61
		// (set) Token: 0x06005909 RID: 22793 RVA: 0x002ACA69 File Offset: 0x002AAC69
		public bool DataSourceControlEnabled
		{
			get
			{
				return this.m_dataSrcCtrlEnabled;
			}
			set
			{
				this.m_dataSrcCtrlEnabled = value;
			}
		}

		// Token: 0x170018EE RID: 6382
		// (get) Token: 0x0600590A RID: 22794 RVA: 0x002ACA72 File Offset: 0x002AAC72
		public Collection<string> OleDbProviders
		{
			get
			{
				return this.m_OleDbProviders;
			}
		}

		// Token: 0x0400361B RID: 13851
		[Persisted]
		private bool m_Enabled = true;

		// Token: 0x0400361C RID: 13852
		[Persisted]
		private int m_MaxResponseSize = 10000;

		// Token: 0x0400361D RID: 13853
		[Persisted]
		private bool m_Update;

		// Token: 0x0400361E RID: 13854
		[Persisted]
		private int m_Timeout = 30;

		// Token: 0x0400361F RID: 13855
		[Persisted]
		private bool m_dataSrcCtrlEnabled = true;

		// Token: 0x04003620 RID: 13856
		[Persisted]
		private Collection<string> m_OleDbProviders = new Collection<string>();
	}
}
