using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal sealed class ExecutionPlan : ICustomSerializable
{
	private const int MinimumPersistanceVersion = 1;

	private const int CurrentPersistanceVersion = 1;

	private int m_persistanceVersion;

	private BaseOperator m_operatorHead;

	private QueryObjectParameter[] m_expectedParameters;

	private SchemaField[] m_schemaFields;

	private StaticMetrics m_staticMetrics;

	private bool m_needsDynamicOptimization;

	private string m_queryName;

	public string Name => m_queryName;

	public BaseOperator HeadOperator
	{
		get
		{
			return m_operatorHead;
		}
		set
		{
			m_operatorHead = value;
		}
	}

	public ICollection<QueryObjectParameter> ExpectedParameters => m_expectedParameters;

	public ICollection<SchemaField> SchemaFields => m_schemaFields;

	public StaticMetrics StaticMetrics => m_staticMetrics;

	public bool NeedsDynamicOptimization
	{
		get
		{
			if (!m_needsDynamicOptimization)
			{
				return m_operatorHead.NeedsDynamicOptimizations;
			}
			return true;
		}
	}

	public ExecutionPlan(string queryName, BaseOperator operatorHead, ICollection<QueryObjectParameter> expectedParameters, IDictionary<string, string> dependentSupportingFieldMap)
	{
		m_persistanceVersion = 1;
		m_operatorHead = operatorHead;
		m_queryName = queryName;
		if (expectedParameters != null)
		{
			m_expectedParameters = new QueryObjectParameter[expectedParameters.Count];
			expectedParameters.CopyTo(m_expectedParameters, 0);
		}
		else
		{
			m_expectedParameters = new QueryObjectParameter[0];
		}
		m_schemaFields = new SchemaField[m_operatorHead.ProvidedFields.Length];
		int num = 0;
		FieldDescription[] providedFields = m_operatorHead.ProvidedFields;
		foreach (FieldDescription fieldDescription in providedFields)
		{
			SchemaField schemaField = fieldDescription.CreateUpdatedSchemaField();
			m_schemaFields[num++] = schemaField;
		}
		PatchIdColumnsInSchemaFields(dependentSupportingFieldMap);
		m_staticMetrics = m_operatorHead.GetStaticMetrics();
	}

	private void PatchIdColumnsInSchemaFields(IDictionary<string, string> dependentSupportingFieldMap)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		string text = null;
		SchemaField[] schemaFields = m_schemaFields;
		foreach (SchemaField schemaField in schemaFields)
		{
			if ((int)schemaField.Type != 19)
			{
				continue;
			}
			if (dependentSupportingFieldMap != null)
			{
				if (dependentSupportingFieldMap.TryGetValue(schemaField.DisplayName, out var value))
				{
					schemaField.IdColumn = value;
				}
				continue;
			}
			if (text == null)
			{
				SchemaField schemaField2 = m_schemaFields.FirstOrDefault((SchemaField schemaFieldT) => schemaFieldT.SPInternalName == "ID");
				if (schemaField2 == null)
				{
					ULS.SendTraceTag(1667774520u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "ExecutionPlan.PatchIdColumnsInSchemaFields: Did not find ID field.");
					throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
				}
				text = schemaField2.DisplayName;
			}
			schemaField.IdColumn = text;
		}
	}

	public void SetNeedsDynamicOptimization()
	{
		m_needsDynamicOptimization = true;
	}

	public IDictionary<string, QueryObjectParameter> CreateParameterLookup()
	{
		SortedDictionary<string, QueryObjectParameter> sortedDictionary = new SortedDictionary<string, QueryObjectParameter>();
		QueryObjectParameter[] expectedParameters = m_expectedParameters;
		foreach (QueryObjectParameter queryObjectParameter in expectedParameters)
		{
			sortedDictionary.Add(queryObjectParameter.Name, queryObjectParameter);
		}
		return sortedDictionary;
	}

	public void Serialize(CustomBinaryWriter writer)
	{
		writer.Write(m_persistanceVersion);
		writer.WriteObject(m_operatorHead);
		writer.WriteObject(m_expectedParameters);
		writer.WriteObject(m_schemaFields);
		writer.WriteObject(m_staticMetrics);
		writer.Write(m_needsDynamicOptimization);
		writer.Write(m_queryName);
	}

	public void Deserialize(CustomBinaryReader reader)
	{
		m_persistanceVersion = reader.ReadInt32();
		if (m_persistanceVersion < 1)
		{
			ULS.SendTraceTag(1664562489u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "Invalid version of compiled query object detected. Cannot parse.");
			throw new QueryException(AccessServerMessageId.QueryException_InvalidCompiledQueryVersion);
		}
		if (m_persistanceVersion != 1)
		{
			ULS.SendTraceTag(1664562529u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "Future version of compiled query object detected. Cannot parse.");
			throw new QueryException(AccessServerMessageId.QueryException_InvalidCompiledQueryVersion);
		}
		m_operatorHead = (BaseOperator)reader.ReadObject();
		m_expectedParameters = (QueryObjectParameter[])reader.ReadObject();
		m_schemaFields = (SchemaField[])reader.ReadObject();
		m_staticMetrics = (StaticMetrics)reader.ReadObject();
		m_needsDynamicOptimization = reader.ReadBoolean();
		m_queryName = reader.ReadString();
	}
}
