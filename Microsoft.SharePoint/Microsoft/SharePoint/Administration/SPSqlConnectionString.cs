using System;
using System.Collections;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A0B RID: 2571
	[Guid("8E20386A-6A63-4c38-A749-259880CF7D58")]
	internal sealed class SPSqlConnectionString
	{
		// Token: 0x06006BCE RID: 27598 RVA: 0x0032C8E0 File Offset: 0x0032AAE0
		public SPSqlConnectionString(string connectionString)
		{
			if (connectionString == null)
			{
				throw new ArgumentNullException("connectionString");
			}
			Hashtable hashtable = new Hashtable();
			foreach (string[] array in SPSqlConnectionString.ParameterAliases)
			{
				foreach (string text in array)
				{
					string text2 = SPSqlConnectionString.ParameterValue(connectionString, text);
					if (text2 != null && text2.Length != 0)
					{
						hashtable[array[0]] = text2;
						break;
					}
				}
			}
			this.m_Value = this.GetSqlConnectionString((string)hashtable["Server"], (string)hashtable["FailoverPartner"], null, (string)hashtable["Database"], (string)hashtable["Uid"], (string)hashtable["Pwd"], (string)hashtable["Timeout"]);
		}

		// Token: 0x06006BCF RID: 27599 RVA: 0x0032C9CF File Offset: 0x0032ABCF
		public SPSqlConnectionString(string server, string database)
			: this(server, null, database, null, null)
		{
		}

		// Token: 0x06006BD0 RID: 27600 RVA: 0x0032C9DC File Offset: 0x0032ABDC
		public SPSqlConnectionString(string server, string instance, string database)
			: this(server, instance, database, null, null)
		{
		}

		// Token: 0x06006BD1 RID: 27601 RVA: 0x0032C9E9 File Offset: 0x0032ABE9
		public SPSqlConnectionString(string server, string database, string userName, string password)
			: this(server, null, database, userName, password)
		{
		}

		// Token: 0x06006BD2 RID: 27602 RVA: 0x0032C9F8 File Offset: 0x0032ABF8
		public SPSqlConnectionString(string server, string instance, string database, string userName, string password)
		{
			this.m_Value = this.GetSqlConnectionString(server, null, instance, database, userName, password, "15");
		}

		// Token: 0x06006BD3 RID: 27603 RVA: 0x0032CA24 File Offset: 0x0032AC24
		public SPSqlConnectionString(string server, string failoverServer, string instance, string database, string userName, string password)
		{
			this.m_Value = this.GetSqlConnectionString(server, failoverServer, instance, database, userName, password, "15");
		}

		// Token: 0x06006BD4 RID: 27604 RVA: 0x0032CA54 File Offset: 0x0032AC54
		private string GetSqlConnectionString(string server, string failoverServer, string instance, string database, string userName, string password, string connectTimeout)
		{
			if (string.IsNullOrEmpty(server))
			{
				throw new ArgumentNullException("server");
			}
			if (string.IsNullOrEmpty(database))
			{
				throw new ArgumentNullException("database");
			}
			string normalizedDataSource = SPSqlConnectionString.GetNormalizedDataSource(server, instance);
			int num;
			if (!int.TryParse(connectTimeout, out num))
			{
				num = 15;
			}
			database = database.Trim(new char[] { '"' });
			StringBuilder stringBuilder = new StringBuilder();
			if (string.IsNullOrEmpty(userName))
			{
				stringBuilder.AppendFormat("{0}={1};{2}={3};{4}={5};{6}={7};{8}={9}", new object[] { "Server", normalizedDataSource, "Database", database, "Trusted_Connection", "yes", "App", "Microsoft SharePoint Foundation", "Timeout", num });
			}
			else
			{
				if (password == null)
				{
					throw new ArgumentNullException("password");
				}
				stringBuilder.AppendFormat("{0}={1};{2}={3};{4}={5};{6}={7};{8}={9};{10}={11}", new object[]
				{
					"Server", normalizedDataSource, "Database", database, "Uid", userName, "Pwd", password, "App", "Microsoft SharePoint Foundation",
					"Timeout", num
				});
			}
			if (!string.IsNullOrEmpty(failoverServer))
			{
				stringBuilder.AppendFormat(";{0}={1}", "FailoverPartner", failoverServer);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06006BD5 RID: 27605 RVA: 0x0032CBDD File Offset: 0x0032ADDD
		public static implicit operator string(SPSqlConnectionString sqlConnectionString)
		{
			if (sqlConnectionString != null)
			{
				return sqlConnectionString.m_Value;
			}
			return null;
		}

		// Token: 0x06006BD6 RID: 27606 RVA: 0x0032CBEA File Offset: 0x0032ADEA
		public override bool Equals(object obj)
		{
			return obj is SPSqlConnectionString && ((SPSqlConnectionString)obj).m_Value == this.m_Value;
		}

		// Token: 0x06006BD7 RID: 27607 RVA: 0x0032CC0C File Offset: 0x0032AE0C
		public override int GetHashCode()
		{
			return this.m_Value.GetHashCode();
		}

		// Token: 0x06006BD8 RID: 27608 RVA: 0x0032CC19 File Offset: 0x0032AE19
		public override string ToString()
		{
			return this.m_Value;
		}

		// Token: 0x06006BD9 RID: 27609 RVA: 0x0032CC24 File Offset: 0x0032AE24
		internal string ToString(string format)
		{
			string text;
			if (string.CompareOrdinal("s", format) == 0)
			{
				text = this.Server + "." + this.Database;
			}
			else
			{
				text = this.m_Value;
			}
			return text;
		}

		// Token: 0x17001E8D RID: 7821
		// (get) Token: 0x06006BDA RID: 27610 RVA: 0x0032CC5F File Offset: 0x0032AE5F
		public string Server
		{
			get
			{
				return SPSqlConnectionString.ParameterValue(this.m_Value, "Server");
			}
		}

		// Token: 0x17001E8E RID: 7822
		// (get) Token: 0x06006BDB RID: 27611 RVA: 0x0032CC71 File Offset: 0x0032AE71
		public string Database
		{
			get
			{
				return SPSqlConnectionString.ParameterValue(this.m_Value, "Database");
			}
		}

		// Token: 0x17001E8F RID: 7823
		// (get) Token: 0x06006BDC RID: 27612 RVA: 0x0032CC83 File Offset: 0x0032AE83
		public string UserId
		{
			get
			{
				return SPSqlConnectionString.ParameterValue(this.m_Value, "Uid");
			}
		}

		// Token: 0x17001E90 RID: 7824
		// (get) Token: 0x06006BDD RID: 27613 RVA: 0x0032CC95 File Offset: 0x0032AE95
		public string Password
		{
			get
			{
				return SPSqlConnectionString.ParameterValue(this.m_Value, "Pwd");
			}
		}

		// Token: 0x17001E91 RID: 7825
		// (get) Token: 0x06006BDE RID: 27614 RVA: 0x0032CCA7 File Offset: 0x0032AEA7
		public string IntegratedSecurity
		{
			get
			{
				return SPSqlConnectionString.ParameterValue(this.m_Value, "Trusted_Connection");
			}
		}

		// Token: 0x17001E92 RID: 7826
		// (get) Token: 0x06006BDF RID: 27615 RVA: 0x0032CCB9 File Offset: 0x0032AEB9
		public string FailoverPartner
		{
			get
			{
				return SPSqlConnectionString.ParameterValue(this.m_Value, "FailoverPartner");
			}
		}

		// Token: 0x17001E93 RID: 7827
		// (get) Token: 0x06006BE0 RID: 27616 RVA: 0x0032CCCC File Offset: 0x0032AECC
		public int ConnectTimeout
		{
			get
			{
				string text = SPSqlConnectionString.ParameterValue(this.m_Value, "Timeout");
				int num;
				if (!int.TryParse(text, out num))
				{
					num = 15;
				}
				return num;
			}
		}

		// Token: 0x17001E94 RID: 7828
		// (get) Token: 0x06006BE1 RID: 27617 RVA: 0x0032CCF8 File Offset: 0x0032AEF8
		public SPSqlConnectionString CorrespondingMaster
		{
			get
			{
				SPSqlConnectionString spsqlConnectionString = new SPSqlConnectionString(this.Server, this.Instance, "master", this.UserId, this.Password);
				return new SPSqlConnectionString(spsqlConnectionString.ToString() + "Pooling=false;");
			}
		}

		// Token: 0x17001E95 RID: 7829
		// (get) Token: 0x06006BE2 RID: 27618 RVA: 0x0032CD40 File Offset: 0x0032AF40
		internal string MachineName
		{
			get
			{
				return this.Server.Split(new char[] { '\\' })[0];
			}
		}

		// Token: 0x17001E96 RID: 7830
		// (get) Token: 0x06006BE3 RID: 27619 RVA: 0x0032CD67 File Offset: 0x0032AF67
		internal string Instance
		{
			get
			{
				return SPSqlConnectionString.GetInstanceFromServerName(this.Server);
			}
		}

		// Token: 0x06006BE4 RID: 27620 RVA: 0x0032CD74 File Offset: 0x0032AF74
		internal static void SplitServerAndInstance(string serverAndInstance, out string server, out string instance)
		{
			string[] array = serverAndInstance.Split(new char[] { '\\' });
			server = array[0];
			if (array.Length > 1)
			{
				instance = array[1];
				if (instance.Length == 0)
				{
					instance = string.Empty;
					return;
				}
			}
			else
			{
				instance = string.Empty;
			}
		}

		// Token: 0x06006BE5 RID: 27621 RVA: 0x0032CDC0 File Offset: 0x0032AFC0
		internal static string GetInstanceFromServerName(string server)
		{
			string text = string.Empty;
			string[] array = server.Split(new char[] { '\\' });
			if (array.Length > 1)
			{
				text = array[1];
				if (text.Length == 0)
				{
					text = string.Empty;
				}
			}
			return text;
		}

		// Token: 0x06006BE6 RID: 27622 RVA: 0x0032CE00 File Offset: 0x0032B000
		private static string ParameterValue(string connectionString, string parameterName)
		{
			if (parameterName == null || connectionString == null)
			{
				return null;
			}
			int num = connectionString.ToLower(CultureInfo.InvariantCulture).IndexOf(parameterName.ToLower(CultureInfo.InvariantCulture) + "=");
			if (num >= 0)
			{
				num += parameterName.Length + 1;
				int num2 = connectionString.IndexOf(';', num);
				if (num2 < num)
				{
					num2 = connectionString.Length;
				}
				return connectionString.Substring(num, num2 - num);
			}
			return null;
		}

		// Token: 0x06006BE7 RID: 27623 RVA: 0x0032CE6B File Offset: 0x0032B06B
		internal static string GetNormalizedDataSource(string server, string instance)
		{
			return SPUtilityInternal.GetNormalizedDataSource(server, instance);
		}

		// Token: 0x06006BE8 RID: 27624 RVA: 0x0032CE74 File Offset: 0x0032B074
		internal SqlConnectionStringBuilder ToBuilder()
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			sqlConnectionStringBuilder.DataSource = this.Server;
			sqlConnectionStringBuilder.InitialCatalog = this.Database;
			sqlConnectionStringBuilder.IntegratedSecurity = string.IsNullOrEmpty(this.UserId);
			sqlConnectionStringBuilder.ApplicationName = "Microsoft SharePoint Foundation";
			if (!string.IsNullOrEmpty(this.FailoverPartner))
			{
				sqlConnectionStringBuilder.FailoverPartner = this.FailoverPartner;
			}
			sqlConnectionStringBuilder.ConnectTimeout = this.ConnectTimeout;
			if (!sqlConnectionStringBuilder.IntegratedSecurity)
			{
				sqlConnectionStringBuilder.UserID = this.UserId;
				sqlConnectionStringBuilder.Password = (string.IsNullOrEmpty(this.Password) ? string.Empty : this.Password);
			}
			return sqlConnectionStringBuilder;
		}

		// Token: 0x04003F69 RID: 16233
		private const string paramnameApplication = "App";

		// Token: 0x04003F6A RID: 16234
		private const string paramnameServer = "Server";

		// Token: 0x04003F6B RID: 16235
		private const string paramnameDatabase = "Database";

		// Token: 0x04003F6C RID: 16236
		private const string paramnameUserName = "Uid";

		// Token: 0x04003F6D RID: 16237
		private const string paramnamePassword = "Pwd";

		// Token: 0x04003F6E RID: 16238
		private const string paramnameIntegratedSecurity = "Trusted_Connection";

		// Token: 0x04003F6F RID: 16239
		private const string paramnameConnectionTimeout = "Timeout";

		// Token: 0x04003F70 RID: 16240
		private const string paramnameEnlist = "Enlist";

		// Token: 0x04003F71 RID: 16241
		private const string paramvalEnlist = "False";

		// Token: 0x04003F72 RID: 16242
		private const string paramnameFailoverServer = "FailoverPartner";

		// Token: 0x04003F73 RID: 16243
		private static readonly string[][] ParameterAliases = new string[][]
		{
			new string[] { "Server", "Data Source", "Address", "Addr", "Network Address" },
			new string[] { "Database", "Initial Catalog" },
			new string[] { "Uid", "User ID" },
			new string[] { "Pwd", "Password" },
			new string[] { "Timeout", "Connect Timeout" },
			new string[] { "FailoverPartner", "Failover Partner" }
		};

		// Token: 0x04003F74 RID: 16244
		private readonly string m_Value;
	}
}
