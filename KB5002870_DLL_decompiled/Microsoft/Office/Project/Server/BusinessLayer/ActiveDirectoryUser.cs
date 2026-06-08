using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ActiveDirectoryUser : IExternalUser
{
	public string DisplayName { get; private set; }

	public string UserAccount { get; set; }

	public string EmailAddress { get; private set; }

	public Guid AdGuid { get; private set; }

	public string Department { get; private set; }

	public string DistinguishedName { get; private set; }

	public string FullyQualifiedDomainName { get; private set; }

	public string ID => AdGuid.ToString(string.Empty, CultureInfo.InvariantCulture);

	public ActiveDirectoryUser(string displayName, string userAccount, string emailAddress, Guid adGuid, string department, string distinguishedName, string fqdn)
	{
		DisplayName = displayName;
		UserAccount = userAccount;
		EmailAddress = emailAddress;
		AdGuid = adGuid;
		Department = department;
		DistinguishedName = distinguishedName;
		FullyQualifiedDomainName = fqdn;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}, {1}, {2}, {3}, {4}, {5}", DisplayName, UserAccount, EmailAddress, AdGuid, Department, DistinguishedName);
	}
}
