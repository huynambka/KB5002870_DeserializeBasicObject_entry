using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.Model;

internal static class CurrencyUtility
{
	private static Dictionary<string, VisioCurrency> isoStringToCurrencyIDTable = new Dictionary<string, VisioCurrency>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"SYS",
			VisioCurrency.CYID_SYS
		},
		{
			"XXX",
			VisioCurrency.CYID_XXX
		},
		{
			"EUR",
			VisioCurrency.CYID_EUR
		},
		{
			"USD",
			VisioCurrency.CYID_USD
		},
		{
			"ATS",
			VisioCurrency.CYID_ATS
		},
		{
			"AUD",
			VisioCurrency.CYID_AUD
		},
		{
			"BEF",
			VisioCurrency.CYID_BEF
		},
		{
			"CAD",
			VisioCurrency.CYID_CAD
		},
		{
			"CHF",
			VisioCurrency.CYID_CHF
		},
		{
			"CNY",
			VisioCurrency.CYID_CNY
		},
		{
			"DEM",
			VisioCurrency.CYID_DEM
		},
		{
			"DKK",
			VisioCurrency.CYID_DKK
		},
		{
			"ESP",
			VisioCurrency.CYID_ESP
		},
		{
			"FIM",
			VisioCurrency.CYID_FIM
		},
		{
			"FRF",
			VisioCurrency.CYID_FRF
		},
		{
			"GBP",
			VisioCurrency.CYID_GBP
		},
		{
			"GRD",
			VisioCurrency.CYID_GRD
		},
		{
			"HKD",
			VisioCurrency.CYID_HKD
		},
		{
			"HUF",
			VisioCurrency.CYID_HUF
		},
		{
			"IDR",
			VisioCurrency.CYID_IDR
		},
		{
			"IEP",
			VisioCurrency.CYID_IEP
		},
		{
			"ILS",
			VisioCurrency.CYID_ILS
		},
		{
			"ITL",
			VisioCurrency.CYID_ITL
		},
		{
			"JPY",
			VisioCurrency.CYID_JPY
		},
		{
			"KRW",
			VisioCurrency.CYID_KRW
		},
		{
			"LUF",
			VisioCurrency.CYID_LUF
		},
		{
			"MXN",
			VisioCurrency.CYID_MXN
		},
		{
			"MYR",
			VisioCurrency.CYID_MYR
		},
		{
			"NLG",
			VisioCurrency.CYID_NLG
		},
		{
			"NOK",
			VisioCurrency.CYID_NOK
		},
		{
			"NZD",
			VisioCurrency.CYID_NZD
		},
		{
			"PHP",
			VisioCurrency.CYID_PHP
		},
		{
			"PLZ",
			VisioCurrency.CYID_PLZ
		},
		{
			"PTE",
			VisioCurrency.CYID_PTE
		},
		{
			"ROL",
			VisioCurrency.CYID_ROL
		},
		{
			"RUR",
			VisioCurrency.CYID_RUR
		},
		{
			"SEK",
			VisioCurrency.CYID_SEK
		},
		{
			"SGD",
			VisioCurrency.CYID_SGD
		},
		{
			"THB",
			VisioCurrency.CYID_THB
		},
		{
			"TWD",
			VisioCurrency.CYID_TWD
		},
		{
			"XEU",
			VisioCurrency.CYID_XEU
		},
		{
			"YUN",
			VisioCurrency.CYID_YUN
		},
		{
			"ZAR",
			VisioCurrency.CYID_ZAR
		},
		{
			"ARS",
			VisioCurrency.CYID_ARS
		},
		{
			"BMD",
			VisioCurrency.CYID_BMD
		},
		{
			"BOB",
			VisioCurrency.CYID_BOB
		},
		{
			"BRR",
			VisioCurrency.CYID_BRR
		},
		{
			"BSD",
			VisioCurrency.CYID_BSD
		},
		{
			"CLP",
			VisioCurrency.CYID_CLP
		},
		{
			"COP",
			VisioCurrency.CYID_COP
		},
		{
			"CRC",
			VisioCurrency.CYID_CRC
		},
		{
			"CZK",
			VisioCurrency.CYID_CZK
		},
		{
			"DOP",
			VisioCurrency.CYID_DOP
		},
		{
			"ECS",
			VisioCurrency.CYID_ECS
		},
		{
			"EGP",
			VisioCurrency.CYID_EGP
		},
		{
			"HNL",
			VisioCurrency.CYID_HNL
		},
		{
			"INR",
			VisioCurrency.CYID_INR
		},
		{
			"JMD",
			VisioCurrency.CYID_JMD
		},
		{
			"JOD",
			VisioCurrency.CYID_JOD
		},
		{
			"KWD",
			VisioCurrency.CYID_KWD
		},
		{
			"MOP",
			VisioCurrency.CYID_MOP
		},
		{
			"NIO",
			VisioCurrency.CYID_NIO
		},
		{
			"PAB",
			VisioCurrency.CYID_PAB
		},
		{
			"PEN",
			VisioCurrency.CYID_PEN
		},
		{
			"PKR",
			VisioCurrency.CYID_PKR
		},
		{
			"PYG",
			VisioCurrency.CYID_PYG
		},
		{
			"SAR",
			VisioCurrency.CYID_SAR
		},
		{
			"SIT",
			VisioCurrency.CYID_SIT
		},
		{
			"SKK",
			VisioCurrency.CYID_SKK
		},
		{
			"SVC",
			VisioCurrency.CYID_SVC
		},
		{
			"TRY",
			VisioCurrency.CYID_TRY
		},
		{
			"TTD",
			VisioCurrency.CYID_TTD
		},
		{
			"UYU",
			VisioCurrency.CYID_UYU
		},
		{
			"VEB",
			VisioCurrency.CYID_VEB
		},
		{
			"VND",
			VisioCurrency.CYID_VND
		},
		{
			"BRL",
			VisioCurrency.CYID_BRL
		},
		{
			"PLN",
			VisioCurrency.CYID_PLN
		},
		{
			"RUB",
			VisioCurrency.CYID_RUB
		},
		{
			"YUM",
			VisioCurrency.CYID_YUM
		},
		{
			"BYB",
			VisioCurrency.CYID_BYB
		},
		{
			"UAH",
			VisioCurrency.CYID_UAH
		},
		{
			"AFA",
			VisioCurrency.CYID_AFA
		},
		{
			"ALL",
			VisioCurrency.CYID_ALL
		},
		{
			"DZD",
			VisioCurrency.CYID_DZD
		},
		{
			"ADP",
			VisioCurrency.CYID_ADP
		},
		{
			"AOA",
			VisioCurrency.CYID_AOA
		},
		{
			"XCD",
			VisioCurrency.CYID_XCD
		},
		{
			"AMD",
			VisioCurrency.CYID_AMD
		},
		{
			"AWG",
			VisioCurrency.CYID_AWG
		},
		{
			"AZM",
			VisioCurrency.CYID_AZM
		},
		{
			"BHD",
			VisioCurrency.CYID_BHD
		},
		{
			"BDT",
			VisioCurrency.CYID_BDT
		},
		{
			"BBD",
			VisioCurrency.CYID_BBD
		},
		{
			"BYR",
			VisioCurrency.CYID_BYR
		},
		{
			"BZD",
			VisioCurrency.CYID_BZD
		},
		{
			"XOF",
			VisioCurrency.CYID_XOF
		},
		{
			"BTN",
			VisioCurrency.CYID_BTN
		},
		{
			"BAM",
			VisioCurrency.CYID_BAM
		},
		{
			"BWP",
			VisioCurrency.CYID_BWP
		},
		{
			"BND",
			VisioCurrency.CYID_BND
		},
		{
			"BGL",
			VisioCurrency.CYID_BGL
		},
		{
			"BGN",
			VisioCurrency.CYID_BGN
		},
		{
			"BIF",
			VisioCurrency.CYID_BIF
		},
		{
			"KHR",
			VisioCurrency.CYID_KHR
		},
		{
			"XAF",
			VisioCurrency.CYID_XAF
		},
		{
			"CVE",
			VisioCurrency.CYID_CVE
		},
		{
			"KYD",
			VisioCurrency.CYID_KYD
		},
		{
			"KMF",
			VisioCurrency.CYID_KMF
		},
		{
			"CDF",
			VisioCurrency.CYID_CDF
		},
		{
			"HRK",
			VisioCurrency.CYID_HRK
		},
		{
			"CUP",
			VisioCurrency.CYID_CUP
		},
		{
			"CYP",
			VisioCurrency.CYID_CYP
		},
		{
			"DJF",
			VisioCurrency.CYID_DJF
		},
		{
			"ERN",
			VisioCurrency.CYID_ERN
		},
		{
			"TPE",
			VisioCurrency.CYID_TPE
		},
		{
			"EEK",
			VisioCurrency.CYID_EEK
		},
		{
			"ETB",
			VisioCurrency.CYID_ETB
		},
		{
			"FKP",
			VisioCurrency.CYID_FKP
		},
		{
			"FJD",
			VisioCurrency.CYID_FJD
		},
		{
			"XPF",
			VisioCurrency.CYID_XPF
		},
		{
			"GMD",
			VisioCurrency.CYID_GMD
		},
		{
			"GEL",
			VisioCurrency.CYID_GEL
		},
		{
			"GHC",
			VisioCurrency.CYID_GHC
		},
		{
			"GIP",
			VisioCurrency.CYID_GIP
		},
		{
			"GTQ",
			VisioCurrency.CYID_GTQ
		},
		{
			"GNF",
			VisioCurrency.CYID_GNF
		},
		{
			"GWP",
			VisioCurrency.CYID_GWP
		},
		{
			"GYD",
			VisioCurrency.CYID_GYD
		},
		{
			"HTG",
			VisioCurrency.CYID_HTG
		},
		{
			"ISK",
			VisioCurrency.CYID_ISK
		},
		{
			"IRR",
			VisioCurrency.CYID_IRR
		},
		{
			"IQD",
			VisioCurrency.CYID_IQD
		},
		{
			"KZT",
			VisioCurrency.CYID_KZT
		},
		{
			"KES",
			VisioCurrency.CYID_KES
		},
		{
			"KPW",
			VisioCurrency.CYID_KPW
		},
		{
			"KGS",
			VisioCurrency.CYID_KGS
		},
		{
			"LAK",
			VisioCurrency.CYID_LAK
		},
		{
			"LVL",
			VisioCurrency.CYID_LVL
		},
		{
			"LBP",
			VisioCurrency.CYID_LBP
		},
		{
			"LSL",
			VisioCurrency.CYID_LSL
		},
		{
			"LRD",
			VisioCurrency.CYID_LRD
		},
		{
			"LYD",
			VisioCurrency.CYID_LYD
		},
		{
			"LTL",
			VisioCurrency.CYID_LTL
		},
		{
			"MKD",
			VisioCurrency.CYID_MKD
		},
		{
			"MGF",
			VisioCurrency.CYID_MGF
		},
		{
			"MWK",
			VisioCurrency.CYID_MWK
		},
		{
			"MVR",
			VisioCurrency.CYID_MVR
		},
		{
			"MTL",
			VisioCurrency.CYID_MTL
		},
		{
			"MRO",
			VisioCurrency.CYID_MRO
		},
		{
			"MUR",
			VisioCurrency.CYID_MUR
		},
		{
			"MDL",
			VisioCurrency.CYID_MDL
		},
		{
			"MNT",
			VisioCurrency.CYID_MNT
		},
		{
			"MAD",
			VisioCurrency.CYID_MAD
		},
		{
			"MZM",
			VisioCurrency.CYID_MZM
		},
		{
			"MMK",
			VisioCurrency.CYID_MMK
		},
		{
			"NAD",
			VisioCurrency.CYID_NAD
		},
		{
			"NPR",
			VisioCurrency.CYID_NPR
		},
		{
			"ANG",
			VisioCurrency.CYID_ANG
		},
		{
			"NGN",
			VisioCurrency.CYID_NGN
		},
		{
			"OMR",
			VisioCurrency.CYID_OMR
		},
		{
			"PGK",
			VisioCurrency.CYID_PGK
		},
		{
			"QAR",
			VisioCurrency.CYID_QAR
		},
		{
			"RWF",
			VisioCurrency.CYID_RWF
		},
		{
			"SHP",
			VisioCurrency.CYID_SHP
		},
		{
			"WST",
			VisioCurrency.CYID_WST
		},
		{
			"STD",
			VisioCurrency.CYID_STD
		},
		{
			"SCR",
			VisioCurrency.CYID_SCR
		},
		{
			"SLL",
			VisioCurrency.CYID_SLL
		},
		{
			"SBD",
			VisioCurrency.CYID_SBD
		},
		{
			"SOS",
			VisioCurrency.CYID_SOS
		},
		{
			"LKR",
			VisioCurrency.CYID_LKR
		},
		{
			"SDD",
			VisioCurrency.CYID_SDD
		},
		{
			"SRG",
			VisioCurrency.CYID_SRG
		},
		{
			"SZL",
			VisioCurrency.CYID_SZL
		},
		{
			"SYP",
			VisioCurrency.CYID_SYP
		},
		{
			"TJR",
			VisioCurrency.CYID_TJR
		},
		{
			"TJS",
			VisioCurrency.CYID_TJS
		},
		{
			"TZS",
			VisioCurrency.CYID_TZS
		},
		{
			"TOP",
			VisioCurrency.CYID_TOP
		},
		{
			"TND",
			VisioCurrency.CYID_TND
		},
		{
			"TMM",
			VisioCurrency.CYID_TMM
		},
		{
			"UGX",
			VisioCurrency.CYID_UGX
		},
		{
			"AED",
			VisioCurrency.CYID_AED
		},
		{
			"UZS",
			VisioCurrency.CYID_UZS
		},
		{
			"VUV",
			VisioCurrency.CYID_VUV
		},
		{
			"YER",
			VisioCurrency.CYID_YER
		},
		{
			"ZMK",
			VisioCurrency.CYID_ZMK
		},
		{
			"ZWD",
			VisioCurrency.CYID_ZWD
		},
		{
			"VEF",
			VisioCurrency.CYID_VEF
		},
		{
			"MGA",
			VisioCurrency.CYID_MGA
		},
		{
			"RSD",
			VisioCurrency.CYID_RSD
		},
		{
			"CSD",
			VisioCurrency.CYID_CSD
		}
	};

	internal static VisioCurrency NumberToCurrencyID(int currencyTypeValue)
	{
		VisioCurrency result = VisioCurrency.CYID_INVALID;
		if (currencyTypeValue >= 0 && currencyTypeValue <= 204)
		{
			result = (VisioCurrency)checked((short)currencyTypeValue);
		}
		return result;
	}

	internal static VisioCurrency ISOStringToCurrencyID(string isoString)
	{
		VisioCurrency value = VisioCurrency.CYID_INVALID;
		if (isoString != null && isoString.Length == 3)
		{
			isoStringToCurrencyIDTable.TryGetValue(isoString, out value);
		}
		return value;
	}

	public static bool TryParse(string stringCurrency, out Currency currency)
	{
		VisioCurrency visioCurrency = VisioCurrency.CYID_USEDEFAULT;
		currency = default(Currency);
		int i = 0;
		checked
		{
			if (i < stringCurrency.Length && ('+'.Equals(stringCurrency[i]) || '-'.Equals(stringCurrency[i])))
			{
				i++;
			}
			for (; i < stringCurrency.Length && (char.IsDigit(stringCurrency[i]) || '.'.CompareTo(stringCurrency[i]) == 0); i++)
			{
			}
			string s = stringCurrency.Substring(0, i);
			if (!double.TryParse(s, out var result))
			{
				return false;
			}
			if (i < stringCurrency.Length)
			{
				string isoString = stringCurrency.Substring(i);
				visioCurrency = ISOStringToCurrencyID(isoString);
				if (visioCurrency == VisioCurrency.CYID_INVALID)
				{
					return false;
				}
			}
			currency = new Currency(result, visioCurrency);
			return true;
		}
	}

	internal static VisioCurrency GetDefault(EntryContext context)
	{
		RegionInfo regionInfo = null;
		try
		{
			int langIDForDocument = Helper.GetLangIDForDocument(context);
			if (langIDForDocument != CultureInfo.CurrentCulture.LCID)
			{
				regionInfo = new RegionInfo(Helper.GetLangIDForDocument(context));
			}
		}
		catch (ArgumentException)
		{
		}
		if (regionInfo == null)
		{
			regionInfo = RegionInfo.CurrentRegion;
		}
		return ISOStringToCurrencyID(regionInfo.ISOCurrencySymbol);
	}

	internal static string GetCurrencySymbol(VisioCurrency currencyID, EntryContext context, NumberFormatInfo numberFormat)
	{
		if (currencyID == GetDefault(context))
		{
			return numberFormat.CurrencySymbol;
		}
		return GetCurrencyShortString(currencyID);
	}

	internal static string GetCurrencyShortString(VisioCurrency currencyID)
	{
		string result = string.Empty;
		if (currencyID != VisioCurrency.CYID_INVALID)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}_Short", new object[1] { currencyID.ToString() });
			result = StringResourceManager.GetString(text);
		}
		return result;
	}

	internal static string GetCurrencyDescriptionString(VisioCurrency currencyID)
	{
		string result = string.Empty;
		if (currencyID != VisioCurrency.CYID_INVALID)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}_Long", new object[1] { currencyID.ToString() });
			result = StringResourceManager.GetString(text);
		}
		return result;
	}

	internal static string TokenToString(Currency currency, EntryContext context)
	{
		string empty = string.Empty;
		VisioCurrency visioCurrency = GetDefault(context);
		VisioCurrency visioCurrency2 = currency.CurrencyID;
		bool flag = false;
		if (IsReserved(visioCurrency2))
		{
			visioCurrency2 = VisioCurrency.CYID_SYS;
		}
		else if (visioCurrency2 == VisioCurrency.CYID_USEDEFAULT)
		{
			visioCurrency2 = visioCurrency;
			flag = true;
		}
		else if (visioCurrency2 == visioCurrency)
		{
			flag = true;
		}
		else if (visioCurrency2 == VisioCurrency.CYID_INVALID)
		{
			flag = true;
		}
		double value = currency.Value;
		NumberFormatInfo numberFormat = Helper.GetCultureInfoForDocument(context).NumberFormat;
		if (flag)
		{
			return value.ToString("c", numberFormat);
		}
		if (visioCurrency2 != VisioCurrency.CYID_XXX)
		{
			NumberFormatInfo numberFormatInfo = (NumberFormatInfo)numberFormat.Clone();
			numberFormatInfo.CurrencySymbol = GetCurrencyShortString(visioCurrency2);
			return value.ToString("c", numberFormatInfo);
		}
		return value.ToString(NumberFormatInfo.CurrentInfo);
	}

	private static bool IsReserved(VisioCurrency currencyID)
	{
		if (currencyID < VisioCurrency.CYID__02 || currencyID > VisioCurrency.CYID__09)
		{
			if (currencyID >= VisioCurrency.CYID__33)
			{
				return currencyID <= VisioCurrency.CYID__37;
			}
			return false;
		}
		return true;
	}
}
