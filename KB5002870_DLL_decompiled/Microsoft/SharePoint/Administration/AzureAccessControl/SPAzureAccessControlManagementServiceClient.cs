using System;
using System.CodeDom.Compiler;
using System.Data.Services.Client;

namespace Microsoft.SharePoint.Administration.AzureAccessControl;

internal class SPAzureAccessControlManagementServiceClient : DataServiceContext
{
	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<ServiceKey> _ServiceKeys;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<IdentityProvider> _IdentityProviders;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<IdentityProviderAddress> _IdentityProviderAddresses;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<IdentityProviderKey> _IdentityProviderKeys;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<ClaimType> _ClaimTypes;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<IdentityProviderClaimType> _IdentityProviderClaimTypes;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<Delegation> _Delegations;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<PrincipalAddress> _PrincipalAddresses;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<PrincipalIdentityProvider> _PrincipalIdentityProviders;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<PrincipalKey> _PrincipalKeys;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<Principal> _Principals;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<RuleGroup> _RuleGroups;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<PrincipalRuleGroup> _PrincipalRuleGroups;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<Issuer> _Issuers;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<Rule> _Rules;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<Authorization> _Authorizations;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceQuery<ConditionalRule> _ConditionalRules;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<ServiceKey> ServiceKeys
	{
		get
		{
			if (_ServiceKeys == null)
			{
				_ServiceKeys = CreateQuery<ServiceKey>("ServiceKeys");
			}
			return _ServiceKeys;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<IdentityProvider> IdentityProviders
	{
		get
		{
			if (_IdentityProviders == null)
			{
				_IdentityProviders = CreateQuery<IdentityProvider>("IdentityProviders");
			}
			return _IdentityProviders;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<IdentityProviderAddress> IdentityProviderAddresses
	{
		get
		{
			if (_IdentityProviderAddresses == null)
			{
				_IdentityProviderAddresses = CreateQuery<IdentityProviderAddress>("IdentityProviderAddresses");
			}
			return _IdentityProviderAddresses;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<IdentityProviderKey> IdentityProviderKeys
	{
		get
		{
			if (_IdentityProviderKeys == null)
			{
				_IdentityProviderKeys = CreateQuery<IdentityProviderKey>("IdentityProviderKeys");
			}
			return _IdentityProviderKeys;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<ClaimType> ClaimTypes
	{
		get
		{
			if (_ClaimTypes == null)
			{
				_ClaimTypes = CreateQuery<ClaimType>("ClaimTypes");
			}
			return _ClaimTypes;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<IdentityProviderClaimType> IdentityProviderClaimTypes
	{
		get
		{
			if (_IdentityProviderClaimTypes == null)
			{
				_IdentityProviderClaimTypes = CreateQuery<IdentityProviderClaimType>("IdentityProviderClaimTypes");
			}
			return _IdentityProviderClaimTypes;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<Delegation> Delegations
	{
		get
		{
			if (_Delegations == null)
			{
				_Delegations = CreateQuery<Delegation>("Delegations");
			}
			return _Delegations;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<PrincipalAddress> PrincipalAddresses
	{
		get
		{
			if (_PrincipalAddresses == null)
			{
				_PrincipalAddresses = CreateQuery<PrincipalAddress>("PrincipalAddresses");
			}
			return _PrincipalAddresses;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<PrincipalIdentityProvider> PrincipalIdentityProviders
	{
		get
		{
			if (_PrincipalIdentityProviders == null)
			{
				_PrincipalIdentityProviders = CreateQuery<PrincipalIdentityProvider>("PrincipalIdentityProviders");
			}
			return _PrincipalIdentityProviders;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<PrincipalKey> PrincipalKeys
	{
		get
		{
			if (_PrincipalKeys == null)
			{
				_PrincipalKeys = CreateQuery<PrincipalKey>("PrincipalKeys");
			}
			return _PrincipalKeys;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<Principal> Principals
	{
		get
		{
			if (_Principals == null)
			{
				_Principals = CreateQuery<Principal>("Principals");
			}
			return _Principals;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<RuleGroup> RuleGroups
	{
		get
		{
			if (_RuleGroups == null)
			{
				_RuleGroups = CreateQuery<RuleGroup>("RuleGroups");
			}
			return _RuleGroups;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<PrincipalRuleGroup> PrincipalRuleGroups
	{
		get
		{
			if (_PrincipalRuleGroups == null)
			{
				_PrincipalRuleGroups = CreateQuery<PrincipalRuleGroup>("PrincipalRuleGroups");
			}
			return _PrincipalRuleGroups;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<Issuer> Issuers
	{
		get
		{
			if (_Issuers == null)
			{
				_Issuers = CreateQuery<Issuer>("Issuers");
			}
			return _Issuers;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<Rule> Rules
	{
		get
		{
			if (_Rules == null)
			{
				_Rules = CreateQuery<Rule>("Rules");
			}
			return _Rules;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<Authorization> Authorizations
	{
		get
		{
			if (_Authorizations == null)
			{
				_Authorizations = CreateQuery<Authorization>("Authorizations");
			}
			return _Authorizations;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceQuery<ConditionalRule> ConditionalRules
	{
		get
		{
			if (_ConditionalRules == null)
			{
				_ConditionalRules = CreateQuery<ConditionalRule>("ConditionalRules");
			}
			return _ConditionalRules;
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public SPAzureAccessControlManagementServiceClient(Uri serviceRoot)
		: base(serviceRoot)
	{
		base.ResolveName = ResolveNameFromType;
		base.ResolveType = ResolveTypeFromName;
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	protected Type ResolveTypeFromName(string typeName)
	{
		if (typeName.StartsWith("Microsoft.Cloud.AccessControlR4.Management", StringComparison.Ordinal))
		{
			return GetType().Assembly.GetType("Microsoft.SharePoint.Administration.AzureAccessControl" + typeName.Substring(42), throwOnError: false);
		}
		return null;
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	protected string ResolveNameFromType(Type clientType)
	{
		if (clientType.Namespace.Equals("Microsoft.SharePoint.Administration.AzureAccessControl", StringComparison.Ordinal))
		{
			return "Microsoft.Cloud.AccessControlR4.Management." + clientType.Name;
		}
		return null;
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToServiceKeys(ServiceKey serviceKey)
	{
		AddObject("ServiceKeys", serviceKey);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToIdentityProviders(IdentityProvider identityProvider)
	{
		AddObject("IdentityProviders", identityProvider);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToIdentityProviderAddresses(IdentityProviderAddress identityProviderAddress)
	{
		AddObject("IdentityProviderAddresses", identityProviderAddress);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToIdentityProviderKeys(IdentityProviderKey identityProviderKey)
	{
		AddObject("IdentityProviderKeys", identityProviderKey);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToClaimTypes(ClaimType claimType)
	{
		AddObject("ClaimTypes", claimType);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToIdentityProviderClaimTypes(IdentityProviderClaimType identityProviderClaimType)
	{
		AddObject("IdentityProviderClaimTypes", identityProviderClaimType);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToDelegations(Delegation delegation)
	{
		AddObject("Delegations", delegation);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToPrincipalAddresses(PrincipalAddress principalAddress)
	{
		AddObject("PrincipalAddresses", principalAddress);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToPrincipalIdentityProviders(PrincipalIdentityProvider principalIdentityProvider)
	{
		AddObject("PrincipalIdentityProviders", principalIdentityProvider);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToPrincipalKeys(PrincipalKey principalKey)
	{
		AddObject("PrincipalKeys", principalKey);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToPrincipals(Principal principal)
	{
		AddObject("Principals", principal);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToRuleGroups(RuleGroup ruleGroup)
	{
		AddObject("RuleGroups", ruleGroup);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToPrincipalRuleGroups(PrincipalRuleGroup principalRuleGroup)
	{
		AddObject("PrincipalRuleGroups", principalRuleGroup);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToIssuers(Issuer issuer)
	{
		AddObject("Issuers", issuer);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToRules(Rule rule)
	{
		AddObject("Rules", rule);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToAuthorizations(Authorization authorization)
	{
		AddObject("Authorizations", authorization);
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public void AddToConditionalRules(ConditionalRule conditionalRule)
	{
		AddObject("ConditionalRules", conditionalRule);
	}
}
