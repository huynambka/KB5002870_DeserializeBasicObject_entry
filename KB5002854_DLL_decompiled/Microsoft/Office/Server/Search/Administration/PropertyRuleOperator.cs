using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PropertyRuleOperator
{
	public enum DefaultOperator
	{
		IsEqual,
		NotEqual,
		Contains,
		NotContains,
		LessThan,
		GreaterThan,
		StartsWith
	}

	internal static PropertyRuleOperator IsEqual = new PropertyRuleOperator(LocStringId.ResultType_RuleOperator_Equals, LocStringId.ManageResultTypes_Conditions_Equals, "=", isFunction: false, isQuoted: true, joinedByOr: true);

	internal static PropertyRuleOperator NotEqual = new PropertyRuleOperator(LocStringId.ResultType_RuleOperator_NotEquals, LocStringId.ManageResultTypes_Conditions_NotEquals, "!=", isFunction: false, isQuoted: true, joinedByOr: false);

	internal static PropertyRuleOperator Contains = new PropertyRuleOperator(LocStringId.ResultType_RuleOperator_Contains, LocStringId.ManageResultTypes_Conditions_Contains, "Contains", isFunction: true, isQuoted: true, joinedByOr: true);

	internal static PropertyRuleOperator NotContains = new PropertyRuleOperator(LocStringId.ResultType_RuleOperator_NotContains, LocStringId.ManageResultTypes_Conditions_NotContains, "!Contains", isFunction: true, isQuoted: true, joinedByOr: false);

	internal static PropertyRuleOperator LessThan = new PropertyRuleOperator(LocStringId.ResultType_RuleOperator_LessThan, LocStringId.ManageResultTypes_Conditions_LessThan, "<", isFunction: false, isQuoted: false, joinedByOr: false);

	internal static PropertyRuleOperator GreaterThan = new PropertyRuleOperator(LocStringId.ResultType_RuleOperator_GreaterThan, LocStringId.ManageResultTypes_Conditions_GreaterThan, ">", isFunction: false, isQuoted: false, joinedByOr: false);

	internal static PropertyRuleOperator StartsWith = new PropertyRuleOperator(LocStringId.ResultType_RuleOperator_StartsWith, LocStringId.ManageResultTypes_Conditions_StartsWith, "StartsWith", isFunction: true, isQuoted: true, joinedByOr: true);

	private static Dictionary<string, DefaultOperator> _RepresentationDictionary;

	private static Dictionary<DefaultOperator, PropertyRuleOperator> _DefaultOperators;

	private LocStringId? _NameLSID;

	private LocStringId? _DescriptionLSID;

	private string _Name;

	private string _Description;

	private string _Representation;

	private bool _IsFunction;

	private bool _IsQuoted;

	private bool _JoinedByOr;

	internal static Dictionary<string, DefaultOperator> RepresentationDictionary
	{
		get
		{
			if (_RepresentationDictionary == null)
			{
				_RepresentationDictionary = new Dictionary<string, DefaultOperator>();
				_RepresentationDictionary.Add(IsEqual.Representation, DefaultOperator.IsEqual);
				_RepresentationDictionary.Add(NotEqual.Representation, DefaultOperator.NotEqual);
				_RepresentationDictionary.Add(Contains.Representation, DefaultOperator.Contains);
				_RepresentationDictionary.Add(NotContains.Representation, DefaultOperator.NotContains);
				_RepresentationDictionary.Add(LessThan.Representation, DefaultOperator.LessThan);
				_RepresentationDictionary.Add(GreaterThan.Representation, DefaultOperator.GreaterThan);
				_RepresentationDictionary.Add(StartsWith.Representation, DefaultOperator.StartsWith);
			}
			return _RepresentationDictionary;
		}
	}

	internal static Dictionary<DefaultOperator, PropertyRuleOperator> DefaultOperators
	{
		get
		{
			if (_DefaultOperators == null)
			{
				_DefaultOperators = new Dictionary<DefaultOperator, PropertyRuleOperator>();
				_DefaultOperators.Add(DefaultOperator.IsEqual, IsEqual);
				_DefaultOperators.Add(DefaultOperator.NotEqual, NotEqual);
				_DefaultOperators.Add(DefaultOperator.Contains, Contains);
				_DefaultOperators.Add(DefaultOperator.NotContains, NotContains);
				_DefaultOperators.Add(DefaultOperator.LessThan, LessThan);
				_DefaultOperators.Add(DefaultOperator.GreaterThan, GreaterThan);
				_DefaultOperators.Add(DefaultOperator.StartsWith, StartsWith);
			}
			return _DefaultOperators;
		}
	}

	[DataMember]
	internal LocStringId? NameLSID
	{
		get
		{
			return _NameLSID;
		}
		set
		{
			_NameLSID = value;
		}
	}

	[DataMember]
	internal LocStringId? DescriptionLSID
	{
		get
		{
			return _DescriptionLSID;
		}
		set
		{
			_DescriptionLSID = value;
		}
	}

	[DataMember]
	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
		}
	}

	[DataMember]
	public string Representation
	{
		get
		{
			return _Representation;
		}
		set
		{
			_Representation = value;
		}
	}

	[DataMember]
	public bool IsFunction
	{
		get
		{
			return _IsFunction;
		}
		set
		{
			_IsFunction = value;
		}
	}

	[DataMember]
	public bool IsQuoted
	{
		get
		{
			return _IsQuoted;
		}
		set
		{
			_IsQuoted = value;
		}
	}

	[DataMember]
	public bool JoinedByOr
	{
		get
		{
			return _JoinedByOr;
		}
		set
		{
			_JoinedByOr = value;
		}
	}

	public PropertyRuleOperator(string name, string description, string representation, bool isFunction, bool isQuoted, bool joinedByOr)
	{
		_Name = name;
		_Description = description;
		_Representation = representation;
		_IsFunction = isFunction;
		_IsQuoted = isQuoted;
		_JoinedByOr = joinedByOr;
	}

	internal PropertyRuleOperator(LocStringId nameLSID, LocStringId descriptionLSID, string representation, bool isFunction, bool isQuoted, bool joinedByOr)
	{
		_NameLSID = nameLSID;
		_DescriptionLSID = descriptionLSID;
		_Representation = representation;
		_IsFunction = isFunction;
		_IsQuoted = isQuoted;
		_JoinedByOr = joinedByOr;
	}

	private PropertyRuleOperator()
	{
	}

	public string GetName()
	{
		if (_NameLSID.HasValue)
		{
			return StringResourceManager.GetString(_NameLSID.Value);
		}
		return _Name;
	}

	public string GetDescription()
	{
		if (_DescriptionLSID.HasValue)
		{
			return StringResourceManager.GetString(_DescriptionLSID.Value);
		}
		return _Description;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is PropertyRuleOperator propertyRuleOperator))
		{
			return false;
		}
		return propertyRuleOperator.Representation.Equals(Representation);
	}

	public bool Equals(PropertyRuleOperator op)
	{
		return op?.Representation.Equals(Representation) ?? false;
	}

	public override int GetHashCode()
	{
		return Representation.GetHashCode();
	}
}
