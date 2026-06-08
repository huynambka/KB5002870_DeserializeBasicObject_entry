using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal sealed class EngineAstCalcContext : IAbstractSyntaxTreeCalculationContext
{
	private object[] m_inputValues;

	private IDictionary<string, object> m_queryParameters;

	private IDictionary<string, string> m_aliasMap;

	private IDictionary<string, int> m_qualifiedMapping;

	private IDictionary<string, int?> m_unqualifiedMapping;

	private int[] m_urlFieldIndexes;

	private SPUser m_currentUser;

	public bool RequestIndividualProperties => false;

	public bool RethrowPropertyFunctionValueException => false;

	public SPUser CurrentUser => m_currentUser;

	internal object[] InputValues
	{
		set
		{
			m_inputValues = value;
			if (m_urlFieldIndexes != null)
			{
				PatchUrlFields();
			}
		}
	}

	internal EngineAstCalcContext(IEnumerable<string> fieldNames, IDictionary<string, object> queryParameters, IDictionary<string, string> aliasMap, SPUser currentUser)
	{
		m_queryParameters = queryParameters;
		m_aliasMap = aliasMap;
		m_qualifiedMapping = new Dictionary<string, int>();
		m_unqualifiedMapping = new Dictionary<string, int?>();
		m_currentUser = currentUser;
		BuildMappingArrays(fieldNames);
	}

	internal EngineAstCalcContext()
	{
	}

	internal void SetUrlFieldIndexes(int[] urlFieldIndexes)
	{
		m_urlFieldIndexes = urlFieldIndexes;
	}

	public object GetCollectionItem(string name)
	{
		throw new NotSupportedException();
	}

	public object GetPropertyValue(string name)
	{
		if (m_qualifiedMapping == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		if (!QueryUtilities.ParseField(name, out var sourceName, out var fieldName))
		{
			fieldName = name;
		}
		int value;
		if (sourceName != null)
		{
			string key = QueryUtilities.QualifyField(sourceName, fieldName);
			if (m_qualifiedMapping.TryGetValue(key, out value))
			{
				return m_inputValues[value];
			}
		}
		else
		{
			string value2 = null;
			if (m_queryParameters != null && m_queryParameters.ContainsKey(fieldName))
			{
				return m_queryParameters[fieldName];
			}
			if (m_aliasMap != null && m_aliasMap.TryGetValue(fieldName, out value2))
			{
				if (m_qualifiedMapping.TryGetValue(value2, out value))
				{
					return m_inputValues[value];
				}
			}
			else
			{
				if (m_qualifiedMapping.TryGetValue(fieldName, out value))
				{
					return m_inputValues[value];
				}
				if (m_unqualifiedMapping.TryGetValue(fieldName, out var value3))
				{
					if (!value3.HasValue)
					{
						throw new QueryException(AccessServerMessageId.QueryException_AmbiguousReferenceInExpression);
					}
					return m_inputValues[value3.Value];
				}
			}
		}
		throw new QueryException(AccessServerMessageId.QueryException_FailedCalculatedFieldEvaluation);
	}

	private void BuildMappingArrays(IEnumerable<string> fieldNames)
	{
		int num = 0;
		foreach (string fieldName in fieldNames)
		{
			string text = fieldName;
			m_qualifiedMapping.Add(text, num);
			string key = text.Substring(text.IndexOf('.') + 1);
			if (m_unqualifiedMapping.ContainsKey(key))
			{
				m_unqualifiedMapping[key] = null;
			}
			else
			{
				m_unqualifiedMapping.Add(key, num);
			}
			num++;
		}
	}

	private void PatchUrlFields()
	{
		m_inputValues = (object[])m_inputValues.Clone();
		int[] urlFieldIndexes = m_urlFieldIndexes;
		foreach (int num in urlFieldIndexes)
		{
			if (m_inputValues[num] is string sharePointUrl)
			{
				m_inputValues[num] = DataUtilities.PatchUrl(sharePointUrl);
			}
		}
	}
}
