using System;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020012E6 RID: 4838
	[ClientCallableType(Name = "ChangeToken", ServerTypeId = "{41c5be82-b5bf-4b5a-9712-97111fb87686}", ValueObject = true)]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPChangeToken
	{
		// Token: 0x0600BEB2 RID: 48818 RVA: 0x004D2B6B File Offset: 0x004D0D6B
		internal SPChangeToken()
		{
			this.m_changeTime = SPChangeToken.InvalidChangeTime;
			this.m_changeNumber = SPChangeToken.InvalidChangeNumber;
		}

		// Token: 0x0600BEB3 RID: 48819 RVA: 0x004D2B89 File Offset: 0x004D0D89
		public SPChangeToken(string strChangeToken)
			: this()
		{
			this.ParseChangeToken(strChangeToken);
		}

		// Token: 0x0600BEB4 RID: 48820 RVA: 0x004D2B98 File Offset: 0x004D0D98
		internal SPChangeToken(int version, SPChangeCollection.CollectionScope scope, Guid scopeId, long changeNumber, DateTime changeTime)
		{
			this.m_version = version;
			this.m_scope = scope;
			this.m_scopeGuid = scopeId;
			this.m_changeNumber = changeNumber;
			this.m_changeTime = changeTime;
		}

		// Token: 0x0600BEB5 RID: 48821 RVA: 0x004D2BC5 File Offset: 0x004D0DC5
		public SPChangeToken(SPChangeCollection.CollectionScope scope, Guid scopeId, DateTime changeTime)
		{
			this.m_version = 1;
			this.m_scope = scope;
			this.m_scopeGuid = scopeId;
			this.m_changeTime = changeTime;
			this.m_changeNumber = SPChangeToken.InvalidChangeNumber;
		}

		// Token: 0x0600BEB6 RID: 48822 RVA: 0x004D2BF4 File Offset: 0x004D0DF4
		internal SPChangeToken(SPChangeCollection.CollectionScope scope, Guid scopeId, long changeNumber)
		{
			this.m_version = 1;
			this.m_scope = scope;
			this.m_scopeGuid = scopeId;
			this.m_changeNumber = changeNumber;
			this.m_changeTime = SPChangeToken.InvalidChangeTime;
		}

		// Token: 0x0600BEB7 RID: 48823 RVA: 0x004D2C23 File Offset: 0x004D0E23
		internal SPChangeToken(SPSite site)
		{
			this.m_version = 1;
			this.m_scope = SPChangeCollection.CollectionScope.Site;
			this.m_scopeGuid = site.ID;
			this.GetCurrentChange(site.ContentDatabase.SqlSession, out this.m_changeNumber, out this.m_changeTime);
		}

		// Token: 0x0600BEB8 RID: 48824 RVA: 0x004D2C62 File Offset: 0x004D0E62
		internal SPChangeToken(SPWeb web)
		{
			this.m_version = 1;
			this.m_scope = SPChangeCollection.CollectionScope.Web;
			this.m_scopeGuid = web.ID;
			this.GetCurrentChange(web.Site.SqlSession, out this.m_changeNumber, out this.m_changeTime);
		}

		// Token: 0x0600BEB9 RID: 48825 RVA: 0x004D2CA1 File Offset: 0x004D0EA1
		internal SPChangeToken(SPList list)
			: this(list, false)
		{
		}

		// Token: 0x0600BEBA RID: 48826 RVA: 0x004D2CAC File Offset: 0x004D0EAC
		internal SPChangeToken(SPList list, bool earliestFirst)
		{
			this.m_version = 1;
			this.m_scope = SPChangeCollection.CollectionScope.List;
			this.m_scopeGuid = list.ID;
			if (earliestFirst)
			{
				this.GetEarliestChange(list.ParentWeb.Site.SqlSession, out this.m_changeNumber, out this.m_changeTime);
				return;
			}
			this.GetCurrentChange(list.ParentWeb.Site.SqlSession, out this.m_changeNumber, out this.m_changeTime);
		}

		// Token: 0x0600BEBB RID: 48827 RVA: 0x004D2D24 File Offset: 0x004D0F24
		internal SPChangeToken(SPContentDatabase db, bool readOnlyIntent)
		{
			this.m_version = 1;
			this.m_scope = SPChangeCollection.CollectionScope.ContentDB;
			this.m_scopeGuid = db.Id;
			SqlSession sqlSession;
			if (readOnlyIntent)
			{
				sqlSession = db.ReadOnlyIntentSqlSession;
			}
			else
			{
				sqlSession = db.SqlSession;
			}
			this.GetCurrentChange(sqlSession, out this.m_changeNumber, out this.m_changeTime);
		}

		// Token: 0x0600BEBC RID: 48828 RVA: 0x004D2D78 File Offset: 0x004D0F78
		internal SPChangeToken(SPChange change)
		{
			this.m_version = 1;
			this.m_scope = change.Changes.Scope;
			this.m_scopeGuid = change.Changes.ScopeId;
			this.m_changeTime = (DateTime)change.m_row[(int)((UIntPtr)0)];
			this.m_changeNumber = (long)change.m_row[(int)((UIntPtr)1)];
		}

		// Token: 0x1700393E RID: 14654
		// (get) Token: 0x0600BEBD RID: 48829 RVA: 0x004D2DDC File Offset: 0x004D0FDC
		public SPChangeCollection.CollectionScope Scope
		{
			get
			{
				return this.m_scope;
			}
		}

		// Token: 0x1700393F RID: 14655
		// (get) Token: 0x0600BEBE RID: 48830 RVA: 0x004D2DE4 File Offset: 0x004D0FE4
		// (set) Token: 0x0600BEBF RID: 48831 RVA: 0x004D2DEC File Offset: 0x004D0FEC
		public Guid ScopeId
		{
			get
			{
				return this.m_scopeGuid;
			}
			internal set
			{
				this.m_scopeGuid = value;
			}
		}

		// Token: 0x17003940 RID: 14656
		// (get) Token: 0x0600BEC0 RID: 48832 RVA: 0x004D2DF5 File Offset: 0x004D0FF5
		internal DateTime ChangeTime
		{
			get
			{
				return this.m_changeTime;
			}
		}

		// Token: 0x17003941 RID: 14657
		// (get) Token: 0x0600BEC1 RID: 48833 RVA: 0x004D2DFD File Offset: 0x004D0FFD
		internal long ChangeNumber
		{
			get
			{
				return this.m_changeNumber;
			}
		}

		// Token: 0x17003942 RID: 14658
		// (get) Token: 0x0600BEC2 RID: 48834 RVA: 0x004D2E05 File Offset: 0x004D1005
		// (set) Token: 0x0600BEC3 RID: 48835 RVA: 0x004D2E0D File Offset: 0x004D100D
		[ClientCallable]
		internal string StringValue
		{
			get
			{
				return this.ToString();
			}
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(FormatException), ErrorCode = 0, Condition = "Input string for either of the 5 sections in the change token is not in a correct format.\r\n                          This could happen if the first, second, fourth or fifth section doesn't have a string representation for number, or\r\n                          the third section doesn't have a string representation for a CSOM GUID that contains 32 ditigs with 4 dashes {xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx}")]
			[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(InvalidOperationException), ErrorCode = 0, Condition = "The number of semicolon seprated tokens is not 5, or the verion number for the first token value is not 1")]
			[ClientCallableExceptionConstraint(FixedId = "c", ErrorType = typeof(OverflowException), ErrorCode = 0, Condition = "Input string for the first or second section is either too large or too small for a CSOM Int32.\r\n                          Input string for the fourth or fifth section is either too large or too small for a CSOM Int64.")]
			set
			{
				this.ParseChangeToken(value);
			}
		}

		// Token: 0x0600BEC4 RID: 48836 RVA: 0x004D2E18 File Offset: 0x004D1018
		private void ParseChangeToken(string strChangeToken)
		{
			char[] array = new char[] { ';' };
			int num = 0;
			foreach (string text in strChangeToken.Split(array))
			{
				switch (num)
				{
				case 0:
					this.m_version = int.Parse(text, CultureInfo.InvariantCulture);
					break;
				case 1:
					this.m_scope = (SPChangeCollection.CollectionScope)int.Parse(text, CultureInfo.InvariantCulture);
					break;
				case 2:
					this.m_scopeGuid = new Guid(text);
					break;
				case 3:
					this.m_changeTime = new DateTime(long.Parse(text, CultureInfo.InvariantCulture));
					break;
				case 4:
					this.m_changeNumber = long.Parse(text, CultureInfo.InvariantCulture);
					break;
				}
				num++;
			}
			if (num != 5)
			{
				throw new InvalidOperationException();
			}
			if (this.m_version != 1)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600BEC5 RID: 48837 RVA: 0x004D2EF8 File Offset: 0x004D10F8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = this.m_version.ToString(CultureInfo.InvariantCulture);
			array[1] = ";";
			string[] array2 = array;
			int num = 2;
			int scope = (int)this.m_scope;
			array2[num] = scope.ToString(CultureInfo.InvariantCulture);
			array[3] = ";";
			array[4] = this.m_scopeGuid.ToString();
			array[5] = ";";
			array[6] = this.m_changeTime.Ticks.ToString(CultureInfo.InvariantCulture);
			array[7] = ";";
			array[8] = this.m_changeNumber.ToString(CultureInfo.InvariantCulture);
			return string.Concat(array);
		}

		// Token: 0x0600BEC6 RID: 48838 RVA: 0x004D2FA0 File Offset: 0x004D11A0
		public static bool operator ==(SPChangeToken changeToken1, SPChangeToken changeToken2)
		{
			if (changeToken1 == null || changeToken2 == null)
			{
				return changeToken1 == changeToken2;
			}
			return changeToken1.m_version == changeToken2.m_version && changeToken1.m_scope == changeToken2.m_scope && changeToken1.m_scopeGuid == changeToken2.m_scopeGuid && changeToken1.m_changeTime == changeToken2.m_changeTime && changeToken1.m_changeNumber == changeToken2.m_changeNumber;
		}

		// Token: 0x0600BEC7 RID: 48839 RVA: 0x004D300A File Offset: 0x004D120A
		public static bool operator !=(SPChangeToken changeToken1, SPChangeToken changeToken2)
		{
			return !(changeToken1 == changeToken2);
		}

		// Token: 0x0600BEC8 RID: 48840 RVA: 0x004D3018 File Offset: 0x004D1218
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object o)
		{
			SPChangeToken spchangeToken = o as SPChangeToken;
			return !(spchangeToken == null) && this == spchangeToken;
		}

		// Token: 0x0600BEC9 RID: 48841 RVA: 0x004D303E File Offset: 0x004D123E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.m_scopeGuid.GetHashCode();
		}

		// Token: 0x0600BECA RID: 48842 RVA: 0x004D3054 File Offset: 0x004D1254
		private long GetChangeNumberFromTime(SqlSession session, DateTime changeTime)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetChangeToken(new DateTime?(changeTime), null))
			{
				using (SqlDataReader sqlDataReader = session.ExecuteReader(spsqlCommand))
				{
					if (sqlDataReader.Read())
					{
						return sqlDataReader.GetInt64(0);
					}
				}
			}
			return -1L;
		}

		// Token: 0x0600BECB RID: 48843 RVA: 0x004D30D0 File Offset: 0x004D12D0
		private DateTime GetChangeTimeFromNumber(SqlSession session, long changeTime)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetChangeToken(null, new long?(changeTime)))
			{
				using (SqlDataReader sqlDataReader = session.ExecuteReader(spsqlCommand))
				{
					if (sqlDataReader.Read())
					{
						return sqlDataReader.GetDateTime(0);
					}
				}
			}
			return DateTime.MinValue;
		}

		// Token: 0x0600BECC RID: 48844 RVA: 0x004D314C File Offset: 0x004D134C
		private void GetCurrentChange(SqlSession session, out long changeNumber, out DateTime changeTime)
		{
			changeTime = (DateTime)SqlDateTime.MinValue;
			changeNumber = -1L;
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetCurrent())
				{
					using (SqlDataReader sqlDataReader = session.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader.Read())
						{
							changeTime = sqlDataReader.GetDateTime(0);
							changeNumber = sqlDataReader.GetInt64(1);
						}
					}
				}
			}
		}

		// Token: 0x0600BECD RID: 48845 RVA: 0x004D31F8 File Offset: 0x004D13F8
		private void GetEarliestChange(SqlSession session, out long changeNumber, out DateTime changeTime)
		{
			changeTime = (DateTime)SqlDateTime.MinValue;
			changeNumber = -1L;
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetEarliestChange())
				{
					using (SqlDataReader sqlDataReader = session.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader.Read())
						{
							changeNumber = sqlDataReader.GetInt64(0);
							changeTime = sqlDataReader.GetDateTime(1);
						}
					}
				}
			}
		}

		// Token: 0x0600BECE RID: 48846 RVA: 0x004D32A4 File Offset: 0x004D14A4
		internal static SPChangeToken GetSiteTokenFromListToken(SPSite site, SPChangeToken listToken)
		{
			return new SPChangeToken(1, SPChangeCollection.CollectionScope.Site, site.ID, listToken.ChangeNumber, listToken.ChangeTime);
		}

		// Token: 0x0400709B RID: 28827
		internal const int CurrentVersion = 1;

		// Token: 0x0400709C RID: 28828
		private int m_version;

		// Token: 0x0400709D RID: 28829
		private SPChangeCollection.CollectionScope m_scope;

		// Token: 0x0400709E RID: 28830
		private Guid m_scopeGuid;

		// Token: 0x0400709F RID: 28831
		internal static DateTime InvalidChangeTime = DateTime.MinValue;

		// Token: 0x040070A0 RID: 28832
		internal static long InvalidChangeNumber = -1L;

		// Token: 0x040070A1 RID: 28833
		private DateTime m_changeTime;

		// Token: 0x040070A2 RID: 28834
		private long m_changeNumber;
	}
}
