using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000727 RID: 1831
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppDomain : SPAutoSerializingObject
	{
		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x0600476C RID: 18284 RVA: 0x00232031 File Offset: 0x00230231
		public string AppDomain
		{
			get
			{
				return this.m_AppDomain;
			}
		}

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x0600476D RID: 18285 RVA: 0x00232039 File Offset: 0x00230239
		public SPUrlZone UrlZone
		{
			get
			{
				return this.m_Zone;
			}
		}

		// Token: 0x1700139A RID: 5018
		// (get) Token: 0x0600476E RID: 18286 RVA: 0x00232041 File Offset: 0x00230241
		public int Port
		{
			get
			{
				return this.m_Port;
			}
		}

		// Token: 0x1700139B RID: 5019
		// (get) Token: 0x0600476F RID: 18287 RVA: 0x00232049 File Offset: 0x00230249
		public bool IsSchemeSSL
		{
			get
			{
				return this.m_bSSL;
			}
		}

		// Token: 0x1700139C RID: 5020
		// (get) Token: 0x06004770 RID: 18288 RVA: 0x00232051 File Offset: 0x00230251
		internal SPAppDomainCollection Collection
		{
			get
			{
				return this.m_Collection;
			}
		}

		// Token: 0x1700139D RID: 5021
		// (get) Token: 0x06004771 RID: 18289 RVA: 0x00232059 File Offset: 0x00230259
		// (set) Token: 0x06004772 RID: 18290 RVA: 0x00232061 File Offset: 0x00230261
		internal bool CreatedBindingInIIS
		{
			get
			{
				return this.m_bCreatedBindingInIIS;
			}
			set
			{
				this.m_bCreatedBindingInIIS = value;
			}
		}

		// Token: 0x06004773 RID: 18291 RVA: 0x0023206A File Offset: 0x0023026A
		public SPAppDomain()
		{
		}

		// Token: 0x06004774 RID: 18292 RVA: 0x00232074 File Offset: 0x00230274
		public SPAppDomain(string appDomain, SPUrlZone urlZone, int port, bool isSchemeSSL)
		{
			if (!SPAppDomain.IsValidAppDomain(appDomain))
			{
				throw new ArgumentException(SPResource.GetString("InvalidParametersForAppDomain", new object[] { appDomain }));
			}
			this.m_AppDomain = appDomain;
			this.m_Zone = urlZone;
			this.m_Port = port;
			this.m_bSSL = isSchemeSSL;
		}

		// Token: 0x06004775 RID: 18293 RVA: 0x002320C8 File Offset: 0x002302C8
		public static List<SPAppDomain> Lookup(string appDomain)
		{
			if (SPFarm.Local == null)
			{
				return null;
			}
			return SPAppDomain.LookupCore(appDomain, SPFarm.Local);
		}

		// Token: 0x06004776 RID: 18294 RVA: 0x002320E4 File Offset: 0x002302E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			SPAppDomain spappDomain = obj as SPAppDomain;
			return spappDomain != null && this.AppDomain.Equals(spappDomain.AppDomain) && this.Port.Equals(spappDomain.Port);
		}

		// Token: 0x06004777 RID: 18295 RVA: 0x00232126 File Offset: 0x00230326
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.m_AppDomain.GetHashCode();
		}

		// Token: 0x06004778 RID: 18296 RVA: 0x00232133 File Offset: 0x00230333
		internal static List<SPAppDomain> LookupCore(string appDomain, SPFarm farm)
		{
			return farm.AppDomainCollections.LookupAppDomainList(appDomain);
		}

		// Token: 0x06004779 RID: 18297 RVA: 0x00232141 File Offset: 0x00230341
		internal static bool IsValidAppDomain(string appDomain)
		{
			return SPAppDomain.ValidAppDomainCharsRegex.IsMatch(appDomain) && appDomain.Length < 255;
		}

		// Token: 0x0600477A RID: 18298 RVA: 0x0023215F File Offset: 0x0023035F
		internal static bool IsValidUrlZone(SPUrlZone urlZone)
		{
			return urlZone >= SPUrlZone.Default && urlZone <= SPUrlZone.Extranet;
		}

		// Token: 0x0600477B RID: 18299 RVA: 0x0023216C File Offset: 0x0023036C
		internal void SetCollection(SPAppDomainCollection value)
		{
			this.m_Collection = value;
		}

		// Token: 0x04002CDB RID: 11483
		[Persisted]
		private string m_AppDomain;

		// Token: 0x04002CDC RID: 11484
		[Persisted]
		private SPUrlZone m_Zone;

		// Token: 0x04002CDD RID: 11485
		[Persisted]
		private int m_Port;

		// Token: 0x04002CDE RID: 11486
		[Persisted]
		private bool m_bSSL;

		// Token: 0x04002CDF RID: 11487
		[Persisted]
		private bool m_bCreatedBindingInIIS;

		// Token: 0x04002CE0 RID: 11488
		private SPAppDomainCollection m_Collection;

		// Token: 0x04002CE1 RID: 11489
		private static readonly Regex ValidAppDomainCharsRegex = new Regex("^[A-Za-z0-9\\-][A-Za-z0-9\\-\\.]*$|");
	}
}
