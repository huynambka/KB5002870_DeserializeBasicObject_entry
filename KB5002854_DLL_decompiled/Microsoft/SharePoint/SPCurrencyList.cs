using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "CurrencyList", ServerTypeId = "B952F329-C588-4EAC-B193-7B598875C88E", IsBeta = true)]
internal class SPCurrencyList
{
	[ClientCallableType(Name = "CurrencyInformation", ServerTypeId = "80FFC784-B438-41FB-A239-3CA1382C80DF", IsBeta = true, ValueObject = true)]
	internal class CurrencyInformation
	{
		[ClientCallableProperty(SetProperty = false)]
		internal string DisplayString { get; set; }

		[ClientCallableProperty(SetProperty = false)]
		internal string LCID { get; set; }

		internal CurrencyInformation(int lcidCurr)
		{
			if (lcidCurr == 0)
			{
				ULS.SendTraceTag(23951125u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyInformation called with no lcidCurr");
			}
			else
			{
				ULS.SendTraceTag(23951126u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyInformation called with valid lcidCurr");
			}
			DisplayString = GetCurrencyItemString(lcidCurr);
			if (DisplayString == null)
			{
				ULS.SendTraceTag(23951127u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyInformation.DisplayString not set");
			}
			else
			{
				ULS.SendTraceTag(23951128u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyInformation.DisplayString set");
			}
			LCID = lcidCurr.ToString(CultureInfo.InvariantCulture);
			if (LCID == null)
			{
				ULS.SendTraceTag(23951129u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyInformation.LCID not set and lcidCurr not converted to string");
			}
			else
			{
				ULS.SendTraceTag(23951130u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyInformation.LCID set and lcidCurr converted to string");
			}
		}
	}

	[ClientCallableType(Name = "CurrencyInformationCollection", ServerTypeId = "C00C915F-131D-45FF-9FFB-8DF65751B89F", CollectionChildItemType = typeof(CurrencyInformation), IsBeta = true, ValueObject = true)]
	internal class CurrencyInformationCollection : List<CurrencyInformation>
	{
	}

	private static readonly Guid GetCurrencyListKillSwitchId = new Guid("5B2E5B1E-3731-46EB-A489-3A24858408D8");

	private static object[,] m_currencyList;

	private static double m_valExample = 123456.0;

	private static Hashtable m_htFmtSamples;

	private static string m_strCurrencyDescBase = "currency_desc_lcid_";

	private static string m_strCurrencyFmt;

	private static NumberFormatInfo m_nfi;

	private static int m_lcidCurrency;

	private static object[,] Currencies
	{
		get
		{
			if (m_currencyList == null)
			{
				m_currencyList = SPContext.Current.Web.RegionalSettings.GetCurrencyList();
				if (m_currencyList == null)
				{
					if (m_currencyList == null)
					{
						ULS.SendTraceTag(23951131u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Did not get the Currencies");
					}
					else
					{
						ULS.SendTraceTag(23951132u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Returned the Currencies");
					}
				}
			}
			return m_currencyList;
		}
	}

	private static string CurrencyFormatString
	{
		get
		{
			if (m_strCurrencyFmt == null)
			{
				m_strCurrencyFmt = GetResourceString("currency_sample_format");
				if (m_strCurrencyFmt == null)
				{
					ULS.SendTraceTag(23951137u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "m_strCurrencyFmt not set");
				}
				else
				{
					ULS.SendTraceTag(23951138u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "m_strCurrencyFmt set");
				}
			}
			return m_strCurrencyFmt;
		}
	}

	private static NumberFormatInfo CurrencyFormat
	{
		get
		{
			if (m_nfi == null)
			{
				m_nfi = (NumberFormatInfo)Thread.CurrentThread.CurrentCulture.NumberFormat.Clone();
				if (m_nfi == null)
				{
					ULS.SendTraceTag(23951139u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "NumberFormatInfo not set");
				}
				else
				{
					ULS.SendTraceTag(23951168u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "NumberFormatInfo set");
				}
			}
			return m_nfi;
		}
	}

	internal static int CurrencyLocaleId
	{
		get
		{
			if (m_lcidCurrency == 0)
			{
				m_lcidCurrency = SPContext.Current.Web.CurrencyLocaleID;
				if (m_lcidCurrency == 0)
				{
					ULS.SendTraceTag(23951169u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyLocaleID not set in SPContext.Current.Web");
				}
				else
				{
					ULS.SendTraceTag(23951170u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyLocaleId set");
				}
			}
			return m_lcidCurrency;
		}
		set
		{
			m_lcidCurrency = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	internal static CurrencyInformationCollection GetList()
	{
		if (!SPKillSwitch.IsActivated(GetCurrencyListKillSwitchId, "7/13/17", "Ensure CurrencyList can be created"))
		{
			CurrencyInformationCollection currencyInformationCollection = new CurrencyInformationCollection();
			for (int i = 0; i < Currencies.GetLength(1); i++)
			{
				int num = Convert.ToInt32(Currencies[0, i]);
				if (num >= 0 || num == CurrencyLocaleId)
				{
					currencyInformationCollection.Add(new CurrencyInformation(num));
				}
			}
			return currencyInformationCollection;
		}
		return new CurrencyInformationCollection();
	}

	private static string GetCurrencyItemString(int lcidCurrency)
	{
		if (m_htFmtSamples == null)
		{
			m_htFmtSamples = new Hashtable();
		}
		if (lcidCurrency == 0)
		{
			ULS.SendTraceTag(23951133u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "GetCurrencyItemString called without int lcidCurrency");
		}
		else
		{
			ULS.SendTraceTag(23951134u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "GetCurrencyItemString called with valid int lcidCurrency");
		}
		string text = (string)m_htFmtSamples[lcidCurrency];
		if (text == null)
		{
			SPNumberFormatTypes displayFormat = SPNumberFormatTypes.Automatic;
			SPFieldCurrency.GetCombinedNumberFormatInfo(CurrencyFormat, lcidCurrency, displayFormat);
			string arg = SPFieldCurrency.FormatValue(m_valExample, CurrencyFormat);
			string strId = m_strCurrencyDescBase + lcidCurrency;
			string resourceString = GetResourceString(strId);
			text = string.Format(CurrencyFormatString, arg, resourceString);
			if (text == null)
			{
				ULS.SendTraceTag(23951135u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "strItemStr not set to full constructed string");
			}
			else
			{
				ULS.SendTraceTag(23951136u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "strItemStr set to full constructed string");
			}
			m_htFmtSamples[lcidCurrency] = text;
		}
		return text;
	}

	internal static string GetResourceString(string strId, params object[] values)
	{
		if (strId == null)
		{
			ULS.SendTraceTag(23951171u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "GetResouceString called without string strId");
		}
		else
		{
			ULS.SendTraceTag(23951172u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "GetResouceString called with valid string strId");
		}
		string format = HttpContext.GetGlobalResourceObject("wss", strId, CultureInfo.CurrentUICulture) as string;
		return SPUtility.SubstituteArgumentValues(format, values);
	}
}
