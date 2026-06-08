using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020016CA RID: 5834
	[ClientCallableType(Name = "TimeZone", ServerTypeId = "5519d02c-ce37-4b91-b61d-a1cefe0fc85e", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "Id", SampleUrl = "{apiroot}/web/RegionalSettings/TimeZones({timzoneid})")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPTimeZone
	{
		// Token: 0x0600ED79 RID: 60793 RVA: 0x005D109B File Offset: 0x005CF29B
		private SPTimeZone()
		{
		}

		// Token: 0x0600ED7A RID: 60794 RVA: 0x005D10A3 File Offset: 0x005CF2A3
		internal SPTimeZone(ushort wID, string strDisplay)
		{
			this.m_wID = wID;
			this.m_strDisplay = strDisplay;
		}

		// Token: 0x0600ED7B RID: 60795 RVA: 0x005D10B9 File Offset: 0x005CF2B9
		internal SPTimeZone(ushort wID)
			: this(wID, null)
		{
		}

		// Token: 0x170048A9 RID: 18601
		// (get) Token: 0x0600ED7C RID: 60796 RVA: 0x005D10C3 File Offset: 0x005CF2C3
		[ClientCallableProperty]
		internal int Id
		{
			get
			{
				return (int)this.ID;
			}
		}

		// Token: 0x170048AA RID: 18602
		// (get) Token: 0x0600ED7D RID: 60797 RVA: 0x005D10CB File Offset: 0x005CF2CB
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetTimeZoneCanonicalId(this);
			}
		}

		// Token: 0x170048AB RID: 18603
		// (get) Token: 0x0600ED7E RID: 60798 RVA: 0x005D10D3 File Offset: 0x005CF2D3
		// (set) Token: 0x0600ED7F RID: 60799 RVA: 0x005D10DB File Offset: 0x005CF2DB
		public ushort ID
		{
			get
			{
				return this.m_wID;
			}
			set
			{
				this.m_wID = value;
				this.m_strDisplay = null;
				this.m_bInit = false;
			}
		}

		// Token: 0x170048AC RID: 18604
		// (get) Token: 0x0600ED80 RID: 60800 RVA: 0x005D10F2 File Offset: 0x005CF2F2
		[ClientCallableProperty]
		public string Description
		{
			get
			{
				if (!this.m_bInit && this.m_strDisplay == null)
				{
					this.EnsureTZData();
				}
				return this.m_strDisplay;
			}
		}

		// Token: 0x170048AD RID: 18605
		// (get) Token: 0x0600ED81 RID: 60801 RVA: 0x005D1110 File Offset: 0x005CF310
		internal string KeyName
		{
			get
			{
				this.EnsureTZData();
				return this.m_keyName;
			}
		}

		// Token: 0x170048AE RID: 18606
		// (get) Token: 0x0600ED82 RID: 60802 RVA: 0x005D111E File Offset: 0x005CF31E
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		[ClientCallableProperty]
		public SPTimeZoneInformation Information
		{
			get
			{
				this.EnsureTZData();
				return this.m_tzi;
			}
		}

		// Token: 0x0600ED83 RID: 60803 RVA: 0x005D112C File Offset: 0x005CF32C
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public DateTime LocalTimeToUTC(DateTime date)
		{
			return SPTimeZone.ConvertToUTC(date, this.m_wID);
		}

		// Token: 0x0600ED84 RID: 60804 RVA: 0x005D113C File Offset: 0x005CF33C
		internal static DateTime ConvertToUTC(DateTime date, ushort tzid)
		{
			long ticks = date.Ticks;
			DateTime dateTime2;
			using (SPRequestAny requestAny = SPFarm.RequestAny)
			{
				requestAny.Request.TZConvertDate(ref ticks, false, tzid);
				DateTime dateTime = new DateTime(ticks);
				dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
				dateTime2 = dateTime;
			}
			return dateTime2;
		}

		// Token: 0x0600ED85 RID: 60805 RVA: 0x005D1198 File Offset: 0x005CF398
		[ClientCallableMethod(OperationType = OperationType.Read)]
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		public DateTime UTCToLocalTime(DateTime date)
		{
			long ticks = date.Ticks;
			DateTime dateTime2;
			using (SPRequestAny requestAny = SPFarm.RequestAny)
			{
				requestAny.Request.TZConvertDate(ref ticks, true, this.m_wID);
				DateTime dateTime = new DateTime(ticks);
				dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Unspecified);
				dateTime2 = dateTime;
			}
			return dateTime2;
		}

		// Token: 0x0600ED86 RID: 60806 RVA: 0x005D11F8 File Offset: 0x005CF3F8
		protected internal void EnsureTZData()
		{
			if (!this.m_bInit)
			{
				object obj = null;
				object obj2 = null;
				object obj3 = null;
				string text = null;
				string empty = string.Empty;
				if (this.m_wID == 65535)
				{
					this.m_bInit = true;
					return;
				}
				ushort wID = this.m_wID;
				using (SPRequestAny requestAny = SPFarm.RequestAny)
				{
					requestAny.Request.GetTimeZoneInfo(CultureInfo.CurrentUICulture.LCID, ref wID, ref obj, ref obj2, ref obj3, out text, out empty);
				}
				int[] array = (int[])obj;
				ushort[] array2 = (ushort[])obj2;
				ushort[] array3 = (ushort[])obj3;
				this.m_tzi = new SPTimeZoneInformation(array[0], new SPSystemTime(array2[0], array2[1], array2[2], array2[3], array2[4], array2[5], array2[6], array2[7]), array[1], new SPSystemTime(array3[0], array3[1], array3[2], array3[3], array3[4], array3[5], array3[6], array3[7]), array[2]);
				this.m_wID = wID;
				this.m_strDisplay = text;
				this.m_keyName = empty;
				this.m_bInit = true;
			}
		}

		// Token: 0x0600ED87 RID: 60807 RVA: 0x005D131C File Offset: 0x005CF51C
		internal static bool IsNullOrEmpty(SPTimeZone timeZone)
		{
			return timeZone == null || string.IsNullOrEmpty(timeZone.Description);
		}

		// Token: 0x0400951A RID: 38170
		private ushort m_wID;

		// Token: 0x0400951B RID: 38171
		private string m_keyName;

		// Token: 0x0400951C RID: 38172
		private string m_strDisplay;

		// Token: 0x0400951D RID: 38173
		private SPTimeZoneInformation m_tzi;

		// Token: 0x0400951E RID: 38174
		private bool m_bInit;
	}
}
