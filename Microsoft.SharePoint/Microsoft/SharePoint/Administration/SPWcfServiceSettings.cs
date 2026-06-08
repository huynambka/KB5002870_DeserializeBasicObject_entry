using System;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A63 RID: 2659
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWcfServiceSettings : SPAutoSerializingObject
	{
		// Token: 0x17001F73 RID: 8051
		// (get) Token: 0x06006EC0 RID: 28352 RVA: 0x0033AE92 File Offset: 0x00339092
		// (set) Token: 0x06006EC1 RID: 28353 RVA: 0x0033AE9A File Offset: 0x0033909A
		public int ReaderQuotasMaxArrayLength
		{
			get
			{
				return this.m_ReaderQuotasMaxArrayLength;
			}
			set
			{
				this.m_ReaderQuotasMaxArrayLength = value;
			}
		}

		// Token: 0x17001F74 RID: 8052
		// (get) Token: 0x06006EC2 RID: 28354 RVA: 0x0033AEA3 File Offset: 0x003390A3
		// (set) Token: 0x06006EC3 RID: 28355 RVA: 0x0033AEAB File Offset: 0x003390AB
		public int ReaderQuotasMaxBytesPerRead
		{
			get
			{
				return this.m_ReaderQuotasMaxBytesPerRead;
			}
			set
			{
				this.m_ReaderQuotasMaxBytesPerRead = value;
			}
		}

		// Token: 0x17001F75 RID: 8053
		// (get) Token: 0x06006EC4 RID: 28356 RVA: 0x0033AEB4 File Offset: 0x003390B4
		// (set) Token: 0x06006EC5 RID: 28357 RVA: 0x0033AEBC File Offset: 0x003390BC
		public int ReaderQuotasMaxDepth
		{
			get
			{
				return this.m_ReaderQuotasMaxDepth;
			}
			set
			{
				this.m_ReaderQuotasMaxDepth = value;
			}
		}

		// Token: 0x17001F76 RID: 8054
		// (get) Token: 0x06006EC6 RID: 28358 RVA: 0x0033AEC5 File Offset: 0x003390C5
		// (set) Token: 0x06006EC7 RID: 28359 RVA: 0x0033AECD File Offset: 0x003390CD
		public int ReaderQuotasMaxNameTableCharCount
		{
			get
			{
				return this.m_ReaderQuotasMaxNameTableCharCount;
			}
			set
			{
				this.m_ReaderQuotasMaxNameTableCharCount = value;
			}
		}

		// Token: 0x17001F77 RID: 8055
		// (get) Token: 0x06006EC8 RID: 28360 RVA: 0x0033AED6 File Offset: 0x003390D6
		// (set) Token: 0x06006EC9 RID: 28361 RVA: 0x0033AEDE File Offset: 0x003390DE
		public int ReaderQuotasMaxStringContentLength
		{
			get
			{
				return this.m_ReaderQuotasMaxStringContentLength;
			}
			set
			{
				this.m_ReaderQuotasMaxStringContentLength = value;
			}
		}

		// Token: 0x17001F78 RID: 8056
		// (get) Token: 0x06006ECA RID: 28362 RVA: 0x0033AEE7 File Offset: 0x003390E7
		// (set) Token: 0x06006ECB RID: 28363 RVA: 0x0033AEEF File Offset: 0x003390EF
		public int MaxReceivedMessageSize
		{
			get
			{
				return this.m_MaxReceivedMessageSize;
			}
			set
			{
				this.m_MaxReceivedMessageSize = value;
			}
		}

		// Token: 0x17001F79 RID: 8057
		// (get) Token: 0x06006ECC RID: 28364 RVA: 0x0033AEF8 File Offset: 0x003390F8
		// (set) Token: 0x06006ECD RID: 28365 RVA: 0x0033AF00 File Offset: 0x00339100
		public int MaxBufferSize
		{
			get
			{
				return this.m_MaxBufferSize;
			}
			set
			{
				this.m_MaxBufferSize = value;
			}
		}

		// Token: 0x17001F7A RID: 8058
		// (get) Token: 0x06006ECE RID: 28366 RVA: 0x0033AF09 File Offset: 0x00339109
		// (set) Token: 0x06006ECF RID: 28367 RVA: 0x0033AF11 File Offset: 0x00339111
		public TimeSpan ReceiveTimeout
		{
			get
			{
				return this.m_ReceiveTimeout;
			}
			set
			{
				this.m_ReceiveTimeout = value;
			}
		}

		// Token: 0x17001F7B RID: 8059
		// (get) Token: 0x06006ED0 RID: 28368 RVA: 0x0033AF1A File Offset: 0x0033911A
		// (set) Token: 0x06006ED1 RID: 28369 RVA: 0x0033AF22 File Offset: 0x00339122
		public TimeSpan OpenTimeout
		{
			get
			{
				return this.m_OpenTimeout;
			}
			set
			{
				this.m_OpenTimeout = value;
			}
		}

		// Token: 0x17001F7C RID: 8060
		// (get) Token: 0x06006ED2 RID: 28370 RVA: 0x0033AF2B File Offset: 0x0033912B
		// (set) Token: 0x06006ED3 RID: 28371 RVA: 0x0033AF33 File Offset: 0x00339133
		public TimeSpan CloseTimeout
		{
			get
			{
				return this.m_CloseTimeout;
			}
			set
			{
				this.m_CloseTimeout = value;
			}
		}

		// Token: 0x17001F7D RID: 8061
		// (get) Token: 0x06006ED4 RID: 28372 RVA: 0x0033AF3C File Offset: 0x0033913C
		// (set) Token: 0x06006ED5 RID: 28373 RVA: 0x0033AF66 File Offset: 0x00339166
		public TransferMode? TransferMode
		{
			get
			{
				if (this.m_TransferModeSet)
				{
					return new TransferMode?(this.m_TransferMode);
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					this.m_TransferModeSet = false;
					return;
				}
				this.m_TransferModeSet = true;
				this.m_TransferMode = value.Value;
			}
		}

		// Token: 0x17001F7E RID: 8062
		// (get) Token: 0x06006ED6 RID: 28374 RVA: 0x0033AF90 File Offset: 0x00339190
		// (set) Token: 0x06006ED7 RID: 28375 RVA: 0x0033AFBA File Offset: 0x003391BA
		public WSMessageEncoding? MessageEncoding
		{
			get
			{
				if (this.m_MessageEncodingSet)
				{
					return new WSMessageEncoding?(this.m_MessageEncoding);
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					this.m_MessageEncodingSet = false;
					return;
				}
				this.m_MessageEncodingSet = true;
				this.m_MessageEncoding = value.Value;
			}
		}

		// Token: 0x0400409F RID: 16543
		[Persisted]
		private int m_ReaderQuotasMaxArrayLength;

		// Token: 0x040040A0 RID: 16544
		[Persisted]
		private int m_ReaderQuotasMaxBytesPerRead;

		// Token: 0x040040A1 RID: 16545
		[Persisted]
		private int m_ReaderQuotasMaxDepth;

		// Token: 0x040040A2 RID: 16546
		[Persisted]
		private int m_ReaderQuotasMaxNameTableCharCount;

		// Token: 0x040040A3 RID: 16547
		[Persisted]
		private int m_ReaderQuotasMaxStringContentLength;

		// Token: 0x040040A4 RID: 16548
		[Persisted]
		private int m_MaxBufferSize;

		// Token: 0x040040A5 RID: 16549
		[Persisted]
		private int m_MaxReceivedMessageSize;

		// Token: 0x040040A6 RID: 16550
		[Persisted]
		private TimeSpan m_ReceiveTimeout = TimeSpan.MinValue;

		// Token: 0x040040A7 RID: 16551
		[Persisted]
		private TimeSpan m_OpenTimeout = TimeSpan.MinValue;

		// Token: 0x040040A8 RID: 16552
		[Persisted]
		private TimeSpan m_CloseTimeout = TimeSpan.MinValue;

		// Token: 0x040040A9 RID: 16553
		[Persisted]
		private TransferMode m_TransferMode;

		// Token: 0x040040AA RID: 16554
		[Persisted]
		private bool m_TransferModeSet;

		// Token: 0x040040AB RID: 16555
		[Persisted]
		private WSMessageEncoding m_MessageEncoding;

		// Token: 0x040040AC RID: 16556
		[Persisted]
		private bool m_MessageEncodingSet;
	}
}
