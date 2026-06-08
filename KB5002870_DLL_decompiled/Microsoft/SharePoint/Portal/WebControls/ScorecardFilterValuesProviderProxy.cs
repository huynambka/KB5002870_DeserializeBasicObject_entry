using System;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Portal.WebControls;

[Serializable]
internal class ScorecardFilterValuesProviderProxy : IScorecardFilterValues
{
	private string odcName;

	private string[] paramValues;

	string IScorecardFilterValues.OdcFileName => odcName;

	ReadOnlyCollection<string> IScorecardFilterValues.ParameterMemberUniqueNames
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

	public ScorecardFilterValuesProviderProxy(IScorecardFilterValues provider)
	{
		odcName = provider.OdcFileName;
		if (provider.ParameterMemberUniqueNames != null)
		{
			paramValues = new string[provider.ParameterMemberUniqueNames.Count];
			provider.ParameterMemberUniqueNames.CopyTo(paramValues, 0);
		}
	}
}
