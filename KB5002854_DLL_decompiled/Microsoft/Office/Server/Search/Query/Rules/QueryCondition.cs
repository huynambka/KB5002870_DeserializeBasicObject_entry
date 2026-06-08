using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class QueryCondition
{
	internal const string SubjectTermsName = "subjectTerms";

	internal const string ContextTermsName = "actionTerms";

	internal const string SearchTermsName = "searchTerms";

	[DataMember]
	private Guid id;

	[DataMember]
	private BoundVariableOrigin subjectTermsOrigin;

	[DataMember]
	private MatchingOptions matchingOptions;

	[DataMember]
	public bool CreatedWithSimpleUI { get; private set; }

	internal QueryRule Parent { get; set; }

	internal abstract QueryConditionType Type { get; }

	public abstract IEnumerable<BoundVariableDefinition> BoundVariables { get; }

	public Guid Id
	{
		get
		{
			return id;
		}
		internal set
		{
			id = value;
		}
	}

	public BoundVariableOrigin SubjectTermsOrigin
	{
		get
		{
			return subjectTermsOrigin;
		}
		set
		{
			OnPreChange();
			ThrowIfInvalidSubjectTermsOrigin(value);
			if (subjectTermsOrigin != value)
			{
				subjectTermsOrigin = value;
				OnAfterChange();
			}
		}
	}

	public MatchingOptions MatchingOptions
	{
		get
		{
			return matchingOptions;
		}
		set
		{
			OnPreChange();
			ThrowIfInvalidMatchingOptions(value);
			if (matchingOptions != value)
			{
				matchingOptions = value;
				OnAfterChange();
			}
		}
	}

	public bool IsReadOnly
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

	internal QueryCondition(QueryRule parent, Guid id, MatchingOptions matchingOptions, BoundVariableOrigin subjectTermsOrigin, bool createdWithSimpleUI)
	{
		Parent = parent;
		Id = id;
		SubjectTermsOrigin = subjectTermsOrigin;
		CreatedWithSimpleUI = createdWithSimpleUI;
		MatchingOptions = matchingOptions;
	}

	internal QueryCondition(QueryCondition source, QueryRule targetParent)
	{
		Parent = targetParent;
		id = Guid.NewGuid();
		subjectTermsOrigin = source.subjectTermsOrigin;
		CreatedWithSimpleUI = source.CreatedWithSimpleUI;
		matchingOptions = source.matchingOptions;
	}

	internal abstract QueryCondition Copy(QueryRule targetParent);

	public abstract void Accept(IQueryConditionVisitor visitor);

	protected void SetSubjectTermsOrigin(BoundVariableOrigin subjectTermsOrigin)
	{
		this.subjectTermsOrigin = subjectTermsOrigin;
	}

	protected void OnPreChange()
	{
		if (Parent != null)
		{
			Parent.OnPreChange(GetType().Name);
		}
	}

	protected void OnAfterChange()
	{
		if (Parent != null)
		{
			Parent.OnAfterChange();
		}
	}

	protected abstract void ThrowIfInvalidSubjectTermsOrigin(BoundVariableOrigin value);

	protected abstract void ThrowIfInvalidMatchingOptions(MatchingOptions value);

	public override string ToString()
	{
		return $"Query Condition: Type={Type}, Id={id}. ";
	}

	internal virtual void RemapIdsForImport()
	{
		Id = Guid.NewGuid();
	}
}
