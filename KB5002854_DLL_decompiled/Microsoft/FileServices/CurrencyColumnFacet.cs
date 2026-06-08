using System.Globalization;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "currencyColumn", RequiredRight = ResourceRight.None, ServerTypeId = "7e8e8ac9-04bf-4ac8-851a-0ddf75b3b46f", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class CurrencyColumnFacet : BaseColumnFacet
{
	[ClientCallableProperty(Name = "locale", RequiredRight = ResourceRight.None)]
	public string Locale { get; set; }

	internal override SPFieldType Type => (SPFieldType)6;

	public CurrencyColumnFacet()
	{
	}

	public CurrencyColumnFacet(ISPFieldCurrencyWrapper field)
	{
		try
		{
			Locale = CultureInfo.GetCultureInfo(field.CurrencyLocaleId).Name;
		}
		catch (CultureNotFoundException)
		{
		}
	}

	internal override void ApplyTo(ISPFieldWrapper field)
	{
		if (field is ISPFieldCurrencyWrapper iSPFieldCurrencyWrapper && Locale != null)
		{
			iSPFieldCurrencyWrapper.CurrencyLocaleId = CultureInfo.GetCultureInfo(Locale).LCID;
		}
	}
}
