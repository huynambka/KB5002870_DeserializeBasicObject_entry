using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Project.Server.Data;

internal abstract class SqlServerLogin
{
	protected static readonly char SqlUser;

	protected static readonly char WindowsUser;

	protected static readonly char WindowsGroup;

	protected static readonly char UserMappedToCertificate;

	protected static readonly char UserMappedToAsymetricKey;

	protected static readonly string UserNameParamName;

	protected static readonly string LoginSidParamName;

	protected static readonly string SelectUserNameForSidSqlStatement;

	protected readonly byte[] _sid;

	private readonly string _name;

	public string LoginName => _name;

	static SqlServerLogin()
	{
		SqlUser = 'S';
		WindowsUser = 'U';
		WindowsGroup = 'G';
		UserMappedToCertificate = 'C';
		UserMappedToAsymetricKey = 'K';
		UserNameParamName = "@userName";
		LoginSidParamName = "@loginSid";
		SelectUserNameForSidSqlStatement = string.Format(CultureInfo.InvariantCulture, "SELECT {0} = name FROM sys.database_principals WHERE sid = {1} AND type IN ('{2}', '{3}', '{4}', '{5}', '{6}')", UserNameParamName, LoginSidParamName, SqlUser, WindowsUser, WindowsGroup, UserMappedToCertificate, UserMappedToAsymetricKey);
	}

	protected SqlServerLogin(string loginName, byte[] loginSid)
	{
		if (string.IsNullOrEmpty(loginName))
		{
			throw new ArgumentException("Cannot create server login object with null or empty name", "loginName");
		}
		if (loginSid == null)
		{
			throw new ArgumentNullException("loginSid");
		}
		_name = loginName;
		_sid = loginSid;
	}

	protected SqlServerLogin(SqlServerLogin login)
	{
		if (login == null)
		{
			throw new ArgumentNullException("login");
		}
		_sid = login._sid;
		_name = login._name;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[{0}] (SID = 0x", new object[1] { LoginName });
		byte[] sid = _sid;
		foreach (byte b in sid)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0:X2}", new object[1] { b });
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public SqlCommand GetCommandForReadingTheUserNameForLogin(out SqlParameter userNameParam)
	{
		SqlCommand sqlCommand = new SqlCommand(SelectUserNameForSidSqlStatement);
		sqlCommand.Parameters.Add(LoginSidParamName, SqlDbType.VarBinary, 85).Value = _sid;
		userNameParam = sqlCommand.Parameters.Add(UserNameParamName, SqlDbType.NVarChar, 128);
		userNameParam.Direction = ParameterDirection.Output;
		return sqlCommand;
	}
}
