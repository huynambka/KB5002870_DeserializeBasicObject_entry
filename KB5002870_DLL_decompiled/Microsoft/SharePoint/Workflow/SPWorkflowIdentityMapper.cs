using System;
using System.Web;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Workflow;

internal static class SPWorkflowIdentityMapper
{
	private static readonly Guid s_WorkflowMappingKillSwitchId = new Guid("0B6EC70D-7FFC-4896-B8B9-9CB9C40DF2B0");

	public static SPPrincipalInfo TryFallbackGroupResolutionForWorkflow2010(SPWeb web, string sidValue)
	{
		if (!IsKillSwitchActivated() && SPSecurityGroupIdentifierUtility.IsGroupSidClaim(sidValue))
		{
			ULS.SendTraceTag(20288922u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Monitorable, "Workflow 2010 falling back to alternate group ID lookup. Web ID: '{0}'.", web.ID.ToString());
			return ResolveGroupForWorkflow(web, sidValue, inputIsEmailOnly: false);
		}
		return null;
	}

	internal static bool IsGroupResolveRequestFromWorkflow2013(SPPrincipalType requestedTypes, string resolveInput)
	{
		if (IsKillSwitchActivated())
		{
			return false;
		}
		bool result = false;
		try
		{
			if (!requestedTypes.HasFlag(SPPrincipalType.SecurityGroup) && !requestedTypes.HasFlag(SPPrincipalType.DistributionList))
			{
				ULS.SendTraceTag(20267291u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Not a request to resolve a group. Types: '{0}'.", requestedTypes.ToString());
			}
			else if (HttpContext.Current == null)
			{
				ULS.SendTraceTag(20267292u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "IsRequestToResolveGroupFromWorkflow2013 check not possible because HttpContext.Current is null.");
			}
			else if (!SPApplicationRequestHelper.IsWorkflowRequest(HttpContext.Current))
			{
				ULS.SendTraceTag(20267293u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Not a workflow 2013 request.");
			}
			else if (!SPSecurityGroupIdentifierUtility.IsGroupSidClaim(resolveInput))
			{
				ULS.SendTraceTag(20267294u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow 2013 request, but the input is not a SID. Input: '{0}'.", resolveInput ?? "Null");
			}
			else
			{
				ULS.SendTraceTag(20267295u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "This is a Workflow 2013 request to ResolvePrincipal for a group.");
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(20267296u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "IsRequestToResolveGroupFromWorkflow2013 failed. Returning false. Exception: '{0}'.", ex);
		}
		return result;
	}

	internal static bool IsKillSwitchActivated()
	{
		bool flag = false;
		try
		{
			flag = SPKillSwitch.IsActivated(s_WorkflowMappingKillSwitchId, "3/20/2017", "WorkflowMappingKillSwitch");
			if (flag)
			{
				ULS.SendTraceTag(20267297u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "WorkflowMappingKillSwitch is activated.");
			}
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(20267298u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "IsKillSwitchActivated failed. Returning false. Exception: '{0}'.", ex);
		}
		return flag;
	}

	internal static SPPrincipalInfo ResolveGroupForWorkflow(SPWeb web, string resolveInput, bool inputIsEmailOnly)
	{
		if (IsKillSwitchActivated())
		{
			return null;
		}
		SPPrincipalInfo sPPrincipalInfo = null;
		try
		{
			ULS.SendTraceTag(20267299u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "A workflow request to resolve a security group failed. Attempting SID to OID mapping.");
			if (web == null)
			{
				ULS.SendTraceTag(20267328u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "The supplied 'web' is null.");
			}
			else if (string.IsNullOrEmpty(resolveInput))
			{
				ULS.SendTraceTag(20267329u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "The supplied 'resolveInput' is null or empty. Input: '{0}'.", resolveInput ?? "Null");
			}
			else
			{
				new Uri(web.Url);
				PickerEntity pickerEntity = null;
				if (pickerEntity == null)
				{
					ULS.SendTraceTag(20267330u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "ResolveGroupForWorkflow did not resolve a group for workflow. Returning null.");
				}
				else
				{
					sPPrincipalInfo = SPUtility.GetPrincipalInfoFromPickerEntity(null, inputIsEmailOnly, pickerEntity);
					if (sPPrincipalInfo == null)
					{
						ULS.SendTraceTag(20267331u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "GetPrincipalInfoFromPickerEntity returns null.");
					}
					else
					{
						ULS.SendTraceTag(20267332u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "ResolveGroupForWorkflow successfully resolved a user for workflow.");
					}
				}
			}
		}
		catch (Exception ex)
		{
			sPPrincipalInfo = null;
			ULS.SendTraceTag(20267333u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "ResolveGroupForWorkflow failed. Returning false. Exception: '{0}'.", ex);
		}
		return sPPrincipalInfo;
	}
}
