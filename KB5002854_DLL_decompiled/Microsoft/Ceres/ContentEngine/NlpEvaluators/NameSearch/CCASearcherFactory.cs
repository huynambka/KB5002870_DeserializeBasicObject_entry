using System;
using System.Threading;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.Phonetic;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;

public static class CCASearcherFactory
{
	private static FuzzyNameSearcher _singletonFuzzyNameSearcher;

	private static object lockObject;

	private static object LockObject
	{
		get
		{
			if (lockObject == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref lockObject, value, null);
			}
			return lockObject;
		}
	}

	public static IFuzzySearcher GetFuzzySearcher(IEvaluationService service, IOperatorDecorator decorator)
	{
		if (_singletonFuzzyNameSearcher == null && service != null && decorator != null)
		{
			lock (LockObject)
			{
				if (_singletonFuzzyNameSearcher == null)
				{
					_singletonFuzzyNameSearcher = new FuzzyNameSearcher(service, decorator);
				}
			}
		}
		return _singletonFuzzyNameSearcher;
	}

	public static ICCASearcher GetCCASearcher(CCANameSearchType searcherType, IEvaluationService service, IOperatorDecorator decorator)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		return (searcherType - 1) switch
		{
			0 => new CCAPeopleCoreNameSearch(service, decorator), 
			1 => new CCAPeopleIntentNameSearch(service, decorator), 
			2 => new CCAPeopleQuerySuggestions(service, decorator), 
			_ => throw new ArgumentException("Undefined CCANameSearcherType"), 
		};
	}
}
