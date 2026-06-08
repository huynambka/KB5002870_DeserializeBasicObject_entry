using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class LeftNavAddActionHandler : BaseActionHandler
{
	private const string UrlKey = "url";

	private const string DisplayNameKey = "displayName";

	private const string IsWebRelativeKey = "isWebRelative";

	public override string Verb => "addNavLink";

	public override bool IsWebReusable => true;

	public LeftNavAddActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		if (!TryToObject<string>(SafelyGetToken(action, "displayName"), out var objectOfDesiredType) || objectOfDesiredType == null)
		{
			objectOfDesiredType = string.Empty;
		}
		string text = LocalizedString("WebTemplateExtensionsFeature_Desc_LeftNavAdd", objectOfDesiredType);
		return new string[1] { text };
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		yield return onExecuteInternal(web, action, binaryDataDict);
	}

	private StageExecutionOutcome onExecuteInternal(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Invalid comparison between Unknown and I4
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("LeftNavAddActionHandler.onExecute", TaggingUtilities.ReserveTag(24756375u), TaggingUtilities.ReserveTag(24756376u), TaggingUtilities.ReserveTag(24756377u), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_LeftNavAdd);
		JToken val = SafelyGetToken(action, "url");
		if (val == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179162u), "Missing argument url");
			return CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
		}
		if (!TryToObject<string>(val, out var objectOfDesiredType) || objectOfDesiredType == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179163u), "Incorrect type url");
			return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
		}
		if (web == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24756379u), "LeftNavAddActionHandler.onExecute: Web was null");
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
		JToken val2 = (action.additionalData.ContainsKey("displayName") ? action.additionalData["displayName"] : null);
		if (val2 == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24756380u), "LeftNavAddActionHandler.onExecute: nameToken missing");
			return CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
		}
		if ((int)val2.Type != 8)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24756381u), "LeftNavAddActionHandler.onExecute: nameToken wrong type");
			return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
		}
		Uri uri = null;
		try
		{
			uri = ((!action.additionalData.ContainsKey("isWebRelative") || !TryToObject<bool>(action.additionalData["isWebRelative"], out var objectOfDesiredType2) || !objectOfDesiredType2) ? new Uri(objectOfDesiredType) : new Uri(SPUrlUtility.CombineUrl(web.Url, objectOfDesiredType)));
			SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
			string text = val2.ToObject<string>();
			string text2 = DeltaPage.ConvertMDSURLtoRegularURL(uri.ToString());
			bool flag = false;
			for (int i = 0; i < quickLaunch.Count; i++)
			{
				if (quickLaunch[i].Title.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					string url = quickLaunch[i].Url;
					if (text2.Equals(url, StringComparison.InvariantCultureIgnoreCase))
					{
						flag = true;
						break;
					}
					if (url.Length > 0 && url[0] == '/' && url.Equals(DeltaPage.ConvertMDSURLtoRegularURL(SPUrlUtility.CombineUrl(web.ServerRelativeUrl, objectOfDesiredType)), StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34996867u), "LeftNavAddActionHandler.onExecute: link already present");
				return CommonOutcomes(PrefabOutcomes.NOOP);
			}
			quickLaunch.AddAsLast(new SPNavigationNode(text, uri.ToString()));
			sPReliabilityMonitor.Success();
			return CommonOutcomes(PrefabOutcomes.SUCCESS);
		}
		catch (UriFormatException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24756382u), ex);
			return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24756383u), ex2);
			return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
		}
	}
}
