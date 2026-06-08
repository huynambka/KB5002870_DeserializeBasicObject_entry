using System.Data.SqlClient;

namespace Microsoft.Office.Access.Services.Database;

internal interface IApplicationProperties
{
	bool DataMacroTracingOn { get; set; }

	bool IsReadOnlyColumnPresent { get; }

	bool NewImageStorage { get; }

	string Select(ApplicationProperty property);

	string Select(ApplicationProperty property, SecureSqlConnection connection);

	void Insert(ApplicationProperty property, object value, SecureSqlConnection connection);

	void Update(ApplicationProperty property, object value, SecureSqlConnection connection, SqlTransaction transaction = null);

	void UpdateIf(ApplicationProperty property, object originalValue, object newValue, SecureSqlConnection connection, SqlTransaction transaction);

	bool Delete(ApplicationProperty property, object value, SecureSqlConnection connection, SqlTransaction transaction = null);
}
