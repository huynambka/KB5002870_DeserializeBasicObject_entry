using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.MSSITLB;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal abstract class GathererProject
{
	public enum Auth_Type
	{
		Anonymous,
		NTLM,
		Basic
	}

	internal const uint CONTENTSOURCE_TYPE_WEB = 1u;

	internal const uint CONTENTSOURCE_TYPE_TOPICPAGES = 10u;

	private string m_Name;

	private bool m_IsIndex = true;

	private IGatherProjectAdmin m_ProjectObject;

	private IGatherAdmin2 m_GatherAdminObject;

	private IPlugins m_ProjectPlugins;

	private IContentSources m_ContentSources;

	private GathererApplication m_GathererApplication;

	protected bool IsIndex => m_IsIndex;

	protected GathererApplication GathererApplication => m_GathererApplication;

	protected string Name => m_Name;

	protected IPlugins ProjectPlugins
	{
		get
		{
			EnsureComServer();
			return m_ProjectPlugins;
		}
		set
		{
			m_ProjectPlugins = value;
		}
	}

	protected IGatherProjectAdmin ProjectObject
	{
		get
		{
			if (m_ProjectObject != null)
			{
				EnsureComServer();
			}
			if (m_ProjectObject == null)
			{
				if (GathererApplication.ProjectsObject == null)
				{
					return null;
				}
				m_ProjectObject = GathererApplication.ProjectsObject[Name];
			}
			return m_ProjectObject;
		}
		set
		{
			m_ProjectObject = value;
		}
	}

	protected IGatherAdmin2 GatherAdminObject
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected O, but got Unknown
			EnsureComServer();
			if (m_GatherAdminObject == null)
			{
				if (ProjectObject == null)
				{
					return null;
				}
				m_GatherAdminObject = (IGatherAdmin2)ProjectObject.Gather;
			}
			return m_GatherAdminObject;
		}
	}

	protected IContentSources ContentSources
	{
		get
		{
			EnsureComServer();
			if (m_ContentSources == null)
			{
				if (ProjectObject == null)
				{
					return null;
				}
				m_ContentSources = GatherAdminObject.ContentSources;
			}
			return m_ContentSources;
		}
	}

	protected GathererProject(string stringProjectName, GathererApplication gathererApplication)
		: this(stringProjectName, gathererApplication, isIndex: true)
	{
	}

	protected GathererProject(string stringProjectName, GathererApplication gathererApplication, bool isIndex)
	{
		if (stringProjectName == null || stringProjectName.Trim().Length == 0)
		{
			throw new ArgumentNullException("stringProjectName");
		}
		if (gathererApplication == null)
		{
			throw new ArgumentNullException("gathererApplication");
		}
		m_Name = stringProjectName;
		m_GathererApplication = gathererApplication;
		m_IsIndex = isIndex;
	}

	internal virtual void ResetCOMReferences()
	{
		m_ProjectPlugins = null;
		m_ContentSources = null;
		m_GatherAdminObject = null;
		m_ProjectObject = null;
		GathererApplication.ResetCOMReferences();
	}

	internal virtual void Provision()
	{
		ProvisionGathererProject();
		ProjectPlugins = ProjectObject.Plugins;
		ProvisionPlugins();
		ProjectPlugins = ProjectObject.ActivePlugins;
		ProvisionActivePlugins();
		ProvisionExtensions();
		ProvisionProtocols();
	}

	protected void EnsureComServer()
	{
		try
		{
			if (m_ProjectObject == null)
			{
				if (ProjectObject == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.GathererProject_DoesNotExist), new object[2] { Name, GathererApplication.Name }));
				}
				_ = ProjectObject.Name;
			}
			else
			{
				_ = m_ProjectObject.Name;
			}
		}
		catch (COMException ex)
		{
			ULS.SendTraceTag(1684812151u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Refreshing local DCOM interfaces in GathererProject::EnsureComServer.  Exception ErrorCode: {0}, Message: {1}.", ex.ErrorCode, ex.Message);
			ResetCOMReferences();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684812152u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unexpected exception caught in GathererProject::EnsureComServer.  Exception message: {0}.", ex2.Message);
			ResetCOMReferences();
			throw;
		}
	}

	internal virtual void Unprovision()
	{
		if (ProjectObject != null)
		{
			ProjectObject.Stop(-1);
			GathererApplication.IsDirty = true;
		}
	}

	internal virtual void Reset()
	{
		if (IsIndex && ProjectObject != null)
		{
			ProjectObject.Reset();
			GathererApplication.IsDirty = true;
		}
	}

	protected virtual void ProvisionGathererProject()
	{
		if (ProjectObject == null)
		{
			m_ProjectObject = GathererApplication.ProjectsObject.Add(Name, string.Empty);
			GathererApplication.IsDirty = true;
		}
	}

	protected virtual void ProvisionPlugins()
	{
		if (IsIndex)
		{
			EnsurePlugin(GathererApplication.AzurePluginProgId);
			if (!GathererApplication.CloudIndex)
			{
				EnsurePlugin(GathererApplication.ContentPluginProgId);
			}
		}
	}

	protected virtual void ProvisionActivePlugins()
	{
		_ = IsIndex;
	}

	protected virtual void ProvisionExtensions()
	{
	}

	internal virtual void ProvisionContentSources()
	{
	}

	protected virtual void ProvisionProtocols()
	{
	}

	internal void IncrementalCatalogCrawl()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		if (!IsIndex || ContentSources == null)
		{
			return;
		}
		foreach (IContentSource contentSource in ContentSources)
		{
			IContentSource val = contentSource;
			ULS.SendTraceTag(1684812153u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Processing content source '{0}'.", val.ContentSourceName);
			if (val.StartAddresses.Count < 1)
			{
				ULS.SendTraceTag(1684812154u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Content source '{0}' has no start addresses; skipping.", val.ContentSourceName);
			}
			else if (val.Status != 0)
			{
				ULS.SendTraceTag(1684812336u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Content source '{0}' is not idle (status = '{1}'); skipping.", val.ContentSourceName, val.Status);
			}
			else
			{
				val.StartCrawl(1);
			}
		}
	}

	internal void FullCatalogCrawl()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		if (!IsIndex || ContentSources == null)
		{
			return;
		}
		foreach (IContentSource contentSource in ContentSources)
		{
			IContentSource val = contentSource;
			ULS.SendTraceTag(1684812337u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Processing content source '{0}'.", val.ContentSourceName);
			if (val.StartAddresses.Count < 1)
			{
				ULS.SendTraceTag(1684812338u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Content source '{0}' has no start addresses; skipping.", val.ContentSourceName);
			}
			else if (val.Status != 0)
			{
				ULS.SendTraceTag(1684812339u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Content source '{0}' is not idle (status = '{1}').", val.ContentSourceName, val.Status);
				if (val.Status != 1)
				{
					if (val.Status == 8)
					{
						throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.CrawlIsStopping));
					}
					if (val.Status == 6)
					{
						throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.CrawlCannotStartBecauseIncrementalCrawlIsRunning));
					}
					throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.CrawlCannotStart));
				}
				ULS.SendTraceTag(1684812340u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "A full crawl is already going on. Skipping the full crawl request.");
			}
			else
			{
				val.StartCrawl(0);
			}
		}
	}

	internal void StopCatalogCrawl()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (!IsIndex || ContentSources == null)
		{
			return;
		}
		foreach (IContentSource contentSource in ContentSources)
		{
			IContentSource val = contentSource;
			ULS.SendTraceTag(1684812341u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Processing content source '{0}'.", val.ContentSourceName);
			if (val.Status == 0)
			{
				ULS.SendTraceTag(1684812342u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Content source '{0}' is idle; skipping.", val.ContentSourceName);
			}
			else
			{
				val.StopCrawl();
			}
		}
	}

	protected IPlugin2 FindPlugin(string strProgId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (IPlugin2 projectPlugin in ProjectPlugins)
		{
			IPlugin2 val = projectPlugin;
			if (string.Compare(val.ProgId, strProgId, StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				return val;
			}
		}
		return null;
	}

	protected bool EnsurePlugin(string strProgId)
	{
		if (FindPlugin(strProgId) == null)
		{
			ProjectPlugins.Add(strProgId, 0);
			GathererApplication.IsDirty = true;
			return true;
		}
		return false;
	}

	protected IDictionary GetStartAddresses(IContentSource objContentSource)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		Hashtable hashtable = new Hashtable();
		if (objContentSource == null)
		{
			return hashtable;
		}
		foreach (IStartAddress startAddress in objContentSource.StartAddresses)
		{
			IStartAddress val = startAddress;
			hashtable.Add(val.URL, true);
		}
		return hashtable;
	}

	protected IContentSource GetContentSource(string strContentSource)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (ContentSources == null)
		{
			return null;
		}
		foreach (IContentSource contentSource in ContentSources)
		{
			IContentSource val = contentSource;
			if (string.Equals(val.ContentSourceName, strContentSource, StringComparison.InvariantCultureIgnoreCase))
			{
				return val;
			}
		}
		return null;
	}

	protected IContentSource ProvisionContentSource(string strContentSource)
	{
		return ProvisionContentSource(strContentSource, boolFollowDirectories: false);
	}

	protected IContentSource ProvisionContentSource(string strContentSource, bool boolFollowDirectories)
	{
		return ProvisionContentSource(strContentSource, boolFollowDirectories, 0);
	}

	protected IContentSource ProvisionContentSource(string strContentSource, bool boolFollowDirectories, int hostDepth)
	{
		return ProvisionContentSource(strContentSource, boolFollowDirectories, hostDepth, isWssContentSource: false);
	}

	internal IContentSource ProvisionContentSource(string strContentSource, bool boolFollowDirectories, int hostDepth, bool isWssContentSource)
	{
		if (strContentSource == null)
		{
			throw new ArgumentNullException("strContentSource");
		}
		IContentSource val = GetContentSource(strContentSource);
		if (val == null)
		{
			val = ContentSources.Add(1u, 1u, strContentSource, strContentSource, boolFollowDirectories, true, hostDepth, 0u);
		}
		return val;
	}

	protected void UnprovisionStartAdddress(IContentSource objContentSource, string strStartAddress)
	{
		IStartAddresses startAddresses = objContentSource.StartAddresses;
		if (strStartAddress.EndsWith("/"))
		{
			strStartAddress = strStartAddress.TrimEnd('/');
		}
		IStartAddress val = startAddresses[strStartAddress];
		if (val != null)
		{
			ULS.SendTraceTag(1684812343u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search application '{0}': Remove start address '{1}'.", ((SPPersistedObject)GathererApplication.SearchApplication).DisplayName, strStartAddress);
			startAddresses.Remove(strStartAddress);
		}
	}

	protected void ProvisionStartAddress(IContentSource objContentSource, Uri uriSite)
	{
		ProvisionStartAddress(objContentSource, uriSite.Scheme + Uri.SchemeDelimiter + uriSite.Authority, uriSite.Authority);
	}

	protected void ProvisionStartAddress(IContentSource objContentSource, string strUrl, string strAuthority)
	{
		strUrl = strUrl.TrimEnd('/');
		try
		{
			objContentSource.StartAddresses.Add(1u, strUrl);
		}
		catch (COMException ex)
		{
			if (ex.ErrorCode != -2147218174)
			{
				throw;
			}
		}
	}

	protected void UnprovisionContentSource(string strContentSource)
	{
		IContentSource contentSource = GetContentSource(strContentSource);
		if (contentSource != null)
		{
			ContentSources.Remove((int)contentSource.ContentSourceID);
		}
	}

	protected void ProvisionSiteRules(string strProtocol, string strUrl, string strAuthority)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		ISiteRestrictions sites = GatherAdminObject.Sites;
		ISiteRestriction val = sites[strAuthority];
		if (val == null)
		{
			val = sites.Add(strAuthority, true);
		}
		string text = strProtocol + Uri.SchemeDelimiter + strAuthority + "*";
		ISitePath2 val2 = (ISitePath2)val.Paths[text];
		if (val2 == null)
		{
			val2 = (ISitePath2)val.Paths.Add(text, true);
		}
	}
}
