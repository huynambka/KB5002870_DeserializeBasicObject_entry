using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Expressions.Tree;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Expressions;

internal class Expression
{
	private TreeNode m_expressionTree;

	private SqlString m_sqlExpression;

	private string m_scriptExpression;

	private SqlDbType? m_sqlType;

	private bool m_haveTypeInformation;

	private IEnumerable<string> m_dependencies;

	private XElement m_axlExpression;

	public string Name { get; private set; }

	public string AccessExpression { get; private set; }

	public XElement AxlExpression => m_axlExpression;

	public IEnumerable<string> Dependencies
	{
		get
		{
			if (m_dependencies == null)
			{
				DependencyFinder dependencyFinder = new DependencyFinder();
				dependencyFinder.VisitTreeNode(m_expressionTree);
				m_dependencies = dependencyFinder.Dependencies;
			}
			return m_dependencies;
		}
	}

	public bool IsNullLiteral => m_expressionTree is NullLiteral;

	public Expression(XElement axlExpression, TreeNode expressionTree)
		: this(axlExpression, expressionTree, null, null, haveTypeInformation: false)
	{
	}

	public Expression(XElement axlExpression, TreeNode expressionTree, string name, string accessExpression, bool haveTypeInformation)
	{
		m_axlExpression = axlExpression;
		m_expressionTree = expressionTree;
		m_haveTypeInformation = haveTypeInformation;
		Name = name;
		AccessExpression = accessExpression;
	}

	public bool TryPreEvaluateLiteral(out object value)
	{
		bool flag = m_expressionTree.TryPreEvaluateLiteral(out value);
		if (flag)
		{
			ULS.SendTraceTag(7640203u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Medium, "LiteralExpression.EvaluateDefaultValue: Literal expression type {0} found, no need to query sql", value.GetType().ToString());
		}
		return flag;
	}

	public SqlString GetSqlExpression()
	{
		if (m_sqlExpression == null)
		{
			m_sqlExpression = SqlString.ExpressionTSqlDecoder(m_expressionTree);
		}
		return m_sqlExpression;
	}

	public string GetScriptExpression()
	{
		if (m_scriptExpression == null)
		{
			m_scriptExpression = ScriptDecoder.DecodeTree(m_expressionTree);
		}
		return m_scriptExpression;
	}

	public SqlDbType GetSqlType()
	{
		return GetSqlType(null);
	}

	public SqlDbType GetSqlType(SecureSqlCommand command)
	{
		if (!m_haveTypeInformation)
		{
			throw new InvalidOperationException();
		}
		if (!m_sqlType.HasValue)
		{
			SqlString commandText = SqlString.ExpressionTypeDeductionTSqlDecoder(m_expressionTree);
			try
			{
				if (command == null)
				{
					ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Read);
					command = commandScope.CreateCommand();
				}
				command.Parameters.Clear();
				command.CommandType = CommandType.Text;
				command.CommandText = commandText;
				using SqlDataReader sqlDataReader = command.ExecuteReaderLogged(CommandBehavior.SchemaOnly);
				string dataTypeName;
				try
				{
					dataTypeName = sqlDataReader.GetDataTypeName(0);
				}
				catch (InvalidOperationException ex)
				{
					ULS.SendTraceTag(2159137u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Medium, "Expression.GetSqlType: InvalidOperationException encountered: {0}", ex);
					throw new ExpressionException(AccessServerMessageId.ExpressionBooleanBitMismatch);
				}
				m_sqlType = SqlUtil.GetSqlDbTypeFromString(dataTypeName);
				if (m_sqlType == SqlDbType.VarChar)
				{
					m_sqlType = SqlDbType.NVarChar;
				}
			}
			catch (SqlException exception)
			{
				ULS.SendTraceTag(1605659u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Medium, "Expression.GetSqlType: SQL Exception thrown during the operation.");
				throw new AccessSqlExceptionHandler(exception).AccessException;
			}
		}
		return m_sqlType.Value;
	}

	public Expression ReplaceFieldNames(FieldReferenceMap nameMap)
	{
		FieldReferenceReplacer fieldReferenceReplacer = new FieldReferenceReplacer(nameMap);
		TreeNode treeNode = fieldReferenceReplacer.VisitTreeNode(m_expressionTree);
		if (treeNode == m_expressionTree)
		{
			return this;
		}
		return new Expression(ExpressionAxlReader.ReplaceFieldNames(m_axlExpression, nameMap), treeNode);
	}
}
