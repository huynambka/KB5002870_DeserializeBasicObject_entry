using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Query.Compiler;
using Microsoft.Office.Access.Server.UI;
using Microsoft.Office.Access.Server.UI.Macros;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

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

	private const string OpenFormActionName = "OpenForm";

	private const string OpenReportActionName = "OpenReport";

	private const string OnErrorActionName = "OnError";

	private const string RunMacroActionName = "RunMacro";

	private const string StopMacroActionName = "StopMacro";

	private const string WindowModeDialog = "Dialog";

	private static Dictionary<ControlType, List<AccessEvent>> s_controlEvents = new Dictionary<ControlType, List<AccessEvent>>
	{
		{
			ControlType.Form,
			new List<AccessEvent>
			{
				AccessEvent.OnLoad,
				AccessEvent.OnCurrent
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
				AccessEvent.OnClick,
				AccessEvent.AfterUpdate,
				AccessEvent.OnDblClick
			}
		},
		{
			ControlType.Button,
			new List<AccessEvent> { AccessEvent.OnClick }
		},
		{
			ControlType.ComboBox,
			new List<AccessEvent>
			{
				AccessEvent.AfterUpdate,
				AccessEvent.OnDblClick
			}
		},
		{
			ControlType.ListBox,
			new List<AccessEvent>
			{
				AccessEvent.AfterUpdate,
				AccessEvent.OnDblClick
			}
		},
		{
			ControlType.Label,
			new List<AccessEvent>
			{
				AccessEvent.OnClick,
				AccessEvent.OnDblClick
			}
		},
		{
			ControlType.Image,
			new List<AccessEvent>
			{
				AccessEvent.OnClick,
				AccessEvent.OnDblClick
			}
		},
		{
			ControlType.Attachment,
			new List<AccessEvent> { AccessEvent.OnClick }
		},
		{
			ControlType.CheckBox,
			new List<AccessEvent> { AccessEvent.AfterUpdate }
		},
		{
			ControlType.TabControl,
			new List<AccessEvent> { AccessEvent.OnChange }
		},
		{
			ControlType.NavigationControl,
			new List<AccessEvent>()
		}
	};

	private static Dictionary<string, MacroAction> s_actions = new Dictionary<string, MacroAction>
	{
		{
			"MessageBox",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName> { ArgumentName.Message })
		},
		{
			"OpenForm",
			new MacroAction(isAsync: false, supportsParameters: true, new List<ArgumentName>
			{
				ArgumentName.FormName,
				ArgumentName.WhereCondition,
				ArgumentName.DataMode,
				ArgumentName.WindowMode
			})
		},
		{
			"OpenReport",
			new MacroAction(isAsync: false, supportsParameters: true, new List<ArgumentName>
			{
				ArgumentName.ReportName,
				ArgumentName.WhereCondition,
				ArgumentName.WindowMode
			})
		},
		{
			"BrowseTo",
			new MacroAction(isAsync: true, supportsParameters: true, new List<ArgumentName>
			{
				ArgumentName.ObjectType,
				ArgumentName.ObjectName,
				ArgumentName.PathToSubformControl,
				ArgumentName.WhereCondition,
				ArgumentName.Page,
				ArgumentName.DataMode
			})
		},
		{
			"GoToRecord",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName> { ArgumentName.Record })
		},
		{
			"SetTempVar",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>
			{
				ArgumentName.Name,
				ArgumentName.Expression
			})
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
			"SetLocalVar",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>
			{
				ArgumentName.Name,
				ArgumentName.Expression
			})
		},
		{
			"RunDataMacro",
			new MacroAction(isAsync: true, supportsParameters: true, new List<ArgumentName>
			{
				ArgumentName.MacroName,
				ArgumentName.WhereCondition
			})
		},
		{
			"RunMacro",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName> { ArgumentName.MacroName })
		},
		{
			"SetFilter",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName>
			{
				ArgumentName.WhereCondition,
				ArgumentName.ControlName
			})
		},
		{
			"SetOrderBy",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName>
			{
				ArgumentName.OrderBy,
				ArgumentName.ControlName
			})
		},
		{
			"Requery",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName> { ArgumentName.ControlName })
		},
		{
			"GoToControl",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName> { ArgumentName.ControlName })
		},
		{
			"CloseWindow",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"StopMacro",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"StopAllMacros",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"DeleteRecord",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"SaveRecord",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"UndoRecord",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"OnError",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>
			{
				ArgumentName.Goto,
				ArgumentName.MacroName
			})
		},
		{
			"RemoveTempVar",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName> { ArgumentName.Name })
		},
		{
			"RemoveAllTempVars",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"ClearMacroError",
			new MacroAction(isAsync: false, supportsParameters: false, new List<ArgumentName>())
		},
		{
			"RefreshRecord",
			new MacroAction(isAsync: true, supportsParameters: false, new List<ArgumentName>())
		}
	};

	private SPWeb m_web;

	private int m_lcid;

	private ICollection<string> m_references;

	private StringBuilder m_builder;

	private StringBuilder m_childFunctions;

	private XmlReader m_xmlReader;

	private bool m_ownReader = true;

	private string m_rootFunctionName;

	private string m_macroName;

	private bool m_isStandaloneMacro;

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

	internal UIMacroSerializer(SPWeb web, int lcid, ICollection<string> references)
	{
		m_web = web;
		m_lcid = lcid;
		m_references = references;
	}

	private UIMacroSerializer(SPWeb web, int lcid, ICollection<string> references, StringBuilder stringBuilder, XmlReader xmlReader)
	{
		m_web = web;
		m_lcid = lcid;
		m_references = references;
		m_builder = stringBuilder;
		m_xmlReader = xmlReader;
		m_ownReader = false;
	}

	internal static string GenerateMacroFunctionName(string macroName, int macroId)
	{
		return NormalizeJavaScriptName(string.Format(CultureInfo.CurrentCulture, "M{0}_{1}", new object[2]
		{
			macroId,
			macroName.ToUpperInvariant()
		}));
	}

	internal static string NormalizeJavaScriptName(string name)
	{
		char[] array = name.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			char c = array[i];
			if (c == ' ' || (char.IsPunctuation(c) && c != '_'))
			{
				array[i] = '_';
			}
		}
		return new string(array);
	}

	internal static bool IsValidControlEvent(ControlType controlType, string eventName)
	{
		if (s_controlEvents.TryGetValue(controlType, out var value))
		{
			AccessEvent item;
			try
			{
				item = (AccessEvent)Enum.Parse(typeof(AccessEvent), eventName);
			}
			catch (ArgumentException)
			{
				return false;
			}
			return value.Contains(item);
		}
		return false;
	}

	internal static bool ProcessWhereCondition(string whereCondition, bool uiMacro, out string javascriptExpression)
	{
		object result = null;
		javascriptExpression = null;
		if (string.IsNullOrEmpty(whereCondition))
		{
			return false;
		}
		whereCondition = whereCondition.Trim();
		if (!AbstractSyntaxTreeNode.CreateTree(CompilerContext.AstFunctions, 0, whereCondition, null, out result))
		{
			ULS.SendTraceTag(880114277u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "UIMacroSerializer.ProcessWhereCondition: Failed to parse restriction into an AST. '{0}'", whereCondition);
			throw NewMacroException(AccessServerMessageId.MacroExecutionException_FailedToEvaluateExpression, whereCondition, string.Empty);
		}
		if (!(result is AbstractSyntaxTreeNode node))
		{
			ULS.SendTraceTag(880114278u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "UIMacroSerializer.ProcessWhereCondition: Successfully created AST but root node was invalid. '{0}'", whereCondition);
			throw NewMacroException(AccessServerMessageId.MacroExecutionException_FailedToEvaluateExpression, whereCondition, string.Empty);
		}
		WhereConditionAstToJavaScript whereConditionAstToJavaScript = new WhereConditionAstToJavaScript(uiMacro);
		javascriptExpression = whereConditionAstToJavaScript.GetExpression(node);
		return whereConditionAstToJavaScript.HasFormReferences;
	}

	public void Dispose()
	{
		CheckDisposeXmlReader();
	}

	internal string SerializeReference(string objectName, string controlName, string eventName, string referencedMacro, string functionName)
	{
		string format = "<{0} xmlns=\"{1}\">\r\n\t\t\t\t\t\t\t\t\t\t\t<{2}>\r\n\t\t\t\t\t\t\t\t\t\t\t\t<{3} {4}=\"{5}\">\r\n\t\t\t\t\t\t\t\t\t\t\t\t\t<{6} {7}=\"{8}\">{9}</{6}>\r\n\t\t\t\t\t\t\t\t\t\t\t\t</{3}>\r\n\t\t\t\t\t\t\t\t\t\t\t</{2}>\r\n\t\t\t\t\t\t\t\t\t\t</{0}>";
		AddMacroReferences(referencedMacro);
		return SerializeEmbeddedMacro(objectName, controlName, eventName, string.Format(CultureInfo.CurrentCulture, format, "UserInterfaceMacro", "http://schemas.microsoft.com/office/accessservices/2009/11/application", "Statements", "Action", "Name", "RunMacro", "Argument", "Name", ArgumentName.MacroName, referencedMacro), functionName);
	}

	internal string SerializeEmbeddedMacro(string objectName, string controlName, string eventName, string macroAxl, string functionName)
	{
		string text = StringManager.GetString(StringManager.StringId.MacroType_EmbeddedMacro, StringManager.EncodingType.NoEncoding);
		if (string.IsNullOrEmpty(controlName))
		{
			m_macroName = string.Format(CultureInfo.CurrentCulture, "{0} : {1} : {2}", new object[3] { objectName, eventName, text });
		}
		else
		{
			m_macroName = string.Format(CultureInfo.CurrentCulture, "{0} : {1} : {2} : {3}", objectName, controlName, eventName, text);
		}
		m_isStandaloneMacro = false;
		return Serialize(macroAxl, functionName);
	}

	internal string SerializeStandaloneMacro(string macroName, string macroAxl, string functionName)
	{
		m_macroName = macroName;
		m_isStandaloneMacro = true;
		return Serialize(macroAxl, functionName);
	}

	private string Serialize(string macroAxl, string functionName)
	{
		m_builder = new StringBuilder(256);
		m_xmlReader = Axl.CreateAxlReader(macroAxl, validate: true);
		if (IsStandaloneMacro)
		{
			RegisterGlobalMacro(m_macroName, null, functionName);
		}
		m_rootFunctionName = functionName;
		AppendMacroStart(functionName);
		int length = m_builder.Length;
		do
		{
			if (!m_xmlReader.Read())
			{
				throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
			}
		}
		while (IsStandaloneMacro && m_xmlReader.NodeType == XmlNodeType.XmlDeclaration);
		if (m_xmlReader.NamespaceURI != "http://schemas.microsoft.com/office/accessservices/2009/11/application" || m_xmlReader.NodeType != XmlNodeType.Element || m_xmlReader.LocalName != "UserInterfaceMacro")
		{
			ULS.SendTraceTag(862662767u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "Did not find <Macro> element or nested <Statements> element as expected.");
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
				if (NodeMatches(XmlNodeType.Element, "Sub"))
				{
					if (!m_xmlReader.IsEmptyElement)
					{
						string attribute = m_xmlReader.GetAttribute("Name");
						string text = GenerateSubMacroFunctionName(attribute);
						if (m_builder.Length == length)
						{
							AppendFunctionCall(text);
						}
						AppendMacroEnd();
						SerializeSubMacro(attribute, text);
					}
					continue;
				}
				if (NodeMatches(XmlNodeType.EndElement, "UserInterfaceMacro"))
				{
					break;
				}
				ULS.SendTraceTag(862662770u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "Did not find closing </Macro> element as expected.");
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

	private string GenerateSubMacroFunctionName(string subMacroName)
	{
		return NormalizeJavaScriptName(string.Format(CultureInfo.CurrentCulture, "{0}_{1}", new object[2]
		{
			m_rootFunctionName,
			subMacroName.ToUpperInvariant()
		}));
	}

	private static Exception NewMacroException(AccessServerMessageId messageId)
	{
		return new MacroException(messageId);
	}

	private static Exception NewMacroException(AccessServerMessageId messageId, params object[] args)
	{
		return new MacroException(messageId, args);
	}

	private int SerializeSubMacro(string subMacroName, string subFunctionName)
	{
		if (m_xmlReader.LocalName != "Sub")
		{
			ULS.SendTraceTag(1647471158u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "UIMacroSerializer.SerializeSubMacro: Did not find <Sub> node as expected.");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		if (IsStandaloneMacro)
		{
			RegisterGlobalMacro(m_macroName, subMacroName, subFunctionName);
		}
		AppendMacroStart(subFunctionName);
		ReadStartElement("Statements");
		int result = SerializeStatements(subFunctionName);
		ReadEndElement("Sub");
		return result;
	}

	private int SerializeStatements(string functionName)
	{
		int num = 0;
		bool flag = false;
		int nextFunctionSuffix = 1;
		int initialFragmentEnd = -1;
		if (m_xmlReader.LocalName != "Statements")
		{
			ULS.SendTraceTag(926036600u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "UIMacroSerializer.SerializeStatements: Did not find <Statements> node as expected.");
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
				if (!m_xmlReader.IsEmptyElement)
				{
					m_xmlReader.Read();
					m_xmlReader.Read();
					if (!NodeMatches(XmlNodeType.EndElement, "Comment"))
					{
						ULS.SendTraceTag(1633825653u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "Did not find closing </Comment> element as expected.");
						throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
					}
				}
				continue;
			}
			ULS.SendTraceTag(862662768u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "Unexpected element encountered.");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		if (!flag)
		{
			ULS.SendTraceTag(862662769u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "Did not find closing </Statements> element as expected.");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		return initialFragmentEnd;
	}

	private void SerializeAction(string functionName, ref int nextFunctionSuffix, ref int initialFragmentEnd)
	{
		List<ActionArgument> list = new List<ActionArgument>();
		List<ActionParameter> list2 = null;
		string text = null;
		bool flag = false;
		string text2 = null;
		string text3 = null;
		string attribute = m_xmlReader.GetAttribute("Name");
		if (string.IsNullOrEmpty(attribute))
		{
			ULS.SendTraceTag(862662771u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "UIMacroSerializer.SerializeAction: Empty action name found.");
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		if (s_actions.TryGetValue(attribute, out var value))
		{
			if (!m_xmlReader.IsEmptyElement)
			{
				while (m_xmlReader.Read() && !NodeMatches(XmlNodeType.EndElement, "Action"))
				{
					if (NodeMatches(XmlNodeType.Element, "Argument"))
					{
						ActionArgument item = ReadActionArgument(value);
						list.Add(item);
						continue;
					}
					if (NodeMatches(XmlNodeType.Element, "Parameters"))
					{
						list2 = ReadActionParameters(value);
						continue;
					}
					ULS.SendTraceTag(862662772u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeAction: Unexpected child node found under Action element: {0}.", m_xmlReader.LocalName);
					throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
				}
			}
			if (attribute == "OnError")
			{
				string argumentValue = GetArgumentValue(list, ArgumentName.Goto);
				if (argumentValue == "Macro Name")
				{
					string argumentValue2 = GetArgumentValue(list, ArgumentName.MacroName);
					if (!string.IsNullOrEmpty(argumentValue2))
					{
						m_builder.AppendFormat("Access.Actions.SetMacroName('{0}');", m_macroName);
						m_builder.AppendLine();
						argumentValue2 = string.Format(CultureInfo.CurrentCulture, "{0}.{1}", new object[2]
						{
							GenerateSubMacroFunctionName(argumentValue2),
							argumentValue2
						});
						SetArgumentValue(list, ArgumentName.MacroName, argumentValue2);
					}
				}
			}
			if (attribute == "OpenForm" || attribute == "OpenReport")
			{
				string argumentValue3 = GetArgumentValue(list, ArgumentName.WindowMode);
				if (argumentValue3 == "Dialog")
				{
					flag = true;
				}
				else if (attribute == "OpenForm" && !string.IsNullOrEmpty(argumentValue3))
				{
					throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
				}
			}
			else
			{
				flag = value.IsAsync;
			}
			if (flag)
			{
				if (attribute == "RunMacro")
				{
					text3 = GenerateFunctionName(functionName, nextFunctionSuffix++);
					AppendPushContinuationFunction(text3);
					AddMacroReferences(GetArgumentValue(list, ArgumentName.MacroName));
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
			if (flag)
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
			return;
		}
		ULS.SendTraceTag(862662775u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "UIMacroSerializer.SerializeAction: Unknown action name specified.");
		throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAction, attribute);
	}

	private bool SerializeConditionalBlock(string functionNameBase, string epilogueFunction)
	{
		int num = 1;
		bool flag = false;
		if (!ReadStartElement("If"))
		{
			ULS.SendTraceTag(926036833u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeConditionalBlock: No <If> element found in <ConditionalBlock>.");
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
			ULS.SendTraceTag(926036834u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeConditionalBlock: </ConditionalBlock> element not found as expected.");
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
		string text = null;
		if (flag)
		{
			if (!ReadStartElement("Condition"))
			{
				ULS.SendTraceTag(926036836u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeCondition: No <Condition> found inside <If> or <ElseIf> block.");
				throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
			}
			if (!m_xmlReader.Read() || m_xmlReader.NodeType != XmlNodeType.Text)
			{
				ULS.SendTraceTag(926036838u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeCondition: Invalid <Condition> block found.");
				throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
			}
			text = m_xmlReader.Value;
			if (!ReadEndElement("Condition"))
			{
				ULS.SendTraceTag(926036839u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeCondition: </Condition> element not found as expected.");
				throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
			}
			Expression obj = CreateBrowserExpression(text);
			m_builder.AppendFormat("if (Access.Actions.EvaluateCondition({0}, '{1}'))", obj.ToJSON(), SPHttpUtility.EcmaScriptStringLiteralEncode(text));
		}
		m_xmlReader.Read();
		AppendBlockBegin();
		if (!flag)
		{
			m_builder.AppendFormat("Access.Actions.get_Context().AddCondition(null);");
		}
		StringBuilder stringBuilder = new StringBuilder();
		using (UIMacroSerializer uIMacroSerializer = new UIMacroSerializer(m_web, m_lcid, m_references, stringBuilder, m_xmlReader))
		{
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
				string text2 = stringBuilder.ToString();
				m_builder.Append(text2.Substring(0, num - 3));
				m_builder.Append("return;");
				ChildFunctions.Append(text2.Substring(num));
			}
			if (uIMacroSerializer.m_childFunctions != null)
			{
				ChildFunctions.Append(uIMacroSerializer.m_childFunctions.ToString());
			}
		}
		AppendBlockEnd();
		if (!ReadEndElement(localName))
		{
			ULS.SendTraceTag(926036842u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeCondition: </If>, </ElseIf> or </Else> element not found as expected.");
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
		if (m_xmlReader.Read() && m_xmlReader.NamespaceURI == "http://schemas.microsoft.com/office/accessservices/2009/11/application" && m_xmlReader.NodeType == nodeType)
		{
			return m_xmlReader.LocalName == elementName;
		}
		return false;
	}

	private ActionArgument ReadActionArgument(MacroAction macroAction)
	{
		ArgumentName argumentName = ArgumentName.Invalid;
		string javascriptExpression = null;
		ArgumentType type = ArgumentType.Literal;
		Expression expression = null;
		string text = m_xmlReader.GetAttribute("Name");
		try
		{
			argumentName = (ArgumentName)Enum.Parse(typeof(ArgumentName), text, ignoreCase: false);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(880114279u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "UIMacroSerializer.SerializeAction: Invalid argument name found: {0}", text);
			text = null;
		}
		if (argumentName == ArgumentName.Invalid || !macroAction.ArgumentNames.Contains(argumentName))
		{
			ULS.SendTraceTag(862662773u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeAction: Name not specified or invalid name specified on macro action: {0}.", m_xmlReader.LocalName);
			throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, argumentName, m_xmlReader.LocalName);
		}
		if (!m_xmlReader.IsEmptyElement)
		{
			if (!m_xmlReader.Read() || m_xmlReader.NodeType != XmlNodeType.Text)
			{
				ULS.SendTraceTag(862662774u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "UIMacroSerializer.SerializeAction: Error occurred trying to read argument value: {0}.", argumentName);
				throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
			}
			javascriptExpression = m_xmlReader.Value;
			if (!string.IsNullOrEmpty(javascriptExpression))
			{
				javascriptExpression = javascriptExpression.Trim();
			}
			ReadEndElement("Argument");
		}
		if (argumentName == ArgumentName.WhereCondition)
		{
			ProcessWhereCondition(javascriptExpression, uiMacro: true, out javascriptExpression);
			type = ArgumentType.JavaScriptExpression;
		}
		else if (javascriptExpression != null && javascriptExpression.Length > 0 && javascriptExpression[0] == '=')
		{
			type = ArgumentType.AbstractSyntaxTree;
			expression = CreateBrowserExpression(javascriptExpression);
		}
		return new ActionArgument(text, javascriptExpression, type, expression);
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
			if (!NodeMatches(XmlNodeType.Element, "Parameter"))
			{
				ULS.SendTraceTag(1647917418u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "UIMacroSerializer.ReadActionParameters: Unexpected child node found under Parameters element: {0}.", m_xmlReader.LocalName);
				throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
			}
			list.Add(ReadActionParameter());
		}
		return list;
	}

	private ActionParameter ReadActionParameter()
	{
		ArgumentType type = ArgumentType.Literal;
		Expression expression = null;
		string attribute = m_xmlReader.GetAttribute("Name");
		string attribute2 = m_xmlReader.GetAttribute("Value");
		if (!m_xmlReader.IsEmptyElement)
		{
			ReadEndElement("Argument");
		}
		if (attribute2 != null && attribute2.Length > 0 && attribute2[0] == '=')
		{
			type = ArgumentType.AbstractSyntaxTree;
			expression = CreateBrowserExpression(attribute2);
		}
		return new ActionParameter(attribute, attribute2, type, expression);
	}

	private void AppendFunctionHeader(string functionName)
	{
		m_builder.AppendFormat("function {0}() ", functionName);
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
		m_builder.AppendFormat("Access.Actions.get_Context().PushContinuationFunction({0});", continuationFunction);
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

	private void RegisterGlobalMacro(string macroName, string subMacroName, string functionName)
	{
		m_builder.AppendFormat("Access.AccessApplication.registerGlobalMacro('{0}", macroName);
		if (subMacroName != null)
		{
			m_builder.AppendFormat(".{0}", subMacroName);
		}
		m_builder.AppendFormat("','{0}');", functionName);
		m_builder.AppendLine();
	}

	private Expression CreateBrowserExpression(string excelExpression)
	{
		if (!AbstractSyntaxTreeNode.TranslateExpressionToScript(excelExpression, null, 0, out var script, out var argumentNames))
		{
			ULS.SendTraceTag(964112484u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "UIMacroSerializer.CreateBrowserExpression: Invalid expression detected '{0}'.", excelExpression);
			if (!AbstractSyntaxTreeNode.TranslateExpressionToScript("=#VALUE!", null, 0, out script, out argumentNames))
			{
				ULS.SendTraceTag(964112485u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "UIMacroSerializer.CreateBrowserExpression: Could not create error expression tree.");
				throw NewMacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
			}
		}
		if (m_references != null && argumentNames != null)
		{
			for (int i = 0; i < argumentNames.Length; i++)
			{
				AddReference(argumentNames[i]);
			}
		}
		return new Expression(script, argumentNames);
	}

	private static string GenerateFunctionName(string functionNameBase, int suffix)
	{
		return functionNameBase + "_" + suffix.ToString("D", CultureInfo.InvariantCulture);
	}

	private static string GetArgumentValue(List<ActionArgument> args, ArgumentName argumentName)
	{
		string text = argumentName.ToString();
		for (int i = 0; i < args.Count; i++)
		{
			if (args[i].Name == text)
			{
				return args[i].Value;
			}
		}
		return null;
	}

	private static void SetArgumentValue(List<ActionArgument> args, ArgumentName argumentName, string argumentValue)
	{
		string text = argumentName.ToString();
		for (int i = 0; i < args.Count; i++)
		{
			if (args[i].Name == text)
			{
				args[i].Value = argumentValue;
			}
		}
	}

	private void AddReference(string reference)
	{
		if (!reference.StartsWith("Forms!", StringComparison.OrdinalIgnoreCase) && !reference.StartsWith("TempVars!", StringComparison.OrdinalIgnoreCase) && !m_references.Contains(reference))
		{
			m_references.Add(reference);
		}
	}

	private void AddMacroReferences(string macroName)
	{
		if (string.IsNullOrEmpty(macroName))
		{
			return;
		}
		ULS.SendTraceTag(1701541426u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "UIMacroSerializer.AddMacroReferences: Adding references from macro: '{0}'", macroName);
		if (!StringUtilities.ParseObjectAndProperty(macroName, out var objectName, out var _))
		{
			objectName = macroName;
		}
		MSysAso mSysAso = new MSysAso(m_web);
		MSysAsoItem mSysAsoItem = (MSysAsoItem)mSysAso.FindItem(objectName, AccessServerObjectType.Macro);
		if (mSysAsoItem == null)
		{
			return;
		}
		List<string> list = MacroObjectHandler.DeserializeReferences(mSysAsoItem);
		if (list == null)
		{
			return;
		}
		foreach (string item in list)
		{
			AddReference(item);
		}
	}
}
