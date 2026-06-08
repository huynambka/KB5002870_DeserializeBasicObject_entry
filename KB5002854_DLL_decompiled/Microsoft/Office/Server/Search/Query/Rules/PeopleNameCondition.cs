using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PeopleNameCondition : QueryCondition
{
	internal override QueryConditionType Type => QueryConditionType.PeopleName;

	public override IEnumerable<BoundVariableDefinition> BoundVariables
	{
		get
		{
			yield return new BoundVariableDefinition
			{
				Name = "subjectTerms",
				Type = BoundVariableType.String,
				Origin = base.SubjectTermsOrigin
			};
			if (base.SubjectTermsOrigin == BoundVariableOrigin.MatchedTerms)
			{
				yield return new BoundVariableDefinition
				{
					Name = "actionTerms",
					Type = BoundVariableType.String,
					Origin = BoundVariableOrigin.Remainder
				};
			}
		}
	}

	internal PeopleNameCondition(QueryRule parent, Guid id, bool createdWithSimpleUI)
		: base(parent, id, MatchingOptions.FullQuery, BoundVariableOrigin.FullQuery, createdWithSimpleUI)
	{
	}

	internal PeopleNameCondition(PeopleNameCondition source, QueryRule targetParent)
		: base(source, targetParent)
	{
	}

	internal override QueryCondition Copy(QueryRule targetParent)
	{
		return new PeopleNameCondition(this, targetParent);
	}

	public override void Accept(IQueryConditionVisitor visitor)
	{
		visitor.Visit(this);
	}

	protected override void ThrowIfInvalidSubjectTermsOrigin(BoundVariableOrigin subjectTermsOrigin)
	{
		if (subjectTermsOrigin != BoundVariableOrigin.FullQuery && subjectTermsOrigin != BoundVariableOrigin.MatchedTerms)
		{
			throw new ArgumentOutOfRangeException("SubjectTermsOrigin");
		}
	}

	protected override void ThrowIfInvalidMatchingOptions(MatchingOptions matchingOptions)
	{
		if (matchingOptions != MatchingOptions.FullQuery)
		{
			throw new ArgumentOutOfRangeException("MatchingOptions");
		}
	}
}
