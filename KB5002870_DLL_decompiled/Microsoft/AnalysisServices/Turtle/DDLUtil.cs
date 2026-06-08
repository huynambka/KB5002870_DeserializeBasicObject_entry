using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public static class DDLUtil
{
	private class DDLRequestListComparer : IComparer<List<DDLRequest>>
	{
		public int Compare(List<DDLRequest> l1, List<DDLRequest> l2)
		{
			ObjectType objectType = l1[0].objectType;
			ObjectType objectType2 = l2[0].objectType;
			return ObjectTreeUtil.TypeComparer.Compare(objectType, objectType2);
		}
	}

	internal static XElement CreateRowElement()
	{
		return new XElement(DDLConstants.row);
	}

	internal static bool SkipProperty(MetadataObject obj, int property, ScriptGenerationMode mode)
	{
		if ((mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade || obj.IsNew) && obj is Level)
		{
			Level level = (Level)obj;
			if (property == 3 && level.Name.Equals(level.Column.Name, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool SkipObject(MetadataObject obj, ScriptGenerationMode mode)
	{
		if (obj.IsNew || (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade))
		{
			return false;
		}
		switch (obj.ObjectType)
		{
		case ObjectType.Column:
		{
			Column column = (Column)obj;
			switch (column.Type)
			{
			case ColumnType.RowNumber:
			case ColumnType.CalculatedTableColumn:
				return true;
			}
			break;
		}
		case ObjectType.AttributeHierarchy:
			return true;
		}
		return false;
	}

	internal static void AddXmlProperty(XElement row, string name, string value)
	{
		XElement xElement = new XElement(XNS.rst + name);
		try
		{
			XmlNamespaceManager nsMgr = new XmlNamespaceManager(new NameTable());
			XmlParserContext context = new XmlParserContext(null, nsMgr, null, XmlSpace.Preserve);
			using XmlTextReader xmlTextReader = new XmlTextReader(value, XmlNodeType.Element, context);
			xmlTextReader.MoveToContent();
			XElement content = XElement.Load(xmlTextReader);
			xElement.Add(content);
		}
		catch
		{
			if (!Server.DisableValidation)
			{
				throw;
			}
			xElement.Add(value);
		}
		row.Add(xElement);
	}

	internal static void AddProperty(XElement row, string name, string value)
	{
		row.Add(new XElement(XNS.rst + name, value));
	}

	private static void AddObjectNameToPath(XElement row, MetadataObject obj, string prefix)
	{
		if (obj is INamedObject)
		{
			INamedObject namedObject = (INamedObject)obj;
			if (namedObject.HasNameChanged && !obj.IsNew)
			{
				throw new Exception($"Name of the {obj.ClassName} object '{namedObject.Name}' changed, can't use it in a DDL request");
			}
			AddProperty(row, prefix + obj.ClassName, namedObject.Name);
		}
	}

	internal static void AddObjectPath(XElement row, MetadataObject obj, string prefix)
	{
		List<MetadataObject> list = new List<MetadataObject>();
		MetadataObject metadataObject = obj;
		while (metadataObject != null && metadataObject.Parent != null)
		{
			if (metadataObject is INamedObject)
			{
				list.Add(metadataObject);
			}
			metadataObject = metadataObject.Parent;
		}
		list.Reverse();
		foreach (MetadataObject item in list)
		{
			AddObjectNameToPath(row, item, prefix);
		}
	}

	internal static void AddObjectPathOrId(XElement row, MetadataObject obj, DDLType ddlType, ScriptGenerationMode mode = ScriptGenerationMode.Regular)
	{
		AddObjectPathOrId(row, obj, DDLRowsetTypeFromDDLType(ddlType), mode);
	}

	internal static void AddObjectPathOrId(XElement row, MetadataObject obj, DDLRowsetType ddlType, ScriptGenerationMode mode = ScriptGenerationMode.Regular)
	{
		if (obj is Model)
		{
			return;
		}
		switch (ddlType)
		{
		case DDLRowsetType.Create:
			if (NeedsParentId(obj))
			{
				if (obj.Parent.ObjectType != ObjectType.Model && obj.Parent.ID != 0uL && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
				{
					AddProperty(row, GetParentIdColumn(obj), obj.Parent.ID.ToString());
				}
				else
				{
					AddObjectPath(row, obj.Parent, GetParentIdColumn(obj) + ".");
				}
				if (NeedsParentType(obj))
				{
					AddProperty(row, GetParentTypeColumn(obj), ((int)obj.Parent.ObjectType).ToString());
				}
			}
			break;
		case DDLRowsetType.Alter:
		case DDLRowsetType.Rename:
		case DDLRowsetType.Delete:
			AddProperty(row, "ID", obj.ID.ToString());
			break;
		case DDLRowsetType.Refresh:
		case DDLRowsetType.Bindings:
			if (obj.ID != 0uL)
			{
				AddProperty(row, "ID", obj.ID.ToString());
			}
			else if (!(obj is Model))
			{
				AddObjectPath(row, obj, "ID.");
			}
			break;
		}
	}

	private static bool NeedsParentId(MetadataObject obj)
	{
		if (obj.Parent != null && obj.Parent.Parent != null)
		{
			return true;
		}
		return obj.ObjectType switch
		{
			ObjectType.Annotation => true, 
			ObjectType.ExtendedMetadata => true, 
			_ => false, 
		};
	}

	private static bool NeedsParentType(MetadataObject obj)
	{
		return obj.ObjectType switch
		{
			ObjectType.Annotation => true, 
			ObjectType.ExtendedMetadata => true, 
			_ => false, 
		};
	}

	private static string GetParentIdColumn(MetadataObject obj)
	{
		return obj.ObjectType switch
		{
			ObjectType.DataSource => "ModelID", 
			ObjectType.Table => "ModelID", 
			ObjectType.Column => "TableID", 
			ObjectType.Partition => "TableID", 
			ObjectType.Relationship => "ModelID", 
			ObjectType.Measure => "TableID", 
			ObjectType.Hierarchy => "TableID", 
			ObjectType.Level => "HierarchyID", 
			ObjectType.Annotation => "ObjectID", 
			ObjectType.KPI => "MeasureID", 
			ObjectType.Culture => "ModelID", 
			ObjectType.ObjectTranslation => "CultureID", 
			ObjectType.LinguisticMetadata => "CultureID", 
			ObjectType.Perspective => "ModelID", 
			ObjectType.PerspectiveTable => "PerspectiveID", 
			ObjectType.PerspectiveColumn => "PerspectiveTableID", 
			ObjectType.PerspectiveHierarchy => "PerspectiveTableID", 
			ObjectType.PerspectiveMeasure => "PerspectiveTableID", 
			ObjectType.Role => "ModelID", 
			ObjectType.RoleMembership => "RoleID", 
			ObjectType.TablePermission => "RoleID", 
			ObjectType.Variation => "ColumnID", 
			ObjectType.Set => "TableID", 
			ObjectType.PerspectiveSet => "PerspectiveTableID", 
			ObjectType.ExtendedMetadata => "ObjectID", 
			_ => throw new OopsException("Invalid object type {0}", obj.ObjectType), 
		};
	}

	private static string GetParentTypeColumn(MetadataObject obj)
	{
		return obj.ObjectType switch
		{
			ObjectType.Annotation => "ObjectType", 
			ObjectType.ExtendedMetadata => "ObjectType", 
			_ => throw new OopsException("Invalid object type {0}", obj.ObjectType), 
		};
	}

	internal static XName GetDDLRequestElementName(DDLType ddlType)
	{
		return ddlType switch
		{
			DDLType.Alter => DDLConstants.Alter, 
			DDLType.Create => DDLConstants.Create, 
			DDLType.Delete => DDLConstants.Delete, 
			DDLType.Refresh => DDLConstants.Refresh, 
			DDLType.Rename => DDLConstants.Rename, 
			DDLType.Upgrade => DDLConstants.Upgrade, 
			DDLType.SequencePoint => DDLConstants.SequencePoint, 
			_ => throw new OopsException("Unhandled DDL type"), 
		};
	}

	private static XElement FormatAlterLikeRequest(string databaseID, DDLType ddlType, Dictionary<ObjectType, List<DDLRequest>> requests, UpdateParameters updateParams = null)
	{
		XElement xElement = new XElement(GetDDLRequestElementName(ddlType), new XElement(XNS.tmddl + "DatabaseID", databaseID));
		if (updateParams != null)
		{
			if (updateParams.PushedDataParam != null)
			{
				xElement.Add(new XElement(XNS.tmddl + "PushedData", updateParams.PushedDataParam.Name));
				if (updateParams.EndOfDataParam != null)
				{
					xElement.Add(new XElement(XNS.tmddl + "EndOfData", updateParams.EndOfDataParam.Name));
				}
			}
			else
			{
				Util.Verify(updateParams.EndOfDataParam == null);
			}
		}
		if (requests != null && requests.Count > 0)
		{
			List<List<DDLRequest>> list = new List<List<DDLRequest>>(requests.Values.Where((List<DDLRequest> l) => l.Count != 0));
			list.Sort(new DDLRequestListComparer());
			List<DDLRequest> list2 = new List<DDLRequest>();
			foreach (List<DDLRequest> item in list)
			{
				list2.AddRange(item);
			}
			xElement.Add(WrapObjects(list2));
		}
		return xElement;
	}

	public static XElement FormatCreate(string databaseID, Dictionary<ObjectType, List<DDLRequest>> requests)
	{
		return FormatAlterLikeRequest(databaseID, DDLType.Create, requests);
	}

	internal static XElement FormatAlter(string databaseID, ObjectType objectType, DDLRequest request)
	{
		List<DDLRequest> list = new List<DDLRequest>();
		list.Add(request);
		Dictionary<ObjectType, List<DDLRequest>> dictionary = new Dictionary<ObjectType, List<DDLRequest>>();
		dictionary[objectType] = list;
		return FormatAlterLikeRequest(databaseID, DDLType.Alter, dictionary);
	}

	public static XElement FormatAlter(string databaseID, Dictionary<ObjectType, List<DDLRequest>> requests)
	{
		return FormatAlterLikeRequest(databaseID, DDLType.Alter, requests);
	}

	public static XElement FormatRename(string databaseID, Dictionary<ObjectType, List<DDLRequest>> requests)
	{
		return FormatAlterLikeRequest(databaseID, DDLType.Rename, requests);
	}

	internal static XElement FormatUpgrade(string databaseID, Dictionary<ObjectType, List<DDLRequest>> requests)
	{
		return FormatAlterLikeRequest(databaseID, DDLType.Upgrade, requests);
	}

	internal static XElement FormatSequencePoint(string databaseID)
	{
		return FormatAlterLikeRequest(databaseID, DDLType.SequencePoint, null);
	}

	public static XElement FormatRefresh(string databaseID, Dictionary<ObjectType, List<DDLRequest>> requests)
	{
		return FormatRefresh(databaseID, requests, null);
	}

	internal static XElement FormatRefresh(string databaseID, Dictionary<ObjectType, List<DDLRequest>> requests, UpdateParameters updateParams)
	{
		XElement xElement = FormatAlterLikeRequest(databaseID, DDLType.Refresh, requests, updateParams);
		if (updateParams != null && updateParams.OOLBindings != null)
		{
			FormatOOLBindings(xElement, updateParams.OOLBindings);
		}
		return xElement;
	}

	private static void FormatOOLBindings(XElement refreshElement, OutOfLineBindings oolBindings)
	{
		XElement xElement = new XElement(XNS.tmddl + "Bindings");
		foreach (OutOfLineBinding binding in oolBindings.Bindings)
		{
			xElement.Add(FormatOOLBinding(binding));
		}
		refreshElement.Add(xElement);
	}

	private static XElement FormatOOLBinding(OutOfLineBinding binding)
	{
		XElement xElement = new XElement(XNS.tmddl + "Binding");
		if (binding.TargetObject != null)
		{
			FormatOOLBindingTarget(binding.TargetObject, xElement);
		}
		FormatOOLBindingEntries(binding.Entries, xElement);
		return xElement;
	}

	private static void FormatOOLBindingEntries(ObjectType objectType, IEnumerable<OutOfLineBinding.Entry> entries, XElement elmBinding)
	{
		List<MetadataObject> list = new List<MetadataObject>();
		Dictionary<MetadataObject, Dictionary<string, object>> dictionary = new Dictionary<MetadataObject, Dictionary<string, object>>();
		foreach (OutOfLineBinding.Entry entry in entries)
		{
			if (!dictionary.TryGetValue(entry.Object, out var value))
			{
				value = new Dictionary<string, object>(StringComparer.Ordinal);
				dictionary.Add(entry.Object, value);
				list.Add(entry.Object);
			}
			value.Add(entry.PropertyName, entry.PropertyValue);
		}
		XElement xElement = FormatCollection(objectType, DDLRowsetType.Bindings);
		elmBinding.Add(xElement);
		foreach (MetadataObject item in list)
		{
			Dictionary<string, object> propValues = dictionary[item];
			xElement.Add(item.FormatOOLBindingRow(propValues));
		}
	}

	private static void FormatOOLBindingEntries(IEnumerable<OutOfLineBinding.Entry> entries, XElement elmBinding)
	{
		Dictionary<ObjectType, List<OutOfLineBinding.Entry>> dictionary = new Dictionary<ObjectType, List<OutOfLineBinding.Entry>>();
		foreach (OutOfLineBinding.Entry entry in entries)
		{
			if (!dictionary.TryGetValue(entry.Object.ObjectType, out var value))
			{
				value = new List<OutOfLineBinding.Entry>();
				dictionary.Add(entry.Object.ObjectType, value);
			}
			value.Add(entry);
		}
		for (int i = 0; i < 41; i++)
		{
			ObjectType objectType = (ObjectType)i;
			if (dictionary.TryGetValue(objectType, out var value2))
			{
				FormatOOLBindingEntries(objectType, value2, elmBinding);
			}
		}
	}

	private static void FormatOOLBindingEntry(OutOfLineBinding.Entry entry, XElement elmBinding)
	{
		throw new OopsException("TODO: TM: Implement me");
	}

	private static void FormatOOLBindingTarget(MetadataObject obj, XElement elmBinding)
	{
		if (!obj.ID.IsNull)
		{
			elmBinding.Add(new XElement(XNS.tmddl + "ObjectID", obj.ID));
			return;
		}
		if (obj is Partition)
		{
			Partition partition = (Partition)obj;
			elmBinding.Add(new XElement(XNS.tmddl + "TableName", partition.Table.Name), new XElement(XNS.tmddl + "PartitionName", partition.Name));
			return;
		}
		if (obj is Table)
		{
			Table table = (Table)obj;
			elmBinding.Add(new XElement(XNS.tmddl + "TableName", table.Name));
			return;
		}
		throw new OopsException("Unsupported target type");
	}

	internal static XElement FormatDelete(string databaseID, IEnumerable<DDLRequest> requests)
	{
		return new XElement(GetDDLRequestElementName(DDLType.Delete), new XElement(XNS.tmddl + "DatabaseID", databaseID), WrapObjects(requests));
	}

	internal static IEnumerable<XElement> WrapObjects(IEnumerable<DDLRequest> requests)
	{
		if (requests.FirstOrDefault() == null)
		{
			return new List<XElement>();
		}
		DDLType ddlType = requests.First().ddlType;
		XElement xElement = null;
		ObjectType objectType = ObjectType.Null;
		List<XElement> list = new List<XElement>();
		foreach (DDLRequest request in requests)
		{
			if (request.objectType != objectType)
			{
				xElement = FormatCollection(request.objectType, ddlType);
				objectType = request.objectType;
				list.Add(xElement);
			}
			xElement.Add(request.xml);
		}
		return list;
	}

	internal static XElement WrapObject(DDLRequest req)
	{
		IEnumerable<XElement> source = WrapObjects(new DDLRequest[1] { req });
		return source.First();
	}

	private static XElement FormatDataTableParameter(DataTable table)
	{
		XElement xElement = new XElement(XNS.ana + "Value");
		using XmlWriter writer = xElement.CreateWriter();
		table.WriteXml(writer, writeHierarchy: false);
		return xElement;
	}

	private static XElement FormatParameterValue(object value)
	{
		if (value is DataTable)
		{
			return FormatDataTableParameter((DataTable)value);
		}
		throw new OopsException();
	}

	private static XElement FormatParameter(IXmlaParameter param)
	{
		return new XElement(XNS.ana + "Parameter", new XElement(XNS.ana + "Name", param.Name), param.ValueAsXElement());
	}

	private static XElement FormatParameters(IEnumerable<IXmlaParameter> parameters)
	{
		XElement xElement = new XElement(XNS.ana + "Parameters");
		foreach (IXmlaParameter parameter in parameters)
		{
			xElement.Add(FormatParameter(parameter));
		}
		return xElement;
	}

	internal static XElement AddParameters(string sessionId, IEnumerable<IXmlaParameter> parameters, XElement request)
	{
		XElement xElement = FormatParameters(parameters);
		XElement content = new XElement(XNS.ana + "Execute", new XElement(XNS.ana + "Command", request), new XElement(XNS.ana + "Properties"), xElement);
		return new XElement(XNS.soap + "Envelope", new XElement(XNS.soap + "Header", new XElement(XNS.ana + "Session", new XAttribute("SessionId", sessionId), new XAttribute("mustUnderstand", "1"))), new XElement(XNS.soap + "Body", content));
	}

	internal static DDLRowsetType DDLRowsetTypeFromDDLType(DDLType ddlType)
	{
		return (DDLRowsetType)Enum.Parse(typeof(DDLRowsetType), ddlType.ToString());
	}

	internal static XElement FormatCollection(ObjectType objectType, DDLType ddlType)
	{
		return FormatCollection(objectType, DDLRowsetTypeFromDDLType(ddlType));
	}

	internal static XElement FormatCollection(ObjectType objectType, DDLRowsetType ddlType)
	{
		switch (objectType)
		{
		case ObjectType.Model:
			return new XElement(XNS.tmddl + "Model", new XComment(" Begin " + ddlType.ToString() + " Model schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Model schema "));
		case ObjectType.DataSource:
			return new XElement(XNS.tmddl + "DataSources", new XComment(" Begin " + ddlType.ToString() + " DataSource schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " DataSource schema "));
		case ObjectType.Table:
			return new XElement(XNS.tmddl + "Tables", new XComment(" Begin " + ddlType.ToString() + " Table schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Table schema "));
		case ObjectType.Column:
			return new XElement(XNS.tmddl + "Columns", new XComment(" Begin " + ddlType.ToString() + " Column schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Column schema "));
		case ObjectType.Partition:
			return new XElement(XNS.tmddl + "Partitions", new XComment(" Begin " + ddlType.ToString() + " Partition schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Partition schema "));
		case ObjectType.Relationship:
			return new XElement(XNS.tmddl + "Relationships", new XComment(" Begin " + ddlType.ToString() + " Relationship schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Relationship schema "));
		case ObjectType.Measure:
			return new XElement(XNS.tmddl + "Measures", new XComment(" Begin " + ddlType.ToString() + " Measure schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Measure schema "));
		case ObjectType.Hierarchy:
			return new XElement(XNS.tmddl + "Hierarchies", new XComment(" Begin " + ddlType.ToString() + " Hierarchy schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Hierarchy schema "));
		case ObjectType.Level:
			return new XElement(XNS.tmddl + "Levels", new XComment(" Begin " + ddlType.ToString() + " Level schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Level schema "));
		case ObjectType.Annotation:
			return new XElement(XNS.tmddl + "Annotations", new XComment(" Begin " + ddlType.ToString() + " Annotation schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Annotation schema "));
		case ObjectType.KPI:
			return new XElement(XNS.tmddl + "Kpis", new XComment(" Begin " + ddlType.ToString() + " KPI schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " KPI schema "));
		case ObjectType.Culture:
			return new XElement(XNS.tmddl + "Cultures", new XComment(" Begin " + ddlType.ToString() + " Culture schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Culture schema "));
		case ObjectType.ObjectTranslation:
			return new XElement(XNS.tmddl + "ObjectTranslations", new XComment(" Begin " + ddlType.ToString() + " ObjectTranslation schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " ObjectTranslation schema "));
		case ObjectType.LinguisticMetadata:
			return new XElement(XNS.tmddl + "LinguisticMetadata", new XComment(" Begin " + ddlType.ToString() + " LinguisticMetadata schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " LinguisticMetadata schema "));
		case ObjectType.Perspective:
			return new XElement(XNS.tmddl + "Perspectives", new XComment(" Begin " + ddlType.ToString() + " Perspective schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Perspective schema "));
		case ObjectType.PerspectiveTable:
			return new XElement(XNS.tmddl + "PerspectiveTables", new XComment(" Begin " + ddlType.ToString() + " PerspectiveTable schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " PerspectiveTable schema "));
		case ObjectType.PerspectiveColumn:
			return new XElement(XNS.tmddl + "PerspectiveColumns", new XComment(" Begin " + ddlType.ToString() + " PerspectiveColumn schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " PerspectiveColumn schema "));
		case ObjectType.PerspectiveHierarchy:
			return new XElement(XNS.tmddl + "PerspectiveHierarchies", new XComment(" Begin " + ddlType.ToString() + " PerspectiveHierarchy schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " PerspectiveHierarchy schema "));
		case ObjectType.PerspectiveMeasure:
			return new XElement(XNS.tmddl + "PerspectiveMeasures", new XComment(" Begin " + ddlType.ToString() + " PerspectiveMeasure schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " PerspectiveMeasure schema "));
		case ObjectType.Role:
			return new XElement(XNS.tmddl + "Roles", new XComment(" Begin " + ddlType.ToString() + " Role schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Role schema "));
		case ObjectType.RoleMembership:
			return new XElement(XNS.tmddl + "RoleMemberships", new XComment(" Begin " + ddlType.ToString() + " RoleMembership schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " RoleMembership schema "));
		case ObjectType.TablePermission:
			return new XElement(XNS.tmddl + "TablePermissions", new XComment(" Begin " + ddlType.ToString() + " TablePermission schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " TablePermission schema "));
		case ObjectType.Variation:
			if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
			{
				throw new InvalidOperationException("Cannot format a DDL request for an object violating the compatibility SKU");
			}
			return new XElement(XNS.tmddl + "Variations", new XComment(" Begin " + ddlType.ToString() + " Variation schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Variation schema "));
		case ObjectType.Set:
			if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
			{
				throw new InvalidOperationException("Cannot format a DDL request for an object violating the compatibility SKU");
			}
			return new XElement(XNS.tmddl + "Sets", new XComment(" Begin " + ddlType.ToString() + " Set schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " Set schema "));
		case ObjectType.PerspectiveSet:
			if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
			{
				throw new InvalidOperationException("Cannot format a DDL request for an object violating the compatibility SKU");
			}
			return new XElement(XNS.tmddl + "PerspectiveSets", new XComment(" Begin " + ddlType.ToString() + " PerspectiveSet schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " PerspectiveSet schema "));
		case ObjectType.ExtendedMetadata:
			if ((CompatibilityContext.GetTargetSKU() & CompatibilitySKU.PbiDesktop) == 0)
			{
				throw new InvalidOperationException("Cannot format a DDL request for an object violating the compatibility SKU");
			}
			return new XElement(XNS.tmddl + "ExtendedMetadatas", new XComment(" Begin " + ddlType.ToString() + " ExtendedMetadata schema "), FormatSchema(objectType, ddlType), new XComment(" End " + ddlType.ToString() + " ExtendedMetadata schema "));
		default:
			throw new InvalidOperationException(string.Format("Invalid object type: ", objectType));
		}
	}

	internal static XElement FormatSchema(ObjectType objectType, DDLRowsetType ddlType)
	{
		XNamespace xsd = XNS.xsd;
		XElement xElement = new XElement(xsd + "sequence");
		bool flag = false;
		CompatibilitySKU targetSKU = CompatibilityContext.GetTargetSKU();
		switch (objectType)
		{
		case ObjectType.Model:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "StorageLocation", "xs:string");
				AddSchemaField(xElement, "DefaultMode", "xs:long");
				AddSchemaField(xElement, "DefaultDataView", "xs:long");
				AddSchemaField(xElement, "Culture", "xs:string");
				AddSchemaField(xElement, "Collation", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "StorageLocation", "xs:string");
				AddSchemaField(xElement, "DefaultMode", "xs:long");
				AddSchemaField(xElement, "DefaultDataView", "xs:long");
				AddSchemaField(xElement, "Culture", "xs:string");
				AddSchemaField(xElement, "Collation", "xs:string");
				break;
			case DDLRowsetType.Refresh:
				AddSchemaField(xElement, "RefreshType", "xs:long");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			case DDLRowsetType.Delete:
				break;
			}
			break;
		case ObjectType.DataSource:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "Type", "xs:long");
				AddSchemaField(xElement, "ConnectionString", "xs:string");
				AddSchemaField(xElement, "ImpersonationMode", "xs:long");
				AddSchemaField(xElement, "Account", "xs:string");
				AddSchemaField(xElement, "Password", "xs:string");
				AddSchemaField(xElement, "MaxConnections", "xs:int");
				AddSchemaField(xElement, "Isolation", "xs:long");
				AddSchemaField(xElement, "Timeout", "xs:int");
				AddSchemaField(xElement, "Provider", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.DataSource", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "ConnectionString", "xs:string");
				AddSchemaField(xElement, "ImpersonationMode", "xs:long");
				AddSchemaField(xElement, "Account", "xs:string");
				AddSchemaField(xElement, "Password", "xs:string");
				AddSchemaField(xElement, "MaxConnections", "xs:int");
				AddSchemaField(xElement, "Isolation", "xs:long");
				AddSchemaField(xElement, "Timeout", "xs:int");
				AddSchemaField(xElement, "Provider", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.DataSource", "xs:string");
				break;
			case DDLRowsetType.Bindings:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.DataSource", "xs:string");
				AddSchemaField(xElement, "ConnectionString", "xs:string");
				AddSchemaField(xElement, "ImpersonationMode", "xs:long");
				AddSchemaField(xElement, "Account", "xs:string");
				AddSchemaField(xElement, "Password", "xs:string");
				AddSchemaField(xElement, "MaxConnections", "xs:int");
				AddSchemaField(xElement, "Isolation", "xs:long");
				AddSchemaField(xElement, "Timeout", "xs:int");
				AddSchemaField(xElement, "Provider", "xs:string");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.DataSource", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Table:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "DataCategory", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "IsHidden", "xs:boolean");
				if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
				{
					AddSchemaField(xElement, "ShowAsVariationsOnly", "xs:boolean");
					AddSchemaField(xElement, "IsPrivate", "xs:boolean");
				}
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "DataCategory", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "IsHidden", "xs:boolean");
				if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
				{
					AddSchemaField(xElement, "ShowAsVariationsOnly", "xs:boolean");
					AddSchemaField(xElement, "IsPrivate", "xs:boolean");
				}
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				break;
			case DDLRowsetType.Refresh:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "RefreshType", "xs:long");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Column:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "TableID", "xs:unsignedLong");
				AddSchemaField(xElement, "TableID.Table", "xs:string");
				AddSchemaField(xElement, "ExplicitName", "xs:string");
				AddSchemaField(xElement, "InferredName", "xs:string");
				AddSchemaField(xElement, "ExplicitDataType", "xs:long");
				AddSchemaField(xElement, "DataCategory", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "IsHidden", "xs:boolean");
				AddSchemaField(xElement, "IsUnique", "xs:boolean");
				AddSchemaField(xElement, "IsKey", "xs:boolean");
				AddSchemaField(xElement, "IsNullable", "xs:boolean");
				AddSchemaField(xElement, "Alignment", "xs:long");
				AddSchemaField(xElement, "TableDetailPosition", "xs:int");
				AddSchemaField(xElement, "IsDefaultLabel", "xs:boolean");
				AddSchemaField(xElement, "IsDefaultImage", "xs:boolean");
				AddSchemaField(xElement, "SummarizeBy", "xs:long");
				AddSchemaField(xElement, "Type", "xs:long");
				AddSchemaField(xElement, "SourceColumn", "xs:string");
				AddSchemaField(xElement, "Expression", "xs:string");
				AddSchemaField(xElement, "FormatString", "xs:string");
				AddSchemaField(xElement, "IsAvailableInMDX", "xs:boolean");
				AddSchemaField(xElement, "SortByColumnID", "xs:unsignedLong");
				AddSchemaField(xElement, "SortByColumnID.Table", "xs:string");
				AddSchemaField(xElement, "SortByColumnID.Column", "xs:string");
				AddSchemaField(xElement, "KeepUniqueRows", "xs:boolean");
				AddSchemaField(xElement, "DisplayOrdinal", "xs:int");
				AddSchemaField(xElement, "SourceProviderType", "xs:string");
				AddSchemaField(xElement, "DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Column", "xs:string");
				AddSchemaField(xElement, "ExplicitName", "xs:string");
				AddSchemaField(xElement, "ExplicitDataType", "xs:long");
				AddSchemaField(xElement, "DataCategory", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "IsHidden", "xs:boolean");
				AddSchemaField(xElement, "IsUnique", "xs:boolean");
				AddSchemaField(xElement, "IsKey", "xs:boolean");
				AddSchemaField(xElement, "IsNullable", "xs:boolean");
				AddSchemaField(xElement, "Alignment", "xs:long");
				AddSchemaField(xElement, "TableDetailPosition", "xs:int");
				AddSchemaField(xElement, "IsDefaultLabel", "xs:boolean");
				AddSchemaField(xElement, "IsDefaultImage", "xs:boolean");
				AddSchemaField(xElement, "SummarizeBy", "xs:long");
				AddSchemaField(xElement, "SourceColumn", "xs:string");
				AddSchemaField(xElement, "Expression", "xs:string");
				AddSchemaField(xElement, "FormatString", "xs:string");
				AddSchemaField(xElement, "IsAvailableInMDX", "xs:boolean");
				AddSchemaField(xElement, "SortByColumnID", "xs:unsignedLong");
				AddSchemaField(xElement, "SortByColumnID.Table", "xs:string");
				AddSchemaField(xElement, "SortByColumnID.Column", "xs:string");
				AddSchemaField(xElement, "KeepUniqueRows", "xs:boolean");
				AddSchemaField(xElement, "DisplayOrdinal", "xs:int");
				AddSchemaField(xElement, "SourceProviderType", "xs:string");
				AddSchemaField(xElement, "DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Column", "xs:string");
				break;
			case DDLRowsetType.Bindings:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Column", "xs:string");
				AddSchemaField(xElement, "SourceColumn", "xs:string");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Column", "xs:string");
				AddSchemaField(xElement, "ExplicitName", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Partition:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "TableID", "xs:unsignedLong");
				AddSchemaField(xElement, "TableID.Table", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "DataSourceID", "xs:unsignedLong");
				AddSchemaField(xElement, "DataSourceID.DataSource", "xs:string");
				AddSchemaField(xElement, "QueryDefinition", "xs:string");
				AddSchemaField(xElement, "Type", "xs:long");
				AddSchemaField(xElement, "Mode", "xs:long");
				AddSchemaField(xElement, "DataView", "xs:long");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Partition", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "DataSourceID", "xs:unsignedLong");
				AddSchemaField(xElement, "DataSourceID.DataSource", "xs:string");
				AddSchemaField(xElement, "QueryDefinition", "xs:string");
				AddSchemaField(xElement, "Type", "xs:long");
				AddSchemaField(xElement, "Mode", "xs:long");
				AddSchemaField(xElement, "DataView", "xs:long");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Partition", "xs:string");
				break;
			case DDLRowsetType.Refresh:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Partition", "xs:string");
				AddSchemaField(xElement, "RefreshType", "xs:long");
				break;
			case DDLRowsetType.Bindings:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Partition", "xs:string");
				AddSchemaField(xElement, "DataSourceID", "xs:unsignedLong");
				AddSchemaField(xElement, "DataSourceID.DataSource", "xs:string");
				AddSchemaField(xElement, "QueryDefinition", "xs:string");
				AddSchemaField(xElement, "Type", "xs:long");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Partition", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Relationship:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "IsActive", "xs:boolean");
				AddSchemaField(xElement, "Type", "xs:long");
				AddSchemaField(xElement, "CrossFilteringBehavior", "xs:long");
				AddSchemaField(xElement, "JoinOnDateBehavior", "xs:long");
				AddSchemaField(xElement, "RelyOnReferentialIntegrity", "xs:boolean");
				AddSchemaField(xElement, "FromTableID", "xs:unsignedLong");
				AddSchemaField(xElement, "FromTableID.Table", "xs:string");
				AddSchemaField(xElement, "FromColumnID", "xs:unsignedLong");
				AddSchemaField(xElement, "FromColumnID.Table", "xs:string");
				AddSchemaField(xElement, "FromColumnID.Column", "xs:string");
				AddSchemaField(xElement, "FromCardinality", "xs:long");
				AddSchemaField(xElement, "ToTableID", "xs:unsignedLong");
				AddSchemaField(xElement, "ToTableID.Table", "xs:string");
				AddSchemaField(xElement, "ToColumnID", "xs:unsignedLong");
				AddSchemaField(xElement, "ToColumnID.Table", "xs:string");
				AddSchemaField(xElement, "ToColumnID.Column", "xs:string");
				AddSchemaField(xElement, "ToCardinality", "xs:long");
				AddSchemaField(xElement, "SecurityFilteringBehavior", "xs:long");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Relationship", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "IsActive", "xs:boolean");
				AddSchemaField(xElement, "Type", "xs:long");
				AddSchemaField(xElement, "CrossFilteringBehavior", "xs:long");
				AddSchemaField(xElement, "JoinOnDateBehavior", "xs:long");
				AddSchemaField(xElement, "RelyOnReferentialIntegrity", "xs:boolean");
				AddSchemaField(xElement, "FromTableID", "xs:unsignedLong");
				AddSchemaField(xElement, "FromTableID.Table", "xs:string");
				AddSchemaField(xElement, "FromColumnID", "xs:unsignedLong");
				AddSchemaField(xElement, "FromColumnID.Table", "xs:string");
				AddSchemaField(xElement, "FromColumnID.Column", "xs:string");
				AddSchemaField(xElement, "FromCardinality", "xs:long");
				AddSchemaField(xElement, "ToTableID", "xs:unsignedLong");
				AddSchemaField(xElement, "ToTableID.Table", "xs:string");
				AddSchemaField(xElement, "ToColumnID", "xs:unsignedLong");
				AddSchemaField(xElement, "ToColumnID.Table", "xs:string");
				AddSchemaField(xElement, "ToColumnID.Column", "xs:string");
				AddSchemaField(xElement, "ToCardinality", "xs:long");
				AddSchemaField(xElement, "SecurityFilteringBehavior", "xs:long");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Relationship", "xs:string");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Relationship", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Measure:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "TableID", "xs:unsignedLong");
				AddSchemaField(xElement, "TableID.Table", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "Expression", "xs:string");
				AddSchemaField(xElement, "FormatString", "xs:string");
				AddSchemaField(xElement, "IsHidden", "xs:boolean");
				AddSchemaField(xElement, "IsSimpleMeasure", "xs:boolean");
				AddSchemaField(xElement, "DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Measure", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "Expression", "xs:string");
				AddSchemaField(xElement, "FormatString", "xs:string");
				AddSchemaField(xElement, "IsHidden", "xs:boolean");
				AddSchemaField(xElement, "IsSimpleMeasure", "xs:boolean");
				AddSchemaField(xElement, "DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Measure", "xs:string");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Measure", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Hierarchy:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "TableID", "xs:unsignedLong");
				AddSchemaField(xElement, "TableID.Table", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "IsHidden", "xs:boolean");
				AddSchemaField(xElement, "DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Hierarchy", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "IsHidden", "xs:boolean");
				AddSchemaField(xElement, "DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Hierarchy", "xs:string");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Hierarchy", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Level:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "HierarchyID", "xs:unsignedLong");
				AddSchemaField(xElement, "HierarchyID.Table", "xs:string");
				AddSchemaField(xElement, "HierarchyID.Hierarchy", "xs:string");
				AddSchemaField(xElement, "Ordinal", "xs:int");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "ColumnID", "xs:unsignedLong");
				AddSchemaField(xElement, "ColumnID.Table", "xs:string");
				AddSchemaField(xElement, "ColumnID.Column", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Hierarchy", "xs:string");
				AddSchemaField(xElement, "ID.Level", "xs:string");
				AddSchemaField(xElement, "Ordinal", "xs:int");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "ColumnID", "xs:unsignedLong");
				AddSchemaField(xElement, "ColumnID.Table", "xs:string");
				AddSchemaField(xElement, "ColumnID.Column", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Hierarchy", "xs:string");
				AddSchemaField(xElement, "ID.Level", "xs:string");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Hierarchy", "xs:string");
				AddSchemaField(xElement, "ID.Level", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Annotation:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "ObjectID", "xs:unsignedLong");
				AddSchemaField(xElement, "ObjectID.DataSource", "xs:string");
				AddSchemaField(xElement, "ObjectID.Table", "xs:string");
				AddSchemaField(xElement, "ObjectID.Column", "xs:string");
				AddSchemaField(xElement, "ObjectID.Partition", "xs:string");
				AddSchemaField(xElement, "ObjectID.Relationship", "xs:string");
				AddSchemaField(xElement, "ObjectID.Measure", "xs:string");
				AddSchemaField(xElement, "ObjectID.Hierarchy", "xs:string");
				AddSchemaField(xElement, "ObjectID.Level", "xs:string");
				AddSchemaField(xElement, "ObjectID.Culture", "xs:string");
				AddSchemaField(xElement, "ObjectID.Perspective", "xs:string");
				AddSchemaField(xElement, "ObjectID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "ObjectID.PerspectiveColumn", "xs:string");
				AddSchemaField(xElement, "ObjectID.PerspectiveHierarchy", "xs:string");
				AddSchemaField(xElement, "ObjectID.PerspectiveMeasure", "xs:string");
				AddSchemaField(xElement, "ObjectID.Role", "xs:string");
				AddSchemaField(xElement, "ObjectID.RoleMembership", "xs:string");
				AddSchemaField(xElement, "ObjectID.TablePermission", "xs:string");
				if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
				{
					AddSchemaField(xElement, "ObjectID.Variation", "xs:string");
					AddSchemaField(xElement, "ObjectID.Set", "xs:string");
					AddSchemaField(xElement, "ObjectID.PerspectiveSet", "xs:string");
				}
				AddSchemaField(xElement, "ObjectType", "xs:int");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Value", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Value", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.KPI:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "MeasureID", "xs:unsignedLong");
				AddSchemaField(xElement, "MeasureID.Table", "xs:string");
				AddSchemaField(xElement, "MeasureID.Measure", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "TargetDescription", "xs:string");
				AddSchemaField(xElement, "TargetExpression", "xs:string");
				AddSchemaField(xElement, "TargetFormatString", "xs:string");
				AddSchemaField(xElement, "StatusGraphic", "xs:string");
				AddSchemaField(xElement, "StatusDescription", "xs:string");
				AddSchemaField(xElement, "StatusExpression", "xs:string");
				AddSchemaField(xElement, "TrendGraphic", "xs:string");
				AddSchemaField(xElement, "TrendDescription", "xs:string");
				AddSchemaField(xElement, "TrendExpression", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Measure", "xs:string");
				AddSchemaField(xElement, "ID.KPI", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "TargetDescription", "xs:string");
				AddSchemaField(xElement, "TargetExpression", "xs:string");
				AddSchemaField(xElement, "TargetFormatString", "xs:string");
				AddSchemaField(xElement, "StatusGraphic", "xs:string");
				AddSchemaField(xElement, "StatusDescription", "xs:string");
				AddSchemaField(xElement, "StatusExpression", "xs:string");
				AddSchemaField(xElement, "TrendGraphic", "xs:string");
				AddSchemaField(xElement, "TrendDescription", "xs:string");
				AddSchemaField(xElement, "TrendExpression", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Measure", "xs:string");
				AddSchemaField(xElement, "ID.KPI", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Culture:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Culture", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Culture", "xs:string");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Culture", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.ObjectTranslation:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "CultureID", "xs:unsignedLong");
				AddSchemaField(xElement, "CultureID.Culture", "xs:string");
				AddSchemaField(xElement, "ObjectID", "xs:unsignedLong");
				AddSchemaField(xElement, "ObjectID.DataSource", "xs:string");
				AddSchemaField(xElement, "ObjectID.Table", "xs:string");
				AddSchemaField(xElement, "ObjectID.Column", "xs:string");
				AddSchemaField(xElement, "ObjectID.Partition", "xs:string");
				AddSchemaField(xElement, "ObjectID.Relationship", "xs:string");
				AddSchemaField(xElement, "ObjectID.Measure", "xs:string");
				AddSchemaField(xElement, "ObjectID.Hierarchy", "xs:string");
				AddSchemaField(xElement, "ObjectID.Level", "xs:string");
				AddSchemaField(xElement, "ObjectID.Culture", "xs:string");
				AddSchemaField(xElement, "ObjectID.Perspective", "xs:string");
				AddSchemaField(xElement, "ObjectID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "ObjectID.PerspectiveColumn", "xs:string");
				AddSchemaField(xElement, "ObjectID.PerspectiveHierarchy", "xs:string");
				AddSchemaField(xElement, "ObjectID.PerspectiveMeasure", "xs:string");
				AddSchemaField(xElement, "ObjectID.Role", "xs:string");
				AddSchemaField(xElement, "ObjectID.RoleMembership", "xs:string");
				AddSchemaField(xElement, "ObjectID.TablePermission", "xs:string");
				if ((targetSKU & CompatibilitySKU.PbiDesktop) != CompatibilitySKU.None)
				{
					AddSchemaField(xElement, "ObjectID.Variation", "xs:string");
					AddSchemaField(xElement, "ObjectID.Set", "xs:string");
					AddSchemaField(xElement, "ObjectID.PerspectiveSet", "xs:string");
				}
				AddSchemaField(xElement, "ObjectType", "xs:int");
				AddSchemaField(xElement, "Property", "xs:long");
				AddSchemaField(xElement, "Value", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "Value", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.LinguisticMetadata:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "CultureID", "xs:unsignedLong");
				AddSchemaField(xElement, "CultureID.Culture", "xs:string");
				flag = true;
				AddSchemaField(xElement, "Content", "rs:xmlDocument");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Culture", "xs:string");
				AddSchemaField(xElement, "ID.LinguisticMetadata", "xs:string");
				flag = true;
				AddSchemaField(xElement, "Content", "rs:xmlDocument");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Culture", "xs:string");
				AddSchemaField(xElement, "ID.LinguisticMetadata", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Perspective:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Perspective", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Perspective", "xs:string");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Perspective", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.PerspectiveTable:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "PerspectiveID", "xs:unsignedLong");
				AddSchemaField(xElement, "PerspectiveID.Perspective", "xs:string");
				AddSchemaField(xElement, "TableID", "xs:unsignedLong");
				AddSchemaField(xElement, "TableID.Table", "xs:string");
				AddSchemaField(xElement, "IncludeAll", "xs:boolean");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Perspective", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "TableID", "xs:unsignedLong");
				AddSchemaField(xElement, "TableID.Table", "xs:string");
				AddSchemaField(xElement, "IncludeAll", "xs:boolean");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Perspective", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveTable", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.PerspectiveColumn:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "PerspectiveTableID", "xs:unsignedLong");
				AddSchemaField(xElement, "PerspectiveTableID.Perspective", "xs:string");
				AddSchemaField(xElement, "PerspectiveTableID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "ColumnID", "xs:unsignedLong");
				AddSchemaField(xElement, "ColumnID.Table", "xs:string");
				AddSchemaField(xElement, "ColumnID.Column", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Perspective", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveColumn", "xs:string");
				AddSchemaField(xElement, "ColumnID", "xs:unsignedLong");
				AddSchemaField(xElement, "ColumnID.Table", "xs:string");
				AddSchemaField(xElement, "ColumnID.Column", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Perspective", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveColumn", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.PerspectiveHierarchy:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "PerspectiveTableID", "xs:unsignedLong");
				AddSchemaField(xElement, "PerspectiveTableID.Perspective", "xs:string");
				AddSchemaField(xElement, "PerspectiveTableID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "HierarchyID", "xs:unsignedLong");
				AddSchemaField(xElement, "HierarchyID.Table", "xs:string");
				AddSchemaField(xElement, "HierarchyID.Hierarchy", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Perspective", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveHierarchy", "xs:string");
				AddSchemaField(xElement, "HierarchyID", "xs:unsignedLong");
				AddSchemaField(xElement, "HierarchyID.Table", "xs:string");
				AddSchemaField(xElement, "HierarchyID.Hierarchy", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Perspective", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveHierarchy", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.PerspectiveMeasure:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "PerspectiveTableID", "xs:unsignedLong");
				AddSchemaField(xElement, "PerspectiveTableID.Perspective", "xs:string");
				AddSchemaField(xElement, "PerspectiveTableID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "MeasureID", "xs:unsignedLong");
				AddSchemaField(xElement, "MeasureID.Table", "xs:string");
				AddSchemaField(xElement, "MeasureID.Measure", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Perspective", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveMeasure", "xs:string");
				AddSchemaField(xElement, "MeasureID", "xs:unsignedLong");
				AddSchemaField(xElement, "MeasureID.Table", "xs:string");
				AddSchemaField(xElement, "MeasureID.Measure", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Perspective", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveMeasure", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Role:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "ModelPermission", "xs:long");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Role", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "ModelPermission", "xs:long");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Role", "xs:string");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Role", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.RoleMembership:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "RoleID", "xs:unsignedLong");
				AddSchemaField(xElement, "RoleID.Role", "xs:string");
				AddSchemaField(xElement, "MemberName", "xs:string");
				AddSchemaField(xElement, "MemberID", "xs:string");
				AddSchemaField(xElement, "IdentityProvider", "xs:string");
				AddSchemaField(xElement, "MemberType", "xs:long");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Role", "xs:string");
				AddSchemaField(xElement, "ID.RoleMembership", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Role", "xs:string");
				AddSchemaField(xElement, "ID.RoleMembership", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.TablePermission:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "RoleID", "xs:unsignedLong");
				AddSchemaField(xElement, "RoleID.Role", "xs:string");
				AddSchemaField(xElement, "TableID", "xs:unsignedLong");
				AddSchemaField(xElement, "TableID.Table", "xs:string");
				AddSchemaField(xElement, "FilterExpression", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Role", "xs:string");
				AddSchemaField(xElement, "ID.TablePermission", "xs:string");
				AddSchemaField(xElement, "TableID", "xs:unsignedLong");
				AddSchemaField(xElement, "TableID.Table", "xs:string");
				AddSchemaField(xElement, "FilterExpression", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Role", "xs:string");
				AddSchemaField(xElement, "ID.TablePermission", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Variation:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "ColumnID", "xs:unsignedLong");
				AddSchemaField(xElement, "ColumnID.Table", "xs:string");
				AddSchemaField(xElement, "ColumnID.Column", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "RelationshipID", "xs:unsignedLong");
				AddSchemaField(xElement, "RelationshipID.Relationship", "xs:string");
				AddSchemaField(xElement, "DefaultHierarchyID", "xs:unsignedLong");
				AddSchemaField(xElement, "DefaultHierarchyID.Table", "xs:string");
				AddSchemaField(xElement, "DefaultHierarchyID.Hierarchy", "xs:string");
				AddSchemaField(xElement, "DefaultColumnID", "xs:unsignedLong");
				AddSchemaField(xElement, "DefaultColumnID.Table", "xs:string");
				AddSchemaField(xElement, "DefaultColumnID.Column", "xs:string");
				AddSchemaField(xElement, "IsDefault", "xs:boolean");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Column", "xs:string");
				AddSchemaField(xElement, "ID.Variation", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "RelationshipID", "xs:unsignedLong");
				AddSchemaField(xElement, "RelationshipID.Relationship", "xs:string");
				AddSchemaField(xElement, "DefaultHierarchyID", "xs:unsignedLong");
				AddSchemaField(xElement, "DefaultHierarchyID.Table", "xs:string");
				AddSchemaField(xElement, "DefaultHierarchyID.Hierarchy", "xs:string");
				AddSchemaField(xElement, "DefaultColumnID", "xs:unsignedLong");
				AddSchemaField(xElement, "DefaultColumnID.Table", "xs:string");
				AddSchemaField(xElement, "DefaultColumnID.Column", "xs:string");
				AddSchemaField(xElement, "IsDefault", "xs:boolean");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Column", "xs:string");
				AddSchemaField(xElement, "ID.Variation", "xs:string");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Column", "xs:string");
				AddSchemaField(xElement, "ID.Variation", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Set:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "TableID", "xs:unsignedLong");
				AddSchemaField(xElement, "TableID.Table", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "Expression", "xs:string");
				AddSchemaField(xElement, "IsDynamic", "xs:boolean");
				AddSchemaField(xElement, "IsHidden", "xs:boolean");
				AddSchemaField(xElement, "DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Set", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "Description", "xs:string");
				AddSchemaField(xElement, "Expression", "xs:string");
				AddSchemaField(xElement, "IsDynamic", "xs:boolean");
				AddSchemaField(xElement, "IsHidden", "xs:boolean");
				AddSchemaField(xElement, "DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Set", "xs:string");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Table", "xs:string");
				AddSchemaField(xElement, "ID.Set", "xs:string");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.PerspectiveSet:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "PerspectiveTableID", "xs:unsignedLong");
				AddSchemaField(xElement, "PerspectiveTableID.Perspective", "xs:string");
				AddSchemaField(xElement, "PerspectiveTableID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "SetID", "xs:unsignedLong");
				AddSchemaField(xElement, "SetID.Table", "xs:string");
				AddSchemaField(xElement, "SetID.Set", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Perspective", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveSet", "xs:string");
				AddSchemaField(xElement, "SetID", "xs:unsignedLong");
				AddSchemaField(xElement, "SetID.Table", "xs:string");
				AddSchemaField(xElement, "SetID.Set", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "ID.Perspective", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "ID.PerspectiveSet", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.ExtendedMetadata:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				AddSchemaField(xElement, "ObjectID", "xs:unsignedLong");
				AddSchemaField(xElement, "ObjectID.DataSource", "xs:string");
				AddSchemaField(xElement, "ObjectID.Table", "xs:string");
				AddSchemaField(xElement, "ObjectID.Column", "xs:string");
				AddSchemaField(xElement, "ObjectID.Partition", "xs:string");
				AddSchemaField(xElement, "ObjectID.Relationship", "xs:string");
				AddSchemaField(xElement, "ObjectID.Measure", "xs:string");
				AddSchemaField(xElement, "ObjectID.Hierarchy", "xs:string");
				AddSchemaField(xElement, "ObjectID.Level", "xs:string");
				AddSchemaField(xElement, "ObjectID.Culture", "xs:string");
				AddSchemaField(xElement, "ObjectID.Perspective", "xs:string");
				AddSchemaField(xElement, "ObjectID.PerspectiveTable", "xs:string");
				AddSchemaField(xElement, "ObjectID.PerspectiveColumn", "xs:string");
				AddSchemaField(xElement, "ObjectID.PerspectiveHierarchy", "xs:string");
				AddSchemaField(xElement, "ObjectID.PerspectiveMeasure", "xs:string");
				AddSchemaField(xElement, "ObjectID.Role", "xs:string");
				AddSchemaField(xElement, "ObjectID.RoleMembership", "xs:string");
				AddSchemaField(xElement, "ObjectID.TablePermission", "xs:string");
				AddSchemaField(xElement, "ObjectID.Variation", "xs:string");
				AddSchemaField(xElement, "ObjectID.Set", "xs:string");
				AddSchemaField(xElement, "ObjectID.PerspectiveSet", "xs:string");
				AddSchemaField(xElement, "ObjectType", "xs:int");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "ValueType", "xs:long");
				AddSchemaField(xElement, "Value", "xs:string");
				break;
			case DDLRowsetType.Alter:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "Name", "xs:string");
				AddSchemaField(xElement, "ValueType", "xs:long");
				AddSchemaField(xElement, "Value", "xs:string");
				break;
			case DDLRowsetType.Delete:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				break;
			case DDLRowsetType.Rename:
				AddSchemaField(xElement, "ID", "xs:unsignedLong");
				AddSchemaField(xElement, "Name", "xs:string");
				break;
			default:
				throw new OopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		default:
			throw new OopsException("Invalid object type {0}", objectType);
		}
		XElement xElement2 = new XElement(xsd + "schema", new XAttribute(XNamespace.Xmlns + "xs", "http://www.w3.org/2001/XMLSchema"), new XAttribute(XNamespace.Xmlns + "sql", "urn:schemas-microsoft-com:xml-sql"));
		if (flag)
		{
			xElement2.Add(new XAttribute(XNamespace.Xmlns + "rs", "urn:schemas-microsoft-com:xml-analysis:rowset"));
		}
		xElement2.Add(new XElement(xsd + "element", new XElement(xsd + "complexType", new XElement(xsd + "sequence", new XElement(xsd + "element", new XAttribute("type", "row"))))));
		xElement2.Add(new XElement(xsd + "complexType", new XAttribute("name", "row"), xElement));
		return xElement2;
	}

	private static void AddSchemaField(XElement seq, string name, string type)
	{
		AddSchemaField(seq, name, type, 0);
	}

	private static void AddSchemaField(XElement seq, string name, string type, int minOccurs)
	{
		seq.Add(new XElement(XNS.xsd + "element", new XAttribute("name", name), new XAttribute("type", type), new XAttribute(XNS.sql + "field", name), new XAttribute("minOccurs", minOccurs.ToString())));
	}
}
