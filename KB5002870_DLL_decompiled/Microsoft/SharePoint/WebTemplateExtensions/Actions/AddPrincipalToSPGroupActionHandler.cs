using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Groups;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class AddPrincipalToSPGroupActionHandler : BaseActionHandler
{
	private const string PrincipalKey = "principal";

	private const string GroupKey = "group";

	private const string MembersNameUppercase = "MEMBERS";

	private const string OwnersNameUppercase = "OWNERS";

	private const string VisitorsNameUppercase = "VISITORS";

	public override string Verb => "addPrincipalToSPGroup";

	public override bool IsWebReusable => true;

	public AddPrincipalToSPGroupActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		GetOptionalParameter<string>("principal", action, out var result, bThrow: false);
		GetOptionalParameter<string>("group", action, out var result2, bThrow: false);
		return new string[1] { LocalizedString("WebTemplateExtensionsFeature_Desc_AddPrincipalToSPGroup", result ?? string.Empty, result2 ?? string.Empty) };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		return new StageExecutionOutcome[1] { onExecuteInternal(web, action, binaryDataDict) };
	}

	private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddPrincipalToRoleActionHandler.onExecute", TaggingUtilities.ReserveTag(37003984u), TaggingUtilities.ReserveTag(37003985u), TaggingUtilities.ReserveTag(37003986u));
		try
		{
			string stringParameter = GetStringParameter("principal", action);
			string stringParameter2 = GetStringParameter("group", action);
			if (!IsSPGroupNameValid(stringParameter2))
			{
				throw new ActionArgumentException(BaseActionHandler.CreateParameterInvalidOutcome(base.UICulture, "group"));
			}
			SPGroup webUserGroupByName = GetWebUserGroupByName(stringParameter2, web);
			if (webUserGroupByName == null)
			{
				throw new ActionArgumentException(BaseActionHandler.CreateResourceMissingOutcome(base.UICulture, "group"));
			}
			SPPrincipalInfo sPPrincipalInfo = StorageProvider.ResolvePrincipal(web, stringParameter);
			if (sPPrincipalInfo == null)
			{
				throw new ActionArgumentException(BaseActionHandler.CreateResourceMissingOutcome(base.UICulture, "principal"));
			}
			if (SPUnifiedGroup.IsUnifiedGroup(sPPrincipalInfo.LoginName))
			{
				SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(sPPrincipalInfo.LoginName);
				if (!Guid.TryParse(sPClaim.Value, out var result) || result == Guid.Empty)
				{
					throw new ActionArgumentException(BaseActionHandler.CreateResourceMissingOutcome(base.UICulture, "principal"));
				}
				SPClaim claim = SPUnifiedGroup.GetClaim(result, UserToGroupLinkType.Member);
				string loginName = SPClaimEncodingManager.EncodeClaim(claim);
				if (DoesUserExistInSPGroup(loginName, webUserGroupByName))
				{
					sPReliabilityMonitor.Success();
					return CommonOutcomes(PrefabOutcomes.NOOP);
				}
				webUserGroupByName.Users.Add(loginName, null, sPPrincipalInfo.DisplayName, string.Empty);
				webUserGroupByName.Update();
				sPReliabilityMonitor.Success();
				return CommonOutcomes(PrefabOutcomes.SUCCESS);
			}
			if (DoesUserExistInSPGroup(sPPrincipalInfo.LoginName, webUserGroupByName))
			{
				sPReliabilityMonitor.Success();
				return CommonOutcomes(PrefabOutcomes.NOOP);
			}
			webUserGroupByName.AddUser(sPPrincipalInfo.LoginName, sPPrincipalInfo.Email, sPPrincipalInfo.DisplayName, string.Empty);
			webUserGroupByName.Update();
			sPReliabilityMonitor.Success();
			return CommonOutcomes(PrefabOutcomes.SUCCESS);
		}
		catch (ActionArgumentException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37003987u), ex);
			return ex.Outcome;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(37003988u), ex2);
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
	}

	private bool DoesUserExistInSPGroup(string loginName, SPGroup group)
	{
		try
		{
			SPUser byLoginNoThrow = group.Users.GetByLoginNoThrow(loginName);
			if (byLoginNoThrow != null)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool IsSPGroupNameValid(string groupName)
	{
		if (string.IsNullOrEmpty(groupName))
		{
			return false;
		}
		groupName = groupName.ToUpperInvariant();
		if (!(groupName == "MEMBERS") && !(groupName == "OWNERS"))
		{
			return groupName == "VISITORS";
		}
		return true;
	}

	private static SPGroup GetWebUserGroupByName(string groupName, SPWeb web)
	{
		return groupName.ToUpperInvariant() switch
		{
			"MEMBERS" => web.AssociatedMemberGroup, 
			"OWNERS" => web.AssociatedOwnerGroup, 
			"VISITORS" => web.AssociatedVisitorGroup, 
			_ => null, 
		};
	}
}
