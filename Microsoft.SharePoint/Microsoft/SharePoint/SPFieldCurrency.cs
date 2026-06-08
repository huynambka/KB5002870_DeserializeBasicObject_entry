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

namespace Microsoft.SharePoint
{
	// Token: 0x020013EC RID: 5100
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldCurrency", ServerTypeId = "{E03CA5F6-5F18-47f3-8AB4-74CABA56EE1E}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldCurrency : SPFieldNumber
	{
		// Token: 0x0600CBBB RID: 52155 RVA: 0x00518F8D File Offset: 0x0051718D
		public SPFieldCurrency(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CBBC RID: 52156 RVA: 0x00518F97 File Offset: 0x00517197
		public SPFieldCurrency(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CBBD RID: 52157 RVA: 0x00518FA2 File Offset: 0x005171A2
		internal SPFieldCurrency(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003D8C RID: 15756
		// (get) Token: 0x0600CBBE RID: 52158 RVA: 0x00518FAC File Offset: 0x005171AC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new CurrencyField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003D8D RID: 15757
		// (get) Token: 0x0600CBBF RID: 52159 RVA: 0x00518FCC File Offset: 0x005171CC
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileCurrencyField();
			}
		}

		// Token: 0x17003D8E RID: 15758
		// (get) Token: 0x0600CBC0 RID: 52160 RVA: 0x00518FD3 File Offset: 0x005171D3
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileCurrencyField();
			}
		}

		// Token: 0x17003D8F RID: 15759
		// (get) Token: 0x0600CBC1 RID: 52161 RVA: 0x00518FDA File Offset: 0x005171DA
		// (set) Token: 0x0600CBC2 RID: 52162 RVA: 0x00518FDD File Offset: 0x005171DD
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

		// Token: 0x17003D90 RID: 15760
		// (get) Token: 0x0600CBC3 RID: 52163 RVA: 0x00518FE4 File Offset: 0x005171E4
		// (set) Token: 0x0600CBC4 RID: 52164 RVA: 0x00518FEC File Offset: 0x005171EC
		[Obsolete("This property is no longer supported and will be removed in a future release. Use CurrencyLocaleId as an alternative.")]
		public SPCurrencyFieldFormats Currency
		{
			get
			{
				return (SPCurrencyFieldFormats)this.CurrencyLocaleId;
			}
			set
			{
				this.CurrencyLocaleId = (int)value;
			}
		}

