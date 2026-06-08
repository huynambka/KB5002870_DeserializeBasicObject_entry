using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions;

internal class ProgressWriter : IProgressWriter
{
	internal enum ItemType
	{
		StandardItem,
		StagesDataItem
	}

	[DataContract]
	internal class ProgressWriterSerializationRoot
	{
		[DataMember]
		internal ProgressWriterSerializationRecipe[] recipes;

		internal ProgressWriterSerializationRoot(ProgressWriterSerializationRecipe[] recipes)
		{
			this.recipes = recipes;
		}
	}

	[DataContract]
	internal class ProgressWriterSerializationRecipe
	{
		[DataMember]
		private ProgressWriterSerializationAction[] actions;

		[DataMember]
		private Guid recipeGuid;

		[DataMember]
		private string recipeName;

		internal ProgressWriterSerializationRecipe(ProgressWriterSerializationAction[] actions, Guid recipeGuid, string recipeName)
		{
			this.actions = actions;
			this.recipeGuid = recipeGuid;
			this.recipeName = recipeName;
		}
	}

	[DataContract]
	internal class ProgressWriterSerializationAction
	{
		[DataMember]
		private string[] stages;

		internal ProgressWriterSerializationAction(string[] stages)
		{
			this.stages = stages;
		}
	}

	private const string ProgressListUrlSuffix = "_catalogs/wte";

	private const string ImplicitRunName = "wteImplicit";

	private static readonly Guid OrdinalStageIndexFieldGuid = new Guid("{eb9e3331-2d8d-40e1-a8b5-5f0c9d8b85e3}");

	private static readonly Guid ActionIndexFieldGuid = new Guid("{4d25e555-4a43-4de7-aab3-b360aca6e410}");

	private static readonly Guid StageIndexFieldGuid = new Guid("{419ae8e4-24bb-4f54-8f1f-c3af4bd58bde}");

	private static readonly Guid RecipeIndexFieldGuid = new Guid("{298c4c38-1aa1-42c4-88bc-1c87db0a37f1}");

	private static readonly Guid RecipeTitleFieldGuid = new Guid("{3b9c6837-4bfc-4765-bcaf-72a52ff4d7e4}");

	private static readonly Guid RecipeGuidFieldGuid = new Guid("{0917b78e-ba42-4056-8eb8-408526a42af9}");

	private static readonly Guid StageTitleFieldGuid = new Guid("{f606949a-f938-4111-8372-160a1ad3b7b2}");

	private static readonly Guid OutcomeCodeFieldGuid = new Guid("{c9f176cf-7f46-4885-a4f8-1a79a86a5dad}");

	private static readonly Guid OutcomeTextFieldGuid = new Guid("{54d0078c-1561-4a38-8594-8f717def8614}");

	private static readonly Guid ItemTypeFieldGuid = new Guid("{ecde9cb7-82e6-4810-a6ab-eb7ca882112b}");

	private static readonly Guid StagesDataFieldGuid = new Guid("{d5263e2d-83fa-42db-bc2b-fe78a2cced81}");

	private static readonly Guid SiteDesignTitleFieldGuid = new Guid("{50d7b6bb-055e-40f4-990d-33bf5fcd3dfe}");

	private static readonly Guid SiteDesignVersionFieldGuid = new Guid("{11094ab4-6033-4c28-b23b-be4d4d267a23}");

	private static readonly Guid SiteDesignIdFieldGuid = new Guid("{e47ffad5-71a9-4e55-a46c-ef86c7e6c08c}");

	private string _runName;

	private SPList _progressList;

	private SPWeb _web;

	private string _serverRelativeFolderUrl;

	private bool _folderSetupSucceeded;

	private List<SiteScriptActionResult> _actionResults;

	private static readonly Guid ActionResultKillSwitchGuid = new Guid("5ffcb9f4-ea87-4a42-8046-0b594e1a742f");

	public IReadOnlyList<SiteScriptActionResult> ActionResults => _actionResults.AsReadOnly();

	public ProgressWriter(SPWeb web)
	{
		_web = web;
		_actionResults = new List<SiteScriptActionResult>();
	}

