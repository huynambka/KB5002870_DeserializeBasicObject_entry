using System;
using System.Globalization;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingDataSourceAmo : DataModelingDataSource
{
	private DataSource amoDataSource;

	internal DataModelingSandboxAmo SandboxImpl => (DataModelingSandboxAmo)base.Sandbox.Impl;

	public override string ID => ((NamedComponent)amoDataSource).ID;

	public override string ConnectionString
	{
		get
		{
			return amoDataSource.ConnectionString;
		}
		set
		{
			amoDataSource.ConnectionString = value;
		}
	}

	internal override string Account => amoDataSource.ImpersonationInfo.Account;

	public override bool ImpersonateCurrentUser => (int)amoDataSource.ImpersonationInfo.ImpersonationMode == 3;

	internal override bool QueryImpersonateCurrentUser
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and I4
			return (int)amoDataSource.QueryImpersonationInfo.ImpersonationMode == 3;
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			amoDataSource.QueryImpersonationInfo = new ImpersonationInfo((ImpersonationMode)3);
		}
	}

	public override bool IsPasswordRemoved
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)amoDataSource.ConnectionStringSecurity == 1;
		}
		set
		{
			amoDataSource.ConnectionStringSecurity = (ConnectionStringSecurity)(value ? 1 : 0);
		}
	}

	public override string ManagedProvider
	{
		get
		{
			return amoDataSource.ManagedProvider;
		}
		set
		{
			amoDataSource.ManagedProvider = value;
		}
	}

	internal override bool IsDataSourceAuthNPromptRequire
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and I4
			if ((int)amoDataSource.ImpersonationInfo.ImpersonationMode != 4 || (!string.IsNullOrEmpty(amoDataSource.ImpersonationInfo.Account) && !string.IsNullOrEmpty(amoDataSource.ImpersonationInfo.Password)))
			{
				return false;
			}
			return true;
		}
	}

	internal DataSource AMODataSource => amoDataSource;

	internal override ImpersonationInfo ImpersonationInfo => amoDataSource.ImpersonationInfo;

	internal DataModelingDataSourceAmo(DataModelingSandboxAmo sandbox, DataSource amoDataSource)
		: base(sandbox.Sandbox)
	{
		this.amoDataSource = amoDataSource;
	}

	protected override string GetName()
	{
		return ((NamedComponent)amoDataSource).Name;
	}

	protected override void SetNameInMetadata(string name)
	{
		((NamedComponent)amoDataSource).Name = name;
	}

	internal override void SetConnectionString(SqlSecureString connectionString, bool passwordRemoved)
	{
		amoDataSource.ConnectionString = Convert.ToString(connectionString, CultureInfo.InvariantCulture);
		amoDataSource.ConnectionStringSecurity = (ConnectionStringSecurity)(passwordRemoved ? 1 : 0);
	}

	internal override string GetAnnotation(string name)
	{
		if (((ModelComponent)amoDataSource).Annotations != null)
		{
			return ((ModelComponent)amoDataSource).Annotations.GetText(name);
		}
		return null;
	}

	internal override void SetAnnotation(string name, string value, bool update)
	{
		((ModelComponent)amoDataSource).Annotations.SetText(name, value, true);
		if (update)
		{
			((MajorObject)amoDataSource).Update((UpdateOptions)1);
		}
	}

	internal void Refresh()
	{
		((MajorObject)amoDataSource).Refresh();
	}

	internal void Refresh(DataSource amoDataSource)
	{
		this.amoDataSource = amoDataSource;
	}

	internal override void Update()
	{
		((MajorObject)amoDataSource).Update((UpdateOptions)1);
	}

	internal override void ScheduleUpdate()
	{
		SandboxImpl.UpdateServerObject((MajorObject)(object)amoDataSource, (UpdateOptions)0);
	}

	internal override void UpdateDataSourceInformation(IDataSourceConnection dataSourceConnection)
	{
		amoDataSource.ImpersonationInfo = dataSourceConnection.ImpersonationInfo;
		amoDataSource.ConnectionString = Convert.ToString(dataSourceConnection.ConnectionString, CultureInfo.InvariantCulture);
		amoDataSource.ManagedProvider = (dataSourceConnection.IsProviderManaged ? dataSourceConnection.DataProvider : null);
	}

	internal override void SetImpersonationInfo(ImpersonationInfo impersonationInfo)
	{
		amoDataSource.ImpersonationInfo = impersonationInfo;
	}
}
