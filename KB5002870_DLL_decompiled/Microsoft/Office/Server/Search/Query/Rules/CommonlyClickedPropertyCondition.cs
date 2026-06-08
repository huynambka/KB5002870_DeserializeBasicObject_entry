using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CommonlyClickedPropertyCondition : QueryCondition
{
	private const int GuidStringLength = 36;

	[DataMember]
	private string propertyName;

	[DataMember]
	private double threshold;

	public static double MinThresholdValue => 0.0;

	public static double MaxThresholdValue => 1.0;

	public static int MaxCombinedPropertyValuesLength => 4000;

	[DataMember]
	private HashSet<Guid> ResultItemTypeIdCollection { get; set; }

	public string PropertyName
	{
		get
		{
			return propertyName;
		}
		set
		{
			OnPreChange();
			ThrowIfInvalidPropertyName(value);
			if (propertyName != value)
			{
				propertyName = value;
				OnAfterChange();
			}
		}
	}

	public IEnumerable<string> PropertyValues
	{
		get
		{
			return ResultItemTypeIdCollection.Select((Guid rt) => rt.ToString(null));
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("PropertyValues");
			}
			OnPreChange();
			ResultItemTypeIdCollection = TranslatePropertyValuesThrowIfInvalid(value);
			OnAfterChange();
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

	internal override QueryConditionType Type => QueryConditionType.CommonlyClickedProperty;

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
		}
	}

	internal ISet<Guid> ResultItemTypeIds => ResultItemTypeIdCollection;

	internal CommonlyClickedPropertyCondition(QueryRule parent, Guid id, string propertyName, IEnumerable<string> propertyValues, bool createdWithSimpleUI)
		: base(parent, id, MatchingOptions.FullQuery, BoundVariableOrigin.FullQuery, createdWithSimpleUI)
	{
		PropertyName = propertyName;
		PropertyValues = propertyValues;
		Threshold = 1.0;
	}

	internal CommonlyClickedPropertyCondition(CommonlyClickedPropertyCondition source, QueryRule targetParent)
		: base(source, targetParent)
	{
		propertyName = source.propertyName;
		threshold = source.threshold;
		ResultItemTypeIdCollection = new HashSet<Guid>(source.ResultItemTypeIdCollection);
	}

	internal override QueryCondition Copy(QueryRule targetParent)
	{
		return new CommonlyClickedPropertyCondition(this, targetParent);
	}

	public override void Accept(IQueryConditionVisitor visitor)
	{
		visitor.Visit(this);
	}

	private HashSet<Guid> TranslatePropertyValuesThrowIfInvalid(IEnumerable<string> values)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (string value in values)
		{
			if (!Guid.TryParse(value, out var result))
			{
				throw new ArgumentOutOfRangeException("PropertyValue");
			}
			hashSet.Add(result);
		}
		int num = 37 * hashSet.Count - 1;
		if (num <= 0 || num >= MaxCombinedPropertyValuesLength)
		{
			throw new ArgumentOutOfRangeException("PropertyValues");
		}
		return hashSet;
	}

	public static void ThrowIfInvalidThreshold(double threshold)
	{
		DataVerification.ThrowIfOutOfRange(threshold, "Threshold", MinThresholdValue, MaxThresholdValue);
	}

	public static void ThrowIfInvalidPropertyName(string propertyName)
	{
		if (propertyName.ToUpperInvariant() != "RESULTITEMTYPE")
		{
			throw new ArgumentOutOfRangeException("PropertyName");
		}
	}

	protected override void ThrowIfInvalidSubjectTermsOrigin(BoundVariableOrigin subjectTermsOrigin)
	{
		if (subjectTermsOrigin != BoundVariableOrigin.FullQuery)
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
