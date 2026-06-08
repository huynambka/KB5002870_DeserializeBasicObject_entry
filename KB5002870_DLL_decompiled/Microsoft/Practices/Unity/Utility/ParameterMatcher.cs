using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Microsoft.Practices.Unity.Utility;

public class ParameterMatcher
{
	private readonly List<InjectionParameterValue> parametersToMatch;

	public ParameterMatcher(IEnumerable<InjectionParameterValue> parametersToMatch)
	{
		this.parametersToMatch = new List<InjectionParameterValue>(parametersToMatch);
	}

	public virtual bool Matches(IEnumerable<Type> candidate)
	{
		List<Type> list = new List<Type>(candidate);
		if (parametersToMatch.Count == list.Count)
		{
			for (int i = 0; i < parametersToMatch.Count; i++)
			{
				if (!parametersToMatch[i].MatchesType(list[i]))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public virtual bool Matches(IEnumerable<ParameterInfo> candidate)
	{
		return Matches(candidate.Select((ParameterInfo pi) => pi.ParameterType));
	}
}
