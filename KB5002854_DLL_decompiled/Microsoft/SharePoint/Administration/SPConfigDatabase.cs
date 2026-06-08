using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPConfigDatabase
{
	private string m_strServer;

	private string m_strDBName;

	private bool m_bNtAuth;

	private string m_strUserName;

	private string m_strPassword;

	private Version m_Version;

	public string Server => m_strServer;

	public string Name => m_strDBName;

	public bool WindowsAuthentication => m_bNtAuth;

	public string UserName => m_strUserName;

	internal string Password => m_strPassword;

	public Version Version => m_Version;

	internal SPConfigDatabase(string server, string dbname, bool bNtAuth, string username, string password, Version version)
	{
		m_strServer = server;
		m_strDBName = dbname;
		m_strUserName = username;
		m_strPassword = password;
		m_Version = version;
		m_bNtAuth = bNtAuth;
	}
}
