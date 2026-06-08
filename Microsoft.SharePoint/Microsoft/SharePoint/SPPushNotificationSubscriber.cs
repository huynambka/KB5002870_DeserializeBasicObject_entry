using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DC4 RID: 7620
	[ClientCallableType(Name = "PushNotificationSubscriber", ServerTypeId = "{1489ADD2-5D3A-4de8-9445-49259462DCEB}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", PatchUpdateMethodClientName = "Update")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPPushNotificationSubscriber
	{
		// Token: 0x17005AE8 RID: 23272
		// (get) Token: 0x06012D23 RID: 77091 RVA: 0x007386AB File Offset: 0x007368AB
		[ClientCallableProperty]
		public Guid DeviceAppInstanceId
		{
			get
			{
				return this.m_deviceAppInstanceId;
			}
		}

		// Token: 0x17005AE9 RID: 23273
		// (get) Token: 0x06012D24 RID: 77092 RVA: 0x007386B3 File Offset: 0x007368B3
		// (set) Token: 0x06012D25 RID: 77093 RVA: 0x007386BB File Offset: 0x007368BB
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableProperty]
		public string ServiceToken
		{
			get
			{
				return this.m_serviceToken;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(1644065U, ULSCat.msoulscat_WSS_General, "ServiceToken", typeof(ArgumentNullException));
				}
				this.m_serviceToken = value;
			}
		}

		// Token: 0x17005AEA RID: 23274
		// (get) Token: 0x06012D26 RID: 77094 RVA: 0x007386EA File Offset: 0x007368EA
		[ClientCallableProperty]
		public SPUser User
		{
			get
			{
				return this.m_user;
			}
		}

		// Token: 0x17005AEB RID: 23275
		// (get) Token: 0x06012D27 RID: 77095 RVA: 0x007386F2 File Offset: 0x007368F2
		[ClientCallableProperty]
		public DateTime RegistrationTimeStamp
		{
			get
			{
				return this.m_registrationTime;
			}
		}

		// Token: 0x17005AEC RID: 23276
		// (get) Token: 0x06012D28 RID: 77096 RVA: 0x007386FA File Offset: 0x007368FA
		[ClientCallableProperty]
		public DateTime LastModifiedTimeStamp
		{
			get
			{
				return this.m_lastModifiedTime;
			}
		}

		// Token: 0x17005AED RID: 23277
		// (get) Token: 0x06012D29 RID: 77097 RVA: 0x00738702 File Offset: 0x00736902
		// (set) Token: 0x06012D2A RID: 77098 RVA: 0x0073870A File Offset: 0x0073690A
		internal SPWeb ParentWeb { get; private set; }

		// Token: 0x17005AEE RID: 23278
		// (get) Token: 0x06012D2B RID: 77099 RVA: 0x00738713 File Offset: 0x00736913
		// (set) Token: 0x06012D2C RID: 77100 RVA: 0x0073871B File Offset: 0x0073691B
		[ClientCallableProperty]
		public string CustomArgs { get; set; }

		// Token: 0x17005AEF RID: 23279
		// (get) Token: 0x06012D2D RID: 77101 RVA: 0x00738724 File Offset: 0x00736924
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetPushNotificationSubscriberCanonicalId(this);
			}
		}

		// Token: 0x17005AF0 RID: 23280
		// (get) Token: 0x06012D2E RID: 77102 RVA: 0x0073872C File Offset: 0x0073692C
		// (set) Token: 0x06012D2F RID: 77103 RVA: 0x00738734 File Offset: 0x00736934
		[ClientCallableProperty]
		public string SubscriberType { get; set; }

		// Token: 0x06012D30 RID: 77104 RVA: 0x00738740 File Offset: 0x00736940
		[ClientCallableMethod]
		public void Update()
		{
			SPPushNotificationSubscriberProvider sppushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this.ParentWeb);
			sppushNotificationSubscriberProvider.UpdateSubscriber(this);
		}

		// Token: 0x06012D31 RID: 77105 RVA: 0x00738760 File Offset: 0x00736960
		internal SPPushNotificationSubscriber(SPWeb web, string subscriberType, Guid deviceAppInstanceId, string serviceToken, SPUser user, string customArgs, int storeItemId, DateTime registrationTime, DateTime lastModifiedTime)
		{
			this.ParentWeb = web;
			this.SubscriberType = subscriberType;
			this.m_deviceAppInstanceId = deviceAppInstanceId;
			this.ServiceToken = serviceToken;
			this.m_user = user;
			this.m_registrationTime = registrationTime;
			this.m_lastModifiedTime = lastModifiedTime;
			this.CustomArgs = customArgs;
			this.m_storeItemId = storeItemId;
		}

		// Token: 0x06012D32 RID: 77106 RVA: 0x007387B8 File Offset: 0x007369B8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "Web '{0}', DeviceAppInstanceId '{1}'", new object[]
			{
				this.ParentWeb.Url,
				this.DeviceAppInstanceId
			});
		}

		// Token: 0x17005AF1 RID: 23281
		// (get) Token: 0x06012D33 RID: 77107 RVA: 0x007387F8 File Offset: 0x007369F8
		internal int StoreItemId
		{
			get
			{
				return this.m_storeItemId;
			}
		}

		// Token: 0x0400C5AB RID: 50603
		private Guid m_deviceAppInstanceId;

		// Token: 0x0400C5AC RID: 50604
		private string m_serviceToken;

		// Token: 0x0400C5AD RID: 50605
		private SPUser m_user;

		// Token: 0x0400C5AE RID: 50606
		private DateTime m_registrationTime;

		// Token: 0x0400C5AF RID: 50607
		private DateTime m_lastModifiedTime;

		// Token: 0x0400C5B0 RID: 50608
		private int m_storeItemId;
	}
}
