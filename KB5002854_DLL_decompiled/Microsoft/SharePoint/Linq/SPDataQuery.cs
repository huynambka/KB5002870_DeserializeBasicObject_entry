using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Provider;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Linq;

internal class SPDataQuery
{
	public uint RowLimit { get; set; }

	public bool FetchAllFields { get; set; }

	public SPDataFolderScope Scope { get; set; }

	public SPDataWhere Where { get; set; }

	public IEnumerable<SPDataOrderBy> OrderBys { get; private set; }

	public HashSet<JoinPath> InnerJoins { get; private set; }

	public HashSet<FieldRef> SelectFields { get; private set; }

	public HashSet<FieldRef> FieldsNotPushDown { get; private set; }

	public SPDataQuery()
	{
		RowLimit = 2147483647u;
	}

	public SPDataQuery(SPDataQuery src)
	{
		RowLimit = src.RowLimit;
		FetchAllFields = src.FetchAllFields;
		Scope = src.Scope;
		Where = src.Where;
		OrderBys = src.OrderBys;
		SelectFields = src.SelectFields;
		FieldsNotPushDown = src.FieldsNotPushDown;
		InnerJoins = src.InnerJoins;
	}

	private IEnumerable<FieldRef> GetViewFields()
	{
		if (SelectFields != null)
		{
			foreach (FieldRef selectField in SelectFields)
			{
				yield return selectField;
			}
		}
		if (FieldsNotPushDown == null)
		{
			yield break;
		}
		foreach (FieldRef item in FieldsNotPushDown)
		{
			yield return item;
		}
	}

	private IEnumerable<FieldRef> GetProjectedFields()
	{
		if (SelectFields != null)
		{
			foreach (FieldRef projectedField in GetProjectedFields(SelectFields))
			{
				yield return projectedField;
			}
		}
		if (FieldsNotPushDown != null)
		{
			foreach (FieldRef projectedField2 in GetProjectedFields(FieldsNotPushDown))
			{
				yield return projectedField2;
			}
		}
		if (OrderBys != null)
		{
			foreach (FieldRef projectedField3 in GetProjectedFields(OrderBys.Select((SPDataOrderBy o) => o.Field)))
			{
				yield return projectedField3;
			}
		}
		if (Where == null)
		{
			yield break;
		}
		foreach (FieldRef projectedField4 in GetProjectedFields(Where))
		{
			yield return projectedField4;
		}
	}

	private IEnumerable<FieldRef> GetProjectedFields(IEnumerable<FieldRef> fields)
	{
		foreach (FieldRef field in fields)
		{
			FieldRef fieldRef = field;
			if (JoinPath.IsValidJoinPath(fieldRef.JoinPath))
			{
				yield return field;
			}
		}
	}

	private IEnumerable<FieldRef> GetProjectedFields(SPDataWhere where)
	{
		if (where is SPDataComparison { Field: var field } comparison && JoinPath.IsValidJoinPath(field.JoinPath))
		{
			yield return comparison.Field;
		}
		if (!(where is SPDataLogicalJoin logicalJoin))
		{
			yield break;
		}
		foreach (FieldRef projectedField in GetProjectedFields(logicalJoin.First))
		{
			yield return projectedField;
		}
		foreach (FieldRef projectedField2 in GetProjectedFields(logicalJoin.Second))
		{
			yield return projectedField2;
		}
	}

	private IEnumerable<JoinPath> GetJoinPaths()
	{
		foreach (FieldRef field in GetProjectedFields())
		{
			SPDataQuery sPDataQuery = this;
			FieldRef fieldRef = field;
			foreach (JoinPath joinPath in sPDataQuery.GetJoinPaths(fieldRef.JoinPath))
			{
				yield return joinPath;
			}
		}
		if (InnerJoins == null)
		{
			yield break;
		}
		foreach (JoinPath innerJoin in InnerJoins)
		{
			yield return innerJoin;
		}
	}

	private IEnumerable<JoinPath> GetJoinPaths(JoinPath joinPath)
	{
		yield return joinPath;
		if (!JoinPath.IsValidJoinPath(joinPath.LeftJoin))
		{
			yield break;
		}
		foreach (JoinPath joinPath2 in GetJoinPaths(joinPath.LeftJoin))
		{
			yield return joinPath2;
		}
	}

