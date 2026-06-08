using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[KnownType(typeof(CategoryContextCondition))]
[KnownType(typeof(GenericContextCondition))]
[KnownType(typeof(SourceContextCondition))]
[KnownType(typeof(UserSegmentContextCondition))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContextConditionCollection : OrderedCollectionBase<ContextCondition>
{
	private const int MaxContextConditionsInCollection = 16;

	private QueryRule parent;

	internal ContextConditionEvaluationType RequiredEvaluation { get; private set; }

	internal Dictionary<Guid, ContextCondition> SourceConditions { get; private set; }

	internal Dictionary<Guid, Dictionary<Guid, ContextCondition>> CategoryConditions { get; private set; }

	internal Dictionary<Guid, ContextCondition> UserSegmentConditions { get; private set; }

	internal QueryRule Parent
	{
		get
		{
			return parent;
		}
		set
		{
			parent = value;
			using IEnumerator<ContextCondition> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				ContextCondition current = enumerator.Current;
				current.Parent = value;
			}
		}
	}

	public override bool IsReadOnly
	{
		get
		{
			if (Parent != null)
			{
				return Parent.IsReadOnly;
			}
			return false;
		}
	}

	internal ContextConditionCollection(QueryRule parent)
		: base(int.MaxValue)
	{
		this.parent = parent;
		SourceConditions = new Dictionary<Guid, ContextCondition>();
		CategoryConditions = new Dictionary<Guid, Dictionary<Guid, ContextCondition>>();
		UserSegmentConditions = new Dictionary<Guid, ContextCondition>();
	}

	internal ContextConditionCollection Copy(QueryRule targetParent)
	{
		ContextConditionCollection contextConditionCollection = new ContextConditionCollection(targetParent);
		using IEnumerator<ContextCondition> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			ContextCondition current = enumerator.Current;
			if (current.Type != ContextConditionType.UserSegment)
			{
				contextConditionCollection.Add(current.Copy(targetParent));
			}
		}
		return contextConditionCollection;
	}

	protected override void OnPreChange()
	{
		if (Parent != null)
		{
			Parent.OnPreChange(GetType().Name);
		}
	}

	protected override void OnAfterChange()
	{
		if (Parent != null)
		{
			Parent.OnAfterChange();
		}
	}

	protected override void OnPreAddInternal(ContextCondition item)
	{
		base.OnPreAddInternal(item);
		if (base.Count >= 16)
		{
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.ContextCondition_CollectionIsFull), 16));
		}
	}

	internal override void AddInternal(ContextCondition item)
	{
		base.AddInternal(item);
		if (!IsReadOnly)
		{
			return;
		}
		if (item.Type == ContextConditionType.Source)
		{
			RequiredEvaluation |= ContextConditionEvaluationType.Source;
			if (!SourceConditions.ContainsKey(((SourceContextCondition)item).SourceId))
			{
				SourceConditions.Add(((SourceContextCondition)item).SourceId, item);
			}
		}
		else if (item.Type == ContextConditionType.Category)
		{
			RequiredEvaluation |= ContextConditionEvaluationType.Category;
			CategoryContextCondition categoryContextCondition = item as CategoryContextCondition;
			if (!CategoryConditions.TryGetValue(categoryContextCondition.TermSetId, out var value))
			{
				value = new Dictionary<Guid, ContextCondition>();
				CategoryConditions.Add(categoryContextCondition.TermSetId, value);
			}
			value[categoryContextCondition.TermId] = item;
		}
		else if (item.Type == ContextConditionType.UserSegment)
		{
			RequiredEvaluation |= ContextConditionEvaluationType.UserSegment;
			if (!UserSegmentConditions.ContainsKey(((UserSegmentContextCondition)item).UserSegmentId))
			{
				UserSegmentConditions.Add(((UserSegmentContextCondition)item).UserSegmentId, item);
			}
		}
		else
		{
			RequiredEvaluation |= ContextConditionEvaluationType.Generic;
		}
	}
}
