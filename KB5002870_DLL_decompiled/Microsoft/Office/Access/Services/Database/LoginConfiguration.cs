using System;
using System.Globalization;
using System.Management.Automation;
using System.Net;
using System.Security;
using Microsoft.Office.Access.Services.Data;

namespace Microsoft.Office.Access.Services.Database;

internal class LoginConfiguration : NetworkCredential, IEquatable<LoginConfiguration>
{
	public string LoginTargetApplicationId { get; set; }

	private LoginConfiguration()
	{
	}

	public LoginConfiguration(string loginTargetApplicationId, string userName, string password)
		: base(userName, password)
	{
		if (string.IsNullOrWhiteSpace(loginTargetApplicationId))
		{
			throw new ArgumentNullException("loginTargetApplicationId");
		}
		if (userName == null)
		{
			throw new ArgumentNullException("userName");
		}
		LoginTargetApplicationId = loginTargetApplicationId;
	}

	public LoginConfiguration(string loginTargetApplicationId, string userName, SecureString securePassword)
		: base(userName, securePassword)
	{
		if (string.IsNullOrWhiteSpace(loginTargetApplicationId))
		{
			throw new ArgumentNullException("loginTargetApplicationId");
		}
		if (userName == null)
		{
			throw new ArgumentNullException("userName");
		}
		LoginTargetApplicationId = loginTargetApplicationId;
	}

	public static NetworkCredential GetNetworkCredential(PSCredential pscred)
	{
		NetworkCredential networkCredential = ((pscred != null) ? pscred.GetNetworkCredential() : null);
		if (networkCredential != null)
		{
			networkCredential.UserName = pscred.UserName;
		}
		return networkCredential;
	}

	internal static LoginConfiguration CreateDatabaseServerLogin(string serverName, Guid serverId, string userName, SecureString password)
	{
		string loginTargetApplicationId = GenerateLoginTargetApplicationId("SERVER", serverName + "_" + serverId.ToString());
		return new LoginConfiguration(loginTargetApplicationId, userName, password);
	}

	internal static LoginConfiguration CreateApplicationLogin(string applicationName, SecureString password)
	{
		string loginTargetApplicationId = GenerateLoginTargetApplicationId("APPLICATION", applicationName);
		return new LoginConfiguration(loginTargetApplicationId, applicationName, password);
	}

	internal static string DboLoginNameFromDatabaseName(string databaseName)
	{
		return databaseName + "_dbo";
	}

	internal static string CustomLoginNameFromDatabaseName(string databaseName)
	{
		return databaseName + "_custom";
	}

	internal static string ExternalLoginNameFromDatabaseName(string databaseName, ConnectivityPermissionLevel permissionLevel)
	{
		return databaseName + "_External" + permissionLevel;
	}

	protected static string GenerateLoginTargetApplicationId(string loginType, string differentiator)
	{
		return string.Format(CultureInfo.InvariantCulture, "ACCESS_LOGIN_{0}_{1}", new object[2] { loginType, differentiator });
	}

	public bool Equals(LoginConfiguration other)
	{
		if (other != null && LoginTargetApplicationId == other.LoginTargetApplicationId && base.UserName == other.UserName && base.SecurePassword == other.SecurePassword)
		{
			return base.Domain == other.Domain;
		}
		return false;
	}
}
