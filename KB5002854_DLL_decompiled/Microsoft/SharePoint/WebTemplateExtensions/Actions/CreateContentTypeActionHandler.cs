using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class CreateContentTypeActionHandler : BaseActionHandler
{
	private const string ContentTypeNameKey = "name";

	private const string ContentTypeDescriptionKey = "description";

	private const string ContentTypeParentNameKey = "parentName";

	private const string ContentTypeParentIdKey = "parentId";

	private const string ContentTypeIdKey = "id";

	private const string ContentTypeHiddenKey = "hidden";

	private const string SubactionsKey = "subactions";

	private const string JTokenVerbKey = "verb";

	private const string AddSiteColumnKey = "addSiteColumn";

	private const string RemoveSiteColumnKey = "removeSiteColumn";

	private const string SiteColumnInternalNameKey = "internalName";

	public override string Verb => "createContentType";

	public override bool IsWebReusable => true;

	public CreateContentTypeActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		TryToObject<string>(SafelyGetToken(action, "name"), out var objectOfDesiredType);
		string item = LocalizedString("WebTemplateExtensionsFeature_Desc_CreateContentType", objectOfDesiredType ?? string.Empty);
		List<string> list = new List<string>();
		list.Add(item);
		JToken val = SafelyGetToken(action, "subactions");
		if (val == null)
		{
			return list;
		}
		foreach (JToken item2 in (IEnumerable<JToken>)val)
		{
			if (TryToObject<string>(item2[(object)"verb"], out var objectOfDesiredType2))
			{
				string localizedStageName = GetLocalizedStageName(item2, objectOfDesiredType2);
				if (localizedStageName != null)
				{
					list.Add(localizedStageName);
				}
			}
		}
		return list;
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		using SPReliabilityMonitor actionMonitor = new SPReliabilityMonitor("CreateContentTypeActionHandler.onExecute", TaggingUtilities.ReserveTag(36446355u), TaggingUtilities.ReserveTag(36446356u), TaggingUtilities.ReserveTag(36446357u), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_CreateContentTypeExecute);
		SPContentType contentType;
		yield return CreateOrUpdateContentType(web, action, out contentType);
		JToken subactions = SafelyGetToken(action, "subactions");
		if (subactions == null)
		{
			yield break;
		}
		IEnumerable<JToken> subactionTokens = ((IEnumerable<JToken>)subactions).Where((JToken subaction) => subaction[(object)"verb"] != null);
		foreach (JToken subactionToken in subactionTokens)
		{
			if (contentType == null)
			{
				yield return CommonOutcomes(PrefabOutcomes.NOOP);
				continue;
			}
			if (!TryToObject<string>(subactionToken[(object)"verb"], out var verb))
			{
				ULS.SendTraceTag(36446358u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CreateContentTypeActionHandler.onExecute: skipped over verb that is of the wrong type");
				continue;
			}
			switch (verb)
			{
			case "addSiteColumn":
				yield return AddSiteColumn(web, subactionToken, contentType);
				break;
			case "removeSiteColumn":
				yield return RemoveSiteColumn(web, subactionToken, contentType);
				break;
			default:
				ULS.SendTraceTag(36446359u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipped over unrecognized verb: {0}", verb);
				break;
			}
		}
		actionMonitor.Success();
	}

	private StageExecutionOutcome CreateOrUpdateContentType(SPWeb web, ScriptAction action, out SPContentType contentType)
	{
		contentType = null;
		bool flag = false;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateContentTypeActionHandler.EnsureContentType", TaggingUtilities.ReserveTag(36446360u), TaggingUtilities.ReserveTag(36446361u), TaggingUtilities.ReserveTag(36446362u), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_CreateContentTypeCreate);
		try
		{
			string stringParameter = GetStringParameter("name", action);
			bool parameter = GetParameter<bool>("hidden", action);
			GetOptionalParameter<string>("description", action, out var result);
			if (GetOptionalParameter<string>("id", action, out var result2))
			{
				SPContentTypeId sPContentTypeId = new SPContentTypeId(result2);
				contentType = web.ContentTypes[sPContentTypeId];
				if (contentType == null)
				{
					contentType = new SPContentType(sPContentTypeId, web.ContentTypes, stringParameter);
					web.ContentTypes.Add(contentType);
					flag = true;
				}
			}
			else
			{
				contentType = web.ContentTypes[stringParameter];
				if (contentType == null)
				{
					SPContentType sPContentType;
					if (GetOptionalParameter<string>("parentId", action, out var result3))
					{
						SPContentTypeId id = new SPContentTypeId(result3);
						sPContentType = web.ContentTypes[id];
					}
					else
					{
						if (!GetOptionalParameter<string>("parentName", action, out var result4))
						{
							return CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
						}
						sPContentType = web.ContentTypes[result4];
					}
					if (sPContentType == null)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36446363u), "Parent name not found");
						return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
					}
					contentType = new SPContentType(sPContentType, web.ContentTypes, stringParameter);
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
			if (result != null && contentType.Description != result)
			{
				contentType.Description = result;
				flag2 = true;
			}
			if (flag2)
			{
				contentType.Update();
			}
			sPReliabilityMonitor.Success();
			if (flag2 || flag)
			{
				return CommonOutcomes(PrefabOutcomes.SUCCESS);
			}
			return CommonOutcomes(PrefabOutcomes.NOOP);
		}
		catch (ActionArgumentException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36446364u), ex);
			return ex.Outcome;
		}
		catch (ArgumentException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36446365u), ex2);
			return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36446366u), ex3);
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
	}

	private StageExecutionOutcome AddSiteColumn(SPWeb web, JToken subaction, SPContentType contentType)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateContentTypeActionHandler.AddSiteColumn", TaggingUtilities.ReserveTag(36446367u), TaggingUtilities.ReserveTag(36446368u), TaggingUtilities.ReserveTag(36446369u), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_CreateContentTypeAddColumn);
		try
		{
			string stringParameter = GetStringParameter("internalName", subaction);
			SPField fieldByInternalName;
			try
			{
				fieldByInternalName = web.Fields.GetFieldByInternalName(stringParameter);
			}
			catch (ArgumentException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36446370u), ex);
				return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
			}
			SPFieldLink sPFieldLink = new SPFieldLink(fieldByInternalName);
			if (contentType.FieldLinks[sPFieldLink.Id] != null)
			{
				sPReliabilityMonitor.Success();
				return CommonOutcomes(PrefabOutcomes.NOOP);
			}
			contentType.FieldLinks.Add(sPFieldLink);
			contentType.Update(updateChildren: true);
			sPReliabilityMonitor.Success();
			return CommonOutcomes(PrefabOutcomes.SUCCESS);
		}
		catch (ActionArgumentException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36446371u), ex2);
			return ex2.Outcome;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36446400u), ex3);
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
	}

	private StageExecutionOutcome RemoveSiteColumn(SPWeb web, JToken subaction, SPContentType contentType)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateContentTypeActionHandler.RemoveSiteColumn", TaggingUtilities.ReserveTag(36446401u), TaggingUtilities.ReserveTag(36446402u), TaggingUtilities.ReserveTag(36446403u), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_CreateContentTypeRemoveColumn);
		try
		{
			string stringParameter = GetStringParameter("internalName", subaction);
			SPField fieldByInternalName;
			try
			{
				fieldByInternalName = web.Fields.GetFieldByInternalName(stringParameter);
			}
			catch (ArgumentException)
			{
				sPReliabilityMonitor.Success();
				return CommonOutcomes(PrefabOutcomes.NOOP);
			}
			SPFieldLink sPFieldLink = new SPFieldLink(fieldByInternalName);
			contentType.FieldLinks.Delete(sPFieldLink.Id);
			contentType.Update();
			sPReliabilityMonitor.Success();
			return CommonOutcomes(PrefabOutcomes.SUCCESS);
		}
		catch (ActionArgumentException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36446404u), ex2);
			return ex2.Outcome;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36446405u), ex3);
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
	}

	private string GetLocalizedStageName(JToken verb, string stageName)
	{
		string stringKey;
		switch (stageName)
		{
		case "addSiteColumn":
			stringKey = "WebTemplateExtensionsFeature_Desc_AddSiteColumnToContentType";
			break;
		case "removeSiteColumn":
			stringKey = "WebTemplateExtensionsFeature_Desc_RemoveSiteColumnFromContentType";
			break;
		default:
			return null;
		}
		GetOptionalParameter<string>("internalName", verb, out var result, bThrow: false);
		return LocalizedString(stringKey, result ?? string.Empty);
	}
}
