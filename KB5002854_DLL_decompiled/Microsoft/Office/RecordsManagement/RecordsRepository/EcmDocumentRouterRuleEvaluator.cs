using System;
using System.Collections;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal static class EcmDocumentRouterRuleEvaluator
{
	private const string SimpleFieldXml = "<Field ID=\"{{fa564e0f-0c70-4ab9-b863-0177e6ddd247}}\" Name=\"{0}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" StaticName=\"{1}\" Group=\"_Hidden\" Type=\"{3}\" DisplayName=\"{2}\" Required=\"FALSE\" FromBaseType=\"TRUE\" Customization=\"\" ShowInNewForm=\"TRUE\" ShowInEditForm=\"TRUE\" />";

	internal static bool EvaluateRule(EcmDocumentRoutingWeb edrWeb, EcmDocumentRouterRule rule, bool allowUniversalCT, Hashtable properties, EcmDocumentRouterResultProperties resultProps)
	{
		if (edrWeb == null)
		{
			throw new ArgumentNullException("edrWeb");
		}
		ULS.SendTraceTag(1902537826u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Try executing Rule '{0}'", rule.Name);
		SPWeb contextWeb = edrWeb.ContextWeb;
		bool flag = false;
		object obj = properties["_ComparableContentTypeName"];
		RoutableContentType routableSubmittedContentType = rule.RoutableSubmittedContentType;
		if (obj == null || (!routableSubmittedContentType.Matches(obj.ToString()) && !DoesAliasListContainContentTypeName(rule.Aliases, allowUniversalCT, RoutableContentType.GetLocalizedName(obj.ToString()))))
		{
			ULS.SendTraceTag(1902537827u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Rule '{0}' failed because the content type does not match", rule.Name);
			return false;
		}
		foreach (EcmDocumentRouterRuleCondition condition in rule.Conditions)
		{
			bool? flag2 = EvaluateCondition(routableSubmittedContentType, condition, properties, edrWeb);
			if (!flag2.HasValue || !flag2.Value)
			{
				ULS.SendTraceTag(1902537828u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Rule '{0}' failed because the condition was not true: condition.Column={1}, condition.Operator={2}, condition.Value={3}", rule.Name, condition.ColumnName, condition.Operator, condition.MatchValue);
				return false;
			}
		}
		ULS.SendTraceTag(2004449650u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Rule '{0}' succeeded", rule.Name);
		if (!string.IsNullOrEmpty(rule.CustomRouter) && rule.CustomRouter != "None")
		{
			Router routerFromList = Router.GetRouterFromList(rule.CustomRouter, edrWeb.RoutingRuleList);
			if (routerFromList != null)
			{
				if (routerFromList.ICustomRouter == null)
				{
					throw new NotSupportedException();
				}
				resultProps.ICustomRouter = routerFromList.ICustomRouter;
			}
		}
		resultProps.TargetContentType = routableSubmittedContentType;
		resultProps.IsRoutedByAlias = obj == null || !routableSubmittedContentType.Matches(obj.ToString());
		if (resultProps.IsRoutedByAlias && resultProps.TargetContentType != null)
		{
			SPContentType matchingContentTypeFromWeb = routableSubmittedContentType.GetMatchingContentTypeFromWeb(contextWeb);
			flag = !EcmDocumentRouter.HasAllRequiredProperties(properties, matchingContentTypeFromWeb);
			if (flag)
			{
				resultProps.Result = DocumentRoutingResultType.MissingRequiredProperties;
			}
		}
		resultProps.IsExternalRouter = rule.RouteToExternalLocation;
		if (resultProps.IsExternalRouter || flag)
		{
			resultProps.FolderFinal = edrWeb.DropOffZone.RootFolder;
			if (resultProps.IsExternalRouter)
			{
				resultProps.ExternalRouterName = rule.TargetPath;
			}
		}
		else
		{
			resultProps.TargetWeb = contextWeb;
			resultProps.RuleName = rule.Name;
			resultProps.FolderUrl = rule.TargetPath;
			DocumentRouterAutoFolderSettings autoFolderSettings = rule.AutoFolderSettings;
			if (autoFolderSettings != null && autoFolderSettings.Enabled)
			{
				AutoFolderHelper.GenerateMetaDataBasedAutoFolder(edrWeb, rule, properties, ref resultProps);
				if (resultProps.FolderFinal == null)
				{
					ULS.SendTraceTag(2020569713u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Rule '{0}' incorrectly specified: the target folder {1} was not found", rule.Name, rule.TargetFolder);
					throw new DirectoryNotFoundException(rule.TargetPath);
				}
			}
			DocumentRouterAutoFolderSettings autoFolderSettings2 = edrWeb.AutoFolderSettings;
			AutoFolderHelper.GetOrCreateVolumeBasedAutoFolder(autoFolderSettings2, ref resultProps);
		}
		return true;
	}

	private static bool DoesAliasListContainContentTypeName(string aliases, bool allowUniversalCT, string ctName)
	{
		string[] array = aliases.Split(EcmDocumentRouterRule.ContentTypeNameSeparatorChar);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if ((allowUniversalCT && string.Equals(text, "*", StringComparison.OrdinalIgnoreCase)) || EcmDocumentRouterRuleStringDerivative.AreEqualStrings(ctName, text))
			{
				return true;
			}
		}
		return false;
	}

	internal static EcmDocumentRouterRuleComparableType GetComparableTypeForFieldType(SPFieldType fieldType, string fieldTypeAsStringIfInvalid, SPSite contextSite, EcmDocumentRouter rtr, Guid taxonomyTermStoreId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Invalid comparison between Unknown and I4
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Invalid comparison between Unknown and I4
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		EcmDocumentRouterRuleComparableType ecmDocumentRouterRuleComparableType = null;
		TaxonomySession taxSession = rtr?.RouterTaxonomySession;
		if ((int)fieldType == 8)
		{
			return new EcmDocumentRouterRuleBool();
		}
		if ((int)fieldType == 1 || (int)fieldType == 9)
		{
			return new EcmDocumentRouterRuleInteger();
		}
		if ((int)fieldType == 4)
		{
			return new EcmDocumentRouterRuleDateTime();
		}
		if ((int)fieldType == 6 || (int)fieldType == 15)
		{
			return new EcmDocumentRouterRuleStringDerivative();
		}
		if ((int)fieldType == 7 || (int)fieldType == 20)
		{
			return new EcmDocumentRouterRuleLookup(fieldTypeAsStringIfInvalid == "LookupMulti");
		}
		if ((int)fieldType == 0)
		{
			switch (fieldTypeAsStringIfInvalid)
			{
			case "TaxonomyFieldType":
				return new EcmDocumentRouterRuleTaxonomySingleType(contextSite, taxSession, taxonomyTermStoreId);
			case "TaxonomyFieldTypeMulti":
				return new EcmDocumentRouterRuleTaxonomyMultiType(contextSite, taxSession, taxonomyTermStoreId);
			case "HTML":
			case "Image":
			case "Link":
			case "SummaryLinks":
				return new EcmDocumentRouterRuleLinkType();
			default:
				return new EcmDocumentRouterRuleString();
			}
		}
		if ((int)fieldType == 2 || (int)fieldType == 3 || EcmDocumentRouterRuleComparableType.IsAlternativeSupportedFullStringType(fieldType))
		{
			return new EcmDocumentRouterRuleString();
		}
		return new EcmDocumentRouterRuleString();
	}

	private static bool IsTaxonomyFieldType(SPFieldType fieldType, string fieldTypeAsStringIfInvalid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if ((int)fieldType == 0)
		{
			if (fieldTypeAsStringIfInvalid == "TaxonomyFieldType")
			{
				result = true;
			}
			else if (fieldTypeAsStringIfInvalid == "TaxonomyFieldTypeMulti")
			{
				result = true;
			}
		}
		return result;
	}

	internal static bool? EvaluateCondition(RoutableContentType routableCT, EcmDocumentRouterRuleCondition condition, Hashtable properties, EcmDocumentRoutingWeb contextRoutingWeb)
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		EcmDocumentRouterOperatorTable ecmDocumentRouterOperatorTable = null;
		SPWeb contextWeb = contextRoutingWeb.ContextWeb;
		bool flag = false;
		RoutableField fromString = RoutableField.GetFromString(condition.ColumnName);
		Guid sspId = Guid.Empty;
		string text = condition.Operator;
		int num = ((text == EcmDocumentRouterRuleComparableType.EmptyOperators[0] || text == EcmDocumentRouterRuleComparableType.EmptyOperators[1]) ? 1 : 2);
		object[] array = new object[num];
		try
		{
			object obj = null;
			if (IsTaxonomyFieldType(condition.ColumnType, condition.ColumnTypeAsStringIfInvalid) && routableCT != null)
			{
				SPContentType matchingContentTypeFromWeb = routableCT.GetMatchingContentTypeFromWeb(contextWeb);
				obj = fromString.GetMatchingTaxonomyPropertyIfAny(properties, matchingContentTypeFromWeb, out sspId);
			}
			else
			{
				obj = fromString.GetMatchingPropertyIfAny(properties);
			}
			array[0] = PrepObjectForEvaluation(obj);
			if (num > 1)
			{
				array[1] = condition.MatchValue;
			}
			EcmDocumentRouterRuleComparableType comparableTypeForFieldType = GetComparableTypeForFieldType(condition.ColumnType, condition.ColumnTypeAsStringIfInvalid, contextWeb.Site, contextRoutingWeb.Router, sspId);
			ecmDocumentRouterOperatorTable = comparableTypeForFieldType.GetMethodTable();
			flag = (bool)ecmDocumentRouterOperatorTable[text].Invoke(comparableTypeForFieldType, array);
		}
		catch
		{
			ULS.SendTraceTag(964060278u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Routing Engine: EvaluateCondition threw an exception. rField: {0}, objParams[0]: {1}, objParams[1]: {2}, condition.ColumnType: {3}, condition.ColumnName: {4}, op: {5}", fromString.ToString(), array[0], array[1], ((object)condition.ColumnType).ToString(), condition.ColumnName, text);
			throw;
		}
		return flag;
	}

	internal static object PrepObjectForEvaluation(object inputObj)
	{
		if (inputObj is TaxonomyFieldValue taxonomyFieldValue)
		{
			return taxonomyFieldValue.ValidatedString;
		}
		return inputObj;
	}
}
