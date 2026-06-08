using System;
using System.Globalization;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.BackEnd.Helpers;
using Microsoft.AnalysisServices.Tabular;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingDataSourceTabular : DataModelingDataSource
{
	private DataSource _tomDataSource;

	public override string ID => ((NamedMetadataObject)_tomDataSource).Name;

	public override string ConnectionString
	{
		get
		{
			DataSource tomDataSource = _tomDataSource;
			ProviderDataSource val = (ProviderDataSource)(object)((tomDataSource is ProviderDataSource) ? tomDataSource : null);
			if (val != null)
			{
				return val.ConnectionString;
			}
			throw new InvalidOperationException("The data source is of an unsupported type for determining connection string.");
		}
		set
		{
			DataSource tomDataSource = _tomDataSource;
			ProviderDataSource val = (ProviderDataSource)(object)((tomDataSource is ProviderDataSource) ? tomDataSource : null);
			if (val != null)
			{
				val.ConnectionString = value;
				return;
			}
			throw new InvalidOperationException("The data source is of an unsupported type for determining connection string.");
		}
	}

	internal override string Account
	{
		get
		{
			DataSource tomDataSource = _tomDataSource;
			ProviderDataSource val = (ProviderDataSource)(object)((tomDataSource is ProviderDataSource) ? tomDataSource : null);
			if (val != null)
			{
				return val.Account;
			}
			throw new InvalidOperationException("The data source is of an unsupported type for determining account.");
		}
	}

	public override bool ImpersonateCurrentUser
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			DataSource tomDataSource = _tomDataSource;
			ProviderDataSource val = (ProviderDataSource)(object)((tomDataSource is ProviderDataSource) ? tomDataSource : null);
			if (val != null)
			{
				return (int)val.ImpersonationMode == 4;
			}
			throw new InvalidOperationException("The data source is of an unsupported type for Impersonation Mode.");
		}
	}

	internal override bool QueryImpersonateCurrentUser
	{
		get
		{
			throw new TabularNotImplementedException();
		}
		set
		{
			throw new TabularNotImplementedException();
		}
	}

	public override bool IsPasswordRemoved
	{
		get
		{
			ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(ConnectionString);
			return string.IsNullOrEmpty(connectionStringBuilder["Password"]);
		}
		set
		{
		}
	}

	public override string ManagedProvider
	{
		get
		{
			DataSource tomDataSource = _tomDataSource;
			ProviderDataSource val = (ProviderDataSource)(object)((tomDataSource is ProviderDataSource) ? tomDataSource : null);
			if (val != null)
			{
				return val.Provider;
			}
			throw new InvalidOperationException("The data source is of an unsupported type for Provider.");
		}
		set
		{
			DataSource tomDataSource = _tomDataSource;
			ProviderDataSource val = (ProviderDataSource)(object)((tomDataSource is ProviderDataSource) ? tomDataSource : null);
			if (val != null)
			{
				val.Provider = value;
				return;
			}
			throw new InvalidOperationException("The data source is of an unsupported type for Provider.");
		}
	}

	internal override bool IsDataSourceAuthNPromptRequire
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			DataSource tomDataSource = _tomDataSource;
			ProviderDataSource val = (ProviderDataSource)(object)((tomDataSource is ProviderDataSource) ? tomDataSource : null);
			if (val != null)
			{
				if ((int)val.ImpersonationMode != 2 || (!string.IsNullOrEmpty(val.Account) && !string.IsNullOrEmpty(val.Password)))
				{
					return false;
				}
				return true;
			}
			throw new InvalidOperationException("The data source is of an unsupported type for IsDataSourceAuthNPromptRequire.");
		}
	}

	internal DataSource TabularDataSource => _tomDataSource;

	internal override ImpersonationInfo ImpersonationInfo
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected O, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			DataSource tomDataSource = _tomDataSource;
			ProviderDataSource val = (ProviderDataSource)(object)((tomDataSource is ProviderDataSource) ? tomDataSource : null);
			if (val != null)
			{
				ImpersonationInfo val2 = new ImpersonationInfo();
				val2.Account = val.Account;
				val2.ImpersonationMode = DatabaseModelUtil.ConvertImpersonationMode(val.ImpersonationMode);
				val2.Password = val.Password;
				val2.ImpersonationInfoSecurity = (ImpersonationInfoSecurity)(!string.IsNullOrEmpty(val.Password));
				return val2;
			}
			throw new InvalidOperationException("The data source is of an unsupported type for retrieving ImpersonationInfo.");
		}
	}

	internal DataModelingDataSourceTabular(DataModelingSandboxTabular impl, DataSource tomDataSource)
		: base(impl.Sandbox)
	{
		_tomDataSource = tomDataSource;
	}

	protected override string GetName()
	{
		return ((NamedMetadataObject)_tomDataSource).Name;
	}

	protected override void SetNameInMetadata(string name)
	{
		((NamedMetadataObject)_tomDataSource).Name = name;
	}

	internal override void SetConnectionString(SqlSecureString connectionString, bool passwordRemoved)
	{
		ConnectionString = Convert.ToString(connectionString, CultureInfo.InvariantCulture);
	}

	internal override string GetAnnotation(string name)
	{
		return ((NamedMetadataObjectCollection<Annotation, DataSource>)(object)_tomDataSource.Annotations).GetAnnotationValue<DataSource>(name);
	}

	internal override void SetAnnotation(string name, string value, bool update)
	{
		((NamedMetadataObjectCollection<Annotation, DataSource>)(object)_tomDataSource.Annotations).SetAnnotationValue<DataSource>(name, value);
		if (update)
		{
			Update();
		}
	}

	internal override void Update()
	{
		((MetadataObject)_tomDataSource).Model.SaveChanges();
	}

	internal void Refresh(DataSource dataSource)
	{
		_tomDataSource = dataSource;
	}

	internal override void ScheduleUpdate()
	{
	}

	internal override void UpdateDataSourceInformation(IDataSourceConnection dataSourceConnection)
	{
		SetImpersonationInfo(dataSourceConnection.ImpersonationInfo);
		DataSource tomDataSource = _tomDataSource;
		ProviderDataSource val = (ProviderDataSource)(object)((tomDataSource is ProviderDataSource) ? tomDataSource : null);
		if (val != null)
		{
			val.ConnectionString = Convert.ToString(dataSourceConnection.ConnectionString, CultureInfo.InvariantCulture);
			val.Provider = (dataSourceConnection.IsProviderManaged ? dataSourceConnection.DataProvider : null);
			return;
		}
		throw new InvalidOperationException("The data source is of an unsupported type for updating Data Source Information.");
	}

	internal override void SetImpersonationInfo(ImpersonationInfo impersonationInfo)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		DataSource tomDataSource = _tomDataSource;
		ProviderDataSource val = (ProviderDataSource)(object)((tomDataSource is ProviderDataSource) ? tomDataSource : null);
		if (val != null)
		{
			val.Account = impersonationInfo.Account;
			val.Password = impersonationInfo.Password;
			val.ImpersonationMode = DatabaseModelUtil.ConvertImpersonationMode(impersonationInfo.ImpersonationMode);
			IsPasswordRemoved = (int)impersonationInfo.ImpersonationInfoSecurity == 0;
			return;
		}
		throw new InvalidOperationException("The data source is of an unsupported type for setting ImpersonationInfo.");
	}
}
