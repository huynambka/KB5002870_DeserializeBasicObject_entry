using System;
using System.CodeDom.Compiler;
using System.Data.Services.Client;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x0200038A RID: 906
	internal class SPAzureAccessControlManagementServiceClient : global::System.Data.Services.Client.DataServiceContext
	{
		// Token: 0x06002AAF RID: 10927 RVA: 0x001ED894 File Offset: 0x001EBA94
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public SPAzureAccessControlManagementServiceClient(Uri serviceRoot)
			: base(serviceRoot)
		{
			base.ResolveName = new Func<Type, string>(this.ResolveNameFromType);
			base.ResolveType = new Func<string, Type>(this.ResolveTypeFromName);
		}

		// Token: 0x06002AB0 RID: 10928 RVA: 0x001ED8C1 File Offset: 0x001EBAC1
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected Type ResolveTypeFromName(string typeName)
		{
			if (typeName.StartsWith("Microsoft.Cloud.AccessControlR4.Management", StringComparison.Ordinal))
			{
				return base.GetType().Assembly.GetType("Microsoft.SharePoint.Administration.AzureAccessControl" + typeName.Substring(42), false);
			}
			return null;
		}

		// Token: 0x06002AB1 RID: 10929 RVA: 0x001ED8F6 File Offset: 0x001EBAF6
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		protected string ResolveNameFromType(Type clientType)
		{
			if (clientType.Namespace.Equals("Microsoft.SharePoint.Administration.AzureAccessControl", StringComparison.Ordinal))
			{
				return "Microsoft.Cloud.AccessControlR4.Management." + clientType.Name;
			}
			return null;
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06002AB2 RID: 10930 RVA: 0x001ED91D File Offset: 0x001EBB1D
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<ServiceKey> ServiceKeys
		{
			get
			{
				if (this._ServiceKeys == null)
				{
					this._ServiceKeys = base.CreateQuery<ServiceKey>("ServiceKeys");
				}
				return this._ServiceKeys;
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06002AB3 RID: 10931 RVA: 0x001ED93E File Offset: 0x001EBB3E
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<IdentityProvider> IdentityProviders
		{
			get
			{
				if (this._IdentityProviders == null)
				{
					this._IdentityProviders = base.CreateQuery<IdentityProvider>("IdentityProviders");
				}
				return this._IdentityProviders;
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06002AB4 RID: 10932 RVA: 0x001ED95F File Offset: 0x001EBB5F
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<IdentityProviderAddress> IdentityProviderAddresses
		{
			get
			{
				if (this._IdentityProviderAddresses == null)
				{
					this._IdentityProviderAddresses = base.CreateQuery<IdentityProviderAddress>("IdentityProviderAddresses");
				}
				return this._IdentityProviderAddresses;
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06002AB5 RID: 10933 RVA: 0x001ED980 File Offset: 0x001EBB80
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<IdentityProviderKey> IdentityProviderKeys
		{
			get
			{
				if (this._IdentityProviderKeys == null)
				{
					this._IdentityProviderKeys = base.CreateQuery<IdentityProviderKey>("IdentityProviderKeys");
				}
				return this._IdentityProviderKeys;
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06002AB6 RID: 10934 RVA: 0x001ED9A1 File Offset: 0x001EBBA1
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<ClaimType> ClaimTypes
		{
			get
			{
				if (this._ClaimTypes == null)
				{
					this._ClaimTypes = base.CreateQuery<ClaimType>("ClaimTypes");
				}
				return this._ClaimTypes;
			}
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06002AB7 RID: 10935 RVA: 0x001ED9C2 File Offset: 0x001EBBC2
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<IdentityProviderClaimType> IdentityProviderClaimTypes
		{
			get
			{
				if (this._IdentityProviderClaimTypes == null)
				{
					this._IdentityProviderClaimTypes = base.CreateQuery<IdentityProviderClaimType>("IdentityProviderClaimTypes");
				}
				return this._IdentityProviderClaimTypes;
			}
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06002AB8 RID: 10936 RVA: 0x001ED9E3 File Offset: 0x001EBBE3
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<Delegation> Delegations
		{
			get
			{
				if (this._Delegations == null)
				{
					this._Delegations = base.CreateQuery<Delegation>("Delegations");
				}
				return this._Delegations;
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06002AB9 RID: 10937 RVA: 0x001EDA04 File Offset: 0x001EBC04
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<PrincipalAddress> PrincipalAddresses
		{
			get
			{
				if (this._PrincipalAddresses == null)
				{
					this._PrincipalAddresses = base.CreateQuery<PrincipalAddress>("PrincipalAddresses");
				}
				return this._PrincipalAddresses;
			}
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06002ABA RID: 10938 RVA: 0x001EDA25 File Offset: 0x001EBC25
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<PrincipalIdentityProvider> PrincipalIdentityProviders
		{
			get
			{
				if (this._PrincipalIdentityProviders == null)
				{
					this._PrincipalIdentityProviders = base.CreateQuery<PrincipalIdentityProvider>("PrincipalIdentityProviders");
				}
				return this._PrincipalIdentityProviders;
			}
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06002ABB RID: 10939 RVA: 0x001EDA46 File Offset: 0x001EBC46
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<PrincipalKey> PrincipalKeys
		{
			get
			{
				if (this._PrincipalKeys == null)
				{
					this._PrincipalKeys = base.CreateQuery<PrincipalKey>("PrincipalKeys");
				}
				return this._PrincipalKeys;
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06002ABC RID: 10940 RVA: 0x001EDA67 File Offset: 0x001EBC67
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<Principal> Principals
		{
			get
			{
				if (this._Principals == null)
				{
					this._Principals = base.CreateQuery<Principal>("Principals");
				}
				return this._Principals;
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06002ABD RID: 10941 RVA: 0x001EDA88 File Offset: 0x001EBC88
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<RuleGroup> RuleGroups
		{
			get
			{
				if (this._RuleGroups == null)
				{
					this._RuleGroups = base.CreateQuery<RuleGroup>("RuleGroups");
				}
				return this._RuleGroups;
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06002ABE RID: 10942 RVA: 0x001EDAA9 File Offset: 0x001EBCA9
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<PrincipalRuleGroup> PrincipalRuleGroups
		{
			get
			{
				if (this._PrincipalRuleGroups == null)
				{
					this._PrincipalRuleGroups = base.CreateQuery<PrincipalRuleGroup>("PrincipalRuleGroups");
				}
				return this._PrincipalRuleGroups;
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06002ABF RID: 10943 RVA: 0x001EDACA File Offset: 0x001EBCCA
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<Issuer> Issuers
		{
			get
			{
				if (this._Issuers == null)
				{
					this._Issuers = base.CreateQuery<Issuer>("Issuers");
				}
				return this._Issuers;
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06002AC0 RID: 10944 RVA: 0x001EDAEB File Offset: 0x001EBCEB
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<Rule> Rules
		{
			get
			{
				if (this._Rules == null)
				{
					this._Rules = base.CreateQuery<Rule>("Rules");
				}
				return this._Rules;
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06002AC1 RID: 10945 RVA: 0x001EDB0C File Offset: 0x001EBD0C
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<Authorization> Authorizations
		{
			get
			{
				if (this._Authorizations == null)
				{
					this._Authorizations = base.CreateQuery<Authorization>("Authorizations");
				}
				return this._Authorizations;
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06002AC2 RID: 10946 RVA: 0x001EDB2D File Offset: 0x001EBD2D
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public global::System.Data.Services.Client.DataServiceQuery<ConditionalRule> ConditionalRules
		{
			get
			{
				if (this._ConditionalRules == null)
				{
					this._ConditionalRules = base.CreateQuery<ConditionalRule>("ConditionalRules");
				}
				return this._ConditionalRules;
			}
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x001EDB4E File Offset: 0x001EBD4E
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToServiceKeys(ServiceKey serviceKey)
		{
			base.AddObject("ServiceKeys", serviceKey);
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x001EDB5C File Offset: 0x001EBD5C
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToIdentityProviders(IdentityProvider identityProvider)
		{
			base.AddObject("IdentityProviders", identityProvider);
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x001EDB6A File Offset: 0x001EBD6A
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToIdentityProviderAddresses(IdentityProviderAddress identityProviderAddress)
		{
			base.AddObject("IdentityProviderAddresses", identityProviderAddress);
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x001EDB78 File Offset: 0x001EBD78
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToIdentityProviderKeys(IdentityProviderKey identityProviderKey)
		{
			base.AddObject("IdentityProviderKeys", identityProviderKey);
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x001EDB86 File Offset: 0x001EBD86
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToClaimTypes(ClaimType claimType)
		{
			base.AddObject("ClaimTypes", claimType);
		}

		// Token: 0x06002AC8 RID: 10952 RVA: 0x001EDB94 File Offset: 0x001EBD94
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToIdentityProviderClaimTypes(IdentityProviderClaimType identityProviderClaimType)
		{
			base.AddObject("IdentityProviderClaimTypes", identityProviderClaimType);
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x001EDBA2 File Offset: 0x001EBDA2
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToDelegations(Delegation delegation)
		{
			base.AddObject("Delegations", delegation);
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x001EDBB0 File Offset: 0x001EBDB0
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToPrincipalAddresses(PrincipalAddress principalAddress)
		{
			base.AddObject("PrincipalAddresses", principalAddress);
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x001EDBBE File Offset: 0x001EBDBE
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToPrincipalIdentityProviders(PrincipalIdentityProvider principalIdentityProvider)
		{
			base.AddObject("PrincipalIdentityProviders", principalIdentityProvider);
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x001EDBCC File Offset: 0x001EBDCC
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToPrincipalKeys(PrincipalKey principalKey)
		{
			base.AddObject("PrincipalKeys", principalKey);
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x001EDBDA File Offset: 0x001EBDDA
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToPrincipals(Principal principal)
		{
			base.AddObject("Principals", principal);
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x001EDBE8 File Offset: 0x001EBDE8
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToRuleGroups(RuleGroup ruleGroup)
		{
			base.AddObject("RuleGroups", ruleGroup);
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x001EDBF6 File Offset: 0x001EBDF6
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToPrincipalRuleGroups(PrincipalRuleGroup principalRuleGroup)
		{
			base.AddObject("PrincipalRuleGroups", principalRuleGroup);
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x001EDC04 File Offset: 0x001EBE04
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToIssuers(Issuer issuer)
		{
			base.AddObject("Issuers", issuer);
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x001EDC12 File Offset: 0x001EBE12
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToRules(Rule rule)
		{
			base.AddObject("Rules", rule);
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x001EDC20 File Offset: 0x001EBE20
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToAuthorizations(Authorization authorization)
		{
			base.AddObject("Authorizations", authorization);
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x001EDC2E File Offset: 0x001EBE2E
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		public void AddToConditionalRules(ConditionalRule conditionalRule)
		{
			base.AddObject("ConditionalRules", conditionalRule);
		}

		// Token: 0x04001FB6 RID: 8118
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<ServiceKey> _ServiceKeys;

		// Token: 0x04001FB7 RID: 8119
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<IdentityProvider> _IdentityProviders;

		// Token: 0x04001FB8 RID: 8120
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<IdentityProviderAddress> _IdentityProviderAddresses;

		// Token: 0x04001FB9 RID: 8121
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<IdentityProviderKey> _IdentityProviderKeys;

		// Token: 0x04001FBA RID: 8122
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<ClaimType> _ClaimTypes;

		// Token: 0x04001FBB RID: 8123
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<IdentityProviderClaimType> _IdentityProviderClaimTypes;

		// Token: 0x04001FBC RID: 8124
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<Delegation> _Delegations;

		// Token: 0x04001FBD RID: 8125
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<PrincipalAddress> _PrincipalAddresses;

		// Token: 0x04001FBE RID: 8126
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<PrincipalIdentityProvider> _PrincipalIdentityProviders;

		// Token: 0x04001FBF RID: 8127
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<PrincipalKey> _PrincipalKeys;

		// Token: 0x04001FC0 RID: 8128
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<Principal> _Principals;

		// Token: 0x04001FC1 RID: 8129
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<RuleGroup> _RuleGroups;

		// Token: 0x04001FC2 RID: 8130
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<PrincipalRuleGroup> _PrincipalRuleGroups;

		// Token: 0x04001FC3 RID: 8131
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<Issuer> _Issuers;

		// Token: 0x04001FC4 RID: 8132
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<Rule> _Rules;

		// Token: 0x04001FC5 RID: 8133
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<Authorization> _Authorizations;

		// Token: 0x04001FC6 RID: 8134
		[GeneratedCode("System.Data.Services.Design", "1.0.0")]
		private global::System.Data.Services.Client.DataServiceQuery<ConditionalRule> _ConditionalRules;
	}
}
