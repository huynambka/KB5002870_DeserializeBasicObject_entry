using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class PartialTrustOptimizer
{
	[Flags]
	private enum Traverse
	{
		None = 0,
		UpToRoot = 1,
		DownToLeaf = 2,
		All = 4
	}

	private const int MaxRecursionDepth = 10;

	private Dictionary<InfoPathXmlDocument, string> _dataObjectDocuments = new Dictionary<InfoPathXmlDocument, string>();

	private Document _document;

	private BindingServices _bindingServices;

	internal PartialTrustOptimizer(Document document)
	{
		_document = document;
		if (document.DataObjects == null)
		{
			return;
		}
		foreach (Microsoft.Office.InfoPath.Server.DocumentLifetime.DataObject dataObject in document.DataObjects)
		{
			_dataObjectDocuments.Add(dataObject.Xml, dataObject.Name);
		}
	}

	internal bool RequiresPTCProcessing(EventLog eventLog)
	{
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			return true;
		}
		if (!_document.Solution.Information.IsPartialTrustEnabled)
		{
			return false;
		}
		try
		{
			if (_document.LoadingActionsPending && AnalyzeLoadingActions())
			{
				return true;
			}
			if (eventLog != null)
			{
				foreach (Event @event in eventLog.Events)
				{
					if (EventRequiresPTCProcessing(@event))
					{
						return true;
					}
				}
			}
			return false;
		}
		catch (Exception exception)
		{
			if (UserMessages.IsFatalException(exception))
			{
				throw;
			}
			return true;
		}
	}

	private bool EventRequiresPTCProcessing(Event srcEvent)
	{
		Traverse treeWalk = Traverse.UpToRoot;
		EnsureBindingServices();
		switch (srcEvent.Type)
		{
		case EventType.StartEventLog:
		case EventType.EndSessionAndRefresh:
		case EventType.ShowDialog:
		case EventType.Save:
		case EventType.Close:
		case EventType.CancelClose:
		case EventType.Print:
		case EventType.XCollectionRefreshFilter:
		case EventType.BaseListFilter:
		case EventType.SharePointFileAttachmentAdd:
		case EventType.SharePointFileAttachmentDelete:
		case EventType.DeleteListItem:
			return false;
		case EventType.DeleteSignature:
		case EventType.XReplaceReplace:
			return true;
		case EventType.SwitchView:
			return ((FormEventsHost)(object)((EventManager)_document.Solution.EventsManager).FormEvents).HasEventListener(FormEventsHost.EventListenerType.ViewSwitched);
		case EventType.Submit:
			return AnalyzeSubmitAction();
		case EventType.Change:
		case EventType.XCollectionRemove:
		case EventType.XCollectionRemoveAll:
		case EventType.XOptionalRemove:
		case EventType.RichTextChange:
		case EventType.FileAttachment:
		case EventType.TextListMergeDelete:
		case EventType.CustomControlValue:
		case EventType.InlinePicture:
		case EventType.DualBoundChange:
		{
			List<EventBindingInfo> list = null;
			try
			{
				list = srcEvent.GetEventBindingInfo(_bindingServices, _dataObjectDocuments);
			}
			catch (InfoPathControlNotFoundException)
			{
				list = null;
			}
			if (list != null)
			{
				if (srcEvent.Type != EventType.Change || srcEvent.Type != EventType.FileAttachment || srcEvent.Type != EventType.InlinePicture)
				{
					treeWalk = Traverse.All;
				}
				foreach (EventBindingInfo item in list)
				{
					if (AnalyzeDomChange(item.DataObjectName, item.EventXPath, treeWalk, 0))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}
		case EventType.XCollectionInsertBefore:
		case EventType.XCollectionInsertAfter:
		case EventType.XOptionalInsert:
		case EventType.TextListInsert:
		{
			List<EventBindingInfo> list2;
			try
			{
				list2 = srcEvent.GetEventBindingInfo(_bindingServices, _dataObjectDocuments);
			}
			catch (InfoPathControlNotFoundException)
			{
				list2 = null;
			}
			if (list2 != null)
			{
				foreach (EventBindingInfo item2 in list2)
				{
					using (new InfoPathXmlDocument.InternalBehaviorPermitted(_document.MainXml, permitInternalBehavior: true))
					{
						XmlNode xmlNode = _document.MainXml.SelectSingleNode(item2.EventParsedXPath.ExpressionString, item2.EventParsedXPath.NamespaceManager);
						if (xmlNode != null)
						{
							if (AnalyzeDomChange(item2.DataObjectName, xmlNode.CreateNavigator(), Traverse.All, 0))
							{
								return true;
							}
							continue;
						}
						return true;
					}
				}
				return false;
			}
			return true;
		}
		case EventType.Click:
		{
			EventClick eventClick = srcEvent as EventClick;
			if (_document.CurrentView.Buttons.TryGetValue(eventClick.ButtonId, out var value))
			{
				XPathNavigator context = _bindingServices.CreateNavigator(_bindingServices.GetNodeById(eventClick.ContainerId));
				if (((EventManager)_document.Solution.EventsManager).ControlEvents is ControlEventsHost controlEventsHost && controlEventsHost.Subscribers.Contains(value.Id))
				{
					return true;
				}
				switch (value.GetButtonType())
				{
				case KnownButtonTypes.ButtonFormCode:
				{
					ButtonFormCode buttonFormCode = value as ButtonFormCode;
					if (buttonFormCode.ButtonRuleSets != null && buttonFormCode.ButtonRuleSets.Count > 0)
					{
						foreach (int buttonRuleSet in buttonFormCode.ButtonRuleSets)
						{
							if (AnalyzeRuleSet(_document.Solution.Rules.RuleSets[buttonRuleSet], context, 0))
							{
								return true;
							}
						}
					}
					PostbackReason buttonPostbackReason;
					return buttonFormCode.RequiresRoundTrip(_document.Solution, out buttonPostbackReason);
				}
				case KnownButtonTypes.ButtonRefresh:
					return AnalyzeQueryAction(((ButtonRefresh)value).DataObjectName);
				case KnownButtonTypes.ButtonSubmit:
					return AnalyzeSubmitAction();
				case KnownButtonTypes.ButtonUnknown:
				case KnownButtonTypes.ButtonQuery:
				case KnownButtonTypes.ButtonNewRecord:
					return true;
				case KnownButtonTypes.ButtonUpdateForm:
					return false;
				default:
					return true;
				}
			}
			return true;
		}
		default:
			return true;
		}
	}

	private bool AnalyzeLoadingActions()
	{
		if (((FormEventsHost)(object)((EventManager)_document.Solution.EventsManager).FormEvents).HasEventListener(FormEventsHost.EventListenerType.Loading | FormEventsHost.EventListenerType.ViewSwitched | FormEventsHost.EventListenerType.VersionUpgrade))
		{
			return true;
		}
		foreach (XmlEventExternal value in _document.Solution.DataObjects[""].ExternalOMSubscribers.Values)
		{
			if (value.HasValidatingListeners() || value.GetChangedEventSubscribers() != null)
			{
				return true;
			}
		}
		XPathNavigator xPathNavigator = _document.MainXml.DocumentElement.CreateNavigator();
		for (int i = 0; i < _document.Solution.Rules.RuleSets.Count; i++)
		{
			RulesRuleSet rulesRuleSet = _document.Solution.Rules.RuleSets[i];
			if (rulesRuleSet.OnLoadRuleSet && AnalyzeRuleSet(rulesRuleSet, xPathNavigator, 0))
			{
				return true;
			}
		}
		Calculations.CalculatedField[] fields = _document.Solution.Calculations.Fields;
		foreach (Calculations.CalculatedField calculatedField in fields)
		{
			XPathNodeIterator xPathNodeIterator = xPathNavigator.Select(calculatedField.Target.ExpressionClone);
			while (xPathNodeIterator.MoveNext())
			{
				if (AnalyzeDomChange(GetDataObjectName(xPathNodeIterator.Current), xPathNodeIterator.Current, Traverse.UpToRoot, 0))
				{
					return true;
				}
			}
		}
		foreach (DataObject dataObject in _document.Solution.DataObjects)
		{
			if (dataObject.IsAuxDom && dataObject.InitOnLoad)
			{
				return AnalyzeQueryAction(dataObject.Name, dataObject);
			}
		}
		return false;
	}

	private bool AnalyzeDomChange(string dataObjectName, XPathNavigator node, Traverse treeWalk, int traverseDepth)
	{
		traverseDepth++;
		if (traverseDepth > 10)
		{
			return true;
		}
		if (dataObjectName == null)
		{
			return true;
		}
		string siteXPath = BuildAbsolutePathToNode(node);
		foreach (ParsedXPath key in _document.Solution.DataObjects[dataObjectName].ExternalOMSubscribers.Keys)
		{
			if (EventsBubble(siteXPath, key.ExpressionString, treeWalk))
			{
				return true;
			}
		}
		foreach (KeyValuePair<ParsedXPath, XmlEventInternal> subscriber in _document.Solution.DataObjects[dataObjectName].InternalXmlEventsManagerAfter.Subscribers)
		{
			string text = subscriber.Key.ExpressionString;
			if (text.StartsWith("xdXDocument:get-DOM", StringComparison.OrdinalIgnoreCase) || text.StartsWith("xdXDocument:GetDOM", StringComparison.OrdinalIgnoreCase))
			{
				int startIndex = text.IndexOf("/", StringComparison.OrdinalIgnoreCase);
				text = text.Substring(startIndex);
			}
			if (!EventsBubble(siteXPath, text, treeWalk))
			{
				continue;
			}
			Delegate[] changedEventSubscribers = subscriber.Value.GetChangedEventSubscribers();
			if (changedEventSubscribers == null)
			{
				continue;
			}
			Delegate[] array = changedEventSubscribers;
			foreach (Delegate obj in array)
			{
				if (obj.Target is RulesRuleSet ruleset && AnalyzeRuleSet(ruleset, node, traverseDepth))
				{
					return true;
				}
				if (obj.Target is Calculations.CalculatedField calculatedField && obj.Method.Name.Equals("Calculate", StringComparison.OrdinalIgnoreCase) && AnalyzeCalculation(calculatedField, node, traverseDepth))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool AnalyzeRuleSet(RulesRuleSet ruleset, XPathNavigator context, int traverseDepth)
	{
		traverseDepth++;
		if (traverseDepth > 10)
		{
			return true;
		}
		foreach (RuleAction rule in ruleset.Rules)
		{
			switch (rule.Type)
			{
			case RulesType.RulesAssignmentAction:
			{
				RulesAssignmentAction rulesAssignmentAction = rule as RulesAssignmentAction;
				XPathNodeIterator xPathNodeIterator = context.Select(rulesAssignmentAction.TargetField.ExpressionClone);
				while (xPathNodeIterator.MoveNext())
				{
					if (AnalyzeDomChange(GetDataObjectName(xPathNodeIterator.Current), xPathNodeIterator.Current, Traverse.UpToRoot, traverseDepth))
					{
						return true;
					}
				}
				break;
			}
			case RulesType.RulesQueryAction:
			{
				RulesQueryAction rulesQueryAction = rule as RulesQueryAction;
				if (AnalyzeQueryAction(rulesQueryAction.QueryAdapter))
				{
					return true;
				}
				break;
			}
			case RulesType.RulesSubmitAction:
				if (AnalyzeSubmitAction())
				{
					return true;
				}
				break;
			case RulesType.RulesSwitchViewAction:
				if (((FormEventsHost)(object)((EventManager)_document.Solution.EventsManager).FormEvents).HasEventListener(FormEventsHost.EventListenerType.ViewSwitched))
				{
					return true;
				}
				break;
			default:
				return true;
			case RulesType.RulesCloseDocAction:
			case RulesType.RulesActionQueryListItem:
			case RulesType.RulesExitRuleSet:
			case RulesType.RulesWebPartConnectionAction:
				break;
			}
		}
		return false;
	}

	private bool AnalyzeCalculation(Calculations.CalculatedField calculatedField, XPathNavigator context, int traverseDepth)
	{
		traverseDepth++;
		if (traverseDepth > 10)
		{
			return true;
		}
		XPathNodeIterator xPathNodeIterator = context.Select(calculatedField.Target.ExpressionClone);
		while (xPathNodeIterator.MoveNext())
		{
			if (AnalyzeDomChange(GetDataObjectName(xPathNodeIterator.Current), xPathNodeIterator.Current, Traverse.UpToRoot, traverseDepth))
			{
				return true;
			}
		}
		return false;
	}

	private bool AnalyzeSubmitAction()
	{
		if (((FormEventsHost)(object)((EventManager)_document.Solution.EventsManager).FormEvents).HasEventListener(FormEventsHost.EventListenerType.Submit))
		{
			return true;
		}
		foreach (DataAdapter dataAdapter in _document.Solution.DataAdapters)
		{
			if (dataAdapter is DataAdapterDatabaseQuery && string.IsNullOrEmpty(dataAdapter.Name))
			{
				return true;
			}
		}
		return false;
	}

	private bool AnalyzeQueryAction(string dataObjectName)
	{
		return AnalyzeQueryAction(dataObjectName, _document.Solution.DataObjects[dataObjectName]);
	}

	private static bool AnalyzeQueryAction(string dataObjectName, DataObject queryDataObject)
	{
		if (!string.IsNullOrEmpty(dataObjectName) && queryDataObject.ExternalOMSubscribers.Count <= 0)
		{
			return queryDataObject.InternalXmlEventsManagerAfter.Subscribers.Count > 0;
		}
		return true;
	}

	private void EnsureBindingServices()
	{
		if (_bindingServices == null)
		{
			_bindingServices = new BindingServices(_document.MainXml, _document.Solution.XPathManager);
			EventLogProcessor.BuildBindingMap(_bindingServices, _document.CurrentView.Snippet, _document.MainXml.CreateNavigator(), _document);
		}
	}

	private string GetDataObjectName(XPathNavigator target)
	{
		InfoPathXPathNavigator infoPathXPathNavigator = target as InfoPathXPathNavigator;
		if (_dataObjectDocuments.Count > 0 && infoPathXPathNavigator != null)
		{
			return _dataObjectDocuments[infoPathXPathNavigator.OwningDocument];
		}
		return null;
	}

	private string BuildAbsolutePathToNode(XPathNavigator node)
	{
		if (node == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		XPathNavigator xPathNavigator = node.Clone();
		if (!xPathNavigator.IsNode && xPathNavigator.NodeType != System.Xml.XPath.XPathNodeType.Attribute)
		{
			xPathNavigator.MoveToParent();
		}
		if (xPathNavigator.NodeType == System.Xml.XPath.XPathNodeType.Root)
		{
			stringBuilder.Append("/");
		}
		else
		{
			while (xPathNavigator.NodeType != System.Xml.XPath.XPathNodeType.Root)
			{
				XmlNamespaceManager xsfBasedNamespaceManager = _document.Solution.XPathManager.XsfBasedNamespaceManager;
				stringBuilder.Insert(0, xPathNavigator.LocalName);
				string value = xsfBasedNamespaceManager.LookupPrefix(xPathNavigator.NamespaceURI);
				if (!string.IsNullOrEmpty(value))
				{
					stringBuilder.Insert(0, ":");
					stringBuilder.Insert(0, value);
				}
				if (xPathNavigator.NodeType == System.Xml.XPath.XPathNodeType.Attribute)
				{
					stringBuilder.Insert(0, "@");
				}
				stringBuilder.Insert(0, "/");
				xPathNavigator.MoveToParent();
			}
		}
		return stringBuilder.ToString();
	}

	private static bool EventsBubble(string siteXPath, string listenerXPath, Traverse traverseType)
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(siteXPath) && !string.IsNullOrEmpty(listenerXPath))
		{
			flag = EventsBubbleUp(siteXPath, listenerXPath);
			if (!flag && traverseType == Traverse.All)
			{
				flag = EventsBubbleDown(siteXPath, listenerXPath);
			}
		}
		return flag;
	}

	private static bool EventsBubbleUp(string siteXPath, string listenerXPath)
	{
		if (EndsWithWildcard(siteXPath))
		{
			return false;
		}
		if (EndsWithWildcard(listenerXPath))
		{
			listenerXPath = RemoveEndingWildcard(listenerXPath);
		}
		return siteXPath.StartsWith(listenerXPath, StringComparison.OrdinalIgnoreCase);
	}

	private static bool EventsBubbleDown(string siteXPath, string listenerXPath)
	{
		if (EndsWithWildcard(siteXPath))
		{
			return false;
		}
		if (EndsWithWildcard(listenerXPath))
		{
			listenerXPath = RemoveEndingWildcard(listenerXPath);
			if (siteXPath.Length > listenerXPath.Length)
			{
				siteXPath = siteXPath.Substring(0, listenerXPath.Length - 1);
			}
		}
		return listenerXPath.StartsWith(siteXPath, StringComparison.OrdinalIgnoreCase);
	}

	private static bool EndsWithWildcard(string xPathExpression)
	{
		int length = xPathExpression.Length;
		return xPathExpression[length - 1] == '*';
	}

	private static string RemoveEndingWildcard(string xPathExpression)
	{
		int length = xPathExpression.Length;
		if (length >= 2)
		{
			return xPathExpression.Substring(0, length - 1);
		}
		return string.Empty;
	}
}
