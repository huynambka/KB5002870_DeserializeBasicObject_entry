using System;
using System.ComponentModel;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design.WebControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(SqlDataSourceDesigner))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSqlDataSource : SqlDataSource, ISSOProcessorProvider
{
	private bool _AllowIntegratedSecurity;

	public bool AllowIntegratedSecurity
	{
		get
		{
			return _AllowIntegratedSecurity;
		}
		set
		{
			_AllowIntegratedSecurity = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override DataSourceView GetView(string viewName)
	{
		CheckConnectionString(ConnectionString);
		return base.GetView(viewName);
	}

	private void CheckConnectionString(string ConnectionString)
	{
		if (ConnectionString == null)
		{
			return;
		}
		bool flag = false;
		DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder();
		dbConnectionStringBuilder.ConnectionString = ConnectionString;
		if (!_AllowIntegratedSecurity && (dbConnectionStringBuilder.ContainsKey("integrated security") || dbConnectionStringBuilder.ContainsKey("trusted_connection")))
		{
			flag = true;
		}
		else if (ProviderName != null)
		{
			if (string.Compare(ProviderName.Trim(), "System.Data.Odbc", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (!IsAllowedOdbcDriver(ConnectionString))
				{
					ULS.SendTraceTag(578360732u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, SPResource.GetString("OdbcDriverNotAllowed"));
					throw new DataSourceControlDisabledException(SPResource.GetString("OdbcDriverNotAllowed"));
				}
				if (!_AllowIntegratedSecurity && (!dbConnectionStringBuilder.ContainsKey("uid") || !dbConnectionStringBuilder.ContainsKey("pwd")))
				{
					flag = true;
				}
			}
			else if (string.Compare(ProviderName.Trim(), "System.Data.OleDb", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (!IsAllowedOledbProvider(ConnectionString))
				{
					ULS.SendTraceTag(578360731u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, SPResource.GetString("OleDbProviderNotAllowed"));
					throw new DataSourceControlDisabledException(SPResource.GetString("OleDbProviderNotAllowed"));
				}
				if (!_AllowIntegratedSecurity && (!dbConnectionStringBuilder.ContainsKey("user id") || !dbConnectionStringBuilder.ContainsKey("password")))
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(959473976u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, SPResource.GetString("IntegratedSecurityNotAllowed"));
			throw new DataSourceControlDisabledException(SPResource.GetString("IntegratedSecurityNotAllowed"));
		}
	}

	private bool IsAllowedOdbcDriver(string ConnectionString)
	{
		OdbcConnectionStringBuilder odbcConnectionStringBuilder = new OdbcConnectionStringBuilder(ConnectionString);
		SPFarm local = SPFarm.Local;
		string empty = string.Empty;
		bool? flag = null;
		if (!string.IsNullOrEmpty(odbcConnectionStringBuilder.Dsn))
		{
			StringBuilder stringBuilder = new StringBuilder(128);
			int num = SQLGetPrivateProfileString("ODBC Data Sources", odbcConnectionStringBuilder.Dsn, "", stringBuilder, stringBuilder.Capacity, "ODBC.INI");
			if (num > 0 && stringBuilder.Length > 0)
			{
				empty = stringBuilder.ToString().Trim('{', '}').Trim();
				flag = local.AllowedOdbcDrivers.Contains(empty);
			}
		}
		if (!string.IsNullOrEmpty(odbcConnectionStringBuilder.Driver))
		{
			empty = odbcConnectionStringBuilder.Driver.Trim('{', '}').Trim();
			flag = ((!flag.HasValue) ? local.AllowedOdbcDrivers.Contains(empty) : (flag.Value && local.AllowedOdbcDrivers.Contains(empty)));
		}
		if (!flag.HasValue)
		{
			return false;
		}
		return flag.Value;
	}

	private bool IsAllowedOledbProvider(string ConnectionString)
	{
		OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(ConnectionString);
		SPFarm local = SPFarm.Local;
		return local.AllowedOleDbProviders.Contains(oleDbConnectionStringBuilder.Provider);
	}

	[DllImport("odbccp32.dll", CharSet = CharSet.Unicode, EntryPoint = "SQLGetPrivateProfileStringW")]
	internal static extern int SQLGetPrivateProfileString(string lpszSection, string lpszEntry, string lpszDefault, StringBuilder RetBuffer, int cbRetBuffer, string lpszFilename);

	public bool ProcessSSO(ref string domainName, ref string userName, ref string password)
	{
		try
		{
			string text = null;
			string text2 = null;
			string userName2 = null;
			string password2 = null;
			string connectionString = ConnectionString;
			int num = connectionString.IndexOf("=<CredentialValue");
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			while (num > 0)
			{
				AllowIntegratedSecurity = true;
				int num6 = connectionString.IndexOf(">;", num);
				if (num6 > num)
				{
					string s = connectionString.Substring(num + 1, num6 - num);
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					XmlElement documentElement = xmlDocument.DocumentElement;
					if (documentElement == null)
					{
						return false;
					}
					string attribute = documentElement.GetAttribute("Class");
					if (attribute == "User ID")
					{
						num2 = num;
						num3 = num6;
						text = documentElement.GetAttribute("Resource");
						if (!string.IsNullOrEmpty(documentElement.InnerText))
						{
							userName2 = documentElement.InnerText;
						}
					}
					else if (attribute == "Password")
					{
						num4 = num;
						num5 = num6;
						text2 = documentElement.GetAttribute("Resource");
						if (!string.IsNullOrEmpty(documentElement.InnerText))
						{
							password2 = documentElement.InnerText;
						}
					}
				}
				num = connectionString.IndexOf("=<CredentialValue", num + 1);
			}
			if (num2 > 0 && num3 > num2 && num4 > 0 && num5 > num4)
			{
				if (string.Compare(text, 0, "sso:", 0, 4, ignoreCase: false, CultureInfo.InvariantCulture) != 0 || text != text2)
				{
					return false;
				}
				string ssoAppId = text.Substring(4, text.Length - 4);
				SsoHelper ssoHelper = new SsoHelper();
				StringBuilder stringBuilder = new StringBuilder();
				bool ssoCredentials = ssoHelper.GetSsoCredentials(ssoAppId, out userName2, out password2);
				if (ssoCredentials)
				{
					stringBuilder.Append("Integrated Security=SSPI;");
					string text3 = connectionString.Substring(0, num2);
					num2 = text3.LastIndexOf(";");
					num3 = connectionString.IndexOf(";", num3);
					text3 = connectionString.Substring(0, num4);
					num4 = text3.LastIndexOf(";");
					num5 = connectionString.IndexOf(";", num5);
				}
				else
				{
					num3++;
					num5++;
				}
				if (num2 < num4)
				{
					stringBuilder.Append(connectionString.Substring(0, num2));
					if (!ssoCredentials)
					{
						stringBuilder.Append('=');
						stringBuilder.Append(userName2);
					}
					stringBuilder.Append(connectionString.Substring(num3, num4 - num3));
					if (!ssoCredentials)
					{
						stringBuilder.Append('=');
						stringBuilder.Append(password2);
					}
					stringBuilder.Append(connectionString.Substring(num5));
				}
				else
				{
					stringBuilder.Append(connectionString.Substring(0, num4));
					if (!ssoCredentials)
					{
						stringBuilder.Append('=');
						stringBuilder.Append(password2);
					}
					stringBuilder.Append(connectionString.Substring(num5, num2 - num5));
					if (!ssoCredentials)
					{
						stringBuilder.Append('=');
						stringBuilder.Append(userName2);
					}
					stringBuilder.Append(connectionString.Substring(num3));
				}
				ConnectionString = stringBuilder.ToString();
				if (ssoCredentials)
				{
					string[] array = userName2.ToString().Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length != 2)
					{
						return false;
					}
					domainName = array[0];
					userName = array[1];
					password = password2;
					return true;
				}
			}
		}
		catch (NeedSsoCredentialsException)
		{
			throw;
		}
		catch (NeedHybridSsoCredentialsException)
		{
			throw;
		}
		catch (Exception)
		{
		}
		return false;
	}
}
