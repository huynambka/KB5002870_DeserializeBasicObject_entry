using System;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class HierarchyRef : IEquatable<HierarchyRef>, IDataModelingObjectReference<DataModelingHierarchy>, IDataModelingObjectReference
{
	internal string HierarchyName { get; private set; }

	internal string TableName { get; private set; }

	public string LastKnownName => HierarchyName;

	public ObjectPath ObjectPath => new ObjectPath(new string[4] { "Tables", TableName, "Hierarchies", HierarchyName });

	public HierarchyRef(DataModelingHierarchy hierarchy)
	{
		TableName = hierarchy.TableName;
		HierarchyName = hierarchy.Name;
	}

	internal HierarchyRef(string tableName, string hierarchyName)
	{
		TableName = tableName;
		HierarchyName = hierarchyName;
	}

	public DataModelingHierarchy Resolve(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		return sandbox.Tables[TableName].Hierarchies[HierarchyName];
	}

	public bool TryResolve(DataModelingSandbox sandbox, out DataModelingHierarchy result)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		if (!sandbox.Tables.ContainsName(TableName))
		{
			result = null;
			return false;
		}
		DataModelingTable dataModelingTable = sandbox.Tables[TableName];
		if (!dataModelingTable.Hierarchies.ContainsName(HierarchyName))
		{
			result = null;
			return false;
		}
		result = dataModelingTable.Hierarchies[HierarchyName];
		return true;
	}

	public bool IsValid(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		if (sandbox.Tables.ContainsName(TableName))
		{
			return sandbox.Tables[TableName].Hierarchies.ContainsName(HierarchyName);
		}
		return false;
	}

	public bool Equals(HierarchyRef other)
	{
		if (other == null)
		{
			return false;
		}
		if (string.CompareOrdinal(HierarchyName, other.HierarchyName) == 0)
		{
			return string.CompareOrdinal(TableName, other.TableName) == 0;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		HierarchyRef hierarchyRef = obj as HierarchyRef;
		if (hierarchyRef == null)
		{
			return false;
		}
		return Equals(hierarchyRef);
	}

	public override int GetHashCode()
	{
		return HierarchyName.GetHashCode() / 2 + TableName.GetHashCode() / 2;
	}

	public override string ToString()
	{
		return TableName + "[" + HierarchyName + "]";
	}

	public static bool operator ==(HierarchyRef a, HierarchyRef b)
	{
		if (object.ReferenceEquals(a, b))
		{
			return true;
		}
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Equals(b);
	}

	public static bool operator !=(HierarchyRef a, HierarchyRef b)
	{
		return !(a == b);
	}
}
