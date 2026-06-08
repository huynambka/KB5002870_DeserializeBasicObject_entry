using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.SearchAndProcess;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SearchAndProcessItem
{
	private string m_strSearchApp;

	private string m_strClassName;

	private string m_strAssemblyName;

	private string[] m_rgstrArgs;

	private string m_strDisplayName;

	private string m_strUsers;

	private short m_sResultsRequested = short.MaxValue;

	public string SearchApplication
	{
		get
		{
			return m_strSearchApp;
		}
		set
		{
			m_strSearchApp = value;
		}
	}

	public string ClassName
	{
		get
		{
			return m_strClassName;
		}
		set
		{
			m_strClassName = value;
		}
	}

	public string AssemblyName
	{
		get
		{
			return m_strAssemblyName;
		}
		set
		{
			m_strAssemblyName = value;
		}
	}

	public string[] MethodArgs
	{
		get
		{
			return m_rgstrArgs;
		}
		set
		{
			m_rgstrArgs = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return m_strDisplayName;
		}
		set
		{
			m_strDisplayName = value;
		}
	}

	public string UsersToNotify
	{
		get
		{
			return m_strUsers;
		}
		set
		{
			m_strUsers = value;
		}
	}

	public short ResultsRequested
	{
		get
		{
			return m_sResultsRequested;
		}
		set
		{
			m_sResultsRequested = value;
		}
	}

	public string ContextualScopeUrl { get; set; }

	public string KeywordQuery { get; set; }

	public static string GetAssemblyName()
	{
		return Utility.PolicyAssemblyFullyQualifiedName;
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public Guid Add(SPWeb web, DateTime schedule, Guid gParentId, int nItemId, bool fRememberWebId, Guid gItemUniqueId, Guid gBatchId, int nUserId)
	{
		if (!FHaveRequiredArgs() || web == null || gParentId == Guid.Empty)
		{
			throw new ArgumentException(Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_MissingProps));
		}
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(SearchAndProcessItem));
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		xmlSerializer.Serialize(stringWriter, this);
		SPSite site = web.Site;
		string text = stringWriter.ToString();
		stringWriter.Dispose();
		return site.AddWorkItem(Guid.NewGuid(), schedule, SearchAndProcessWIJD.SearchAndProcessWIType, web.ID, gParentId, nItemId, fRememberWebId, gItemUniqueId, gBatchId, nUserId, (byte[])null, text, Guid.Empty);
	}

	public static SearchAndProcessItem Deserialize(string strSerialization)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(SearchAndProcessItem));
		StringReader stringReader = new StringReader(strSerialization);
		SearchAndProcessItem result = (SearchAndProcessItem)xmlSerializer.Deserialize(stringReader);
		stringReader.Dispose();
		return result;
	}

	private bool FHaveRequiredArgs()
	{
		if (ClassName != null && AssemblyName != null && KeywordQuery != null)
		{
			return SearchApplication != null;
		}
		return false;
	}

	public static void RegisterSearchEngine(string strName, string strAssembly, string strClass, SPWebApplication webApplication)
	{
		SearchAndProcessUtilities.RegisterSearchEngine(strName, strAssembly, strClass, webApplication);
	}

	public static void UnregisterSearchEngine(SPWebApplication webApplication)
	{
		SearchAndProcessUtilities.UnregisterSearchEngine(webApplication);
	}

	public SearchAndProcessItem()
	{
	}

	public SearchAndProcessItem(string strKeywordQuery, string strSearchApp, string strAssemblyName, string strClassName)
	{
		KeywordQuery = strKeywordQuery;
		SearchApplication = strSearchApp;
		AssemblyName = strAssemblyName;
		ClassName = strClassName;
	}
}
