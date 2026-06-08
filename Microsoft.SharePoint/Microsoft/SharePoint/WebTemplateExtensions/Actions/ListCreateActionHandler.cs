using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038EF RID: 14575
	internal class ListCreateActionHandler : BaseActionHandler
	{
		// Token: 0x1700A981 RID: 43393
		// (get) Token: 0x06021BF8 RID: 138232 RVA: 0x00BC2DBC File Offset: 0x00BC0FBC
		public override string Verb
		{
			get
			{
				return "createSPList";
			}
		}

		// Token: 0x1700A982 RID: 43394
		// (get) Token: 0x06021BF9 RID: 138233 RVA: 0x00BC2DC3 File Offset: 0x00BC0FC3
		public override bool IsWebReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700A983 RID: 43395
		// (get) Token: 0x06021BFA RID: 138234 RVA: 0x00BC2DC8 File Offset: 0x00BC0FC8
		public virtual int? TemplateType
		{
			get
			{
				JToken jtoken = base.SafelyGetToken(this._action, "templateType");
				if (jtoken != null && jtoken.Type == JTokenType.Integer)
				{
					return new int?(jtoken.ToObject<int>());
				}
				return null;
			}
		}

		// Token: 0x06021BFB RID: 138235 RVA: 0x00BC2E08 File Offset: 0x00BC1008
		public ListCreateActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
			this._allowedListTemplateTypes.Add(SPListTemplateType.GenericList);
			this._allowedListTemplateTypes.Add(SPListTemplateType.DocumentLibrary);
			this._allowedListTemplateTypes.Add(SPListTemplateType.Survey);
			this._allowedListTemplateTypes.Add(SPListTemplateType.Links);
			this._allowedListTemplateTypes.Add(SPListTemplateType.Announcements);
			this._allowedListTemplateTypes.Add(SPListTemplateType.Contacts);
			this._allowedListTemplateTypes.Add(SPListTemplateType.Events);
			this._allowedListTemplateTypes.Add(SPListTemplateType.Tasks);
			this._allowedListTemplateTypes.Add(SPListTemplateType.DiscussionBoard);
			this._allowedListTemplateTypes.Add(SPListTemplateType.PictureLibrary);
			this._allowedListTemplateTypes.Add(SPListTemplateType.IssueTracking);
		}

		// Token: 0x06021BFC RID: 138236 RVA: 0x00BC3278 File Offset: 0x00BC1478
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string text;
			base.TryToObject<string>(base.SafelyGetToken(action, "listName"), out text);
			string text2 = this.LocalizedString("WebTemplateExtensionsFeature_Desc_ListCreate", new object[] { string.IsNullOrEmpty(text) ? string.Empty : text });
			JToken jtoken = base.SafelyGetToken(action, "subactions");
			if (jtoken == null)
			{
				return new string[] { text2 };
			}
			IEnumerable<string> enumerable = new string[] { text2 }.Concat<string>(from v in jtoken
				let verb = v["verb"]
				where verb != null
				let verbStr = verb.ToObject<string>()
				let stageName = this._getLocalizedStageName(v, verbStr)
				where stageName != null
				select stageName);
			return new List<string>(enumerable);
		}

		// Token: 0x06021BFD RID: 138237 RVA: 0x00BC3B90 File Offset: 0x00BC1D90
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			this._action = action;
			this._listContext = null;
			SPReliabilityMonitor actionMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction", TaggingUtilities.ReserveTag(22111424U), TaggingUtilities.ReserveTag(22111425U), TaggingUtilities.ReserveTag(22111426U), SPLogType.Engagement, null);
			yield return this.CreateListIfNotExist(web, action);
			JToken subactions = base.SafelyGetToken(action, "subactions");
			if (subactions == null)
			{
				yield break;
			}
			IEnumerable<JToken> verbs = subactions.Where<JToken>((JToken verb) => verb["verb"] != null);
			foreach (JToken verb2 in verbs)
			{
				string verbKey;
				if (this._listContext == null)
				{
					yield return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
				}
				else if (!base.GetOptionalParameter<string>("verb", verb2, out verbKey, false))
				{
					ULS.SendTraceTag(22603918U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipped over verb that is of the wrong type");
				}
				else
				{
					string text;
					switch (text = verbKey)
					{
					case "setTitle":
						yield return this.SetTitle(verb2);
						continue;
					case "setDescription":
						yield return this.SetDescription(verb2);
						continue;
					case "addSPField":
						yield return this.AddField(verb2);
						continue;
					case "deleteSPField":
						yield return this.DeleteField(verb2);
						continue;
					case "addSPFieldXml":
						yield return this.AddFieldXml(verb2);
						continue;
					case "addSiteColumn":
						yield return this.AddSiteColumn(verb2);
						continue;
					case "addContentType":
						yield return this.AddOrRemoveContentType(web, verb2, false);
						continue;
					case "removeContentType":
						yield return this.AddOrRemoveContentType(web, verb2, true);
						continue;
					case "setSPFieldCustomFormatter":
						yield return this.SetFieldCustomFormatter(verb2);
						continue;
					case "associateFieldCustomizer":
						yield return this.AssociateFieldCustomizer(verb2);
						continue;
					case "associateListViewCommandSet":
						yield return this.AssociateListViewCommandSet(verb2);
						continue;
					case "addSPView":
						yield return this.AddView(verb2);
						continue;
					case "removeSPView":
						yield return this.RemoveView(verb2);
						continue;
					}
					ULS.SendTraceTag(22603919U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipped over unrecognized verb: {0}", new object[] { verbKey });
				}
			}
			actionMonitor.Success(null);
			yield break;
			yield break;
		}

		// Token: 0x06021BFE RID: 138238 RVA: 0x00BC3BBC File Offset: 0x00BC1DBC
		protected virtual StageExecutionOutcome CreateListIfNotExist(SPWeb web, ScriptAction action)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_CreateListIfNotExist", TaggingUtilities.ReserveTag(22603920U), TaggingUtilities.ReserveTag(22603921U), TaggingUtilities.ReserveTag(22603922U), SPLogType.Engagement, null))
			{
				JToken jtoken = base.SafelyGetToken(this._action, "listName");
				string text;
				if (jtoken == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179164U), "Missing argument listName", null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
				}
				else if (!base.TryToObject<string>(jtoken, out text) || string.IsNullOrEmpty(text))
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179165U), "Incorrect type listName", null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
				}
				else
				{
					int? templateType = this.TemplateType;
					if (templateType == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603923U), "template type is null", null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
					}
					else
					{
						SPListTemplateType splistTemplateType;
						bool flag = Enum.TryParse<SPListTemplateType>(templateType.ToString(), out splistTemplateType);
						if (!flag || !this._allowedListTemplateTypes.Contains(splistTemplateType))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603924U), "unsupported list template type", null);
							stageExecutionOutcome = new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, this.LocalizedString("WebTemplateExtensionsFeature_ListCreate_UnsupportedTemplateType", new object[0]));
						}
						else
						{
							SPList listByName = web.Lists.GetListByName(text, false);
							if (listByName == null)
							{
								try
								{
									Guid guid = web.Lists.Add(text, "", splistTemplateType);
									SPList byId = web.Lists.GetById(guid);
									if (byId == null)
									{
										spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22603925U), string.Format("Unable to find newly created list with guid {0}", guid), null);
										return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
									}
									this._listContext = byId;
									spreliabilityMonitor.Success(null);
									return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
								}
								catch (Exception ex)
								{
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22603926U), ex, null);
									return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
								}
							}
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603927U), "List already exists", null);
							this._listContext = listByName;
							stageExecutionOutcome = new StageExecutionOutcome(StageExecutionOutcome.Outcomes.NoOp, this.LocalizedString("WebTemplateExtensionsFeature_List_AlreadyExist", new object[] { text }));
						}
					}
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021BFF RID: 138239 RVA: 0x00BC3E20 File Offset: 0x00BC2020
		protected virtual StageExecutionOutcome SetTitle(JToken subaction)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_SetTitle", TaggingUtilities.ReserveTag(22603928U), TaggingUtilities.ReserveTag(22603929U), TaggingUtilities.ReserveTag(22603930U), SPLogType.Engagement, null))
			{
				if (subaction["title"] == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603931U), "Not all required arguments present.", null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
				}
				else if (subaction["title"].Type != JTokenType.String)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603932U), "arguments are not of the right type", null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
				}
				else
				{
					string text = subaction["title"].ToObject<string>();
					if (string.IsNullOrEmpty(text))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603933U), "SetTitle sub action verb had an empty or null title", null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
					}
					else
					{
						this._listContext.Title = text;
						try
						{
							this._listContext.Update();
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22603934U), ex, null);
							return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
						}
						spreliabilityMonitor.Success(null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
					}
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021C00 RID: 138240 RVA: 0x00BC3F68 File Offset: 0x00BC2168
		protected virtual StageExecutionOutcome SetDescription(JToken subaction)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_SetDescription", TaggingUtilities.ReserveTag(22603935U), TaggingUtilities.ReserveTag(22603936U), TaggingUtilities.ReserveTag(22603937U), SPLogType.Engagement, null))
			{
				try
				{
					string parameter = base.GetParameter<string>("description", subaction, true);
					this._listContext.Description = parameter ?? string.Empty;
					this._listContext.Update();
				}
				catch (ActionArgumentException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603938U), ex, null);
					return ex.Outcome;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22603969U), ex2, null);
					return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
				}
				spreliabilityMonitor.Success(null);
				stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021C01 RID: 138241 RVA: 0x00BC4054 File Offset: 0x00BC2254
		protected virtual StageExecutionOutcome SetFieldCustomFormatter(JToken subaction)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_SetFieldCustomFormatter", TaggingUtilities.ReserveTag(24949834U), TaggingUtilities.ReserveTag(24949835U), TaggingUtilities.ReserveTag(24949836U), SPLogType.Engagement, null))
			{
				if (subaction["fieldDisplayName"] == null || subaction["formatterJSON"] == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24949837U), "Not all required arguments present.", null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
				}
				else if (subaction["fieldDisplayName"].Type != JTokenType.String)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24949838U), "arguments are not of the right type", null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
				}
				else
				{
					string text = subaction["fieldDisplayName"].ToObject<string>();
					string text2 = subaction["formatterJSON"].ToString();
					try
					{
						SPField field = this._listContext.Fields.GetField(text);
						if (field.HasExternalDataSource)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24949839U), "Field has external data source", null);
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
						}
						else
						{
							field.CustomFormatter = text2;
							field.Update();
							spreliabilityMonitor.Success(null);
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
						}
					}
					catch (ArgumentException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24949840U), ex, null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
					}
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021C02 RID: 138242 RVA: 0x00BC41E0 File Offset: 0x00BC23E0
		protected virtual StageExecutionOutcome AssociateFieldCustomizer(JToken subaction)
		{
			if (!SPKillSwitch.IsActivated(ListCreateActionHandler.AllowAssociateFieldCustomizerActionKillSwitch, "4/16/2018", "AllowAssociateFieldCustomizerAction"))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AssociateFieldCustomizer", TaggingUtilities.ReserveTag(36828444U), TaggingUtilities.ReserveTag(36828445U), TaggingUtilities.ReserveTag(36828446U), SPLogType.Engagement, null))
				{
					try
					{
						string text;
						base.GetOptionalParameter<string>("clientSideComponentProperties", subaction, out text, true);
						string stringParameter = base.GetStringParameter("internalName", subaction, false, false);
						Guid guidParameter = base.GetGuidParameter("clientSideComponentId", subaction);
						SPField fieldByInternalName = this._listContext.Fields.GetFieldByInternalName(stringParameter);
						if (fieldByInternalName.HasExternalDataSource)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828447U), "Field has external data source", null);
							return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
						}
						fieldByInternalName.ClientSideComponentId = guidParameter;
						if (!string.IsNullOrEmpty(text))
						{
							fieldByInternalName.ClientSideComponentProperties = text;
						}
						fieldByInternalName.Update();
						spreliabilityMonitor.Success(null);
						return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
					}
					catch (ActionArgumentException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828448U), ex, null);
						return ex.Outcome;
					}
					catch (ArgumentException ex2)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828449U), ex2, null);
						return BaseActionHandler.CreateResourceMissingOutcome(base.UICulture, "internalName");
					}
					catch (Exception ex3)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36828450U), ex3, null);
						return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
					}
				}
			}
			return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
		}

		// Token: 0x06021C03 RID: 138243 RVA: 0x00BC43B0 File Offset: 0x00BC25B0
		protected virtual StageExecutionOutcome AssociateListViewCommandSet(JToken subaction)
		{
			if (!SPKillSwitch.IsActivated(ListCreateActionHandler.AllowAssociateListViewCommandSetActionKillSwitch, "4/16/2018", "AllowAssociateListViewCommandSetAction"))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AssociateListViewCommandSet", TaggingUtilities.ReserveTag(36828451U), TaggingUtilities.ReserveTag(36828480U), TaggingUtilities.ReserveTag(36828481U), SPLogType.Engagement, null))
				{
					try
					{
						string text;
						base.GetOptionalParameter<string>("clientSideComponentProperties", subaction, out text, true);
						string stringParameter = base.GetStringParameter("title", subaction, false, false);
						string stringParameter2 = base.GetStringParameter("location", subaction, false, false);
						Guid guidParameter = base.GetGuidParameter("clientSideComponentId", subaction);
						SPUserCustomActionCollection userCustomActions = this._listContext.UserCustomActions;
						SPUserCustomAction spuserCustomAction = null;
						foreach (SPUserCustomAction spuserCustomAction2 in ((IEnumerable<SPUserCustomAction>)userCustomActions))
						{
							if (spuserCustomAction2.ClientSideComponentId == guidParameter)
							{
								spuserCustomAction = spuserCustomAction2;
								break;
							}
						}
						if (spuserCustomAction == null)
						{
							spuserCustomAction = userCustomActions.Add();
							spuserCustomAction.ClientSideComponentId = guidParameter;
						}
						spuserCustomAction.Title = stringParameter;
						spuserCustomAction.Location = stringParameter2;
						spuserCustomAction.ClientSideComponentProperties = text;
						spuserCustomAction.Update();
						spreliabilityMonitor.Success(null);
						return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
					}
					catch (ActionArgumentException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828482U), ex, null);
						return ex.Outcome;
					}
					catch (ArgumentException ex2)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828483U), ex2, null);
						return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
					}
					catch (Exception ex3)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36828484U), ex3, null);
						return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
					}
				}
			}
			return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
		}

		// Token: 0x06021C04 RID: 138244 RVA: 0x00BC45C8 File Offset: 0x00BC27C8
		protected virtual StageExecutionOutcome AddField(JToken subaction)
		{
			StageExecutionOutcome stageExecutionOutcome2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_ParseAddField", TaggingUtilities.ReserveTag(36443783U), TaggingUtilities.ReserveTag(36443784U), TaggingUtilities.ReserveTag(36443785U), SPLogType.Engagement, null))
			{
				try
				{
					string stringParameter = base.GetStringParameter("displayName", subaction, false, false);
					string stringParameter2 = base.GetStringParameter("fieldType", subaction, false, false);
					bool parameter = base.GetParameter<bool>("isRequired", subaction, true);
					bool flag;
					base.GetOptionalParameter<bool>("addToDefaultView", subaction, out flag, true);
					bool flag2;
					base.GetOptionalParameter<bool>("enforceUnique", subaction, out flag2, true);
					string text;
					if (!base.GetOptionalParameter<string>("internalName", subaction, out text, true) || string.IsNullOrEmpty(text))
					{
						text = stringParameter;
					}
					StageExecutionOutcome stageExecutionOutcome = ListCreateActionHandler.AddColumnInternal(stringParameter2, text, stringParameter, parameter, flag, this._listContext, flag2, null, this._listContext.Fields, base.UICulture);
					spreliabilityMonitor.Success(null);
					stageExecutionOutcome2 = stageExecutionOutcome;
				}
				catch (ActionArgumentException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36500894U), ex, null);
					stageExecutionOutcome2 = ex.Outcome;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36500895U), ex2, null);
					stageExecutionOutcome2 = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
				}
			}
			return stageExecutionOutcome2;
		}

		// Token: 0x06021C05 RID: 138245 RVA: 0x00BC4714 File Offset: 0x00BC2914
		protected virtual StageExecutionOutcome AddSiteColumn(JToken subaction)
		{
			StageExecutionOutcome stageExecutionOutcome2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AddSiteColumn", TaggingUtilities.ReserveTag(36513825U), TaggingUtilities.ReserveTag(36513826U), TaggingUtilities.ReserveTag(36513827U), SPLogType.Engagement, null))
			{
				try
				{
					string stringParameter = base.GetStringParameter("internalName", subaction, false, false);
					bool flag;
					base.GetOptionalParameter<bool>("addToDefaultView", subaction, out flag, true);
					SPField fieldByInternalName = this._listContext.ParentWeb.Fields.GetFieldByInternalName(stringParameter);
					bool flag2 = false;
					bool flag3 = false;
					if (!this._listContext.Fields.Contains(fieldByInternalName.Id))
					{
						this._listContext.Fields.Add(fieldByInternalName);
						this._listContext.Update();
						flag2 = true;
					}
					StageExecutionOutcome stageExecutionOutcome;
					if (flag && !ListCreateActionHandler.AddFieldToDefaultView(this._listContext, fieldByInternalName, base.UICulture, spreliabilityMonitor, TaggingUtilities.ReserveTag(36513856U), out flag3, out stageExecutionOutcome))
					{
						stageExecutionOutcome2 = stageExecutionOutcome;
					}
					else
					{
						spreliabilityMonitor.Success(null);
						if (flag2 || flag3)
						{
							stageExecutionOutcome2 = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
						}
						else
						{
							stageExecutionOutcome2 = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
						}
					}
				}
				catch (ActionArgumentException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36513857U), ex, null);
					stageExecutionOutcome2 = ex.Outcome;
				}
				catch (ArgumentException ex2)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36513858U), ex2, null);
					stageExecutionOutcome2 = BaseActionHandler.CreateResourceMissingOutcome(base.UICulture, "internalName");
				}
			}
			return stageExecutionOutcome2;
		}

		// Token: 0x06021C06 RID: 138246 RVA: 0x00BC48B4 File Offset: 0x00BC2AB4
		protected virtual StageExecutionOutcome DeleteField(JToken subaction)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_RemoveField", TaggingUtilities.ReserveTag(22603980U), TaggingUtilities.ReserveTag(22603981U), TaggingUtilities.ReserveTag(22603982U), SPLogType.Engagement, null))
			{
				try
				{
					string stringParameter = base.GetStringParameter("displayName", subaction, false, false);
					this._listContext.Fields.Delete(stringParameter);
				}
				catch (ActionArgumentException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603984U), ex, null);
					return ex.Outcome;
				}
				catch (ArgumentException)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603985U), "Column does not exist", null);
					return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
				}
				catch (SPException ex2)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603986U), ex2, null);
					return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, this.LocalizedString("WebTemplateExtensionsFeature_RemoveField_ReadOnlyError", new object[0]));
				}
				catch (InvalidOperationException ex3)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603987U), ex3, null);
					return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, this.LocalizedString("WebTemplateExtensionsFeature_RemoveField_InvalidOperationError", new object[0]));
				}
				catch (Exception ex4)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22603988U), ex4, null);
					return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				}
				spreliabilityMonitor.Success(null);
				stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021C07 RID: 138247 RVA: 0x00BC4A40 File Offset: 0x00BC2C40
		protected virtual StageExecutionOutcome AddOrRemoveContentType(SPWeb web, JToken subaction, bool isRemove)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AddOrRemoveContentType", TaggingUtilities.ReserveTag(23951173U), TaggingUtilities.ReserveTag(23951174U), TaggingUtilities.ReserveTag(23951175U), SPLogType.Engagement, null))
			{
				try
				{
					ULS.SendTraceTag(23951176U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ListCreateActionHandler.AddOrRemoveContentType. isRemove = " + isRemove.ToString());
					string stringParameter = base.GetStringParameter("name", subaction, false, false);
					if (isRemove)
					{
						SPContentType spcontentType = this._listContext.ContentTypes[stringParameter];
						if (spcontentType == null)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23951179U), "Content type not found", null);
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
						}
						else
						{
							try
							{
								this._listContext.ContentTypes.Delete(spcontentType.Id);
							}
							catch (ArgumentOutOfRangeException ex)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23951180U), ex, null);
								return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
							}
							catch (Exception ex2)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23951181U), ex2, null);
								return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
							}
							spreliabilityMonitor.Success(null);
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
						}
					}
					else
					{
						SPContentType spcontentType2 = web.ContentTypes[stringParameter];
						if (spcontentType2 == null)
						{
							stageExecutionOutcome = new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, this.LocalizedString("WebTemplateExtensionsFeature_ContentType_NotFound", new object[0]));
						}
						else if (this._listContext.ContentTypes[stringParameter] != null)
						{
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
						}
						else
						{
							try
							{
								this._listContext.ContentTypes.Add(spcontentType2);
								if (!SPKillSwitch.IsActivated(ListCreateActionHandler.EnableContentTypesKillSwitch, "4/17/2018", "EnableContentTypes") && !this._listContext.ContentTypesEnabled)
								{
									this._listContext.ContentTypesEnabled = true;
									this._listContext.Update();
								}
							}
							catch (Exception ex3)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23951182U), ex3, null);
								return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
							}
							spreliabilityMonitor.Success(null);
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
						}
					}
				}
				catch (ActionArgumentException ex4)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23951178U), ex4, null);
					stageExecutionOutcome = ex4.Outcome;
				}
				catch (Exception ex5)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36500896U), ex5, null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021C08 RID: 138248 RVA: 0x00BC4D0C File Offset: 0x00BC2F0C
		protected virtual StageExecutionOutcome AddView(JToken subaction)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AddView", TaggingUtilities.ReserveTag(36455638U), TaggingUtilities.ReserveTag(36455639U), TaggingUtilities.ReserveTag(36455640U), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_AddView, SPLogType.Engagement, null))
			{
				try
				{
					string stringParameter = base.GetStringParameter("name", subaction, false, false);
					string stringParameter2 = base.GetStringParameter("query", subaction, false, true);
					bool flag;
					base.GetOptionalParameter<bool>("makeDefault", subaction, out flag, true);
					bool parameter = base.GetParameter<bool>("isPaged", subaction, true);
					string text;
					base.GetOptionalParameter<string>("displayName", subaction, out text, true);
					SPViewScope spviewScope = SPViewScope.Default;
					string text2;
					bool optionalParameter = base.GetOptionalParameter<string>("scope", subaction, out text2, true);
					if (optionalParameter && !Enum.TryParse<SPViewScope>(text2, out spviewScope))
					{
						throw new ActionArgumentException(this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
					}
					string[] parameter2 = base.GetParameter<string[]>("viewFields", subaction, false);
					if (parameter2.Length > 30)
					{
						throw new ActionArgumentException(this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
					}
					int parameter3 = base.GetParameter<int>("rowLimit", subaction, true);
					if (parameter3 < 1)
					{
						throw new ActionArgumentException(this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
					}
					uint num = (uint)parameter3;
					bool flag2 = false;
					bool flag3 = false;
					SPViewCollection views = this._listContext.Views;
					SPView spview = null;
					try
					{
						spview = views[stringParameter];
					}
					catch (Exception ex)
					{
						if (ex.HResult != -2147024809)
						{
							throw;
						}
					}
					if (spview == null)
					{
						StringCollection stringCollection = new StringCollection();
						stringCollection.AddRange(parameter2);
						spview = views.Add(stringParameter, stringCollection, stringParameter2, num, parameter, flag);
						flag3 = true;
					}
					else
					{
						SPViewFieldCollection viewFields = spview.ViewFields;
						foreach (string text3 in parameter2)
						{
							if (!viewFields.Exists(text3))
							{
								viewFields.Add(text3);
								flag2 = true;
							}
						}
						if (!string.Equals(spview.Query, stringParameter2))
						{
							spview.Query = stringParameter2;
							flag2 = true;
						}
						if (spview.RowLimit != num)
						{
							spview.RowLimit = num;
							flag2 = true;
						}
						if (spview.Paged != parameter)
						{
							spview.Paged = parameter;
							flag2 = true;
						}
						if (flag && !spview.DefaultView)
						{
							spview.DefaultView = true;
							flag2 = true;
						}
					}
					if (optionalParameter && spview.Scope != spviewScope)
					{
						spview.Scope = spviewScope;
						flag2 = true;
					}
					if (!string.IsNullOrEmpty(text) && !string.Equals(spview.Title, text))
					{
						spview.Title = text;
						flag2 = true;
					}
					if (flag2)
					{
						spview.Update();
					}
					spreliabilityMonitor.Success(null);
					if (flag2 || flag3)
					{
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
					}
					else
					{
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
					}
				}
				catch (ActionArgumentException ex2)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36455641U), ex2, null);
					stageExecutionOutcome = ex2.Outcome;
				}
				catch (Exception ex3)
				{
					if (ex3.HResult == -2147024809)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36455642U), ex3, null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36455643U), ex3, null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
					}
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021C09 RID: 138249 RVA: 0x00BC5078 File Offset: 0x00BC3278
		protected virtual StageExecutionOutcome RemoveView(JToken subaction)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_RemoveView", TaggingUtilities.ReserveTag(36455644U), TaggingUtilities.ReserveTag(36455645U), TaggingUtilities.ReserveTag(36455646U), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_RemoveView, SPLogType.Engagement, null))
			{
				try
				{
					string stringParameter = base.GetStringParameter("name", subaction, false, false);
					SPView spview = null;
					try
					{
						spview = this._listContext.Views[stringParameter];
					}
					catch (Exception ex)
					{
						if (ex.HResult == -2147024809)
						{
							spreliabilityMonitor.Success(null);
							return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
						}
						throw;
					}
					if (spview.DefaultView)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36455647U), "RemoveView: Cannot remove default view", null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SOMETHING_WENT_WRONG);
					}
					else
					{
						spview.Delete();
						spreliabilityMonitor.Success(null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
					}
				}
				catch (ActionArgumentException ex2)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36455648U), ex2, null);
					stageExecutionOutcome = ex2.Outcome;
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36455649U), ex3, null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021C0A RID: 138250 RVA: 0x00BC51D8 File Offset: 0x00BC33D8
		private string _getLocalizedStageName(JToken verb, string stageName)
		{
			if (stageName == "setDescription")
			{
				return this.LocalizedString("WebTemplateExtensionsFeature_Desc_SetListDescription", new object[0]);
			}
			if (stageName == "addSPFieldXml")
			{
				string text = null;
				string text2;
				if (base.GetOptionalParameter<string>("schemaXml", verb, out text2, false) && !string.IsNullOrEmpty(text2))
				{
					text = ListCreateActionHandler.GetInternalNameFromFieldXml(text2);
				}
				return this.LocalizedString("WebTemplateExtensionsFeature_Desc_AddFieldToListXML", new object[] { text ?? string.Empty });
			}
			if (stageName != null)
			{
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6021312-1 == null)
				{
					<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6021312-1 = new Dictionary<string, int>(11)
					{
						{ "addSPField", 0 },
						{ "deleteSPField", 1 },
						{ "addSiteColumn", 2 },
						{ "setTitle", 3 },
						{ "addContentType", 4 },
						{ "removeContentType", 5 },
						{ "setSPFieldCustomFormatter", 6 },
						{ "associateFieldCustomizer", 7 },
						{ "associateListViewCommandSet", 8 },
						{ "addSPView", 9 },
						{ "removeSPView", 10 }
					};
				}
				int num;
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6021312-1.TryGetValue(stageName, out num))
				{
					string text3;
					string text4;
					switch (num)
					{
					case 0:
						text3 = "displayName";
						text4 = "WebTemplateExtensionsFeature_Desc_AddColumn";
						break;
					case 1:
						text3 = "displayName";
						text4 = "WebTemplateExtensionsFeature_Desc_RemoveColumn";
						break;
					case 2:
						text3 = "internalName";
						text4 = "WebTemplateExtensionsFeature_Desc_AddSiteColumnToList";
						break;
					case 3:
						text3 = "title";
						text4 = "WebTemplateExtensionsFeature_Desc_SetListTitle";
						break;
					case 4:
						text3 = "name";
						text4 = "WebTemplateExtensionsFeature_Desc_AddListContentType";
						break;
					case 5:
						text3 = "name";
						text4 = "WebTemplateExtensionsFeature_Desc_RemoveListContentType";
						break;
					case 6:
						text3 = "fieldDisplayName";
						text4 = "WebTemplateExtensionsFeature_Desc_SetFieldCustomFormatter";
						break;
					case 7:
						text3 = "internalName";
						text4 = "WebTemplateExtensionsFeature_Desc_AssociateFieldCustomizer";
						break;
					case 8:
						text3 = "title";
						text4 = "WebTemplateExtensionsFeature_Desc_AssociateListViewCommandSet";
						break;
					case 9:
						text3 = "name";
						text4 = "WebTemplateExtensionsFeature_Desc_AddView";
						break;
					case 10:
						text3 = "name";
						text4 = "WebTemplateExtensionsFeature_Desc_RemoveView";
						break;
					default:
						goto IL_0208;
					}
					string text5;
					base.GetOptionalParameter<string>(text3, verb, out text5, false);
					return this.LocalizedString(text4, new object[] { text5 ?? string.Empty });
				}
			}
			IL_0208:
			return null;
		}

		// Token: 0x06021C0B RID: 138251 RVA: 0x00BC541C File Offset: 0x00BC361C
		internal static StageExecutionOutcome AddColumnInternal(string strFieldType, string internalName, string displayName, bool isRequired, bool addToDefaultView, SPList list, bool enforceUnique, string group, SPFieldCollection fieldCollection, CultureInfo uiCulture)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AddField", TaggingUtilities.ReserveTag(22603970U), TaggingUtilities.ReserveTag(22603971U), TaggingUtilities.ReserveTag(22603972U), SPLogType.Engagement, null))
			{
				try
				{
					SPFieldType spfieldType;
					bool flag = Enum.TryParse<SPFieldType>(strFieldType, true, out spfieldType);
					SPField spfield = null;
					if (!flag || (spfieldType != SPFieldType.Text && spfieldType != SPFieldType.Note && spfieldType != SPFieldType.Number && spfieldType != SPFieldType.Boolean && spfieldType != SPFieldType.User && spfieldType != SPFieldType.DateTime))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603975U), string.Format("Field type {0} is unsupported.", strFieldType), null);
						stageExecutionOutcome = new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, string.Format(BaseActionHandler.LocalizedString(uiCulture, "WebTemplateExtensionsFeature_AddField_UnsupportedFieldType", new object[0]), new object[0]));
					}
					else
					{
						try
						{
							spfield = fieldCollection.GetFieldByInternalName(internalName);
						}
						catch (ArgumentException)
						{
						}
						bool flag2 = false;
						if (spfield == null)
						{
							string text = fieldCollection.Add(internalName, spfieldType, isRequired);
							spfield = fieldCollection.GetField(text);
							flag2 = true;
						}
						if (string.IsNullOrEmpty(displayName) && string.IsNullOrEmpty(group))
						{
							if (!enforceUnique)
							{
								goto IL_016A;
							}
						}
						try
						{
							if (!string.IsNullOrEmpty(displayName) && spfield.Title != displayName)
							{
								spfield.Title = displayName;
							}
							if (!string.IsNullOrEmpty(group) && spfield.Group != group)
							{
								spfield.Group = group;
							}
							if (enforceUnique)
							{
								spfield.Indexed = true;
								spfield.EnforceUniqueValues = true;
							}
							spfield.Update();
							flag2 = true;
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36443786U), ex, null);
							return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.SucceededWithException, BaseActionHandler.LocalizedString(uiCulture, "WebTemplateExtensionsFeature_AddField_UpdateSettingsException", new object[0]));
						}
						IL_016A:
						bool flag3 = false;
						StageExecutionOutcome stageExecutionOutcome2;
						if (addToDefaultView && !ListCreateActionHandler.AddFieldToDefaultView(list, spfield, uiCulture, spreliabilityMonitor, TaggingUtilities.ReserveTag(36443787U), out flag3, out stageExecutionOutcome2))
						{
							stageExecutionOutcome = stageExecutionOutcome2;
						}
						else
						{
							spreliabilityMonitor.Success(null);
							if (flag2 || flag3)
							{
								stageExecutionOutcome = BaseActionHandler.GetCommonOutcome(BaseActionHandler.PrefabOutcomes.SUCCESS, uiCulture);
							}
							else
							{
								stageExecutionOutcome = BaseActionHandler.GetCommonOutcome(BaseActionHandler.PrefabOutcomes.NOOP, uiCulture);
							}
						}
					}
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36443788U), ex2, null);
					stageExecutionOutcome = BaseActionHandler.GetCommonOutcome(BaseActionHandler.PrefabOutcomes.UNEXPECTED, uiCulture);
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021C0C RID: 138252 RVA: 0x00BC5674 File Offset: 0x00BC3874
		internal static bool AddFieldToDefaultView(SPList list, SPField field, CultureInfo uiCulture, SPReliabilityMonitor monitor, uint failureTag, out bool actionTaken, out StageExecutionOutcome result)
		{
			result = null;
			actionTaken = false;
			try
			{
				SPView defaultView = list.DefaultView;
				SPViewFieldCollection viewFields = defaultView.ViewFields;
				if (!viewFields.Exists(field.InternalName))
				{
					viewFields.Add(field);
					defaultView.Update();
					actionTaken = true;
				}
			}
			catch (Exception ex)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(failureTag), ex, null);
				result = new StageExecutionOutcome(StageExecutionOutcome.Outcomes.SucceededWithException, BaseActionHandler.LocalizedString(uiCulture, "WebTemplateExtensionsFeature_AddField_AddToDefaultViewException", new object[0]));
				return false;
			}
			return true;
		}

		// Token: 0x06021C0D RID: 138253 RVA: 0x00BC56FC File Offset: 0x00BC38FC
		protected virtual StageExecutionOutcome AddFieldXml(JToken subaction)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AddFieldXml", TaggingUtilities.ReserveTag(36513859U), TaggingUtilities.ReserveTag(36513860U), TaggingUtilities.ReserveTag(36513861U), SPLogType.Engagement, null))
			{
				try
				{
					bool flag;
					base.GetOptionalParameter<bool>("addToDefaultView", subaction, out flag, true);
					string stringParameter = base.GetStringParameter("schemaXml", subaction, false, false);
					string internalNameFromFieldXml = ListCreateActionHandler.GetInternalNameFromFieldXml(stringParameter);
					if (string.IsNullOrEmpty(internalNameFromFieldXml))
					{
						throw new ActionArgumentException(new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, this.LocalizedString("WebTemplateExtensionsFeature_Desc_AddFieldToListXMLInvalid", new object[0])));
					}
					SPField spfield = null;
					try
					{
						spfield = this._listContext.Fields.GetFieldByInternalName(internalNameFromFieldXml);
					}
					catch (ArgumentException)
					{
					}
					if (spfield == null)
					{
						this._listContext.Fields.AddFieldAsXml(stringParameter, flag, SPAddFieldOptions.AddFieldInternalNameHint);
						spreliabilityMonitor.Success(null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
					}
					else
					{
						bool flag2 = false;
						if (!string.Equals(spfield.SchemaXml, stringParameter))
						{
							spfield.SchemaXml = stringParameter;
							spfield.Update();
							flag2 = true;
						}
						bool flag3 = false;
						StageExecutionOutcome stageExecutionOutcome2;
						if (flag && !ListCreateActionHandler.AddFieldToDefaultView(this._listContext, spfield, base.UICulture, spreliabilityMonitor, TaggingUtilities.ReserveTag(36513862U), out flag3, out stageExecutionOutcome2))
						{
							stageExecutionOutcome = stageExecutionOutcome2;
						}
						else
						{
							spreliabilityMonitor.Success(null);
							if (flag2 || flag3)
							{
								stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
							}
							else
							{
								stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOOP);
							}
						}
					}
				}
				catch (ActionArgumentException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36513863U), ex, null);
					stageExecutionOutcome = ex.Outcome;
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021C0E RID: 138254 RVA: 0x00BC58B8 File Offset: 0x00BC3AB8
		internal static string GetInternalNameFromFieldXml(string fieldXml)
		{
			string text;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(fieldXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlElement documentElement = xmlDocument.DocumentElement;
				XmlAttribute xmlAttribute = documentElement.Attributes["Name"];
				text = ((xmlAttribute != null) ? xmlAttribute.Value : null);
			}
			catch (Exception)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0401B206 RID: 111110
		private const string SUBACTION_SETTITLE = "setTitle";

		// Token: 0x0401B207 RID: 111111
		private const string SUBACTION_SETDESCRIPTION = "setDescription";

		// Token: 0x0401B208 RID: 111112
		private const string SUBACTION_ADDCOLUMN = "addSPField";

		// Token: 0x0401B209 RID: 111113
		private const string SUBACTION_DELETECOLUMN = "deleteSPField";

		// Token: 0x0401B20A RID: 111114
		private const string SUBACTION_ADDCONTENTTYPE = "addContentType";

		// Token: 0x0401B20B RID: 111115
		private const string SUBACTION_REMOVECONTENTTYPE = "removeContentType";

		// Token: 0x0401B20C RID: 111116
		private const string SUBACTION_SETFIELDCUSTOMFORMATTER = "setSPFieldCustomFormatter";

		// Token: 0x0401B20D RID: 111117
		private const string SUBACTION_ADDVIEW = "addSPView";

		// Token: 0x0401B20E RID: 111118
		private const string SUBACTION_REMOVEVIEW = "removeSPView";

		// Token: 0x0401B20F RID: 111119
		private const string SUBACTION_ADDSITECOLUMN = "addSiteColumn";

		// Token: 0x0401B210 RID: 111120
		private const string SUBACTION_ADDCOLUMNXML = "addSPFieldXml";

		// Token: 0x0401B211 RID: 111121
		private const string SUBACTION_ASSOCIATEFIELDCUSTOMIZER = "associateFieldCustomizer";

		// Token: 0x0401B212 RID: 111122
		private const string SUBACTION_ASSOCIATELISTVIEWCOMMANDSET = "associateListViewCommandSet";

		// Token: 0x0401B213 RID: 111123
		private const string SUBACTIONS_KEY = "subactions";

		// Token: 0x0401B214 RID: 111124
		private const string JTOKEN__VERB_KEY = "verb";

		// Token: 0x0401B215 RID: 111125
		private const string TITLE_KEY = "title";

		// Token: 0x0401B216 RID: 111126
		private const string DESCRIPTION_KEY = "description";

		// Token: 0x0401B217 RID: 111127
		private const string CONTENTTYPE_NAME_KEY = "name";

		// Token: 0x0401B218 RID: 111128
		private const string LIST_NAME_KEY = "listName";

		// Token: 0x0401B219 RID: 111129
		private const string FIELD_DISPLAY_NAME_KEY = "displayName";

		// Token: 0x0401B21A RID: 111130
		private const string FIELD_INTERNAL_NAME_KEY = "internalName";

		// Token: 0x0401B21B RID: 111131
		private const string JSON_FORMATTER_FIELD_DISPLAY_NAME_KEY = "fieldDisplayName";

		// Token: 0x0401B21C RID: 111132
		private const string FIELDTYPE_KEY = "fieldType";

		// Token: 0x0401B21D RID: 111133
		private const string FIELD_IS_REQUIRED_KEY = "isRequired";

		// Token: 0x0401B21E RID: 111134
		private const string FIELD_ADDTODEFAULTVIEW_KEY = "addToDefaultView";

		// Token: 0x0401B21F RID: 111135
		private const string FIELD_ENFORCEUNIQUE_KEY = "enforceUnique";

		// Token: 0x0401B220 RID: 111136
		private const string DELETE_FIELD_NAME_KEY = "displayName";

		// Token: 0x0401B221 RID: 111137
		private const string FIELD_FORMATTER_JSON_KEY = "formatterJSON";

		// Token: 0x0401B222 RID: 111138
		private const string FIELD_NAME_KEY = "name";

		// Token: 0x0401B223 RID: 111139
		private const string FIELD_SCHEMA_XML_KEY = "schemaXml";

		// Token: 0x0401B224 RID: 111140
		private const string VIEW_NAME_KEY = "name";

		// Token: 0x0401B225 RID: 111141
		private const string VIEW_FIELDS_KEY = "viewFields";

		// Token: 0x0401B226 RID: 111142
		private const string VIEW_QUERY_KEY = "query";

		// Token: 0x0401B227 RID: 111143
		private const string VIEW_ROW_LIMIT_KEY = "rowLimit";

		// Token: 0x0401B228 RID: 111144
		private const string VIEW_IS_PAGED_KEY = "isPaged";

		// Token: 0x0401B229 RID: 111145
		private const string VIEW_MAKE_DEFAULT_KEY = "makeDefault";

		// Token: 0x0401B22A RID: 111146
		private const string VIEW_SCOPE_KEY = "scope";

		// Token: 0x0401B22B RID: 111147
		private const string VIEW_DISPLAY_NAME_KEY = "displayName";

		// Token: 0x0401B22C RID: 111148
		private const string CLIENT_SIDE_COMPONENT_PROPERTIES_KEY = "clientSideComponentProperties";

		// Token: 0x0401B22D RID: 111149
		private const string CLIENT_SIDE_COMPONENT_ID_KEY = "clientSideComponentId";

		// Token: 0x0401B22E RID: 111150
		private const string SPFX_EXTENSION_TITLE_KEY = "title";

		// Token: 0x0401B22F RID: 111151
		private const string SPFX_EXTENSION_LOCATION_KEY = "location";

		// Token: 0x0401B230 RID: 111152
		private const string FIELD_SCHEMA_XML_NAME_KEY = "Name";

		// Token: 0x0401B231 RID: 111153
		private ScriptAction _action;

		// Token: 0x0401B232 RID: 111154
		protected SPList _listContext;

		// Token: 0x0401B233 RID: 111155
		protected readonly ISet<SPListTemplateType> _allowedListTemplateTypes = new HashSet<SPListTemplateType>();

		// Token: 0x0401B234 RID: 111156
		private static readonly Guid AllowAssociateFieldCustomizerActionKillSwitch = new Guid("40086834-83e6-4fe2-a1f1-423ad6e570fe");

		// Token: 0x0401B235 RID: 111157
		private static readonly Guid AllowAssociateListViewCommandSetActionKillSwitch = new Guid("117219e7-776d-47a9-94f1-70abeb782002");

		// Token: 0x0401B236 RID: 111158
		private static readonly Guid EnableContentTypesKillSwitch = new Guid("0b25eb45-a5e0-44a3-9aba-e8decce9be02");
	}
}
