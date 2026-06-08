using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.Claims;

internal sealed class SPProviderSearchArgumentNames : IEnumerable<string>, IEnumerable
{
	private IEnumerable<SPProviderSearchArguments> m_Arguments;

	public SPProviderSearchArgumentNames(IEnumerable<SPProviderSearchArguments> arguments)
	{
		if (arguments == null)
		{
			throw new ArgumentNullException("arguments");
		}
		m_Arguments = arguments;
	}

	public IEnumerator<string> GetEnumerator()
	{
		foreach (SPProviderSearchArguments argument in m_Arguments)
		{
			yield return argument.ProviderName;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		foreach (SPProviderSearchArguments argument in m_Arguments)
		{
			yield return argument.ProviderName;
		}
	}
}
