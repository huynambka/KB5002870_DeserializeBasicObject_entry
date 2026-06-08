using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C71 RID: 3185
	internal sealed class SPIisApplicationPoolSettings
	{
		// Token: 0x060088B9 RID: 35001 RVA: 0x003C5443 File Offset: 0x003C3643
		public SPIisApplicationPoolSettings()
		{
		}

		// Token: 0x170028E4 RID: 10468
		// (get) Token: 0x060088BA RID: 35002 RVA: 0x003C5469 File Offset: 0x003C3669
		public string ManagedRuntimeVersion
		{
			get
			{
				return this.m_ManagedRuntimeVersion;
			}
		}

		// Token: 0x170028E5 RID: 10469
		// (get) Token: 0x060088BB RID: 35003 RVA: 0x003C5471 File Offset: 0x003C3671
		// (set) Token: 0x060088BC RID: 35004 RVA: 0x003C5479 File Offset: 0x003C3679
		public bool AutoStart
		{
			get
			{
				return this.m_AutoStart;
			}
			set
			{
				this.m_AutoStart = value;
			}
		}

		// Token: 0x170028E6 RID: 10470
		// (get) Token: 0x060088BD RID: 35005 RVA: 0x003C5482 File Offset: 0x003C3682
		// (set) Token: 0x060088BE RID: 35006 RVA: 0x003C548A File Offset: 0x003C368A
		public TimeSpan IdleTimeout
		{
			get
			{
				return this.m_IdleTimeout;
			}
			set
			{
				this.m_PeriodicRestartTime = value;
			}
		}

		// Token: 0x170028E7 RID: 10471
		// (get) Token: 0x060088BF RID: 35007 RVA: 0x003C5493 File Offset: 0x003C3693
		// (set) Token: 0x060088C0 RID: 35008 RVA: 0x003C549B File Offset: 0x003C369B
		public TimeSpan PeriodicRestartTime
		{
			get
			{
				return this.m_PeriodicRestartTime;
			}
			set
			{
				this.m_PeriodicRestartTime = value;
			}
		}

		// Token: 0x170028E8 RID: 10472
		// (get) Token: 0x060088C1 RID: 35009 RVA: 0x003C54A4 File Offset: 0x003C36A4
		// (set) Token: 0x060088C2 RID: 35010 RVA: 0x003C54AC File Offset: 0x003C36AC
		public TimeSpan? PeriodicRestartSchedule
		{
			get
			{
				return this.m_PeriodicRestartSchedule;
			}
			set
			{
				this.m_PeriodicRestartSchedule = value;
			}
		}

		// Token: 0x170028E9 RID: 10473
		// (get) Token: 0x060088C3 RID: 35011 RVA: 0x003C54B5 File Offset: 0x003C36B5
		// (set) Token: 0x060088C4 RID: 35012 RVA: 0x003C54BD File Offset: 0x003C36BD
		public bool GrantCreateProcessPrivileges
		{
			get
			{
				return this.m_GrantCreateProcessPrivileges;
			}
			set
			{
				this.m_GrantCreateProcessPrivileges = value;
			}
		}

		// Token: 0x170028EA RID: 10474
		// (get) Token: 0x060088C5 RID: 35013 RVA: 0x003C54C6 File Offset: 0x003C36C6
		// (set) Token: 0x060088C6 RID: 35014 RVA: 0x003C54CE File Offset: 0x003C36CE
		internal bool UpdateOnly
		{
			get
			{
				return this.m_UpdateOnly;
			}
			set
			{
				this.m_UpdateOnly = value;
			}
		}

		// Token: 0x060088C7 RID: 35015 RVA: 0x003C54D8 File Offset: 0x003C36D8
		internal SPIisApplicationPoolSettings(object marshaledForAdminService)
		{
			if (marshaledForAdminService == null)
			{
				throw new ArgumentNullException("marshaledForAdminService");
			}
			object[] array = (object[])marshaledForAdminService;
			if (array == null || array.Length != 5)
			{
				throw new ArgumentOutOfRangeException("marshaledForAdminService");
			}
			this.m_AutoStart = (bool)array[0];
			this.m_IdleTimeout = TimeSpan.FromSeconds((double)array[1]);
			this.m_PeriodicRestartTime = TimeSpan.FromSeconds((double)array[2]);
			this.m_GrantCreateProcessPrivileges = (bool)array[3];
			this.m_UpdateOnly = (bool)array[4];
		}

		// Token: 0x060088C8 RID: 35016 RVA: 0x003C5584 File Offset: 0x003C3784
		internal static object MarshalForAdminService(SPIisApplicationPoolSettings toMarshal)
		{
			if (toMarshal == null)
			{
				return null;
			}
			return new object[]
			{
				toMarshal.m_AutoStart,
				toMarshal.m_IdleTimeout.TotalSeconds,
				toMarshal.m_PeriodicRestartTime.TotalSeconds,
				toMarshal.m_GrantCreateProcessPrivileges,
				toMarshal.UpdateOnly
			};
		}

		// Token: 0x04004CAA RID: 19626
		private bool m_AutoStart = true;

		// Token: 0x04004CAB RID: 19627
		private TimeSpan m_IdleTimeout;

		// Token: 0x04004CAC RID: 19628
		private TimeSpan m_PeriodicRestartTime;

		// Token: 0x04004CAD RID: 19629
		private TimeSpan? m_PeriodicRestartSchedule = null;

		// Token: 0x04004CAE RID: 19630
		private bool m_GrantCreateProcessPrivileges;

		// Token: 0x04004CAF RID: 19631
		private bool m_UpdateOnly;

		// Token: 0x04004CB0 RID: 19632
		private string m_ManagedRuntimeVersion = "v4.0";

		// Token: 0x02000C72 RID: 3186
		private enum MarshalIndex
		{
			// Token: 0x04004CB2 RID: 19634
			AutoStart,
			// Token: 0x04004CB3 RID: 19635
			IdleTimeout,
			// Token: 0x04004CB4 RID: 19636
			PeriodicRestartTime,
			// Token: 0x04004CB5 RID: 19637
			GrantCreateProcessPrivileges,
			// Token: 0x04004CB6 RID: 19638
			UpdateOnly,
			// Token: 0x04004CB7 RID: 19639
			Length
		}
	}
}
