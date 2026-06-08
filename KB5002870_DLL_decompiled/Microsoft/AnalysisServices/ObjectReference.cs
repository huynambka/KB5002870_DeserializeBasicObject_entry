using System;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices;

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

	private const int DataSourceMask = 16;

	private const int DataSourcePermissionMask = 32;

	private const int DataSourceViewMask = 64;

	private const int DatabasePermissionMask = 128;

	private const int DimensionMask = 256;

	private const int DimensionPermissionMask = 512;

	private const int CubeMask = 1024;

	private const int MdxScriptMask = 2048;

	private const int CubePermissionMask = 4096;

	private const int PerspectiveMask = 8192;

	private const int MeasureGroupMask = 16384;

	private const int AggregationDesignMask = 32768;

	private const int PartitionMask = 65536;

	private const int MiningStructureMask = 131072;

	private const int MiningStructurePermissionMask = 262144;

	private const int MiningModelMask = 524288;

	private const int MiningModelPermissionMask = 1048576;

	private string assemblyID;

	private string roleID;

	private string traceID;

	private string databaseID;

	private string dataSourceID;

	private string dataSourceViewID;

	private string databasePermissionID;

	private string dimensionID;

	private string dimensionPermissionID;

	private string cubeID;

	private string mdxScriptID;

	private string cubePermissionID;

	private string perspectiveID;

	private string measureGroupID;

	private string aggregationDesignID;

	private string partitionID;

	private string miningStructureID;

	private string miningStructurePermissionID;

	private string miningModelID;

	private string miningModelPermissionID;

	private string dataSourcePermissionID;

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

	private static int[] AcceptedCombinations = new int[24]
	{
		0, 1, 2, 4, 8, 9, 10, 24, 56, 72,
		136, 264, 776, 1032, 3080, 5128, 9224, 17416, 50184, 82952,
		131080, 393224, 655368, 1703944
	};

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
			if (dataSourceID != null)
			{
				num |= 0x10;
			}
			if (dataSourceViewID != null)
			{
				num |= 0x40;
			}
			if (databasePermissionID != null)
			{
				num |= 0x80;
			}
			if (dimensionID != null)
			{
				num |= 0x100;
			}
			if (dimensionPermissionID != null)
			{
				num |= 0x200;
			}
			if (cubeID != null)
			{
				num |= 0x400;
			}
			if (mdxScriptID != null)
			{
				num |= 0x800;
			}
			if (cubePermissionID != null)
			{
				num |= 0x1000;
			}
			if (perspectiveID != null)
			{
				num |= 0x2000;
			}
			if (measureGroupID != null)
			{
				num |= 0x4000;
			}
			if (aggregationDesignID != null)
			{
				num |= 0x8000;
			}
			if (partitionID != null)
			{
				num |= 0x10000;
			}
			if (miningStructureID != null)
			{
				num |= 0x20000;
			}
			if (miningStructurePermissionID != null)
			{
				num |= 0x40000;
			}
			if (miningModelID != null)
			{
				num |= 0x80000;
			}
			if (miningModelPermissionID != null)
			{
				num |= 0x100000;
			}
			if (dataSourcePermissionID != null)
			{
				num |= 0x20;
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

	public string DataSourceID
	{
		get
		{
			return dataSourceID;
		}
		set
		{
			dataSourceID = Utils.Trim(value);
		}
	}

	public string DataSourcePermissionID
	{
		get
		{
			return dataSourcePermissionID;
		}
		set
		{
			dataSourcePermissionID = Utils.Trim(value);
		}
	}

	public string DataSourceViewID
	{
		get
		{
			return dataSourceViewID;
		}
		set
		{
			dataSourceViewID = Utils.Trim(value);
		}
	}

	public string DatabasePermissionID
	{
		get
		{
			return databasePermissionID;
		}
		set
		{
			databasePermissionID = Utils.Trim(value);
		}
	}

	public string DimensionID
	{
		get
		{
			return dimensionID;
		}
		set
		{
			dimensionID = Utils.Trim(value);
		}
	}

	public string DimensionPermissionID
	{
		get
		{
			return dimensionPermissionID;
		}
		set
		{
			dimensionPermissionID = Utils.Trim(value);
		}
	}

	public string CubeID
	{
		get
		{
			return cubeID;
		}
		set
		{
			cubeID = Utils.Trim(value);
		}
	}

	public string MdxScriptID
	{
		get
		{
			return mdxScriptID;
		}
		set
		{
			mdxScriptID = Utils.Trim(value);
		}
	}

	public string CubePermissionID
	{
		get
		{
			return cubePermissionID;
		}
		set
		{
			cubePermissionID = Utils.Trim(value);
		}
	}

	public string PerspectiveID
	{
		get
		{
			return perspectiveID;
		}
		set
		{
			perspectiveID = Utils.Trim(value);
		}
	}

	public string MeasureGroupID
	{
		get
		{
			return measureGroupID;
		}
		set
		{
			measureGroupID = Utils.Trim(value);
		}
	}

	public string AggregationDesignID
	{
		get
		{
			return aggregationDesignID;
		}
		set
		{
			aggregationDesignID = Utils.Trim(value);
		}
	}

	public string PartitionID
	{
		get
		{
			return partitionID;
		}
		set
		{
			partitionID = Utils.Trim(value);
		}
	}

	public string MiningStructureID
	{
		get
		{
			return miningStructureID;
		}
		set
		{
			miningStructureID = Utils.Trim(value);
		}
	}

	public string MiningStructurePermissionID
	{
		get
		{
			return miningStructurePermissionID;
		}
		set
		{
			miningStructurePermissionID = Utils.Trim(value);
		}
	}

	public string MiningModelID
	{
		get
		{
			return miningModelID;
		}
		set
		{
			miningModelID = Utils.Trim(value);
		}
	}

	public string MiningModelPermissionID
	{
		get
		{
			return miningModelPermissionID;
		}
		set
		{
			miningModelPermissionID = Utils.Trim(value);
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
		if (dataSourceID != null)
		{
			if (!((MajorObject)database).IsLoaded && !forceLoad)
			{
				return null;
			}
			DataSource dataSource = database.DataSources.Find(dataSourceID);
			if (dataSource == null)
			{
				return null;
			}
			if (dataSourcePermissionID != null)
			{
				if (((MajorObject)dataSource).IsLoaded || forceLoad)
				{
					return dataSource.DataSourcePermissions.Find(dataSourcePermissionID);
				}
				return null;
			}
			return dataSource;
		}
		if (dataSourceViewID != null)
		{
			if (((MajorObject)database).IsLoaded || forceLoad)
			{
				return database.DataSourceViews.Find(dataSourceViewID);
			}
			return null;
		}
		if (databasePermissionID != null)
		{
			if (((MajorObject)database).IsLoaded || forceLoad)
			{
				return database.DatabasePermissions.Find(databasePermissionID);
			}
			return null;
		}
		if (roleID != null)
		{
			if (((MajorObject)database).IsLoaded || forceLoad)
			{
				return database.Roles.Find(roleID);
			}
			return null;
		}
		if (dimensionID != null)
		{
			if (!((MajorObject)database).IsLoaded && !forceLoad)
			{
				return null;
			}
			Dimension dimension = database.Dimensions.Find(dimensionID);
			if (dimension == null)
			{
				return null;
			}
			if (dimensionPermissionID != null)
			{
				if (((MajorObject)dimension).IsLoaded || forceLoad)
				{
					return dimension.DimensionPermissions.Find(dimensionPermissionID);
				}
				return null;
			}
			return dimension;
		}
		if (cubeID != null)
		{
			if (!((MajorObject)database).IsLoaded && !forceLoad)
			{
				return null;
			}
			Cube cube = database.Cubes.Find(cubeID);
			if (cube == null)
			{
				return null;
			}
			if (mdxScriptID != null)
			{
				if (((MajorObject)cube).IsLoaded || forceLoad)
				{
					return cube.MdxScripts.Find(mdxScriptID);
				}
				return null;
			}
			if (cubePermissionID != null)
			{
				if (((MajorObject)cube).IsLoaded || forceLoad)
				{
					return cube.CubePermissions.Find(cubePermissionID);
				}
				return null;
			}
			if (measureGroupID != null)
			{
				if (!((MajorObject)cube).IsLoaded && !forceLoad)
				{
					return null;
				}
				MeasureGroup measureGroup = cube.MeasureGroups.Find(measureGroupID);
				if (measureGroup == null)
				{
					return null;
				}
				if (aggregationDesignID != null)
				{
					if (((MajorObject)measureGroup).IsLoaded || forceLoad)
					{
						return measureGroup.AggregationDesigns.Find(aggregationDesignID);
					}
					return null;
				}
				if (partitionID != null)
				{
					if (((MajorObject)measureGroup).IsLoaded || forceLoad)
					{
						return measureGroup.Partitions.Find(partitionID);
					}
					return null;
				}
				return measureGroup;
			}
			if (perspectiveID != null)
			{
				if (((MajorObject)cube).IsLoaded || forceLoad)
				{
					return cube.Perspectives.Find(perspectiveID);
				}
				return null;
			}
			return cube;
		}
		if (miningStructureID != null)
		{
			if (!((MajorObject)database).IsLoaded && !forceLoad)
			{
				return null;
			}
			MiningStructure miningStructure = database.MiningStructures.Find(miningStructureID);
			if (miningStructure == null)
			{
				return null;
			}
			if (miningStructurePermissionID != null)
			{
				if (((MajorObject)miningStructure).IsLoaded || forceLoad)
				{
					return miningStructure.MiningStructurePermissions.Find(miningStructurePermissionID);
				}
				return null;
			}
			if (miningModelID != null)
			{
				if (!((MajorObject)miningStructure).IsLoaded && !forceLoad)
				{
					return null;
				}
				MiningModel miningModel = miningStructure.MiningModels.Find(miningModelID);
				if (miningModel == null)
				{
					return null;
				}
				if (miningModelPermissionID != null)
				{
					if (((MajorObject)miningModel).IsLoaded || forceLoad)
					{
						return miningModel.MiningModelPermissions.Find(miningModelPermissionID);
					}
					return null;
				}
				return miningModel;
			}
			return miningStructure;
		}
		if (assemblyID != null)
		{
			if (((MajorObject)database).IsLoaded || forceLoad)
			{
				return database.Assemblies.Find(assemblyID);
			}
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
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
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
		if (assemblyID != null)
		{
			if (((MajorObject)server).IsLoaded || forceLoad)
			{
				return server.Assemblies.Find(assemblyID);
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
			ObjectPath val = new ObjectPath().Push((ObjectType)1000, databaseName);
			if (tableName != null)
			{
				val.Push((ObjectType)3, tableName);
				if (partitionName != null)
				{
					val.Push((ObjectType)6, partitionName);
				}
				else if (columnName != null)
				{
					val.Push((ObjectType)4, columnName);
					if (hasAttributeHierarchy)
					{
						val.Push((ObjectType)5, string.Empty);
					}
				}
				else if (hierarchyName != null)
				{
					val.Push((ObjectType)9, hierarchyName);
				}
			}
			else if (relationshipName != null)
			{
				val.Push((ObjectType)7, relationshipName);
			}
			else if (perspectiveName != null)
			{
				val.Push((ObjectType)29, perspectiveName);
			}
			else if (roleName != null)
			{
				val.Push((ObjectType)34, roleName);
				if (roleMembershipName != null)
				{
					val.Push((ObjectType)35, roleMembershipName);
				}
				else if (tablePermissionName != null)
				{
					val.Push((ObjectType)36, tablePermissionName);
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
			return ObjectTreeHelper.LocateObjectByPath(val, (MetadataObject)(object)database.Model);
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
		if (dataSourceID != null)
		{
			writer.WriteElementString("DataSourceID", dataSourceID);
		}
		if (dataSourceViewID != null)
		{
			writer.WriteElementString("DataSourceViewID", dataSourceViewID);
		}
		if (databasePermissionID != null)
		{
			writer.WriteElementString("DatabasePermissionID", databasePermissionID);
		}
		if (dimensionID != null)
		{
			writer.WriteElementString("DimensionID", dimensionID);
		}
		if (dimensionPermissionID != null)
		{
			writer.WriteElementString("DimensionPermissionID", dimensionPermissionID);
		}
		if (cubeID != null)
		{
			writer.WriteElementString("CubeID", cubeID);
		}
		if (mdxScriptID != null)
		{
			writer.WriteElementString("MdxScriptID", mdxScriptID);
		}
		if (cubePermissionID != null)
		{
			writer.WriteElementString("CubePermissionID", cubePermissionID);
		}
		if (perspectiveID != null)
		{
			writer.WriteElementString("PerspectiveID", perspectiveID);
		}
		if (measureGroupID != null)
		{
			writer.WriteElementString("MeasureGroupID", measureGroupID);
		}
		if (aggregationDesignID != null)
		{
			writer.WriteElementString("AggregationDesignID", aggregationDesignID);
		}
		if (partitionID != null)
		{
			writer.WriteElementString("PartitionID", partitionID);
		}
		if (miningStructureID != null)
		{
			writer.WriteElementString("MiningStructureID", miningStructureID);
		}
		if (miningStructurePermissionID != null)
		{
			writer.WriteElementString("MiningStructurePermissionID", miningStructurePermissionID);
		}
		if (miningModelID != null)
		{
			writer.WriteElementString("MiningModelID", miningModelID);
		}
		if (miningModelPermissionID != null)
		{
			writer.WriteElementString("MiningModelPermissionID", miningModelPermissionID);
		}
		if (dataSourcePermissionID != null)
		{
			writer.WriteElementString("DataSourcePermissionID", dataSourcePermissionID);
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
				DataSourceID = reader.ReadElementString();
				break;
			case "DataSourceViewID":
				DataSourceViewID = reader.ReadElementString();
				break;
			case "DatabasePermissionID":
				DatabasePermissionID = reader.ReadElementString();
				break;
			case "DimensionID":
				DimensionID = reader.ReadElementString();
				break;
			case "DimensionPermissionID":
				DimensionPermissionID = reader.ReadElementString();
				break;
			case "CubeID":
				CubeID = reader.ReadElementString();
				break;
			case "MdxScriptID":
				MdxScriptID = reader.ReadElementString();
				break;
			case "CubePermissionID":
				CubePermissionID = reader.ReadElementString();
				break;
			case "PerspectiveID":
				PerspectiveID = reader.ReadElementString();
				break;
			case "MeasureGroupID":
				MeasureGroupID = reader.ReadElementString();
				break;
			case "AggregationDesignID":
				AggregationDesignID = reader.ReadElementString();
				break;
			case "PartitionID":
				PartitionID = reader.ReadElementString();
				break;
			case "MiningStructureID":
				MiningStructureID = reader.ReadElementString();
				break;
			case "MiningStructurePermissionID":
				MiningStructurePermissionID = reader.ReadElementString();
				break;
			case "MiningModelID":
				MiningModelID = reader.ReadElementString();
				break;
			case "MiningModelPermissionID":
				MiningModelPermissionID = reader.ReadElementString();
				break;
			case "DataSourcePermissionID":
				DataSourcePermissionID = reader.ReadElementString();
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
