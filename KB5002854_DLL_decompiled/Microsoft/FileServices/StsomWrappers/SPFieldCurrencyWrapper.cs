using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFieldCurrencyWrapper : SPFieldNumberWrapper, ISPFieldCurrencyWrapper, ISPFieldNumberWrapper, ISPFieldWrapper
{
	private readonly SPFieldCurrency m_field;

	public int CurrencyLocaleId
	{
		get
		{
			return m_field.CurrencyLocaleId;
		}
		set
		{
			m_field.CurrencyLocaleId = value;
		}
	}

	public SPFieldCurrencyWrapper(SPFieldCurrency field)
		: base((SPFieldNumber)(object)field)
	{
		m_field = field;
	}
}
