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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200238D RID: 9101
	[Designer(typeof(SqlDataSourceDesigner))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPSqlDataSource : SqlDataSource, ISSOProcessorProvider
	{
		// Token: 0x17006A73 RID: 27251
		// (get) Token: 0x0601649E RID: 91294 RVA: 0x008888C0 File Offset: 0x00886AC0
		// (set) Token: 0x0601649F RID: 91295 RVA: 0x008888C8 File Offset: 0x00886AC8
		public bool AllowIntegratedSecurity
		{
			get
			{
				return this._AllowIntegratedSecurity;
			}
			set
			{
				this._AllowIntegratedSecurity = value;
			}
		}

		// Token: 0x060164A0 RID: 91296 RVA: 0x008888D1 File Offset: 0x00886AD1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override DataSourceView GetView(string viewName)
		{
			this.CheckConnectionString(this.ConnectionString);
			return base.GetView(viewName);
		}

		// Token: 0x060164A1 RID: 91297 RVA: 0x008888E8 File Offset: 0x00886AE8
		private void CheckConnectionString(string ConnectionString)
		{
			if (ConnectionString != null)
			{
				bool flag = false;
				DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder();
				dbConnectionStringBuilder.ConnectionString = ConnectionString;
				if (!this._AllowIntegratedSecurity && (dbConnectionStringBuilder.ContainsKey("integrated security") || dbConnectionStringBuilder.ContainsKey("trusted_connection")))
				{
					flag = true;
				}
				else if (this.ProviderName != null)
				{
					if (string.Compare(this.ProviderName.Trim(), "System.Data.Odbc", StringComparison.OrdinalIgnoreCase) == 0)
					{
						if (!this.IsAllowedOdbcDriver(ConnectionString))
						{
							ULS.SendTraceTag(578360732U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, SPResource.GetString("OdbcDriverNotAllowed", new object[0]));
							throw new DataSourceControlDisabledException(SPResource.GetString("OdbcDriverNotAllowed", new object[0]));
						}
						if (!this._AllowIntegratedSecurity && (!dbConnectionStringBuilder.ContainsKey("uid") || !dbConnectionStringBuilder.ContainsKey("pwd")))
						{
							flag = true;
						}
					}
					else if (string.Compare(this.ProviderName.Trim(), "System.Data.OleDb", StringComparison.OrdinalIgnoreCase) == 0)
					{
						if (!this.IsAllowedOledbProvider(ConnectionString))
						{
							ULS.SendTraceTag(578360731U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, SPResource.GetString("OleDbProviderNotAllowed", new object[0]));
							throw new DataSourceControlDisabledException(SPResource.GetString("OleDbProviderNotAllowed", new object[0]));
						}
						if (!this._AllowIntegratedSecurity && (!dbConnectionStringBuilder.ContainsKey("user id") || !dbConnectionStringBuilder.ContainsKey("password")))
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					ULS.SendTraceTag(959473976U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, SPResource.GetString("IntegratedSecurityNotAllowed", new object[0]));
					throw new DataSourceControlDisabledException(SPResource.GetString("IntegratedSecurityNotAllowed", new object[0]));
				}
			}
		}

		// Token: 0x060164A2 RID: 91298 RVA: 0x00888A78 File Offset: 0x00886C78
		private bool IsAllowedOdbcDriver(string ConnectionString)
		{
			OdbcConnectionStringBuilder odbcConnectionStringBuilder = new OdbcConnectionStringBuilder(ConnectionString);
			SPFarm local = SPFarm.Local;
			string text = string.Empty;
			bool? flag = null;
			if (!string.IsNullOrEmpty(odbcConnectionStringBuilder.Dsn))
			{
				StringBuilder stringBuilder = new StringBuilder(128);
				int num = SPSqlDataSource.SQLGetPrivateProfileString("ODBC Data Sources", odbcConnectionStringBuilder.Dsn, "", stringBuilder, stringBuilder.Capacity, "ODBC.INI");
				if (num > 0 && stringBuilder.Length > 0)
				{
					text = stringBuilder.ToString().Trim(new char[] { '{', '}' }).Trim();
					flag = new bool?(local.AllowedOdbcDrivers.Contains(text));
				}
			}
			if (!string.IsNullOrEmpty(odbcConnectionStringBuilder.Driver))
			{
				text = odbcConnectionStringBuilder.Driver.Trim(new char[] { '{', '}' }).Trim();
				flag = new bool?((flag == null) ? local.AllowedOdbcDrivers.Contains(text) : (flag.Value && local.AllowedOdbcDrivers.Contains(text)));
			}
			return flag != null && flag.Value;
		}

		// Token: 0x060164A3 RID: 91299 RVA: 0x00888BA4 File Offset: 0x00886DA4
		private bool IsAllowedOledbProvider(string ConnectionString)
		{
			OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(ConnectionString);
			SPFarm local = SPFarm.Local;
			return local.AllowedOleDbProviders.Contains(oleDbConnectionStringBuilder.Provider);
		}

		// Token: 0x060164A4 RID: 91300
		[DllImport("odbccp32.dll", CharSet = CharSet.Unicode, EntryPoint = "SQLGetPrivateProfileStringW")]
		internal static extern int SQLGetPrivateProfileString(string lpszSection, string lpszEntry, string lpszDefault, StringBuilder RetBuffer, int cbRetBuffer, string lpszFilename);

		// Token: 0x060164A5 RID: 91301 RVA: 0x00888BD0 File Offset: 0x00886DD0
		public bool ProcessSSO(ref string domainName, ref string userName, ref string password)
		{
			try
			{
				string text = null;
				string text2 = null;
				string text3 = null;
				string text4 = null;
				string connectionString = this.ConnectionString;
				int i = connectionString.IndexOf("=<CredentialValue");
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				while (i > 0)
				{
					this.AllowIntegratedSecurity = true;
					int num5 = connectionString.IndexOf(">;", i);
					if (num5 > i)
					{
						string text5 = connectionString.Substring(i + 1, num5 - i);
						XmlDocument xmlDocument = new XmlDocument();
						using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text5)))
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
							num = i;
							num2 = num5;
							text = documentElement.GetAttribute("Resource");
							if (!string.IsNullOrEmpty(documentElement.InnerText))
							{
								text3 = documentElement.InnerText;
							}
						}
						else if (attribute == "Password")
						{
							num3 = i;
							num4 = num5;
							text2 = documentElement.GetAttribute("Resource");
							if (!string.IsNullOrEmpty(documentElement.InnerText))
							{
								text4 = documentElement.InnerText;
							}
						}
					}
					i = connectionString.IndexOf("=<CredentialValue", i + 1);
				}
				if (num > 0 && num2 > num && num3 > 0 && num4 > num3)
				{
					if (string.Compare(text, 0, "sso:", 0, 4, false, CultureInfo.InvariantCulture) != 0 || text != text2)
					{
						return false;
					}
					string text6 = text.Substring(4, text.Length - 4);
					SsoHelper ssoHelper = new SsoHelper();
					StringBuilder stringBuilder = new StringBuilder();
					bool ssoCredentials = ssoHelper.GetSsoCredentials(text6, out text3, out text4);
					if (ssoCredentials)
					{
						stringBuilder.Append("Integrated Security=SSPI;");
						string text7 = connectionString.Substring(0, num);
						num = text7.LastIndexOf(";");
						num2 = connectionString.IndexOf(";", num2);
						text7 = connectionString.Substring(0, num3);
						num3 = text7.LastIndexOf(";");
						num4 = connectionString.IndexOf(";", num4);
					}
					else
					{
						num2++;
						num4++;
					}
					if (num < num3)
					{
						stringBuilder.Append(connectionString.Substring(0, num));
						if (!ssoCredentials)
						{
							stringBuilder.Append('=');
							stringBuilder.Append(text3);
						}
						stringBuilder.Append(connectionString.Substring(num2, num3 - num2));
						if (!ssoCredentials)
						{
							stringBuilder.Append('=');
							stringBuilder.Append(text4);
						}
						stringBuilder.Append(connectionString.Substring(num4));
					}
					else
					{
						stringBuilder.Append(connectionString.Substring(0, num3));
						if (!ssoCredentials)
						{
							stringBuilder.Append('=');
							stringBuilder.Append(text4);
						}
						stringBuilder.Append(connectionString.Substring(num4, num - num4));
						if (!ssoCredentials)
						{
							stringBuilder.Append('=');
							stringBuilder.Append(text3);
						}
						stringBuilder.Append(connectionString.Substring(num2));
					}
					this.ConnectionString = stringBuilder.ToString();
					if (ssoCredentials)
					{
						string[] array = text3.ToString().Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
						if (array.Length != 2)
						{
							return false;
						}
						domainName = array[0];
						userName = array[1];
						password = text4;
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

		// Token: 0x0400E3EA RID: 58346
		private bool _AllowIntegratedSecurity;
	}
}