	public void WriteStages(SiteDesign siteDesign)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.ProgressWriter.WriteStages", TaggingUtilities.ReserveTag(23368071u), TaggingUtilities.ReserveTag(23368072u), TaggingUtilities.ReserveTag(23368073u));
		try
		{
			string strUrl = SPUrlUtility.CombineUrl(_web.ServerRelativeUrl, "_catalogs/wte");
			_progressList = _web.GetList(strUrl);
			if (_progressList != null)
			{
				_runName = "wteImplicit";
				SPListItem sPListItem;
				try
				{
					sPListItem = _progressList.Items.Add(_progressList.RootFolder.ServerRelativeUrl, SPFileSystemObjectType.Folder, _runName);
					sPListItem.Update();
				}
				catch (Exception ex)
				{
					if (ex.HResult != -2130245363)
					{
						throw;
					}
					_runName = Guid.NewGuid().ToString();
					sPListItem = _progressList.Items.Add(_progressList.RootFolder.ServerRelativeUrl, SPFileSystemObjectType.Folder, _runName);
					sPListItem.Update();
				}
				_serverRelativeFolderUrl = SPUrlUtility.CombineUrl(_web.ServerRelativeUrl, sPListItem.Url);
				SPListItem sPListItem2 = _progressList.Items.Add(_serverRelativeFolderUrl, SPFileSystemObjectType.File);
				sPListItem2[StagesDataFieldGuid] = GetStagesStringJSON(siteDesign.scripts);
				sPListItem2[ItemTypeFieldGuid] = 1;
				sPListItem2[SiteDesignVersionFieldGuid] = siteDesign.metadata.Version;
				sPListItem2[SiteDesignTitleFieldGuid] = siteDesign.metadata.Title;
				sPListItem2[SiteDesignIdFieldGuid] = siteDesign.metadata.Id;
				sPListItem2.Update();
				_folderSetupSucceeded = true;
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23368074u), "WebTemplateExtensions.ProgressMonitor.WriteStages: Could not load progress list");
			}
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23368075u), ex2);
		}
	}

	public void WriteProgress(SiteScript recipe, int recipeIndex, int actionIndex, int stageIndex, int ordinalStageIndex, StageExecutionOutcome outcome)
	{
		if (!_folderSetupSucceeded)
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.ProgressWriter.WriteProgress", TaggingUtilities.ReserveTag(23368076u), TaggingUtilities.ReserveTag(23368077u), TaggingUtilities.ReserveTag(23368078u));
		try
		{
			if (!SPKillSwitch.IsActivated(ActionResultKillSwitchGuid, "1/24/2018", "ActionResultKillSwitch"))
			{
				SiteScriptActionResult siteScriptActionResult = new SiteScriptActionResult();
				siteScriptActionResult.Title = recipe.actions[actionIndex].stages.ElementAt(stageIndex);
				siteScriptActionResult.OutcomeText = outcome.Text;
				siteScriptActionResult.Outcome = (SiteScriptActionOutcome)outcome.Outcome;
				_actionResults.Add(siteScriptActionResult);
			}
			SPListItem sPListItem = _progressList.Items.Add(_serverRelativeFolderUrl, SPFileSystemObjectType.File);
			sPListItem[OrdinalStageIndexFieldGuid] = ordinalStageIndex;
			sPListItem[ActionIndexFieldGuid] = actionIndex;
			sPListItem[StageIndexFieldGuid] = stageIndex;
			sPListItem[RecipeIndexFieldGuid] = recipeIndex;
			sPListItem[RecipeTitleFieldGuid] = recipe.metadata.Title;
			sPListItem[RecipeGuidFieldGuid] = recipe.metadata.Id;
			sPListItem[StageTitleFieldGuid] = recipe.actions[actionIndex].stages.ElementAt(stageIndex);
			sPListItem[OutcomeCodeFieldGuid] = (int)outcome.Outcome;
			sPListItem[OutcomeTextFieldGuid] = outcome.Text;
			sPListItem[ItemTypeFieldGuid] = 0;
			sPListItem.Update();
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23368079u), ex);
		}
	}

	internal static string GetStagesStringJSON(IEnumerable<SiteScript> recipes)
	{
		List<ProgressWriterSerializationRecipe> list = new List<ProgressWriterSerializationRecipe>();
		foreach (SiteScript recipe in recipes)
		{
			List<ProgressWriterSerializationAction> list2 = new List<ProgressWriterSerializationAction>();
			for (int i = 0; i < recipe.actions.Count; i++)
			{
				list2.Add(new ProgressWriterSerializationAction(recipe.actions[i].stages.ToArray()));
			}
			ProgressWriterSerializationRecipe item = new ProgressWriterSerializationRecipe(Enumerable.ToArray(list2), recipe.metadata.Id, recipe.metadata.Title);
			list.Add(item);
		}
		ProgressWriterSerializationRoot graph = new ProgressWriterSerializationRoot(list.ToArray());
		MemoryStream memoryStream = new MemoryStream();
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(ProgressWriterSerializationRoot));
		dataContractJsonSerializer.WriteObject(memoryStream, graph);
		byte[] array = memoryStream.ToArray();
		memoryStream.Close();
		return Encoding.UTF8.GetString(array, 0, array.Length);
	}
}
