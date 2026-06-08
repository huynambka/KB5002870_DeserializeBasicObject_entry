using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016C9 RID: 5833
	[ClientCallableType(Name = "TimeZoneInformation", ServerTypeId = "09e18222-7e4d-488b-811d-6ef43f31d17f", ValueObject = true)]
	public struct SPTimeZoneInformation
	{
		// Token: 0x0600ED73 RID: 60787 RVA: 0x005D104C File Offset: 0x005CF24C
		public SPTimeZoneInformation(int iBias, SPSystemTime stStandardDate, int iStandardBias, SPSystemTime stDaylightDate, int iDaylightBias)
		{
			this.m_iBias = iBias;
			this.m_stStandardDate = stStandardDate;
			this.m_iStandardBias = iStandardBias;
			this.m_stDaylightDate = stDaylightDate;
			this.m_iDaylightBias = iDaylightBias;
		}

		// Token: 0x170048A4 RID: 18596
		// (get) Token: 0x0600ED74 RID: 60788 RVA: 0x005D1073 File Offset: 0x005CF273
		[ClientCallableProperty]
		public int Bias
		{
			get
			{
				return this.m_iBias;
			}
		}

		// Token: 0x170048A5 RID: 18597
		// (get) Token: 0x0600ED75 RID: 60789 RVA: 0x005D107B File Offset: 0x005CF27B
		public SPSystemTime StandardDate
		{
			get
			{
				return this.m_stStandardDate;
			}
		}

		// Token: 0x170048A6 RID: 18598
		// (get) Token: 0x0600ED76 RID: 60790 RVA: 0x005D1083 File Offset: 0x005CF283
		[ClientCallableProperty]
		public int StandardBias
		{
			get
			{
				return this.m_iStandardBias;
			}
		}

		// Token: 0x170048A7 RID: 18599
		// (get) Token: 0x0600ED77 RID: 60791 RVA: 0x005D108B File Offset: 0x005CF28B
		public SPSystemTime DaylightDate
		{
			get
			{
				return this.m_stDaylightDate;
			}
		}

		// Token: 0x170048A8 RID: 18600
		// (get) Token: 0x0600ED78 RID: 60792 RVA: 0x005D1093 File Offset: 0x005CF293
		[ClientCallableProperty]
		public int DaylightBias
		{
			get
			{
				return this.m_iDaylightBias;
			}
		}

		// Token: 0x04009515 RID: 38165
		private int m_iBias;

		// Token: 0x04009516 RID: 38166
		private SPSystemTime m_stStandardDate;

		// Token: 0x04009517 RID: 38167
		private int m_iStandardBias;

		// Token: 0x04009518 RID: 38168
		private SPSystemTime m_stDaylightDate;

		// Token: 0x04009519 RID: 38169
		private int m_iDaylightBias;
	}
}
