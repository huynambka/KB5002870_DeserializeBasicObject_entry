using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class SnippetGenerationVisitor : AspxDepthFirstWalkingVisitor
{
	internal const string ItemTemplateName = "I";

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.View _view;

	private Solution _solution;

	private SnippetTree _snippetTree;

	private SnippetElement _currentSnippetElement;

	private Stack<int> _currentIdStack;

	internal SnippetTree Snippet => _snippetTree;

	internal SnippetGenerationVisitor(Microsoft.Office.InfoPath.Server.SolutionLifetime.View view, Solution solution)
	{
		_view = view;
		_solution = solution;
		_currentIdStack = new Stack<int>();
		_snippetTree = new SnippetTree();
		_currentSnippetElement = _snippetTree;
		_currentIdStack.Push(0);
	}

	internal override void VisitDocument(AspxDocument document)
	{
		base.VisitDocument(document);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831887415u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering assigning serialized ids. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		}
		try
		{
			_snippetTree.AssignSerializedIds();
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831887416u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving assigning serialized ids. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
			}
		}
	}

	private static bool AddXmlToEditToList(List<XmlToEdit> xmlToEdits, XmlToEdit xmlToEdit)
	{
		if (xmlToEdit.Component == XmlToEdit.ComponentType.Optional || xmlToEdit.Component == XmlToEdit.ComponentType.Collection || xmlToEdit.Component == XmlToEdit.ComponentType.TextList)
		{
			xmlToEdits.Add(xmlToEdit);
			return true;
		}
		return false;
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		string text = null;
		SnippetEntryType snippetEntryType = SnippetEntryType.Invalid;
		if (control.Control == null)
		{
			base.VisitInfoPathControl(control);
			return;
		}
		int num = _currentIdStack.Pop();
		num++;
		_currentIdStack.Push(num);
		snippetEntryType = control.Control.ControlManifest.SnippetEntryType;
		text = ((snippetEntryType == SnippetEntryType.CollectionItem) ? control.Control.ControlManifest.ControlIdPrefix : (control.Control.ControlManifest.ControlIdPrefix + num));
		if (snippetEntryType == SnippetEntryType.Repeating)
		{
			CollectionControl collectionControl = (CollectionControl)control.Control;
			List<XmlToEdit> list = new List<XmlToEdit>();
			XmlToEdit xmlToEdit = null;
			foreach (XmlToEdit value in _view.Editing.XmlToEditItems.Values)
			{
				if (value.Component != XmlToEdit.ComponentType.Replace && value.ItemXPath.IsXmlEventListenable && control.AbsoluteBinding != null && control.AbsoluteBinding.IsXmlEventListenable && value.ItemXPath.IsExactMatch(control.AbsoluteBinding))
				{
					if (value.ControlName != null && value.ControlName.Length > 0)
					{
						if (value.ControlName == collectionControl.CtrlId)
						{
							AddXmlToEditToList(list, value);
						}
					}
					else
					{
						AddXmlToEditToList(list, value);
					}
					if (list.Count == 0)
					{
						xmlToEdit = value;
					}
				}
				else if (value.ControlName != null && value.ControlName.Length > 0 && value.ControlName == collectionControl.CtrlId)
				{
					AddXmlToEditToList(list, value);
				}
				else if (value.Component == XmlToEdit.ComponentType.Replace && collectionControl is ChoiceSection { ReplaceXmlToEdit: null } choiceSection)
				{
					ParsedXPath parsedXPath = ParsedXPath.Compact(ParsedXPath.Combine(value.Fragments[0].ParentAbsoluteXPath, value.Fragments[0].InnerFragmentXPath));
					if (parsedXPath.IsExactMatch(control.AbsoluteBinding))
					{
						choiceSection.ReplaceXmlToEdit = value.Name;
					}
				}
			}
			if (list.Count == 0 && xmlToEdit != null)
			{
				AddXmlToEditToList(list, xmlToEdit);
			}
			bool flag = false;
			if (list.Count == 1)
			{
				XmlToEdit xmlToEdit2 = list[0];
				if (xmlToEdit2 != null && ((xmlToEdit2.Fragments.Count == 1 && (xmlToEdit2.Component == XmlToEdit.ComponentType.Optional || xmlToEdit2.Component == XmlToEdit.ComponentType.Collection)) || xmlToEdit2.Component == XmlToEdit.ComponentType.TextList))
				{
					flag = true;
					control.Attributes.Add("xmltoedit", xmlToEdit2.Name);
					if (control.Control.SnippetElement.BindingXPath != null)
					{
						control.Control.SnippetElement.SetItemBindingXPath(control.Control.SnippetElement.BindingXPath, ConverterLogLocation.Create(control.Control));
					}
					else
					{
						control.Control.SnippetElement.SetUnsafeItemBindingXPath(null);
					}
					if (xmlToEdit2.Component != XmlToEdit.ComponentType.TextList)
					{
						control.Control.SnippetElement.SetBindingXPath(list[0].ContainerXPath, ConverterLogLocation.Create(control.Control));
					}
					control.ComputeAbsoluteBinding();
				}
			}
			if (!flag)
			{
				ConverterLogLocation converterLogLocation = ConverterLogLocation.Create(control.Control);
				if (list.Count > 0)
				{
					_solution.ConverterLog.Add(ConverterLogId.ConverterOneFragmentSupportedFatal, converterLogLocation);
				}
				else
				{
					if (control.Control.SnippetElement.BindingXPath == null)
					{
						if (control.Control is RichTextCollection)
						{
							_solution.ConverterLog.Add(ConverterLogId.ConverterErrorUnboundRichText, ConverterLogLocation.NoInformation());
						}
						else if (control.Control is FileAttachmentCollection)
						{
							_solution.ConverterLog.Add(ConverterLogId.ConverterErrorUnboundFileAttachment, ConverterLogLocation.NoInformation());
						}
						else if (control.Control is ListCollection)
						{
							_solution.ConverterLog.Add(ConverterLogId.ConverterErrorUnboundControl, ConverterLogLocation.NoInformation());
						}
						else
						{
							_solution.ConverterLog.Add(ConverterLogId.ConverterErrorGenericCorruptXsn, ConverterLogLocation.NoInformation());
						}
					}
					control.Control.SnippetElement.SetItemBindingXPath(control.Control.SnippetElement.BindingXPath, converterLogLocation);
					control.Control.SnippetElement.SetUnsafeBindingXPath(_solution.XPathManager.CreateXPath(XPathManager.StaticXPath.Self));
					control.ComputeAbsoluteBinding();
				}
			}
			control.Control.SnippetElement.Type = snippetEntryType;
			control.Control.SnippetElement.Id = text;
			if (list.Count >= 1)
			{
				control.Control.SnippetElement.XmlToEdit = list.ToArray();
			}
		}
		_currentSnippetElement.ChildSnippetElements.Add(control.Control.SnippetElement);
		control.Control.SnippetElement.Parent = _currentSnippetElement;
		control.Control.SnippetElement.SiblingIndex = _currentSnippetElement.ChildSnippetElements.Count - 1;
		control.Control.SnippetElement.Id = text;
		control.Control.SnippetElement.Type = snippetEntryType;
		control.Control.SnippetElement.View = _view;
		control.Attributes.Add("id", text);
		SnippetElement currentSnippetElement = _currentSnippetElement;
		_currentSnippetElement = control.Control.SnippetElement;
		_currentIdStack.Push(0);
		base.VisitInfoPathControl(control);
		_currentIdStack.Pop();
		_currentSnippetElement = currentSnippetElement;
	}
}
