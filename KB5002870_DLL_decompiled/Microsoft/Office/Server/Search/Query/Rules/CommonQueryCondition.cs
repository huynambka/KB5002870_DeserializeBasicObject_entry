using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CommonQueryCondition : QueryCondition
{
	public const double MinThresholdValue = 0.0;

	public const double MaxThresholdValue = 1.0;

	public const int MaxAdditionLength = 4000;

	public const int MaxCombinedAdditionsLength = 4000;

	[DataMember]
	private Guid sourceId;

	[DataMember]
	private string sourceName;

	[DataMember]
	private double threshold;

	[DataMember]
	private List<string> AdditionsCollection { get; set; }

	public Guid SourceId
	{
		get
		{
			return sourceId;
		}
		set
		{
			OnPreChange();
			ThrowIfInvalidSourceId(value);
			if (sourceId != value)
			{
				sourceId = value;
				OnAfterChange();
			}
		}
	}

	public string SourceName
	{
		get
		{
			return sourceName;
		}
		internal set
		{
			sourceName = value;
		}
	}

	public double Threshold
	{
		get
		{
			return threshold;
		}
		set
		{
			OnPreChange();
			ThrowIfInvalidThreshold(value);
			if (threshold != value)
			{
				threshold = value;
				OnAfterChange();
			}
		}
	}

	public IEnumerable<string> Additions
	{
		get
		{
			return AdditionsCollection;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("Additions");
			}
			OnPreChange();
			List<string> list = new List<string>();
			foreach (string item in value)
			{
				string text = item?.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(text);
				}
			}
			ThrowIfInvalidAdditions(list);
			if (AdditionsCollection != value)
			{
				AdditionsCollection = list;
				OnAfterChange();
			}
		}
	}

	internal int AdditionsCount => AdditionsCollection.Count;

	internal override QueryConditionType Type => QueryConditionType.CommonQuery;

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
			else if (base.SubjectTermsOrigin == BoundVariableOrigin.Remainder)
			{
				yield return new BoundVariableDefinition
				{
					Name = "actionTerms",
					Type = BoundVariableType.String,
					Origin = BoundVariableOrigin.MatchedTerms
				};
			}
		}
	}

	internal CommonQueryCondition(QueryRule parent, Guid id, Guid sourceId, string sourceName, bool createdWithSimpleUI)
		: base(parent, id, MatchingOptions.FullQuery, BoundVariableOrigin.FullQuery, createdWithSimpleUI)
	{
		SourceId = sourceId;
		this.sourceName = sourceName;
		Threshold = 1.0;
		AdditionsCollection = new List<string>();
	}

	internal CommonQueryCondition(CommonQueryCondition source, QueryRule targetParent)
		: base(source, targetParent)
	{
		sourceId = source.sourceId;
		sourceName = source.SourceName;
		threshold = source.threshold;
		AdditionsCollection = new List<string>(source.AdditionsCollection);
	}

	internal override QueryCondition Copy(QueryRule targetParent)
	{
		return new CommonQueryCondition(this, targetParent);
	}

	public override void Accept(IQueryConditionVisitor visitor)
	{
		visitor.Visit(this);
	}

	private static void ThrowIfInvalidThreshold(double threshold)
	{
		DataVerification.ThrowIfOutOfRange(threshold, "Threshold", 0.0, 1.0);
	}

	private static void ThrowIfInvalidSourceId(Guid sourceId)
	{
		if (sourceId == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("SourceId");
		}
	}

	protected override void ThrowIfInvalidSubjectTermsOrigin(BoundVariableOrigin subjectTermsOrigin)
	{
		if (subjectTermsOrigin != BoundVariableOrigin.FullQuery && subjectTermsOrigin != BoundVariableOrigin.MatchedTerms && subjectTermsOrigin != BoundVariableOrigin.Remainder)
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

	public static void ThrowIfInvalidAdditions(List<string> additions)
	{
		if (additions == null)
		{
			throw new ArgumentNullException("Additions");
		}
		int num = 0;
		foreach (string addition in additions)
		{
			DataVerification.ThrowIfInvalidString(addition, "Addition", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, 4000);
			if (addition.IndexOf(';') >= 0)
			{
				throw new ArgumentOutOfRangeException("Addition");
			}
			num += addition.Length + 1;
		}
		num--;
		if (num >= 4000)
		{
			throw new ArgumentOutOfRangeException("Additions");
		}
	}
}
