using System;
using System.Net;

namespace Microsoft.Office.Access.Services.Database;

public class ProvisionedDatabaseContext
{
	public DatabaseContext DatabaseContext { get; set; }

	public NetworkCredential DboCredential { get; set; }

	public NetworkCredential LoginCredential { get; set; }

	public string AccessAccount { get; set; }

	public string Password { get; set; }

	public string LoginPassword { get; set; }

	public ProvisionedDatabaseContext(DatabaseContext databaseContext)
		: this(databaseContext, null)
	{
	}

	public ProvisionedDatabaseContext(DatabaseContext databaseContext, NetworkCredential dboCredential)
		: this(databaseContext, dboCredential, null, null)
	{
	}

	public ProvisionedDatabaseContext(DatabaseContext databaseContext, NetworkCredential dboCredential, NetworkCredential loginCredential, string accessAccount)
	{
		if (databaseContext == null)
		{
			throw new ArgumentNullException("databaseContext");
		}
		DatabaseContext = databaseContext;
		DboCredential = dboCredential;
		AccessAccount = accessAccount;
		LoginCredential = loginCredential;
		if (dboCredential != null)
		{
			Password = dboCredential.Password;
		}
		if (loginCredential != null)
		{
			LoginPassword = loginCredential.Password;
		}
	}

	private ProvisionedDatabaseContext()
	{
	}
}
