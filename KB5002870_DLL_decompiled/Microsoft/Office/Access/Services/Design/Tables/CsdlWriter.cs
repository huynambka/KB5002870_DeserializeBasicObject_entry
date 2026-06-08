using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design.DataMacros;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class CsdlWriter
{
	internal string GetTableDefinition(Table table)
	{
		ULS.SendTraceTag(836707u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlWriter.GetTableDefinition: Name='{0}'.", table.Name);
		try
		{
			return WriteSchema(table).ToString(SaveOptions.DisableFormatting);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(836736u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlWriter.WriteSchema: Failed to write definition for '{0}'. Exception: {{{1}}}.", table.Name, ex);
			throw;
		}
	}

	private XElement WriteSchema(Table table)
	{
		ULS.SendTraceTag(836737u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "CsdlWriter.WriteSchema: Name='{0}'.", table.Name);
		return new XElement(TableDefinition.SchemaElement, new XAttribute(TableDefinition.SchemaNamespaceAttribute, TableDefinition.AccessStorePrefix), new XAttribute(XNamespace.Xmlns + "axl", "http://schemas.microsoft.com/office/accessservices/2010/12/application"), GetEntityContainer(table), GetEntityType(table), GetAllAssociations(table));
	}

	private static XElement GetEntityContainer(Table table)
	{
		ULS.SendTraceTag(836738u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "CsdlWriter.GetEntityContainer: Name='{0}'.", table.Name);
		return new XElement(TableDefinition.EntityContainerElement, new XAttribute(TableDefinition.NameAttribute, "AccessStoreContainer"), new XElement(TableDefinition.EntitySetElement, new XAttribute(TableDefinition.NameAttribute, table.CsdlName), new XAttribute(TableDefinition.AxlDisplayNameAttribute, table.Name), new XAttribute(TableDefinition.EntitySetEntityTypeAttribute, string.Concat(TableDefinition.AccessStorePrefixDot, table.CsdlName))), GetAllAssociationSets(table));
	}

	private XElement GetEntityType(Table table)
	{
		ULS.SendTraceTag(836739u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "CsdlWriter.GetEntityType: Name='{0}'.", table.Name);
		return new XElement(TableDefinition.EntityTypeElement, new XAttribute(TableDefinition.NameAttribute, table.CsdlName), new XAttribute(TableDefinition.AxlDisplayNameAttribute, table.Name), GetKey(table.PrimaryKey.KeyColumns), GetProperty(table), GetConstraints(table.Constraints.Values), GetEventDataMacros(table.ChildObjects), GetExtendedAttributes(table.ExtendedAttributes));
	}

	internal IEnumerable<XElement> GetProperty(Table table)
	{
		ULS.SendTraceTag(836740u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "CsdlWriter.GetProperty");
		List<XElement> list = new List<XElement>();
		foreach (Column value in table.Columns.Values)
		{
			XElement columnAttributes = GetColumnAttributes(table, value);
			list.Add(columnAttributes);
		}
		return list;
	}

	private XElement GetColumnAttributes(Table table, Column column)
	{
		XElement xElement = new XElement(TableDefinition.PropertyElement, new XAttribute(TableDefinition.NameAttribute, column.GetCsdlName(table)), new XAttribute(TableDefinition.AxlDisplayNameAttribute, column.Name), new XAttribute(TableDefinition.PropertyTypeAttribute, column.AccessTypeString));
		string columnId = GetColumnId(column);
		if (columnId != null)
		{
			xElement.Add(new XAttribute(TableDefinition.AxlObjectIdAttribute, columnId));
		}
		xElement.Add((column.ComputedValue != null) ? AppendComputedColumnTypeAttributes(column) : AppendColumnTypeAttributes(column), AppendOtherColumnAttributes(column), (column.ComputedValue != null) ? AppendComputedColumnValue(column) : null, column.ExtendedAttributes.HasExtendedAttributes ? GetExtendedAttributes(column.ExtendedAttributes) : null);
		return xElement;
	}

	public virtual string GetColumnId(Column column)
	{
		return column.Name;
	}

	internal static List<XAttribute> AppendColumnTypeAttributes(Column column)
	{
		List<XAttribute> list = new List<XAttribute>();
		switch (column.SqlType)
		{
		case SqlDbType.NVarChar:
			list.Add(new XAttribute(TableDefinition.PropertyUnicodeAttribute, column.Properties.Unicode));
			list.Add(new XAttribute(TableDefinition.PropertyMaxLengthAttribute, column.ColumnWidthStringNoParentheses));
			break;
		case SqlDbType.Image:
		case SqlDbType.VarBinary:
			list.Add(new XAttribute(TableDefinition.PropertyMaxLengthAttribute, "Max"));
			break;
		case SqlDbType.Decimal:
			list.Add(new XAttribute(TableDefinition.PropertyPrecisionAttribute, column.Precision));
			list.Add(new XAttribute(TableDefinition.PropertyScaleAttribute, column.Scale));
			break;
		case SqlDbType.Date:
			list.Add(new XAttribute(TableDefinition.AxlUnderlyingTypeAttribute, "Date"));
			break;
		case SqlDbType.DateTime2:
			list.Add(new XAttribute(TableDefinition.AxlUnderlyingTypeAttribute, "Date/Time"));
			list.Add(new XAttribute(TableDefinition.PropertyScaleAttribute, column.Scale));
			break;
		case SqlDbType.Time:
			list.Add(new XAttribute(TableDefinition.PropertyScaleAttribute, column.Scale));
			break;
		}
		return list;
	}

	internal static List<XAttribute> AppendComputedColumnTypeAttributes(Column column)
	{
		List<XAttribute> list = new List<XAttribute>();
		switch (column.SqlType)
		{
		case SqlDbType.Date:
			list.Add(new XAttribute(TableDefinition.AxlUnderlyingTypeAttribute, "Date"));
			break;
		case SqlDbType.DateTime2:
			list.Add(new XAttribute(TableDefinition.AxlUnderlyingTypeAttribute, "Date/Time"));
			break;
		}
		return list;
	}

	internal static List<XAttribute> AppendOtherColumnAttributes(Column column)
	{
		List<XAttribute> list = new List<XAttribute>();
		if (!column.IsNullable)
		{
			list.Add(new XAttribute(TableDefinition.PropertyNullableAttribute, false));
		}
		if (column.IsIdentity)
		{
			list.Add(new XAttribute(TableDefinition.AxlStoreGeneratedPatternAttribute, "Identity"));
		}
		if (column.ComputedValue != null)
		{
			list.Add(new XAttribute(TableDefinition.AxlStoreGeneratedPatternAttribute, "Computed"));
		}
		IEnumerable<XAttribute> propertiesAsXAttributes = column.Properties.GetPropertiesAsXAttributes();
		if (propertiesAsXAttributes != null)
		{
			list.AddRange(propertiesAsXAttributes);
		}
		return list;
	}

	internal static XElement AppendComputedColumnValue(Column column)
	{
		return column.ComputedValue.AxlValue;
	}

	private IEnumerable<XElement> GetConstraints(ICollection<AccessConstraint> constraints)
	{
		ULS.SendTraceTag(836741u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "CsdlWriter.GetConstraints");
		List<XElement> list = new List<XElement>();
		foreach (AccessConstraint constraint in constraints)
		{
			if (constraint is AccessUniqueConstraint unique)
			{
				list.Add(GetUniqueConstraint(unique));
			}
			else if (constraint is Index index)
			{
				list.Add(GetIndexConstraint(index));
			}
			else if (constraint is CheckConstraint checkConstraint)
			{
				list.Add(GetCheckConstraint(checkConstraint));
			}
			else if (constraint is DefaultConstraint defaultConstraint)
			{
				list.Add(GetDefaultConstraint(defaultConstraint));
			}
		}
		return list;
	}

	internal static IEnumerable<XElement> GetPropertyRef(IEnumerable<string> columnNames)
	{
		foreach (string name in columnNames)
		{
			yield return GetPropertyRef(name);
		}
	}

	internal static XElement GetPropertyRef(string columnName)
	{
		return new XElement(TableDefinition.PropertyRefElement, new XAttribute(TableDefinition.NameAttribute, AccessObject.MakeValidCsdlName(columnName)));
	}

	internal static XElement GetKey(IDictionary<string, string> keyColumns)
	{
		if (keyColumns.Count != 0)
		{
			return new XElement(TableDefinition.KeyElement, GetPropertyRef(keyColumns.Keys));
		}
		return null;
	}

	private static IEnumerable<XElement> GetAllAssociationSets(Table table)
	{
		foreach (AccessConstraint constraint in table.Constraints.Values)
		{
			if (constraint is ForeignKey foreignKey)
			{
				yield return GetAssociationSet(foreignKey);
			}
		}
	}

	private static IEnumerable<XElement> GetAllAssociations(Table table)
	{
		foreach (AccessConstraint constraint in table.Constraints.Values)
		{
			if (constraint is ForeignKey foreignKey)
			{
				yield return GetAssociation(foreignKey);
			}
		}
	}

	internal static XElement GetAssociationSet(ForeignKey foreignKey)
	{
		return new XElement(TableDefinition.AssociationSetElement, new XAttribute(TableDefinition.NameAttribute, foreignKey.Name), new XAttribute(TableDefinition.AssociationSetAssociationAttribute, string.Concat(TableDefinition.AccessStorePrefixDot, AccessObject.MakeValidCsdlName(foreignKey.Name))), GetAssociationSetEndElement(foreignKey.PrincipalKey), GetAssociationSetEndElement(foreignKey.DependentKey));
	}

	internal static XElement GetAssociation(ForeignKey foreignKey)
	{
		return new XElement(TableDefinition.AssociationElement, new XAttribute(TableDefinition.NameAttribute, foreignKey.Name), new XAttribute(TableDefinition.AxlObjectIdAttribute, foreignKey.Name), GetAssociationEndElement(foreignKey.PrincipalKey, "1", IsDependentKey: false), GetAssociationEndElement(foreignKey.DependentKey, "*", IsDependentKey: true, foreignKey.CascadeDelete), GetReferentialElement(foreignKey));
	}

	private static XElement GetAssociationSetEndElement(AccessConstraint constraint)
	{
		Key key = constraint as Key;
		if (string.IsNullOrEmpty(key.CsdlName))
		{
			key.CsdlName = AccessObject.MakeValidCsdlName(key.Name);
		}
		return new XElement(TableDefinition.EndElement, new XAttribute(TableDefinition.EndEntitySetAttribute, key.CsdlName));
	}

	private static XElement GetAssociationEndElement(AccessConstraint constraint, string multiplicity, bool IsDependentKey, bool IsCascadeDelete = false)
	{
		Key key = constraint as Key;
		return new XElement(TableDefinition.EndElement, new XAttribute(TableDefinition.EndTypeAttribute, string.Concat(TableDefinition.AccessStorePrefixDot, key.CsdlName)), new XAttribute(TableDefinition.EndRoleAttribute, key.CsdlName), new XAttribute(TableDefinition.AxlDisplayNameAttribute, key.Name), new XAttribute(TableDefinition.EndMultiplicityAttribute, multiplicity), IsDependentKey ? new XElement(TableDefinition.OnDeleteElement, new XAttribute(TableDefinition.OnDeleteActionAttribute, IsCascadeDelete ? "Cascade" : "None")) : null);
	}

	private static XElement GetReferentialElement(ForeignKey foreignKey)
	{
		return new XElement(TableDefinition.ReferentialConstraintElement, GetReferentialKeyElement(foreignKey.PrincipalKey, TableDefinition.PrincipalElement), GetReferentialKeyElement(foreignKey.DependentKey, TableDefinition.DependentElement));
	}

	private static XElement GetReferentialKeyElement(Key referentialKey, XName referentialKeyElement)
	{
		if (string.IsNullOrEmpty(referentialKey.CsdlName))
		{
			referentialKey.CsdlName = AccessObject.MakeValidCsdlName(referentialKey.Name);
		}
		return new XElement(referentialKeyElement, new XAttribute(TableDefinition.ReferentialRoleAttribute, referentialKey.CsdlName), GetPropertyRef(referentialKey.KeyColumns.Keys), GetAxlPropertyRef(referentialKey.KeyColumns.Keys));
	}

	private static IEnumerable<XElement> GetIndexColumnsPropertyRef(ICollection<IndexColumn> indexColumns)
	{
		foreach (IndexColumn indexColumn in indexColumns)
		{
			yield return new XElement(TableDefinition.AxlPropertyRefElement, new XAttribute(TableDefinition.NameAttribute, indexColumn.ColumnName), indexColumn.IsSortDescending ? new XAttribute(TableDefinition.DirectionAttribute, "Descending") : new XAttribute(TableDefinition.DirectionAttribute, "Ascending"));
		}
	}

	internal static XElement GetIndexConstraint(Index index)
	{
		return new XElement(TableDefinition.IndexElement, new XAttribute(TableDefinition.AxlNameAttribute, index.Name), new XAttribute(TableDefinition.AxlObjectIdAttribute, index.Name), new XAttribute(TableDefinition.AxlCaptionAttribute, index.Caption), GetIndexColumnsPropertyRef(index.IndexColumns));
	}

	internal static XElement GetUniqueConstraint(AccessUniqueConstraint unique)
	{
		return new XElement(TableDefinition.UniqueElement, new XAttribute(TableDefinition.AxlNameAttribute, unique.Name), new XAttribute(TableDefinition.AxlObjectIdAttribute, unique.Name), new XAttribute(TableDefinition.AxlCaptionAttribute, unique.Caption), GetIndexColumnsPropertyRef(unique.IndexColumns));
	}

	private static IEnumerable<XElement> GetAxlPropertyRef(IEnumerable<string> columnNames)
	{
		foreach (string name in columnNames)
		{
			yield return GetAxlPropertyRef(name);
		}
	}

	private static XElement GetAxlPropertyRef(string columnName)
	{
		return new XElement(TableDefinition.AxlPropertyRefElement, new XAttribute(TableDefinition.NameAttribute, columnName));
	}

	internal static XElement GetCheckConstraint(CheckConstraint checkConstraint)
	{
		return new XElement(TableDefinition.CheckConstraintElement, new XAttribute(TableDefinition.AxlNameAttribute, checkConstraint.Name), new XAttribute(TableDefinition.AxlObjectIdAttribute, checkConstraint.Name), new XAttribute(TableDefinition.AxlCheckDataAttribute, checkConstraint.CheckData), (!string.IsNullOrEmpty(checkConstraint.Message)) ? new XAttribute(TableDefinition.AxlMessageAttribute, checkConstraint.Message) : null, checkConstraint.IsColumnConstraint ? GetAxlPropertyRef(checkConstraint.CheckConstraintObject.Key) : null, checkConstraint.AxlValue);
	}

	private XElement GetDefaultConstraint(DefaultConstraint defaultConstraint)
	{
		XElement xElement = new XElement(TableDefinition.DefaultConstraintElement, new XAttribute(TableDefinition.AxlNameAttribute, defaultConstraint.Name));
		string defaultConstraintId = GetDefaultConstraintId(defaultConstraint);
		if (defaultConstraintId != null)
		{
			xElement.Add(new XAttribute(TableDefinition.AxlObjectIdAttribute, defaultConstraintId));
		}
		xElement.Add(GetAxlPropertyRef(defaultConstraint.DefaultColumn.Key), defaultConstraint.DefaultValue.AxlValue);
		return xElement;
	}

	public virtual string GetDefaultConstraintId(DefaultConstraint defaultConstraint)
	{
		return defaultConstraint.Name;
	}

	private static List<XElement> GetEventDataMacros(ICollection<AccessObject> childObjects)
	{
		ULS.SendTraceTag(836742u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "CsdlWriter.GetEventDataMacros");
		List<XElement> list = new List<XElement>();
		list.Add(GetDataMacro(DataMacroEventType.AfterInsert, childObjects.FirstOrDefault((AccessObject a) => ((DataMacro)a).EventType == DataMacroEventType.AfterInsert)));
		list.Add(GetDataMacro(DataMacroEventType.AfterUpdate, childObjects.FirstOrDefault((AccessObject a) => ((DataMacro)a).EventType == DataMacroEventType.AfterUpdate)));
		list.Add(GetDataMacro(DataMacroEventType.AfterDelete, childObjects.FirstOrDefault((AccessObject a) => ((DataMacro)a).EventType == DataMacroEventType.AfterDelete)));
		return list;
	}

	internal static XElement GetDataMacro(DataMacroEventType eventType, AccessObject macro)
	{
		XElement xElement = new XElement(TableDefinition.AxlEventDataMacroElement);
		if (macro != null && !string.IsNullOrEmpty(macro.Definition))
		{
			if (macro.Version != null)
			{
				xElement.Add(new XAttribute(TableDefinition.EventDataMacroAxlVersionAttribute, macro.Version));
			}
			xElement.Add(Axl.Parse(macro.Definition));
		}
		else
		{
			xElement.Add(new XElement(TableDefinition.AxlDataMacroElement, new XAttribute(TableDefinition.EventDataMacroAxlEventAttribute, eventType.ToString())));
		}
		return xElement;
	}

	internal static string UpdateDataMacroVersion(string document, string macroEventType, string macroVersion)
	{
		ULS.SendTraceTag(836743u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "CsdlWriter.UpdateDataMacroVersion: Adding version {0} to {1} data macro.", macroVersion, macroEventType);
		XElement xElement = Axl.Parse(document);
		XElement xElement2 = xElement.DescendantsAndSelf(TableDefinition.AxlEventDataMacroElement).Single((XElement dm) => string.Equals(macroEventType, dm.Element(TableDefinition.AxlDataMacroElement).Attribute(TableDefinition.EventDataMacroAxlEventAttribute.LocalName).Value, StringComparison.Ordinal));
		XAttribute xAttribute = xElement2.Attribute(TableDefinition.EventDataMacroAxlVersionAttribute);
		if (xAttribute == null)
		{
			xElement2.Add(new XAttribute(TableDefinition.EventDataMacroAxlVersionAttribute, macroVersion));
		}
		else
		{
			xAttribute.SetValue(macroVersion);
		}
		return xElement.ToString(SaveOptions.DisableFormatting);
	}

	internal static XElement GetExtendedAttributes(ExtendedAttributes extendedAttrs)
	{
		ULS.SendTraceTag(1397205u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "CsdlWriter.GetExtendedAttributes");
		return extendedAttrs.GetExtendedAttributesElement();
	}
}
