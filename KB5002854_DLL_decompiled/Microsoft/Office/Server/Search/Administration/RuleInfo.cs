using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public class RuleInfo
{
	private bool isDeleted;

	private ManagedPropertyInfo managedProperty;

	private UrlScopeRuleType urlRuleType;

	private int id;

	private ScopeRuleFilterBehavior filterBehavior;

	private ScopeRuleType ruleType;

	private string userValue;

	[DataMember]
	public bool IsDeleted
	{
		get
		{
			return isDeleted;
		}
		set
		{
			isDeleted = value;
		}
	}

	[DataMember]
	public ManagedPropertyInfo ManagedProperty
	{
		get
		{
			return managedProperty;
		}
		set
		{
			managedProperty = value;
		}
	}

	[DataMember]
	public UrlScopeRuleType UrlRuleType
	{
		get
		{
			return urlRuleType;
		}
		set
		{
			urlRuleType = value;
		}
	}

	[DataMember]
	public int Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	[DataMember]
	public ScopeRuleFilterBehavior FilterBehavior
	{
		get
		{
			return filterBehavior;
		}
		set
		{
			filterBehavior = value;
		}
	}

	[DataMember]
	public ScopeRuleType RuleType
	{
		get
		{
			return ruleType;
		}
		set
		{
			ruleType = value;
		}
	}

	[DataMember]
	public string UserValue
	{
		get
		{
			return userValue;
		}
		set
		{
			userValue = value;
		}
	}

	public RuleInfo()
	{
	}

	internal RuleInfo(ScopeRule scopeRule)
	{
		if (scopeRule.isBacked)
		{
			id = scopeRule.ID;
		}
		FilterBehavior = scopeRule.FilterBehavior;
		RuleType = scopeRule.RuleType;
		UrlRuleType = scopeRule.urlRuleType;
		UserValue = scopeRule.userValue;
		ManagedProperty = scopeRule.property;
	}
}
