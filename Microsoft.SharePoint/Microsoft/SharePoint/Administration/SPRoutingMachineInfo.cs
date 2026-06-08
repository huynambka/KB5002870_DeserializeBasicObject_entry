using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B04 RID: 2820
	[Guid("5D2E99EB-B6E3-476A-B384-B79BCEF67349")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPRoutingMachineInfo : SPPersistedObject
	{
		// Token: 0x17002365 RID: 9061
		// (get) Token: 0x06007975 RID: 31093 RVA: 0x00382487 File Offset: 0x00380687
		// (set) Token: 0x06007976 RID: 31094 RVA: 0x0038248F File Offset: 0x0038068F
		public SPRoutingMachineAvailability Availability
		{
			get
			{
				return this.m_Availability;
			}
			set
			{
				this.m_Availability = value;
			}
		}

		// Token: 0x17002366 RID: 9062
		// (get) Token: 0x06007977 RID: 31095 RVA: 0x00382498 File Offset: 0x00380698
		// (set) Token: 0x06007978 RID: 31096 RVA: 0x003824A0 File Offset: 0x003806A0
		internal bool DisableConnectionGrouping
		{
			get
			{
				return this.m_DisableConnectionGrouping;
			}
			set
			{
				this.m_DisableConnectionGrouping = value;
			}
		}

		// Token: 0x17002367 RID: 9063
		// (get) Token: 0x06007979 RID: 31097 RVA: 0x003824A9 File Offset: 0x003806A9
		// (set) Token: 0x0600797A RID: 31098 RVA: 0x003824B1 File Offset: 0x003806B1
		public double StaticWeighting
		{
			get
			{
				return this.m_StaticWeighting;
			}
			set
			{
				this.m_StaticWeighting = value;
			}
		}

		// Token: 0x17002368 RID: 9064
		// (get) Token: 0x0600797B RID: 31099 RVA: 0x003824BA File Offset: 0x003806BA
		// (set) Token: 0x0600797C RID: 31100 RVA: 0x003824C2 File Offset: 0x003806C2
		public SPRoutingOutgoingScheme OutgoingScheme
		{
			get
			{
				return this.m_OutgoingScheme;
			}
			set
			{
				this.m_OutgoingScheme = value;
			}
		}

		// Token: 0x17002369 RID: 9065
		// (get) Token: 0x0600797D RID: 31101 RVA: 0x003824CC File Offset: 0x003806CC
		// (set) Token: 0x0600797E RID: 31102 RVA: 0x003824F8 File Offset: 0x003806F8
		public int? OutgoingPort
		{
			get
			{
				int? num = null;
				if (this.m_OutgoingPort > 0)
				{
					num = new int?(this.m_OutgoingPort);
				}
				return num;
			}
			set
			{
				int num = -1;
				if (value != null)
				{
					num = value.Value;
				}
				this.m_OutgoingPort = num;
			}
		}

		// Token: 0x1700236A RID: 9066
		// (get) Token: 0x0600797F RID: 31103 RVA: 0x0038251F File Offset: 0x0038071F
		// (set) Token: 0x06007980 RID: 31104 RVA: 0x00382527 File Offset: 0x00380727
		public string OutgoingHost
		{
			get
			{
				return this.m_OutgoingHost;
			}
			set
			{
				this.m_OutgoingHost = value;
			}
		}

		// Token: 0x1700236B RID: 9067
		// (get) Token: 0x06007981 RID: 31105 RVA: 0x00382530 File Offset: 0x00380730
		// (set) Token: 0x06007982 RID: 31106 RVA: 0x00382538 File Offset: 0x00380738
		public TimeSpan PingTimeout
		{
			get
			{
				return this.m_PingTimeout;
			}
			set
			{
				if (value <= TimeSpan.Zero)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_PingTimeout = value;
			}
		}

		// Token: 0x1700236C RID: 9068
		// (get) Token: 0x06007983 RID: 31107 RVA: 0x00382559 File Offset: 0x00380759
		// (set) Token: 0x06007984 RID: 31108 RVA: 0x00382561 File Offset: 0x00380761
		public bool PingEnabled
		{
			get
			{
				return this.m_PingEnabled;
			}
			set
			{
				this.m_PingEnabled = value;
			}
		}

		// Token: 0x06007985 RID: 31109 RVA: 0x0038256A File Offset: 0x0038076A
		protected SPRoutingMachineInfo()
		{
		}

		// Token: 0x06007986 RID: 31110 RVA: 0x003825A4 File Offset: 0x003807A4
		protected SPRoutingMachineInfo(string name, SPRequestManagementSettings parent, Guid id)
			: base(SPRoutingMachineInfo.GetMachineAddress(name), parent, id)
		{
		}

		// Token: 0x06007987 RID: 31111 RVA: 0x003825F0 File Offset: 0x003807F0
		internal static string GetMachineAddress(string input)
		{
			return input.ToUpperInvariant();
		}

		// Token: 0x040044FC RID: 17660
		[Persisted]
		private SPRoutingMachineAvailability m_Availability;

		// Token: 0x040044FD RID: 17661
		[Persisted]
		private bool m_DisableConnectionGrouping;

		// Token: 0x040044FE RID: 17662
		[Persisted]
		private SPRoutingOutgoingScheme m_OutgoingScheme;

		// Token: 0x040044FF RID: 17663
		[Persisted]
		private int m_OutgoingPort = -1;

		// Token: 0x04004500 RID: 17664
		[Persisted]
		private string m_OutgoingHost;

		// Token: 0x04004501 RID: 17665
		[Persisted]
		private double m_StaticWeighting = 1.0;

		// Token: 0x04004502 RID: 17666
		[Persisted]
		private TimeSpan m_PingTimeout = TimeSpan.FromSeconds(1.0);

		// Token: 0x04004503 RID: 17667
		[Persisted]
		private bool m_PingEnabled = true;
	}
}
