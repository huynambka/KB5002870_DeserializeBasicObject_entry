using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileCurrencyField : SPMobileBaseNumberField
{
	public SPFieldCurrency CurrencyField => Field as SPFieldCurrency;

	internal int CurrencyId
	{
		get
		{
			int result = 1033;
			if (CurrencyField != null)
			{
				int currencyLocaleId = CurrencyField.CurrencyLocaleId;
				result = currencyLocaleId switch
				{
					-1 => 1031, 
					-2 => 1040, 
					-1055 => 1055, 
					_ => currencyLocaleId, 
				};
			}
			return result;
		}
	}

	protected override MobileControl CreateControlForView()
	{
		object itemFieldValue = ItemFieldValue;
		if (itemFieldValue != null && itemFieldValue is double && CurrencyField.CurrencyFormat != null)
		{
			string text = ((double)itemFieldValue).ToString("C", CurrencyField.CurrencyFormat);
			if (NeedEllipsisRendering)
			{
				text = GetEllipsisString(text);
			}
			LabelControl.Text = text;
		}
		return LabelControl;
	}

	internal override double ParseValue(string numberString)
	{
		if (string.IsNullOrEmpty(numberString))
		{
			throw new ArgumentNullException("numberString");
		}
		return double.Parse(numberString, NumberStyles.Currency, Thread.CurrentThread.CurrentCulture);
	}
}
