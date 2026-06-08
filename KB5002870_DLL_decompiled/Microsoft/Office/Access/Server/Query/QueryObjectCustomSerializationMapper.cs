using System;
using System.Collections;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query.Engine;
using Microsoft.Office.Access.Server.Query.Serialization;

namespace Microsoft.Office.Access.Server.Query;

internal class QueryObjectCustomSerializationMapper : ICustomSerializationMapper
{
	private Hashtable m_typeList = new Hashtable();

	private Hashtable m_typeIdList = new Hashtable();

	private short m_typeId = short.MinValue;

	public QueryObjectCustomSerializationMapper()
	{
		RegisterType(typeof(ExecutionPlan));
		RegisterType(typeof(ExtendOperator));
		RegisterType(typeof(FetchOperator));
		RegisterType(typeof(InnerJoinOperator));
		RegisterType(typeof(OuterJoinOperator));
		RegisterType(typeof(ProjectOperator));
		RegisterType(typeof(RestrictOperator));
		RegisterType(typeof(SortOperator));
		RegisterType(typeof(SchemaField));
		RegisterType(typeof(FetchOperator.SourceFieldDescription));
		RegisterType(typeof(FetchOperator.UnprojectedSourceFieldDescription));
		RegisterType(typeof(SortOperator.SortSpecification));
		RegisterType(typeof(ProjectOperator.OutputField));
		RegisterType(typeof(ExtendOperator.NamedExpression));
		RegisterType(typeof(StaticMetrics));
		RegisterType(typeof(ExpressionContainer));
		RegisterType(typeof(QueryExpression));
		RegisterType(typeof(QueryObjectParameter));
	}

	public bool UniqueIdFromType(Type type, out short id)
	{
		object obj = m_typeIdList[type.ToString()];
		if (obj == null)
		{
			id = short.MinValue;
			return false;
		}
		id = (short)obj;
		return true;
	}

	public bool TypeFromUniqueId(short id, out Type type)
	{
		object obj = m_typeList[id];
		if (obj == null)
		{
			type = null;
			return false;
		}
		type = (Type)obj;
		return true;
	}

	private void RegisterType(Type type)
	{
		short num = ++m_typeId;
		m_typeList.Add(num, type);
		m_typeIdList.Add(type.ToString(), num);
	}
}
