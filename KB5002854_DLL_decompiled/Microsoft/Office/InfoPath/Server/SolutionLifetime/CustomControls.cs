using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class CustomControls : IEnumerable<CustomControlData>, IEnumerable
{
	private List<CustomControlData> _controls;

	internal bool IsEmpty => _controls.Count == 0;

	internal CustomControls()
	{
		_controls = new List<CustomControlData>();
	}

	internal void Add(CustomControl control, CustomControlManifest manifest)
	{
		ParsedXPath parsedXPath = null;
		parsedXPath = control.SnippetElement.GetAbsoluteXPath();
		CustomControlData item = new CustomControlData(manifest, control.SnippetElement, parsedXPath);
		_controls.Add(item);
	}

	internal void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_controls.Count);
		foreach (CustomControlData control in _controls)
		{
			writer.WriteStringOrNull(control.Manifest.ClassName);
			writer.Write(control.Snippet.SerializedId);
			ParsedXPath.SerializationHelper.Serialize(writer, control.AbsoluteXPath);
		}
	}

	internal void Deserialize(EnhancedBinaryReader reader, View view)
	{
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			string text = reader.ReadStringOrNull();
			int serializedId = reader.ReadInt32();
			CustomControlManifest manifest = null;
			foreach (CustomControlManifest customControls in CustomControlsManifest.CustomControlsList)
			{
				if (customControls.ClassName == text)
				{
					manifest = customControls;
					break;
				}
			}
			ParsedXPath absoluteXPath = ParsedXPath.SerializationHelper.Deserialize(reader, view.Solution.XPathManager);
			CustomControlData customControlData = new CustomControlData(manifest, view.Snippet.GetSnippetById(serializedId), absoluteXPath);
			_controls.Add(customControlData);
			RegisterChangedEvent(customControlData.AbsoluteXPath, view.Solution);
		}
	}

	internal void RegisterChangedEvent(ParsedXPath absoluteBindingXPath, Solution solution)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		string dom = ParsedXPath.GetDom(absoluteBindingXPath, shouldNotBeRelative: true);
		DataObject dataObject = solution.DataObjects[dom];
		if (dataObject != null)
		{
			((XmlEvent)dataObject.InternalXmlEventsManagerAfter[absoluteBindingXPath.Token]).Changed += new XmlChangedEventHandler(OnXmlChanged);
		}
	}

	internal void OnXmlChanged(object sender, XmlEventArgs xmlEventArgs)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Invalid comparison between Unknown and I4
		XPathNavigator xPathNavigator = sender as XPathNavigator;
		XPathNavigator xPathNavigator2 = XPathNavigatorHost.UnWrap(xmlEventArgs.Site);
		Document document = ((IXmlEventArgsInternal)xmlEventArgs).Document;
		if (xmlEventArgs.UndoRedo || (!xPathNavigator.IsDescendant(xPathNavigator2) && !xPathNavigator2.IsSamePosition(xPathNavigator)) || xPathNavigator2 == null || (int)xmlEventArgs.Operation == 4)
		{
			return;
		}
		foreach (CustomControlData control in _controls)
		{
			if (xPathNavigator2.Matches(control.AbsoluteXPath.ExpressionClone))
			{
				if ((int)xmlEventArgs.Operation == 1 || (int)xmlEventArgs.Operation == 0)
				{
					document.CustomControlsState.RegisterNewCustomControl(xPathNavigator2, control, xmlEventArgs.Operation);
				}
				else if ((int)xmlEventArgs.Operation == 2)
				{
					document.CustomControlsState.MarkCustomControlAsDeleted(xPathNavigator2, control);
				}
			}
		}
	}

	public IEnumerator<CustomControlData> GetEnumerator()
	{
		return _controls.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _controls.GetEnumerator();
	}

	internal static void DetectCustomControlInExpression(RuleAction ruleAction, SnippetElement source, Solution solution)
	{
		DetectCustomControlInExpression(ruleAction.Condition, source, solution);
		if (ruleAction is RulesAssignmentAction rulesAssignmentAction)
		{
			if (ruleAction.Condition.ExpressionString.Equals("true()"))
			{
				DetectCustomControlInExpression(rulesAssignmentAction.AssignmentExpression, source, solution);
			}
			else
			{
				DetectCustomControlInExpression(rulesAssignmentAction.TargetField, source, solution);
			}
		}
	}

	internal static void DetectCustomControlInExpression(ParsedXPath expression, SnippetElement source, Solution solution)
	{
		if (expression == null || source == null || solution == null)
		{
			return;
		}
		string[] array = expression.ExpressionString.Split('/', ' ');
		if (array == null || array.Length <= 0)
		{
			return;
		}
		Dictionary<string, View>.Enumerator enumerator = solution.Views.GetEnumerator();
		while (enumerator.MoveNext())
		{
			IEnumerator<CustomControlData> enumerator2 = enumerator.Current.Value.CustomControlsCollection.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				if (!enumerator2.Current.Snippet.IsBindable)
				{
					continue;
				}
				for (int i = 0; i < array.Length; i++)
				{
					if ((enumerator2.Current != null && enumerator2.Current.Snippet != null && enumerator2.Current.Snippet.BindingXPath.ExpressionString.Equals(array[i], StringComparison.OrdinalIgnoreCase)) || enumerator2.Current.Snippet.BindingXPath.ExpressionString.EndsWith(array[i], StringComparison.OrdinalIgnoreCase))
					{
						enumerator2.Current.Snippet.DataActions.Add(DataActionType.CustomControlPostBack, new InfoPathDataBoundControlTargetDataAction(source.Id, postBackOnChange: true));
						source.SetRoundtripModelToRequired(PostbackReason.NotAllSourcesAreInSnippet);
					}
				}
			}
		}
	}
}
