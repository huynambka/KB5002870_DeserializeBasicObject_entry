using System;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[Serializable]
internal class FilterValuesProviderProxy : IFilterValues
{
	private string paramName;

	private string[] paramValues;

	string IFilterValues.ParameterName => paramName;

	ReadOnlyCollection<string> IFilterValues.ParameterValues
	{
		get
		{
			ReadOnlyCollection<string> result = null;
			if (paramValues != null)
			{
				result = new ReadOnlyCollection<string>(paramValues);
			}
			return result;
		}
	}

	public FilterValuesProviderProxy(IFilterValues provider)
	{
		paramName = provider.ParameterName;
		if (provider.ParameterValues != null)
		{
			paramValues = new string[provider.ParameterValues.Count];
			provider.ParameterValues.CopyTo(paramValues, 0);
		}
	}

	void IFilterValues.SetConsumerParameters(ReadOnlyCollection<ConsumerParameter> parameters)
	{
	}
}
