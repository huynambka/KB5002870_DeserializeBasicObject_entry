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

namespace Microsoft.SharePoint
{
	// Token: 0x02001714 RID: 5908
	[ClientCallableType(Name = "CurrencyList", ServerTypeId = "B952F329-C588-4EAC-B193-7B598875C88E", IsBeta = true)]
	internal class SPCurrencyList
	{
		// Token: 0x0600F466 RID: 62566 RVA: 0x005FAC18 File Offset: 0x005F8E18
		[ClientCallable(IsBeta = true)]
		internal static SPCurrencyList.CurrencyInformationCollection GetList()
		{
			if (!SPKillSwitch.IsActivated(SPCurrencyList.GetCurrencyListKillSwitchId, "7/13/17", "Ensure CurrencyList can be created"))
			{
				SPCurrencyList.CurrencyInformationCollection currencyInformationCollection = new SPCurrencyList.CurrencyInformationCollection();
				for (int i = 0; i < SPCurrencyList.Currencies.GetLength(1); i++)
				{
					int num = Convert.ToInt32(SPCurrencyList.Currencies[0, i]);
					if (num >= 0 || num == SPCurrencyList.CurrencyLocaleId)
					{
						currencyInformationCollection.Add(new SPCurrencyList.CurrencyInformation(num));
					}
				}
				return currencyInformationCollection;
			}
			return new SPCurrencyList.CurrencyInformationCollection();
		}

