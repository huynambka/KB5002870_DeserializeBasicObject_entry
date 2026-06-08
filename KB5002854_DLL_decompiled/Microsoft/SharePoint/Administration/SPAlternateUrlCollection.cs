using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("9920F486-2FF4-4d10-9532-E01979826585")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPAlternateUrlCollection : SPPersistedObject, ICollection<SPAlternateUrl>, IEnumerable<SPAlternateUrl>, IEnumerable, IBackupRestore
{
	internal const string AlternateAccessMappingTaskID = "WSSAlternateAccessMapping";

	[Persisted]
	private List<SPAlternateUrl> m_Urls;

	[Persisted]
	private Dictionary<SPUrlZone, SPAlternateUrl> m_ResponseUrls;

	[Persisted]
	private Dictionary<SPUrlZone, SPAlternateUrl> m_RedirectUrls;

	public int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_Urls.Count;
		}
	}

	public bool IsReadOnly
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	public SPAlternateUrl this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			SPAlternateUrl sPAlternateUrl = m_Urls[index];
			sPAlternateUrl.SetCollection(this);
			return sPAlternateUrl;
		}
	}

	public SPAlternateUrl this[string incomingUrl] => this[new Uri(incomingUrl)];

	public SPAlternateUrl this[Uri requestUri]
	{
		get
		{
			Uri obj = SPAlternateUrl.Canonicalize(requestUri);
			foreach (SPAlternateUrl url in m_Urls)
			{
				if (url.Uri.Equals(obj))
				{
					url.SetCollection(this);
					return url;
				}
			}
			return null;
		}
	}

	public override string TypeName => SPResource.GetString("AlternateUrlCollectionTypeName");

	public override string DisplayName
	{
		get
		{
			if (string.IsNullOrEmpty(base.DisplayName))
			{
				return SPResource.GetString("UnnamedObject");
			}
			return base.DisplayName;
		}
	}

	internal int ResponseUrlCount => m_ResponseUrls.Count;

	internal string Xml => GetXmlInternal(includeRootElement: true);

	public ulong DiskSizeRequired => 0uL;

	public bool CanSelectForBackup
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool CanRenameOnRestore => false;

	public bool CanSelectForRestore
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public SPAlternateUrlCollection()
	{
	}

	public SPAlternateUrlCollection(string name, SPFarm farm)
		: base(name, farm)
	{
		m_Urls = new List<SPAlternateUrl>();
		m_ResponseUrls = new Dictionary<SPUrlZone, SPAlternateUrl>();
		m_RedirectUrls = new Dictionary<SPUrlZone, SPAlternateUrl>();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Add(SPAlternateUrl alternateUrl)
	{
		Add(alternateUrl, fUpdate: true, throwIfExists: true);
	}

	public void Ensure(SPAlternateUrl alternateUrl)
	{
		Add(alternateUrl, fUpdate: true, throwIfExists: false);
	}

	public void Delete(int index)
	{
		Delete(index, update: true);
	}

	public void Delete(string incomingUrl)
	{
		Delete(incomingUrl, update: true, throwIfNotFound: true);
	}

	private void EnsureRedirectUrls()
	{
		if (m_RedirectUrls == null)
		{
			m_RedirectUrls = new Dictionary<SPUrlZone, SPAlternateUrl>();
		}
	}

	internal SPAlternateUrl GetRedirectUrl(SPUrlZone zone)
	{
		SPAlternateUrl value = null;
		EnsureRedirectUrls();
		m_RedirectUrls.TryGetValue(zone, out value);
		return value;
	}

	public void SetRedirectUrl(SPAlternateUrl url)
	{
		EnsureRedirectUrls();
		m_RedirectUrls[url.UrlZone] = url;
	}

	public void UnsetRedirectUrl(SPUrlZone zone)
	{
		EnsureRedirectUrls();
		if (m_RedirectUrls.TryGetValue(zone, out var _))
		{
			m_RedirectUrls.Remove(zone);
		}
	}

	internal void CopyRedirectUrls(SPAlternateUrlCollection from)
	{
		EnsureRedirectUrls();
		if (from.m_RedirectUrls == null)
		{
			return;
		}
		foreach (SPUrlZone key in from.m_RedirectUrls.Keys)
		{
			m_RedirectUrls[key] = from.m_RedirectUrls[key];
		}
	}

	public SPAlternateUrl GetResponseUrl(SPUrlZone zone)
	{
		return GetResponseUrl(zone, withFallback: true);
	}

	public SPAlternateUrl GetResponseUrl(SPUrlZone zone, bool withFallback)
	{
		SPAlternateUrl value = null;
		if (!m_ResponseUrls.TryGetValue(zone, out value) && withFallback)
		{
			m_ResponseUrls.TryGetValue(SPUrlZone.Default, out value);
		}
		return value;
	}

	public void SetResponseUrl(SPAlternateUrl url)
	{
		SPAlternateUrl value = null;
		if (m_ResponseUrls.TryGetValue(url.UrlZone, out value))
		{
			Delete(value.IncomingUrl, update: false, throwIfNotFound: false);
		}
		if (Contains(url))
		{
			Delete(url.IncomingUrl, update: false, throwIfNotFound: false);
		}
		url.SetCollection(this);
		m_ResponseUrls[url.UrlZone] = url;
		Add(url, fUpdate: false, throwIfExists: false);
	}

	public void UnsetResponseUrl(SPUrlZone zone)
	{
		if (m_ResponseUrls.TryGetValue(zone, out var value))
		{
			m_ResponseUrls.Remove(zone);
			m_Urls.Remove(value);
			ULSEvent.eventULS5764.Send(SPResource.GetString("AlternateAccessMappingAttemptDelete", value.IncomingUrl, Name, Environment.UserDomainName + "\\" + Environment.UserName, zone.ToString()));
		}
	}

	protected override void Validate()
	{
		base.Validate();
		if (base.WasCreated && !m_ResponseUrls.ContainsKey(SPUrlZone.Default))
		{
			throw new ArgumentException(SPResource.GetString("DefaultOutgoingZoneUrlNotSpecified"));
		}
	}

	private bool DeletingLastUrl()
	{
		if (base.WasCreated && m_ResponseUrls.Values.Count == 0)
		{
			return true;
		}
		return false;
	}

	private void UpdateAlternateAccessMappingInContent()
	{
		SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(SPFarm.Local);
		foreach (SPWebService item in sPWebServiceCollection)
		{
			foreach (SPWebApplication webApplication in item.WebApplications)
			{
				if (!(webApplication.AlternateUrls.Id == base.Id))
				{
					continue;
				}
				foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
				{
					contentDatabase.UpdateAlternateAccessMapping(this);
				}
			}
		}
	}

	internal string GetXmlInternal(bool includeRootElement)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter w = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
		xmlTextWriter.Formatting = Formatting.Indented;
		WriteXml(xmlTextWriter, includeRootElement);
		return stringBuilder.ToString();
	}

	internal void WriteXml(XmlTextWriter writer, bool includeRootElement)
	{
		if (includeRootElement)
		{
			writer.WriteStartElement("AlternateDomains");
		}
		else
		{
			writer.WriteStartElement("Collection");
		}
		writer.WriteAttributeString("Count", Count.ToString(CultureInfo.InvariantCulture));
		writer.WriteAttributeString("Name", Name);
		using (IEnumerator<SPAlternateUrl> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPAlternateUrl current = enumerator.Current;
				writer.WriteStartElement("AlternateDomain");
				writer.WriteElementString("IncomingUrl", current.IncomingUrl);
				writer.WriteElementString("UrlZone", current.UrlZone.ToString());
				if (GetResponseUrl(current.UrlZone) != null)
				{
					writer.WriteElementString("MappedUrl", GetResponseUrl(current.UrlZone).IncomingUrl);
				}
				else
				{
					writer.WriteStartElement("MappedUrl");
					writer.WriteEndElement();
				}
				if (GetRedirectUrl(current.UrlZone) != null)
				{
					writer.WriteElementString("RedirectUrl", GetRedirectUrl(current.UrlZone).IncomingUrl);
				}
				else
				{
					writer.WriteStartElement("RedirectUrl");
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
		}
		writer.WriteEndElement();
	}

	internal bool HasMissingUrl(string xml)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		XmlNodeList xmlNodeList = documentElement.SelectNodes("//AlternateDomain/MappedUrl");
		foreach (XmlNode item in xmlNodeList)
		{
			Uri uri = new Uri(item.InnerText);
			Uri obj = SPAlternateUrl.Canonicalize(uri);
			bool flag = false;
			foreach (SPUrlZone key in m_ResponseUrls.Keys)
			{
				if (m_ResponseUrls[key].Uri.Equals(obj))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return true;
			}
		}
		return false;
	}

	public override void Update()
	{
		EnsureRedirectUrls();
		UpdateAlternateAccessMappingInContent();
		try
		{
			if (DeletingLastUrl())
			{
				Delete();
			}
			else
			{
				base.Update();
			}
		}
		catch (Exception ex)
		{
			ULSEvent.eventWSSAAMUpdateFailed.Send(Name, Environment.UserDomainName + "\\" + Environment.UserName, ex.Message);
			throw;
		}
		finally
		{
			base.Farm.AlternateUrlCollections.FlushCaches();
		}
		ULSEvent.eventULS5428.Send(SPResource.GetString("AlternateAccessMappingSuccessEvent", Name, Environment.UserDomainName + "\\" + Environment.UserName));
		SPWebService contentService = SPWebService.ContentService;
		if (contentService != null)
		{
			if (!contentService.SiteRedirectionEnabled && m_RedirectUrls.Count > 0)
			{
				foreach (SPWebApplication webApplication in contentService.WebApplications)
				{
					if (base.Id == webApplication.AlternateUrls.Id)
					{
						ULS.SendTraceTag(1664117362u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Adding a redirect url to content web service. Enable site redirection.");
						contentService.SiteRedirectionEnabled = true;
						contentService.Update();
						break;
					}
				}
			}
			if (contentService.SiteRedirectionEnabled && m_RedirectUrls.Count == 0)
			{
				bool flag = true;
				bool flag2 = false;
				foreach (SPWebApplication webApplication2 in contentService.WebApplications)
				{
					if (webApplication2.AlternateUrls.m_RedirectUrls != null && webApplication2.AlternateUrls.m_RedirectUrls.Count > 0)
					{
						flag = false;
						break;
					}
					if (base.Id == webApplication2.AlternateUrls.Id)
					{
						flag2 = true;
					}
				}
				if (flag2 && flag)
				{
					ULS.SendTraceTag(1664117363u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Deleting the last redirect url in content web service. Disable site redirection.");
					contentService.SiteRedirectionEnabled = false;
					contentService.Update();
				}
			}
		}
		if (!(SPAdministrationWebApplication.Local != null) || !(base.Id == SPAdministrationWebApplication.Local.AlternateUrls.Id))
		{
			return;
		}
		string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", SPConstants.CentralAdministrationURLValueName);
		string text = ((GetResponseUrl(SPUrlZone.Default) == null) ? string.Empty : GetResponseUrl(SPUrlZone.Default).Uri.ToString());
		if (!string.IsNullOrEmpty(localMachineRegistryValue) && SPUtility.StsCompareStrings(localMachineRegistryValue, text))
		{
			return;
		}
		try
		{
			SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", SPConstants.CentralAdministrationURLValueName, text);
			if (SPFarm.Local.TimerService.Instances.Count > 1)
			{
				SPRegistryUpdateJobDefinition sPRegistryUpdateJobDefinition = new SPRegistryUpdateJobDefinition(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", SPConstants.CentralAdministrationURLValueName, text, SPFarm.Local.TimerService);
				sPRegistryUpdateJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
				sPRegistryUpdateJobDefinition.Update();
			}
		}
		catch (Exception ex2)
		{
			ULSEvent.eventULS7037.Send(string.IsNullOrEmpty(text) ? "N/A" : text, ex2.Message);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPAlternateUrl> GetEnumerator()
	{
		return m_Urls.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_Urls.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Clear()
	{
		m_Urls.Clear();
		m_ResponseUrls.Clear();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Contains(SPAlternateUrl url)
	{
		return m_Urls.Contains(url);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void CopyTo(SPAlternateUrl[] array, int count)
	{
		int num = count;
		using IEnumerator<SPAlternateUrl> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPAlternateUrl current = enumerator.Current;
			array[num++] = current;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Remove(SPAlternateUrl url)
	{
		if (Contains(url))
		{
			Delete(url.IncomingUrl);
			return true;
		}
		return false;
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		foreach (SPAlternateUrl url in m_Urls)
		{
			url.SetCollection(this);
		}
		base.Farm.AlternateUrlCollections.FlushCaches();
	}

	public override void Delete()
	{
		try
		{
			base.Delete();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946108728u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error deleting alternate url collection {0}. {1}", DisplayName, ex.Message);
			throw;
		}
		finally
		{
			base.Farm.AlternateUrlCollections.FlushCaches();
		}
	}

	internal void Add(SPAlternateUrl alternateUrl, bool fUpdate, bool throwIfExists)
	{
		try
		{
			ULSEvent.eventULS5711.Send(SPResource.GetString("AlternateAccessMappingAttemptAdd", alternateUrl.IncomingUrl, Name, Environment.UserDomainName + "\\" + Environment.UserName, alternateUrl.UrlZone.ToString()));
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			SPAlternateUrl sPAlternateUrl = base.Farm.AlternateUrlCollections.LookupAlternateUrl(alternateUrl.Uri);
			if (sPAlternateUrl != null)
			{
				if (!(sPAlternateUrl.Collection.Id == base.Id))
				{
					throw new InvalidOperationException(SPResource.GetString("WebApplicationResponseUrlInUse", alternateUrl.IncomingUrl, sPAlternateUrl.UrlZone.ToString()));
				}
				if (Contains(alternateUrl))
				{
					if (throwIfExists)
					{
						throw new ArgumentException(SPResource.GetString("DuplicateAlternateUrl"));
					}
					if (this[alternateUrl.IncomingUrl].UrlZone != alternateUrl.UrlZone)
					{
						throw new ArgumentException(SPResource.GetString("DuplicateAlternateUrlInDifferentZone"));
					}
					return;
				}
			}
			if (SPSiteCache.LookupHostHeaderSite(alternateUrl.Uri, base.Farm) != null)
			{
				throw new ArgumentException(SPResource.GetString("HostHeaderModeUrlCannotMatchAlternateAccessUrl", alternateUrl.Uri.OriginalString));
			}
			alternateUrl.SetCollection(this);
			m_Urls.Add(alternateUrl);
			if (!m_ResponseUrls.TryGetValue(alternateUrl.UrlZone, out var _))
			{
				m_ResponseUrls[alternateUrl.UrlZone] = alternateUrl;
			}
			if (fUpdate)
			{
				Update();
			}
		}
		catch
		{
			Uncache();
			base.Farm.AlternateUrlCollections.FlushCaches();
			throw;
		}
	}

	internal void Delete(string incomingUrl, bool update, bool throwIfNotFound)
	{
		for (int i = 0; i < Count; i++)
		{
			SPAlternateUrl sPAlternateUrl = m_Urls[i];
			Uri uri = new Uri(incomingUrl);
			uri = SPAlternateUrl.Canonicalize(uri);
			if (sPAlternateUrl.Uri == uri)
			{
				Delete(i, update);
				return;
			}
		}
		if (throwIfNotFound)
		{
			throw new ArgumentException(SPResource.GetString("AlternateUrlNotFound"));
		}
	}

	internal void Delete(int index, bool update)
	{
		try
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			SPAlternateUrl sPAlternateUrl = m_Urls[index];
			List<SPUrlZone> list = new List<SPUrlZone>();
			foreach (SPUrlZone key in m_ResponseUrls.Keys)
			{
				if (m_ResponseUrls[key].Uri == sPAlternateUrl.Uri)
				{
					list.Add(key);
				}
			}
			ULSEvent.eventULS5712.Send(SPResource.GetString("AlternateAccessMappingAttemptDelete", m_Urls[index].IncomingUrl, Name, Environment.UserDomainName + "\\" + Environment.UserName, m_Urls[index].UrlZone.ToString()));
			m_Urls.RemoveAt(index);
			foreach (SPUrlZone item in list)
			{
				m_ResponseUrls.Remove(item);
			}
			if (update)
			{
				Update();
			}
		}
		catch
		{
			Uncache();
			base.Farm.AlternateUrlCollections.FlushCaches();
			throw;
		}
	}

	public bool OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	public bool OnPrepareBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		return true;
	}

	public bool OnBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 50;
		return true;
	}

	public bool OnBackupComplete(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 100;
		return true;
	}

	public bool OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	public bool OnRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (info.RestoreMethod == SPRestoreMethodType.New)
		{
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("NotRestoringAlternateUrls"));
		}
		info.CurrentProgress = 50;
		return true;
	}

	public bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 100;
		return true;
	}

	public void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		if (!(parent.IBackupRestore is SPFarm))
		{
			parent.AddChild(this);
		}
	}
}
