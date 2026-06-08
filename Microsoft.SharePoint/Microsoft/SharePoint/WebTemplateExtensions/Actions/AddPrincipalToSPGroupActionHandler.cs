using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Groups;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038E2 RID: 14562
	internal class AddPrincipalToSPGroupActionHandler : BaseActionHandler
	{
		// Token: 0x06021BA9 RID: 138153 RVA: 0x00BBFCBD File Offset: 0x00BBDEBD
		public AddPrincipalToSPGroupActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x1700A969 RID: 43369
		// (get) Token: 0x06021BAA RID: 138154 RVA: 0x00BBFCC6 File Offset: 0x00BBDEC6
		public override string Verb
		{
			get
			{
				return "addPrincipalToSPGroup";
			}
		}

		// Token: 0x1700A96A RID: 43370
		// (get) Token: 0x06021BAB RID: 138155 RVA: 0x00BBFCCD File Offset: 0x00BBDECD
		public override bool IsWebReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06021BAC RID: 138156 RVA: 0x00BBFCD0 File Offset: 0x00BBDED0
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string text;
			base.GetOptionalParameter<string>("principal", action, out text, false);
			string text2;
			base.GetOptionalParameter<string>("group", action, out text2, false);
			return new string[] { this.LocalizedString("WebTemplateExtensionsFeature_Desc_AddPrincipalToSPGroup", new object[]
			{
				text ?? string.Empty,
				text2 ?? string.Empty
			}) };
		}

		// Token: 0x06021BAD RID: 138157 RVA: 0x00BBFD38 File Offset: 0x00BBDF38
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			return new StageExecutionOutcome[] { this.onExecuteInternal(web, action, binaryDataDict) };
		}

		// Token: 0x06021BAE RID: 138158 RVA: 0x00BBFD5C File Offset: 0x00BBDF5C
		private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AddPrincipalToRoleActionHandler.onExecute", TaggingUtilities.ReserveTag(37003984U), TaggingUtilities.ReserveTag(37003985U), TaggingUtilities.ReserveTag(37003986U), SPLogType.Engagement, null))
			{
				try
				{
					string stringParameter = base.GetStringParameter("principal", action, false, false);
					string stringParameter2 = base.GetStringParameter("group", action, false, false);
					if (!AddPrincipalToSPGroupActionHandler.IsSPGroupNameValid(stringParameter2))
					{
						throw new ActionArgumentException(BaseActionHandler.CreateParameterInvalidOutcome(base.UICulture, "group"));
					}
					SPGroup webUserGroupByName = AddPrincipalToSPGroupActionHandler.GetWebUserGroupByName(stringParameter2, web);
					if (webUserGroupByName == null)
					{
						throw new ActionArgumentException(BaseActionHandler.CreateResourceMissingOutcome(base.UICulture, "group"));
					}
					SPPrincipalInfo spprincipalInfo = StorageProvider.ResolvePrincipal(web, stringParameter);
					if (spprincipalInfo == null)
					{
						throw new ActionArgumentException(BaseActionHandler.CreateResourceMissingOutcome(base.UICulture, "principal"));
					}
					if (SPUnifiedGroup.IsUnifiedGroup(spprincipalInfo.LoginName))
					{
						SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(spprincipalInfo.LoginName);
						Guid guid;
						if (!Guid.TryParse(spclaim.Value, out guid) || guid == Guid.Empty)
						{
							throw new ActionArgumentException(BaseActionHandler.CreateResourceMissingOutcome(base.UICulture, "principal"));
						}
						SPClaim claim = SPUnifiedGroup.GetClaim(guid, UserToGroupLinkType.Member);
						string text = SPClaimEncodingManager.EncodeClaim(claim);
						if (this.DoesUserExistInSPGroup(text, webUserGroupByName))
						{
							spreliabilityMonitor.Success(null);
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
						}
						else
						{
							webUserGroupByName.Users.Add(text, null, spprincipalInfo.DisplayName, string.Empty);
							webUserGroupByName.Update();
							spreliabilityMonitor.Success(null);
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
						}
					}
					else if (this.DoesUserExistInSPGroup(spprincipalInfo.LoginName, webUserGroupByName))
					{
						spreliabilityMonitor.Success(null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
					}
					else
					{
						webUserGroupByName.AddUser(spprincipalInfo.LoginName, spprincipalInfo.Email, spprincipalInfo.DisplayName, string.Empty);
						webUserGroupByName.Update();
						spreliabilityMonitor.Success(null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
					}
				}
				catch (ActionArgumentException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37003987U), ex, null);
					stageExecutionOutcome = ex.Outcome;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(37003988U), ex2, null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021BAF RID: 138159 RVA: 0x00BBFFC4 File Offset: 0x00BBE1C4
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

		// Token: 0x06021BB0 RID: 138160 RVA: 0x00BC0000 File Offset: 0x00BBE200
		private static bool IsSPGroupNameValid(string groupName)
		{
			if (string.IsNullOrEmpty(groupName))
			{
				return false;
			}
			groupName = groupName.ToUpperInvariant();
			return groupName == "MEMBERS" || groupName == "OWNERS" || groupName == "VISITORS";
		}

		// Token: 0x06021BB1 RID: 138161 RVA: 0x00BC003C File Offset: 0x00BBE23C
		private static SPGroup GetWebUserGroupByName(string groupName, SPWeb web)
		{
			string text;
			if ((text = groupName.ToUpperInvariant()) != null)
			{
				if (text == "MEMBERS")
				{
					return web.AssociatedMemberGroup;
				}
				if (text == "OWNERS")
				{
					return web.AssociatedOwnerGroup;
				}
				if (text == "VISITORS")
				{
					return web.AssociatedVisitorGroup;
				}
			}
			return null;
		}

		// Token: 0x0401B1C4 RID: 111044
		private const string PrincipalKey = "principal";

		// Token: 0x0401B1C5 RID: 111045
		private const string GroupKey = "group";

		// Token: 0x0401B1C6 RID: 111046
		private const string MembersNameUppercase = "MEMBERS";

		// Token: 0x0401B1C7 RID: 111047
		private const string OwnersNameUppercase = "OWNERS";

		// Token: 0x0401B1C8 RID: 111048
		private const string VisitorsNameUppercase = "VISITORS";
	}
}
