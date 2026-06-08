using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002609 RID: 9737
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCurrencyField : SPMobileBaseNumberField
	{
		// Token: 0x1700721E RID: 29214
		// (get) Token: 0x06017B2E RID: 97070 RVA: 0x00900138 File Offset: 0x008FE338
		public SPFieldCurrency CurrencyField
		{
			get
			{
				return this.Field as SPFieldCurrency;
			}
		}

		// Token: 0x1700721F RID: 29215
		// (get) Token: 0x06017B2F RID: 97071 RVA: 0x00900148 File Offset: 0x008FE348
		internal int CurrencyId
		{
			get
			{
				int num = 1033;
				if (this.CurrencyField != null)
				{
					int currencyLocaleId = this.CurrencyField.CurrencyLocaleId;
					int num2 = currencyLocaleId;
					if (num2 != -1055)
					{
						switch (num2)
						{
						case -2:
							num = 1040;
							break;
						case -1:
							num = 1031;
							break;
						default:
							num = currencyLocaleId;
							break;
						}
					}
					else
					{
						num = 1055;
					}
				}
				return num;
			}
		}

		// Token: 0x06017B30 RID: 97072 RVA: 0x009001A8 File Offset: 0x008FE3A8
		protected override MobileControl CreateControlForView()
		{
			object itemFieldValue = this.ItemFieldValue;
			if (itemFieldValue != null && itemFieldValue is double && this.CurrencyField.CurrencyFormat != null)
			{
				string text = ((double)itemFieldValue).ToString("C", this.CurrencyField.CurrencyFormat);
				if (this.NeedEllipsisRendering)
				{
					text = this.GetEllipsisString(text);
				}
				this.LabelControl.Text = text;
			}
			return this.LabelControl;
		}

		// Token: 0x06017B31 RID: 97073 RVA: 0x00900215 File Offset: 0x008FE415
		internal override double ParseValue(string numberString)
		{
			if (string.IsNullOrEmpty(numberString))
			{
				throw new ArgumentNullException("numberString");
			}
			return double.Parse(numberString, NumberStyles.Currency, Thread.CurrentThread.CurrentCulture);
		}
	}
}
