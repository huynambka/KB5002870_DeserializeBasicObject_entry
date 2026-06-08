using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ConditionalFormattings : ISolutionComponent, IBinarySerializable
{
	private List<List<ConditionalFormattingCollection>> _conditionalFormattingCollections;

	private List<int> _conditionalFormattingsForDocument;

	private Solution _solution;

	internal List<List<ConditionalFormattingCollection>> ConditionalFormattingCollection => _conditionalFormattingCollections;

	internal ConditionalFormattings(Solution solution)
	{
		_conditionalFormattingCollections = new List<List<ConditionalFormattingCollection>>();
		_conditionalFormattingsForDocument = new List<int>();
		_solution = solution;
	}

	internal ConditionalFormattings(EnhancedBinaryReader reader, Solution solution)
	{
		_conditionalFormattingCollections = new List<List<ConditionalFormattingCollection>>();
		_conditionalFormattingsForDocument = new List<int>();
		List<List<ConditionalFormattingCollection>> conditionalFormattingCollections = _conditionalFormattingCollections;
		EnhancedBinaryReader.ItemReaderDelegate<List<ConditionalFormattingCollection>> readItem = delegate(EnhancedBinaryReader innerReader, out List<ConditionalFormattingCollection> newObj)
		{
			newObj = new List<ConditionalFormattingCollection>();
			innerReader.ReadObjectList(newObj, delegate(EnhancedBinaryReader innerInnerReader, out ConditionalFormattingCollection newerObj)
			{
				newerObj = new ConditionalFormattingCollection(innerInnerReader, solution);
			});
		};
		reader.ReadObjectList(conditionalFormattingCollections, readItem);
		reader.ReadList(_conditionalFormattingsForDocument);
	}

	public void Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return ViewIsImmutableForFirstRequest();
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteObjectList(_conditionalFormattingCollections, delegate(EnhancedBinaryWriter innerWriter, List<ConditionalFormattingCollection> item)
		{
			innerWriter.WriteObjectList(item);
		});
		writer.WriteList(_conditionalFormattingsForDocument);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
	}

	internal void AnnotateView(Solution solution, View view)
	{
		FixConditionalDisabling();
		List<ConditionalFormattingCollection>[] array = _conditionalFormattingCollections.ToArray();
		List<ConditionalFormattingCollection>[] array2 = array;
		foreach (List<ConditionalFormattingCollection> list in array2)
		{
			if (list[0].BaseControl.SnippetElement.Type == SnippetEntryType.Repeating && !(list[0].BaseControl is MultiSelectListBoxCollection))
			{
				AnnotateViewHelper(list);
			}
		}
		int num = 0;
		foreach (List<ConditionalFormattingCollection> conditionalFormattingCollection in _conditionalFormattingCollections)
		{
			if (conditionalFormattingCollection.Count > 0)
			{
				conditionalFormattingCollection[0].BaseControl.FormattingListIndex = _conditionalFormattingCollections.IndexOf(conditionalFormattingCollection);
			}
			int num2 = -1;
			foreach (ConditionalFormattingCollection item in conditionalFormattingCollection)
			{
				if (AbortAddConditionalFormatting(item.BaseControl))
				{
					continue;
				}
				SnippetElement parent = item.BaseControl.SnippetElement.Parent;
				SnippetElement snippetElement = parent;
				SnippetElement snippetElement2 = item.BaseControl.SnippetElement;
				bool flag = false;
				int num3 = -1;
				if (parent.BaseControl is CollectionControl && !(parent.BaseControl is Microsoft.Office.InfoPath.Server.Controls.View) && item.Disable)
				{
					parent = parent.Parent;
					snippetElement2 = snippetElement2.Parent;
					flag = true;
				}
				if (item.BaseControl is RichTextBox || item.BaseControl is ContainerControl)
				{
					snippetElement = item.BaseControl.SnippetElement;
				}
				if (item.Formatting != null)
				{
					num2++;
					num3 = num2;
				}
				else
				{
					num3 = -1;
				}
				SnippetNavigator targetNavigator = view.Snippet.CreateNavigatorFromSnippetElement(solution.XPathManager, snippetElement);
				SnippetNavigator target = item.BaseControl.AdjustConditionalFormattingTargetNavigator(solution, view, targetNavigator);
				string expressionName;
				PostbackReason postbackReason;
				List<SnippetNavigator> list2 = ViewPathUtils.FindSourcesInSnippet(view, target, item.Condition, out expressionName, AutoAnnotate.Sources | AutoAnnotate.Target, solution, out postbackReason, isFilterExpression: false);
				if (list2 == null)
				{
					continue;
				}
				List<SnippetElement> list3 = new List<SnippetElement>();
				GetSourceSnippetElements(list2, list3);
				foreach (SnippetElement item2 in list3)
				{
					Dictionary<SnippetElement, bool> visitedRepeatingSnippets = new Dictionary<SnippetElement, bool>();
					ViewPath viewPath = ViewPathUtils.CreateViewPath(item2, parent, visitedRepeatingSnippets);
					ViewPath pathToFormattingTarget = ((!flag) ? ViewPathUtils.CreateViewPath(parent, item.BaseControl.SnippetElement, visitedRepeatingSnippets) : ViewPathUtils.CreateViewPath(parent, item.BaseControl.SnippetElement.Parent, visitedRepeatingSnippets));
					bool flag2 = item2.Id == item.BaseControl.SnippetElement.Id || item.BaseControl is DatePickerButton;
					if (EvaluateRoundTripCompatibility(item2, viewPath))
					{
						num += item2.SetRoundtripModelToRequired(PostbackReason.MultipleBinding, true, true, MarkForPostbackMode.SelfOnly, true, num);
					}
					else
					{
						ConditionalSourceDataAction dataAction = new ConditionalSourceDataAction(viewPath, expressionName, pathToFormattingTarget, num3, item.Disable, item.Visibility, flag2);
						item2.DataActions.Add(DataActionType.ConditionalFormatting, dataAction);
					}
					if (!flag2)
					{
						ViewPath pathToTarget = ((!(item.BaseControl.SnippetElement.Id != parent.Id)) ? viewPath : ((!flag) ? ViewPathUtils.CreateViewPath(item.BaseControl.SnippetElement, parent, visitedRepeatingSnippets) : ViewPathUtils.CreateViewPath(item.BaseControl.SnippetElement.Parent, parent, visitedRepeatingSnippets)));
						ConditionalSourceDataAction dataAction2 = new ConditionalSourceDataAction(pathToTarget, expressionName, pathToFormattingTarget, num3, item.Disable, item.Visibility, _calculationTargetFlag: true);
						snippetElement2.DataActions.Add(DataActionType.ConditionalFormatting, dataAction2);
						CustomControls.DetectCustomControlInExpression(item.Condition, item2, _solution);
					}
				}
			}
		}
	}

	private void AnnotateViewHelper(List<ConditionalFormattingCollection> condFormattings)
	{
		CollectionControl collectionControl = condFormattings[0].BaseControl as CollectionControl;
		ContainerControl containerControl = collectionControl.ContainerControl;
		ConditionalFormattingCollection[] array = condFormattings.ToArray();
		ConditionalFormattingCollection[] array2 = array;
		foreach (ConditionalFormattingCollection conditionalFormattingCollection in array2)
		{
			if (condFormattings.Count > 0)
			{
				condFormattings[0].BaseControl.FormattingListIndex = _conditionalFormattingCollections.IndexOf(condFormattings);
			}
			if (conditionalFormattingCollection.Disable)
			{
				if (conditionalFormattingCollection.Formatting != null)
				{
					ConditionalFormattingCollection conditionalFormattingCollection2 = conditionalFormattingCollection.LightCopy();
					conditionalFormattingCollection2.BaseControl = containerControl;
					containerControl.ConditionalFormattings.Add(conditionalFormattingCollection2);
				}
				continue;
			}
			if (containerControl.FormattingListIndex == -1)
			{
				containerControl.FormattingListIndex = collectionControl.FormattingListIndex;
				containerControl.ConditionalFormattings = new List<ConditionalFormattingCollection>();
			}
			conditionalFormattingCollection.BaseControl = containerControl;
			containerControl.ConditionalFormattings.Add(conditionalFormattingCollection);
		}
	}

	private bool AbortAddConditionalFormatting(BaseControl baseControl)
	{
		if (baseControl is FileAttachmentContainerControl)
		{
			_solution.ConverterLog.Add(ConverterLogId.ConverterFileAttachmentConditionalFormatting, ConverterLogLocation.Create(baseControl));
			return true;
		}
		return false;
	}

	private static bool EvaluateRoundTripCompatibility(SnippetElement sourceSnippetElement, ViewPath sourceViewPath)
	{
		bool result = false;
		if (sourceSnippetElement.MultipleBindingClass != -1)
		{
			SnippetElement parent = sourceSnippetElement.Parent;
			bool flag = true;
			foreach (ViewPathStep viewPathStep in sourceViewPath.ViewPathSteps)
			{
				if (viewPathStep.ViewPathAxis == ViewPathAxis.Child)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				if (parent != null && parent.Type == SnippetEntryType.Repeating)
				{
					result = true;
				}
				else if (parent != null && parent.Type == SnippetEntryType.CollectionItem)
				{
					SnippetElement parent2 = parent.Parent;
					if (parent2 != null && parent2.Type == SnippetEntryType.Repeating)
					{
						result = true;
					}
				}
			}
		}
		return result;
	}

	private void FixConditionalDisabling()
	{
		List<ConditionalFormattingCollection>[] array = _conditionalFormattingCollections.ToArray();
		List<ConditionalFormattingCollection>[] array2 = array;
		foreach (List<ConditionalFormattingCollection> list in array2)
		{
			List<ConditionalFormattingCollection> list2 = new List<ConditionalFormattingCollection>(list);
			bool flag = false;
			foreach (ConditionalFormattingCollection item in list2)
			{
				if (!item.Disable)
				{
					continue;
				}
				BaseControl baseControl = item.BaseControl;
				if (baseControl is MultiSelectListBoxCollection)
				{
					continue;
				}
				XmlToEdit[] xmlToEdit = baseControl.SnippetElement.XmlToEdit;
				XmlToEdit[] array3 = xmlToEdit;
				foreach (XmlToEdit xmlToEdit2 in array3)
				{
					if (item.DisableXmlToEdit != xmlToEdit2.Name)
					{
						baseControl.ConditionalFormattings.Remove(item);
						flag = true;
					}
				}
				if (baseControl.ConditionalFormattings.Count == 0)
				{
					_conditionalFormattingCollections.Remove(list);
					baseControl.FormattingListIndex = -1;
				}
			}
			if (!flag || list2.Count <= 0)
			{
				continue;
			}
			BaseControl baseControl2 = list2[0].BaseControl;
			foreach (ConditionalFormattingCollection conditionalFormatting in baseControl2.ConditionalFormattings)
			{
				conditionalFormatting.FormattingIndex = baseControl2.ConditionalFormattings.IndexOf(conditionalFormatting);
			}
		}
	}

	private static void GetSourceSnippetElements(List<SnippetNavigator> sourceSnippets, List<SnippetElement> sourceSnippetElements)
	{
		foreach (SnippetNavigator sourceSnippet in sourceSnippets)
		{
			SnippetElement snippetElement = sourceSnippet.SnippetElement;
			if (snippetElement.MultipleBindingClass >= 0)
			{
				List<SnippetElement> multiplyBoundSnippet = snippetElement.View.Snippet.GetMultiplyBoundSnippet(snippetElement.MultipleBindingClass);
				foreach (SnippetElement item in multiplyBoundSnippet)
				{
					if (!sourceSnippetElements.Contains(item))
					{
						sourceSnippetElements.Add(item);
					}
				}
			}
			else if (!sourceSnippetElements.Contains(snippetElement))
			{
				sourceSnippetElements.Add(snippetElement);
			}
		}
	}

	internal bool ViewIsImmutableForFirstRequest()
	{
		bool flag = true;
		foreach (List<ConditionalFormattingCollection> item in ConditionalFormattingCollection)
		{
			foreach (ConditionalFormattingCollection item2 in item)
			{
				flag &= item2.ViewIsImmutableForFirstRequest();
			}
		}
		return flag;
	}
}
