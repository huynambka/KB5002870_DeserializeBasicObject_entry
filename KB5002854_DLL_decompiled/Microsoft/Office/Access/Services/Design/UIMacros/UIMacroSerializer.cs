using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Access.ControlModel;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Access.SharedClient.Macros;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.UIMacros;

internal class UIMacroSerializer : IDisposable
{
	private class MacroAction
	{
		private bool m_isAsync;

		private bool m_supportsParameters;

		private List<ArgumentName> m_argumentNames;

		internal bool IsAsync => m_isAsync;

		internal bool SupportsParameters => m_supportsParameters;

		internal List<ArgumentName> ArgumentNames => m_argumentNames;

		internal MacroAction(bool isAsync, bool supportsParameters, List<ArgumentName> argumentNames)
		{
			m_isAsync = isAsync;
			m_supportsParameters = supportsParameters;
			m_argumentNames = argumentNames;
		}
	}

	private static Dictionary<ControlType, List<AccessEvent>> ControlEvents = new Dictionary<ControlType, List<AccessEvent>>
	{
		{
			ControlType.Form,
			new List<AccessEvent>
			{
				AccessEvent.onload,
				AccessEvent.oncurrent
			}
		},
		{
			ControlType.SubForm,
			new List<AccessEvent>()
		},
		{
			ControlType.TextBox,
			new List<AccessEvent>
			{
				AccessEvent.onclick,
				AccessEvent.afterupdate,
				AccessEvent.ondblclick
			}
		},
		{
			ControlType.Button,
			new List<AccessEvent> { AccessEvent.onclick }
		},
		{
			ControlType.ComboBox,
			new List<AccessEvent>
			{
				AccessEvent.afterupdate,
				AccessEvent.ondblclick
			}
		},
		{
			ControlType.ListBox,
			new List<AccessEvent>
			{
				AccessEvent.afterupdate,
				AccessEvent.ondblclick
			}
		},
		{
			ControlType.Label,
			new List<AccessEvent>
			{
				AccessEvent.onclick,
				AccessEvent.ondblclick
			}
		},
		{
			ControlType.Image,
			new List<AccessEvent>
			{
				AccessEvent.onclick,
				AccessEvent.ondblclick
			}
		},
		{
			ControlType.Attachment,
			new List<AccessEvent> { AccessEvent.onclick }
		},
		{
			ControlType.CheckBox,
			new List<AccessEvent> { AccessEvent.afterupdate }
		},
		{
			ControlType.TabControl,
			new List<AccessEvent> { AccessEvent.onchange }
		},
		{
			ControlType.NavigationControl,
			new List<AccessEvent>()
		}
	};

