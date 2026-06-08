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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPSearchResultCollection : SPBaseCollection
{
	private const string c_Title = "Title";

	private const string c_Author = "Author";

	private const string c_Size = "Size";

	private const string c_Url = "Path";

	private const string c_Date = "Write";

	private const int c_RowFieldLength = 10;

	private const string c_QueryMethodName = "ExecuteQuery";

	private const string c_QueryStringFormat = "site:\"{0}\" {1}";

	private static string c_Scope;

	private static string c_Properties;

	private static MethodInfo s_mQueryMethod;

	private static string c_QueryAssemblyName;

	private static string c_QueryTypeName;

	private static string s_QueryBindStatus;

	private static string s_LastUnexpected;

	private ArrayList m_result;

	private SPSearchResultCollectionPosition m_pagePosition;

	private string m_strPagingInfo;

	private int m_cRows;

	private int m_cTotal;

	private SPWeb m_web;

	private string[] m_rgurls;

	private Hashtable m_htLists;

	private string[] ListRootUrls
	{
		get
		{
			if (m_rgurls == null)
			{
				SPListCollection lists = m_web.Lists;
				lists.IncludeRootFolder = true;
				m_rgurls = new string[lists.Count];
				for (int i = 0; i < lists.Count; i++)
				{
					SPList sPList = lists[i];
					string text = sPList.RootFolderUrl + '/';
					m_rgurls[i] = text;
					ListsInWeb[text] = sPList;
				}
			}
			return m_rgurls;
		}
	}

	private Hashtable ListsInWeb
	{
		get
		{
			if (m_htLists == null)
			{
				m_htLists = new Hashtable();
			}
			return m_htLists;
		}
	}

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_cRows;
		}
	}

	public SPSearchResult this[int index] => (SPSearchResult)m_result[index];

	public SPSearchResultCollectionPosition NextPagePosition
	{
		get
		{
			if (m_pagePosition == null && m_strPagingInfo != null)
			{
				m_pagePosition = new SPSearchResultCollectionPosition(m_strPagingInfo);
			}
			return m_pagePosition;
		}
	}

	internal override bool IsDirty => false;

	static SPSearchResultCollection()
	{
		c_Scope = "Scope";
		c_Properties = "Properties";
		c_QueryAssemblyName = "Microsoft.SharePoint.Search, Version=12.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
		c_QueryTypeName = "Microsoft.SharePoint.Search.WebControls.SimpleSearchQuery";
		InitMethodInfo();
	}

	internal static void InitMethodInfo()
	{
		if (s_mQueryMethod != null)
		{
			return;
		}
		s_QueryBindStatus = "Initializing...";
		Assembly assembly = null;
		Type type = null;
		try
		{
			assembly = Assembly.Load(c_QueryAssemblyName);
			if (assembly != null)
			{
				type = assembly.GetType(c_QueryTypeName);
			}
			if (type != null)
			{
				s_mQueryMethod = type.GetMethod("ExecuteQuery", BindingFlags.Static | BindingFlags.NonPublic);
			}
			if (s_mQueryMethod != null)
			{
				s_QueryBindStatus = "Success, Used default";
			}
		}
		catch (Exception ex)
		{
			s_QueryBindStatus += ex.ToString();
		}
		if (!(s_mQueryMethod == null))
		{
			return;
		}
		s_QueryBindStatus += "Initializing from registry...";
		try
		{
			string text = null;
			using (SecurityContext.RevertToSelf())
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.SharePointConfigurationKeyName);
				if (registryKey != null)
				{
					text = (string)registryKey.GetValue("SearchAssembly");
				}
			}
			if (text != null)
			{
				assembly = Assembly.Load(text);
				if (assembly != null)
				{
					type = assembly.GetType(c_QueryTypeName);
				}
				if (type != null)
				{
					s_mQueryMethod = type.GetMethod("ExecuteQuery");
				}
			}
			if (s_mQueryMethod != null)
			{
				s_QueryBindStatus = "Success, Used RegKey";
			}
			else
			{
				s_QueryBindStatus += "Failed to load Search Assembly";
			}
		}
		catch (Exception ex2)
		{
			s_QueryBindStatus += ex2.ToString();
		}
	}

	internal SPSearchResultCollection(SPWeb web, string strSearchTerm, SPSiteSearchScope scope, uint nRowLimit, SPSearchResultCollectionPosition posPaging)
	{
		InitMethodInfo();
		if (s_mQueryMethod == null)
		{
			return;
		}
		m_web = web;
		int num = 1;
		int num2 = 0;
		int num3 = 0;
		if (posPaging != null)
		{
			num = GetRow(posPaging.ToString());
			if (strSearchTerm == null || strSearchTerm.Length == 0)
			{
				strSearchTerm = GetQuery(posPaging.ToString());
			}
		}
		string text = string.Empty;
		if (!string.IsNullOrEmpty(strSearchTerm))
		{
			string[] args = new string[2] { web.Url, strSearchTerm };
			text = string.Format(CultureInfo.InvariantCulture, "site:\"{0}\" {1}", args);
		}
		m_result = new ArrayList();
		try
		{
			if (null == web.Site.SearchServiceInstance)
			{
				return;
			}
			object[] array = new object[8] { text, c_Scope, c_Properties, null, null, null, null, null };
			SPServiceInstance searchServiceInstance = web.Site.SearchServiceInstance;
			SPSearchServiceInstance val = (SPSearchServiceInstance)(object)((searchServiceInstance is SPSearchServiceInstance) ? searchServiceInstance : null);
			array[3] = (((SPPersistedObject)(object)val == null) ? web.Site.SearchServiceInstance.Server.Address : val.ApplicationName);
			array[4] = num;
			array[5] = (int)nRowLimit;
			array[6] = 0;
			array[7] = 0;
			object obj = s_mQueryMethod.Invoke(null, array);
			num2 = (int)array[6];
			num3 = (int)array[7];
			if (m_cTotal == 0)
			{
				m_cTotal = num3;
			}
			IDataReader dataReader = (IDataReader)obj;
			while (dataReader.Read())
			{
				string text2 = null;
				string text3 = null;
				string text4 = null;
				DateTime dateTime = DateTime.Now;
				int cbSize = 0;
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
							cbSize = (int)(long)dataReader.GetValue(i);
						}
					}
					catch (Exception ex)
					{
						s_LastUnexpected = ex.ToString();
					}
				}
				if (flag)
				{
					GetListDetails(text3, out var strTitle, out var strIconUrl, out var bDocLib);
					if (scope == SPSiteSearchScope.Documents == bDocLib)
					{
						SPSearchResult value = new SPSearchResult(text2, text3, strTitle, strIconUrl, text4, null, dateTime, cbSize);
						m_result.Add(value);
					}
				}
			}
		}
		catch (Exception ex2)
		{
			s_LastUnexpected = ex2.ToString();
		}
		m_cRows = m_result.Count;
		if (num + num2 <= num3)
		{
			m_strPagingInfo = SetData(num + num2, strSearchTerm);
		}
	}

	private bool GetListDetails(string strItemUrl, out string strTitle, out string strIconUrl, out bool bDocLib)
	{
		string text = null;
		try
		{
			strItemUrl = m_web.GetServerRelativeUrlFromUrl(strItemUrl);
			string[] listRootUrls = ListRootUrls;
			foreach (string text2 in listRootUrls)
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
		SPList sPList = null;
		if (text != null)
		{
			sPList = (SPList)ListsInWeb[text];
		}
		if (sPList == null)
		{
			strTitle = null;
			strIconUrl = null;
			bDocLib = false;
			return false;
		}
		strTitle = sPList.Title;
		strIconUrl = sPList.ImageUrl;
		bDocLib = sPList.BaseType == SPBaseType.DocumentLibrary;
		return true;
	}

	private static int GetRow(string strData)
	{
		if (strData == null || strData.Length == 0)
		{
			return 1;
		}
		try
		{
			string s = strData.Substring(0, 10);
			return int.Parse(s);
		}
		catch (Exception ex)
		{
			s_LastUnexpected = ex.ToString();
		}
		return 1;
	}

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
			s_LastUnexpected = ex.ToString();
		}
		return string.Empty;
	}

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

	internal int TotalResults()
	{
		return m_cTotal;
	}

	internal override void Undirty()
	{
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}
}
