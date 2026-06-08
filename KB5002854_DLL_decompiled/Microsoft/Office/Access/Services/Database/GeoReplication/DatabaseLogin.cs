using System;
using System.Security.Principal;

namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal class DatabaseLogin
{
	public string Name { get; private set; }

	public SecurityIdentifier Sid { get; private set; }

	public DateTime LastModified { get; private set; }

	public bool Enabled { get; private set; }

	public DatabaseLogin(string name, SecurityIdentifier sid, DateTime lastModified, bool enabled = true)
	{
		Name = name;
		Sid = sid;
		LastModified = lastModified;
		Enabled = enabled;
	}
}
