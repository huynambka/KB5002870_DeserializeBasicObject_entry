using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class SqlMetadataManager
{
	[Obsolete("this class is intended for unit testing purposes only")]
	protected class SqlMetadataManagerSensor
	{
		private SqlMetadataManager _sqlMetadataManager;

		public IDictionary<string, IDatabaseObject> AllObjectsFromMetadata => _sqlMetadataManager._allObjectsFromMetadata;

		public IDictionary<string, IDatabaseObject> AllObjectsFromDatabase => _sqlMetadataManager._allObjectsFromDatabase;

		public IEnumerable<IDatabaseObject> ObjectsToDrop { get; set; }

		public IEnumerable<IDatabaseObject> ObjectsToCreate { get; set; }

		public SqlMetadataManagerSensor(SqlMetadataManager sqlMetadataManager)
		{
			_sqlMetadataManager = sqlMetadataManager;
		}
	}

	private const string _batchSeparator = "GO";

	private IDictionary<string, IDatabaseObject> _allObjectsFromMetadata;

	private IDictionary<string, IDatabaseObject> _allObjectsFromDatabase;

	private PartiallyOrderedSet<IDatabaseObject> _databaseObjectOrderSet;

	private PartiallyOrderedSet<IDatabaseObject> _metadataObjectOrderSet;

	private IDatabaseObjectProvider _metadataDatabaseObjectProvider;

	private IDatabaseObjectProvider _targetDatabaseObjectProvider;

	protected SqlMetadataManagerSensor Sensor { get; private set; }

	internal static SqlMetadataManager CreateInstance(IProjectServerSqlSession sqlSession)
	{
		if (sqlSession is IProjectServerTransactionedSqlSession)
		{
			throw new ArgumentException("DO NOT use a transaction to read objects from sys schema.", "sqlSession");
		}
		MetadataDatabaseObjectProvider metadataDatabaseObjectProvider = new MetadataDatabaseObjectProvider();
		TargetDatabaseObjectProvider targetDatabaseObjectProvider = new TargetDatabaseObjectProvider(sqlSession);
		return new SqlMetadataManager(metadataDatabaseObjectProvider, targetDatabaseObjectProvider);
	}

	protected SqlMetadataManager(IDatabaseObjectProvider metadataDatabaseObjectProvider, IDatabaseObjectProvider targetDatabaseObjectProvider)
	{
		if (metadataDatabaseObjectProvider == null)
		{
			throw new ArgumentNullException("metadataDatabaseObjectProvider");
		}
		if (targetDatabaseObjectProvider == null)
		{
			throw new ArgumentNullException("targetDatabaseObjectProvider");
		}
		_metadataDatabaseObjectProvider = metadataDatabaseObjectProvider;
		_targetDatabaseObjectProvider = targetDatabaseObjectProvider;
		_databaseObjectOrderSet = new PartiallyOrderedSet<IDatabaseObject>(dependentsAreReferencedEntities: false, DatabaseObjectEqualityComparer.Instance);
		_metadataObjectOrderSet = new PartiallyOrderedSet<IDatabaseObject>(dependentsAreReferencedEntities: false, DatabaseObjectEqualityComparer.Instance);
		Sensor = new SqlMetadataManagerSensor(this);
	}

	public void Initialize()
	{
		SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("SqlMetadataManager.Initialize");
		try
		{
			Guid correlationId = ULS.CorrelationGetVisibleID();
			Parallel.Invoke(delegate
			{
				ULS.CorrelationStart(correlationId);
				InitializeObjectsFromMetadata();
				ULS.CorrelationEnd();
			}, delegate
			{
				ULS.CorrelationStart(correlationId);
				InitializeObjectsFromTargetDatabase();
				ULS.CorrelationEnd();
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void InitializeObjectsFromMetadata()
	{
		SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build objects from metadata");
		try
		{
			_metadataDatabaseObjectProvider.Initialize();
			_allObjectsFromMetadata = _metadataDatabaseObjectProvider.GetDatabaseObjects();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPMonitoredScope val2 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("building partially ordered set from metadata objects");
		try
		{
			foreach (IDatabaseObject value in _allObjectsFromMetadata.Values)
			{
				_metadataObjectOrderSet.Add(value, value.ReferencingEntities);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private void InitializeObjectsFromTargetDatabase()
	{
		SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build objects from target database");
		try
		{
			_targetDatabaseObjectProvider.Initialize();
			_allObjectsFromDatabase = _targetDatabaseObjectProvider.GetDatabaseObjects();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPMonitoredScope val2 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("building partially ordered set for all objects from database");
		try
		{
			foreach (IDatabaseObject value in _allObjectsFromDatabase.Values)
			{
				_databaseObjectOrderSet.Add(value, value.ReferencingEntities);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public IEnumerable<string> GetRefreshScriptLines()
	{
		SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("SqlMetadataManager.GetRefreshScript");
		try
		{
			PSUtility.GetChangedItems(_allObjectsFromDatabase.Values, _allObjectsFromMetadata.Values, out var newItems, out var oldItems, DatabaseObjectEqualityComparer.Instance);
			IEnumerable<IDatabaseObject> minObjectsToDrop;
			IEnumerable<IDatabaseObject> typeDependentObjectsToDrop;
			IEnumerable<IDatabaseObject> objectsToDrop = GetObjectsToDrop(oldItems, out minObjectsToDrop, out typeDependentObjectsToDrop);
			Sensor.ObjectsToDrop = objectsToDrop;
			IEnumerable<IDatabaseObject> objectsToCreate = GetObjectsToCreate(newItems, minObjectsToDrop, typeDependentObjectsToDrop);
			Sensor.ObjectsToCreate = objectsToCreate;
			return GenerateRefreshScript(objectsToDrop, objectsToCreate);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private IEnumerable<IDatabaseObject> GetObjectsToDrop(IEnumerable<IDatabaseObject> oldDatabaseObjects, out IEnumerable<IDatabaseObject> minObjectsToDrop, out IEnumerable<IDatabaseObject> typeDependentObjectsToDrop)
	{
		HashSet<IDatabaseObject> hashSet = new HashSet<IDatabaseObject>(DatabaseObjectEqualityComparer.Instance);
		HashSet<IDatabaseObject> hashSet2 = new HashSet<IDatabaseObject>(DatabaseObjectEqualityComparer.Instance);
		foreach (IDatabaseObject oldDatabaseObject in oldDatabaseObjects)
		{
			hashSet.Add(oldDatabaseObject);
			if (oldDatabaseObject is UserType || oldDatabaseObject is UserDefinedDataType)
			{
				foreach (IDatabaseObject referencingEntity in oldDatabaseObject.ReferencingEntities)
				{
					hashSet2.Add(referencingEntity);
				}
			}
			ULS.SendTraceTag(4261383u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "B2B upgrade: database object {0} will be dropped.{1}", oldDatabaseObject.KeyName, oldDatabaseObject.ReferencingEntities.Any() ? (" referencing entities: " + string.Join(", ", oldDatabaseObject.ReferencingEntities.Select((IDatabaseObject referencingEntity) => referencingEntity.KeyName))) : null);
		}
		List<IDatabaseObject> list = new List<IDatabaseObject>();
		HashSet<IDatabaseObject> source = new HashSet<IDatabaseObject>(hashSet.Union(hashSet2));
		foreach (IDatabaseObject item in _databaseObjectOrderSet)
		{
			if (source.Contains(item, DatabaseObjectEqualityComparer.Instance))
			{
				list.Add(item);
			}
		}
		typeDependentObjectsToDrop = hashSet2;
		minObjectsToDrop = hashSet;
		return list;
	}

	private IEnumerable<IDatabaseObject> GetObjectsToCreate(IEnumerable<IDatabaseObject> newDatabaseObjects, IEnumerable<IDatabaseObject> minimalObjectsToDrop, IEnumerable<IDatabaseObject> typeDependentObjectsToDrop)
	{
		HashSet<IDatabaseObject> hashSet = new HashSet<IDatabaseObject>(DatabaseObjectEqualityComparer.Instance);
		foreach (IDatabaseObject item in typeDependentObjectsToDrop.Except(minimalObjectsToDrop, DatabaseObjectEqualityComparer.Instance))
		{
			hashSet.Add(item);
		}
		foreach (IDatabaseObject newDatabaseObject in newDatabaseObjects)
		{
			hashSet.Add(newDatabaseObject);
		}
		List<IDatabaseObject> list = new List<IDatabaseObject>();
		foreach (IDatabaseObject item2 in _metadataObjectOrderSet.Reverse())
		{
			if (hashSet.Contains(item2, DatabaseObjectEqualityComparer.Instance))
			{
				list.Add(item2);
			}
		}
		return list;
	}

	private IEnumerable<string> GenerateRefreshScript(IEnumerable<IDatabaseObject> objectsToDrop, IEnumerable<IDatabaseObject> objectsToCreate)
	{
		List<string> list = new List<string>();
		int num = 0;
		foreach (IDatabaseObject item in objectsToDrop)
		{
			list.Add(item.DropScript);
			list.Add("GO");
			ULS.SendTraceTag(4261384u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "B2B upgrade: database object {0} will be dropped. index: {1}", item.KeyName, num++);
		}
		foreach (IDatabaseObject item2 in objectsToCreate)
		{
			if (!(item2 is StatisticsDefinition))
			{
				list.Add(item2.CreateScript);
				list.Add("GO");
				ULS.SendTraceTag(4261385u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "B2B upgrade: database object {0} will be created. index: {1}", item2.KeyName, num++);
			}
		}
		foreach (StatisticsDefinition item3 in objectsToCreate.OfType<StatisticsDefinition>())
		{
			list.Add(((IDatabaseObject)item3).CreateScript);
			list.Add("GO");
			ULS.SendTraceTag(23873417u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "B2B upgrade: database statistics {0} will be created. index: {1}", ((IDatabaseObject)item3).KeyName, num++);
		}
		return list;
	}
}
