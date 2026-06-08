using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001702 RID: 5890
	[ClientCallableType(Name = "SubwebQuery", ServerTypeId = "{e3a4d63c-876b-4e24-a972-7664437146fe}", ValueObject = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPSubwebQuery
	{
		// Token: 0x170049D7 RID: 18903
		// (get) Token: 0x0600F0C8 RID: 61640 RVA: 0x005E3BE8 File Offset: 0x005E1DE8
		// (set) Token: 0x0600F0C9 RID: 61641 RVA: 0x005E3BF0 File Offset: 0x005E1DF0
		[ClientCallable]
		[DefaultValue(-1)]
		public int WebTemplateFilter
		{
			get
			{
				return this.m_webTemplateFilter;
			}
			set
			{
				this.m_webTemplateFilter = value;
			}
		}

		// Token: 0x170049D8 RID: 18904
		// (get) Token: 0x0600F0CA RID: 61642 RVA: 0x005E3BF9 File Offset: 0x005E1DF9
		// (set) Token: 0x0600F0CB RID: 61643 RVA: 0x005E3C01 File Offset: 0x005E1E01
		[DefaultValue(-1)]
		[ClientCallable]
		public int ConfigurationFilter
		{
			get
			{
				return this.m_configurationFilter;
			}
			set
			{
				this.m_configurationFilter = value;
			}
		}

		// Token: 0x04009643 RID: 38467
		private int m_webTemplateFilter = -1;

		// Token: 0x04009644 RID: 38468
		private int m_configurationFilter = -1;
	}
}
