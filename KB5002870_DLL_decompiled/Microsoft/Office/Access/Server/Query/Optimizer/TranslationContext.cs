using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query.Optimizer;

internal sealed class TranslationContext
{
	internal interface IFieldInfo
	{
		SPFieldType SPFieldType { get; }

		string SPInternalName { get; }
	}

	private ExpressionBuilder m_expressionBuilder;

	private IDictionary<string, IFieldInfo> m_fieldInfoMap;

	internal CamlBuilder Caml => (CamlBuilder)m_expressionBuilder;

	internal IDictionary<string, IFieldInfo> FieldInfoMap => m_fieldInfoMap;

	internal TranslationContext(ExpressionBuilder expressionBuilder, IDictionary<string, IFieldInfo> fieldInfoMap)
	{
		if (m_expressionBuilder is CamlBuilder && fieldInfoMap == null)
		{
			throw new ArgumentNullException("fieldInfoMap");
		}
		if (expressionBuilder == null)
		{
			throw new ArgumentNullException("expressionBuilder");
		}
		m_fieldInfoMap = fieldInfoMap;
		m_expressionBuilder = expressionBuilder;
	}
}
