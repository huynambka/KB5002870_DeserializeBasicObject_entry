using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

public class DomainPolicyPreFilterProducer : AbstractPolicyPreFilterProducer<DomainPolicyPreFilterOperator>
{
	public static bool ForceEnable { get; set; }

	public DomainPolicyPreFilterProducer()
		: base(DomainPolicyPreFilterOperator.LogContext)
	{
	}

	public override void ProcessRecord(IRecord r)
	{
		if (!ForceEnable && !SearchAdminUtils.IsSpo())
		{
			NoUpdate(r);
			return;
		}
		if (GetSearchAllTenant(r, ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose)))
		{
			NoUpdate(r);
			return;
		}
		IClaimsIdentity claimSet = GetClaimSet(r);
		Guid tenantId = GetTenantId(r);
		bool externalUser = AbstractPolicyPreFilterProducer<DomainPolicyPreFilterOperator>.GetExternalUser(claimSet, tenantId);
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(19797664u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, base.Log.Format("{0}: Found external user flag - [{1}].", new object[2]
			{
				AbstractPolicyPreFilterProducer<DomainPolicyPreFilterOperator>.ComponentName,
				externalUser
			}));
		}
		if (externalUser)
		{
			string userDomain = GetUserDomain(claimSet);
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(19797665u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, base.Log.Format("{0}: Found user domain - [{1}].", new object[2]
				{
					AbstractPolicyPreFilterProducer<DomainPolicyPreFilterOperator>.ComponentName,
					userDomain
				}));
			}
			TreeNode queryTree = GetQueryTree(r);
			TreeNode newQueryTree = AttachPolicyFilter(queryTree, BuildDomainFilter(GetAllMatchingPatterns(userDomain)));
			UpdateQueryTree(r, newQueryTree);
		}
		else
		{
			NoUpdate(r);
		}
	}

	private TreeNode BuildDomainFilter(IList<string> domains)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		AndNotNode val = new AndNotNode();
		ScopeNode val2 = BuildScopeNode();
		((UnaryNode)val2).Node = (TreeNode)(object)BuildOrNode(domains, isDeny: false);
		ScopeNode val3 = BuildScopeNode();
		((UnaryNode)val3).Node = (TreeNode)(object)BuildOrNode(domains, isDeny: true);
		((OrderedGroupNode)val).PrimaryNode = (TreeNode)(object)val2;
		((OrderedGroupNode)val).AddSecondaryNode((TreeNode)(object)val3);
		FilterNode val4 = new FilterNode();
		((UnaryNode)val4).Node = (TreeNode)(object)val;
		return (TreeNode)(object)val4;
	}

	private OrNode BuildOrNode(IEnumerable<string> domains, bool isDeny)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		OrNode val = new OrNode();
		if (!isDeny)
		{
			NotNode val2 = new NotNode();
			((UnaryNode)val2).Node = (TreeNode)(object)AbstractPolicyPreFilterProducer<DomainPolicyPreFilterOperator>.BuildTokenNode("domainpolicyvalid");
			((GroupNode)val).AddNode((TreeNode)(object)val2);
		}
		foreach (string domain in domains)
		{
			string text = EncodeClaim(domain, isDeny);
			TokenNode val3 = AbstractPolicyPreFilterProducer<DomainPolicyPreFilterOperator>.BuildTokenNode(text);
			((GroupNode)val).AddNode((TreeNode)(object)val3);
		}
		return val;
	}

	public string GetUserDomain(IClaimsIdentity claimsIdentity)
	{
		if (claimsIdentity == null)
		{
			return null;
		}
		ClaimCollection claims = claimsIdentity.Claims;
		Claim val = ((IEnumerable<Claim>)claims).FirstOrDefault((Claim x) => x.ClaimType.Equals("http://schemas.microsoft.com/sharepoint/online/2016/06/claims/UserEmailDomain", StringComparison.OrdinalIgnoreCase));
		if (val == null)
		{
			ULS.SendTraceTag(19797698u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, base.Log.Format("{0} : Unable to locate the email domain claim of the user.", new object[1] { AbstractPolicyPreFilterProducer<DomainPolicyPreFilterOperator>.ComponentName }));
			return null;
		}
		return val.Value;
	}

	public static IList<string> GetAllMatchingPatterns(string domain)
	{
		if (string.IsNullOrEmpty(domain))
		{
			return new string[1] { ".all." };
		}
		int num = domain.Count((char t) => t == '.');
		int num2 = 2 + num * 2;
		string[] array = new string[num2];
		array[0] = ".all.";
		array[1] = domain;
		int num3 = -1;
		for (int num4 = 1; num4 <= num; num4++)
		{
			num3 = domain.IndexOf('.', num3 + 1);
			array[num4 * 2] = domain.Substring(0, num3) + ".*";
			array[num4 * 2 + 1] = "*." + domain.Substring(num3 + 1);
		}
		return array;
	}
}
