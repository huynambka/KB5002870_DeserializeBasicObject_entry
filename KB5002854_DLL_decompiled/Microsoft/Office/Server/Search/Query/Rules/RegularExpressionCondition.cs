using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RegularExpressionCondition : QueryCondition
{
	private string pattern;

	private Regex regex;

	private List<string> captureGroupNames;

	public static int MaxPatternLength => 512;

	public string Pattern
	{
		get
		{
			return PatternInternal;
		}
		set
		{
			OnPreChange();
			ThrowIfInvalidPattern(value);
			if (pattern != value)
			{
				PatternInternal = value;
				OnAfterChange();
			}
		}
	}

	[DataMember]
	private string PatternInternal
	{
		get
		{
			return pattern;
		}
		set
		{
			if (!(pattern != value))
			{
				return;
			}
			pattern = value;
			regex = new Regex("\\A" + pattern + "\\z", RegexOptions.ExplicitCapture);
			bool flag = false;
			if (captureGroupNames == null)
			{
				captureGroupNames = new List<string>();
			}
			else
			{
				captureGroupNames.Clear();
			}
			string[] groupNames = regex.GetGroupNames();
			foreach (string text in groupNames)
			{
				if (text != "0")
				{
					captureGroupNames.Add(text);
				}
				if (text == "subjectTerms")
				{
					flag = true;
				}
			}
			if (flag)
			{
				SetSubjectTermsOrigin(BoundVariableOrigin.CaptureGroup);
			}
			else
			{
				SetSubjectTermsOrigin(BoundVariableOrigin.FullQuery);
			}
		}
	}

	internal Regex Regex => regex;

	internal override QueryConditionType Type => QueryConditionType.RegularExpression;

	public override IEnumerable<BoundVariableDefinition> BoundVariables
	{
		get
		{
			foreach (string name in captureGroupNames)
			{
				yield return new BoundVariableDefinition
				{
					Name = name,
					Type = BoundVariableType.String,
					Origin = BoundVariableOrigin.CaptureGroup
				};
			}
			if (base.SubjectTermsOrigin != BoundVariableOrigin.CaptureGroup)
			{
				yield return new BoundVariableDefinition
				{
					Name = "subjectTerms",
					Type = BoundVariableType.String,
					Origin = base.SubjectTermsOrigin
				};
			}
		}
	}

	internal RegularExpressionCondition(QueryRule parent, Guid id, string pattern, bool createdWithSimpleUI)
		: base(parent, id, MatchingOptions.FullQuery, BoundVariableOrigin.FullQuery, createdWithSimpleUI)
	{
		captureGroupNames = new List<string>();
		Pattern = pattern;
	}

	internal RegularExpressionCondition(RegularExpressionCondition source, QueryRule targetParent)
		: base(source, targetParent)
	{
		captureGroupNames = new List<string>();
		Pattern = source.pattern;
	}

	internal override QueryCondition Copy(QueryRule targetParent)
	{
		return new RegularExpressionCondition(this, targetParent);
	}

	public override void Accept(IQueryConditionVisitor visitor)
	{
		visitor.Visit(this);
	}

	private static void ThrowIfInvalidPattern(string pattern)
	{
		if (string.IsNullOrEmpty(pattern) || pattern.Length > MaxPatternLength)
		{
			throw new ArgumentOutOfRangeException("pattern");
		}
	}

	protected override void ThrowIfInvalidSubjectTermsOrigin(BoundVariableOrigin subjectTermsOrigin)
	{
		if (pattern != null)
		{
			throw new NotSupportedException();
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
