using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DeclarativeValidation : ISolutionComponent, IBinarySerializable
{
	internal sealed class ErrorCondition : IBinarySerializable
	{
		private ParsedXPath _match;

		private ParsedXPath _expressionContext;

		private ParsedXPath _expressionContextForCannotBeBlank;

		private ParsedXPath _expression;

		private bool _modal;

		private string _tooltip;

		private string _message;

		private int _constraintId;

		private ConstraintType _constraint;

		internal ParsedXPath Match => _match;

		internal ParsedXPath ExpressionContext => _expressionContext;

		internal ParsedXPath ExpressionContextForCannotBeBlank => _expressionContextForCannotBeBlank;

		internal ParsedXPath Expression => _expression;

		internal bool Modal => _modal;

		internal string Tooltip
		{
			get
			{
				if (_constraint == ConstraintType.BlankConstraint)
				{
					return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XmlCannotBeEmpty);
				}
				return _tooltip;
			}
		}

		internal string Message => _message;

		internal int Id => _constraintId;

		internal string Name => Convert.ToString(_constraintId, 16).ToLower(CultureInfo.InvariantCulture) + "__generatedConstraint__";

		internal ConstraintType Constraint => _constraint;

		internal ErrorCondition(ParsedXPath match, ParsedXPath expressionContext, ParsedXPath expressionContextForCannotBeBlank, ParsedXPath expression, bool modal, string tooltip, string message, int constraintId, ConstraintType constraint)
		{
			_match = match;
			_expressionContext = expressionContext;
			_expressionContextForCannotBeBlank = expressionContextForCannotBeBlank;
			_expression = expression;
			_modal = modal;
			_tooltip = tooltip;
			_message = message;
			_constraintId = constraintId;
			_constraint = constraint;
		}

		internal ErrorCondition(EnhancedBinaryReader reader, Solution solution)
		{
			Deserialize(reader, solution);
		}

		public void Serialize(EnhancedBinaryWriter writer)
		{
			ParsedXPath.SerializationHelper.Serialize(writer, _match);
			ParsedXPath.SerializationHelper.Serialize(writer, _expressionContext);
			ParsedXPath.SerializationHelper.Serialize(writer, _expressionContextForCannotBeBlank);
			ParsedXPath.SerializationHelper.Serialize(writer, _expression);
			writer.Write(_modal);
			writer.WriteStringOrNull(_tooltip);
			writer.WriteStringOrNull(_message);
			writer.WriteCompressedInt(_constraintId);
			writer.WriteCompressedInt((int)_constraint);
		}

		private void Deserialize(EnhancedBinaryReader reader, Solution solution)
		{
			ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(solution.XPathManager);
			_match = serializationHelper.Deserialize(reader);
			_expressionContext = serializationHelper.Deserialize(reader);
			_expressionContextForCannotBeBlank = serializationHelper.Deserialize(reader);
			_expression = serializationHelper.Deserialize(reader);
			_modal = reader.ReadBoolean();
			_tooltip = reader.ReadStringOrNull();
			_message = reader.ReadStringOrNull();
			_constraintId = reader.ReadCompressedInt();
			_constraint = (ConstraintType)reader.ReadCompressedInt();
		}

		internal void Validate(object sender, XmlEventArgs xmlEventArgs)
		{
			Document document = ((IXmlEventArgsInternal)xmlEventArgs).Document;
			XPathNavigator xPathNavigator = XPathNavigatorHost.UnWrap(xmlEventArgs.Site);
			foreach (XPathNavigator item in xPathNavigator.Select(_expressionContext.ExpressionClone))
			{
				document.ErrorBoard.RemoveDeclarativeValidationErrors(this, item);
				if (EvaluateCondition(item, _expression.GetExpression(item, ProcessorObject.ExecutionMode.Calculations)))
				{
					document.ErrorBoard.AddDeclarativeValidationError(item, this, item);
				}
			}
		}
	}

	private Solution _solution;

	private ErrorCondition[] _errorConditions;

	internal ErrorCondition this[int id]
	{
		get
		{
			ErrorCondition[] errorConditions = _errorConditions;
			foreach (ErrorCondition errorCondition in errorConditions)
			{
				if (errorCondition.Id == id)
				{
					return errorCondition;
				}
			}
			throw new ArgumentOutOfRangeException("id");
		}
	}

	internal static bool EvaluateCondition(XPathNavigator context, XPathExpression expression)
	{
		object obj = context.Evaluate(expression);
		if (obj is string text)
		{
			return text.Length != 0;
		}
		if (obj is XPathNodeIterator xPathNodeIterator)
		{
			return xPathNodeIterator.Count != 0;
		}
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (obj is double)
		{
			return (double)obj != 0.0;
		}
		return obj != null;
	}

	internal DeclarativeValidation(Solution solution)
	{
		_solution = solution;
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		List<ErrorCondition> list = new List<ErrorCondition>();
		int notifierIdCounter = 0;
		ParseCustomValidation("xsf:customValidation", ConstraintType.ConditionConstraint, documentClassNode, solutionNamespaceManager, list, ref notifierIdCounter);
		ParseCustomValidation("xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:customValidation", ConstraintType.BlankConstraint, documentClassNode, solutionNamespaceManager, list, ref notifierIdCounter);
		_errorConditions = list.ToArray();
	}

	internal void ParseCustomValidation(string customValidationSelector, ConstraintType constraint, XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, List<ErrorCondition> errorConditions, ref int notifierIdCounter)
	{
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected O, but got Unknown
		XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode(customValidationSelector, solutionNamespaceManager);
		if (xPathNavigator == null)
		{
			return;
		}
		foreach (XPathNavigator item in xPathNavigator.Select(string.Equals(customValidationSelector, "xsf:customValidation") ? "xsf:errorCondition" : "xsf3:errorBlank", solutionNamespaceManager))
		{
			string attribute = item.GetAttribute("match", string.Empty);
			string text;
			string text2;
			if (constraint == ConstraintType.BlankConstraint)
			{
				text = ".";
				text2 = item.GetAttribute("expressionContext", string.Empty);
				if (string.IsNullOrEmpty(text2))
				{
					text2 = ".";
				}
			}
			else
			{
				text = item.GetAttribute("expressionContext", string.Empty);
				if (string.IsNullOrEmpty(text))
				{
					text = ".";
				}
				text2 = ".";
			}
			string attribute2 = item.GetAttribute("expression", string.Empty);
			bool flag;
			string tooltip;
			string message;
			if (string.Equals(customValidationSelector, "xsf:customValidation"))
			{
				XPathNavigator xPathNavigator3 = item.SelectSingleNode("xsf:errorMessage", solutionNamespaceManager);
				if (xPathNavigator3 == null)
				{
					_solution.ConverterLog.Add(ConverterLogId.CustomErrorsConversionErrorMissingErrorMessageFatal, ConverterLogLocation.Manifest(item));
				}
				string attribute3 = xPathNavigator3.GetAttribute("type", string.Empty);
				flag = !string.Equals(attribute3, "modeless");
				if (flag)
				{
					_solution.ConverterLog.Add(ConverterLogId.CustomErrorsConversionErrorModalErrorNotSupported, ConverterLogLocation.Manifest(xPathNavigator3));
				}
				tooltip = xPathNavigator3.GetAttribute("shortMessage", string.Empty);
				message = xPathNavigator3.Value;
			}
			else
			{
				flag = false;
				tooltip = string.Empty;
				message = string.Empty;
			}
			XmlNamespaceManager namespaceManagerFromNavigator = XPathManager.GetNamespaceManagerFromNavigator(item);
			ParsedXPath parsedXPath = _solution.XPathManager.CreateXPath(attribute, namespaceManagerFromNavigator, ConverterLogId.ConverterXPathParsingFailedGenericXsf, ConverterLogLocation.Manifest(item));
			ErrorCondition errorCondition = new ErrorCondition(parsedXPath, _solution.XPathManager.CreateXPath(text, namespaceManagerFromNavigator, ConverterLogId.ConverterXPathParsingFailedValidation, ConverterLogLocation.Manifest(item)), _solution.XPathManager.CreateXPath(text2, namespaceManagerFromNavigator, ConverterLogId.ConverterXPathParsingFailedValidation, ConverterLogLocation.Manifest(item)), _solution.XPathManager.CreateXPath(attribute2, namespaceManagerFromNavigator, ConverterLogId.ConverterXPathParsingFailedValidation, ConverterLogLocation.Manifest(item)), flag, tooltip, message, ++notifierIdCounter, constraint);
			errorConditions.Add(errorCondition);
			string dom = ParsedXPath.GetDom(parsedXPath, shouldNotBeRelative: false);
			((XmlEvent)_solution.DataObjects[dom].InternalXmlEventsManagerAfter[attribute]).Validating += new XmlValidatingEventHandler(errorCondition.Validate);
		}
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		bool result = true;
		ErrorCondition[] errorConditions = _errorConditions;
		foreach (ErrorCondition errorCondition in errorConditions)
		{
			if (!errorCondition.Expression.IsImmutable)
			{
				result = false;
			}
			if (!errorCondition.ExpressionContext.IsImmutable)
			{
				result = false;
			}
			if (!errorCondition.Match.IsImmutable)
			{
				result = false;
			}
		}
		return result;
	}

	internal void AnnotateView(View view)
	{
		ULS.SendTraceTag(5825567u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Entering Calculations.Annotate view {0}", view.Name);
		ErrorCondition[] errorConditions = _errorConditions;
		foreach (ErrorCondition errorCondition in errorConditions)
		{
			if (!errorCondition.Match.IsAbsolutePathExpr)
			{
				_solution.ConverterLog.Add(ConverterLogId.CustomErrorsConversionErrorMissingErrorMessage, ConverterLogLocation.NoInformation());
				continue;
			}
			ParsedXPath targetXPath = ParsedXPath.Combine(errorCondition.Match, errorCondition.ExpressionContext);
			List<SnippetNavigator> list = ViewPathUtils.FindTargetInSnippet(view, targetXPath, errorCondition.Expression, AutoAnnotate.Sources | AutoAnnotate.Target, _solution);
			if (list != null)
			{
				foreach (SnippetNavigator item in list)
				{
					SnippetElement snippetElement = item.SnippetElement;
					string expressionName;
					PostbackReason postbackReason;
					List<SnippetNavigator> list2 = ViewPathUtils.FindSourcesInSnippet(view, item, errorCondition.Expression, out expressionName, AutoAnnotate.Sources | AutoAnnotate.Target, _solution, out postbackReason, isFilterExpression: false);
					if (list2 != null)
					{
						snippetElement.DataActions.Add(DataActionType.DeclarativeValidation, new ValidationTargetDataAction(expressionName, errorCondition.Tooltip, errorCondition.Message));
						CustomControls.DetectCustomControlInExpression(errorCondition.Expression, snippetElement, _solution);
						foreach (SnippetNavigator item2 in list2)
						{
							SnippetElement snippetElement2 = item2.SnippetElement;
							snippetElement2.DataActions.Add(DataActionType.DeclarativeValidation, new ValidationSourceDataAction(ViewPathUtils.CreateViewPath(snippetElement2, item.SnippetElement, item2.VisitedRepeatingSnippets)));
							CustomControls.DetectCustomControlInExpression(errorCondition.Expression, snippetElement2, _solution);
						}
					}
					if (ConstraintType.BlankConstraint == errorCondition.Constraint && snippetElement.BaseControl is CustomControl)
					{
						InfoPathDataBoundControlTargetDataAction dataAction = new InfoPathDataBoundControlTargetDataAction(snippetElement.Id, postBackOnChange: true);
						snippetElement.DataActions.Add(DataActionType.CustomControlPostBack, dataAction);
						((CustomControl)snippetElement.BaseControl).SelectionRequired = true;
					}
				}
			}
			if (ConstraintType.BlankConstraint != errorCondition.Constraint)
			{
				continue;
			}
			targetXPath = ParsedXPath.Combine(errorCondition.Match, errorCondition.ExpressionContextForCannotBeBlank);
			list = ViewPathUtils.FindTargetInSnippet(view, targetXPath, errorCondition.Expression, AutoAnnotate.Sources | AutoAnnotate.Target, _solution);
			if (list == null)
			{
				continue;
			}
			foreach (SnippetNavigator item3 in list)
			{
				SnippetElement snippetElement3 = item3.SnippetElement;
				if (snippetElement3.BaseControl is MultiSelectListBoxContainer)
				{
					SnippetElement parent = snippetElement3.Parent;
					MultiSelectListBoxCollection multiSelectListBoxCollection = parent.BaseControl as MultiSelectListBoxCollection;
					multiSelectListBoxCollection.SelectionRequired = true;
				}
			}
		}
		ULS.SendTraceTag(5825568u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.VerboseEx, "Exiting Calculations.Annotate view {0}", view.Name);
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteObjectArray(_errorConditions);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_errorConditions = reader.ReadObjectArray(delegate(EnhancedBinaryReader innerReader, out ErrorCondition newObject)
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected O, but got Unknown
			newObject = new ErrorCondition(innerReader, _solution);
			string dom = ParsedXPath.GetDom(newObject.Match, shouldNotBeRelative: false);
			((XmlEvent)_solution.DataObjects[dom].InternalXmlEventsManagerAfter[newObject.Match.Token]).Validating += new XmlValidatingEventHandler(newObject.Validate);
		});
	}
}
