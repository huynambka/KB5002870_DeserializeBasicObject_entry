using System;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

[Serializable]
public sealed class ObjectReference : IObjectReference
{
	internal class TabularObjectReferenceException : Exception
	{
	}

	private const string Tmp1 = "<Object xmlns=\"http://schemas.microsoft.com/analysisservices/2003/engine\">";

	private const string Tmp2 = "</Object>";

	private const int ServerMask = 0;

	private const int AssemblyMask = 1;

	private const int RoleMask = 2;

	private const int TraceMask = 4;

	private const int DatabaseMask = 8;

	private string assemblyID;

	private string roleID;

	private string traceID;

	private string databaseID;

	private string databaseName;

	private string modelName;

	private string tableName;

	private string partitionName;

	private string columnName;

	private bool hasAttributeHierarchy;

	private string hierarchyName;

	private string relationshipName;

	private string perspectiveName;

	private string roleName;

	private string roleMembershipName;

	private string tablePermissionName;

	private static int[] AcceptedCombinations = new int[7] { 0, 1, 2, 4, 8, 9, 10 };

	[XmlIgnore]
	public bool IsValid
	{
		get
		{
			int num = 0;
			if (assemblyID != null)
			{
				num |= 1;
			}
			if (roleID != null)
			{
				num |= 2;
			}
			if (traceID != null)
			{
				num |= 4;
			}
			if (databaseID != null)
			{
				num |= 8;
			}
			int num2 = 0;
			int num3 = AcceptedCombinations.Length - 1;
			while (num2 <= num3)
			{
				int num4 = num2 + (num3 - num2 >> 1);
				if (AcceptedCombinations[num4] == num)
				{
					return true;
				}
				if (AcceptedCombinations[num4] < num)
				{
					num2 = num4 + 1;
				}
				else
				{
					num3 = num4 - 1;
				}
			}
			return false;
		}
	}

	public string AssemblyID
	{
		get
		{
			return assemblyID;
		}
		set
		{
			assemblyID = Utils.Trim(value);
		}
	}

	public string TraceID
	{
		get
		{
			return traceID;
		}
		set
		{
			traceID = Utils.Trim(value);
		}
	}

	public string RoleID
	{
		get
		{
			return roleID;
		}
		set
		{
			roleID = Utils.Trim(value);
		}
	}

	public string DatabaseID
	{
		get
		{
			return databaseID;
		}
		set
		{
			databaseID = Utils.Trim(value);
		}
	}

	public static ObjectReference GetObjectReference(IMajorObject obj)
	{
		return obj?.ObjectReference;
	}

	public static IMajorObject ResolveObjectReference(Database database, ObjectReference objectReference)
	{
		return objectReference?.ResolveReference(database);
	}

	public static IMajorObject ResolveObjectReference(Server server, ObjectReference objectReference)
	{
		return objectReference?.ResolveReference(server);
	}

	internal static object ResolveObjectReference(Server server, ObjectReference objectReference, bool forceLoad)
	{
		return objectReference?.ResolveGenericReference(server, forceLoad);
	}

	public static ObjectReference Deserialize(XmlReader xmlReader)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (xmlReader.IsStartElement("Object", "http://schemas.microsoft.com/analysisservices/2003/engine") || xmlReader.IsStartElement("ParentObject", "http://schemas.microsoft.com/analysisservices/2003/engine"))
		{
			if (string.Compare(xmlReader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance"), bool.TrueString, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				xmlReader.Skip();
				return null;
			}
			ObjectReference objectReference = new ObjectReference();
			if (xmlReader.IsEmptyElement)
			{
				xmlReader.Skip();
			}
			else
			{
				xmlReader.ReadStartElement();
				objectReference.ReadContent(xmlReader);
				xmlReader.ReadEndElement();
			}
			return objectReference;
		}
		throw Utils.CreateSerializationException(xmlReader);
	}

	public static ObjectReference Deserialize(string xmlFragment, bool xmlFragmentIsComplete)
	{
		if (xmlFragment == null)
		{
			throw new ArgumentNullException("xmlFragment");
		}
		if (xmlFragmentIsComplete)
		{
			if (xmlFragment.Length == 0)
			{
				throw new ArgumentException(SR.Serialization_EmptyXmlString, "xmlFragment");
			}
		}
		else
		{
			xmlFragment = "<Object xmlns=\"http://schemas.microsoft.com/analysisservices/2003/engine\">" + xmlFragment + "</Object>";
		}
		return Deserialize(new XmlTextReader(xmlFragment, XmlNodeType.Element, null));
	}

	public IMajorObject ResolveReference(Database database)
	{
		return ResolveReference(database, forceLoad: true);
	}

	public IMajorObject ResolveReference(Database database, bool forceLoad)
	{
		if (database == null || databaseID == null || !IsValid)
		{
			return null;
		}
		if (!Utils.AreIDsEqual(databaseID, ((NamedComponent)database).ID))
		{
			return null;
		}
		return database;
	}

	public IMajorObject ResolveReference(Server server)
	{
		return ResolveReference(server, forceLoad: true);
	}

	public IMajorObject ResolveReference(Server server, bool forceLoad)
	{
		object obj = ResolveGenericReference(server, forceLoad);
		if (obj is IMajorObject)
		{
			return (IMajorObject)obj;
		}
		return null;
	}

