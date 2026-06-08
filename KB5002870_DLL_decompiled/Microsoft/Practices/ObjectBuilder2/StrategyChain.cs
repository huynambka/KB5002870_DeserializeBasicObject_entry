using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2;

public class StrategyChain : IStrategyChain, IEnumerable<IBuilderStrategy>, IEnumerable
{
	private readonly List<IBuilderStrategy> strategies = new List<IBuilderStrategy>();

	public StrategyChain()
	{
	}

	public StrategyChain(IEnumerable strategies)
	{
		AddRange(strategies);
	}

	public void Add(IBuilderStrategy strategy)
	{
		strategies.Add(strategy);
	}

	public void AddRange(IEnumerable strategyEnumerable)
	{
		Guard.ArgumentNotNull(strategyEnumerable, "strategyEnumerable");
		foreach (IBuilderStrategy item in strategyEnumerable)
		{
			Add(item);
		}
	}

	public IStrategyChain Reverse()
	{
		List<IBuilderStrategy> list = new List<IBuilderStrategy>(strategies);
		list.Reverse();
		return new StrategyChain(list);
	}

	public object ExecuteBuildUp(IBuilderContext context)
	{
		int i = 0;
		try
		{
			for (; i < strategies.Count; i++)
			{
				if (context.BuildComplete)
				{
					break;
				}
				strategies[i].PreBuildUp(context);
			}
			if (context.BuildComplete)
			{
				i--;
			}
			for (i--; i >= 0; i--)
			{
				strategies[i].PostBuildUp(context);
			}
			return context.Existing;
		}
		catch (Exception)
		{
			context.RecoveryStack.ExecuteRecovery();
			throw;
		}
	}

	public void ExecuteTearDown(IBuilderContext context)
	{
		int i = 0;
		try
		{
			for (; i < strategies.Count; i++)
			{
				if (context.BuildComplete)
				{
					i--;
					break;
				}
				strategies[i].PreTearDown(context);
			}
			for (i--; i >= 0; i--)
			{
				strategies[i].PostTearDown(context);
			}
		}
		catch (Exception)
		{
			context.RecoveryStack.ExecuteRecovery();
			throw;
		}
	}

	IEnumerator<IBuilderStrategy> IEnumerable<IBuilderStrategy>.GetEnumerator()
	{
		return strategies.GetEnumerator();
	}

	public IEnumerator GetEnumerator()
	{
		return strategies.GetEnumerator();
	}
}
