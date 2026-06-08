using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200099B RID: 2459
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRemoteEventServiceSettings : SPAutoSerializingObject
	{
		// Token: 0x060065CF RID: 26063 RVA: 0x00301264 File Offset: 0x002FF464
		public SPRemoteEventServiceSettings()
		{
			this.CloseTimeout = new TimeSpan(0, 0, 30);
			this.OpenTimeout = new TimeSpan(0, 0, 30);
			this.ReceiveTimeout = new TimeSpan(0, 0, 30);
			this.SendTimeout = new TimeSpan(0, 0, 30);
		}

		// Token: 0x17001CDF RID: 7391
		// (get) Token: 0x060065D0 RID: 26064 RVA: 0x003012B3 File Offset: 0x002FF4B3
		// (set) Token: 0x060065D1 RID: 26065 RVA: 0x003012BB File Offset: 0x002FF4BB
		public TimeSpan CloseTimeout
		{
			get
			{
				return this.m_closeTimeout;
			}
			set
			{
				this.m_closeTimeout = value;
			}
		}

		// Token: 0x17001CE0 RID: 7392
		// (get) Token: 0x060065D2 RID: 26066 RVA: 0x003012C4 File Offset: 0x002FF4C4
		// (set) Token: 0x060065D3 RID: 26067 RVA: 0x003012CC File Offset: 0x002FF4CC
		public TimeSpan OpenTimeout
		{
			get
			{
				return this.m_openTimeout;
			}
			set
			{
				this.m_openTimeout = value;
			}
		}

		// Token: 0x17001CE1 RID: 7393
		// (get) Token: 0x060065D4 RID: 26068 RVA: 0x003012D5 File Offset: 0x002FF4D5
		// (set) Token: 0x060065D5 RID: 26069 RVA: 0x003012DD File Offset: 0x002FF4DD
		public TimeSpan ReceiveTimeout
		{
			get
			{
				return this.m_receiveTimeout;
			}
			set
			{
				this.m_receiveTimeout = value;
			}
		}

		// Token: 0x17001CE2 RID: 7394
		// (get) Token: 0x060065D6 RID: 26070 RVA: 0x003012E6 File Offset: 0x002FF4E6
		// (set) Token: 0x060065D7 RID: 26071 RVA: 0x003012EE File Offset: 0x002FF4EE
		public TimeSpan SendTimeout
		{
			get
			{
				return this.m_sendTimeout;
			}
			set
			{
				this.m_sendTimeout = value;
			}
		}

		// Token: 0x04003CA6 RID: 15526
		[Persisted]
		private TimeSpan m_closeTimeout;

		// Token: 0x04003CA7 RID: 15527
		[Persisted]
		private TimeSpan m_openTimeout;

		// Token: 0x04003CA8 RID: 15528
		[Persisted]
		private TimeSpan m_receiveTimeout;

		// Token: 0x04003CA9 RID: 15529
		[Persisted]
		private TimeSpan m_sendTimeout;
	}
}
