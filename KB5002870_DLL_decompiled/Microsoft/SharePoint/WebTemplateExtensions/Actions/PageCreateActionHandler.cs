using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal.SitePages;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class PageCreateActionHandler : BaseActionHandler
{
	private const string SET_AS_HOME_PAGE_FIELD_NAME = "setAsHomePage";

	private const string FILE_NAME_KEY = "fileName";

	public override string Verb => "createPage";

	public override bool IsWebReusable => false;

	public PageCreateActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		if (!TryToObject<string>(SafelyGetToken(action, "fileName"), out var objectOfDesiredType) || objectOfDesiredType == null)
		{
			objectOfDesiredType = string.Empty;
		}
		string text = LocalizedString("WebTemplateExtensionsFeature_Desc_PageCreate", objectOfDesiredType);
		return new string[1] { text };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		return new StageExecutionOutcome[1] { onExecuteInternal(web, action, binaryDataDict) };
	}

	private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Invalid comparison between Unknown and I4
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PageCreateActionHandler.onExecute", TaggingUtilities.ReserveTag(24262405u), TaggingUtilities.ReserveTag(24262406u), TaggingUtilities.ReserveTag(24262407u));
		JToken val = SafelyGetToken(action, "fileName");
		if (val == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179166u), "Missing argument fileName");
			return CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
		}
		if (!TryToObject<string>(val, out var objectOfDesiredType) || objectOfDesiredType == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179167u), "Incorrect type fileName");
			return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
		}
		if (web == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24262409u), "PageCreateActionHandler.onExecute: Web was null");
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
		JToken val2 = action.additionalData["pageData"];
		if (val2 == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24262410u), "PageCreateActionHandler.onExecute: pageData missing");
			return CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
		}
		string stringParameter;
		string parameter;
		string parameter2;
		string parameter3;
		try
		{
			stringParameter = GetStringParameter("Title", val2);
			parameter = GetParameter<string>("BannerImageUrl", val2);
			parameter2 = GetParameter<string>("CanvasContent1", val2);
			parameter3 = GetParameter<string>("LayoutWebpartsContent", val2);
		}
		catch (ActionArgumentException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24262411u), ex);
			return ex.Outcome;
		}
		SPList clientRenderedSitePagesLibrary = null;
		bool flag = false;
		try
		{
			clientRenderedSitePagesLibrary = web.Lists.EnsureClientRenderedSitePagesLibrary();
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24262413u), ex2);
			flag = true;
		}
		if (flag)
		{
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
		SPFile sPFile = AddPageFile(clientRenderedSitePagesLibrary, objectOfDesiredType, sPReliabilityMonitor);
		if (sPFile == null)
		{
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
		sPFile.Item[SPBuiltInFieldId.ContentTypeId] = SitePagesFeatureReceiver.SitePageContentTypeId;
		sPFile.Item["ClientSideApplicationId"] = FeatureIds.SitePages;
		sPFile.Item["PageLayoutType"] = "Article";
		sPFile.Item[SPBuiltInFieldId.Title] = stringParameter;
		sPFile.Item["BannerImageUrl"] = parameter;
		if (!string.IsNullOrEmpty(parameter3))
		{
			sPFile.Item["LayoutWebpartsContent"] = ContentSerializer.ToHtmlV1(parameter3);
		}
		try
		{
			if (string.IsNullOrEmpty(parameter2))
			{
				sPFile.Item["CanvasContent1"] = "<div></div>";
			}
			else
			{
				sPFile.Item["CanvasContent1"] = ContentSerializer.ToHtmlV1(parameter2);
			}
			sPFile.Item.Update();
			sPFile.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
		}
		catch (Exception ex3)
		{
			flag = true;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24262414u), ex3);
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
		if (action.additionalData.TryGetValue("setAsHomePage", out var value) && value != null && (int)value.Type == 9 && value.ToObject<bool>())
		{
			SetHomePage(objectOfDesiredType, web);
		}
		sPReliabilityMonitor.Success();
		return CommonOutcomes(PrefabOutcomes.SUCCESS);
	}

	private SPFile AddPageFile(SPList clientRenderedSitePagesLibrary, string pageName, SPReliabilityMonitor monitor)
	{
		SPFileCollectionAddParameters sPFileCollectionAddParameters = new SPFileCollectionAddParameters();
		sPFileCollectionAddParameters.AutoCheckoutOnInvalidData = true;
		sPFileCollectionAddParameters.CheckRequiredFields = true;
		sPFileCollectionAddParameters.Overwrite = false;
		sPFileCollectionAddParameters.ForceRequiredCheckout = true;
		SPFileCollectionAddParameters parameters = sPFileCollectionAddParameters;
		string path = SPUrlUtility.CombineUrl(clientRenderedSitePagesLibrary.RootFolder.ServerRelativeUrl, pageName);
		SPFile sPFile = null;
		try
		{
			sPFile = clientRenderedSitePagesLibrary.RootFolder.Files.Add(SPResourcePath.FromDecodedUrl(path), SitePageGlobals.GetDefaultPageMarkupAsBytes(), parameters);
			sPFile = SitePageGlobals.EnsureSitePageContentType(sPFile, SitePagesFeatureReceiver.SitePageContentTypeId);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24262415u), ex);
		}
		return sPFile;
	}

	private void SetHomePage(string fileName, SPWeb web)
	{
		SPFolder rootFolder = web.RootFolder;
		rootFolder.WelcomePage = SPUrlUtility.CombineUrl("SitePages", fileName);
		rootFolder.Update();
	}
}
