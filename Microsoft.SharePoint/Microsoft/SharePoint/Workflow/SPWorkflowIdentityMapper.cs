using System;
using System.Web;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024FD RID: 9469
	internal static class SPWorkflowIdentityMapper
	{
		// Token: 0x06017307 RID: 94983 RVA: 0x008D8830 File Offset: 0x008D6A30
		public static SPPrincipalInfo TryFallbackGroupResolutionForWorkflow2010(SPWeb web, string sidValue)
		{
			if (!SPWorkflowIdentityMapper.IsKillSwitchActivated() && SPSecurityGroupIdentifierUtility.IsGroupSidClaim(sidValue))
			{
				ULS.SendTraceTag(20288922U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Monitorable, "Workflow 2010 falling back to alternate group ID lookup. Web ID: '{0}'.", new object[] { web.ID.ToString() });
				return SPWorkflowIdentityMapper.ResolveGroupForWorkflow(web, sidValue, false);
			}
			return null;
		}

		// Token: 0x06017308 RID: 94984 RVA: 0x008D888C File Offset: 0x008D6A8C
		internal static bool IsGroupResolveRequestFromWorkflow2013(SPPrincipalType requestedTypes, string resolveInput)
		{
			if (SPWorkflowIdentityMapper.IsKillSwitchActivated())
			{
				return false;
			}
			bool flag = false;
			try
			{
				if (!requestedTypes.HasFlag(SPPrincipalType.SecurityGroup) && !requestedTypes.HasFlag(SPPrincipalType.DistributionList))
				{
					ULS.SendTraceTag(20267291U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Not a request to resolve a group. Types: '{0}'.", new object[] { requestedTypes.ToString() });
				}
				else if (HttpContext.Current == null)
				{
					ULS.SendTraceTag(20267292U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "IsRequestToResolveGroupFromWorkflow2013 check not possible because HttpContext.Current is null.");
				}
				else if (!SPApplicationRequestHelper.IsWorkflowRequest(HttpContext.Current))
				{
					ULS.SendTraceTag(20267293U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Not a workflow 2013 request.");
				}
				else if (!SPSecurityGroupIdentifierUtility.IsGroupSidClaim(resolveInput))
				{
					ULS.SendTraceTag(20267294U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow 2013 request, but the input is not a SID. Input: '{0}'.", new object[] { resolveInput ?? "Null" });
				}
				else
				{
					ULS.SendTraceTag(20267295U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "This is a Workflow 2013 request to ResolvePrincipal for a group.");
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(20267296U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "IsRequestToResolveGroupFromWorkflow2013 failed. Returning false. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x06017309 RID: 94985 RVA: 0x008D89C8 File Offset: 0x008D6BC8
		internal static bool IsKillSwitchActivated()
		{
			bool flag = false;
			try
			{
				flag = SPKillSwitch.IsActivated(SPWorkflowIdentityMapper.s_WorkflowMappingKillSwitchId, "3/20/2017", "WorkflowMappingKillSwitch");
				if (flag)
				{
					ULS.SendTraceTag(20267297U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "WorkflowMappingKillSwitch is activated.");
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(20267298U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "IsKillSwitchActivated failed. Returning false. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x0601730A RID: 94986 RVA: 0x008D8A40 File Offset: 0x008D6C40
		internal static SPPrincipalInfo ResolveGroupForWorkflow(SPWeb web, string resolveInput, bool inputIsEmailOnly)
		{
			if (SPWorkflowIdentityMapper.IsKillSwitchActivated())
			{
				return null;
			}
			SPPrincipalInfo spprincipalInfo = null;
			try
			{
				ULS.SendTraceTag(20267299U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "A workflow request to resolve a security group failed. Attempting SID to OID mapping.");
				if (web == null)
				{
					ULS.SendTraceTag(20267328U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "The supplied 'web' is null.");
				}
				else if (string.IsNullOrEmpty(resolveInput))
				{
					ULS.SendTraceTag(20267329U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "The supplied 'resolveInput' is null or empty. Input: '{0}'.", new object[] { resolveInput ?? "Null" });
				}
				else
				{
					new Uri(web.Url);
					PickerEntity pickerEntity = null;
					if (pickerEntity == null)
					{
						ULS.SendTraceTag(20267330U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "ResolveGroupForWorkflow did not resolve a group for workflow. Returning null.");
					}
					else
					{
						spprincipalInfo = SPUtility.GetPrincipalInfoFromPickerEntity(null, inputIsEmailOnly, pickerEntity);
						if (spprincipalInfo == null)
						{
							ULS.SendTraceTag(20267331U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "GetPrincipalInfoFromPickerEntity returns null.");
						}
						else
						{
							ULS.SendTraceTag(20267332U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "ResolveGroupForWorkflow successfully resolved a user for workflow.");
						}
					}
				}
			}
			catch (Exception ex)
			{
				spprincipalInfo = null;
				ULS.SendTraceTag(20267333U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "ResolveGroupForWorkflow failed. Returning false. Exception: '{0}'.", new object[] { ex });
			}
			return spprincipalInfo;
		}

		// Token: 0x0400F049 RID: 61513
		private static readonly Guid s_WorkflowMappingKillSwitchId = new Guid("0B6EC70D-7FFC-4896-B8B9-9CB9C40DF2B0");
	}
}
