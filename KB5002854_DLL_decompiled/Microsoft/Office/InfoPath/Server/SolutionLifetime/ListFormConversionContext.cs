using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal sealed class ListFormConversionContext : NonAdminConversionContext
{
	private class DisplayOptimizationDetectorVisitor : ControlTreeVisitor
	{
		private bool _canOptimize = true;

		private List<string> _delayQueryDomNames;

		internal bool CanOptimize => _canOptimize;

		internal DisplayOptimizationDetectorVisitor(List<string> delayQueryDomNames)
		{
			_delayQueryDomNames = delayQueryDomNames;
		}

		internal override void VisitLeafControl(LeafControl control)
		{
			if (!_canOptimize)
			{
				return;
			}
			base.VisitLeafControl(control);
			CheckXPathForDomNames(control);
			if (control.SnippetElement != null && control.SnippetElement.BindingXPath != null)
			{
				if (control is DropDownList { IsDynamic: not false, ContentXPath: var contentXPath, DisplayNameXPath: var displayNameXPath, ValueXPath: var valueXPath })
				{
					ParsedXPath bindingXPath = control.SnippetElement.BindingXPath;
					DataAdapterListDataProvider listAdapter = control.Solution.DataAdapters.MainQueryAdapter as DataAdapterListDataProvider;
					_canOptimize = CheckForExpectedBindings(contentXPath, displayNameXPath, valueXPath, bindingXPath, listAdapter);
				}
				if (control is ListBox { IsDynamic: not false, ContentXPath: { } contentXPath2 } && _delayQueryDomNames.Contains(contentXPath2.DomName))
				{
					_canOptimize = false;
				}
			}
		}

		private bool CheckForExpectedBindings(ParsedXPath contentXPath, ParsedXPath displayXPath, ParsedXPath valueXPath, ParsedXPath bindingXPath, DataAdapterListDataProvider listAdapter)
		{
			bool result = false;
			if (contentXPath != null && _delayQueryDomNames.Contains(contentXPath.DomName))
			{
				string valueNodeNamespaceUri;
				string valueNodeLocalName;
				if (!string.IsNullOrEmpty(bindingXPath.DomName))
				{
					result = false;
				}
				else if (!TryGetNameAndNamespace(bindingXPath, out valueNodeNamespaceUri, out valueNodeLocalName))
				{
					result = false;
				}
				else if (valueNodeNamespaceUri.Equals("http://schemas.microsoft.com/office/infopath/2009/WSSList/cmeDataFields", StringComparison.Ordinal))
				{
					ListField listField = listAdapter.ListFields.Find((ListField currentField) => currentField.FieldInternalName.Equals(valueNodeLocalName));
					if (listField != null && contentXPath.DomName.Equals(listField.AuxDomName, StringComparison.Ordinal) && IsXPathExpected(valueXPath, "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields", "ID") && IsXPathExpected(displayXPath, "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields", listField.ShowFieldName))
					{
						result = true;
					}
				}
			}
			else
			{
				result = true;
			}
			return result;
		}

		private static bool IsXPathExpected(ParsedXPath xPath, string expectedNamespaceUri, string expectedName)
		{
			if (TryGetNameAndNamespace(xPath, out var valueNodeNamespaceUri, out var valueNodeLocalName) && valueNodeNamespaceUri.Equals(expectedNamespaceUri, StringComparison.Ordinal) && valueNodeLocalName.Equals(expectedName, StringComparison.Ordinal))
			{
				return true;
			}
			return false;
		}

		private static bool TryGetNameAndNamespace(ParsedXPath bindingXPath, out string valueNodeNamespaceUri, out string valueNodeLocalName)
		{
			valueNodeNamespaceUri = null;
			valueNodeLocalName = null;
			if (bindingXPath == null)
			{
				return false;
			}
			if (!(bindingXPath.GetXPathSteps()[0] is Axis axis))
			{
				return false;
			}
			valueNodeNamespaceUri = bindingXPath.NamespaceManager.LookupNamespace(axis.Prefix);
			valueNodeLocalName = axis.Name;
			return true;
		}

		internal override void VisitCollectionControl(CollectionControl control)
		{
			if (_canOptimize && !(control is HiddenCollection))
			{
				CheckXPathForDomNames(control);
				if (control is MultiSelectListBoxCollection { ContentXPath: var contentXPath, DisplayXPath: var displayXPath, ValueXPath: var valueXPath, ParentXPath: var parentXPath })
				{
					DataAdapterListDataProvider listAdapter = control.Solution.DataAdapters.MainQueryAdapter as DataAdapterListDataProvider;
					_canOptimize = CheckForExpectedBindings(contentXPath, displayXPath, valueXPath, parentXPath, listAdapter);
				}
				if (_canOptimize)
				{
					base.VisitCollectionControl(control);
				}
			}
		}

		private void CheckXPathForDomNames(BaseControl control)
		{
			if (control.IsFilterAuxDom)
			{
				_canOptimize = false;
			}
			else if (control.SnippetElement != null)
			{
				ParsedXPath parsedXPath = ((control.SnippetElement.ItemBindingXPath != null) ? control.SnippetElement.ItemBindingXPath : control.SnippetElement.BindingXPath);
				if (parsedXPath != null && _delayQueryDomNames.Contains(parsedXPath.DomName))
				{
					_canOptimize = false;
				}
			}
		}
	}

	private Guid _listId;

	private string _contentTypeIdString;

	internal Guid ListId => _listId;

	internal string ContentTypeId => _contentTypeIdString;

	internal unsafe ListFormConversionContext(SPList list, SPContentTypeId contentTypeId)
	{
		if (list != null)
		{
			_listId = list.ID;
		}
		_contentTypeIdString = ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString();
	}

	internal override void OnComponentParsed(Solution solution, ISolutionComponent component)
	{
		base.OnComponentParsed(solution, component);
		if (component is SignedDataDefinitions { Count: not 0 })
		{
			solution.ConverterLog.Add(ConverterLogId.ListFormsUnsupportedFeatureSignature, ConverterLogLocation.NoInformation());
		}
	}

	private static void EnsureOnLoadRule(Solution solution, Rules rules)
	{
		RulesRuleSet rulesRuleSet = null;
		if (rules == null)
		{
			return;
		}
		foreach (RulesRuleSet ruleSet in solution.Rules.RuleSets)
		{
			if (ruleSet.OnLoadRuleSet)
			{
				rulesRuleSet = ruleSet;
				break;
			}
		}
		if (rulesRuleSet == null)
		{
			rulesRuleSet = new RulesRuleSet();
			rulesRuleSet.OnLoadRuleSet = true;
			solution.Rules.RuleSets.Add(rulesRuleSet);
		}
		rulesRuleSet.Rules.Insert(0, CreateOnLoadRule(solution, rulesRuleSet));
	}

	private static RuleAction CreateOnLoadRule(Solution solution, RulesRuleSet onLoadRuleSet)
	{
		_ = solution.DataAdapters.MainQueryAdapter;
		ParsedXPath condition = solution.XPathManager.CreateXPath(XPathManager.StaticXPath.True);
		return new RulesActionQueryListItem(condition, onLoadRuleSet, string.Empty);
	}

	internal override void OnAfterComponentsParse(Solution solution)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		base.OnAfterComponentsParse(solution);
		if (solution.DataAdapters.MainQueryAdapter is DataAdapterListDataProvider dataAdapterListDataProvider)
		{
			if (_listId != Guid.Empty && !string.IsNullOrEmpty(_contentTypeIdString) && (_listId != dataAdapterListDataProvider.ListId || !_contentTypeIdString.Equals(((object)dataAdapterListDataProvider.ContentTypeId/*cast due to .constrained prefix*/).ToString(), StringComparison.Ordinal)))
			{
				ULS.SendTraceTag(1831953457u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "List compatible solution is beeing published to unexpected location. Failing conversion for: {0}. Expected SiteUrl: {1}, listId: {2}, contentTypeId: {3}. Found: listId, contentTypeId:{4}", solution.Information.SolutionId.DisplayValue, dataAdapterListDataProvider.SiteUrl, _listId, _contentTypeIdString, dataAdapterListDataProvider.ListId, dataAdapterListDataProvider.ContentTypeId);
				base.ConverterLog.Add(ConverterLogId.ListFormsPublishLocationMismatch, ConverterLogLocation.NoInformation());
			}
		}
		else
		{
			ULS.SendTraceTag(1831953458u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Non-list compatible solution. Failing conversion for: {0}", solution.Information.SolutionId.DisplayValue);
			base.ConverterLog.Add(ConverterLogId.ListFormsPublishLocationMismatch, ConverterLogLocation.NoInformation());
		}
		EnsureOnLoadRule(solution, solution.Rules);
	}

	internal override void OnPostConversion(Solution solution)
	{
		CheckForDisplayViewOptimization(solution);
	}

	private static void CheckForDisplayViewOptimization(Solution solution)
	{
		List<string> list = new List<string>();
		foreach (DataAdapter dataAdapter in solution.DataAdapters)
		{
			if (dataAdapter is DataAdapterListDataProvider && dataAdapter.Kind == DataAdapterKind.Query && dataAdapter != solution.DataAdapters.MainQueryAdapter)
			{
				list.Add(dataAdapter.Name);
			}
		}
		DisplayOptimizationDetectorVisitor displayOptimizationDetectorVisitor = new DisplayOptimizationDetectorVisitor(list);
		foreach (View value in solution.Views.Values)
		{
			if (string.IsNullOrEmpty(value.PrintViewName) || value.PrintViewName.Equals(value.Name, StringComparison.OrdinalIgnoreCase))
			{
				displayOptimizationDetectorVisitor.VisitControl(value.ViewControl);
			}
		}
		solution.SupportsDisplayFormOptimization = displayOptimizationDetectorVisitor.CanOptimize;
	}

	internal override void CopyFrom(ConversionContext sourceContext)
	{
		base.CopyFrom(sourceContext);
		ListFormConversionContext listFormConversionContext = sourceContext as ListFormConversionContext;
		_contentTypeIdString = listFormConversionContext.ContentTypeId;
		_listId = listFormConversionContext.ListId;
	}
}
