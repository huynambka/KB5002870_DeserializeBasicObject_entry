using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038E3 RID: 14563
	internal class AssociateExtensionActionHandler : BaseActionHandler
	{
		// Token: 0x06021BB2 RID: 138162 RVA: 0x00BC0092 File Offset: 0x00BBE292
		public AssociateExtensionActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x1700A96B RID: 43371
		// (get) Token: 0x06021BB3 RID: 138163 RVA: 0x00BC009B File Offset: 0x00BBE29B
		public override string Verb
		{
			get
			{
				return "associateExtension";
			}
		}

		// Token: 0x1700A96C RID: 43372
		// (get) Token: 0x06021BB4 RID: 138164 RVA: 0x00BC00A2 File Offset: 0x00BBE2A2
		public override bool IsWebReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06021BB5 RID: 138165 RVA: 0x00BC00A8 File Offset: 0x00BBE2A8
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string text;
			base.GetOptionalParameter<string>("title", action, out text, false);
			string text2 = this.LocalizedString("WebTemplateExtensionsFeature_Desc_AssociateSPFXExtension", new object[] { text });
			return new string[] { text2 };
		}

		// Token: 0x06021BB6 RID: 138166 RVA: 0x00BC01F0 File Offset: 0x00BBE3F0
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			yield return this.onExecuteInternal(web, action, binaryDataDict);
			yield break;
		}

		// Token: 0x06021BB7 RID: 138167 RVA: 0x00BC0224 File Offset: 0x00BBE424
		private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AssociateSPFXExtension", TaggingUtilities.ReserveTag(36828438U), TaggingUtilities.ReserveTag(36828439U), TaggingUtilities.ReserveTag(36828440U), SPLogType.Engagement, null))
			{
				try
				{
					string text;
					base.GetOptionalParameter<string>("clientSideComponentProperties", action, out text, true);
					string text2;
					base.GetOptionalParameter<string>("registrationId", action, out text2, true);
					SPUserCustomActionRegistrationType spuserCustomActionRegistrationType = SPUserCustomActionRegistrationType.None;
					string text3;
					if (base.GetOptionalParameter<string>("registrationType", action, out text3, true) && !string.IsNullOrEmpty(text3) && !Enum.TryParse<SPUserCustomActionRegistrationType>(text3, out spuserCustomActionRegistrationType))
					{
						throw new ActionArgumentException(BaseActionHandler.CreateParameterInvalidOutcome(base.UICulture, "registrationType"));
					}
					string stringParameter = base.GetStringParameter("title", action, false, false);
					string stringParameter2 = base.GetStringParameter("location", action, false, false);
					string stringParameter3 = base.GetStringParameter("scope", action, false, false);
					Guid guidParameter = base.GetGuidParameter("clientSideComponentId", action);
					SPUserCustomActionCollection spuserCustomActionCollection;
					if (string.Equals(stringParameter3, "Site", StringComparison.OrdinalIgnoreCase))
					{
						if (!web.IsRootWeb)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828441U), "AssociateSPFXExtension.onExecute: Web is not rootweb", null);
							return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ROOT_WEB_ONLY);
						}
						spuserCustomActionCollection = web.Site.UserCustomActions;
					}
					else
					{
						if (!string.Equals(stringParameter3, "Web", StringComparison.OrdinalIgnoreCase))
						{
							throw new ActionArgumentException(BaseActionHandler.CreateParameterInvalidOutcome(base.UICulture, "scope"));
						}
						spuserCustomActionCollection = web.UserCustomActions;
					}
					SPUserCustomAction spuserCustomAction = null;
					foreach (SPUserCustomAction spuserCustomAction2 in ((IEnumerable<SPUserCustomAction>)spuserCustomActionCollection))
					{
						if (spuserCustomAction2.ClientSideComponentId == guidParameter)
						{
							spuserCustomAction = spuserCustomAction2;
							break;
						}
					}
					if (spuserCustomAction == null)
					{
						spuserCustomAction = spuserCustomActionCollection.Add();
						spuserCustomAction.ClientSideComponentId = guidParameter;
					}
					spuserCustomAction.Title = stringParameter;
					spuserCustomAction.Location = stringParameter2;
					spuserCustomAction.ClientSideComponentProperties = text;
					spuserCustomAction.RegistrationId = text2;
					spuserCustomAction.RegistrationType = spuserCustomActionRegistrationType;
					spuserCustomAction.Update();
					spreliabilityMonitor.Success(null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
				}
				catch (ActionArgumentException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828442U), ex, null);
					stageExecutionOutcome = ex.Outcome;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36828443U), ex2, null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x0401B1C9 RID: 111049
		private const string CLIENT_SIDE_COMPONENT_PROPERTIES_KEY = "clientSideComponentProperties";

		// Token: 0x0401B1CA RID: 111050
		private const string CLIENT_SIDE_COMPONENT_ID_KEY = "clientSideComponentId";

		// Token: 0x0401B1CB RID: 111051
		private const string TITLE_KEY = "title";

		// Token: 0x0401B1CC RID: 111052
		private const string LOCATION_KEY = "location";

		// Token: 0x0401B1CD RID: 111053
		private const string SCOPE_KEY = "scope";

		// Token: 0x0401B1CE RID: 111054
		private const string REGISTRATION_ID_KEY = "registrationId";

		// Token: 0x0401B1CF RID: 111055
		private const string REGISTRATION_TYPE_KEY = "registrationType";

		// Token: 0x0401B1D0 RID: 111056
		private const string SITE_SCOPE_VALUE = "Site";

		// Token: 0x0401B1D1 RID: 111057
		private const string WEB_SCOPE_VALUE = "Web";
	}
}
