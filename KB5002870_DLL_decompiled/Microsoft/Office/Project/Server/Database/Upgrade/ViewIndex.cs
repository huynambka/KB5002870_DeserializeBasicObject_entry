using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class ViewIndex : IDatabaseObject, IEquatable<IDatabaseObject>
{
	private class ColumnWithSortOrderEqualityComparer : IEqualityComparer<IColumnWithSortOrder>
	{
		private static ColumnWithSortOrderEqualityComparer s_instance = new ColumnWithSortOrderEqualityComparer();

		public static ColumnWithSortOrderEqualityComparer Instance => s_instance;

		public bool Equals(IColumnWithSortOrder x, IColumnWithSortOrder y)
		{
			if (x.ColumnIdentifier == y.ColumnIdentifier)
			{
				return x.IsAscending == y.IsAscending;
			}
			return false;
		}

		public int GetHashCode(IColumnWithSortOrder obj)
		{
			return obj.ColumnIdentifier.GetHashCode() ^ obj.IsAscending.GetHashCode();
		}
	}

	private HashSet<IDatabaseObject> _referencingEntitySet = new HashSet<IDatabaseObject>();

	private HashSet<string> _referencingEntityNameSet = new HashSet<string>();

	private string _schemaName;

	private string _viewName;

	private string _indexName;

	public IEnumerable<IDatabaseObject> ReferencingEntities => _referencingEntitySet;

	public string Name => _schemaName + "." + _indexName;

	public string KeyName => Name;

	public IEnumerable<IColumnWithSortOrder> IndexedColumns { get; private set; }

	public IEnumerable<string> IncludeColumns { get; private set; }

	public bool IsClustered { get; private set; }

	public bool IsPrimaryKey { get; private set; }

	public bool IsUnique { get; private set; }

	public string FilterDefinition { get; private set; }

	public string CreateScript { get; private set; }

	public string DropScript => string.Format(CultureInfo.InvariantCulture, "DROP INDEX [{0}] ON [{1}].[{2}];", new object[3] { _indexName, _schemaName, _viewName });

	public ViewIndex(string schemaName, string indexName, string viewName, bool isClustered, bool isPrimaryKey, bool isUnique, string filterDefinition, IEnumerable<IColumnWithSortOrder> indexedColumns, IEnumerable<string> includeColumns, string createScript)
	{
		_schemaName = schemaName;
		_viewName = viewName;
		_indexName = indexName;
		IndexedColumns = indexedColumns;
		IncludeColumns = includeColumns ?? ((IEnumerable<string>)new string[0]);
		IsClustered = isClustered;
		IsPrimaryKey = isPrimaryKey;
		IsUnique = isUnique;
		FilterDefinition = filterDefinition;
		CreateScript = createScript;
	}

	public bool Equals(ViewIndex other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (!IndexedColumns.SequenceEqual(other.IndexedColumns, ColumnWithSortOrderEqualityComparer.Instance))
		{
			return false;
		}
		if (!IncludeColumns.SequenceEqual(other.IncludeColumns))
		{
			return false;
		}
		if (IsClustered != other.IsClustered)
		{
			return false;
		}
		if (IsPrimaryKey != other.IsPrimaryKey)
		{
			return false;
		}
		if (IsUnique != other.IsUnique)
		{
			return false;
		}
		if ((FilterDefinition ?? string.Empty) != (other.FilterDefinition ?? string.Empty))
		{
			return false;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		ViewIndex other = obj as ViewIndex;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		return Name.GetHashCode();
	}

	public void AddReferencingEntityNames(IEnumerable<string> referencingEntityNames)
	{
		if (referencingEntityNames == null)
		{
			return;
		}
		foreach (string referencingEntityName in referencingEntityNames)
		{
			_referencingEntityNameSet.Add(referencingEntityName);
		}
	}

	public void AddReferencingEntity(IDatabaseObject databaseObject)
	{
		if (databaseObject == null)
		{
			throw new ArgumentNullException("databaseObject");
		}
		_referencingEntitySet.Add(databaseObject);
	}

	public bool Equals(IDatabaseObject other)
	{
		ViewIndex other2 = other as ViewIndex;
		return Equals(other2);
	}
}
