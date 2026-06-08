using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros;

internal class AxlToTSqlContext : IDisposable
{
	private class DataMacroReferenceResolver : IExpressionReferenceAndTypeResolver, IExpressionResolver
	{
		private AxlToTSqlContext m_context;

		private DataContextFrame m_whereConditionContextFrame;

		public DataMacroReferenceResolver(AxlToTSqlContext context, DataContextFrame whereConditionContextFrame)
		{
			m_context = context;
			m_whereConditionContextFrame = whereConditionContextFrame;
		}

		public void ResolveReference(string referenceName, bool isUpdateFunctionArgument, out string variableName, out TypeInformation typeInfo, out bool isParameter)
		{
			isParameter = false;
			string alias;
			string nameWithAlias = StringUtilities.GetNameWithAlias(referenceName, allowFiveParts: true, out alias);
			if (isUpdateFunctionArgument)
			{
				if (m_context.IsFieldInSameContext(m_context.GetFrameByAlias(m_context.HostingTableObject.Name), alias, nameWithAlias, out typeInfo))
				{
					variableName = nameWithAlias;
					return;
				}
				ULS.SendTraceTag(1127575u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "The argument in UPDATE() function is invalid: '{0}'", referenceName);
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidIdentifier, MacroCompilationUtility.GetObjectName(m_context), referenceName);
			}
			if (string.IsNullOrEmpty(alias))
			{
				if (m_context.VariableList.IsDeclaredLocalVar(nameWithAlias))
				{
					typeInfo = m_context.VariableList.LocalVars[nameWithAlias];
					variableName = nameWithAlias;
					isParameter = true;
					return;
				}
				if (m_context.VariableList.IsDeclaredReturnVar(nameWithAlias))
				{
					typeInfo = m_context.VariableList.ReturnVars[nameWithAlias];
					variableName = nameWithAlias;
					isParameter = true;
					return;
				}
				if (m_context.VariableList.IsDeclaredInputParameter(nameWithAlias))
				{
					typeInfo = m_context.VariableList.InputParameters[nameWithAlias];
					variableName = nameWithAlias;
					isParameter = true;
					return;
				}
			}
			if (m_whereConditionContextFrame != null && m_context.IsFieldInSameContext(m_whereConditionContextFrame, alias, nameWithAlias, out typeInfo))
			{
				variableName = SqlSecurity.EscapeIdentifier(nameWithAlias);
				return;
			}
			variableName = m_context.GetTempVarByFieldName(alias, nameWithAlias, out typeInfo).ToString();
			isParameter = true;
		}
	}

	private const int DataContextNestingLimit = 20;

	private Stack<DataContextFrame> m_dataContextStack;

	private DataMacro m_dataMacro;

	private int m_cursorCount;

	private int m_tempVarCount;

	private string m_aliasForEditRecord;

	private VariableList m_variableList;

	private IDictionary<string, TempVariable> m_outputFromRunDataMacro;

	private AccessObjectSchemaStore m_objectSchemaCache;

	private bool m_isNewMacro;

	private Table m_hostingTableObject;

	private SecureSqlCommand m_command;

	private string m_macroNameLocalized;

	public Stack<DataContextFrame> DataContext => m_dataContextStack;

	public DataMacro DataMacro => m_dataMacro;

	public bool IsNewMacro => m_isNewMacro;

	public Table HostingTableObject => m_hostingTableObject;

	public int CursorCount
	{
		get
		{
			return m_cursorCount;
		}
		set
		{
			m_cursorCount = value;
		}
	}

	public string AliasForEditRecord
	{
		get
		{
			return m_aliasForEditRecord;
		}
		set
		{
			m_aliasForEditRecord = value;
		}
	}

	public VariableList VariableList
	{
		get
		{
			return m_variableList;
		}
		set
		{
			m_variableList = value;
		}
	}

	public string MacroNameLocalized
	{
		get
		{
			return m_macroNameLocalized;
		}
		set
		{
			m_macroNameLocalized = value;
		}
	}

	public IDictionary<string, TempVariable> OutputFromRunDataMacro
	{
		get
		{
			return m_outputFromRunDataMacro;
		}
		set
		{
			m_outputFromRunDataMacro = value;
		}
	}

	public AccessObjectSchemaStore ObjectSchemaCache
	{
		get
		{
			return m_objectSchemaCache;
		}
		set
		{
			m_objectSchemaCache = value;
		}
	}

	public SecureSqlCommand ActiveCommand => m_command;

	public AxlToTSqlContext(DataMacro dataMacro, bool isNewMacro = true, Table hostingTableObject = null, SecureSqlCommand command = null)
	{
		m_dataContextStack = new Stack<DataContextFrame>(20);
		m_dataMacro = dataMacro;
		m_cursorCount = 0;
		m_tempVarCount = 0;
		m_aliasForEditRecord = null;
		m_variableList = new VariableList();
		m_outputFromRunDataMacro = new Dictionary<string, TempVariable>();
		m_objectSchemaCache = new AccessObjectSchemaStore(ContextScope.Current.Application, ContextScope.Current.User);
		m_isNewMacro = isNewMacro;
		m_hostingTableObject = hostingTableObject;
		m_command = command;
	}

	public void PopupTopFrame()
	{
		m_dataContextStack.Pop();
	}

	public void PushToDataContextStack(string objectName, string alias)
	{
		DataContextFrame frame = new DataContextFrame(objectName, alias);
		PushToDataContextStack(frame);
	}

	public void PushToDataContextStack(DataContextFrame frame)
	{
		if (m_dataContextStack.Count < 20)
		{
			m_dataContextStack.Push(frame);
			return;
		}
		ULS.SendTraceTag(128403u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Data context stack depth limit {0} is reached", 20);
		throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_MacroCallStackDepthExceeded);
	}

	public DataContextFrame GetTopDataContextFrame()
	{
		if (m_dataContextStack.Count != 0)
		{
			return m_dataContextStack.Peek();
		}
		ULS.SendTraceTag(128404u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "EditRecord/DeleteRecord cannot be at the root level of any Named Data Macro.");
		throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_UpdateRecordInNDM);
	}

	public DataContextFrame GetFrameByAlias(string alias)
	{
		if (m_dataContextStack.Count != 0)
		{
			try
			{
				return m_dataContextStack.First((DataContextFrame f) => SqlIdentifierComparer.Comparer.Equals(alias, f.Alias));
			}
			catch
			{
				ULS.SendTraceTag(128405u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Alias '{0}' couldn't be found in the current data context", alias);
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAlias, alias);
			}
		}
		ULS.SendTraceTag(128406u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "No default data context available for Named Data Macro");
		throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAlias, alias);
	}

	public DataContextFrame GetDefaultFrame(string alias)
	{
		if (!string.IsNullOrEmpty(alias))
		{
			return GetFrameByAlias(alias);
		}
		return GetTopDataContextFrame();
	}

	public DataContextFrame NewContextFrame(XElement dataNode)
	{
		string singleChildValue = MacroCompilationUtility.GetSingleChildValue(dataNode, "Reference", isRequired: true);
		string text = MacroCompilationUtility.GetAttribute(dataNode, "Alias");
		if (string.IsNullOrEmpty(text))
		{
			text = singleChildValue;
		}
		DataContextFrame dataContextFrame = new DataContextFrame(singleChildValue, text);
		XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(dataNode, "WhereCondition");
		SqlString whereCondition;
		if (singleChildByName != null)
		{
			XElement singleChildByName2 = MacroCompilationUtility.GetSingleChildByName(singleChildByName, "Expression", isRequired: true);
			dataContextFrame.OriginalWhereCondition = "WHERE " + MacroCompilationUtility.GetSingleChildByName(singleChildByName2, "Original").Value;
			Expression expression = ProcessExpression(singleChildByName2, dataContextFrame);
			whereCondition = SqlString.Format("WHERE\r\n{0}", MacroCompilationUtility.AddIndent(expression.GetSqlExpression()));
		}
		else
		{
			whereCondition = null;
		}
		dataContextFrame.WhereCondition = whereCondition;
		XElement singleChildByName3 = MacroCompilationUtility.GetSingleChildByName(dataNode, "Parameters");
		if (singleChildByName3 != null)
		{
			XElement singleChildByName4 = MacroCompilationUtility.GetSingleChildByName(singleChildByName3, "OutputParameter");
			if (singleChildByName4 != null)
			{
				dataContextFrame.LastCreateRecordID = MacroCompilationUtility.GetAttribute(singleChildByName4, "LocalVarName");
			}
		}
		VerifyAndFillQueryParameters(singleChildByName3, dataContextFrame.QueryParameters, singleChildValue);
		dataContextFrame.OrderByStatement = MacroCompilationUtility.GetOrderByStatement(this, dataContextFrame.TableOrQuerySource);
		return dataContextFrame;
	}

	public void VerifyAndFillQueryParameters(XElement parametersNode, IList<SqlString> queryParameters, string reference)
	{
		AccessObjectSchema schemaFromCache = MacroCompilationUtility.GetSchemaFromCache(this, reference);
		XName name = "{http://schemas.microsoft.com/office/accessservices/2010/12/application}Parameter";
		IEnumerable<XElement> enumerable = ((parametersNode == null) ? new List<XElement>(0) : parametersNode.Elements(name));
		if ((schemaFromCache.Parameters == null && enumerable.Count() > 0) || (schemaFromCache.Parameters != null && schemaFromCache.Parameters.Count != enumerable.Count()))
		{
			ULS.SendTraceTag(2212994u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Parameter count for Query '{0}' doesn't match. The parameter count in Data Macro AXL is {1}, but the expected parameter count is {2}.", schemaFromCache.ObjectName, enumerable.Count(), schemaFromCache.Parameters.Count);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidQueryParameter, MacroNameLocalized, schemaFromCache.ObjectName);
		}
		int num = 0;
		foreach (XElement item in enumerable)
		{
			string attribute = MacroCompilationUtility.GetAttribute(item, "Name");
			if (!SqlIdentifierComparer.Comparer.Equals(schemaFromCache.Parameters[num].ParameterName, "@" + attribute))
			{
				ULS.SendTraceTag(2212995u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Parameter name for Query '{0}' doesn't match. The parameter name in Data Macro AXL is '{1}', but the expected parameter name is '{2}'.", schemaFromCache.ObjectName, attribute, schemaFromCache.Parameters[num].ParameterName);
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidQueryParameter, MacroNameLocalized, schemaFromCache.ObjectName);
			}
			XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(item, "Expression", isRequired: true);
			Expression expression = ProcessExpression(singleChildByName);
			queryParameters.Add(expression.GetSqlExpression());
			num++;
		}
	}

	public void AddNewFrame(XElement dataBlockNode, bool isCursorNeeded = false)
	{
		XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(dataBlockNode, "Data");
		DataContextFrame dataContextFrame = NewContextFrame(singleChildByName);
		if (isCursorNeeded)
		{
			dataContextFrame.Cursor = GetNewCursorName();
		}
		PushToDataContextStack(dataContextFrame);
	}

	public Expression ProcessExpression(XElement expressionNode, DataContextFrame whereConditionContextFrame = null)
	{
		DataMacroReferenceResolver resolver = new DataMacroReferenceResolver(this, whereConditionContextFrame);
		return ExpressionService.ReadAxl(expressionNode, ExpressionContexts.DataMacro, resolver);
	}

	public SqlString ProcessFieldReference(string name)
	{
		return ProcessFieldReference(name, isSetFieldTarget: false);
	}

	public SqlString ProcessFieldReference(string name, bool isSetFieldTarget)
	{
		string alias;
		string nameWithAlias = StringUtilities.GetNameWithAlias(name, allowFiveParts: true, out alias);
		TypeInformation typeInfo;
		return GetTempVarByFieldName(alias, nameWithAlias, isSetFieldTarget, out typeInfo);
	}

	public SqlString ProcessFieldReference(string name, bool isSetFieldTarget, out TypeInformation typeInfo)
	{
		string alias;
		string nameWithAlias = StringUtilities.GetNameWithAlias(name, allowFiveParts: true, out alias);
		return GetTempVarByFieldName(alias, nameWithAlias, isSetFieldTarget, out typeInfo);
	}

	public string GetImageTemporaryVariableSourceTable(SqlString variableName)
	{
		SqlString sqlString = variableName.Substring(1);
		foreach (DataContextFrame item in m_dataContextStack)
		{
			foreach (TempVariable value in item.TempVariables.Values)
			{
				if (value.Name.Equals(sqlString, StringComparison.OrdinalIgnoreCase))
				{
					return ImageDataProvider.GetBaseTableName(value.SrcTable, value.SrcField, ActiveCommand ?? ContextScope.Current.Application.GetCommandScope(UserPrivileges.Read).Connection.CreateCommand());
				}
			}
		}
		if (VariableList.LocalVarsSourceInfo.ContainsKey(sqlString.ToString()))
		{
			return VariableList.LocalVarsSourceInfo[sqlString.ToString()];
		}
		return null;
	}

	public SqlString GetTempVarByFieldName(string alias, string fieldName, out TypeInformation typeInfo)
	{
		return GetTempVarByFieldName(alias, fieldName, isSetFieldTarget: false, out typeInfo);
	}

	public SqlString GetTempVarByFieldName(string alias, string fieldName, bool isSetFieldTarget, out TypeInformation typeInfo)
	{
		if (string.IsNullOrEmpty(alias) && m_dataContextStack.Count == 0)
		{
			ULS.SendTraceTag(1073422u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "There is no default data context to identify '{0}'", fieldName);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidIdentifier, MacroCompilationUtility.GetObjectName(this), fieldName);
		}
		DataContextFrame defaultFrame = GetDefaultFrame(string.IsNullOrEmpty(alias) ? AliasForEditRecord : alias);
		if (defaultFrame.TempVariables.TryGetValue(fieldName, out var value))
		{
			typeInfo = value.TypeInfo;
			value.isSetFieldTarget |= isSetFieldTarget;
			defaultFrame.TempVariables[fieldName] = value;
			return value.Name;
		}
		Column field = MacroCompilationUtility.GetField(this, defaultFrame.TableOrQuerySource, fieldName);
		SqlString newTempVarName = GetNewTempVarName();
		typeInfo = new TypeInformation(field);
		TempVariable value2 = new TempVariable(newTempVarName, typeInfo, fieldName, MacroCompilationUtility.IsNullOrPseudoTableName(defaultFrame.TableOrQuerySource) ? defaultFrame.Alias : defaultFrame.TableOrQuerySource);
		value2.isSetFieldTarget = isSetFieldTarget;
		defaultFrame.TempVariables.Add(fieldName, value2);
		return newTempVarName;
	}

	public bool IsFieldInSameContext(DataContextFrame frame, string alias, string fieldName, out TypeInformation typeInfo)
	{
		if (frame != null && (string.IsNullOrEmpty(alias) || SqlIdentifierComparer.Comparer.Equals(alias, frame.Alias)))
		{
			Column field = MacroCompilationUtility.GetField(this, frame.TableOrQuerySource, fieldName);
			if (field != null)
			{
				typeInfo.Type = field.SqlType;
				typeInfo.WidthString = field.ColumnWidthString;
				typeInfo.IsImage = field.Properties.Image;
				typeInfo.SetImageInfo();
				return true;
			}
			typeInfo.Type = SqlDbType.Int;
			typeInfo.WidthString = string.Empty;
			typeInfo.IsImage = false;
			typeInfo.SetImageInfo();
			return false;
		}
		typeInfo.Type = SqlDbType.Int;
		typeInfo.WidthString = string.Empty;
		typeInfo.IsImage = false;
		typeInfo.SetImageInfo();
		return false;
	}

	public SqlString GetNewCursorName()
	{
		return SqlString.SafeVariableName("_dm_cur" + NewCursorID().ToString(CultureInfo.InvariantCulture));
	}

	public SqlString GetNewTempVarName()
	{
		return SqlString.SafeVariableName("_dm_temp" + NewTempVarID().ToString(CultureInfo.InvariantCulture));
	}

	public int NewCursorID()
	{
		m_cursorCount++;
		return m_cursorCount;
	}

	public int NewTempVarID()
	{
		m_tempVarCount++;
		return m_tempVarCount;
	}

	public void Dispose()
	{
		m_objectSchemaCache.Dispose();
	}
}
