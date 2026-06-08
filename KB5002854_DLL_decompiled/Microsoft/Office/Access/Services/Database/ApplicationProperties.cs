using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class ApplicationProperties : IApplicationProperties
{
	private Dictionary<string, string> m_cachedPropertyValues = new Dictionary<string, string>();

	public bool UserConnectionAllowed
	{
		get
		{
			string text = Select(ApplicationProperty.UserConnectionAllowed);
			return text != null;
		}
		set
		{
			Application application = ContextScope.Current.Application;
			ApplicationCommandScope commandScope = application.GetCommandScope(UserPrivileges.Author);
			if (value)
			{
				application.Properties.Update(ApplicationProperty.UserConnectionAllowed, true, commandScope.Connection);
			}
			else
			{
				application.Properties.Delete(ApplicationProperty.UserConnectionAllowed, null, commandScope.Connection);
			}
		}
	}

	public bool DataMacroTracingOn
	{
		get
		{
			string text = Select(ApplicationProperty.DataMacroTracing);
			return text != null;
		}
		set
		{
			Application application = ContextScope.Current.Application;
			if (value)
			{
				try
				{
					application.Properties.Insert(ApplicationProperty.DataMacroTracing, DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture), application.GetCommandScope(UserPrivileges.Author).Connection);
					return;
				}
				catch (SqlException ex)
				{
					if (ex.Number != 2627)
					{
						throw;
					}
					return;
				}
			}
			application.Properties.Delete(ApplicationProperty.DataMacroTracing, null, application.GetCommandScope(UserPrivileges.Author).Connection);
		}
	}

	public bool IsReadOnlyColumnPresent
	{
		get
		{
			if (Version.TryParse(Select(ApplicationProperty.SystemSchemaVersion), out var result))
			{
				return result >= new Version("16.0.4.0");
			}
			return false;
		}
	}

	public bool NewImageStorage
	{
		get
		{
			string text = Select(ApplicationProperty.NewImageStorage);
			bool flag = text != null;
			ULS.SendTraceTag(4580568u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "NewImageStorage property returned '{0}'.", flag);
			return flag;
		}
	}

	public string Select(ApplicationProperty property)
	{
		return Select(property, ContextScope.Current.Application.GetCommandScope(UserPrivileges.ReadMetadata).Connection);
	}

	public string Select(ApplicationProperty property, SecureSqlConnection connection)
	{
		if (m_cachedPropertyValues.Count == 0)
		{
			using SecureSqlCommand secureSqlCommand = connection.CreateCommand();
			secureSqlCommand.CommandText = SqlString.Constant("SELECT [PropertyName], [PropertyValue] FROM [AccessSystem].[ApplicationProperties]");
			using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged();
			while (sqlDataReader.Read())
			{
				m_cachedPropertyValues[sqlDataReader["PropertyName"].ToString()] = sqlDataReader["PropertyValue"].ToString();
			}
		}
		if (!m_cachedPropertyValues.TryGetValue(property.ToString(), out var value))
		{
			return null;
		}
		return value;
	}

	public void Insert(ApplicationProperty property, object value, SecureSqlConnection connection)
	{
		ExecuteModifyingStoredProc("ApplicationPropertiesInsert", property, value, connection);
	}

	public void Update(ApplicationProperty property, object value, SecureSqlConnection connection, SqlTransaction transaction = null)
	{
		ExecuteModifyingStoredProc("ApplicationPropertiesUpdate", property, value, connection, transaction);
	}

	public void UpdateIf(ApplicationProperty property, object originalValue, object newValue, SecureSqlConnection connection, SqlTransaction transaction)
	{
		if (originalValue == null)
		{
			throw new ArgumentNullException("originalValue", "Please use ApplicationProperties.Insert instead.");
		}
		if (newValue == null)
		{
			throw new ArgumentNullException("newValue", "Please use ApplicationProperties.Delete instead.");
		}
		using (SecureSqlCommand secureSqlCommand = connection.CreateCommand())
		{
			secureSqlCommand.Transaction = transaction;
			secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ApplicationPropertiesUpdateIf");
			secureSqlCommand.CommandType = CommandType.StoredProcedure;
			secureSqlCommand.Parameters.Add("@name", SqlDbType.NVarChar, 128).Value = property.ToString();
			secureSqlCommand.Parameters.Add("@originalValue", SqlDbType.NVarChar, -1).Value = originalValue ?? DBNull.Value;
			secureSqlCommand.Parameters.Add("@newValue", SqlDbType.NVarChar, -1).Value = newValue ?? DBNull.Value;
			SqlParameter sqlParameter = secureSqlCommand.Parameters.Add("@rowCount", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			secureSqlCommand.ExecuteNonQueryLogged();
			if ((int)sqlParameter.Value != 1)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not find property '{0}' with value '{1}'.", new object[2] { property, originalValue }));
			}
		}
		ResetPropertyValueCache();
	}

	public bool Delete(ApplicationProperty property, object value, SecureSqlConnection connection, SqlTransaction transaction = null)
	{
		int num = ExecuteModifyingStoredProc("ApplicationPropertiesDelete", property, value, connection, transaction);
		return num == 1;
	}

	private void ResetPropertyValueCache()
	{
		m_cachedPropertyValues.Clear();
	}

	private int ExecuteModifyingStoredProc(string storedProcName, ApplicationProperty property, object value, SecureSqlConnection connection, SqlTransaction transaction = null)
	{
		int result;
		using (SecureSqlCommand secureSqlCommand = connection.CreateCommand())
		{
			if (transaction != null)
			{
				secureSqlCommand.Transaction = transaction;
			}
			secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", storedProcName);
			secureSqlCommand.CommandType = CommandType.StoredProcedure;
			secureSqlCommand.Parameters.Add("@name", SqlDbType.NVarChar, 128).Value = property.ToString();
			secureSqlCommand.Parameters.Add("@value", SqlDbType.NVarChar, -1).Value = value ?? DBNull.Value;
			result = secureSqlCommand.ExecuteNonQueryLogged();
		}
		ResetPropertyValueCache();
		return result;
	}
}