	public void ReplaceSelectFields(IEnumerable<FieldRef> selectFields)
	{
		if (selectFields != null)
		{
			SelectFields = new HashSet<FieldRef>(selectFields, FieldRef.Comparer);
		}
	}

	public void MergeOrderBys(IEnumerable<SPDataOrderBy> orderBys)
	{
		if (orderBys != null)
		{
			if (OrderBys == null)
			{
				OrderBys = orderBys;
			}
			else
			{
				OrderBys = orderBys.Union(OrderBys, SPDataOrderBy.Comparer);
			}
		}
	}

	public void MergeFieldsNotPushedDown(IEnumerable<FieldRef> fieldsNotPushedDown)
	{
		if (fieldsNotPushedDown == null)
		{
			return;
		}
		if (FieldsNotPushDown == null)
		{
			FieldsNotPushDown = new HashSet<FieldRef>(FieldRef.Comparer);
		}
		foreach (FieldRef item in fieldsNotPushedDown)
		{
			FieldsNotPushDown.Add(item);
		}
	}

	public void MergeInnerJoins(IEnumerable<JoinPath> joinPaths)
	{
		if (joinPaths == null)
		{
			return;
		}
		if (InnerJoins == null)
		{
			InnerJoins = new HashSet<JoinPath>(JoinPath.Comparer);
		}
		foreach (JoinPath joinPath in joinPaths)
		{
			InnerJoins.Add(joinPath);
		}
	}

	public void MergeWhere(SPDataWhere where)
	{
		if (where != null)
		{
			if (Where == null)
			{
				Where = where;
			}
			else
			{
				Where = new SPDataLogicalJoin(SPDataLogicalOp.And, Where, where);
			}
		}
	}