		// Token: 0x17003D91 RID: 15761
		// (get) Token: 0x0600CBC5 RID: 52165 RVA: 0x00518FF8 File Offset: 0x005171F8
		// (set) Token: 0x0600CBC6 RID: 52166 RVA: 0x00519028 File Offset: 0x00517228
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.Custom, Value = "It MUST be a valid LCID")]
		public int CurrencyLocaleId
		{
			get
			{
				SPWeb web = base.Fields.Web;
				int num;
				if (base.GetFieldIntValue("LCID", out num))
				{
					return num;
				}
				return web.CurrencyLocaleID;
			}
			set
			{
				base.SetFieldAttributeValue("LCID", Convert.ToString(value, CultureInfo.InvariantCulture));
				this.m_nfi = null;
			}
		}

		// Token: 0x17003D92 RID: 15762
		// (get) Token: 0x0600CBC7 RID: 52167 RVA: 0x00519048 File Offset: 0x00517248
		internal NumberFormatInfo CurrencyFormat
		{
			get
			{
				if (this.m_nfi == null)
				{
					CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
					if (currentCulture.LCID == this.CurrencyLocaleId && (base.DisplayFormat == SPNumberFormatTypes.Automatic || base.DisplayFormat == (SPNumberFormatTypes)currentCulture.NumberFormat.CurrencyDecimalDigits))
					{
						return currentCulture.NumberFormat;
					}
					this.m_nfi = (NumberFormatInfo)Thread.CurrentThread.CurrentCulture.NumberFormat.Clone();
					SPFieldCurrency.GetCombinedNumberFormatInfo(this.m_nfi, this.CurrencyLocaleId, base.DisplayFormat);
				}
				else if (this.m_nfi.CurrencyDecimalDigits != (int)base.DisplayFormat)
				{
					if (base.DisplayFormat == SPNumberFormatTypes.Automatic)
					{
						this.m_nfi.CurrencyDecimalDigits = 2;
					}
					else
					{
						this.m_nfi.CurrencyDecimalDigits = (int)base.DisplayFormat;
					}
				}
				return this.m_nfi;
			}
		}

		// Token: 0x0600CBC8 RID: 52168 RVA: 0x00519114 File Offset: 0x00517314
		public static string GetFieldValueAsText(double data, CultureInfo culture, int currencyLocaleId, SPNumberFormatTypes displayFormat)
		{
			NumberFormatInfo numberFormatInfo = (NumberFormatInfo)culture.NumberFormat.Clone();
			SPFieldCurrency.GetCombinedNumberFormatInfo(numberFormatInfo, currencyLocaleId, displayFormat);
			return SPFieldCurrency.FormatValue(data, numberFormatInfo);
		}

		// Token: 0x0600CBC9 RID: 52169 RVA: 0x00519144 File Offset: 0x00517344
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			double num = Convert.ToDouble(value, CultureInfo.InvariantCulture);
			return SPFieldCurrency.FormatValue(num, this.CurrencyFormat);
		}

		// Token: 0x0600CBCA RID: 52170 RVA: 0x00519174 File Offset: 0x00517374
		public static string GetFieldValueAsHtml(double data, CultureInfo culture, int currencyLocaleId, SPNumberFormatTypes displayFormat)
		{
			string fieldValueAsText = SPFieldCurrency.GetFieldValueAsText(data, culture, currencyLocaleId, displayFormat);
			return SPHttpUtility.HtmlEncode(fieldValueAsText);
		}

		// Token: 0x0600CBCB RID: 52171 RVA: 0x00519194 File Offset: 0x00517394
		public override string GetFieldValueForEdit(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			double num = Convert.ToDouble(value, CultureInfo.InvariantCulture);
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			return SPFieldNumber.GetFieldValueAsText(num, currentCulture, false, base.DisplayFormat);
		}

		// Token: 0x0600CBCC RID: 52172 RVA: 0x005191CF File Offset: 0x005173CF
		public override void ParseAndSetValue(SPListItem item, string value)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			item[base.InternalName] = this.ParseValue(item, value);
		}

		// Token: 0x0600CBCD RID: 52173 RVA: 0x005191F4 File Offset: 0x005173F4
		public override object ParseValue(SPListItem item, string value)
		{
			this.CheckRequiredValue(value);
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			double num = double.Parse(value, NumberStyles.Currency, this.CurrencyFormat);
			return SPFieldNumber.VerifyMinMaxValue(num, base.MinimumValue, base.MaximumValue, base.DisplayFormat, false);
		}

		// Token: 0x0600CBCE RID: 52174 RVA: 0x00519242 File Offset: 0x00517442
		internal static string FormatValue(double data, NumberFormatInfo nfi)
		{
			return data.ToString("C", nfi);
		}

		// Token: 0x0600CBCF RID: 52175 RVA: 0x00519254 File Offset: 0x00517454
		internal static void GetCombinedNumberFormatInfo(NumberFormatInfo nfiFmt, int currencyLocaleId, SPNumberFormatTypes displayFormat)
		{
			SPNumberFormatTypes spnumberFormatTypes = displayFormat;
			if (spnumberFormatTypes == SPNumberFormatTypes.Automatic)
			{
				spnumberFormatTypes = SPNumberFormatTypes.TwoDecimals;
			}
			if (currencyLocaleId == -2 || currencyLocaleId == -1)
			{
				SPFieldCurrency.GetCombinedNumberFormatInfoForEuro(nfiFmt, currencyLocaleId, spnumberFormatTypes);
				return;
			}
			if (currencyLocaleId == -1055)
			{
				currencyLocaleId = 1055;
			}
			try
			{
				NumberFormatInfo numberFormatInfo = SPFieldCurrency.s_cacheCurrencyFormats[currencyLocaleId];
				if (numberFormatInfo == null)
				{
					CultureInfo cultureInfo = new CultureInfo(currencyLocaleId);
					numberFormatInfo = cultureInfo.NumberFormat;
					SPFieldCurrency.s_cacheCurrencyFormats[currencyLocaleId] = numberFormatInfo;
				}
				nfiFmt.CurrencyPositivePattern = numberFormatInfo.CurrencyPositivePattern;
				nfiFmt.CurrencyNegativePattern = numberFormatInfo.CurrencyNegativePattern;
				nfiFmt.CurrencySymbol = numberFormatInfo.CurrencySymbol;
			}
			catch (ArgumentException)
			{
			}
			nfiFmt.CurrencyDecimalDigits = (int)spnumberFormatTypes;
		}

		// Token: 0x0600CBD0 RID: 52176 RVA: 0x005192F4 File Offset: 0x005174F4
		private static void GetCombinedNumberFormatInfoForEuro(NumberFormatInfo nfiFmt, int currencyLocaleId, SPNumberFormatTypes displayFormat)
		{
			int num = nfiFmt.CurrencyNegativePattern;
			int lcid = Thread.CurrentThread.CurrentCulture.LCID;
			int num2 = ((currencyLocaleId == -1) ? 2 : 3);
			switch (nfiFmt.NumberNegativePattern)
			{
			case 0:
				num = ((currencyLocaleId == -1) ? 14 : 15);
				break;
			case 1:
			case 2:
				num = ((currencyLocaleId == -1) ? 9 : 8);
				break;
			case 3:
			case 4:
				num = ((currencyLocaleId == -1) ? 11 : 10);
				break;
			}
			nfiFmt.CurrencySymbol = "€";
			nfiFmt.CurrencyPositivePattern = num2;
			nfiFmt.CurrencyNegativePattern = num;
			nfiFmt.CurrencyDecimalDigits = (int)displayFormat;
		}

		// Token: 0x17003D93 RID: 15763
		// (get) Token: 0x0600CBD1 RID: 52177 RVA: 0x00519388 File Offset: 0x00517588
		// (set) Token: 0x0600CBD2 RID: 52178 RVA: 0x005193C8 File Offset: 0x005175C8
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldCurrency))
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

		// Token: 0x04008323 RID: 33571
		private const string m_strEuro = "€";

		// Token: 0x04008324 RID: 33572
		private static SPVolatileCache<int, NumberFormatInfo> s_cacheCurrencyFormats = new SPVolatileCache<int, NumberFormatInfo>();

		// Token: 0x04008325 RID: 33573
		private NumberFormatInfo m_nfi;
	}
}
