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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000723 RID: 1827
	[Guid("9920F486-2FF4-4d10-9532-E01979826585")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPAlternateUrlCollection : SPPersistedObject, ICollection<SPAlternateUrl>, IEnumerable<SPAlternateUrl>, IEnumerable, IBackupRestore
	{
		// Token: 0x17001389 RID: 5001
		// (get) Token: 0x06004721 RID: 18209 RVA: 0x00230390 File Offset: 0x0022E590
		public int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_Urls.Count;
			}
		}

		// Token: 0x1700138A RID: 5002
		// (get) Token: 0x06004722 RID: 18210 RVA: 0x0023039D File Offset: 0x0022E59D
		public bool IsReadOnly
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x1700138B RID: 5003
		public SPAlternateUrl this[int index]
		{
			get
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				SPAlternateUrl spalternateUrl = this.m_Urls[index];
				spalternateUrl.SetCollection(this);
				return spalternateUrl;
			}
		}

		// Token: 0x1700138C RID: 5004
		public SPAlternateUrl this[string incomingUrl]
		{
			get
			{
				return this[new Uri(incomingUrl)];
			}
		}

		// Token: 0x1700138D RID: 5005
		public SPAlternateUrl this[Uri requestUri]
		{
			get
			{
				Uri uri = SPAlternateUrl.Canonicalize(requestUri);
				foreach (SPAlternateUrl spalternateUrl in this.m_Urls)
				{
					if (spalternateUrl.Uri.Equals(uri))
					{
						spalternateUrl.SetCollection(this);
						return spalternateUrl;
					}
				}
				return null;
			}
		}

		// Token: 0x1700138E RID: 5006
		// (get) Token: 0x06004726 RID: 18214 RVA: 0x00230454 File Offset: 0x0022E654
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("AlternateUrlCollectionTypeName", new object[0]);
			}
		}

		// Token: 0x1700138F RID: 5007
		// (get) Token: 0x06004727 RID: 18215 RVA: 0x00230466 File Offset: 0x0022E666
		public override string DisplayName
		{
			get
			{
				if (string.IsNullOrEmpty(base.DisplayName))
				{
					return SPResource.GetString("UnnamedObject", new object[0]);
				}
				return base.DisplayName;
			}
		}

		// Token: 0x17001390 RID: 5008
		// (get) Token: 0x06004728 RID: 18216 RVA: 0x0023048C File Offset: 0x0022E68C
		internal int ResponseUrlCount
		{
			get
			{
				return this.m_ResponseUrls.Count;
			}
		}

		// Token: 0x17001391 RID: 5009
		// (get) Token: 0x06004729 RID: 18217 RVA: 0x00230499 File Offset: 0x0022E699
		internal string Xml
		{
			get
			{
				return this.GetXmlInternal(true);
			}
		}

		// Token: 0x0600472A RID: 18218 RVA: 0x002304A2 File Offset: 0x0022E6A2
		public SPAlternateUrlCollection()
		{
		}

		// Token: 0x0600472B RID: 18219 RVA: 0x002304AA File Offset: 0x0022E6AA
		public SPAlternateUrlCollection(string name, SPFarm farm)
			: base(name, farm)
		{
			this.m_Urls = new List<SPAlternateUrl>();
			this.m_ResponseUrls = new Dictionary<SPUrlZone, SPAlternateUrl>();
			this.m_RedirectUrls = new Dictionary<SPUrlZone, SPAlternateUrl>();
		}

		// Token: 0x0600472C RID: 18220 RVA: 0x002304D5 File Offset: 0x0022E6D5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Add(SPAlternateUrl alternateUrl)
		{
			this.Add(alternateUrl, true, true);
		}

		// Token: 0x0600472D RID: 18221 RVA: 0x002304E0 File Offset: 0x0022E6E0
		public void Ensure(SPAlternateUrl alternateUrl)
		{
			this.Add(alternateUrl, true, false);
		}

		// Token: 0x0600472E RID: 18222 RVA: 0x002304EB File Offset: 0x0022E6EB
		public void Delete(int index)
		{
			this.Delete(index, true);
		}

		// Token: 0x0600472F RID: 18223 RVA: 0x002304F5 File Offset: 0x0022E6F5
		public void Delete(string incomingUrl)
		{
			this.Delete(incomingUrl, true, true);
		}

		// Token: 0x06004730 RID: 18224 RVA: 0x00230500 File Offset: 0x0022E700
		private void EnsureRedirectUrls()
		{
			if (this.m_RedirectUrls == null)
			{
				this.m_RedirectUrls = new Dictionary<SPUrlZone, SPAlternateUrl>();
			}
		}

		// Token: 0x06004731 RID: 18225 RVA: 0x00230518 File Offset: 0x0022E718
		internal SPAlternateUrl GetRedirectUrl(SPUrlZone zone)
		{
			SPAlternateUrl spalternateUrl = null;
			this.EnsureRedirectUrls();
			this.m_RedirectUrls.TryGetValue(zone, out spalternateUrl);
			return spalternateUrl;
		}

		// Token: 0x06004732 RID: 18226 RVA: 0x0023053D File Offset: 0x0022E73D
		public void SetRedirectUrl(SPAlternateUrl url)
		{
			this.EnsureRedirectUrls();
			this.m_RedirectUrls[url.UrlZone] = url;
		}

		// Token: 0x06004733 RID: 18227 RVA: 0x00230558 File Offset: 0x0022E758
		public void UnsetRedirectUrl(SPUrlZone zone)
		{
			this.EnsureRedirectUrls();
			SPAlternateUrl spalternateUrl;
			if (this.m_RedirectUrls.TryGetValue(zone, out spalternateUrl))
			{
				this.m_RedirectUrls.Remove(zone);
			}
		}

		// Token: 0x06004734 RID: 18228 RVA: 0x00230588 File Offset: 0x0022E788
		internal void CopyRedirectUrls(SPAlternateUrlCollection from)
		{
			this.EnsureRedirectUrls();
			if (from.m_RedirectUrls != null)
			{
				foreach (SPUrlZone spurlZone in from.m_RedirectUrls.Keys)
				{
					this.m_RedirectUrls[spurlZone] = from.m_RedirectUrls[spurlZone];
				}
			}
		}

		// Token: 0x06004735 RID: 18229 RVA: 0x00230600 File Offset: 0x0022E800
		public SPAlternateUrl GetResponseUrl(SPUrlZone zone)
		{
			return this.GetResponseUrl(zone, true);
		}

		// Token: 0x06004736 RID: 18230 RVA: 0x0023060C File Offset: 0x0022E80C
		public SPAlternateUrl GetResponseUrl(SPUrlZone zone, bool withFallback)
		{
			SPAlternateUrl spalternateUrl = null;
			if (!this.m_ResponseUrls.TryGetValue(zone, out spalternateUrl) && withFallback)
			{
				this.m_ResponseUrls.TryGetValue(SPUrlZone.Default, out spalternateUrl);
			}
			return spalternateUrl;
		}

		// Token: 0x06004737 RID: 18231 RVA: 0x00230640 File Offset: 0x0022E840
		public void SetResponseUrl(SPAlternateUrl url)
		{
			SPAlternateUrl spalternateUrl = null;
			if (this.m_ResponseUrls.TryGetValue(url.UrlZone, out spalternateUrl))
			{
				this.Delete(spalternateUrl.IncomingUrl, false, false);
			}
			if (this.Contains(url))
			{
				this.Delete(url.IncomingUrl, false, false);
			}
			url.SetCollection(this);
			this.m_ResponseUrls[url.UrlZone] = url;
			this.Add(url, false, false);
		}

		// Token: 0x06004738 RID: 18232 RVA: 0x002306AC File Offset: 0x0022E8AC
		public void UnsetResponseUrl(SPUrlZone zone)
		{
			SPAlternateUrl spalternateUrl;
			if (this.m_ResponseUrls.TryGetValue(zone, out spalternateUrl))
			{
				this.m_ResponseUrls.Remove(zone);
				this.m_Urls.Remove(spalternateUrl);
				ULSEvent.eventULS5764.Send(SPResource.GetString("AlternateAccessMappingAttemptDelete", new object[]
				{
					spalternateUrl.IncomingUrl,
					this.Name,
					Environment.UserDomainName + "\\" + Environment.UserName,
					zone.ToString()
				}));
			}
		}

		// Token: 0x06004739 RID: 18233 RVA: 0x00230736 File Offset: 0x0022E936
		protected override void Validate()
		{
			base.Validate();
			if (base.WasCreated && !this.m_ResponseUrls.ContainsKey(SPUrlZone.Default))
			{
				throw new ArgumentException(SPResource.GetString("DefaultOutgoingZoneUrlNotSpecified", new object[0]));
			}
		}

		// Token: 0x0600473A RID: 18234 RVA: 0x0023076A File Offset: 0x0022E96A
		private bool DeletingLastUrl()
		{
			return base.WasCreated && this.m_ResponseUrls.Values.Count == 0;
		}

		// Token: 0x0600473B RID: 18235 RVA: 0x0023078C File Offset: 0x0022E98C
		private void UpdateAlternateAccessMappingInContent()
		{
			SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(SPFarm.Local);
			foreach (SPWebService spwebService in spwebServiceCollection)
			{
				foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
				{
					if (spwebApplication.AlternateUrls.Id == base.Id)
					{
						foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
						{
							spcontentDatabase.UpdateAlternateAccessMapping(this);
						}
					}
				}
			}
		}

		// Token: 0x0600473C RID: 18236 RVA: 0x00230878 File Offset: 0x0022EA78
		internal string GetXmlInternal(bool includeRootElement)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			this.WriteXml(new XmlTextWriter(stringWriter)
			{
				Formatting = Formatting.Indented
			}, includeRootElement);
			return stringBuilder.ToString();
		}

		// Token: 0x0600473D RID: 18237 RVA: 0x002308B4 File Offset: 0x0022EAB4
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
			writer.WriteAttributeString("Count", this.Count.ToString(CultureInfo.InvariantCulture));
			writer.WriteAttributeString("Name", this.Name);
			foreach (SPAlternateUrl spalternateUrl in this)
			{
				writer.WriteStartElement("AlternateDomain");
				writer.WriteElementString("IncomingUrl", spalternateUrl.IncomingUrl);
				writer.WriteElementString("UrlZone", spalternateUrl.UrlZone.ToString());
				if (this.GetResponseUrl(spalternateUrl.UrlZone) != null)
				{
					writer.WriteElementString("MappedUrl", this.GetResponseUrl(spalternateUrl.UrlZone).IncomingUrl);
				}
				else
				{
					writer.WriteStartElement("MappedUrl");
					writer.WriteEndElement();
				}
				if (this.GetRedirectUrl(spalternateUrl.UrlZone) != null)
				{
					writer.WriteElementString("RedirectUrl", this.GetRedirectUrl(spalternateUrl.UrlZone).IncomingUrl);
				}
				else
				{
					writer.WriteStartElement("RedirectUrl");
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}

		// Token: 0x0600473E RID: 18238 RVA: 0x00230A04 File Offset: 0x0022EC04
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
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				Uri uri = new Uri(xmlNode.InnerText);
				Uri uri2 = SPAlternateUrl.Canonicalize(uri);
				bool flag = false;
				foreach (SPUrlZone spurlZone in this.m_ResponseUrls.Keys)
				{
					if (this.m_ResponseUrls[spurlZone].Uri.Equals(uri2))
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

		// Token: 0x0600473F RID: 18239 RVA: 0x00230B34 File Offset: 0x0022ED34
		public override void Update()
		{
			this.EnsureRedirectUrls();
			this.UpdateAlternateAccessMappingInContent();
			try
			{
				if (this.DeletingLastUrl())
				{
					this.Delete();
				}
				else
				{
					base.Update();
				}
			}
			catch (Exception ex)
			{
				ULSEvent.eventWSSAAMUpdateFailed.Send(this.Name, Environment.UserDomainName + "\\" + Environment.UserName, ex.Message);
				throw;
			}
			finally
			{
				base.Farm.AlternateUrlCollections.FlushCaches();
			}
			ULSEvent.eventULS5428.Send(SPResource.GetString("AlternateAccessMappingSuccessEvent", new object[]
			{
				this.Name,
				Environment.UserDomainName + "\\" + Environment.UserName
			}));
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null)
			{
				if (!contentService.SiteRedirectionEnabled && this.m_RedirectUrls.Count > 0)
				{
					foreach (SPWebApplication spwebApplication in contentService.WebApplications)
					{
						if (base.Id == spwebApplication.AlternateUrls.Id)
						{
							ULS.SendTraceTag(1664117362U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Adding a redirect url to content web service. Enable site redirection.");
							contentService.SiteRedirectionEnabled = true;
							contentService.Update();
							break;
						}
					}
				}
				if (contentService.SiteRedirectionEnabled && this.m_RedirectUrls.Count == 0)
				{
					bool flag = true;
					bool flag2 = false;
					foreach (SPWebApplication spwebApplication2 in contentService.WebApplications)
					{
						if (spwebApplication2.AlternateUrls.m_RedirectUrls != null && spwebApplication2.AlternateUrls.m_RedirectUrls.Count > 0)
						{
							flag = false;
							break;
						}
						if (base.Id == spwebApplication2.AlternateUrls.Id)
						{
							flag2 = true;
						}
					}
					if (flag2 && flag)
					{
						ULS.SendTraceTag(1664117363U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Deleting the last redirect url in content web service. Disable site redirection.");
						contentService.SiteRedirectionEnabled = false;
						contentService.Update();
					}
				}
			}
			if (SPAdministrationWebApplication.Local != null && base.Id == SPAdministrationWebApplication.Local.AlternateUrls.Id)
			{
				string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", SPConstants.CentralAdministrationURLValueName);
				string text = ((this.GetResponseUrl(SPUrlZone.Default) == null) ? string.Empty : this.GetResponseUrl(SPUrlZone.Default).Uri.ToString());
				if (!string.IsNullOrEmpty(localMachineRegistryValue))
				{
					if (SPUtility.StsCompareStrings(localMachineRegistryValue, text))
					{
						return;
					}
				}
				try
				{
					SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", SPConstants.CentralAdministrationURLValueName, text);
					if (SPFarm.Local.TimerService.Instances.Count > 1)
					{
						new SPRegistryUpdateJobDefinition(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", SPConstants.CentralAdministrationURLValueName, text, SPFarm.Local.TimerService)
						{
							Schedule = new SPOneTimeSchedule(DateTime.Now)
						}.Update();
					}
				}
				catch (Exception ex2)
				{
					ULSEvent.eventULS7037.Send(string.IsNullOrEmpty(text) ? "N/A" : text, ex2.Message);
				}
			}
		}

		// Token: 0x06004740 RID: 18240 RVA: 0x00230E94 File Offset: 0x0022F094
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPAlternateUrl> GetEnumerator()
		{
			return this.m_Urls.GetEnumerator();
		}

		// Token: 0x06004741 RID: 18241 RVA: 0x00230EA6 File Offset: 0x0022F0A6
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_Urls.GetEnumerator();
		}

		// Token: 0x06004742 RID: 18242 RVA: 0x00230EB8 File Offset: 0x0022F0B8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Clear()
		{
			this.m_Urls.Clear();
			this.m_ResponseUrls.Clear();
		}

		// Token: 0x06004743 RID: 18243 RVA: 0x00230ED0 File Offset: 0x0022F0D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Contains(SPAlternateUrl url)
		{
			return this.m_Urls.Contains(url);
		}

		// Token: 0x06004744 RID: 18244 RVA: 0x00230EE0 File Offset: 0x0022F0E0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void CopyTo(SPAlternateUrl[] array, int count)
		{
			int num = count;
			foreach (SPAlternateUrl spalternateUrl in this)
			{
				array[num++] = spalternateUrl;
			}
		}

		// Token: 0x06004745 RID: 18245 RVA: 0x00230F2C File Offset: 0x0022F12C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Remove(SPAlternateUrl url)
		{
			if (this.Contains(url))
			{
				this.Delete(url.IncomingUrl);
				return true;
			}
			return false;
		}

		// Token: 0x06004746 RID: 18246 RVA: 0x00230F48 File Offset: 0x0022F148
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			foreach (SPAlternateUrl spalternateUrl in this.m_Urls)
			{
				spalternateUrl.SetCollection(this);
			}
			base.Farm.AlternateUrlCollections.FlushCaches();
		}

		// Token: 0x06004747 RID: 18247 RVA: 0x00230FB4 File Offset: 0x0022F1B4
		public override void Delete()
		{
			try
			{
				base.Delete();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946108728U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error deleting alternate url collection {0}. {1}", new object[] { this.DisplayName, ex.Message });
				throw;
			}
			finally
			{
				base.Farm.AlternateUrlCollections.FlushCaches();
			}
		}

		// Token: 0x06004748 RID: 18248 RVA: 0x0023102C File Offset: 0x0022F22C
		internal void Add(SPAlternateUrl alternateUrl, bool fUpdate, bool throwIfExists)
		{
			try
			{
				ULSEvent.eventULS5711.Send(SPResource.GetString("AlternateAccessMappingAttemptAdd", new object[]
				{
					alternateUrl.IncomingUrl,
					this.Name,
					Environment.UserDomainName + "\\" + Environment.UserName,
					alternateUrl.UrlZone.ToString()
				}));
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				SPAlternateUrl spalternateUrl = base.Farm.AlternateUrlCollections.LookupAlternateUrl(alternateUrl.Uri);
				if (spalternateUrl != null)
				{
					if (!(spalternateUrl.Collection.Id == base.Id))
					{
						throw new InvalidOperationException(SPResource.GetString("WebApplicationResponseUrlInUse", new object[]
						{
							alternateUrl.IncomingUrl,
							spalternateUrl.UrlZone.ToString()
						}));
					}
					if (this.Contains(alternateUrl))
					{
						if (throwIfExists)
						{
							throw new ArgumentException(SPResource.GetString("DuplicateAlternateUrl", new object[0]));
						}
						if (this[alternateUrl.IncomingUrl].UrlZone != alternateUrl.UrlZone)
						{
							throw new ArgumentException(SPResource.GetString("DuplicateAlternateUrlInDifferentZone", new object[0]));
						}
						return;
					}
				}
				if (SPSiteCache.LookupHostHeaderSite(alternateUrl.Uri, base.Farm) != null)
				{
					throw new ArgumentException(SPResource.GetString("HostHeaderModeUrlCannotMatchAlternateAccessUrl", new object[] { alternateUrl.Uri.OriginalString }));
				}
				alternateUrl.SetCollection(this);
				this.m_Urls.Add(alternateUrl);
				SPAlternateUrl spalternateUrl2;
				if (!this.m_ResponseUrls.TryGetValue(alternateUrl.UrlZone, out spalternateUrl2))
				{
					this.m_ResponseUrls[alternateUrl.UrlZone] = alternateUrl;
				}
				if (fUpdate)
				{
					this.Update();
				}
			}
			catch
			{
				base.Uncache();
				base.Farm.AlternateUrlCollections.FlushCaches();
				throw;
			}
		}

		// Token: 0x06004749 RID: 18249 RVA: 0x0023122C File Offset: 0x0022F42C
		internal void Delete(string incomingUrl, bool update, bool throwIfNotFound)
		{
			for (int i = 0; i < this.Count; i++)
			{
				SPAlternateUrl spalternateUrl = this.m_Urls[i];
				Uri uri = new Uri(incomingUrl);
				uri = SPAlternateUrl.Canonicalize(uri);
				if (spalternateUrl.Uri == uri)
				{
					this.Delete(i, update);
					return;
				}
			}
			if (throwIfNotFound)
			{
				throw new ArgumentException(SPResource.GetString("AlternateUrlNotFound", new object[0]));
			}
		}

		// Token: 0x0600474A RID: 18250 RVA: 0x00231298 File Offset: 0x0022F498
		internal void Delete(int index, bool update)
		{
			try
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				SPAlternateUrl spalternateUrl = this.m_Urls[index];
				List<SPUrlZone> list = new List<SPUrlZone>();
				foreach (SPUrlZone spurlZone in this.m_ResponseUrls.Keys)
				{
					if (this.m_ResponseUrls[spurlZone].Uri == spalternateUrl.Uri)
					{
						list.Add(spurlZone);
					}
				}
				ULSEvent.eventULS5712.Send(SPResource.GetString("AlternateAccessMappingAttemptDelete", new object[]
				{
					this.m_Urls[index].IncomingUrl,
					this.Name,
					Environment.UserDomainName + "\\" + Environment.UserName,
					this.m_Urls[index].UrlZone.ToString()
				}));
				this.m_Urls.RemoveAt(index);
				foreach (SPUrlZone spurlZone2 in list)
				{
					this.m_ResponseUrls.Remove(spurlZone2);
				}
				if (update)
				{
					this.Update();
				}
			}
			catch
			{
				base.Uncache();
				base.Farm.AlternateUrlCollections.FlushCaches();
				throw;
			}
		}

		// Token: 0x17001392 RID: 5010
		// (get) Token: 0x0600474B RID: 18251 RVA: 0x00231470 File Offset: 0x0022F670
		public ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17001393 RID: 5011
		// (get) Token: 0x0600474C RID: 18252 RVA: 0x00231474 File Offset: 0x0022F674
		// (set) Token: 0x0600474D RID: 18253 RVA: 0x00231477 File Offset: 0x0022F677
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

		// Token: 0x17001394 RID: 5012
		// (get) Token: 0x0600474E RID: 18254 RVA: 0x00231479 File Offset: 0x0022F679
		public bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001395 RID: 5013
		// (get) Token: 0x0600474F RID: 18255 RVA: 0x0023147C File Offset: 0x0022F67C
		// (set) Token: 0x06004750 RID: 18256 RVA: 0x0023147F File Offset: 0x0022F67F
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

		// Token: 0x06004751 RID: 18257 RVA: 0x00231481 File Offset: 0x0022F681
		public bool OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06004752 RID: 18258 RVA: 0x00231484 File Offset: 0x0022F684
		public bool OnPrepareBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return true;
		}

		// Token: 0x06004753 RID: 18259 RVA: 0x00231495 File Offset: 0x0022F695
		public bool OnBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x06004754 RID: 18260 RVA: 0x002314AE File Offset: 0x0022F6AE
		public bool OnBackupComplete(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06004755 RID: 18261 RVA: 0x002314C7 File Offset: 0x0022F6C7
		public bool OnPreRestore(object sender, SPRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06004756 RID: 18262 RVA: 0x002314CA File Offset: 0x0022F6CA
		public bool OnRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (info.RestoreMethod == SPRestoreMethodType.New)
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("NotRestoringAlternateUrls", new object[0]));
			}
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x06004757 RID: 18263 RVA: 0x00231503 File Offset: 0x0022F703
		public bool OnPostRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06004758 RID: 18264 RVA: 0x0023151C File Offset: 0x0022F71C
		public void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (parent.IBackupRestore is SPFarm)
			{
				return;
			}
			parent.AddChild(this);
		}

		// Token: 0x04002CC5 RID: 11461
		internal const string AlternateAccessMappingTaskID = "WSSAlternateAccessMapping";

		// Token: 0x04002CC6 RID: 11462
		[Persisted]
		private List<SPAlternateUrl> m_Urls;

		// Token: 0x04002CC7 RID: 11463
		[Persisted]
		private Dictionary<SPUrlZone, SPAlternateUrl> m_ResponseUrls;

		// Token: 0x04002CC8 RID: 11464
		[Persisted]
		private Dictionary<SPUrlZone, SPAlternateUrl> m_RedirectUrls;
	}
}
