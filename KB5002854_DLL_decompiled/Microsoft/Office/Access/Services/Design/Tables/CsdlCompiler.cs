using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.DataMacros;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class CsdlCompiler
{
	private static int IndexCount { get; set; }

	internal void CompileTableFromDefinition(Table table, string definition, IValidateCsdl validator, SecureSqlCommand command = null)
	{
		ULS.SendTraceTag(669898u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "CsdlCompiler.Compile: Start populating schema information for table '{0}'.", table.Name);
		try
		{
			XElement xElement = Axl.Parse(definition);
			XElement xElement2 = xElement.Elements().Single((XElement e) => e.Name == TableDefinition.EntityTypeElement);
			if (!string.Equals(table.Name, xElement2.Attribute(TableDefinition.AxlDisplayNameAttribute).Value, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(836697u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.CompileTableFromDefinition: EntityType name '{0}' does not match the table name '{1}'.", xElement2.Attribute(TableDefinition.AxlDisplayNameAttribute).Value, table.Name);
				throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
			}
			CompileEntityType(xElement, xElement2, table, validator, command);
		}
		catch (AccessServerMessageIdException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(669900u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.Compile: {{{0}}}.", ex2);
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported, ex2);
		}
		ULS.SendTraceTag(669901u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "CsdlCompiler.Compile: Finish populating schema information for table '{0}'.", table.Name);
	}

	private void CompileEntityType(XElement schemaNode, XElement entityTypeNode, Table table, IValidateCsdl validator, SecureSqlCommand command = null)
	{
		IndexCount = 0;
		CompileColumns(entityTypeNode, table, validator, command);
		CompilePrimaryKey(entityTypeNode, table, validator);
		CompileForeignKeys(schemaNode, table);
		CompileUniqueConstraints(entityTypeNode, table);
		CompileIndexes(entityTypeNode, table);
		CompileCheckConstraints(entityTypeNode, table);
		CompileDefaultConstraints(entityTypeNode, table);
		CompileEventDataMacros(entityTypeNode, table, validator);
		CompileExtendedAttributes(entityTypeNode.Element(TableDefinition.AxlExtendedAttributesElement), table.ExtendedAttributes);
		if (IndexCount > 32)
		{
			throw new TableException(AccessServerMessageId.TableException_TooManyIndexes, table.Name);
		}
	}

	internal static void CompileColumns(XElement entityNode, Table table, IValidateCsdl validator, SecureSqlCommand command = null)
	{
		IEnumerable<XElement> enumerable = entityNode.Elements(TableDefinition.PropertyElement);
		if (!validator.IsValidPropertyList(enumerable))
		{
			ULS.SendTraceTag(669902u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.CompileEntityType: Found {0} Property definition(s) in Table CSDL.", enumerable.Count());
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
		List<Column> list = new List<Column>();
		foreach (XElement item in enumerable)
		{
			CompileProperty(item, table, validator, list, command);
		}
		if (list.Any())
		{
			TryRecompileFailedColumns(list, command);
		}
	}

	private static void CompileProperty(XElement node, Table table, IValidateCsdl validator, List<Column> failedColumns, SecureSqlCommand command = null)
	{
		Column column = new Column();
		foreach (XAttribute item in from a in node.Attributes()
			where string.IsNullOrEmpty(a.Name.Namespace.ToString()) && !a.IsNamespaceDeclaration
			select a)
		{
			ProcessDefaultAttributes(column, item);
		}
		foreach (XAttribute item2 in from a in node.Attributes()
			where a.Name.Namespace == Axl.AxlNamespace
			select a)
		{
			ProcessAxlAttribute(column, item2, table);
		}
		table.CsdlToAxlColumn[column.GetCsdlName(table)] = column.Name;
		if (column.ComputedValue != null)
		{
			column.ComputedValue.AxlValue = node.Element(TableDefinition.AxlExpressionElement);
			if (!CompileComputedColumnExpression(column, suppressException: true, command))
			{
				failedColumns.Add(column);
			}
		}
		if (column.SqlType == SqlDbType.Image)
		{
			column.Properties.Image = true;
		}
		TableException exception = new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		if (!IsValidColumnSchema(table, column) || !validator.IsValidColumn(column, command, out exception))
		{
			throw exception;
		}
		CompileExtendedAttributes(node.Element(TableDefinition.AxlExtendedAttributesElement), column.ExtendedAttributes);
		table.AddColumn(column.Name, column);
		table.ExtractSourceInfo(column);
	}

	private static void ProcessDefaultAttributes(Column column, XAttribute attribute)
	{
		if (attribute.Name == TableDefinition.NameAttribute)
		{
			column.SetCsdlName(attribute.Value);
		}
		else if (attribute.Name == TableDefinition.PropertyTypeAttribute)
		{
			column.SqlType = GetSqlDbType(attribute.Value, out var udt);
			if (DesignUtilities.ViewsShouldUseOdata)
			{
				column.SqlUdt = udt;
			}
		}
		else if (attribute.Name == TableDefinition.PropertyNullableAttribute)
		{
			column.IsNullable = (bool)attribute;
		}
		else if (attribute.Name == TableDefinition.PropertyMaxLengthAttribute)
		{
			if (!string.IsNullOrEmpty(attribute.Value))
			{
				column.MaxLength = (attribute.Value.Equals("Max", StringComparison.Ordinal) ? (-1) : ((int)attribute));
			}
		}
		else if (attribute.Name == TableDefinition.PropertyPrecisionAttribute)
		{
			column.Precision = (int)attribute;
		}
		else if (attribute.Name == TableDefinition.PropertyScaleAttribute)
		{
			column.Scale = (int)attribute;
		}
		else if (!column.Properties.ProcessNonAxlColumnAccessPropertyAttribute(attribute))
		{
			ULS.SendTraceTag(669904u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.ProcessDefaultAttributes: Unsupported attribute '{0}' for property '{1}'.", attribute.Name, column.Name);
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
	}

	private static void ProcessAxlAttribute(Column column, XAttribute attribute, Table table = null)
	{
		if (attribute.Name == TableDefinition.AxlObjectIdAttribute)
		{
			column.ID = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlDisplayNameAttribute)
		{
			column.Name = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlUnderlyingTypeAttribute)
		{
			column.SqlType = Column.GetUnderlyingType(attribute.Value);
		}
		else if (attribute.Name == TableDefinition.AxlUdtAttribute)
		{
			column.SqlUdt = attribute.Value;
		}
		else if (attribute.Name == TableDefinition.AxlStoreGeneratedPatternAttribute)
		{
			if (string.Equals("Identity", attribute.Value, StringComparison.Ordinal))
			{
				column.IsIdentity = true;
				return;
			}
			if (!string.Equals("Computed", attribute.Value, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(2103046u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Column.ProcessAxlAttributes: Unsupported value '{0}' for StorageGeneratedPattern attribute in property '{1}'.", attribute.Value, column.Name);
				throw new TableException(AccessServerMessageId.TableException_InvalidColumn, column.Name);
			}
			if (table == null)
			{
				throw new TableException(AccessServerMessageId.TableException_InvalidColumn, column.Name);
			}
			column.ComputedValue = new ComputedColumnValue(table);
		}
		else if (!column.Properties.ProcessAxlColumnAccessPropertyAttribute(attribute) && attribute.Name != TableDefinition.AxlInternalNameAttribute)
		{
			ULS.SendTraceTag(2103047u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Column.ProcessAxlAttributes: Unsupported attribute '{0}' for property '{1}'.", attribute.Name, column.Name);
			throw new TableException(AccessServerMessageId.TableException_InvalidColumn, column.Name);
		}
	}

	internal static SqlDbType GetSqlDbType(string typeString, out string udt)
	{
		udt = null;
		switch (typeString)
		{
		case "TimeStamp":
			return SqlDbType.Timestamp;
		case "Int32":
			return SqlDbType.Int;
		case "Double":
			return SqlDbType.Float;
		case "Decimal":
			return SqlDbType.Decimal;
		case "String":
			return SqlDbType.NVarChar;
		case "Time":
			return SqlDbType.Time;
		case "DateTime":
			return SqlDbType.Date;
		case "Boolean":
			return SqlDbType.Bit;
		case "Binary":
			if (!ContextScope.Current.Application.Properties.NewImageStorage)
			{
				return SqlDbType.VarBinary;
			}
			return SqlDbType.Image;
		case "[AccessExternal].[Document]":
		case "[AccessExternal].[User]":
			udt = typeString;
			return SqlDbType.NVarChar;
		default:
			ULS.SendTraceTag(836698u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.GetSqlDbType: Invalid column Type '{0}'.", typeString);
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
	}

	private static bool IsValidColumnSchema(Table table, Column column)
	{
		if (string.IsNullOrEmpty(column.Name) || table.Columns.ContainsKey(column.Name))
		{
			ULS.SendTraceTag(836699u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.IsValidColumnSchema: Column '{0}' is already defined.", column.Name);
			throw new TableException(AccessServerMessageId.TableException_DuplicateColumnName, column.Name);
		}
		return DesignUtilities.IsValidAxlName(column.Name);
	}

	private static void TryRecompileFailedColumns(IEnumerable<Column> failedColumns, SecureSqlCommand command = null)
	{
		while (failedColumns.Any())
		{
			int num = failedColumns.Count();
			ULS.SendTraceTag(1642572u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.TryRecompileFailedColumns: Trying to re-compile the failed {0} columns.", num);
			IEnumerable<Column> enumerable = failedColumns.Where((Column col) => !RecompileColumn(col, suppressException: true, command));
			if (enumerable.Count() == num)
			{
				RecompileColumn(enumerable.First(), suppressException: false, command);
			}
			failedColumns = enumerable;
		}
	}

	private static bool RecompileColumn(Column column, bool suppressException, SecureSqlCommand command = null)
	{
		return CompileComputedColumnExpression(column, suppressException, command);
	}

	private static bool CompileComputedColumnExpression(Column column, bool suppressException, SecureSqlCommand command = null)
	{
		try
		{
			ULS.SendTraceTag(1642574u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "CsdlCompiler.CompileComputedColumnExpression: Compiling the expression for column {0}.", column.Name);
			column.SqlType = column.ComputedValue.ExpressionValue.GetSqlType(command);
		}
		catch (TableException ex)
		{
			if (suppressException)
			{
				return false;
			}
			if (ex.ExceptionMessage.Id == AccessServerMessageId.TableException_InvalidFieldInExpression)
			{
				throw new TableException(AccessServerMessageId.TableException_InvalidComputedColumnExpression, column.Name);
			}
			throw;
		}
		return true;
	}

	private static void CompileKeyPropertyRef(XElement node, Table table, Key key)
	{
		string value = node.Attribute(TableDefinition.NameAttribute).Value;
		if (!table.CsdlToAxlColumn.TryGetValue(value, out var value2))
		{
			ULS.SendTraceTag(2187973u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.CompileKeyPropertyRef: PropertyRef CSDL name '{0}' not found", value);
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
		if (key.KeyColumns.ContainsKey(value2))
		{
			ULS.SendTraceTag(836700u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.CompileKeyPropertyRef: PropertyRef name '{0}' found multiple times in table definition.", value2);
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
		key.KeyColumns.Add(value2, value2);
	}

	private static void CompileAxlPropertyRef(XElement node, Key key)
	{
		string value = node.Attribute(TableDefinition.NameAttribute).Value;
		if (key.KeyColumns.Keys.Contains(value))
		{
			ULS.SendTraceTag(2187974u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.CompileAxlPropertyRef: PropertyRef name '{0}' found multiple times in table definition.", value);
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
		key.KeyColumns.Add(value, value);
	}

	internal static void CompilePrimaryKey(XElement entityNode, Table table, IValidateCsdl validator)
	{
		IEnumerable<XElement> enumerable = entityNode.Elements(TableDefinition.KeyElement);
		if (!validator.IsValidPrimaryKeyElementList(enumerable))
		{
			ULS.SendTraceTag(669908u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.CompilePrimaryKey: Found {0} Key definition(s) in Table CSDL.", enumerable.Elements().Count());
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
		if (enumerable.Count() <= 0)
		{
			return;
		}
		Key key = new Key(Table.ComposePrimaryKeyName(table.Name));
		foreach (XElement item in enumerable.First().Elements(TableDefinition.PropertyRefElement))
		{
			CompileKeyPropertyRef(item, table, key);
		}
		if (!key.ValidateConstraint(table, validator))
		{
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
		table.Constraints.Add(key.Name, key);
		table.PrimaryKey = key;
		IndexCount++;
	}

	internal static void CompileForeignKeys(XElement schemaNode, Table table)
	{
		foreach (XElement item in schemaNode.Elements(TableDefinition.AssociationElement))
		{
			if (!CompileAssociation(item, table))
			{
				ULS.SendTraceTag(836701u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.CompileForeignKeys: Invalid Association node '{0}'.", item.ToString());
				throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
			}
		}
		foreach (XElement item2 in schemaNode.Element(TableDefinition.EntityContainerElement).Elements(TableDefinition.AssociationSetElement))
		{
			if (!VerifyAssociationSet(item2, table))
			{
				ULS.SendTraceTag(836702u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.CompileForeignKeys: Invalid AssociationSet node '{0}'.", item2.ToString());
				throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
			}
		}
	}

	private static bool CompileAssociation(XElement associationNode, Table table)
	{
		ForeignKey foreignKey = new ForeignKey();
		foreignKey.Name = associationNode.Attribute(TableDefinition.NameAttribute).Value;
		XAttribute xAttribute = associationNode.Attribute(TableDefinition.AxlObjectIdAttribute);
		if (xAttribute != null)
		{
			foreignKey.ID = xAttribute.Value;
		}
		foreach (XElement item in associationNode.Elements(TableDefinition.EndElement))
		{
			if (!CompileAssociationEnd(item, foreignKey))
			{
				return false;
			}
		}
		XElement referentialConstraintNode = associationNode.Elements().Single((XElement e) => e.Name == TableDefinition.ReferentialConstraintElement);
		if (CompileReferentialConstraintChild(referentialConstraintNode, foreignKey.PrincipalKey, TableDefinition.PrincipalElement) && CompileReferentialConstraintChild(referentialConstraintNode, foreignKey.DependentKey, TableDefinition.DependentElement) && VerifyAssociationNode(associationNode, foreignKey) && foreignKey.ValidateConstraint(table))
		{
			table.Constraints.Add(foreignKey.Name, foreignKey);
			return true;
		}
		return false;
	}

	private static bool CompileAssociationEnd(XElement endNode, ForeignKey foreignKey)
	{
		string value = endNode.Attribute(TableDefinition.EndMultiplicityAttribute).Value;
		Key key = ((value == "1") ? foreignKey.PrincipalKey : foreignKey.DependentKey);
		key.CsdlName = endNode.Attribute(TableDefinition.EndRoleAttribute).Value;
		key.Name = endNode.Attribute(TableDefinition.AxlDisplayNameAttribute).Value;
		if (!CompileOnDelete(endNode.Element(TableDefinition.OnDeleteElement), foreignKey))
		{
			return false;
		}
		return true;
	}

	private static bool CompileReferentialConstraintChild(XElement referentialConstraintNode, Key key, XName childName)
	{
		XElement xElement = referentialConstraintNode.Elements().Single((XElement e) => e.Name == childName);
		foreach (XElement item in xElement.Elements(TableDefinition.AxlPropertyRefElement))
		{
			CompileAxlPropertyRef(item, key);
		}
		return true;
	}

	private static bool VerifyAssociationNode(XElement assosiationNode, ForeignKey foreignkey)
	{
		IEnumerable<XElement> enumerable = assosiationNode.Elements(TableDefinition.EndElement);
		if (enumerable.Count() == 2)
		{
			return VerifyAssociationEndNodes(enumerable, foreignkey);
		}
		return false;
	}

	private static bool VerifyAssociationEndNodes(IEnumerable<XElement> endNodes, ForeignKey foreignKey)
	{
		bool flag = false;
		bool result = false;
		foreach (XElement endNode in endNodes)
		{
			string value = endNode.Attribute(TableDefinition.EndMultiplicityAttribute).Value;
			string value2 = endNode.Attribute(TableDefinition.EndTypeAttribute).Value;
			switch (value)
			{
			case "1":
				if (!string.Equals(string.Concat(TableDefinition.AccessStorePrefixDot, foreignKey.PrincipalKey.CsdlName), value2, StringComparison.Ordinal))
				{
					ULS.SendTraceTag(836703u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.VerifyAssociationEndNodes: Invalid Principal End node '{0}'.", endNode.ToString());
					return false;
				}
				flag = true;
				break;
			case "*":
				if (!string.Equals(string.Concat(TableDefinition.AccessStorePrefixDot, foreignKey.DependentKey.CsdlName), value2, StringComparison.Ordinal))
				{
					ULS.SendTraceTag(836704u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.VerifyAssociationEndNodes: Invalid Dependent End node '{0}'.", endNode.ToString());
					return false;
				}
				result = true;
				break;
			default:
				return false;
			}
		}
		if (flag)
		{
			return result;
		}
		return false;
	}

	private static bool CompileOnDelete(XElement onDeleteNode, ForeignKey foreignKey)
	{
		if (onDeleteNode != null)
		{
			string value = onDeleteNode.Attribute(TableDefinition.OnDeleteActionAttribute).Value;
			switch (value)
			{
			case "Cascade":
				foreignKey.CascadeDelete = true;
				break;
			case "None":
				foreignKey.CascadeDelete = false;
				break;
			default:
				ULS.SendTraceTag(2187975u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.CompileOnDelete: Invalid OnDelete Action {0}", value);
				return false;
			}
		}
		return true;
	}

	private static bool VerifyAssociationSet(XElement associationSetNode, Table table)
	{
		ForeignKey foreignKey = table.Constraints[associationSetNode.Attribute(TableDefinition.NameAttribute).Value] as ForeignKey;
		IEnumerable<XElement> enumerable = associationSetNode.Elements(TableDefinition.EndElement);
		if (foreignKey != null && enumerable.Count() == 2)
		{
			return VerifyAssociationSetEndNodes(enumerable, foreignKey);
		}
		return false;
	}

	private static bool VerifyAssociationSetEndNodes(IEnumerable<XElement> endNodes, ForeignKey foreignkey)
	{
		bool flag = false;
		bool flag2 = false;
		foreach (XElement endNode in endNodes)
		{
			if (!flag && string.Equals(foreignkey.PrincipalKey.CsdlName, endNode.Attribute(TableDefinition.EndEntitySetAttribute).Value, StringComparison.Ordinal))
			{
				flag = true;
			}
			else if (!flag2 && string.Equals(foreignkey.DependentKey.CsdlName, endNode.Attribute(TableDefinition.EndEntitySetAttribute).Value, StringComparison.Ordinal))
			{
				flag2 = true;
			}
		}
		if (flag)
		{
			return flag2;
		}
		return false;
	}

	internal static void CompileIndexes(XElement entityNode, Table table)
	{
		foreach (XElement item in from e in entityNode.Elements()
			where e.Name == TableDefinition.IndexElement
			select e)
		{
			Index index = new Index(item.Attribute(TableDefinition.AxlNameAttribute).Value, item.Attribute(TableDefinition.AxlCaptionAttribute).Value);
			XAttribute xAttribute = item.Attribute(TableDefinition.AxlObjectIdAttribute);
			if (xAttribute != null)
			{
				index.ID = xAttribute.Value;
			}
			foreach (XElement item2 in item.Elements(TableDefinition.AxlPropertyRefElement))
			{
				CompileIndexColumnsPropertyRef(item2, index.IndexColumns, table);
			}
			if (!index.ValidateConstraint(table))
			{
				throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
			}
			table.Constraints.Add(index.Name, index);
			IndexCount++;
		}
	}

	internal static void CompileUniqueConstraints(XElement entityNode, Table table)
	{
		foreach (XElement item in from e in entityNode.Elements()
			where e.Name == TableDefinition.UniqueElement
			select e)
		{
			AccessUniqueConstraint accessUniqueConstraint = new AccessUniqueConstraint(item.Attribute(TableDefinition.AxlNameAttribute).Value, item.Attribute(TableDefinition.AxlCaptionAttribute).Value);
			XAttribute xAttribute = item.Attribute(TableDefinition.AxlObjectIdAttribute);
			if (xAttribute != null)
			{
				accessUniqueConstraint.ID = xAttribute.Value;
			}
			foreach (XElement item2 in item.Elements(TableDefinition.AxlPropertyRefElement))
			{
				CompileIndexColumnsPropertyRef(item2, accessUniqueConstraint.IndexColumns, table);
			}
			if (!accessUniqueConstraint.ValidateConstraint(table))
			{
				throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
			}
			table.Constraints.Add(accessUniqueConstraint.Name, accessUniqueConstraint);
			IndexCount++;
		}
	}

	internal static void CompileIndexColumnsPropertyRef(XElement propertyRefNode, ICollection<IndexColumn> indexColumns, Table table)
	{
		string name = propertyRefNode.Attribute(TableDefinition.NameAttribute).Value;
		if (indexColumns.Any((IndexColumn column) => string.Equals(column.ColumnName, name, StringComparison.Ordinal)))
		{
			ULS.SendTraceTag(836705u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.CompileIndexPropertyRef: PropertyRef Name '{0}' found multiple times in table definition.", name);
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
		if (table.Columns.ContainsKey(name) && table.Columns[name].Properties.Image)
		{
			throw new TableException(AccessServerMessageId.AccessSqlException_SqlError1919, name, table.Name);
		}
		bool isSortDescending = false;
		if (propertyRefNode.Attribute(TableDefinition.DirectionAttribute) != null && string.Equals(propertyRefNode.Attribute(TableDefinition.DirectionAttribute).Value, "Descending", StringComparison.Ordinal))
		{
			isSortDescending = true;
		}
		indexColumns.Add(new IndexColumn(name, isSortDescending));
	}

	internal void CompileCheckConstraints(XElement entityNode, Table table)
	{
		foreach (XElement item in entityNode.Elements(TableDefinition.CheckConstraintElement))
		{
			CompileCheckConstraint(item, table);
		}
	}

	internal void CompileCheckConstraint(XElement checkConstraintNode, Table table)
	{
		CheckConstraint checkConstraint = new CheckConstraint(table);
		checkConstraint.Name = checkConstraintNode.Attribute(TableDefinition.AxlNameAttribute).Value;
		checkConstraint.IsEnforced = GetCheckConstraintEnforcedValue();
		checkConstraint.CheckData = (bool)checkConstraintNode.Attribute(TableDefinition.AxlCheckDataAttribute);
		XAttribute xAttribute = checkConstraintNode.Attribute(TableDefinition.AxlMessageAttribute);
		if (xAttribute != null)
		{
			checkConstraint.Message = checkConstraintNode.Attribute(TableDefinition.AxlMessageAttribute).Value;
		}
		XAttribute xAttribute2 = checkConstraintNode.Attribute(TableDefinition.AxlObjectIdAttribute);
		if (xAttribute2 != null)
		{
			checkConstraint.ID = xAttribute2.Value;
		}
		checkConstraint.AxlValue = checkConstraintNode.Element(TableDefinition.AxlExpressionElement);
		checkConstraint.IsColumnConstraint = false;
		checkConstraint.CheckConstraintObject = new KeyValuePair<string, string>(table.Name, table.Name);
		foreach (XElement item in checkConstraintNode.Elements(TableDefinition.AxlPropertyRefElement))
		{
			string value = item.Attribute(TableDefinition.NameAttribute).Value;
			if (!checkConstraint.IsColumnConstraint)
			{
				checkConstraint.IsColumnConstraint = true;
				checkConstraint.CheckConstraintObject = new KeyValuePair<string, string>(value, value);
				continue;
			}
			ULS.SendTraceTag(836706u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.CompileCheckConstraint: Check constraint defined on more than one column - '{0}'.", checkConstraintNode.ToString());
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
		if (!checkConstraint.ValidateConstraint(table))
		{
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
		table.Constraints.Add(checkConstraint.Name, checkConstraint);
	}

	public virtual bool GetCheckConstraintEnforcedValue()
	{
		return true;
	}

	internal static void CompileDefaultConstraints(XElement entityNode, Table table)
	{
		foreach (XElement item in entityNode.Elements(TableDefinition.DefaultConstraintElement))
		{
			CompileDefaultConstraint(item, table);
		}
	}

	internal static void CompileDefaultConstraint(XElement defaultConstraintNode, Table table)
	{
		DefaultConstraint defaultConstraint = new DefaultConstraint(table);
		defaultConstraint.Name = defaultConstraintNode.Attribute(TableDefinition.AxlNameAttribute).Value;
		XAttribute xAttribute = defaultConstraintNode.Attribute(TableDefinition.AxlObjectIdAttribute);
		if (xAttribute != null)
		{
			defaultConstraint.ID = xAttribute.Value;
		}
		defaultConstraint.DefaultValue.AxlValue = defaultConstraintNode.Element(TableDefinition.AxlExpressionElement);
		XElement xElement = defaultConstraintNode.Elements(TableDefinition.AxlPropertyRefElement).Single();
		string value = xElement.Attribute(TableDefinition.NameAttribute).Value;
		defaultConstraint.DefaultColumn = new KeyValuePair<string, string>(value, value);
		if (!defaultConstraint.ValidateConstraint(table))
		{
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
		table.Constraints.Add(defaultConstraint.Name, defaultConstraint);
		table.Columns[defaultConstraint.DefaultColumn.Key].DefaultValue = defaultConstraint.DefaultValue;
	}

	private static void CompileEventDataMacros(XElement entityNode, Table table, IValidateCsdl validator)
	{
		IEnumerable<XElement> enumerable = entityNode.Elements(TableDefinition.AxlEventDataMacroElement);
		if (!validator.IsValidDataMacroList(enumerable))
		{
			ULS.SendTraceTag(669910u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CsdlCompiler.CompileEventDataMacros: Found {0} datamacro definition(s) in Table CSDL.", enumerable.Count());
			throw new TableException(AccessServerMessageId.TableException_CsdlDefinitionNotSupported);
		}
		foreach (XElement item in enumerable)
		{
			CompileDataMacro(item, table);
		}
	}

	private static void CompileDataMacro(XElement node, Table table)
	{
		DataMacro dataMacro = new DataMacro();
		XAttribute xAttribute = node.Attribute(TableDefinition.EventDataMacroAxlVersionAttribute);
		if (xAttribute != null)
		{
			dataMacro.LastModified = Convert.ToDateTime(xAttribute.Value, CultureInfo.InvariantCulture);
		}
		XElement xElement = node.Elements().Single((XElement e) => e.Name == TableDefinition.AxlDataMacroElement);
		if (xElement.Descendants().Count() > 0)
		{
			dataMacro.Definition = xElement.ToString();
		}
		if (!string.IsNullOrEmpty(dataMacro.Definition) || !string.IsNullOrEmpty(dataMacro.Version))
		{
			dataMacro.EventType = (DataMacroEventType)Enum.Parse(typeof(DataMacroEventType), xElement.Attribute(TableDefinition.EventDataMacroAxlEventAttribute).Value);
			dataMacro.ObjectTypeDescription = SqlSourceType.Trigger;
			dataMacro.Name = MacroCompilationUtility.GetEventMacroName(table.Name, dataMacro.EventType);
			table.ChildObjects.Add(dataMacro);
		}
	}

	private static void CompileExtendedAttributes(XElement node, ExtendedAttributes extendedAttrs)
	{
		extendedAttrs.SetExtendedAttributesFromXml(node);
	}
}
