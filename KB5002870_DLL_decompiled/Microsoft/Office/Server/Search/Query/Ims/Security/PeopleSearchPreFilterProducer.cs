using System;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

public class PeopleSearchPreFilterProducer : AbstractPolicyPreFilterProducer<PeopleSearchPreFilterOperator>
{
	private Guid TWSDenyPeopleSearchToGuestKillSwitch = new Guid("5F3D63C9-61F7-4D44-B339-4F0EF37EA2B1");

	public static bool ForceEnable { get; set; }

	public PeopleSearchPreFilterProducer()
		: base(PeopleSearchPreFilterOperator.LogContext)
	{
	}

	public override void ProcessRecord(IRecord r)
	{
		Guid tenantId = GetTenantId(r);
		if (SPKillSwitch.IsActivated(TWSDenyPeopleSearchToGuestKillSwitch, "2017-12-04", "TWSDenyPeopleSearchToGuestKillSwitch") || (!ForceEnable && !SearchAdminUtils.IsSpo()))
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
		bool externalUser = AbstractPolicyPreFilterProducer<PeopleSearchPreFilterOperator>.GetExternalUser(claimSet, tenantId);
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(25261968u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, base.Log.Format("{0}: Found external user flag - [{1}].", new object[2]
			{
				AbstractPolicyPreFilterProducer<PeopleSearchPreFilterOperator>.ComponentName,
				externalUser
			}));
		}
		if (externalUser)
		{
			TreeNode queryTree = GetQueryTree(r);
			TreeNode newQueryTree = AttachPolicyFilter(queryTree, BuildDenyPeopleFilter());
			UpdateQueryTree(r, newQueryTree);
		}
		else
		{
			NoUpdate(r);
		}
	}

	private TreeNode BuildDenyPeopleFilter()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ScopeNode val = BuildScopeNode();
		((UnaryNode)val).Node = (TreeNode)(object)AbstractPolicyPreFilterProducer<PeopleSearchPreFilterOperator>.BuildTokenNode("urn:content-class:spspeople");
		FilterNode val2 = new FilterNode();
		NotNode val3 = new NotNode();
		((UnaryNode)val3).Node = (TreeNode)(object)val;
		((UnaryNode)val2).Node = (TreeNode)(object)val3;
		return (TreeNode)(object)val2;
	}
}
