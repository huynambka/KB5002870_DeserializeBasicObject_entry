using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009EB RID: 2539
	internal class SPWebInfoEnumerator : IEnumerator<SPWebInfo>, IDisposable, IEnumerator
	{
		// Token: 0x06006A41 RID: 27201 RVA: 0x00321941 File Offset: 0x0031FB41
		internal SPWebInfoEnumerator(SPWebQuery query)
		{
			this.m_query = query;
			this.m_rgwi = new List<SPWebInfo>();
			this.ResetPosition();
		}

		// Token: 0x06006A42 RID: 27202 RVA: 0x00321961 File Offset: 0x0031FB61
		private bool NeedMore()
		{
			return this.m_iwi >= this.m_rgwi.Count;
		}

		// Token: 0x06006A43 RID: 27203 RVA: 0x0032197C File Offset: 0x0031FB7C
		private void FillBuffer()
		{
			Guid guid;
			Guid guid2;
			if (this.m_rgwi.Count == 0)
			{
				guid = this.m_query.SiteIdStart;
				guid2 = this.m_query.WebIdStart;
			}
			else
			{
				SPWebInfo spwebInfo = this.m_rgwi[this.m_rgwi.Count - 1];
				guid = spwebInfo.SiteId;
				guid2 = spwebInfo.Id;
			}
			this.ClearBuffer();
			this.QueryContentDatabase(this.m_query.ContentDatabase, guid, guid2);
		}

		// Token: 0x06006A44 RID: 27204 RVA: 0x003219F0 File Offset: 0x0031FBF0
		private void QueryContentDatabase(SPContentDatabase db, Guid siteIdStart, Guid webIdStart)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetWebInfo(new Guid?(siteIdStart), new Guid?(webIdStart), new int?(5000)))
			{
				using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(spsqlCommand))
				{
					bool supportsMUIDataInSPWebInfo = db.SupportsMUIDataInSPWebInfo;
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(0);
						Guid guid2 = sqlDataReader.GetGuid(1);
						string @string = sqlDataReader.GetString(2);
						string text = (sqlDataReader.IsDBNull(3) ? string.Empty : sqlDataReader.GetString(3));
						string text2 = (sqlDataReader.IsDBNull(4) ? string.Empty : sqlDataReader.GetString(4));
						uint @int = (uint)sqlDataReader.GetInt32(5);
						Guid guid3 = (sqlDataReader.IsDBNull(6) ? Guid.Empty : sqlDataReader.GetGuid(6));
						DateTime dateTime = sqlDataReader.GetDateTime(7);
						short int2 = sqlDataReader.GetInt16(8);
						int int3 = sqlDataReader.GetInt32(9);
						string text3 = (sqlDataReader.IsDBNull(10) ? string.Empty : sqlDataReader.GetString(10));
						string text4 = (sqlDataReader.IsDBNull(11) ? string.Empty : sqlDataReader.GetString(11));
						short int4 = sqlDataReader.GetInt16(12);
						byte @byte = sqlDataReader.GetByte(13);
						int int5 = sqlDataReader.GetInt32(14);
						Guid guid4 = (sqlDataReader.IsDBNull(15) ? Guid.Empty : sqlDataReader.GetGuid(15));
						bool flag;
						string text5;
						bool flag2;
						if (supportsMUIDataInSPWebInfo)
						{
							flag = sqlDataReader.GetBoolean(16);
							text5 = (sqlDataReader.IsDBNull(17) ? string.Empty : sqlDataReader.GetString(17));
							flag2 = sqlDataReader.GetBoolean(18);
						}
						else
						{
							flag = false;
							text5 = "0000";
							flag2 = false;
						}
						string text6 = string.Empty;
						string text7 = string.Empty;
						string text8 = string.Empty;
						string text9 = string.Empty;
						string text10 = string.Empty;
						string text11 = string.Empty;
						if (db.SupportsThemingInSPWebInfo)
						{
							text6 = (sqlDataReader.IsDBNull(19) ? string.Empty : sqlDataReader.GetString(19));
							text7 = (sqlDataReader.IsDBNull(20) ? string.Empty : sqlDataReader.GetString(20));
							text8 = (sqlDataReader.IsDBNull(21) ? string.Empty : sqlDataReader.GetString(21));
							text9 = (sqlDataReader.IsDBNull(22) ? string.Empty : sqlDataReader.GetString(22));
							text10 = (sqlDataReader.IsDBNull(23) ? string.Empty : sqlDataReader.GetString(23));
							text11 = (sqlDataReader.IsDBNull(24) ? string.Empty : sqlDataReader.GetString(24));
						}
						SPWebInfo spwebInfo = new SPWebInfo(text, @string, guid, @int, text2, int3, int4, "", (int)@byte, int5, text3, text4, guid4, guid2, guid3, dateTime, int2, flag, text5, flag2, text6, text7, text8, text9, text10, text11);
						this.m_rgwi.Add(spwebInfo);
					}
				}
			}
		}

		// Token: 0x06006A45 RID: 27205 RVA: 0x00321CEC File Offset: 0x0031FEEC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void Reset()
		{
			this.ResetPosition();
		}

		// Token: 0x06006A46 RID: 27206 RVA: 0x00321CF4 File Offset: 0x0031FEF4
		private void ClearBuffer()
		{
			this.m_rgwi.Clear();
			this.m_iwi = 0;
		}

		// Token: 0x06006A47 RID: 27207 RVA: 0x00321D08 File Offset: 0x0031FF08
		private void ResetPosition()
		{
			this.ClearBuffer();
		}

		// Token: 0x06006A48 RID: 27208 RVA: 0x00321D10 File Offset: 0x0031FF10
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual bool MoveNext()
		{
			this.m_iwi++;
			if (this.NeedMore())
			{
				this.FillBuffer();
			}
			return !this.NeedMore();
		}

		// Token: 0x17001E26 RID: 7718
		// (get) Token: 0x06006A49 RID: 27209 RVA: 0x00321D37 File Offset: 0x0031FF37
		public virtual SPWebInfo Current
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_rgwi[this.m_iwi];
			}
		}

		// Token: 0x17001E27 RID: 7719
		// (get) Token: 0x06006A4A RID: 27210 RVA: 0x00321D4A File Offset: 0x0031FF4A
		object IEnumerator.Current
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06006A4B RID: 27211 RVA: 0x00321D52 File Offset: 0x0031FF52
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		void IDisposable.Dispose()
		{
		}

		// Token: 0x04003EBF RID: 16063
		private const int CountLimit = 5000;

		// Token: 0x04003EC0 RID: 16064
		private SPWebQuery m_query;

		// Token: 0x04003EC1 RID: 16065
		private List<SPWebInfo> m_rgwi;

		// Token: 0x04003EC2 RID: 16066
		private int m_iwi;

		// Token: 0x020009EC RID: 2540
		private enum WebInfoFields
		{
			// Token: 0x04003EC4 RID: 16068
			Min,
			// Token: 0x04003EC5 RID: 16069
			Id = 0,
			// Token: 0x04003EC6 RID: 16070
			SiteId,
			// Token: 0x04003EC7 RID: 16071
			FullUrl,
			// Token: 0x04003EC8 RID: 16072
			Title,
			// Token: 0x04003EC9 RID: 16073
			Description,
			// Token: 0x04003ECA RID: 16074
			Language,
			// Token: 0x04003ECB RID: 16075
			ParentWebId,
			// Token: 0x04003ECC RID: 16076
			TimeCreated,
			// Token: 0x04003ECD RID: 16077
			DayLastAccessed,
			// Token: 0x04003ECE RID: 16078
			WebTemplate,
			// Token: 0x04003ECF RID: 16079
			MasterUrl,
			// Token: 0x04003ED0 RID: 16080
			CustomMasterUrl,
			// Token: 0x04003ED1 RID: 16081
			ProvisionConfig,
			// Token: 0x04003ED2 RID: 16082
			UIVersion,
			// Token: 0x04003ED3 RID: 16083
			Flags,
			// Token: 0x04003ED4 RID: 16084
			AppInstanceId,
			// Token: 0x04003ED5 RID: 16085
			AllowMUI,
			// Token: 0x04003ED6 RID: 16086
			AlternateMUICultures,
			// Token: 0x04003ED7 RID: 16087
			OverwriteMUICultures,
			// Token: 0x04003ED8 RID: 16088
			ThemeDefinition,
			// Token: 0x04003ED9 RID: 16089
			AlternateCssUrl,
			// Token: 0x04003EDA RID: 16090
			CustomizedCss,
			// Token: 0x04003EDB RID: 16091
			CustomJavaScriptFileUrl,
			// Token: 0x04003EDC RID: 16092
			AlternateHeaderUrl,
			// Token: 0x04003EDD RID: 16093
			SiteLogoUrl,
			// Token: 0x04003EDE RID: 16094
			Max
		}
	}
}
