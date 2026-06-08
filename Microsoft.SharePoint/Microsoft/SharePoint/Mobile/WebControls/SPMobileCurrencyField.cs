using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002551 RID: 9553
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCurrencyField : SPMobileBaseNumberField
	{
		// Token: 0x1700703C RID: 28732
		// (get) Token: 0x060176E2 RID: 95970 RVA: 0x008EF70C File Offset: 0x008ED90C
		public SPFieldCurrency CurrencyField
		{
			get
			{
				return this.Field as SPFieldCurrency;
			}
		}

		// Token: 0x1700703D RID: 28733
		// (get) Token: 0x060176E3 RID: 95971 RVA: 0x008EF71C File Offset: 0x008ED91C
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

		// Token: 0x060176E4 RID: 95972 RVA: 0x008EF77C File Offset: 0x008ED97C
		protected override Control CreateControlForView()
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

		// Token: 0x060176E5 RID: 95973 RVA: 0x008EF7E9 File Offset: 0x008ED9E9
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
