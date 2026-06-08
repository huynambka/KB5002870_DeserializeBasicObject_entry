using System;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingDataSource
{
	protected readonly DataModelingSandbox sandbox;

	public abstract string ID { get; }

	public string Name
	{
		get
		{
			return GetName();
		}
		set
		{
			if (!string.Equals(GetName(), value, StringComparison.Ordinal))
			{
				sandbox.DataSources.OnRename(this, value);
				SetNameInMetadata(value);
			}
		}
	}

	public DataSourceType DataSourceType
	{
		get
		{
			string annotation = GetAnnotation("ConnectionEditUISource");
			return StorageUtility.GetDataSourceType(annotation);
		}
	}

	public abstract string ConnectionString { get; set; }

	internal abstract string Account { get; }

	public abstract bool ImpersonateCurrentUser { get; }

	internal abstract bool QueryImpersonateCurrentUser { get; set; }

	public abstract bool IsPasswordRemoved { get; set; }

	public abstract string ManagedProvider { get; set; }

	internal abstract bool IsDataSourceAuthNPromptRequire { get; }

	public bool IsOData => StorageUtility.IsODataDataSourceType(DataSourceType);

	public bool IsModifiedInPP
	{
		get
		{
			string annotation = GetAnnotation("MODIFIED_IN_PP");
			return !string.IsNullOrEmpty(annotation);
		}
	}

	public static int MaxNameLength => 100;

	internal DataModelingSandbox Sandbox => sandbox;

	internal abstract ImpersonationInfo ImpersonationInfo { get; }

	protected DataModelingDataSource(DataModelingSandbox sandbox)
	{
		this.sandbox = sandbox;
	}

	protected abstract string GetName();

	protected abstract void SetNameInMetadata(string name);

	internal abstract void SetConnectionString(SqlSecureString connectionString, bool passwordRemoved);

	internal void SetIsModifiedInPP()
	{
		if (!DataModelingSandbox.IsCalledFromExcel)
		{
			if (StorageUtility.IsPowerQueryConnection(ConnectionString))
			{
				throw new PQDataSourceAnnotationByPPException();
			}
			SetAnnotation("MODIFIED_IN_PP", "MODIFIED_IN_PP", update: true);
		}
	}

	internal abstract string GetAnnotation(string name);

	internal abstract void SetAnnotation(string name, string value, bool update = false);

	internal abstract void Update();

	internal abstract void ScheduleUpdate();

	internal abstract void UpdateDataSourceInformation(IDataSourceConnection dataSourceConnection);

	internal abstract void SetImpersonationInfo(ImpersonationInfo impersonationInfo);
}
