using System;

namespace Microsoft.SharePoint.SoapServer;

internal class FormsValidatorImpl : SoapArgumentsValidatorBase, IForms
{
	private IForms m_Impl;

	internal FormsValidatorImpl(IForms impl)
	{
		if (impl == null)
		{
			throw new ArgumentNullException();
		}
		m_Impl = impl;
	}

	public string GetFormCollection(string ListName)
	{
		return m_Impl.GetFormCollection(ListName);
	}

	public string GetForm(string ListName, string FormUrl)
	{
		ValidateNotEmptyArgument("formUrl", FormUrl);
		return m_Impl.GetForm(ListName, FormUrl);
	}
}
