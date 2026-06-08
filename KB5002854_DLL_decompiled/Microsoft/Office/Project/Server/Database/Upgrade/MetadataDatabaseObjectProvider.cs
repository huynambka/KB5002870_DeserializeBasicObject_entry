using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Database.Shared;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class MetadataDatabaseObjectProvider : IDatabaseObjectProvider
{
	private Dictionary<string, IDatabaseObject> _allObjectsFromMetadata = new Dictionary<string, IDatabaseObject>();

	private bool _initialized;

	private static readonly string CSharpToken = PSUtility.CSharpCallerMarker();

	private IDatabaseMetadata _databaseMetadata;

	public MetadataDatabaseObjectProvider()
	{
		_databaseMetadata = DatabaseMetadata.GetInstance();
	}

	public void Initialize()
	{
		if (!_initialized)
		{
			SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build stored procedure objects from metadata");
			try
			{
				BuildStoredProcedureObjectsFromMetadata();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			SPMonitoredScope val2 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build function objects from metadata");
			try
			{
				BuildFunctionObjectsFromMetadata();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			SPMonitoredScope val3 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build user type objects from metadata");
			try
			{
				BuildUserTypeObjectsFromMetadata();
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			SPMonitoredScope val4 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build user defined data type objects from metadata");
			try
			{
				BuildUserDefinedDataTypeObjectsFromMetadata();
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
			SPMonitoredScope val5 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build view objects from metadata");
			try
			{
				BuildViewObjectsFromMetadata();
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
			SPMonitoredScope val6 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build view index objects from metadata");
			try
			{
				BuildViewIndexObjectsFromMetadata();
			}
			finally
			{
				((IDisposable)val6)?.Dispose();
			}
			SPMonitoredScope val7 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build statistics objects from metadata");
			try
			{
				BuildStatisticsObjectsFromMetadata();
			}
			finally
			{
				((IDisposable)val7)?.Dispose();
			}
			SPMonitoredScope val8 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build stored procedure reference objects from metadata");
			try
			{
				BuildStoredProcedureReferenceObjectsFromMetadata();
			}
			finally
			{
				((IDisposable)val8)?.Dispose();
			}
			SPMonitoredScope val9 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build function reference objects from metadata");
			try
			{
				BuildFunctionReferenceObjectsFromMetadata();
			}
			finally
			{
				((IDisposable)val9)?.Dispose();
			}
			SPMonitoredScope val10 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build user type reference objects from metadata");
			try
			{
				BuildUserTypeReferenceObjectsFromMetadata();
			}
			finally
			{
				((IDisposable)val10)?.Dispose();
			}
			SPMonitoredScope val11 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build view reference objects from metadata");
			try
			{
				BuildViewReferenceObjectsFromMetadata();
			}
			finally
			{
				((IDisposable)val11)?.Dispose();
			}
			SPMonitoredScope val12 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("build view index reference objects from metadata");
			try
			{
				BuildViewIndexReferenceObjectsFromMetadata();
			}
			finally
			{
				((IDisposable)val12)?.Dispose();
			}
			_initialized = true;
		}
	}

	public IDictionary<string, IDatabaseObject> GetDatabaseObjects()
	{
		if (!_initialized)
		{
			throw new InvalidOperationException("provider not initialized");
		}
		return _allObjectsFromMetadata;
	}

	private void BuildUserTypeReferenceObjectsFromMetadata()
	{
		foreach (IUserDefinedDataTypeDefinition userDefinedDataTypesFromMetadatum in GetUserDefinedDataTypesFromMetadata())
		{
			UserDefinedDataType userDefinedDataType = _allObjectsFromMetadata[userDefinedDataTypesFromMetadatum.Name] as UserDefinedDataType;
			ULS.SendTraceTag(4261282u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "examining type {0} from metadata", userDefinedDataType.KeyName);
			foreach (string dependency in userDefinedDataTypesFromMetadatum.Dependencies)
			{
				IDatabaseObject databaseObject = _allObjectsFromMetadata[dependency];
				userDefinedDataType.AddReferencingEntity(databaseObject);
				ULS.SendTraceTag(4261283u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "> added referencing item {0} to {1}", databaseObject.KeyName, userDefinedDataType.KeyName);
			}
		}
	}

	private void BuildFunctionReferenceObjectsFromMetadata()
	{
		foreach (IFunctionDefinition functionsFromMetadatum in GetFunctionsFromMetadata())
		{
			StoredProcedure databaseObject = _allObjectsFromMetadata[functionsFromMetadatum.Name] as StoredProcedure;
			ULS.SendTraceTag(4261313u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "examining function {0} from metadata", functionsFromMetadatum.Name);
			UpdateReferenceObjectsMetadata(databaseObject, functionsFromMetadatum.Callers, functionsFromMetadatum.Parameters, functionsFromMetadatum.ReferencedTypes);
		}
	}

	private void BuildStoredProcedureReferenceObjectsFromMetadata()
	{
		foreach (IStoredProcedureDefinition storedProceduresFromMetadatum in GetStoredProceduresFromMetadata())
		{
			StoredProcedure databaseObject = _allObjectsFromMetadata[storedProceduresFromMetadatum.Name] as StoredProcedure;
			ULS.SendTraceTag(4261315u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "examining stored procedure {0} from metadata", storedProceduresFromMetadatum.Name);
			UpdateReferenceObjectsMetadata(databaseObject, storedProceduresFromMetadatum.Callers, storedProceduresFromMetadatum.Parameters, storedProceduresFromMetadatum.ReferencedTypes);
		}
	}

	private void BuildViewReferenceObjectsFromMetadata()
	{
		foreach (IViewDefinition viewsFromMetadatum in GetViewsFromMetadata())
		{
			View view = _allObjectsFromMetadata[viewsFromMetadatum.Name] as View;
			ULS.SendTraceTag(4261317u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "examining view {0} from metadata", view.Name);
			UpdateReferenceObjectsMetadata(view, viewsFromMetadatum.Callers, null, null);
		}
	}

	private void BuildViewIndexReferenceObjectsFromMetadata()
	{
		foreach (IViewIndexDefinition viewIndexesFromMetadatum in GetViewIndexesFromMetadata())
		{
			ViewIndex viewIndex = _allObjectsFromMetadata[viewIndexesFromMetadatum.Name] as ViewIndex;
			ULS.SendTraceTag(4261319u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "examining view index {0} from metadata", viewIndex.Name);
			UpdateReferenceObjectsMetadata(viewIndex, viewIndexesFromMetadatum.Callers, null, null);
		}
	}

	private void BuildUserTypeObjectsFromMetadata()
	{
		foreach (IUserDefinedTableTypeDefinition userTypesFromMetadatum in GetUserTypesFromMetadata())
		{
			UserType userType = UserType.CreateInstance(userTypesFromMetadatum);
			_allObjectsFromMetadata.Add(userType.KeyName, userType);
		}
	}

	private void BuildUserDefinedDataTypeObjectsFromMetadata()
	{
		foreach (IUserDefinedDataTypeDefinition userDefinedDataTypesFromMetadatum in GetUserDefinedDataTypesFromMetadata())
		{
			UserDefinedDataType userDefinedDataType = UserDefinedDataType.CreateInstance(userDefinedDataTypesFromMetadatum);
			_allObjectsFromMetadata.Add(userDefinedDataType.KeyName, userDefinedDataType);
		}
	}

	private void BuildFunctionObjectsFromMetadata()
	{
		foreach (IFunctionDefinition functionsFromMetadatum in GetFunctionsFromMetadata())
		{
			Utility.GetNameParts(functionsFromMetadatum.Name, out var schemaName, out var objectName);
			StoredProcedure storedProcedure = new StoredProcedure(schemaName, objectName, functionsFromMetadatum.FullText, ProgrammabilityObjectType.Function);
			_allObjectsFromMetadata.Add(storedProcedure.KeyName, storedProcedure);
		}
	}

	private void BuildStoredProcedureObjectsFromMetadata()
	{
		foreach (IStoredProcedureDefinition storedProceduresFromMetadatum in GetStoredProceduresFromMetadata())
		{
			Utility.GetNameParts(storedProceduresFromMetadatum.Name, out var schemaName, out var objectName);
			StoredProcedure storedProcedure = new StoredProcedure(schemaName, objectName, storedProceduresFromMetadatum.FullText, ProgrammabilityObjectType.StoredProcedure);
			storedProcedure.AddReferencingEntityNames(storedProceduresFromMetadatum.Callers);
			_allObjectsFromMetadata.Add(storedProcedure.KeyName, storedProcedure);
		}
	}

	private void BuildViewObjectsFromMetadata()
	{
		foreach (IViewDefinition viewsFromMetadatum in GetViewsFromMetadata())
		{
			Utility.GetNameParts(viewsFromMetadatum.Name, out var schemaName, out var objectName);
			View view = new View(schemaName, objectName, viewsFromMetadatum.FullText);
			view.AddReferencingEntityNames(viewsFromMetadatum.Callers);
			_allObjectsFromMetadata.Add(view.KeyName, view);
		}
	}

	private void BuildViewIndexObjectsFromMetadata()
	{
		foreach (IViewIndexDefinition viewIndexesFromMetadatum in GetViewIndexesFromMetadata())
		{
			Utility.GetNameParts(viewIndexesFromMetadatum.Name, out var schemaName, out var objectName);
			Utility.GetNameParts(viewIndexesFromMetadatum.ViewName, out schemaName, out var objectName2);
			ViewIndex viewIndex = new ViewIndex(schemaName, objectName, objectName2, viewIndexesFromMetadatum.IsClustered, viewIndexesFromMetadatum.IsPrimaryKey, viewIndexesFromMetadatum.IsUnique, viewIndexesFromMetadatum.FilterDefinition, viewIndexesFromMetadatum.IndexedColumns, viewIndexesFromMetadatum.IncludeColumns, viewIndexesFromMetadatum.CreateScript);
			viewIndex.AddReferencingEntityNames(viewIndexesFromMetadatum.Callers);
			_allObjectsFromMetadata.Add(viewIndex.KeyName, viewIndex);
		}
	}

	private void BuildStatisticsObjectsFromMetadata()
	{
		foreach (StatisticsDefinition statisticsFromMetadatum in GetStatisticsFromMetadata())
		{
			IDatabaseObject databaseObject = statisticsFromMetadatum;
			_allObjectsFromMetadata.Add(databaseObject.KeyName, databaseObject);
		}
	}

	private void UpdateReferenceObjectsMetadata(IDatabaseObject databaseObject, IEnumerable<string> callers, IEnumerable<ISqlParameter> parameters, IEnumerable<string> referencedTypes)
	{
		if (callers != null)
		{
			foreach (string caller in callers)
			{
				if (caller != CSharpToken)
				{
					IDatabaseObject databaseObject2 = _allObjectsFromMetadata[caller];
					databaseObject.AddReferencingEntity(databaseObject2);
					ULS.SendTraceTag(4261320u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "> database object {0}: added referencing entity {1}", databaseObject.KeyName, databaseObject2.KeyName);
				}
			}
		}
		if (parameters != null)
		{
			foreach (ISqlParameter parameter in parameters)
			{
				UpdateReferencingEntity(databaseObject, parameter.Type);
			}
		}
		if (referencedTypes == null)
		{
			return;
		}
		foreach (string referencedType in referencedTypes)
		{
			UpdateReferencingEntity(databaseObject, referencedType);
		}
	}

	private void UpdateReferencingEntity(IDatabaseObject databaseObject, string referencedType)
	{
		if (_allObjectsFromMetadata.TryGetValue(referencedType, out var value))
		{
			value.AddReferencingEntity(databaseObject);
			ULS.SendTraceTag(4261321u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "> referenced type {0}: found {1}, added referencing entity {2}", referencedType, value.KeyName, databaseObject.KeyName);
			return;
		}
		if (Utility.IsBuiltInSqlType(referencedType))
		{
			ULS.SendTraceTag(4261322u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.VerboseEx, "> referenced type {0}: found to be sql built in type, ignoring", referencedType);
			return;
		}
		ULS.SendTraceTag(4261323u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.High, "> referenced type {0}: not found", referencedType);
		throw new InvalidOperationException("referenced type not found: " + referencedType);
	}

	protected virtual IEnumerable<IStoredProcedureDefinition> GetStoredProceduresFromMetadata()
	{
		return _databaseMetadata.Procedures;
	}

	protected virtual IEnumerable<IFunctionDefinition> GetFunctionsFromMetadata()
	{
		return _databaseMetadata.Functions;
	}

	protected virtual IEnumerable<IUserDefinedTableTypeDefinition> GetUserTypesFromMetadata()
	{
		return _databaseMetadata.UserDefinedTableTypes;
	}

	protected virtual IEnumerable<IUserDefinedDataTypeDefinition> GetUserDefinedDataTypesFromMetadata()
	{
		return _databaseMetadata.UserDefinedDataTypes;
	}

	protected virtual IEnumerable<IViewDefinition> GetViewsFromMetadata()
	{
		return _databaseMetadata.Views;
	}

	protected virtual IEnumerable<IViewIndexDefinition> GetViewIndexesFromMetadata()
	{
		return _databaseMetadata.ViewIndexes;
	}

	protected virtual IEnumerable<StatisticsDefinition> GetStatisticsFromMetadata()
	{
		return _databaseMetadata.Statistics;
	}
}