		// Token: 0x17004B4B RID: 19275
		// (get) Token: 0x0600F467 RID: 62567 RVA: 0x005FAC88 File Offset: 0x005F8E88
		private static object[,] Currencies
		{
			get
			{
				if (SPCurrencyList.m_currencyList == null)
				{
					SPCurrencyList.m_currencyList = SPContext.Current.Web.RegionalSettings.GetCurrencyList();
					if (SPCurrencyList.m_currencyList == null)
					{
						if (SPCurrencyList.m_currencyList == null)
						{
							ULS.SendTraceTag(23951131U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Did not get the Currencies");
						}
						else
						{
							ULS.SendTraceTag(23951132U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Returned the Currencies");
						}
					}
				}
				return SPCurrencyList.m_currencyList;
			}
		}

		// Token: 0x0600F468 RID: 62568 RVA: 0x005FACF8 File Offset: 0x005F8EF8
		private static string GetCurrencyItemString(int lcidCurrency)
		{
			if (SPCurrencyList.m_htFmtSamples == null)
			{
				SPCurrencyList.m_htFmtSamples = new Hashtable();
			}
			if (lcidCurrency == 0)
			{
				ULS.SendTraceTag(23951133U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "GetCurrencyItemString called without int lcidCurrency");
			}
			else
			{
				ULS.SendTraceTag(23951134U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "GetCurrencyItemString called with valid int lcidCurrency");
			}
			string text = (string)SPCurrencyList.m_htFmtSamples[lcidCurrency];
			if (text == null)
			{
				SPNumberFormatTypes spnumberFormatTypes = SPNumberFormatTypes.Automatic;
				SPFieldCurrency.GetCombinedNumberFormatInfo(SPCurrencyList.CurrencyFormat, lcidCurrency, spnumberFormatTypes);
				string text2 = SPFieldCurrency.FormatValue(SPCurrencyList.m_valExample, SPCurrencyList.CurrencyFormat);
				string text3 = SPCurrencyList.m_strCurrencyDescBase + lcidCurrency.ToString();
				string resourceString = SPCurrencyList.GetResourceString(text3, new object[0]);
				text = string.Format(SPCurrencyList.CurrencyFormatString, text2, resourceString);
				if (text == null)
				{
					ULS.SendTraceTag(23951135U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "strItemStr not set to full constructed string");
				}
				else
				{
					ULS.SendTraceTag(23951136U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "strItemStr set to full constructed string");
				}
				SPCurrencyList.m_htFmtSamples[lcidCurrency] = text;
			}
			return text;
		}

		// Token: 0x17004B4C RID: 19276
		// (get) Token: 0x0600F469 RID: 62569 RVA: 0x005FADF4 File Offset: 0x005F8FF4
		private static string CurrencyFormatString
		{
			get
			{
				if (SPCurrencyList.m_strCurrencyFmt == null)
				{
					SPCurrencyList.m_strCurrencyFmt = SPCurrencyList.GetResourceString("currency_sample_format", new object[0]);
					if (SPCurrencyList.m_strCurrencyFmt == null)
					{
						ULS.SendTraceTag(23951137U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "m_strCurrencyFmt not set");
					}
					else
					{
						ULS.SendTraceTag(23951138U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "m_strCurrencyFmt set");
					}
				}
				return SPCurrencyList.m_strCurrencyFmt;
			}
		}

		// Token: 0x17004B4D RID: 19277
		// (get) Token: 0x0600F46A RID: 62570 RVA: 0x005FAE58 File Offset: 0x005F9058
		private static NumberFormatInfo CurrencyFormat
		{
			get
			{
				if (SPCurrencyList.m_nfi == null)
				{
					SPCurrencyList.m_nfi = (NumberFormatInfo)Thread.CurrentThread.CurrentCulture.NumberFormat.Clone();
					if (SPCurrencyList.m_nfi == null)
					{
						ULS.SendTraceTag(23951139U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "NumberFormatInfo not set");
					}
					else
					{
						ULS.SendTraceTag(23951168U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "NumberFormatInfo set");
					}
				}
				return SPCurrencyList.m_nfi;
			}
		}

		// Token: 0x17004B4E RID: 19278
		// (get) Token: 0x0600F46B RID: 62571 RVA: 0x005FAEC4 File Offset: 0x005F90C4
		// (set) Token: 0x0600F46C RID: 62572 RVA: 0x005FAF26 File Offset: 0x005F9126
		internal static int CurrencyLocaleId
		{
			get
			{
				if (SPCurrencyList.m_lcidCurrency == 0)
				{
					SPCurrencyList.m_lcidCurrency = SPContext.Current.Web.CurrencyLocaleID;
					if (SPCurrencyList.m_lcidCurrency == 0)
					{
						ULS.SendTraceTag(23951169U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyLocaleID not set in SPContext.Current.Web");
					}
					else
					{
						ULS.SendTraceTag(23951170U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyLocaleId set");
					}
				}
				return SPCurrencyList.m_lcidCurrency;
			}
			set
			{
				SPCurrencyList.m_lcidCurrency = value;
			}
		}

		// Token: 0x0600F46D RID: 62573 RVA: 0x005FAF30 File Offset: 0x005F9130
		internal static string GetResourceString(string strId, params object[] values)
		{
			if (strId == null)
			{
				ULS.SendTraceTag(23951171U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "GetResouceString called without string strId");
			}
			else
			{
				ULS.SendTraceTag(23951172U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "GetResouceString called with valid string strId");
			}
			string text = HttpContext.GetGlobalResourceObject("wss", strId, CultureInfo.CurrentUICulture) as string;
			return SPUtility.SubstituteArgumentValues(text, values);
		}

		// Token: 0x040097C8 RID: 38856
		private static readonly Guid GetCurrencyListKillSwitchId = new Guid("5B2E5B1E-3731-46EB-A489-3A24858408D8");

		// Token: 0x040097C9 RID: 38857
		private static object[,] m_currencyList;

		// Token: 0x040097CA RID: 38858
		private static double m_valExample = 123456.0;

		// Token: 0x040097CB RID: 38859
		private static Hashtable m_htFmtSamples;

		// Token: 0x040097CC RID: 38860
		private static string m_strCurrencyDescBase = "currency_desc_lcid_";

		// Token: 0x040097CD RID: 38861
		private static string m_strCurrencyFmt;

		// Token: 0x040097CE RID: 38862
		private static NumberFormatInfo m_nfi;

		// Token: 0x040097CF RID: 38863
		private static int m_lcidCurrency;

		// Token: 0x02001715 RID: 5909
		[ClientCallableType(Name = "CurrencyInformation", ServerTypeId = "80FFC784-B438-41FB-A239-3CA1382C80DF", IsBeta = true, ValueObject = true)]
		internal class CurrencyInformation
		{
			// Token: 0x17004B4F RID: 19279
			// (get) Token: 0x0600F470 RID: 62576 RVA: 0x005FAFBC File Offset: 0x005F91BC
			// (set) Token: 0x0600F471 RID: 62577 RVA: 0x005FAFC4 File Offset: 0x005F91C4
			[ClientCallableProperty(SetProperty = false)]
			internal string DisplayString { get; set; }

			// Token: 0x17004B50 RID: 19280
			// (get) Token: 0x0600F472 RID: 62578 RVA: 0x005FAFCD File Offset: 0x005F91CD
			// (set) Token: 0x0600F473 RID: 62579 RVA: 0x005FAFD5 File Offset: 0x005F91D5
			[ClientCallableProperty(SetProperty = false)]
			internal string LCID { get; set; }

			// Token: 0x0600F474 RID: 62580 RVA: 0x005FAFE0 File Offset: 0x005F91E0
			internal CurrencyInformation(int lcidCurr)
			{
				if (lcidCurr == 0)
				{
					ULS.SendTraceTag(23951125U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyInformation called with no lcidCurr");
				}
				else
				{
					ULS.SendTraceTag(23951126U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyInformation called with valid lcidCurr");
				}
				this.DisplayString = SPCurrencyList.GetCurrencyItemString(lcidCurr);
				if (this.DisplayString == null)
				{
					ULS.SendTraceTag(23951127U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyInformation.DisplayString not set");
				}
				else
				{
					ULS.SendTraceTag(23951128U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyInformation.DisplayString set");
				}
				this.LCID = lcidCurr.ToString(CultureInfo.InvariantCulture);
				if (this.LCID == null)
				{
					ULS.SendTraceTag(23951129U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyInformation.LCID not set and lcidCurr not converted to string");
					return;
				}
				ULS.SendTraceTag(23951130U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "CurrencyInformation.LCID set and lcidCurr converted to string");
			}
		}

		// Token: 0x02001716 RID: 5910
		[ClientCallableType(Name = "CurrencyInformationCollection", ServerTypeId = "C00C915F-131D-45FF-9FFB-8DF65751B89F", CollectionChildItemType = typeof(SPCurrencyList.CurrencyInformation), IsBeta = true, ValueObject = true)]
		internal class CurrencyInformationCollection : List<SPCurrencyList.CurrencyInformation>
		{
		}
	}
}