	internal object ResolveGenericReference(Server server, bool forceLoad)
	{
		if (server == null || !IsValid)
		{
			return null;
		}
		if (databaseID != null)
		{
			if (((MajorObject)server).IsLoaded || forceLoad)
			{
				return ResolveReference(server.Databases.Find(databaseID), forceLoad);
			}
			return null;
		}
		if (roleID != null)
		{
			if (((MajorObject)server).IsLoaded || forceLoad)
			{
				return server.Roles.Find(roleID);
			}
			return null;
		}
		if (traceID != null)
		{
			if (((MajorObject)server).IsLoaded || forceLoad)
			{
				return server.Traces.Find(traceID);
			}
			return null;
		}
		if (databaseName != null)
		{
			if (!((MajorObject)server).IsLoaded && !forceLoad)
			{
				return null;
			}
			ObjectPath objectPath = new ObjectPath().Push(ObjectType.Database, databaseName);
			if (tableName != null)
			{
				objectPath.Push(ObjectType.Table, tableName);
				if (partitionName != null)
				{
					objectPath.Push(ObjectType.Partition, partitionName);
				}
				else if (columnName != null)
				{
					objectPath.Push(ObjectType.Column, columnName);
					if (hasAttributeHierarchy)
					{
						objectPath.Push(ObjectType.AttributeHierarchy, string.Empty);
					}
				}
				else if (hierarchyName != null)
				{
					objectPath.Push(ObjectType.Hierarchy, hierarchyName);
				}
			}
			else if (relationshipName != null)
			{
				objectPath.Push(ObjectType.Relationship, relationshipName);
			}
			else if (perspectiveName != null)
			{
				objectPath.Push(ObjectType.Perspective, perspectiveName);
			}
			else if (roleName != null)
			{
				objectPath.Push(ObjectType.Role, roleName);
				if (roleMembershipName != null)
				{
					objectPath.Push(ObjectType.RoleMembership, roleMembershipName);
				}
				else if (tablePermissionName != null)
				{
					objectPath.Push(ObjectType.TablePermission, tablePermissionName);
				}
			}
			Database database = server.Databases.FindByName(databaseName);
			if (database == null)
			{
				return null;
			}
			if (modelName == null)
			{
				return database;
			}
			if (!((Database)database).IsModelLoaded() && !forceLoad)
			{
				return null;
			}
			return ObjectTreeHelper.LocateObjectByPath(objectPath, database.Model);
		}
		return server;
	}

	public string Serialize()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = null;
		try
		{
			xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlTextWriter.Indentation = 2;
			Serialize(xmlTextWriter);
			xmlTextWriter.Flush();
			return stringWriter.ToString();
		}
		finally
		{
			xmlTextWriter?.Close();
			stringWriter.Close();
		}
	}

	public void Serialize(XmlWriter xmlWriter)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteStartElement("Object", "http://schemas.microsoft.com/analysisservices/2003/engine");
		WriteContent(xmlWriter);
		xmlWriter.WriteEndElement();
	}

	public void WriteContent(XmlWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (assemblyID != null)
		{
			writer.WriteElementString("AssemblyID", assemblyID);
		}
		if (roleID != null)
		{
			writer.WriteElementString("RoleID", roleID);
		}
		if (traceID != null)
		{
			writer.WriteElementString("TraceID", traceID);
		}
		if (databaseID != null)
		{
			writer.WriteElementString("DatabaseID", databaseID);
		}
	}

	public void ReadContent(XmlReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException();
		}
		while (reader.IsStartElement() && reader.NamespaceURI == "http://schemas.microsoft.com/analysisservices/2003/engine")
		{
			switch (reader.Name)
			{
			default:
				return;
			case "ServerID":
				reader.Skip();
				break;
			case "AssemblyID":
				AssemblyID = reader.ReadElementString();
				break;
			case "RoleID":
				RoleID = reader.ReadElementString();
				break;
			case "TraceID":
				TraceID = reader.ReadElementString();
				break;
			case "DatabaseID":
				DatabaseID = reader.ReadElementString();
				break;
			case "DataSourceID":
			case "DataSourceViewID":
			case "DatabasePermissionID":
			case "DimensionID":
			case "DimensionPermissionID":
			case "CubeID":
			case "MdxScriptID":
			case "CubePermissionID":
			case "PerspectiveID":
			case "MeasureGroupID":
			case "AggregationDesignID":
			case "PartitionID":
			case "MiningStructureID":
			case "MiningStructurePermissionID":
			case "MiningModelID":
			case "MiningModelPermissionID":
			case "DataSourcePermissionID":
				reader.Skip();
				break;
			case "Database":
				databaseName = reader.ReadElementString();
				break;
			case "Model":
				modelName = reader.ReadElementString();
				break;
			case "Table":
				tableName = reader.ReadElementString();
				break;
			case "Partition":
				partitionName = reader.ReadElementString();
				break;
			case "Column":
				columnName = reader.ReadElementString();
				break;
			case "AttributeHierarchy":
				hasAttributeHierarchy = true;
				reader.ReadElementString();
				break;
			case "Hierarchy":
				hierarchyName = reader.ReadElementString();
				break;
			case "Relationship":
				relationshipName = reader.ReadElementString();
				break;
			case "Perspective":
				perspectiveName = reader.ReadElementString();
				break;
			case "Role":
				roleID = reader.ReadElementString();
				break;
			case "RoleMembership":
				roleMembershipName = reader.ReadElementString();
				break;
			case "TablePermission":
				tablePermissionName = reader.ReadElementString();
				break;
			}
		}
	}
}
