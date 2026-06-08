using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2;

public class StagedStrategyChain<TStageEnum> : IStagedStrategyChain
{
	private readonly StagedStrategyChain<TStageEnum> innerChain;

	private readonly object lockObject = new object();

	private readonly List<IBuilderStrategy>[] stages;

	public StagedStrategyChain()
	{
		stages = new List<IBuilderStrategy>[NumberOfEnumValues()];
		for (int i = 0; i < stages.Length; i++)
		{
			stages[i] = new List<IBuilderStrategy>();
		}
	}

	public StagedStrategyChain(StagedStrategyChain<TStageEnum> innerChain)
		: this()
	{
		this.innerChain = innerChain;
	}

	public void Add(IBuilderStrategy strategy, TStageEnum stage)
	{
		lock (lockObject)
		{
			stages[Convert.ToInt32(stage)].Add(strategy);
		}
	}

	public void AddNew<TStrategy>(TStageEnum stage) where TStrategy : IBuilderStrategy, new()
	{
		Add(new TStrategy(), stage);
	}

	public void Clear()
	{
		lock (lockObject)
		{
			List<IBuilderStrategy>[] array = stages;
			foreach (List<IBuilderStrategy> list in array)
			{
				list.Clear();
			}
		}
	}

	public IStrategyChain MakeStrategyChain()
	{
		lock (lockObject)
		{
			StrategyChain strategyChain = new StrategyChain();
			for (int i = 0; i < stages.Length; i++)
			{
				FillStrategyChain(strategyChain, i);
			}
			return strategyChain;
		}
	}

	private void FillStrategyChain(StrategyChain chain, int index)
	{
		lock (lockObject)
		{
			if (innerChain != null)
			{
				innerChain.FillStrategyChain(chain, index);
			}
			chain.AddRange(stages[index]);
		}
	}

	private static int NumberOfEnumValues()
	{
		return typeof(TStageEnum).GetFields(BindingFlags.Static | BindingFlags.Public).Length;
	}
}
