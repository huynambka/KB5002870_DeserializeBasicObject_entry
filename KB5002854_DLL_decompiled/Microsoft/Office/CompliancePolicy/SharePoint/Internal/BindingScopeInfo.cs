using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

public class BindingScopeInfo
{
	private string scope;

	public string Scope
	{
		get
		{
			return scope;
		}
		set
		{
			scope = value;
			ScopeType = GetScopeType(scope);
		}
	}

	public Workload Workload { get; set; }

	public bool IsExempt { get; set; }

	public BindingScopeType ScopeType { get; private set; }

	public Guid? RuleId { get; set; }

	public Guid? AssociationId { get; set; }

	public BindingScopeInfo(string scope, Workload workLoad, bool isExempt)
	{
		Scope = scope;
		Workload = workLoad;
		IsExempt = isExempt;
	}

	public override bool Equals(object obj)
	{
		BindingScopeInfo bindingScopeInfo = (BindingScopeInfo)obj;
		if (Scope == bindingScopeInfo.Scope && Workload == bindingScopeInfo.Workload)
		{
			return IsExempt == bindingScopeInfo.IsExempt;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	private BindingScopeType GetScopeType(string scope)
	{
		BindingScopeType result = BindingScopeType.Individual;
		if (scope == "All")
		{
			result = BindingScopeType.Tenant;
		}
		else if (scope.Contains("#"))
		{
			result = BindingScopeType.Template;
		}
		else if (scope.Contains("1;Web;"))
		{
			result = BindingScopeType.Web;
		}
		return result;
	}
}
