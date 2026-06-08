using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public sealed class SPHasPendingInvitationPredicate : ExistsPredicate
{
	private const string AccessListName = "Access Requests";

	private static readonly Version minVersion = new Version("1.00.0006.000");

	public override Version MinimumVersion => minVersion;

	public override string Name => "SPHasPendingInvitation";

	public SPHasPendingInvitationPredicate(Property property, List<string> entries)
		: base(property, entries)
	{
	}

	public SPHasPendingInvitationPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: base(conditionData, creationContext, loader)
	{
	}

	public new static SPHasPendingInvitationPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new SPHasPendingInvitationPredicate(conditionData, creationContext, loader);
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		if (!SPComplianceUtility.IsDLPProtectionExternalSharingFromLateBindingFlightEnabled())
		{
			return false;
		}
		if (context == null)
		{
			throw new ArgumentNullException("SPHasPendingInvitationPredicate::OnEvaluate - Invalid PolicyEvaluationContext.");
		}
		SPComplianceUtility.GetSpWeb(context, out var spItem);
		return HasPendingInvitationOrAnonymousLinks(spItem, SPComplianceUtility.GetTenantId(context.TenantId));
	}

	public static bool HasPendingInvitationOrAnonymousLinks(SPListItem listItem, Guid? siteSubscriptionId)
	{
		//IL_010d: Expected O, but got Unknown
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("HasPendingInvitationOrAnonymousLinks", TaggingUtilities.ReserveTag(18720016u), TaggingUtilities.ReserveTag(18720017u), TaggingUtilities.ReserveTag(18720018u), string.Empty, siteSubscriptionId ?? Guid.Empty, null, null, (SPLogType)1))
		{
			try
			{
				if (listItem == null)
				{
					throw new PolicyEvaluationPermanentException(string.Format(CultureInfo.InvariantCulture, "Unable to evaluate on null SPListItem."));
				}
				SPWeb web = listItem.Web;
				SPDlpAccessScope accessScopeForItem = SPPolicyStoreProxy.GetAccessScopeForItem((SPSecurableObject)(object)listItem, web);
				if (accessScopeForItem.HasFlag(SPDlpAccessScope.IncludeExternalUsers))
				{
					ULS.SendTraceTag(19412674u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "External users have access to {0} through link or email.", SPDlpUtilities.LogListItem(listItem));
					sPReliabilityMonitor.Success();
					return true;
				}
				if (SPDlpUtilities.HasPendingInvitations(listItem))
				{
					ULS.SendTraceTag(19264903u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "There is pending invitation on {0} ", SPDlpUtilities.LogListItem(listItem));
					sPReliabilityMonitor.Success();
					return true;
				}
				sPReliabilityMonitor.Success();
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18720019u), (Exception)(object)ex2);
				throw;
			}
			catch (PolicyEvaluationPermanentException ex3)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18720020u), ex3);
				throw;
			}
		}
		return false;
	}

	internal static SPWeb OpenInvitationListWeb(SPWeb itemWeb)
	{
		if (itemWeb == null)
		{
			throw new PolicyEvaluationPermanentException("The given item web is null.");
		}
		SPSite site = itemWeb.Site;
		if (site == null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Compliance item belongs to the web that does not have the site. ItemWebId:{0}.", new object[1] { itemWeb.ID });
			ULS.SendTraceTag(18720021u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, text);
			throw new PolicyEvaluationPermanentException(text);
		}
		if (site.CompatibilityLevel < 15)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "Invitation list feature is not supported on this site[Id={0}] with level=[{1}]. ", new object[2] { site.ID, site.CompatibilityLevel });
			ULS.SendTraceTag(18720022u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, text2);
			throw new PolicyEvaluationPermanentException(text2);
		}
		SPWeb val = site.OpenWeb();
		if (!val.IsRootWeb)
		{
			if (!((SPSecurableObject)itemWeb).HasUniqueRoleAssignments || !itemWeb.FirstUniqueAncestorWeb.Exists)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "Compliance item belongs to the web that does not have the InviationLists. ItemWebId:{0}.", new object[1] { itemWeb.ID });
				ULS.SendTraceTag(18720024u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, text3);
				throw new PolicyEvaluationPermanentException(text3);
			}
			site = itemWeb.FirstUniqueAncestorWeb.Site;
			val.Dispose();
			val = site.OpenWeb();
			ULS.SendTraceTag(18720023u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, $"Openned the FirstUniqueAncestorWeb for ItemWeb [WebId={itemWeb.ID}]. SPHasPendingInvitationPredicate.GetInvitationListWeb.");
		}
		return val;
	}
}
