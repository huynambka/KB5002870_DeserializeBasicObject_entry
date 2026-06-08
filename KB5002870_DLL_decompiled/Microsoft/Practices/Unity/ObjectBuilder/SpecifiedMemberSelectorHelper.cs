using System;
using System.Collections.Generic;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity.ObjectBuilder;

public static class SpecifiedMemberSelectorHelper
{
	public static void AddParameterResolvers(Type typeToBuild, IPolicyList policies, IEnumerable<InjectionParameterValue> parameterValues, SelectedMemberWithParameters result)
	{
		foreach (InjectionParameterValue parameterValue in parameterValues)
		{
			string text = Guid.NewGuid().ToString();
			policies.Set(parameterValue.GetResolverPolicy(typeToBuild), text);
			result.AddParameterKey(text);
		}
	}
}