	private static readonly Dictionary<string, MacroAction> Actions = new Dictionary<string, MacroAction>
	{
		{
			"ChangeView",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>
			{
				ArgumentName.Table,
				ArgumentName.View,
				ArgumentName.Where,
				ArgumentName.OrderBy
			})
		},
		{
			"ClosePopup",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"DeleteRecord",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"EditRecord",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"GoToControl",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName> { ArgumentName.ControlName })
		},
		{
			"GoToRecord",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName> { ArgumentName.Record })
		},
		{
			"MessageBox",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName> { ArgumentName.Message })
		},
		{
			"NewRecord",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"OpenPopup",
			new MacroAction(isAsync: false, supportsParameters: true, new List<ArgumentName>
			{
				ArgumentName.View,
				ArgumentName.Where,
				ArgumentName.OrderBy
			})
		},
		{
			"RequeryRecords",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName>
			{
				ArgumentName.Where,
				ArgumentName.OrderBy
			})
		},
		{
			"RunDataMacro",
			new MacroAction(isAsync: true, supportsParameters: true, new List<ArgumentName>
			{
				ArgumentName.MacroName,
				ArgumentName.Where
			})
		},
		{
			"RunMacro",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName> { ArgumentName.MacroName })
		},
		{
			"SaveRecord",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"SetProperty",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName>
			{
				ArgumentName.ControlName,
				ArgumentName.Property,
				ArgumentName.Value
			})
		},
		{
			"SetVariable",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>
			{
				ArgumentName.Variable,
				ArgumentName.Value
			})
		},
		{
			"StopMacro",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"UndoRecord",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>())
		}
	};

	private Application m_app;

	private StringBuilder m_builder;

	private StringBuilder m_childFunctions;

	private XmlReader m_xmlReader;

	private bool m_ownReader = true;

	private string m_rootFunctionName;

	private string m_macroName;

	private bool m_isStandaloneMacro;

	private int m_expressionFunctionsGenerated;

	private StringBuilder ChildFunctions
	{
		get
		{
			if (m_childFunctions == null)
			{
				m_childFunctions = new StringBuilder();
			}
			return m_childFunctions;
		}
	}

	private bool IsStandaloneMacro => m_isStandaloneMacro;

	internal UIMacroSerializer(Application app)
	{
		m_app = app;
	}

	private UIMacroSerializer(Application app, StringBuilder stringBuilder, XmlReader xmlReader)
	{
		m_app = app;
		m_builder = stringBuilder;
		m_xmlReader = xmlReader;
		m_ownReader = false;
	}

	internal static string GenerateNamedMacroFunctionName(string macroName, int macroId)
	{
		return EncodeSpacesInStringUtility.NormalizeString(string.Format(CultureInfo.InvariantCulture, "M{0}_{1}", new object[2]
		{
			macroId,
			EncodeSpacesInStringUtility.EncodeSpacesInString(macroName).ToUpperInvariant()
		}));
	}

	internal static string GenerateEmbeddedMacroFunctionName(string viewName, string controlName, string eventName)
	{
		return SharedHelper.GetEmbeddedUIMacroFunctionName(viewName, controlName, eventName);
	}

	internal static bool IsValidControlEvent(ControlType controlType, string eventName)
	{
		if (ControlEvents.TryGetValue(controlType, out var value) && Enum.TryParse<AccessEvent>(eventName, out var result))
		{
			return value.Contains(result);
		}
		return false;
	}

	public void Dispose()
	{
		CheckDisposeXmlReader();
	}

	internal string SerializeMacro(string macroName, string macroAxl, string functionName, bool isStandaloneMacro)
	{
		m_macroName = macroName;
		m_isStandaloneMacro = isStandaloneMacro;
		return Serialize(macroAxl, functionName);
	}

	private string Serialize(string macroAxl, string functionName)
	{
		m_builder = new StringBuilder(256);
		m_xmlReader = Axl.CreateAxlReader(macroAxl, validate: true);
		if (IsStandaloneMacro)
		{
			RegisterGlobalMacro(m_macroName, functionName);
		}
		m_rootFunctionName = functionName;
		AppendMacroStart(functionName);
		do
		{
			if (!m_xmlReader.Read())
			{
				throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
			}
		}
		while (IsStandaloneMacro && m_xmlReader.NodeType == XmlNodeType.XmlDeclaration);
		if (m_xmlReader.NamespaceURI != "http://schemas.microsoft.com/office/accessservices/2010/12/application" || m_xmlReader.NodeType != XmlNodeType.Element || m_xmlReader.LocalName != "UserInterfaceMacro")
		{
			ULS.SendTraceTag(128594u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Unexpected, "Did not find <UserInterfaceMacro> element or nested <Statements> element as expected.");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		if (!m_xmlReader.IsEmptyElement)
		{
			while (m_xmlReader.Read())
			{
				if (NodeMatches(XmlNodeType.Element, "Statements"))
				{
					SerializeStatements(functionName);
					continue;
				}
				if (NodeMatches(XmlNodeType.EndElement, "UserInterfaceMacro"))
				{
					break;
				}
				ULS.SendTraceTag(128595u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Unexpected, "Did not find closing </Macro> element as expected.");
				throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
			}
		}
		AppendMacroEnd();
		m_rootFunctionName = null;
		CheckDisposeXmlReader();
		if (m_childFunctions != null)
		{
			m_builder.Append(m_childFunctions.ToString());
			m_childFunctions = null;
		}
		return m_builder.ToString();
	}

	private void CheckDisposeXmlReader()
	{
		if (m_xmlReader != null)
		{
			if (m_ownReader)
			{
				m_xmlReader.Close();
				((IDisposable)m_xmlReader).Dispose();
			}
			m_xmlReader = null;
			m_ownReader = true;
		}
	}

	private static Exception NewMacroException(AccessServerMessageId messageId)
	{
		return new MacroException(messageId);
	}

	private static Exception NewMacroException(AccessServerMessageId messageId, params object[] args)
	{
		return new MacroException(messageId, args);
	}

	private static string GenerateFunctionName(string functionNameBase, int suffix)
	{
		return functionNameBase + "_" + suffix.ToString("D", CultureInfo.InvariantCulture);
	}

	private string GetUniqueExpressionFunctionName()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_expression_{1}", new object[2]
		{
			m_rootFunctionName,
			m_expressionFunctionsGenerated++
		});
	}

	private static void InvalidEndElementFound(string caller, string expectedElement)
	{
		ULS.SendTraceTag(1054559u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "UIMacroSerializer.{0}: </{1}> element not found as expected..", caller, expectedElement);
		throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
	}

	private int SerializeStatements(string functionName)
	{
		int num = 0;
		bool flag = false;
		int nextFunctionSuffix = 1;
		int initialFragmentEnd = -1;
		if (m_xmlReader.LocalName != "Statements")
		{
			ULS.SendTraceTag(128597u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Unexpected, "UIMacroSerializer.SerializeStatements: Did not find <Statements> node as expected.");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		if (m_xmlReader.IsEmptyElement)
		{
			return initialFragmentEnd;
		}
		while (m_xmlReader.Read())
		{
			if (NodeMatches(XmlNodeType.Element, "StatementGroup"))
			{
				ReadStartElement("Statements");
				num++;
				continue;
			}
			if (NodeMatches(XmlNodeType.EndElement, "Statements"))
			{
				if (num > 0)
				{
					ReadEndElement("Statements");
					num--;
					continue;
				}
				flag = true;
				break;
			}
			if (NodeMatches(XmlNodeType.Element, "Action"))
			{
				SerializeAction(functionName, ref nextFunctionSuffix, ref initialFragmentEnd);
				continue;
			}
			if (NodeMatches(XmlNodeType.Element, "ConditionalBlock"))
			{
				string functionNameBase = GenerateFunctionName(functionName, nextFunctionSuffix++);
				string text = GenerateFunctionName(functionName, nextFunctionSuffix);
				if (SerializeConditionalBlock(functionNameBase, text))
				{
					if (initialFragmentEnd == -1)
					{
						initialFragmentEnd = m_builder.Length;
					}
					nextFunctionSuffix++;
					AppendFunctionHeader(text);
					AppendFunctionCall("Access.Actions.get_Context().EndConditionalBlock");
				}
				continue;
			}
			if (NodeMatches(XmlNodeType.Element, "Comment"))
			{
				if (m_xmlReader.IsEmptyElement)
				{
					continue;
				}
				m_xmlReader.Read();
				if (!NodeMatches(XmlNodeType.EndElement, "Comment"))
				{
					m_xmlReader.Read();
					if (!NodeMatches(XmlNodeType.EndElement, "Comment"))
					{
						ULS.SendTraceTag(128598u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Unexpected, "Did not find closing </Comment> element as expected.");
						throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
					}
				}
				continue;
			}
			ULS.SendTraceTag(128599u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Unexpected, "Unexpected element encountered.");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		if (!flag)
		{
			ULS.SendTraceTag(128600u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Unexpected, "Did not find closing </Statements> element as expected.");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		return initialFragmentEnd;
	}

	private void SerializeAction(string functionName, ref int nextFunctionSuffix, ref int initialFragmentEnd)
	{
		List<ActionArgument> list = new List<ActionArgument>();
		List<ActionParameter> list2 = null;
		string text = null;
		string text2 = null;
		string text3 = null;
		string attribute = m_xmlReader.GetAttribute("Name");
		if (string.IsNullOrEmpty(attribute))
		{
			ULS.SendTraceTag(128601u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Unexpected, "UIMacroSerializer.SerializeAction: Empty action name found.");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		if (Actions.TryGetValue(attribute, out var value))
		{
			if (!m_xmlReader.IsEmptyElement)
			{
				while (m_xmlReader.Read() && !NodeMatches(XmlNodeType.EndElement, "Action"))
				{
					if (NodeMatches(XmlNodeType.Element, "Argument"))
					{
						ActionArgument item = ReadActionArgument(value, ArgumentType.Literal);
						list.Add(item);
						continue;
					}
					if (NodeMatches(XmlNodeType.Element, "ExpressionArgument"))
					{
						ActionArgument item2 = ReadActionArgument(value, ArgumentType.JavaScriptExpression);
						list.Add(item2);
						continue;
					}
					if (NodeMatches(XmlNodeType.Element, "Parameters"))
					{
						list2 = ReadActionParameters(value);
						continue;
					}
					ULS.SendTraceTag(128602u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeAction: Unexpected child node found under Action element: {0}.", m_xmlReader.LocalName);
					throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
				}
			}
			bool isAsync = value.IsAsync;
			if (isAsync)
			{
				if (attribute == "RunMacro")
				{
					text3 = GenerateFunctionName(functionName, nextFunctionSuffix++);
					AppendPushContinuationFunction(text3);
				}
				text2 = GenerateFunctionName(functionName, nextFunctionSuffix++);
				AppendPushContinuationFunction(text2);
			}
			if (attribute == "StopMacro")
			{
				m_builder.AppendLine("return;");
				return;
			}
			string arg = list.ToArray().ToJSON();
			m_builder.AppendFormat("args = {0};", arg);
			if (list2 != null)
			{
				text = list2.ToArray().ToJSON();
			}
			m_builder.AppendFormat("params = {0};", text ?? "null");
			m_builder.AppendLine();
			m_builder.AppendFormat("Access.Actions.{0}(args, params);", attribute);
			m_builder.AppendLine();
			if (isAsync)
			{
				AppendBlockEnd();
				if (initialFragmentEnd == -1)
				{
					initialFragmentEnd = m_builder.Length;
				}
				AppendFunctionHeader(text2);
				AppendCheckThrowAsyncExceptions();
				if (attribute == "RunMacro")
				{
					AppendFunctionCall("Access.Actions.get_Context().RunQueuedMacros");
					AppendBlockEnd();
					AppendFunctionHeader(text3);
					AppendCheckThrowAsyncExceptions();
				}
			}
			switch (attribute)
			{
			case "ChangeView":
			case "OpenPopup":
			case "ClosePopup":
				m_builder.AppendLine("return;");
				break;
			}
			return;
		}
		ULS.SendTraceTag(128604u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Unexpected, "UIMacroSerializer.SerializeAction: Unknown action name specified.");
		throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAction, attribute);
	}

	private bool SerializeConditionalBlock(string functionNameBase, string epilogueFunction)
	{
		int num = 1;
		bool flag = false;
		if (!ReadStartElement("If"))
		{
			ULS.SendTraceTag(128606u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeConditionalBlock: No <If> element found in <ConditionalBlock>.");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		AppendFunctionCall("Access.Actions.get_Context().BeginConditionalBlock");
		string functionName = GenerateFunctionName(functionNameBase, num++);
		if (SerializeCondition(functionName, epilogueFunction))
		{
			flag = true;
		}
		while (m_xmlReader.Read() && (NodeMatches(XmlNodeType.Element, "ElseIf") || NodeMatches(XmlNodeType.Element, "Else")))
		{
			AppendElse();
			functionName = GenerateFunctionName(functionNameBase, num++);
			if (SerializeCondition(functionName, epilogueFunction))
			{
				flag = true;
			}
		}
		if (!NodeMatches(XmlNodeType.EndElement, "ConditionalBlock"))
		{
			ULS.SendTraceTag(128607u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeConditionalBlock: </ConditionalBlock> element not found as expected.");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		if (flag)
		{
			AppendFunctionCall(epilogueFunction);
			AppendBlockEnd();
		}
		else
		{
			AppendFunctionCall("Access.Actions.get_Context().EndConditionalBlock");
		}
		return flag;
	}

	private bool SerializeCondition(string functionName, string epilogueFunction)
	{
		string localName = m_xmlReader.LocalName;
		bool flag = localName == "If" || localName == "ElseIf";
		bool result = false;
		if (flag)
		{
			if (!ReadStartElement("Condition"))
			{
				ULS.SendTraceTag(128609u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeCondition: No <{0}> found inside <{1}> or <{2}> block.", "Condition", "If", "ElseIf");
				throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
			}
			Microsoft.Office.Access.SharedClient.Expression obj = CreateBrowserExpression();
			if (!ReadEndElement("Condition"))
			{
				InvalidEndElementFound("SerializeCondition", "Condition");
			}
			m_builder.AppendFormat(CultureInfo.InvariantCulture, "if (Access.Actions.EvaluateCondition({0}))", new object[1] { obj.ToJSON() });
		}
		m_xmlReader.Read();
		AppendBlockBegin();
		if (!flag)
		{
			m_builder.AppendFormat(CultureInfo.InvariantCulture, "Access.Actions.get_Context().AddCondition(null);");
		}
		StringBuilder stringBuilder = new StringBuilder();
		using (UIMacroSerializer uIMacroSerializer = new UIMacroSerializer(m_app, stringBuilder, m_xmlReader))
		{
			uIMacroSerializer.m_rootFunctionName = m_rootFunctionName;
			uIMacroSerializer.m_expressionFunctionsGenerated = m_expressionFunctionsGenerated;
			int num = uIMacroSerializer.SerializeStatements(functionName);
			if (num < 0)
			{
				m_builder.Append(stringBuilder.ToString());
			}
			else
			{
				result = true;
				uIMacroSerializer.AppendFunctionCall(epilogueFunction);
				uIMacroSerializer.AppendBlockEnd();
				string text = stringBuilder.ToString();
				m_builder.Append(text.Substring(0, num - 3));
				m_builder.Append("return;");
				ChildFunctions.Append(text.Substring(num));
			}
			if (uIMacroSerializer.m_childFunctions != null)
			{
				ChildFunctions.Append(uIMacroSerializer.m_childFunctions.ToString());
			}
			m_expressionFunctionsGenerated = uIMacroSerializer.m_expressionFunctionsGenerated;
		}
		AppendBlockEnd();
		if (!ReadEndElement(localName))
		{
			ULS.SendTraceTag(128640u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeCondition: </If>, </ElseIf> or </Else> element not found as expected.");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		return result;
	}

	private bool NodeMatches(XmlNodeType nodeType, string name)
	{
		if (m_xmlReader.NodeType == nodeType)
		{
			return m_xmlReader.LocalName == name;
		}
		return false;
	}

	private bool ReadStartElement(string elementName)
	{
		return ReadElement(XmlNodeType.Element, elementName);
	}

	private bool ReadEndElement(string elementName)
	{
		return ReadElement(XmlNodeType.EndElement, elementName);
	}

	private bool ReadElement(XmlNodeType nodeType, string elementName)
	{
		if (m_xmlReader.Read() && m_xmlReader.NamespaceURI == "http://schemas.microsoft.com/office/accessservices/2010/12/application" && m_xmlReader.NodeType == nodeType)
		{
			return m_xmlReader.LocalName == elementName;
		}
		return false;
	}

	private ActionArgument ReadActionArgument(MacroAction macroAction, ArgumentType argType)
	{
		ArgumentName result = ArgumentName.Invalid;
		Microsoft.Office.Access.SharedClient.Expression expression = null;
		string text = null;
		string text2 = m_xmlReader.GetAttribute("Name");
		if (!Enum.TryParse<ArgumentName>(text2, ignoreCase: false, out result))
		{
			ULS.SendTraceTag(128642u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Unexpected, "UIMacroSerializer.ReadActionArgument: Invalid argument name found: {0}", text2);
			text2 = null;
		}
		if (result == ArgumentName.Invalid || !macroAction.ArgumentNames.Contains(result))
		{
			ULS.SendTraceTag(128643u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "UIMacroSerializer.ReadActionArgument: Name not specified or invalid name specified on macro action: {0}.", m_xmlReader.LocalName);
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, result, m_xmlReader.LocalName);
		}
		if (argType == ArgumentType.Literal)
		{
			if (!m_xmlReader.IsEmptyElement)
			{
				if (!m_xmlReader.Read() || m_xmlReader.NodeType != XmlNodeType.Text)
				{
					ULS.SendTraceTag(128644u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "UIMacroSerializer.ReadActionArgument: Error occurred trying to read argument value: {0}.", result);
					throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
				}
				text = m_xmlReader.Value;
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Trim();
				}
				ReadEndElement("Argument");
			}
		}
		else
		{
			expression = ((result != ArgumentName.Where) ? CreateBrowserExpression() : CreateWhereConditionExpression());
			if (!ReadEndElement("ExpressionArgument"))
			{
				InvalidEndElementFound("ReadExpressionArgument", "Expression");
			}
		}
		return new ActionArgument(text2, text, argType, expression);
	}

	private List<ActionParameter> ReadActionParameters(MacroAction action)
	{
		List<ActionParameter> list = new List<ActionParameter>();
		if (!action.SupportsParameters)
		{
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		while (m_xmlReader.Read() && !NodeMatches(XmlNodeType.EndElement, "Parameters"))
		{
			if (NodeMatches(XmlNodeType.Element, "Parameter"))
			{
				list.Add(ReadActionParameter());
				continue;
			}
			if (NodeMatches(XmlNodeType.Element, "OutputParameter"))
			{
				list.Add(ReadActionOutputParameter());
				continue;
			}
			ULS.SendTraceTag(128647u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "UIMacroSerializer.ReadActionParameters: Unexpected child node found under Parameters element: {0}.", m_xmlReader.LocalName);
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		return list;
	}

	private ActionParameter ReadActionParameter()
	{
		ArgumentType argumentType = ArgumentType.Literal;
		Microsoft.Office.Access.SharedClient.Expression expression = null;
		string attribute = m_xmlReader.GetAttribute("Name");
		argumentType = ArgumentType.JavaScriptExpression;
		expression = CreateBrowserExpression();
		if (!ReadEndElement("Parameter"))
		{
			InvalidEndElementFound("ReadActionParameter", "Parameter");
		}
		return new ActionParameter(attribute, null, argumentType, expression);
	}

	private ActionParameter ReadActionOutputParameter()
	{
		ArgumentType type = ArgumentType.Literal;
		string attribute = m_xmlReader.GetAttribute("Name");
		string attribute2 = m_xmlReader.GetAttribute("LocalVarName");
		if (!m_xmlReader.IsEmptyElement)
		{
			ReadEndElement("OutputParameter");
		}
		return new ActionParameter(attribute, attribute2, type, null);
	}

	private void AppendFunctionHeader(string functionName)
	{
		m_builder.AppendFormat("{0} = function() ", functionName);
		m_builder.AppendLine("{");
		m_builder.AppendLine("var args;");
		m_builder.AppendLine("var params;");
	}

	private void AppendMacroStart(string functionName)
	{
		AppendFunctionHeader(functionName);
	}

	private void AppendMacroEnd()
	{
		AppendBlockEnd();
	}

	private void AppendFunctionCall(string functionName)
	{
		m_builder.AppendFormat("{0}();", functionName);
		m_builder.AppendLine();
	}

	private void AppendCheckThrowAsyncExceptions()
	{
		AppendFunctionCall("Access.Actions.get_Context().CheckThrowAsyncExceptions");
	}

	private void AppendPushContinuationFunction(string continuationFunction)
	{
		m_builder.AppendFormat("Access.Actions.get_Context().PushContinuationFunction(\"{0}();\");", continuationFunction);
		m_builder.AppendLine();
	}

	private void AppendElse()
	{
		m_builder.AppendLine(" else ");
	}

	private void AppendBlockBegin()
	{
		m_builder.AppendLine("{");
	}

	private void AppendBlockEnd()
	{
		m_builder.AppendLine("}");
	}

	private void RegisterGlobalMacro(string macroName, string functionName)
	{
		m_builder.AppendFormat("Access.AccessApplication.registerGlobalMacro('{0}','{1}');", macroName, functionName);
		m_builder.AppendLine();
	}

	private Microsoft.Office.Access.SharedClient.Expression CreateBrowserExpression()
	{
		XElement expressionElement = ReadExpressionElement();
		string uniqueExpressionFunctionName = GetUniqueExpressionFunctionName();
		ChildFunctions.AppendLine(ExpressionSerializer.SerializeExpression(expressionElement, uniqueExpressionFunctionName, out var originalExpression));
		Microsoft.Office.Access.SharedClient.Expression expression = new Microsoft.Office.Access.SharedClient.Expression();
		expression.ExpressionScript = uniqueExpressionFunctionName + "();";
		expression.OriginalExpression = originalExpression;
		return expression;
	}

	private Microsoft.Office.Access.SharedClient.Expression CreateWhereConditionExpression()
	{
		XElement expression = ReadExpressionElement();
		string expressionScript;
		try
		{
			expressionScript = ExpressionService.SerializeAxlToScript(expression);
		}
		catch (ExpressionException ex)
		{
			ULS.SendTraceTag(5825685u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "UIMacroSerializer.CreateWhereConditionExpression: Incorrectly formed Where condition.");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl, ex);
		}
		Microsoft.Office.Access.SharedClient.Expression expression2 = new Microsoft.Office.Access.SharedClient.Expression();
		expression2.ExpressionScript = expressionScript;
		expression2.OriginalExpression = ExpressionAxlReader.GetOriginalExpression(expression);
		return expression2;
	}

	private XElement ReadExpressionElement()
	{
		if (!ReadStartElement("Expression"))
		{
			ULS.SendTraceTag(1054558u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "UIMacroSerializer.{0}: <{1}> element not found as expected..", "CreateBrowserExpression", "Expression");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		XElement result;
		using (XmlReader reader = m_xmlReader.ReadSubtree())
		{
			result = XElement.Load(reader);
		}
		if (!NodeMatches(XmlNodeType.EndElement, "Expression"))
		{
			InvalidEndElementFound("CreateBrowserExpression", "Expression");
		}
		return result;
	}
}
