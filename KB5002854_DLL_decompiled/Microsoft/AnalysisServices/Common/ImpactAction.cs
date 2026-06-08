using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Common;

public class ImpactAction<T> : ImpactRuleBase where T : class
{
	private ImpactAction<T>[] additionalRules;

	public Action<T, string[]> Action { get; private set; }

	public Action<T, string[], string[]> MoveAction { get; private set; }

	public ImpactAction<T>[] AdditionalRules => additionalRules;

	private ImpactAction(ImpactType impactType, string[] pathMatch, string[] newPathMatch, bool useMatchStart)
		: base(impactType, pathMatch, newPathMatch, useMatchStart)
	{
		additionalRules = new ImpactAction<T>[0];
	}

	public bool TryApply(ObjectPathImpactItem impactItem, out Action<T> appliedAction)
	{
		appliedAction = null;
		if (impactItem.Type == base.ImpactType)
		{
			string[] newPathMatchResults;
			string[] previousPathMatchResults;
			switch (base.ImpactType)
			{
			case ImpactType.Created:
				if ((base.UseMatchStart && impactItem.Path.MatchStart(base.NewPathMatch, out newPathMatchResults)) || (!base.UseMatchStart && impactItem.Path.Match(base.NewPathMatch, out newPathMatchResults)))
				{
					appliedAction = delegate(T erDiagram)
					{
						Action(erDiagram, newPathMatchResults);
					};
					return true;
				}
				break;
			case ImpactType.Deleted:
				if ((base.UseMatchStart && impactItem.PreviousPath.MatchStart(base.PathMatch, out previousPathMatchResults)) || (!base.UseMatchStart && impactItem.PreviousPath.Match(base.PathMatch, out previousPathMatchResults)))
				{
					appliedAction = delegate(T erDiagram)
					{
						Action(erDiagram, previousPathMatchResults);
					};
					return true;
				}
				break;
			case ImpactType.Moved:
				if ((base.UseMatchStart && impactItem.PreviousPath.MatchStart(base.PathMatch, out previousPathMatchResults) && impactItem.Path.MatchStart(base.NewPathMatch, out newPathMatchResults)) || (!base.UseMatchStart && impactItem.PreviousPath.Match(base.PathMatch, out previousPathMatchResults) && impactItem.Path.Match(base.NewPathMatch, out newPathMatchResults)))
				{
					appliedAction = delegate(T erDiagram)
					{
						MoveAction(erDiagram, previousPathMatchResults, newPathMatchResults);
					};
					return true;
				}
				break;
			case ImpactType.Updated:
				if ((base.UseMatchStart && impactItem.PreviousPath.MatchStart(base.PathMatch, out previousPathMatchResults)) || (!base.UseMatchStart && impactItem.PreviousPath.Match(base.PathMatch, out previousPathMatchResults)))
				{
					appliedAction = delegate(T erDiagram)
					{
						Action(erDiagram, previousPathMatchResults);
					};
					return true;
				}
				break;
			}
		}
		ImpactAction<T>[] array = AdditionalRules;
		foreach (ImpactAction<T> impactAction in array)
		{
			if (impactAction.TryApply(impactItem, out appliedAction))
			{
				return true;
			}
		}
		return false;
	}

	public static void IgnoreChange(T target, string[] matches)
	{
	}

	public static void IgnoreChange(T target, string[] matches1, string[] matches2)
	{
	}

	public static ImpactAction<T> WhenUpdated(string[] path, Action<T, string[]> action)
	{
		return WhenUpdated(path, action, useMatchStart: false);
	}

	private static ImpactAction<T> WhenUpdated(string[] path, Action<T, string[]> action, bool useMatchStart)
	{
		ImpactAction<T> impactAction = new ImpactAction<T>(ImpactType.Updated, path, null, useMatchStart);
		impactAction.Action = action;
		return impactAction;
	}

	public static ImpactAction<T> WhenDeleted(string[] path, Action<T, string[]> action)
	{
		return WhenDeleted(path, action, useMatchStart: false);
	}

	private static ImpactAction<T> WhenDeleted(string[] path, Action<T, string[]> action, bool useMatchStart)
	{
		ImpactAction<T> impactAction = new ImpactAction<T>(ImpactType.Deleted, path, null, useMatchStart);
		impactAction.Action = action;
		return impactAction;
	}

	public static ImpactAction<T> WhenCreated(string[] path, Action<T, string[]> action)
	{
		return WhenCreated(path, action, useMatchStart: false);
	}

	private static ImpactAction<T> WhenCreated(string[] path, Action<T, string[]> action, bool useMatchStart)
	{
		ImpactAction<T> impactAction = new ImpactAction<T>(ImpactType.Created, null, path, useMatchStart);
		impactAction.Action = action;
		return impactAction;
	}

	public static ImpactAction<T> WhenMoved(string[] oldPath, string[] newPath, Action<T, string[], string[]> action)
	{
		return WhenMoved(oldPath, newPath, action, useMatchStart: false);
	}

	public static ImpactAction<T> WhenMoved(string[] oldPath, string[] newPath, Action<T, string[], string[]> action, bool useMatchStart)
	{
		ImpactAction<T> impactAction = new ImpactAction<T>(ImpactType.Moved, oldPath, newPath, useMatchStart);
		impactAction.MoveAction = action;
		return impactAction;
	}

	public static ImpactAction<T> WhenUpdatedSubtree(string[] path, Action<T, string[]> action)
	{
		string[] array = new string[path.Length + 1];
		path.CopyTo(array, 0);
		array[path.Length] = null;
		ImpactAction<T> impactAction = new ImpactAction<T>(ImpactType.Updated, path, null, useMatchStart: true);
		impactAction.Action = action;
		impactAction.additionalRules = new ImpactAction<T>[3]
		{
			WhenCreated(array, action, useMatchStart: true),
			WhenDeleted(array, action, useMatchStart: true),
			WhenMoved(array, new string[0], delegate(T diagram, string[] matches, string[] unused)
			{
				action(diagram, matches);
			}, useMatchStart: true)
		};
		return impactAction;
	}

	public static void ApplyRulesToImpact(IEnumerable<ObjectPathImpactItem> impact, ImpactAction<T>[] impactRules, T target, Action defaultAction)
	{
		bool flag = false;
		List<Action<T>> list = new List<Action<T>>();
		foreach (ObjectPathImpactItem item in impact)
		{
			bool flag2 = false;
			foreach (ImpactAction<T> impactAction in impactRules)
			{
				if (impactAction.TryApply(item, out var appliedAction))
				{
					list.Add(appliedAction);
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			defaultAction?.Invoke();
			return;
		}
		foreach (Action<T> item2 in list)
		{
			item2(target);
		}
	}
}