	public SPQuery GetSPQuery(SPList list, params object[] parameters)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriter xwriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
		{
			ConformanceLevel = ConformanceLevel.Fragment
		});
		SetScope(list, val, parameters, out var setNullPredicate);
		SetQuery(val, xwriter, stringBuilder, parameters, setNullPredicate);
		SetViewFields(val, xwriter, stringBuilder);
		SetProjectedFields(val, xwriter, stringBuilder);
		SetJoinPaths(val, xwriter, stringBuilder);
		SetRowLimit(val, xwriter, stringBuilder);
		return val;
	}

	private void SetViewFields(SPQuery query, XmlWriter xwriter, StringBuilder sb)
	{
		if (FetchAllFields)
		{
			return;
		}
		IEnumerable<FieldRef> enumerable = from f in GetViewFields().Distinct(FieldRef.Comparer)
			group f by f.FullyQualifiedName into g
			select g.OrderBy((FieldRef f) => f.IsLookupId).First();
		foreach (FieldRef item in enumerable)
		{
			xwriter.WriteStartElement("FieldRef");
			xwriter.WriteAttributeString("Name", item.FullyQualifiedName);
			if (item.IsLookupId)
			{
				xwriter.WriteAttributeString("LookupId", "TRUE");
			}
			xwriter.WriteEndElement();
		}
		xwriter.Flush();
		query.ViewFields = ((sb.Length == 0) ? " " : sb.ToString());
		sb.Remove(0, sb.Length);
	}

	private void SetProjectedFields(SPQuery query, XmlWriter xwriter, StringBuilder sb)
	{
		IEnumerable<FieldRef> enumerable = GetProjectedFields().Distinct(FieldRef.Comparer);
		foreach (FieldRef item in enumerable)
		{
			xwriter.WriteStartElement("Field");
			xwriter.WriteAttributeString("Name", item.FullyQualifiedName);
			xwriter.WriteAttributeString("Type", "Lookup");
			xwriter.WriteAttributeString("List", item.Path);
			xwriter.WriteAttributeString("ShowField", item.InternalName);
			xwriter.WriteEndElement();
		}
		xwriter.Flush();
		query.ProjectedFields = sb.ToString();
		sb.Remove(0, sb.Length);
	}

	private void SetJoinPaths(SPQuery query, XmlWriter xwriter, StringBuilder sb)
	{
		IEnumerable<JoinPath> enumerable = from joinPath in GetJoinPaths()
			group joinPath by joinPath.Path into g
			select g.OrderBy((JoinPath joinPath) => joinPath.JoinType).FirstOrDefault() into joinPath
			orderby joinPath.Path
			select joinPath;
		foreach (JoinPath item in enumerable)
		{
			xwriter.WriteStartElement("Join");
			xwriter.WriteAttributeString("Type", item.JoinType.ToString());
			xwriter.WriteAttributeString("ListAlias", item.Path);
			xwriter.WriteComment("List Name: " + item.RightListName);
			xwriter.WriteStartElement("Eq");
			xwriter.WriteStartElement("FieldRef");
			if (null != item.LeftJoin)
			{
				xwriter.WriteAttributeString("List", item.LeftJoin.Path);
			}
			xwriter.WriteAttributeString("Name", item.LeftFieldName);
			xwriter.WriteAttributeString("RefType", "ID");
			xwriter.WriteEndElement();
			xwriter.WriteStartElement("FieldRef");
			xwriter.WriteAttributeString("List", item.Path);
			xwriter.WriteAttributeString("Name", "ID");
			xwriter.WriteEndElement();
			xwriter.WriteEndElement();
			xwriter.WriteEndElement();
		}
		xwriter.Flush();
		query.Joins = sb.ToString();
		sb.Remove(0, sb.Length);
	}

	private void SetRowLimit(SPQuery query, XmlWriter xwriter, StringBuilder sb)
	{
		if (RowLimit == 0)
		{
			xwriter.WriteStartElement("Where");
			SetNullPredicate(xwriter);
			xwriter.WriteEndElement();
			xwriter.Flush();
			query.Query = sb.ToString();
			sb.Remove(0, sb.Length);
		}
		else
		{
			query.RowLimit = RowLimit;
		}
	}

	private void SetQuery(SPQuery query, XmlWriter xwriter, StringBuilder sb, object[] parameters, bool setNullPredicate)
	{
		if (Where != null || setNullPredicate)
		{
			xwriter.WriteStartElement("Where");
			SetWhere(Where, xwriter, parameters, setNullPredicate);
			xwriter.WriteEndElement();
		}
		if (OrderBys != null)
		{
			xwriter.WriteStartElement("OrderBy");
			xwriter.WriteAttributeString("Override", "TRUE");
			foreach (SPDataOrderBy orderBy in OrderBys)
			{
				SetOrderBy(orderBy, xwriter);
			}
			xwriter.WriteEndElement();
		}
		xwriter.Flush();
		query.Query = sb.ToString();
		sb.Remove(0, sb.Length);
	}

	private static void SetWhere(SPDataWhere where, XmlWriter xwriter, object[] parameters, bool setNullPredicate)
	{
		if (setNullPredicate)
		{
			SetNullPredicate(xwriter);
		}
		else if (where is SPDataComparison sPDataComparison)
		{
			object value = GetValue(sPDataComparison.Value, parameters);
			SPDataCompOp sPDataCompOp;
			if (value == null)
			{
				switch (sPDataComparison.ComparisonOperator)
				{
				case SPDataCompOp.Gt:
				case SPDataCompOp.Lt:
					SetNullPredicate(xwriter);
					return;
				case SPDataCompOp.Eq:
				case SPDataCompOp.Geq:
				case SPDataCompOp.Leq:
					sPDataCompOp = SPDataCompOp.IsNull;
					break;
				case SPDataCompOp.Neq:
					sPDataCompOp = SPDataCompOp.IsNotNull;
					break;
				default:
					ULS.SendTraceTag(6875361u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid operation '{0}'", new object[1] { sPDataComparison.ComparisonOperator });
					throw new InvalidOperationException();
				}
			}
			else
			{
				sPDataCompOp = sPDataComparison.ComparisonOperator;
			}
			xwriter.WriteStartElement(sPDataCompOp.ToString());
			xwriter.WriteStartElement("FieldRef");
			xwriter.WriteAttributeString("Name", sPDataComparison.Field.FullyQualifiedName);
			if (sPDataComparison.Field.IsLookupId)
			{
				xwriter.WriteAttributeString("LookupId", "TRUE");
			}
			xwriter.WriteEndElement();
			if (SPDataCompOp.IsNull != sPDataCompOp && SPDataCompOp.IsNotNull != sPDataCompOp)
			{
				SetValue(xwriter, sPDataComparison.Field, value);
			}
			xwriter.WriteEndElement();
		}
		else
		{
			if (!(where is SPDataLogicalJoin sPDataLogicalJoin))
			{
				ULS.SendTraceTag(6875362u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Unsupported clause type '{0}'", new object[1] { where.GetType().FullName });
				throw new NotSupportedException(Resources.GetString("UnsupportedClauseType", where.GetType().FullName));
			}
			xwriter.WriteStartElement(sPDataLogicalJoin.LogicalOperator.ToString());
			SetWhere(sPDataLogicalJoin.First, xwriter, parameters, setNullPredicate);
			SetWhere(sPDataLogicalJoin.Second, xwriter, parameters, setNullPredicate);
			xwriter.WriteEndElement();
		}
	}

	private static void SetNullPredicate(XmlWriter xwriter)
	{
		xwriter.WriteStartElement(SPDataCompOp.Eq.ToString());
		xwriter.WriteStartElement("FieldRef");
		xwriter.WriteAttributeString("Name", "ID");
		xwriter.WriteEndElement();
		xwriter.WriteStartElement("Value");
		xwriter.WriteAttributeString("Type", SPDataFieldType.Counter.ToString());
		xwriter.WriteValue("-1");
		xwriter.WriteEndElement();
		xwriter.WriteEndElement();
	}

	private static void SetOrderBy(SPDataOrderBy orderBy, XmlWriter xwriter)
	{
		xwriter.WriteStartElement("FieldRef");
		xwriter.WriteAttributeString("Name", orderBy.Field.FullyQualifiedName);
		if (orderBy.Descending)
		{
			xwriter.WriteAttributeString("Ascending", "FALSE");
		}
		if (orderBy.Field.IsLookupId)
		{
			xwriter.WriteAttributeString("LookupId", "TRUE");
		}
		xwriter.WriteEndElement();
	}

	private void SetScope(SPList list, SPQuery query, object[] parameters, out bool setNullPredicate)
	{
		setNullPredicate = false;
		if (Scope == null)
		{
			return;
		}
		if (!(GetValue(Scope.FolderUrl, parameters) is string text))
		{
			ULS.SendTraceTag(6875363u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Folder cannot be null or empty, scope folder url is '{0}'", new object[1] { Scope.FolderUrl });
			throw new InvalidOperationException(Resources.GetString("CannotScopeToNullFolder"));
		}
		if (!Scope.FromScopeToFolder && !text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			setNullPredicate = true;
		}
		else
		{
			SPFolder folder = list.ParentWeb.GetFolder(text);
			if (folder.Exists)
			{
				if (folder.ServerRelativeUrl != list.RootFolder.ServerRelativeUrl)
				{
					query.Folder = folder;
				}
			}
			else
			{
				if (Scope.FromScopeToFolder)
				{
					ULS.SendTraceTag(6877184u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot scope to folder '{0}' as it does not exist", new object[1] { text });
					throw new InvalidOperationException(Resources.GetString("CannotScopeToFolder", text));
				}
				setNullPredicate = true;
			}
		}
		if (Scope.Recursive)
		{
			query.ViewAttributes = "Scope='RecursiveAll'";
		}
	}

	private static object GetValue(object value, object[] parameters)
	{
		if (value is SPDataParameter sPDataParameter)
		{
			if (parameters == null || sPDataParameter.Index < 0 || sPDataParameter.Index >= parameters.Length)
			{
				ULS.SendTraceTag(6877185u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Parameter index '{0}' is out of range", new object[1] { sPDataParameter.Index });
				throw new InvalidOperationException(Resources.GetString("ParameterIndexOutOfRange", sPDataParameter.Index));
			}
			return parameters[sPDataParameter.Index];
		}
		return value;
	}

	private static void SetValue(XmlWriter xwriter, FieldRef field, object value)
	{
		string value2;
		switch (field.FieldType)
		{
		default:
			value2 = value.ToString();
			break;
		case SPDataFieldType.Boolean:
		case SPDataFieldType.Attachments:
		case SPDataFieldType.Recurrence:
		case SPDataFieldType.CrossProjectLink:
		case SPDataFieldType.AllDayEvent:
			value2 = (((bool)value) ? "1" : "0");
			break;
		case SPDataFieldType.DateTime:
			value2 = SPUtility.CreateISO8601DateTimeFromSystemDateTime((DateTime)value);
			break;
		}
		xwriter.WriteStartElement("Value");
		xwriter.WriteAttributeString("Type", JoinPath.IsValidJoinPath(field.JoinPath) ? "Lookup" : field.FieldType.ToString());
		if (field.FieldType == SPDataFieldType.DateTime)
		{
			xwriter.WriteAttributeString("IncludeTimeValue", "TRUE");
		}
		xwriter.WriteValue(value2);
		xwriter.WriteEndElement();
	}
}
