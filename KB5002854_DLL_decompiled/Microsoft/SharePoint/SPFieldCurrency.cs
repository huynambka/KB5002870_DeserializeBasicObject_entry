using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldCurrency", ServerTypeId = "{E03CA5F6-5F18-47f3-8AB4-74CABA56EE1E}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldCurrency : SPFieldNumber
{
	private const string m_strEuro = "€";

	private static SPVolatileCache<int, NumberFormatInfo> s_cacheCurrencyFormats = new SPVolatileCache<int, NumberFormatInfo>();

	private NumberFormatInfo m_nfi;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new CurrencyField();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileCurrencyField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileCurrencyField();

	public override bool ShowAsPercentage
	{
		get
		{
			return false;
		}
		set
		{
			throw new MissingFieldException();
		}
	}

	[Obsolete("This property is no longer supported and will be removed in a future release. Use CurrencyLocaleId as an alternative.")]
	public SPCurrencyFieldFormats Currency
	{
		get
		{
			return (SPCurrencyFieldFormats)CurrencyLocaleId;
		}
		set
		{
			CurrencyLocaleId = (int)value;
		}
	}

	[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.Custom, Value = "It MUST be a valid LCID")]
	[ClientCallable]
	public int CurrencyLocaleId
	{
		get
		{
			SPWeb web = base.Fields.Web;
			if (GetFieldIntValue("LCID", out var outInt))
			{
				return outInt;
			}
			return web.CurrencyLocaleID;
		}
		set
		{
			SetFieldAttributeValue("LCID", Convert.ToString(value, CultureInfo.InvariantCulture));
			m_nfi = null;
		}
	}

	internal NumberFormatInfo CurrencyFormat
	{
		get
		{
			if (m_nfi == null)
			{
				CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
				if (currentCulture.LCID == CurrencyLocaleId && (base.DisplayFormat == SPNumberFormatTypes.Automatic || base.DisplayFormat == (SPNumberFormatTypes)currentCulture.NumberFormat.CurrencyDecimalDigits))
				{
					return currentCulture.NumberFormat;
				}
				m_nfi = (NumberFormatInfo)Thread.CurrentThread.CurrentCulture.NumberFormat.Clone();
				GetCombinedNumberFormatInfo(m_nfi, CurrencyLocaleId, base.DisplayFormat);
			}
			else if (m_nfi.CurrencyDecimalDigits != (int)base.DisplayFormat)
			{
				if (base.DisplayFormat == SPNumberFormatTypes.Automatic)
				{
					m_nfi.CurrencyDecimalDigits = 2;
				}
				else
				{
					m_nfi.CurrencyDecimalDigits = (int)base.DisplayFormat;
				}
			}
			return m_nfi;
		}
	}

	public override string JSLink
	{
		get
		{
			string jSLink = base.JSLink;
			if (!string.IsNullOrEmpty(jSLink))
			{
				return jSLink;
			}
			if (GetType() == typeof(SPFieldCurrency))
			{
				return "clienttemplates.js";
			}
			return string.Empty;
		}
		set
		{
			base.JSLink = value;
		}
	}

	public SPFieldCurrency(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldCurrency(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldCurrency(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	public static string GetFieldValueAsText(double data, CultureInfo culture, int currencyLocaleId, SPNumberFormatTypes displayFormat)
	{
		NumberFormatInfo numberFormatInfo = (NumberFormatInfo)culture.NumberFormat.Clone();
		GetCombinedNumberFormatInfo(numberFormatInfo, currencyLocaleId, displayFormat);
		return FormatValue(data, numberFormatInfo);
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		double data = Convert.ToDouble(value, CultureInfo.InvariantCulture);
		return FormatValue(data, CurrencyFormat);
	}

	public static string GetFieldValueAsHtml(double data, CultureInfo culture, int currencyLocaleId, SPNumberFormatTypes displayFormat)
	{
		string fieldValueAsText = GetFieldValueAsText(data, culture, currencyLocaleId, displayFormat);
		return SPHttpUtility.HtmlEncode(fieldValueAsText);
	}

	public override string GetFieldValueForEdit(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		double data = Convert.ToDouble(value, CultureInfo.InvariantCulture);
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		return SPFieldNumber.GetFieldValueAsText(data, currentCulture, showAsPercentage: false, base.DisplayFormat);
	}

	public override void ParseAndSetValue(SPListItem item, string value)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		item[base.InternalName] = ParseValue(item, value);
	}

	public override object ParseValue(SPListItem item, string value)
	{
		CheckRequiredValue(value);
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		double fieldValueDouble = double.Parse(value, NumberStyles.Currency, CurrencyFormat);
		return SPFieldNumber.VerifyMinMaxValue(fieldValueDouble, base.MinimumValue, base.MaximumValue, base.DisplayFormat, showAsPercentage: false);
	}

	internal static string FormatValue(double data, NumberFormatInfo nfi)
	{
		return data.ToString("C", nfi);
	}

	internal static void GetCombinedNumberFormatInfo(NumberFormatInfo nfiFmt, int currencyLocaleId, SPNumberFormatTypes displayFormat)
	{
		SPNumberFormatTypes sPNumberFormatTypes = displayFormat;
		if (sPNumberFormatTypes == SPNumberFormatTypes.Automatic)
		{
			sPNumberFormatTypes = SPNumberFormatTypes.TwoDecimals;
		}
		switch (currencyLocaleId)
		{
		case -2:
		case -1:
			GetCombinedNumberFormatInfoForEuro(nfiFmt, currencyLocaleId, sPNumberFormatTypes);
			return;
		case -1055:
			currencyLocaleId = 1055;
			break;
		}
		try
		{
			NumberFormatInfo numberFormatInfo = s_cacheCurrencyFormats[currencyLocaleId];
			if (numberFormatInfo == null)
			{
				CultureInfo cultureInfo = new CultureInfo(currencyLocaleId);
				numberFormatInfo = cultureInfo.NumberFormat;
				s_cacheCurrencyFormats[currencyLocaleId] = numberFormatInfo;
			}
			nfiFmt.CurrencyPositivePattern = numberFormatInfo.CurrencyPositivePattern;
			nfiFmt.CurrencyNegativePattern = numberFormatInfo.CurrencyNegativePattern;
			nfiFmt.CurrencySymbol = numberFormatInfo.CurrencySymbol;
		}
		catch (ArgumentException)
		{
		}
		nfiFmt.CurrencyDecimalDigits = (int)sPNumberFormatTypes;
	}

	private static void GetCombinedNumberFormatInfoForEuro(NumberFormatInfo nfiFmt, int currencyLocaleId, SPNumberFormatTypes displayFormat)
	{
		int currencyNegativePattern = nfiFmt.CurrencyNegativePattern;
		_ = Thread.CurrentThread.CurrentCulture.LCID;
		int currencyPositivePattern = ((currencyLocaleId == -1) ? 2 : 3);
		switch (nfiFmt.NumberNegativePattern)
		{
		case 0:
			currencyNegativePattern = ((currencyLocaleId == -1) ? 14 : 15);
			break;
		case 1:
		case 2:
			currencyNegativePattern = ((currencyLocaleId == -1) ? 9 : 8);
			break;
		case 3:
		case 4:
			currencyNegativePattern = ((currencyLocaleId == -1) ? 11 : 10);
			break;
		}
		nfiFmt.CurrencySymbol = "€";
		nfiFmt.CurrencyPositivePattern = currencyPositivePattern;
		nfiFmt.CurrencyNegativePattern = currencyNegativePattern;
		nfiFmt.CurrencyDecimalDigits = (int)displayFormat;
	}
}
