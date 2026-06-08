using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions
{
	// Token: 0x020038FC RID: 14588
	internal class ProgressWriter : IProgressWriter
	{
		// Token: 0x06021C50 RID: 138320 RVA: 0x00BC70CF File Offset: 0x00BC52CF
		public ProgressWriter(SPWeb web)
		{
			this._web = web;
			this._actionResults = new List<SiteScriptActionResult>();
		}

		// Token: 0x06021C51 RID: 138321 RVA: 0x00BC70EC File Offset: 0x00BC52EC
		public void WriteStages(SiteDesign siteDesign)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.ProgressWriter.WriteStages", TaggingUtilities.ReserveTag(23368071U), TaggingUtilities.ReserveTag(23368072U), TaggingUtilities.ReserveTag(23368073U), SPLogType.Engagement, null))
			{
				try
				{
					string text = SPUrlUtility.CombineUrl(this._web.ServerRelativeUrl, "_catalogs/wte");
					this._progressList = this._web.GetList(text);
					if (this._progressList != null)
					{
						this._runName = "wteImplicit";
						SPListItem splistItem;
						try
						{
							splistItem = this._progressList.Items.Add(this._progressList.RootFolder.ServerRelativeUrl, SPFileSystemObjectType.Folder, this._runName);
							splistItem.Update();
						}
						catch (Exception ex)
						{
							if (ex.HResult != -2130245363)
							{
								throw;
							}
							this._runName = Guid.NewGuid().ToString();
							splistItem = this._progressList.Items.Add(this._progressList.RootFolder.ServerRelativeUrl, SPFileSystemObjectType.Folder, this._runName);
							splistItem.Update();
						}
						this._serverRelativeFolderUrl = SPUrlUtility.CombineUrl(this._web.ServerRelativeUrl, splistItem.Url);
						SPListItem splistItem2 = this._progressList.Items.Add(this._serverRelativeFolderUrl, SPFileSystemObjectType.File);
						splistItem2[ProgressWriter.StagesDataFieldGuid] = ProgressWriter.GetStagesStringJSON(siteDesign.scripts);
						splistItem2[ProgressWriter.ItemTypeFieldGuid] = 1;
						splistItem2[ProgressWriter.SiteDesignVersionFieldGuid] = siteDesign.metadata.Version;
						splistItem2[ProgressWriter.SiteDesignTitleFieldGuid] = siteDesign.metadata.Title;
						splistItem2[ProgressWriter.SiteDesignIdFieldGuid] = siteDesign.metadata.Id;
						splistItem2.Update();
						this._folderSetupSucceeded = true;
						spreliabilityMonitor.Success(null);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23368074U), "WebTemplateExtensions.ProgressMonitor.WriteStages: Could not load progress list", null);
					}
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23368075U), ex2, null);
				}
			}
		}

		// Token: 0x1700A993 RID: 43411
		// (get) Token: 0x06021C52 RID: 138322 RVA: 0x00BC733C File Offset: 0x00BC553C
		public IReadOnlyList<SiteScriptActionResult> ActionResults
		{
			get
			{
				return this._actionResults.AsReadOnly();
			}
		}

		// Token: 0x06021C53 RID: 138323 RVA: 0x00BC734C File Offset: 0x00BC554C
		public void WriteProgress(SiteScript recipe, int recipeIndex, int actionIndex, int stageIndex, int ordinalStageIndex, StageExecutionOutcome outcome)
		{
			if (this._folderSetupSucceeded)
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.ProgressWriter.WriteProgress", TaggingUtilities.ReserveTag(23368076U), TaggingUtilities.ReserveTag(23368077U), TaggingUtilities.ReserveTag(23368078U), SPLogType.Engagement, null))
				{
					try
					{
						if (!SPKillSwitch.IsActivated(ProgressWriter.ActionResultKillSwitchGuid, "1/24/2018", "ActionResultKillSwitch"))
						{
							SiteScriptActionResult siteScriptActionResult = new SiteScriptActionResult();
							siteScriptActionResult.Title = recipe.actions[actionIndex].stages.ElementAt<string>(stageIndex);
							siteScriptActionResult.OutcomeText = outcome.Text;
							siteScriptActionResult.Outcome = (SiteScriptActionOutcome)((long)outcome.Outcome);
							this._actionResults.Add(siteScriptActionResult);
						}
						SPListItem splistItem = this._progressList.Items.Add(this._serverRelativeFolderUrl, SPFileSystemObjectType.File);
						splistItem[ProgressWriter.OrdinalStageIndexFieldGuid] = ordinalStageIndex;
						splistItem[ProgressWriter.ActionIndexFieldGuid] = actionIndex;
						splistItem[ProgressWriter.StageIndexFieldGuid] = stageIndex;
						splistItem[ProgressWriter.RecipeIndexFieldGuid] = recipeIndex;
						splistItem[ProgressWriter.RecipeTitleFieldGuid] = recipe.metadata.Title;
						splistItem[ProgressWriter.RecipeGuidFieldGuid] = recipe.metadata.Id;
						splistItem[ProgressWriter.StageTitleFieldGuid] = recipe.actions[actionIndex].stages.ElementAt<string>(stageIndex);
						splistItem[ProgressWriter.OutcomeCodeFieldGuid] = (int)outcome.Outcome;
						splistItem[ProgressWriter.OutcomeTextFieldGuid] = outcome.Text;
						splistItem[ProgressWriter.ItemTypeFieldGuid] = 0;
						splistItem.Update();
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23368079U), ex, null);
					}
				}
			}
		}

		// Token: 0x06021C54 RID: 138324 RVA: 0x00BC7540 File Offset: 0x00BC5740
		internal static string GetStagesStringJSON(IEnumerable<SiteScript> recipes)
		{
			List<ProgressWriter.ProgressWriterSerializationRecipe> list = new List<ProgressWriter.ProgressWriterSerializationRecipe>();
			foreach (SiteScript siteScript in recipes)
			{
				List<ProgressWriter.ProgressWriterSerializationAction> list2 = new List<ProgressWriter.ProgressWriterSerializationAction>();
				for (int i = 0; i < siteScript.actions.Count; i++)
				{
					list2.Add(new ProgressWriter.ProgressWriterSerializationAction(siteScript.actions[i].stages.ToArray<string>()));
				}
				ProgressWriter.ProgressWriterSerializationRecipe progressWriterSerializationRecipe = new ProgressWriter.ProgressWriterSerializationRecipe(list2.ToArray<ProgressWriter.ProgressWriterSerializationAction>(), siteScript.metadata.Id, siteScript.metadata.Title);
				list.Add(progressWriterSerializationRecipe);
			}
			ProgressWriter.ProgressWriterSerializationRoot progressWriterSerializationRoot = new ProgressWriter.ProgressWriterSerializationRoot(list.ToArray());
			MemoryStream memoryStream = new MemoryStream();
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(ProgressWriter.ProgressWriterSerializationRoot));
			dataContractJsonSerializer.WriteObject(memoryStream, progressWriterSerializationRoot);
			byte[] array = memoryStream.ToArray();
			memoryStream.Close();
			return Encoding.UTF8.GetString(array, 0, array.Length);
		}

		// Token: 0x0401B257 RID: 111191
		private const string ProgressListUrlSuffix = "_catalogs/wte";

		// Token: 0x0401B258 RID: 111192
		private const string ImplicitRunName = "wteImplicit";

		// Token: 0x0401B259 RID: 111193
		private static readonly Guid OrdinalStageIndexFieldGuid = new Guid("{eb9e3331-2d8d-40e1-a8b5-5f0c9d8b85e3}");

		// Token: 0x0401B25A RID: 111194
		private static readonly Guid ActionIndexFieldGuid = new Guid("{4d25e555-4a43-4de7-aab3-b360aca6e410}");

		// Token: 0x0401B25B RID: 111195
		private static readonly Guid StageIndexFieldGuid = new Guid("{419ae8e4-24bb-4f54-8f1f-c3af4bd58bde}");

		// Token: 0x0401B25C RID: 111196
		private static readonly Guid RecipeIndexFieldGuid = new Guid("{298c4c38-1aa1-42c4-88bc-1c87db0a37f1}");

		// Token: 0x0401B25D RID: 111197
		private static readonly Guid RecipeTitleFieldGuid = new Guid("{3b9c6837-4bfc-4765-bcaf-72a52ff4d7e4}");

		// Token: 0x0401B25E RID: 111198
		private static readonly Guid RecipeGuidFieldGuid = new Guid("{0917b78e-ba42-4056-8eb8-408526a42af9}");

		// Token: 0x0401B25F RID: 111199
		private static readonly Guid StageTitleFieldGuid = new Guid("{f606949a-f938-4111-8372-160a1ad3b7b2}");

		// Token: 0x0401B260 RID: 111200
		private static readonly Guid OutcomeCodeFieldGuid = new Guid("{c9f176cf-7f46-4885-a4f8-1a79a86a5dad}");

		// Token: 0x0401B261 RID: 111201
		private static readonly Guid OutcomeTextFieldGuid = new Guid("{54d0078c-1561-4a38-8594-8f717def8614}");

		// Token: 0x0401B262 RID: 111202
		private static readonly Guid ItemTypeFieldGuid = new Guid("{ecde9cb7-82e6-4810-a6ab-eb7ca882112b}");

		// Token: 0x0401B263 RID: 111203
		private static readonly Guid StagesDataFieldGuid = new Guid("{d5263e2d-83fa-42db-bc2b-fe78a2cced81}");

		// Token: 0x0401B264 RID: 111204
		private static readonly Guid SiteDesignTitleFieldGuid = new Guid("{50d7b6bb-055e-40f4-990d-33bf5fcd3dfe}");

		// Token: 0x0401B265 RID: 111205
		private static readonly Guid SiteDesignVersionFieldGuid = new Guid("{11094ab4-6033-4c28-b23b-be4d4d267a23}");

		// Token: 0x0401B266 RID: 111206
		private static readonly Guid SiteDesignIdFieldGuid = new Guid("{e47ffad5-71a9-4e55-a46c-ef86c7e6c08c}");

		// Token: 0x0401B267 RID: 111207
		private string _runName;

		// Token: 0x0401B268 RID: 111208
		private SPList _progressList;

		// Token: 0x0401B269 RID: 111209
		private SPWeb _web;

		// Token: 0x0401B26A RID: 111210
		private string _serverRelativeFolderUrl;

		// Token: 0x0401B26B RID: 111211
		private bool _folderSetupSucceeded;

		// Token: 0x0401B26C RID: 111212
		private List<SiteScriptActionResult> _actionResults;

		// Token: 0x0401B26D RID: 111213
		private static readonly Guid ActionResultKillSwitchGuid = new Guid("5ffcb9f4-ea87-4a42-8046-0b594e1a742f");

		// Token: 0x020038FD RID: 14589
		internal enum ItemType
		{
			// Token: 0x0401B26F RID: 111215
			StandardItem,
			// Token: 0x0401B270 RID: 111216
			StagesDataItem
		}

		// Token: 0x020038FE RID: 14590
		[DataContract]
		internal class ProgressWriterSerializationRoot
		{
			// Token: 0x06021C56 RID: 138326 RVA: 0x00BC7736 File Offset: 0x00BC5936
			internal ProgressWriterSerializationRoot(ProgressWriter.ProgressWriterSerializationRecipe[] recipes)
			{
				this.recipes = recipes;
			}

			// Token: 0x0401B271 RID: 111217
			[DataMember]
			internal ProgressWriter.ProgressWriterSerializationRecipe[] recipes;
		}

		// Token: 0x020038FF RID: 14591
		[DataContract]
		internal class ProgressWriterSerializationRecipe
		{
			// Token: 0x06021C57 RID: 138327 RVA: 0x00BC7745 File Offset: 0x00BC5945
			internal ProgressWriterSerializationRecipe(ProgressWriter.ProgressWriterSerializationAction[] actions, Guid recipeGuid, string recipeName)
			{
				this.actions = actions;
				this.recipeGuid = recipeGuid;
				this.recipeName = recipeName;
			}

			// Token: 0x0401B272 RID: 111218
			[DataMember]
			private ProgressWriter.ProgressWriterSerializationAction[] actions;

			// Token: 0x0401B273 RID: 111219
			[DataMember]
			private Guid recipeGuid;

			// Token: 0x0401B274 RID: 111220
			[DataMember]
			private string recipeName;
		}

		// Token: 0x02003900 RID: 14592
		[DataContract]
		internal class ProgressWriterSerializationAction
		{
			// Token: 0x06021C58 RID: 138328 RVA: 0x00BC7762 File Offset: 0x00BC5962
			internal ProgressWriterSerializationAction(string[] stages)
			{
				this.stages = stages;
			}

			// Token: 0x0401B275 RID: 111221
			[DataMember]
			private string[] stages;
		}
	}
}
