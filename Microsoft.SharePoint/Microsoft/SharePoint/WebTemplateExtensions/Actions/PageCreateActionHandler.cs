using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal.SitePages;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038F0 RID: 14576
	internal class PageCreateActionHandler : BaseActionHandler
	{
		// Token: 0x06021C17 RID: 138263 RVA: 0x00BC596F File Offset: 0x00BC3B6F
		public PageCreateActionHandler(ActionHandlerParameters parameters)
			: base(parameters)
		{
		}

		// Token: 0x1700A984 RID: 43396
		// (get) Token: 0x06021C18 RID: 138264 RVA: 0x00BC5978 File Offset: 0x00BC3B78
		public override string Verb
		{
			get
			{
				return "createPage";
			}
		}

		// Token: 0x1700A985 RID: 43397
		// (get) Token: 0x06021C19 RID: 138265 RVA: 0x00BC597F File Offset: 0x00BC3B7F
		public override bool IsWebReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06021C1A RID: 138266 RVA: 0x00BC5984 File Offset: 0x00BC3B84
		public override ICollection<string> GetStages(ScriptAction action)
		{
			string empty;
			if (!base.TryToObject<string>(base.SafelyGetToken(action, "fileName"), out empty) || empty == null)
			{
				empty = string.Empty;
			}
			string text = this.LocalizedString("WebTemplateExtensionsFeature_Desc_PageCreate", new object[] { empty });
			return new string[] { text };
		}

		// Token: 0x06021C1B RID: 138267 RVA: 0x00BC59D4 File Offset: 0x00BC3BD4
		protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			return new StageExecutionOutcome[] { this.onExecuteInternal(web, action, binaryDataDict) };
		}

		// Token: 0x06021C1C RID: 138268 RVA: 0x00BC59F8 File Offset: 0x00BC3BF8
		private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
		{
			StageExecutionOutcome stageExecutionOutcome;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("PageCreateActionHandler.onExecute", TaggingUtilities.ReserveTag(24262405U), TaggingUtilities.ReserveTag(24262406U), TaggingUtilities.ReserveTag(24262407U), SPLogType.Engagement, null))
			{
				JToken jtoken = base.SafelyGetToken(action, "fileName");
				string text;
				if (jtoken == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179166U), "Missing argument fileName", null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
				}
				else if (!base.TryToObject<string>(jtoken, out text) || text == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179167U), "Incorrect type fileName", null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
				}
				else if (web == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24262409U), "PageCreateActionHandler.onExecute: Web was null", null);
					stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
				}
				else
				{
					JToken jtoken2 = action.additionalData["pageData"];
					if (jtoken2 == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24262410U), "PageCreateActionHandler.onExecute: pageData missing", null);
						stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
					}
					else
					{
						string stringParameter;
						string parameter;
						string parameter2;
						string parameter3;
						try
						{
							stringParameter = base.GetStringParameter("Title", jtoken2, false, false);
							parameter = base.GetParameter<string>("BannerImageUrl", jtoken2, true);
							parameter2 = base.GetParameter<string>("CanvasContent1", jtoken2, true);
							parameter3 = base.GetParameter<string>("LayoutWebpartsContent", jtoken2, true);
						}
						catch (ActionArgumentException ex)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24262411U), ex, null);
							return ex.Outcome;
						}
						SPList splist = null;
						bool flag = false;
						try
						{
							splist = web.Lists.EnsureClientRenderedSitePagesLibrary();
						}
						catch (Exception ex2)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24262413U), ex2, null);
							flag = true;
						}
						if (flag)
						{
							stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
						}
						else
						{
							SPFile spfile = this.AddPageFile(splist, text, spreliabilityMonitor);
							if (spfile == null)
							{
								stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
							}
							else
							{
								spfile.Item[SPBuiltInFieldId.ContentTypeId] = SitePagesFeatureReceiver.SitePageContentTypeId;
								spfile.Item["ClientSideApplicationId"] = FeatureIds.SitePages;
								spfile.Item["PageLayoutType"] = "Article";
								spfile.Item[SPBuiltInFieldId.Title] = stringParameter;
								spfile.Item["BannerImageUrl"] = parameter;
								if (!string.IsNullOrEmpty(parameter3))
								{
									spfile.Item["LayoutWebpartsContent"] = ContentSerializer.ToHtmlV1(parameter3);
								}
								try
								{
									if (string.IsNullOrEmpty(parameter2))
									{
										spfile.Item["CanvasContent1"] = "<div></div>";
									}
									else
									{
										spfile.Item["CanvasContent1"] = ContentSerializer.ToHtmlV1(parameter2);
									}
									spfile.Item.Update();
									spfile.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
								}
								catch (Exception ex3)
								{
									flag = true;
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24262414U), ex3, null);
									return this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.UNEXPECTED);
								}
								JToken jtoken3;
								if (action.additionalData.TryGetValue("setAsHomePage", out jtoken3) && jtoken3 != null && jtoken3.Type == JTokenType.Boolean && jtoken3.ToObject<bool>())
								{
									this.SetHomePage(text, web);
								}
								spreliabilityMonitor.Success(null);
								stageExecutionOutcome = this.CommonOutcomes(BaseActionHandler.PrefabOutcomes.SUCCESS);
							}
						}
					}
				}
			}
			return stageExecutionOutcome;
		}

		// Token: 0x06021C1D RID: 138269 RVA: 0x00BC5D78 File Offset: 0x00BC3F78
		private SPFile AddPageFile(SPList clientRenderedSitePagesLibrary, string pageName, SPReliabilityMonitor monitor)
		{
			SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters
			{
				AutoCheckoutOnInvalidData = true,
				CheckRequiredFields = true,
				Overwrite = false,
				ForceRequiredCheckout = true
			};
			string text = SPUrlUtility.CombineUrl(clientRenderedSitePagesLibrary.RootFolder.ServerRelativeUrl, pageName);
			SPFile spfile = null;
			try
			{
				spfile = clientRenderedSitePagesLibrary.RootFolder.Files.Add(SPResourcePath.FromDecodedUrl(text), SitePageGlobals.GetDefaultPageMarkupAsBytes(), spfileCollectionAddParameters);
				spfile = SitePageGlobals.EnsureSitePageContentType(spfile, SitePagesFeatureReceiver.SitePageContentTypeId);
			}
			catch (Exception ex)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24262415U), ex, null);
			}
			return spfile;
		}

		// Token: 0x06021C1E RID: 138270 RVA: 0x00BC5E14 File Offset: 0x00BC4014
		private void SetHomePage(string fileName, SPWeb web)
		{
			SPFolder rootFolder = web.RootFolder;
			rootFolder.WelcomePage = SPUrlUtility.CombineUrl("SitePages", fileName);
			rootFolder.Update();
		}

		// Token: 0x0401B23D RID: 111165
		private const string SET_AS_HOME_PAGE_FIELD_NAME = "setAsHomePage";

		// Token: 0x0401B23E RID: 111166
		private const string FILE_NAME_KEY = "fileName";
	}
}
