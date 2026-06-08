using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200158D RID: 5517
	internal class OmsWebServiceSpec
	{
		// Token: 0x0600E18D RID: 57741 RVA: 0x0058DDA4 File Offset: 0x0058BFA4
		public static SPMobileMessageDeliveryCode DecodeDeliveryCode(string strCode)
		{
			OmsWebServiceSpec.EnsureDeliveryCodeMapInitialized();
			SPMobileMessageDeliveryCode spmobileMessageDeliveryCode;
			if (!OmsWebServiceSpec.m_DeliveryCodeMap.TryGetValue(strCode.ToLower(), out spmobileMessageDeliveryCode))
			{
				spmobileMessageDeliveryCode = SPMobileMessageDeliveryCode.UnknownError;
			}
			return spmobileMessageDeliveryCode;
		}

		// Token: 0x0600E18E RID: 57742 RVA: 0x0058DDD0 File Offset: 0x0058BFD0
		private static void EnsureDeliveryCodeMapInitialized()
		{
			if (OmsWebServiceSpec.m_DeliveryCodeMap == null)
			{
				Dictionary<string, SPMobileMessageDeliveryCode> dictionary = new Dictionary<string, SPMobileMessageDeliveryCode>();
				dictionary.Add("ok", SPMobileMessageDeliveryCode.Succeeded);
				dictionary.Add("serviceupdate", SPMobileMessageDeliveryCode.ServiceUpdated);
				dictionary.Add("invaliduser", SPMobileMessageDeliveryCode.InvalidUser);
				dictionary.Add("unregistereduser", SPMobileMessageDeliveryCode.UnregisteredUser);
				dictionary.Add("expireduser", SPMobileMessageDeliveryCode.ExpiredUser);
				dictionary.Add("unregisteredservice", SPMobileMessageDeliveryCode.UnregisteredService);
				dictionary.Add("invalidrecipient", SPMobileMessageDeliveryCode.InvalidRecipient);
				dictionary.Add("crosscarrier", SPMobileMessageDeliveryCode.CrossCarrier);
				dictionary.Add("invalidchar", SPMobileMessageDeliveryCode.InvalidChar);
				dictionary.Add("invalidmedia", SPMobileMessageDeliveryCode.InvalidMedia);
				dictionary.Add("perdaymsglimit", SPMobileMessageDeliveryCode.PerDayMessageLimit);
				dictionary.Add("permonthmsglimit", SPMobileMessageDeliveryCode.PerMonthMessageLimit);
				dictionary.Add("perbatchmsglimit", SPMobileMessageDeliveryCode.PerBatchMessageLimit);
				dictionary.Add("lengthlimit", SPMobileMessageDeliveryCode.LengthLimit);
				dictionary.Add("sizelimit", SPMobileMessageDeliveryCode.SizeLimit);
				dictionary.Add("slideslimit", SPMobileMessageDeliveryCode.SlidesLimit);
				dictionary.Add("invalidformat", SPMobileMessageDeliveryCode.InvalidFormat);
				dictionary.Add("servicenetwork", SPMobileMessageDeliveryCode.ServiceNetwork);
				dictionary.Add("noscheduled", SPMobileMessageDeliveryCode.NoScheduled);
				dictionary.Add("lowbalance", SPMobileMessageDeliveryCode.LowBalance);
				dictionary.Add("ceasedservice", SPMobileMessageDeliveryCode.CeasedService);
				dictionary.Add("other", SPMobileMessageDeliveryCode.UnknownError);
				lock (OmsWebServiceSpec.m_SyncObj)
				{
					if (OmsWebServiceSpec.m_DeliveryCodeMap == null)
					{
						OmsWebServiceSpec.m_DeliveryCodeMap = dictionary;
					}
				}
			}
		}

		// Token: 0x04008D96 RID: 36246
		public const string Namespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS";

		// Token: 0x04008D97 RID: 36247
		public const string ClientName = "Microsoft SharePoint";

		// Token: 0x04008D98 RID: 36248
		public static readonly DateTime InitialServiceUpdateTime = new DateTime(0L, DateTimeKind.Utc);

		// Token: 0x04008D99 RID: 36249
		private static object m_SyncObj = new object();

		// Token: 0x04008D9A RID: 36250
		private static Dictionary<string, SPMobileMessageDeliveryCode> m_DeliveryCodeMap = null;
	}
}
