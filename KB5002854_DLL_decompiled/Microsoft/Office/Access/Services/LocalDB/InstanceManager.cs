using System;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.Office.Access.Services.Native;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Access.Services.LocalDB;

internal class InstanceManager : IDisposable
{
	private delegate void LocalDbShutdown();

	private string m_instanceName;

	public string InstanceName => m_instanceName;

	public string ConnectionString => LocalDbApiRetCallWrapper(delegate
	{
		StartInstance(out var connectionString);
		ULS.SendTraceTag(825045u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Verbose, "Retrieved connection string for LocalDB instance '{0}': {1}", m_instanceName, connectionString);
		return connectionString;
	});

	public InstanceManager(string instanceName)
	{
		InstanceManager instanceManager = this;
		Action action = delegate
		{
			ULS.SendTraceTag(825042u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Creating LocalDB instance '{0}'.", instanceName);
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					instanceManager.CreateInstance(instanceName);
					instanceManager.ValidateLocalDBStart();
					instanceManager.DoGrantLocalAdminAccess();
				}
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode == -1983577834)
				{
					ULS.SendTraceTag(1651166u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Monitorable, "Local DB not installed '{0}'", instanceName);
					throw new AccessWebServiceException(AccessServerMessageId.ExternalData_ComponentMissing, ex);
				}
				if (ex.ErrorCode == -1983577824 || ex.ErrorCode == -1983577856)
				{
					ULS.SendTraceTag(2450645u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Monitorable, "LocalDB could not find app data path or could not access instance folder. LoadUserProfile may not be enabled on app pool.");
					throw new AccessWebServiceException(AccessServerMessageId.ExternalData_LoadUserProfileDisabled, ex);
				}
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(825043u, ULSCat.msoulscat_ACCSRV_ExternalData, ex2, "Exception while creating LocalDB instance '{0}'.", instanceName);
				throw;
			}
			ULS.SendTraceTag(825044u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Verbose, "Created LocalDB instance '{0}'.", instanceName);
		};
		LocalDbApiCallWrapper(action);
	}

	~InstanceManager()
	{
		try
		{
			Dispose(disposing: false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1340257u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "Exception thrown while tearing down LocalDB instance: {{{0}}}.", ex);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		LocalDbApiCallWrapper(delegate
		{
			LocalDbShutdown localDbShutdown = delegate
			{
				StopInstanceNoWait();
			};
			try
			{
				if (disposing)
				{
					using (SecurityContext.RevertToSelf())
					{
						localDbShutdown();
						return;
					}
				}
				localDbShutdown();
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode == -1983577835)
				{
					ULS.SendTraceTag(825047u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "LocalDB instance was not deleted on shutdown.");
					return;
				}
				throw;
			}
		});
	}

	private void DoGrantLocalAdminAccess()
	{
		if (!RegUtil.GetProductRegKeyFlag(RegUtil.KeyName.GrantAdministrativeLocalDBAccess))
		{
			return;
		}
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
				sqlConnectionStringBuilder.IntegratedSecurity = true;
				sqlConnectionStringBuilder.DataSource = ConnectionString;
				using SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ToString());
				using SqlCommand sqlCommand = sqlConnection.CreateCommand();
				sqlCommand.CommandText = "CREATE LOGIN [BUILTIN\\Administrators] FROM WINDOWS;exec sp_addsrvrolemember 'BUILTIN\\Administrators', 'sysadmin'";
				sqlConnection.Open();
				sqlCommand.ExecuteNonQuery();
			}
			ULS.SendTraceTag(825046u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Verbose, "Granted local administrator group access to LocaLDB instance '{0}'.", m_instanceName);
		}
		catch (SqlException)
		{
		}
	}

	private static void LocalDbApiCallWrapper(Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			TraceLocalDBErrorInException(ex);
			throw;
		}
	}

	private static T LocalDbApiRetCallWrapper<T>(Func<T> func)
	{
		T result = default(T);
		LocalDbApiCallWrapper(delegate
		{
			result = func();
		});
		return result;
	}

	private static void TraceLocalDBErrorInException(Exception ex)
	{
		if (ex is COMException ex2 && Enum.IsDefined(typeof(ErrorCodes), ex2.ErrorCode))
		{
			string name = Enum.GetName(typeof(ErrorCodes), ex2.ErrorCode);
			ULS.SendTraceTag(853131u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "LocalDB error detected in COM exception: LOCALDB_{0} (0x{1:X8})", name, ex2.ErrorCode);
		}
	}

	private void ValidateLocalDBStart()
	{
		try
		{
			StartInstance();
		}
		catch (COMException ex)
		{
			if (ex.ErrorCode == -1983577846)
			{
				string instanceName = m_instanceName;
				ULS.SendTraceTag(2111625u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Monitorable, "Failed to start LocalDB instance '{0}'. Attempting to recreate instance.", instanceName);
				DeleteInstance();
				CreateInstance(instanceName);
				StartInstance();
				return;
			}
			throw;
		}
	}

	private void CreateInstance(string instanceName)
	{
		int num = 0;
		bool flag = false;
		string empty = string.Empty;
		LocalDB.GetLatestInstalledVersion(ref empty);
		while (!flag && num <= 1)
		{
			try
			{
				LocalDB.CreateInstance(empty, instanceName, (CreateInstanceFlags)0);
				m_instanceName = instanceName;
				flag = true;
			}
			catch (COMException ex)
			{
				bool flag2 = false;
				string output = string.Empty;
				if (ex.ErrorCode == -1983577854)
				{
					output = "Failed to create LocalDB instance '{0}' because the instance already exists with a lower version. Attempting to delete and recreate instance.";
					flag2 = true;
				}
				else if (ex.ErrorCode == -1983577848)
				{
					output = "Failed to create LocalDB instance '{0}' potentially because the instance already exists with a higher version. Attempting to delete and recreate instance.";
					flag2 = true;
				}
				if (flag2)
				{
					m_instanceName = instanceName;
					ULS.SendTraceTag(4825118u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Monitorable, output, instanceName);
					DeleteInstance();
					num++;
					continue;
				}
				throw;
			}
		}
	}

	private void StartInstance()
	{
		StartInstance(out var _);
	}

	private void StartInstance(out string connectionString)
	{
		if (m_instanceName == null)
		{
			ULS.ShipAssertTag(2111626u, ULSCat.msoulscat_ACCSRV_ExternalData, m_instanceName != null, "InstanceManager.StartInstance: instance name is null.");
			throw new InvalidOperationException("LocalDB instance name is null.");
		}
		LocalDB.StartInstance(m_instanceName, (StartInstanceFlags)0, ref connectionString);
	}

	private void DeleteInstance()
	{
		if (m_instanceName != null)
		{
			LocalDB.DeleteInstance(m_instanceName, (DeleteInstanceFlags)0);
			m_instanceName = null;
		}
	}

	private void StopInstanceNoWait()
	{
		if (m_instanceName != null)
		{
			uint num = 1u;
			LocalDB.StopInstance(m_instanceName, (StopInstanceFlags)2, num);
		}
	}
}
