using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.MobileMessage;

internal class OmsWebServiceSpec
{
	public const string Namespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS";

	public const string ClientName = "Microsoft SharePoint";

	public static readonly DateTime InitialServiceUpdateTime = new DateTime(0L, DateTimeKind.Utc);

	private static object m_SyncObj = new object();

	private static Dictionary<string, SPMobileMessageDeliveryCode> m_DeliveryCodeMap = null;

	public static SPMobileMessageDeliveryCode DecodeDeliveryCode(string strCode)
	{
		EnsureDeliveryCodeMapInitialized();
		if (!m_DeliveryCodeMap.TryGetValue(strCode.ToLower(), out var value))
		{
			return SPMobileMessageDeliveryCode.UnknownError;
		}
		return value;
	}

	private static void EnsureDeliveryCodeMapInitialized()
	{
		if (m_DeliveryCodeMap != null)
		{
			return;
		}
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
		lock (m_SyncObj)
		{
			if (m_DeliveryCodeMap == null)
			{
				m_DeliveryCodeMap = dictionary;
			}
		}
	}
}
