using System;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

public class DenyGuestPolicyPreFilterProducer : AbstractPolicyPreFilterProducer<DenyGuestPolicyPreFilterOperator>
{
	internal static readonly Guid DenyGuestPolicyAllowEmptyKillSwitch = new Guid("766007CC-33F9-4AC4-945D-D60C9B650D18");

	public static bool ForceEnable { get; set; }

	public DenyGuestPolicyPreFilterProducer()
		: base(DenyGuestPolicyPreFilterOperator.LogContext)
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
		bool externalUser = AbstractPolicyPreFilterProducer<DenyGuestPolicyPreFilterOperator>.GetExternalUser(claimSet, tenantId);
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(21501313u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, base.Log.Format("{0}: Found external user flag - [{1}].", new object[2]
			{
				AbstractPolicyPreFilterProducer<DenyGuestPolicyPreFilterOperator>.ComponentName,
				externalUser
			}));
		}
		if (externalUser)
		{
			TreeNode queryTree = GetQueryTree(r);
			TreeNode newQueryTree = AttachPolicyFilter(queryTree, BuildDenyGuestFilter());
			UpdateQueryTree(r, newQueryTree);
		}
		else
		{
			NoUpdate(r);
		}
	}

	private TreeNode BuildDenyGuestFilter()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		ScopeNode val = BuildScopeNode();
		((UnaryNode)val).Node = (TreeNode)(object)AbstractPolicyPreFilterProducer<DenyGuestPolicyPreFilterOperator>.BuildTokenNode(EncodeClaim("guest", isDeny: true));
		FilterNode val2 = new FilterNode();
		NotNode val3 = new NotNode();
		((UnaryNode)val3).Node = (TreeNode)(object)val;
		((UnaryNode)val2).Node = (TreeNode)(object)val3;
		return (TreeNode)(object)val2;
	}
}
