using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Search.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint
{
	// Token: 0x02001624 RID: 5668
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSearchResultCollection : SPBaseCollection
	{
		// Token: 0x0600E6F6 RID: 59126 RVA: 0x005A9B3F File Offset: 0x005A7D3F
		static SPSearchResultCollection()
		{
			SPSearchResultCollection.InitMethodInfo();
		}

		// Token: 0x0600E6F7 RID: 59127 RVA: 0x005A9B70 File Offset: 0x005A7D70
		internal static void InitMethodInfo()
		{
			if (SPSearchResultCollection.s_mQueryMethod != null)
			{
				return;
			}
			SPSearchResultCollection.s_QueryBindStatus = "Initializing...";
			Type type = null;
			try
			{
				Assembly assembly = Assembly.Load(SPSearchResultCollection.c_QueryAssemblyName);
				if (assembly != null)
				{
					type = assembly.GetType(SPSearchResultCollection.c_QueryTypeName);
				}
				if (type != null)
				{
					SPSearchResultCollection.s_mQueryMethod = type.GetMethod("ExecuteQuery", BindingFlags.Static | BindingFlags.NonPublic);
				}
				if (SPSearchResultCollection.s_mQueryMethod != null)
				{
					SPSearchResultCollection.s_QueryBindStatus = "Success, Used default";
				}
			}
			catch (Exception ex)
			{
				SPSearchResultCollection.s_QueryBindStatus += ex.ToString();
			}
			if (SPSearchResultCollection.s_mQueryMethod == null)
			{
				SPSearchResultCollection.s_QueryBindStatus += "Initializing from registry...";
				try
				{
					string text = null;
					using (SecurityContext.RevertToSelf())
					{
						using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.SharePointConfigurationKeyName))
						{
							if (registryKey != null)
							{
								text = (string)registryKey.GetValue("SearchAssembly");
							}
						}
					}
					if (text != null)
					{
						Assembly assembly = Assembly.Load(text);
						if (assembly != null)
						{
							type = assembly.GetType(SPSearchResultCollection.c_QueryTypeName);
						}
						if (type != null)
						{
							SPSearchResultCollection.s_mQueryMethod = type.GetMethod("ExecuteQuery");
						}
					}
					if (SPSearchResultCollection.s_mQueryMethod != null)
					{
						SPSearchResultCollection.s_QueryBindStatus = "Success, Used RegKey";
					}
					else
					{
						SPSearchResultCollection.s_QueryBindStatus += "Failed to load Search Assembly";
					}
				}
				catch (Exception ex2)
				{
					SPSearchResultCollection.s_QueryBindStatus += ex2.ToString();
				}
			}
		}

		// Token: 0x0600E6F8 RID: 59128 RVA: 0x005A9D2C File Offset: 0x005A7F2C
		internal SPSearchResultCollection(SPWeb web, string strSearchTerm, SPSiteSearchScope scope, uint nRowLimit, SPSearchResultCollectionPosition posPaging)
		{
			SPSearchResultCollection.InitMethodInfo();
			if (SPSearchResultCollection.s_mQueryMethod == null)
			{
				return;
			}
			this.m_web = web;
			int num = 1;
			int num2 = 0;
			int num3 = 0;
			if (posPaging != null)
			{
				num = SPSearchResultCollection.GetRow(posPaging.ToString());
				if (strSearchTerm == null || strSearchTerm.Length == 0)
				{
					strSearchTerm = SPSearchResultCollection.GetQuery(posPaging.ToString());
				}
			}
			string text = string.Empty;
			if (!string.IsNullOrEmpty(strSearchTerm))
			{
				string[] array = new string[] { web.Url, strSearchTerm };
				text = string.Format(CultureInfo.InvariantCulture, "site:\"{0}\" {1}", array);
			}
			this.m_result = new ArrayList();
			try
			{
				if (null == web.Site.SearchServiceInstance)
				{
					return;
				}
				object[] array2 = new object[8];
				array2[0] = text;
				array2[1] = SPSearchResultCollection.c_Scope;
				array2[2] = SPSearchResultCollection.c_Properties;
				SPSearchServiceInstance spsearchServiceInstance = web.Site.SearchServiceInstance as SPSearchServiceInstance;
				array2[3] = ((spsearchServiceInstance == null) ? web.Site.SearchServiceInstance.Server.Address : spsearchServiceInstance.ApplicationName);
				array2[4] = num;
				array2[5] = (int)nRowLimit;
				array2[6] = 0;
				array2[7] = 0;
				object obj = SPSearchResultCollection.s_mQueryMethod.Invoke(null, array2);
				num2 = (int)array2[6];
				num3 = (int)array2[7];
				if (this.m_cTotal == 0)
				{
					this.m_cTotal = num3;
				}
				IDataReader dataReader = (IDataReader)obj;
				while (dataReader.Read())
				{
					string text2 = null;
					string text3 = null;
					string text4 = null;
					DateTime dateTime = DateTime.Now;
					int num4 = 0;
					bool flag = false;
					for (int i = 0; i < dataReader.FieldCount; i++)
					{
						try
						{
							string name = dataReader.GetName(i);
							if (string.Compare(name, "Title", StringComparison.OrdinalIgnoreCase) == 0)
							{
								text2 = Convert.ToString(dataReader.GetString(i), CultureInfo.InvariantCulture);
								if (!string.IsNullOrEmpty(text2))
								{
									flag = true;
								}
							}
							else if (string.Compare(name, "Author", StringComparison.OrdinalIgnoreCase) == 0)
							{
								text4 = Convert.ToString(dataReader.GetString(i), CultureInfo.InvariantCulture);
								if (!string.IsNullOrEmpty(text4))
								{
									flag = true;
								}
							}
							else if (string.Compare(name, "Path", StringComparison.OrdinalIgnoreCase) == 0)
							{
								text3 = Convert.ToString(dataReader.GetString(i), CultureInfo.InvariantCulture);
								if (string.IsNullOrEmpty(text3))
								{
									flag = true;
								}
							}
							else if (string.Compare(name, "Write", StringComparison.OrdinalIgnoreCase) == 0)
							{
								dateTime = (DateTime)dataReader.GetValue(i);
								if (dateTime < DateTime.MinValue || dateTime > DateTime.MaxValue)
								{
									dateTime = DateTime.Now;
								}
							}
							else if (string.Compare(name, "Size", StringComparison.OrdinalIgnoreCase) == 0)
							{
								num4 = (int)((long)dataReader.GetValue(i));
							}
						}
						catch (Exception ex)
						{
							SPSearchResultCollection.s_LastUnexpected = ex.ToString();
						}
					}
					if (flag)
					{
						string text5;
						string text6;
						bool flag2;
						this.GetListDetails(text3, out text5, out text6, out flag2);
						if (scope == SPSiteSearchScope.Documents == flag2)
						{
							SPSearchResult spsearchResult = new SPSearchResult(text2, text3, text5, text6, text4, null, dateTime, num4);
							this.m_result.Add(spsearchResult);
						}
					}
				}
			}
			catch (Exception ex2)
			{
				SPSearchResultCollection.s_LastUnexpected = ex2.ToString();
			}
			this.m_cRows = this.m_result.Count;
			if (num + num2 <= num3)
			{
				this.m_strPagingInfo = SPSearchResultCollection.SetData(num + num2, strSearchTerm);
			}
		}

		// Token: 0x0600E6F9 RID: 59129 RVA: 0x005AA0BC File Offset: 0x005A82BC
		private bool GetListDetails(string strItemUrl, out string strTitle, out string strIconUrl, out bool bDocLib)
		{
			string text = null;
			try
			{
				strItemUrl = this.m_web.GetServerRelativeUrlFromUrl(strItemUrl);
				foreach (string text2 in this.ListRootUrls)
				{
					if (string.Compare(strItemUrl, 0, text2, 0, text2.Length, StringComparison.OrdinalIgnoreCase) == 0)
					{
						text = text2;
						break;
					}
				}
			}
			catch (ArgumentException)
			{
				text = null;
			}
			SPList splist = null;
			if (text != null)
			{
				splist = (SPList)this.ListsInWeb[text];
			}
			if (splist == null)
			{
				strTitle = null;
				strIconUrl = null;
				bDocLib = false;
				return false;
			}
			strTitle = splist.Title;
			strIconUrl = splist.ImageUrl;
			bDocLib = splist.BaseType == SPBaseType.DocumentLibrary;
			return true;
		}

		// Token: 0x1700468C RID: 18060
		// (get) Token: 0x0600E6FA RID: 59130 RVA: 0x005AA168 File Offset: 0x005A8368
		private string[] ListRootUrls
		{
			get
			{
				if (this.m_rgurls == null)
				{
					SPListCollection lists = this.m_web.Lists;
					lists.IncludeRootFolder = true;
					this.m_rgurls = new string[lists.Count];
					for (int i = 0; i < lists.Count; i++)
					{
						SPList splist = lists[i];
						string text = splist.RootFolderUrl + '/';
						this.m_rgurls[i] = text;
						this.ListsInWeb[text] = splist;
					}
				}
				return this.m_rgurls;
			}
		}

		// Token: 0x1700468D RID: 18061
		// (get) Token: 0x0600E6FB RID: 59131 RVA: 0x005AA1E9 File Offset: 0x005A83E9
		private Hashtable ListsInWeb
		{
			get
			{
				if (this.m_htLists == null)
				{
					this.m_htLists = new Hashtable();
				}
				return this.m_htLists;
			}
		}

		// Token: 0x0600E6FC RID: 59132 RVA: 0x005AA204 File Offset: 0x005A8404
		private static int GetRow(string strData)
		{
			if (strData == null || strData.Length == 0)
			{
				return 1;
			}
			try
			{
				string text = strData.Substring(0, 10);
				return int.Parse(text);
			}
			catch (Exception ex)
			{
				SPSearchResultCollection.s_LastUnexpected = ex.ToString();
			}
			return 1;
		}

		// Token: 0x0600E6FD RID: 59133 RVA: 0x005AA254 File Offset: 0x005A8454
		public static string GetQuery(string strData)
		{
			if (strData == null || strData.Length == 0)
			{
				return string.Empty;
			}
			try
			{
				return strData.Substring(10, strData.Length - 10);
			}
			catch (Exception ex)
			{
				SPSearchResultCollection.s_LastUnexpected = ex.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0600E6FE RID: 59134 RVA: 0x005AA2B0 File Offset: 0x005A84B0
		private static string SetData(int iRow, string strQuery)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Convert.ToString(iRow, CultureInfo.InvariantCulture));
			int num = 10 - stringBuilder.Length;
			for (int i = 0; i < num; i++)
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(strQuery);
			return stringBuilder.ToString();
		}

		// Token: 0x1700468E RID: 18062
		// (get) Token: 0x0600E6FF RID: 59135 RVA: 0x005AA302 File Offset: 0x005A8502
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_cRows;
			}
		}

		// Token: 0x1700468F RID: 18063
		public SPSearchResult this[int index]
		{
			get
			{
				return (SPSearchResult)this.m_result[index];
			}
		}

		// Token: 0x17004690 RID: 18064
		// (get) Token: 0x0600E701 RID: 59137 RVA: 0x005AA31D File Offset: 0x005A851D
		public SPSearchResultCollectionPosition NextPagePosition
		{
			get
			{
				if (this.m_pagePosition == null && this.m_strPagingInfo != null)
				{
					this.m_pagePosition = new SPSearchResultCollectionPosition(this.m_strPagingInfo);
				}
				return this.m_pagePosition;
			}
		}

		// Token: 0x0600E702 RID: 59138 RVA: 0x005AA346 File Offset: 0x005A8546
		internal int TotalResults()
		{
			return this.m_cTotal;
		}

		// Token: 0x17004691 RID: 18065
		// (get) Token: 0x0600E703 RID: 59139 RVA: 0x005AA34E File Offset: 0x005A854E
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600E704 RID: 59140 RVA: 0x005AA351 File Offset: 0x005A8551
		internal override void Undirty()
		{
		}

		// Token: 0x0600E705 RID: 59141 RVA: 0x005AA353 File Offset: 0x005A8553
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x04009131 RID: 37169
		private const string c_Title = "Title";

		// Token: 0x04009132 RID: 37170
		private const string c_Author = "Author";

		// Token: 0x04009133 RID: 37171
		private const string c_Size = "Size";

		// Token: 0x04009134 RID: 37172
		private const string c_Url = "Path";

		// Token: 0x04009135 RID: 37173
		private const string c_Date = "Write";

		// Token: 0x04009136 RID: 37174
		private const int c_RowFieldLength = 10;

		// Token: 0x04009137 RID: 37175
		private const string c_QueryMethodName = "ExecuteQuery";

		// Token: 0x04009138 RID: 37176
		private const string c_QueryStringFormat = "site:\"{0}\" {1}";

		// Token: 0x04009139 RID: 37177
		private static string c_Scope = "Scope";

		// Token: 0x0400913A RID: 37178
		private static string c_Properties = "Properties";

		// Token: 0x0400913B RID: 37179
		private static MethodInfo s_mQueryMethod;

		// Token: 0x0400913C RID: 37180
		private static string c_QueryAssemblyName = "Microsoft.SharePoint.Search, Version=12.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

		// Token: 0x0400913D RID: 37181
		private static string c_QueryTypeName = "Microsoft.SharePoint.Search.WebControls.SimpleSearchQuery";

		// Token: 0x0400913E RID: 37182
		private static string s_QueryBindStatus;

		// Token: 0x0400913F RID: 37183
		private static string s_LastUnexpected;

		// Token: 0x04009140 RID: 37184
		private ArrayList m_result;

		// Token: 0x04009141 RID: 37185
		private SPSearchResultCollectionPosition m_pagePosition;

		// Token: 0x04009142 RID: 37186
		private string m_strPagingInfo;

		// Token: 0x04009143 RID: 37187
		private int m_cRows;

		// Token: 0x04009144 RID: 37188
		private int m_cTotal;

		// Token: 0x04009145 RID: 37189
		private SPWeb m_web;

		// Token: 0x04009146 RID: 37190
		private string[] m_rgurls;

		// Token: 0x04009147 RID: 37191
		private Hashtable m_htLists;
	}
}
