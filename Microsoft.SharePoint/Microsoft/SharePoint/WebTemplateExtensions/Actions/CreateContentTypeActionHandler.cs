using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038E7 RID: 14567
	internal class CreateContentTypeActionHandler : BaseActionHandler
	{
		// Token: 0x1700A971 RID: 43377
		// (get) Token: 0x06021BC2 RID: 138178 RVA: 0x00BC0530 File Offset: 0x00BBE730
		public override string Verb
		{
			get
			{
				return "createContentType";
			}
		}

		// Token: 0x1700A972 RID: 43378
		// (get) Token: 0x06021BC3 RID: 138179 RVA: 0x00BC0537 File Offset: 0x00BBE737
		public override bool IsWebReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06021BC4 RID: 138180 RVA: 0x00BC053A File Offset: 0x00BBE73A
		public CreateContentTypeActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x06021BC5 RID: 138181 RVA: 0x00BC0544 File Offset: 0x00BBE744
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string text;
			base.TryToObject<string>(base.SafelyGetToken(action, "name"), out text);
			string text2 = this.LocalizedString("WebTemplateExtensionsFeature_Desc_CreateContentType", new object[] { text ?? string.Empty });
			List<string> list = new List<string>();
			list.Add(text2);
			JToken jtoken = base.SafelyGetToken(action, "subactions");
			if (jtoken == null)
			{
				return list;
			}
			foreach (JToken jtoken2 in ((IEnumerable<JToken>)jtoken))
			{
				string text3;
				if (base.TryToObject<string>(jtoken2["verb"], out text3))
				{
					string localizedStageName = this.GetLocalizedStageName(jtoken2, text3);
					if (localizedStageName != null)
					{
						list.Add(localizedStageName);
					}
				}
			}
			return list;
		}

		// Token: 0x06021BC6 RID: 138182 RVA: 0x00BC0A58 File Offset: 0x00BBEC58
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			SPReliabilityMonitor actionMonitor = new SPReliabilityMonitor("CreateContentTypeActionHandler.onExecute", TaggingUtilities.ReserveTag(36446355U), TaggingUtilities.ReserveTag(36446356U), TaggingUtilities.ReserveTag(36446357U), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_CreateContentTypeExecute, SPLogType.Engagement, null);
			SPContentType contentType;
			yield return this.CreateOrUpdateContentType(web, action, out contentType);
			JToken subactions = base.SafelyGetToken(action, "subactions");
			if (subactions == null)
			{
				yield break;
			}
			IEnumerable<JToken> subactionTokens = subactions.Where<JToken>((JToken subaction) => subaction["verb"] != null);
			foreach (JToken subactionToken in subactionTokens)
			{
				string verb;
				if (contentType == null)
				{
					yield return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
				}
				else if (!base.TryToObject<string>(subactionToken["verb"], out verb))
				{
					ULS.SendTraceTag(36446358U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CreateContentTypeActionHandler.onExecute: skipped over verb that is of the wrong type");
				}
				else
				{
					string text;
					if ((text = verb) != null)
					{
						if (text == "addSiteColumn")
						{
							yield return this.AddSiteColumn(web, subactionToken, contentType);
							continue;
						}
						if (text == "removeSiteColumn")
						{
							yield return this.RemoveSiteColumn(web, subactionToken, contentType);
							continue;
						}
					}
					ULS.SendTraceTag(36446359U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipped over unrecognized verb: {0}", new object[] { verb });
				}
			}
			actionMonitor.Success(null);
			yield break;
			yield break;
		}

		// Token: 0x06021BC7 RID: 138183 RVA: 0x00BC0A84 File Offset: 0x00BBEC84
		private StageExecutionOutcome CreateOrUpdateContentType(SPWeb web, ScriptAction action, out SPContentType contentType)
		{
			contentType = null;
			bool flag = false;
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateContentTypeActionHandler.EnsureContentType", TaggingUtilities.ReserveTag(36446360U), TaggingUtilities.ReserveTag(36446361U), TaggingUtilities.ReserveTag(36446362U), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_CreateContentTypeCreate, SPLogType.Engagement, null))
			{
				try
				{
					string stringParameter = base.GetStringParameter("name", action, false, false);
					bool parameter = base.GetParameter<bool>("hidden", action, true);
					string text;
					base.GetOptionalParameter<string>("description", action, out text, true);
					string text2;
					if (base.GetOptionalParameter<string>("id", action, out text2, true))
					{
						SPContentTypeId spcontentTypeId = new SPContentTypeId(text2);
						contentType = web.ContentTypes[spcontentTypeId];
						if (contentType == null)
						{
							contentType = new SPContentType(spcontentTypeId, web.ContentTypes, stringParameter);
							web.ContentTypes.Add(contentType);
							flag = true;
						}
					}
					else
					{
						contentType = web.ContentTypes[stringParameter];
						if (contentType == null)
						{
							string text3;
							SPContentType spcontentType;
							if (base.GetOptionalParameter<string>("parentId", action, out text3, true))
							{
								SPContentTypeId spcontentTypeId2 = new SPContentTypeId(text3);
								spcontentType = web.ContentTypes[spcontentTypeId2];
							}
							else
							{
								string text4;
								if (!base.GetOptionalParameter<string>("parentName", action, out text4, true))
								{
									return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
								}
								spcontentType = web.ContentTypes[text4];
							}
							if (spcontentType == null)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36446363U), "Parent name not found", null);
								return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
							}
							contentType = new SPContentType(spcontentType, web.ContentTypes, stringParameter);
							web.ContentTypes.Add(contentType);
							flag = true;
						}
					}
					bool flag2 = false;
					if (contentType.Hidden != parameter)
					{
						contentType.Hidden = parameter;
						flag2 = true;
					}
					if (text != null && contentType.Description != text)
					{
						contentType.Description = text;
						flag2 = true;
					}
					if (flag2)
					{
						contentType.Update();
					}
					spreliabilityMonitor.Success(null);
					if (flag2 || flag)
					{
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
					}
					else
					{
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
					}
				}
				catch (ActionArgumentException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36446364U), ex, null);
					stageExecutionOutcome = ex.Outcome;
				}
				catch (ArgumentException ex2)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36446365U), ex2, null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36446366U), ex3, null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021BC8 RID: 138184 RVA: 0x00BC0D50 File Offset: 0x00BBEF50
		private StageExecutionOutcome AddSiteColumn(SPWeb web, JToken subaction, SPContentType contentType)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateContentTypeActionHandler.AddSiteColumn", TaggingUtilities.ReserveTag(36446367U), TaggingUtilities.ReserveTag(36446368U), TaggingUtilities.ReserveTag(36446369U), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_CreateContentTypeAddColumn, SPLogType.Engagement, null))
			{
				try
				{
					string stringParameter = base.GetStringParameter("internalName", subaction, false, false);
					SPField fieldByInternalName;
					try
					{
						fieldByInternalName = web.Fields.GetFieldByInternalName(stringParameter);
					}
					catch (ArgumentException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36446370U), ex, null);
						return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
					}
					SPFieldLink spfieldLink = new SPFieldLink(fieldByInternalName);
					if (contentType.FieldLinks[spfieldLink.Id] != null)
					{
						spreliabilityMonitor.Success(null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
					}
					else
					{
						contentType.FieldLinks.Add(spfieldLink);
						contentType.Update(true);
						spreliabilityMonitor.Success(null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
					}
				}
				catch (ActionArgumentException ex2)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36446371U), ex2, null);
					stageExecutionOutcome = ex2.Outcome;
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36446400U), ex3, null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021BC9 RID: 138185 RVA: 0x00BC0EB8 File Offset: 0x00BBF0B8
		private StageExecutionOutcome RemoveSiteColumn(SPWeb web, JToken subaction, SPContentType contentType)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateContentTypeActionHandler.RemoveSiteColumn", TaggingUtilities.ReserveTag(36446401U), TaggingUtilities.ReserveTag(36446402U), TaggingUtilities.ReserveTag(36446403U), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_CreateContentTypeRemoveColumn, SPLogType.Engagement, null))
			{
				try
				{
					string stringParameter = base.GetStringParameter("internalName", subaction, false, false);
					SPField fieldByInternalName;
					try
					{
						fieldByInternalName = web.Fields.GetFieldByInternalName(stringParameter);
					}
					catch (ArgumentException)
					{
						spreliabilityMonitor.Success(null);
						return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
					}
					SPFieldLink spfieldLink = new SPFieldLink(fieldByInternalName);
					contentType.FieldLinks.Delete(spfieldLink.Id);
					contentType.Update();
					spreliabilityMonitor.Success(null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
				}
				catch (ActionArgumentException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36446404U), ex, null);
					stageExecutionOutcome = ex.Outcome;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36446405U), ex2, null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021BCA RID: 138186 RVA: 0x00BC0FEC File Offset: 0x00BBF1EC
		private string GetLocalizedStageName(JToken verb, string stageName)
		{
			if (stageName != null)
			{
				string text;
				if (!(stageName == "addSiteColumn"))
				{
					if (!(stageName == "removeSiteColumn"))
					{
						goto IL_0031;
					}
					text = "WebTemplateExtensionsFeature_Desc_RemoveSiteColumnFromContentType";
				}
				else
				{
					text = "WebTemplateExtensionsFeature_Desc_AddSiteColumnToContentType";
				}
				string text2;
				base.GetOptionalParameter<string>("internalName", verb, out text2, false);
				return this.LocalizedString(text, new object[] { text2 ?? string.Empty });
			}
			IL_0031:
			return null;
		}

		// Token: 0x0401B1D9 RID: 111065
		private const string ContentTypeNameKey = "name";

		// Token: 0x0401B1DA RID: 111066
		private const string ContentTypeDescriptionKey = "description";

		// Token: 0x0401B1DB RID: 111067
		private const string ContentTypeParentNameKey = "parentName";

		// Token: 0x0401B1DC RID: 111068
		private const string ContentTypeParentIdKey = "parentId";

		// Token: 0x0401B1DD RID: 111069
		private const string ContentTypeIdKey = "id";

		// Token: 0x0401B1DE RID: 111070
		private const string ContentTypeHiddenKey = "hidden";

		// Token: 0x0401B1DF RID: 111071
		private const string SubactionsKey = "subactions";

		// Token: 0x0401B1E0 RID: 111072
		private const string JTokenVerbKey = "verb";

		// Token: 0x0401B1E1 RID: 111073
		private const string AddSiteColumnKey = "addSiteColumn";

		// Token: 0x0401B1E2 RID: 111074
		private const string RemoveSiteColumnKey = "removeSiteColumn";

		// Token: 0x0401B1E3 RID: 111075
		private const string SiteColumnInternalNameKey = "internalName";
	}
}
