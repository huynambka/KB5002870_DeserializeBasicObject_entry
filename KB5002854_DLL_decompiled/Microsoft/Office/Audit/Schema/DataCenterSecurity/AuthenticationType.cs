namespace Microsoft.Office.Audit.Schema.DataCenterSecurity;

public enum AuthenticationType
{
	Other = -1,
	LiveIdBasic,
	Negotiate,
	Certificate,
	OAuth,
	Kerberos,
	RemotePowerShellDelegated,
	Bearer
}
