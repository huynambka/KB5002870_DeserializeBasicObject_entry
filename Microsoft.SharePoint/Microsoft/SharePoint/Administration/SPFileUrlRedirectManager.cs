using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008E9 RID: 2281
	[Guid("CD0FBEA4-7E15-48cc-A5AB-E57CBA8A4E36")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPFileUrlRedirectManager : SPPersistedObject
	{
		// Token: 0x06005E25 RID: 24101 RVA: 0x002CDB98 File Offset: 0x002CBD98
		public SPFileUrlRedirectManager()
		{
			this.RegistChangeEventHandler();
			if (Guid.Empty == this.LastWopiRedirChangeGuid && Guid.Empty != this.m_WopiRedirChangeGuid)
			{
				this.LastWopiRedirChangeGuid = this.m_WopiRedirChangeGuid;
			}
		}

		// Token: 0x06005E26 RID: 24102 RVA: 0x002CDC10 File Offset: 0x002CBE10
		public SPFileUrlRedirectManager(SPFarm parent)
			: base("FileUrlRedirectManager", parent)
		{
			this.m_DiscoveryServerToActionXmlMap = new SPFileUrlRedirectManager.SPDiscoveryDictionary();
			this.m_DiscoveryServerToActionsMap = null;
			lock (this.m_ServerNameMapsLock)
			{
				this.m_FileExtensionToServerMap = new SPFileUrlRedirectManager.SPDiscoveryDictionary();
				this.m_FolderProgIdToServerMap = new SPFileUrlRedirectManager.SPDiscoveryDictionary();
				this.m_ServerNameReverseHashMap = new SPFileUrlRedirectManager.SPDiscoveryDictionary();
			}
			this.m_WopiZone = WopiOM.ReverseZoneMap[WopiZone.InternalHttps];
			this.m_WopiRedirChangeGuid = Guid.NewGuid();
			this.LastWopiRedirChangeGuid = this.m_WopiRedirChangeGuid;
			this.RegistChangeEventHandler();
		}

		// Token: 0x06005E27 RID: 24103 RVA: 0x002CDCE4 File Offset: 0x002CBEE4
		public static SPFileUrlRedirectManager Create(SPFarm farm)
		{
			SPFileUrlRedirectManager spfileUrlRedirectManager = new SPFileUrlRedirectManager(farm);
			try
			{
				spfileUrlRedirectManager.Update();
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				ULS.SendTraceTag(2192775U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Update SPFileUrlRedirectManager to database throw exception: {0}. WOPI will not work when this happens.", new object[] { ex });
			}
			return spfileUrlRedirectManager;
		}

		// Token: 0x17001A5F RID: 6751
		// (get) Token: 0x06005E28 RID: 24104 RVA: 0x002CDD38 File Offset: 0x002CBF38
		public static SPFileUrlRedirectManager Local
		{
			get
			{
				return SPFarm.Local.GetChild<SPFileUrlRedirectManager>("FileUrlRedirectManager");
			}
		}

		// Token: 0x17001A60 RID: 6752
		// (get) Token: 0x06005E29 RID: 24105 RVA: 0x002CDD49 File Offset: 0x002CBF49
		public bool HasDiscoveryXml
		{
			get
			{
				return this.m_DiscoveryServerToActionXmlMap.Count > 0;
			}
		}

		// Token: 0x17001A61 RID: 6753
		// (get) Token: 0x06005E2A RID: 24106 RVA: 0x002CDD59 File Offset: 0x002CBF59
		internal SPDiscoveryServerToActionsMap DiscoveryServerToActionsMap
		{
			get
			{
				if (this.m_DiscoveryServerToActionsMap == null)
				{
					this.m_DiscoveryServerToActionsMap = this.ConvertDiscoveryXMLMapToActionMap(this.m_DiscoveryServerToActionXmlMap);
				}
				return this.m_DiscoveryServerToActionsMap;
			}
		}

		// Token: 0x06005E2B RID: 24107 RVA: 0x002CDD7B File Offset: 0x002CBF7B
		internal void InvalidateCachedActions()
		{
			this.m_DiscoveryServerToActionsMap = null;
		}

		// Token: 0x06005E2C RID: 24108 RVA: 0x002CDD84 File Offset: 0x002CBF84
		[Conditional("DEBUG")]
		private void ValidateCachedActionsConsistency()
		{
			if (this.m_DiscoveryServerToActionsMap == null || this.m_DiscoveryServerToActionsMap.Count == 0)
			{
				if (this.HasDiscoveryXml)
				{
					throw new InvalidDataException("Cached discovery data is not consistent with XMl in config DB.");
				}
				return;
			}
			else
			{
				SPDiscoveryServerToActionsMap spdiscoveryServerToActionsMap = this.ConvertDiscoveryXMLMapToActionMap(this.m_DiscoveryServerToActionXmlMap);
				List<ActionEntry> list = spdiscoveryServerToActionsMap.ToDiscoveryActions();
				List<ActionEntry> list2 = this.m_DiscoveryServerToActionsMap.ToDiscoveryActions();
				if (list.Count != list2.Count)
				{
					throw new InvalidDataException("Cached discovery data is not consistent with XMl in config DB.");
				}
				foreach (string text in spdiscoveryServerToActionsMap.Keys)
				{
					List<ActionEntry> list3 = spdiscoveryServerToActionsMap[text];
					if (!this.m_DiscoveryServerToActionsMap.ContainsKey(text))
					{
						throw new InvalidDataException("Cached discovery data is not consistent with XMl in config DB.");
					}
					List<ActionEntry> list4 = this.m_DiscoveryServerToActionsMap[text];
					foreach (ActionEntry actionEntry in list3)
					{
						if (!list4.Contains(actionEntry))
						{
							throw new InvalidDataException("Cached discovery data is not consistent with XMl in config DB.");
						}
					}
				}
				return;
			}
		}

		// Token: 0x06005E2D RID: 24109 RVA: 0x002CDEB4 File Offset: 0x002CC0B4
		internal string GetProofKeyIdForFile(string fileExtension)
		{
			if (string.IsNullOrEmpty(fileExtension))
			{
				ULS.SendTraceTag(1708947U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "WOPI Proof Keys - Can't lookup WOPI Proof Key ID for this request.  No file extension!");
				return null;
			}
			string text;
			if (!this.m_FileExtensionToServerMap.TryGetValue(fileExtension, out text))
			{
				ULS.SendTraceTag(1708948U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "WOPI Proof Keys - Unrecognized file extension: {0}", new object[] { fileExtension });
				return null;
			}
			SPPersistedProofKeySet proofKeysForServer = this.GetProofKeysForServer(text);
			if (proofKeysForServer == null)
			{
				ULS.SendTraceTag(2371929U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "WOPI Proof Keys - Couldn't find Proof Keys for this server: {0}", new object[] { text });
				return null;
			}
			return proofKeysForServer.ServerHash;
		}

		// Token: 0x06005E2E RID: 24110 RVA: 0x002CDF50 File Offset: 0x002CC150
		internal string GetProofKeyIdForFolder(string progId)
		{
			if (string.IsNullOrEmpty(progId))
			{
				ULS.SendTraceTag(1708949U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "WOPI Proof Keys - Can't lookup WOPI Proof Key ID for this request.  No folder Prog ID!");
				return null;
			}
			string text;
			if (!this.m_FolderProgIdToServerMap.TryGetValue(progId, out text))
			{
				ULS.SendTraceTag(1708950U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "WOPI Proof Keys - Unrecognized folder progId: {0}", new object[] { progId });
				return null;
			}
			SPPersistedProofKeySet proofKeysForServer = this.GetProofKeysForServer(text);
			if (proofKeysForServer == null)
			{
				ULS.SendTraceTag(2371930U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "WOPI Proof Keys - Couldn't find Proof Keys for this server: {0}", new object[] { text });
				return null;
			}
			return proofKeysForServer.ServerHash;
		}

		// Token: 0x06005E2F RID: 24111 RVA: 0x002CDFEC File Offset: 0x002CC1EC
		internal SPPersistedProofKeySet LookupProofKeysById(string proofKeyId)
		{
			string text;
			if (!this.m_ServerNameReverseHashMap.TryGetValue(proofKeyId, out text))
			{
				ULS.SendTraceTag(1967360U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Can't lookup WOPI Proof Keys for this request.  Unrecognized ProofKeyId found in AppContext: '{0}'", new object[] { proofKeyId });
				return null;
			}
			SPPersistedProofKeySet proofKeysForServer = this.GetProofKeysForServer(text);
			if (proofKeysForServer == null)
			{
				ULS.SendTraceTag(1967361U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Can't lookup WOPI Proof Keys for this request.  Proof keys not found for server: '{0}'", new object[] { text });
				return null;
			}
			return proofKeysForServer;
		}

		// Token: 0x06005E30 RID: 24112 RVA: 0x002CE063 File Offset: 0x002CC263
		internal SPPersistedProofKeySet GetProofKeysForServer(string serverName)
		{
			return base.GetChild<SPPersistedProofKeySet>(SPPersistedProofKeySet.NameFromServerName(serverName));
		}

		// Token: 0x17001A62 RID: 6754
		// (get) Token: 0x06005E31 RID: 24113 RVA: 0x002CE074 File Offset: 0x002CC274
		internal SPProofKeySetCollection DiscoveryProofKeys
		{
			get
			{
				SPProofKeySetCollection spproofKeySetCollection = this.m_DiscoveryProofKeys;
				if (spproofKeySetCollection == null)
				{
					spproofKeySetCollection = new SPProofKeySetCollection(this);
					this.m_DiscoveryProofKeys = spproofKeySetCollection;
				}
				return spproofKeySetCollection;
			}
		}

		// Token: 0x17001A63 RID: 6755
		// (get) Token: 0x06005E32 RID: 24114 RVA: 0x002CE09C File Offset: 0x002CC29C
		// (set) Token: 0x06005E33 RID: 24115 RVA: 0x002CE0C0 File Offset: 0x002CC2C0
		internal WopiZone WOPIZone
		{
			get
			{
				WopiZone wopiZone;
				if (!WopiOM.ZoneMap.TryGetValue(this.m_WopiZone, out wopiZone))
				{
					wopiZone = WopiZone.Invalid;
				}
				return wopiZone;
			}
			set
			{
				string text;
				if (WopiOM.ReverseZoneMap.TryGetValue(value, out text))
				{
					this.m_WopiZone = WopiOM.ReverseZoneMap[value];
					try
					{
						this.InvalidateWopiRedirCache();
						ULS.SendTraceTag(2475787U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPFileUrlRedirectManager: set WOPI zone to {0}.", new object[] { this.m_WopiZone });
						this.Update();
						return;
					}
					catch (SPUpdatedConcurrencyException ex)
					{
						ULS.SendTraceTag(2192776U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update WOPI zone {0} throw exception: {1}", new object[] { value, ex });
						throw;
					}
				}
				ULS.SendTraceTag(1127066U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Try to set a wopi zone " + value.ToString() + " which is not in the reverse zone map.");
			}
		}

		// Token: 0x17001A64 RID: 6756
		// (get) Token: 0x06005E34 RID: 24116 RVA: 0x002CE18C File Offset: 0x002CC38C
		internal SPWOPISuppressionSettingCollection WOPISuppressionSettings
		{
			get
			{
				SPWOPISuppressionSettingCollection spwopisuppressionSettingCollection = this.m_WOPISuppressionSettings;
				if (spwopisuppressionSettingCollection == null)
				{
					spwopisuppressionSettingCollection = new SPWOPISuppressionSettingCollection(this);
					this.m_WOPISuppressionSettings = spwopisuppressionSettingCollection;
				}
				return spwopisuppressionSettingCollection;
			}
		}

		// Token: 0x17001A65 RID: 6757
		// (get) Token: 0x06005E35 RID: 24117 RVA: 0x002CE1B4 File Offset: 0x002CC3B4
		internal string WOPISuppressionSignature
		{
			get
			{
				if (this.WOPISuppressionSettings.Count == 0)
				{
					return string.Empty;
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPWOPISuppressionSetting spwopisuppressionSetting in this.WOPISuppressionSettings)
				{
					stringBuilder.Append(SPWOPISuppressionSetting.GetWOPISuppressionSettingKey(spwopisuppressionSetting.ExtOrProgId, spwopisuppressionSetting.Action));
					stringBuilder.Append(";");
				}
				return this.ComputeSignature(stringBuilder.ToString());
			}
		}

		// Token: 0x06005E36 RID: 24118 RVA: 0x002CE244 File Offset: 0x002CC444
		public bool RefreshProofKeysViaDiscovery(SPPersistedProofKeySet proofKeys)
		{
			string serverName = proofKeys.ServerName;
			string text = proofKeys.DiscoveryEndpoint;
			bool flag;
			Uri uri;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1708951U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Rerunning WOPI Discovery: No Discovery Endpoint computed yet for server {0}.  Trying HTTPS then HTTP", new object[] { serverName });
				flag = true;
				uri = SPFileUrlRedirectManager.FullDiscoveryUri(serverName, true);
			}
			else
			{
				flag = false;
				uri = new Uri(text);
			}
			FileUrlRedirectResponse fileUrlRedirectResponse = this.LoadDiscoveryXMLFromAddress(uri, serverName, null, true);
			if (fileUrlRedirectResponse != FileUrlRedirectResponse.Success && flag)
			{
				ULS.SendTraceTag(1708952U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Rerunning WOPI Discovery: HTTPS failed for server {0}.  Trying HTTP instead", new object[] { serverName });
				uri = SPFileUrlRedirectManager.FullDiscoveryUri(serverName, false);
				fileUrlRedirectResponse = this.LoadDiscoveryXMLFromAddress(uri, serverName, null, true);
			}
			if (fileUrlRedirectResponse != FileUrlRedirectResponse.Success)
			{
				ULS.SendTraceTag(1708953U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Rerunning WOPI Discovery Failure: Could not load new WOPI Proof Keys for server {0} against Discovery Endpoint {1}", new object[] { serverName, text });
				return false;
			}
			if (flag)
			{
				text = uri.AbsoluteUri;
				ULS.SendTraceTag(1708954U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Rerunning WOPI Discovery: Rediscovery succeeded for server {0} against endpoint {1}", new object[] { serverName, text });
				try
				{
					proofKeys.DiscoveryEndpoint = text;
				}
				catch (SPUpdatedConcurrencyException ex)
				{
					ULS.SendTraceTag(2192777U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update DiscoveryEndpoint throw exception: {0}", new object[] { ex });
					return false;
				}
			}
			SPPersistedProofKeySet proofKeysForServer = this.GetProofKeysForServer(serverName);
			if (proofKeysForServer == null)
			{
				ULS.SendTraceTag(1708955U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Rerunning WOPI Discovery Failure: LoadDiscoveryXMLFromAddress reported success, but we can't find the refreshed WOPI proof keys for server {0}", new object[] { serverName });
				return false;
			}
			ULS.SendTraceTag(1708956U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Rerunning WOPI Discovery: Loaded Old/Current Public Keys for server {0} against WOPI Discovery Endpoint {1}: \n{2}  /  \n{3}", new object[] { serverName, text, proofKeysForServer.Old, proofKeysForServer.Current });
			return true;
		}

		// Token: 0x06005E37 RID: 24119 RVA: 0x002CE418 File Offset: 0x002CC618
		public FileUrlRedirectResponse LoadDiscoveryXMLFromServer(string serverName, ActionEntry filter, bool allowHttp = false)
		{
			FileUrlRedirectResponse fileUrlRedirectResponse2;
			try
			{
				Uri uri = null;
				Uri uri2 = SPFileUrlRedirectManager.FullDiscoveryUri(serverName, true);
				if (allowHttp)
				{
					uri = SPFileUrlRedirectManager.FullDiscoveryUri(serverName, false);
				}
				FileUrlRedirectResponse fileUrlRedirectResponse = this.LoadDiscoveryXMLFromAddress(uri2, serverName, filter, false);
				if (fileUrlRedirectResponse == FileUrlRedirectResponse.Success)
				{
					fileUrlRedirectResponse2 = fileUrlRedirectResponse;
				}
				else
				{
					if (uri != null)
					{
						fileUrlRedirectResponse = this.LoadDiscoveryXMLFromAddress(uri, serverName, filter, false);
					}
					fileUrlRedirectResponse2 = fileUrlRedirectResponse;
				}
			}
			catch (UriFormatException)
			{
				fileUrlRedirectResponse2 = FileUrlRedirectResponse.UrlInvalid;
			}
			return fileUrlRedirectResponse2;
		}

		// Token: 0x06005E38 RID: 24120 RVA: 0x002CE480 File Offset: 0x002CC680
		private FileUrlRedirectResponse LoadDiscoveryXMLFromAddress(Uri discoveryUri, string serverName, ActionEntry filter = null, bool proofKeyRefresh = false)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			FileUrlRedirectResponse fileUrlRedirectResponse;
			try
			{
				ULS.SendTraceTag(2117639U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "LoadDiscoveryXMLFromAddress: Begin");
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(discoveryUri);
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				Stream responseStream = httpWebResponse.GetResponseStream();
				StreamReader streamReader = new StreamReader(responseStream);
				fileUrlRedirectResponse = this.LoadDiscoveryXML(streamReader, serverName, filter, discoveryUri.AbsoluteUri, proofKeyRefresh);
			}
			catch (WebException ex)
			{
				HttpWebResponse httpWebResponse = (HttpWebResponse)ex.Response;
				if (httpWebResponse != null)
				{
					ULS.SendTraceTag(1430812U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "LoadDiscoveryXMLFromAddress getting HTTP response failed with status code " + httpWebResponse.StatusCode.ToString());
					if (httpWebResponse.StatusCode == HttpStatusCode.NotFound)
					{
						fileUrlRedirectResponse = FileUrlRedirectResponse.WebRequestNotFound;
					}
					else if (httpWebResponse.StatusCode == HttpStatusCode.Unauthorized)
					{
						fileUrlRedirectResponse = FileUrlRedirectResponse.WebRequestUnauthorized;
					}
					else
					{
						fileUrlRedirectResponse = FileUrlRedirectResponse.Fail;
					}
				}
				else
				{
					ULS.SendTraceTag(1627422U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "LoadDiscoveryXMLFromAddress getting HTTP response failed");
					fileUrlRedirectResponse = FileUrlRedirectResponse.NoWebResponse;
				}
			}
			ULS.SendTraceTag(2117640U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "LoadDiscoveryXMLFromAddress: End [result={0}, elapsed time (ms)={1}]", new object[] { fileUrlRedirectResponse, stopwatch.ElapsedMilliseconds });
			return fileUrlRedirectResponse;
		}

		// Token: 0x06005E39 RID: 24121 RVA: 0x002CE5B0 File Offset: 0x002CC7B0
		public FileUrlRedirectResponse LoadDiscoveryXMLFromFile(string fileName, string serverName, ActionEntry filter, bool allowHttp = false)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			FileUrlRedirectResponse fileUrlRedirectResponse;
			try
			{
				ULS.SendTraceTag(2117641U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "LoadDiscoveryXMLFromFile: Begin");
				if (string.IsNullOrEmpty(serverName))
				{
					ULS.SendTraceTag(1415045U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "LoadDiscoveryXMLFromFile: ServerName should be specified even when load discovery info from a file.");
					fileUrlRedirectResponse = FileUrlRedirectResponse.Fail;
				}
				else
				{
					using (StreamReader streamReader = new StreamReader(fileName))
					{
						string text = (allowHttp ? string.Empty : SPFileUrlRedirectManager.FullDiscoveryUri(serverName, true).AbsoluteUri);
						fileUrlRedirectResponse = this.LoadDiscoveryXML(streamReader, serverName, filter, text, false);
					}
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(2117642U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "LoadDiscoveryXMLFromFile: Failed. Tried an invalid filename. [Exception: {0}]", new object[] { ex.Message });
				fileUrlRedirectResponse = FileUrlRedirectResponse.FileNameInvalid;
			}
			catch (FileNotFoundException ex2)
			{
				ULS.SendTraceTag(2117643U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "LoadDiscoveryXMLFromFile: Failed. File not found. [Exception: {0}]", new object[] { ex2.Message });
				fileUrlRedirectResponse = FileUrlRedirectResponse.FileNotFound;
			}
			catch (DirectoryNotFoundException ex3)
			{
				ULS.SendTraceTag(2117644U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "LoadDiscoveryXMLFromFile: Failed. Directory not found. [Exception: {0}]", new object[] { ex3.Message });
				fileUrlRedirectResponse = FileUrlRedirectResponse.FileNotFound;
			}
			catch (IOException ex4)
			{
				ULS.SendTraceTag(2117645U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "LoadDiscoveryXMLFromFile: Failed.  The flename was invalid. [Exception: {0}]", new object[] { ex4.Message });
				fileUrlRedirectResponse = FileUrlRedirectResponse.FileNameInvalid;
			}
			ULS.SendTraceTag(2117646U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "LoadDiscoveryXMLFromFile: End [result={0}, elapsed time (ms)={1}]", new object[] { fileUrlRedirectResponse, stopwatch.ElapsedMilliseconds });
			return fileUrlRedirectResponse;
		}

		// Token: 0x06005E3A RID: 24122 RVA: 0x002CE778 File Offset: 0x002CC978
		public FileUrlRedirectResponse LoadDiscoveryXML(StreamReader inputStream, string serverName, ActionEntry filter, string discoveryEndpoint, bool proofKeyRefresh = false)
		{
			ULS.SendTraceTag(1708957U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Loading {0} Discovery XML for server {1}", new object[]
			{
				proofKeyRefresh ? "Proof Key Refresh" : "initial",
				serverName
			});
			DiscoveryDataTypes discoveryDataTypes = (proofKeyRefresh ? DiscoveryDataTypes.ProofKeys : DiscoveryDataTypes.All);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WACDiscoveryUpdate))
			{
				discoveryDataTypes = DiscoveryDataTypes.All;
			}
			DiscoveryData discoveryData;
			FileUrlRedirectResponse fileUrlRedirectResponse = this.GetDiscoveryDataFromStream(inputStream, discoveryDataTypes, out discoveryData);
			if (fileUrlRedirectResponse != FileUrlRedirectResponse.Success)
			{
				ULS.SendTraceTag(1708958U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Failed to parse the Discovery Data from the given input stream for serverName {0}", new object[] { serverName });
				return fileUrlRedirectResponse;
			}
			lock (this.m_DiscoveryMapLock)
			{
				using (SPDiscoveryActionsCacheWrapper spdiscoveryActionsCacheWrapper = new SPDiscoveryActionsCacheWrapper(this))
				{
					string empty = string.Empty;
					Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
					Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>();
					bool flag2 = discoveryData.Actions.Count > 0;
					if (flag2)
					{
						WopiAction wopiAction = ((filter == null) ? WopiAction.Invalid : filter.Action);
						string text = ((filter == null) ? string.Empty : filter.Extension);
						string text2 = ((filter == null) ? string.Empty : filter.ProgId);
						string text3 = ((filter == null) ? string.Empty : filter.App);
						ULS.SendTraceTag(1708959U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Filtering Actions: extension={0}, progid={1}, action={2}, appName={3}", new object[]
						{
							text,
							text2,
							(wopiAction == WopiAction.Invalid) ? "Invalid" : WopiOM.ReverseActionMap[wopiAction],
							text3
						});
						List<ActionEntry> list = discoveryData.Actions.FindAll(ActionEntry.FindActionEntry(text3, WopiZone.Invalid, wopiAction, text, text2, WopiCapability.Invalid));
						fileUrlRedirectResponse = this.AddActionsToCache(serverName, list, out empty, out dictionary, out dictionary2);
						if (fileUrlRedirectResponse != FileUrlRedirectResponse.Success)
						{
							ULS.SendTraceTag(1708960U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Failed to generate the ActionXML to add from the Discovery Data for server {0}", new object[] { serverName });
							return fileUrlRedirectResponse;
						}
					}
					ProofKeySet proofKeys = discoveryData.ProofKeys;
					if (proofKeys != null)
					{
						fileUrlRedirectResponse = this.ValidateProofKeysToAdd(proofKeyRefresh, serverName, proofKeys);
						if (fileUrlRedirectResponse != FileUrlRedirectResponse.Success)
						{
							ULS.SendTraceTag(1708961U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Failed to get valid Proof Keys to add from the Discovery XML for server {0}", new object[] { serverName });
							return fileUrlRedirectResponse;
						}
					}
					if (flag2)
					{
						this.m_DiscoveryServerToActionXmlMap[serverName] = empty;
						ULS.SendTraceTag(1708962U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Updated Action XML for server {0}", new object[] { serverName });
						List<string> list2 = new List<string>(dictionary.Count);
						List<string> list3 = new List<string>(dictionary2.Count);
						foreach (string text4 in dictionary.Keys)
						{
							this.m_FileExtensionToServerMap[text4] = serverName;
							list2.Add(text4);
						}
						foreach (string text5 in dictionary2.Keys)
						{
							this.m_FolderProgIdToServerMap[text5] = serverName;
							list3.Add(text5);
						}
						ULS.SendTraceTag(1708963U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Associating file extensions {0} and prog IDs {1} with server {2}", new object[]
						{
							string.Join(", ", list2),
							string.Join(", ", list3),
							serverName
						});
					}
					bool flag3 = false;
					if (proofKeys != null)
					{
						SPPersistedProofKeySet proofKeysForServer = this.GetProofKeysForServer(serverName);
						if (proofKeysForServer != null)
						{
							try
							{
								proofKeysForServer.UpdateKeyData(proofKeys);
							}
							catch (SPUpdatedConcurrencyException ex)
							{
								ULS.SendTraceTag(2192778U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update ProofKey throw exception: {0}", new object[] { ex });
								return FileUrlRedirectResponse.Concurrent;
							}
							ULS.SendTraceTag(1708992U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Verified the ProofKeys are up to date for server {0}", new object[] { serverName });
						}
						else
						{
							flag3 = true;
							SPPersistedProofKeySet sppersistedProofKeySet = new SPPersistedProofKeySet(serverName, proofKeys, discoveryEndpoint);
							this.m_ServerNameReverseHashMap[sppersistedProofKeySet.ServerHash] = serverName;
							try
							{
								sppersistedProofKeySet.Update();
							}
							catch (SPUpdatedConcurrencyException ex2)
							{
								ULS.SendTraceTag(2192779U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update new ProofKey to database throw exception: {0}", new object[] { ex2 });
								return FileUrlRedirectResponse.Concurrent;
							}
							ULS.SendTraceTag(1708993U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Added ProofKeys for server {0} for the first time", new object[] { serverName });
						}
					}
					try
					{
						if (flag2 || flag3)
						{
							if (flag2)
							{
								this.InvalidateWopiRedirCache();
							}
							ULS.SendTraceTag(2475788U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPFileUrlRedirectManager.LoadDiscoveryXML: commit changes.");
							this.Update();
						}
					}
					catch (SPUpdatedConcurrencyException ex3)
					{
						ULS.SendTraceTag(2192780U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update discovery data to database throw exception: {0}", new object[] { ex3 });
						return FileUrlRedirectResponse.Concurrent;
					}
					spdiscoveryActionsCacheWrapper.ShouldInvalidateCache = false;
				}
			}
			if (base.Farm.TimerService.JobDefinitions.GetValue<SPRerunDiscoveryJobDefinition>("job-rerun-discovery") == null)
			{
				ULS.SendTraceTag(1680144U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Creating a new SPRerunDiscoveryJobDefinition instance to run every thirty minutes");
				SPRerunDiscoveryJobDefinition sprerunDiscoveryJobDefinition = new SPRerunDiscoveryJobDefinition();
				sprerunDiscoveryJobDefinition.Schedule = SPRerunDiscoveryJobDefinition.HalfHourly;
				try
				{
					sprerunDiscoveryJobDefinition.Update();
				}
				catch (SPUpdatedConcurrencyException ex4)
				{
					ULS.SendTraceTag(2192781U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update re-discovery job definition to database throw exception: {0}", new object[] { ex4 });
				}
			}
			return FileUrlRedirectResponse.Success;
		}

		// Token: 0x06005E3B RID: 24123 RVA: 0x002CED7C File Offset: 0x002CCF7C
		private FileUrlRedirectResponse ValidateProofKeysToAdd(bool proofKeyRefresh, string serverName, ProofKeySet proofKeysToAdd)
		{
			if (string.IsNullOrEmpty(serverName))
			{
				ULS.SendTraceTag(1708994U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "serverName must not be empty when add new WOPI Proof Keys");
				return FileUrlRedirectResponse.InvalidProofKeyInput;
			}
			if (proofKeysToAdd == null)
			{
				ULS.SendTraceTag(1708995U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Trying to add null ProofKeys to serverName {0}", new object[] { serverName });
				return FileUrlRedirectResponse.InvalidProofKeyInput;
			}
			if (proofKeyRefresh && this.GetProofKeysForServer(serverName) == null)
			{
				ULS.SendTraceTag(1708996U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Error Refreshing Proof Keys:  Existing ProofKeys not found for ServerName {0}", new object[] { serverName });
				return FileUrlRedirectResponse.ProofKeysError;
			}
			return FileUrlRedirectResponse.Success;
		}

		// Token: 0x06005E3C RID: 24124 RVA: 0x002CEE0C File Offset: 0x002CD00C
		private FileUrlRedirectResponse AddActionsToCache(string serverName, List<ActionEntry> actionsToAdd, out string actionXmlToAdd, out Dictionary<string, bool> fileExtensions, out Dictionary<string, bool> progIds)
		{
			actionXmlToAdd = string.Empty;
			fileExtensions = new Dictionary<string, bool>();
			progIds = new Dictionary<string, bool>();
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WACDiscoveryUpdate);
			if (string.IsNullOrEmpty(serverName))
			{
				ULS.SendTraceTag(918043U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Server should not be empty when add new WOPI applications");
				return FileUrlRedirectResponse.Fail;
			}
			if (actionsToAdd == null || actionsToAdd.Count == 0)
			{
				ULS.SendTraceTag(1708997U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "No Action Entries found in the Discovery Data for serverName {0}", new object[] { serverName });
				return FileUrlRedirectResponse.NoInput;
			}
			if (this.m_DiscoveryServerToActionsMap == null)
			{
				ULS.SendTraceTag(2413728U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "m_DiscoveryServerToActionsMap is null!  \nIs this instance of SPFileUrlRedirectManager the same as returned by the Config DB? {0}", new object[] { (this == SPFileUrlRedirectManager.Local) ? "YES" : "NO" });
				return FileUrlRedirectResponse.Fail;
			}
			if (!this.m_DiscoveryServerToActionsMap.ContainsKey(serverName))
			{
				this.m_DiscoveryServerToActionsMap[serverName] = new List<ActionEntry>();
			}
			if (this.m_DiscoveryServerToActionsMap[serverName] == null)
			{
				ULS.SendTraceTag(2413729U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Replacing null entry for server {0} in m_DiscoveryServerToActionsMap with an empty List.", new object[] { serverName });
				this.m_DiscoveryServerToActionsMap[serverName] = new List<ActionEntry>();
			}
			List<ActionEntry> list;
			List<ActionEntry> list2;
			if (flag)
			{
				list = new List<ActionEntry>();
				list2 = new List<ActionEntry>();
			}
			else
			{
				list = this.m_DiscoveryServerToActionsMap[serverName];
				list2 = this.m_DiscoveryServerToActionsMap.ToDiscoveryActions();
			}
			foreach (ActionEntry actionEntry in actionsToAdd)
			{
				if (!flag || !this.ShouldExcludeFromSPO(actionEntry.App, actionEntry.Extension, actionEntry.Action))
				{
					if (list2.Find(ActionEntry.FindActionEntry(actionEntry)) != null)
					{
						ULS.SendTraceTag(1627424U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Action exists already: {0} ({1}{2}) - {3}", new object[] { actionEntry.App, actionEntry.FixedExtension, actionEntry.ProgId, actionEntry.Action });
						return FileUrlRedirectResponse.WOPIApplicationConflict;
					}
					list.Add(actionEntry);
					list2.Add(actionEntry);
					string fixedExtension = actionEntry.FixedExtension;
					if (!string.IsNullOrEmpty(fixedExtension))
					{
						fileExtensions[fixedExtension] = true;
					}
					string progId = actionEntry.ProgId;
					if (!string.IsNullOrEmpty(progId))
					{
						progIds[progId] = true;
					}
				}
			}
			if (flag)
			{
				this.m_DiscoveryServerToActionsMap[serverName] = list;
			}
			List<ActionEntry> list3 = this.m_DiscoveryServerToActionsMap[serverName];
			string text = WopiOM.GenerateDiscoveryXml(new DiscoveryData(list3, null));
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(918044U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Generate discovery XML from discovery Data fail.");
				return FileUrlRedirectResponse.Fail;
			}
			actionXmlToAdd = text;
			return FileUrlRedirectResponse.Success;
		}

		// Token: 0x06005E3D RID: 24125 RVA: 0x002CF0C4 File Offset: 0x002CD2C4
		private bool ShouldExcludeFromSPO(string app, string extension, WopiAction action)
		{
			bool flag = false;
			if (app == "WordPdf" && extension == "pdf")
			{
				flag = true;
				if (action == WopiAction.ImagePreview || action == WopiAction.InteractivePreview)
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06005E3E RID: 24126 RVA: 0x002CF0FC File Offset: 0x002CD2FC
		internal FileUrlRedirectResponse RemoveWopiBinding(SPDiscoveryServerToActionsMap mapToDelete)
		{
			ULS.SendTraceTag(2475789U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPFileUrlRedirectManager.RemoveWopiBinding: begin");
			if (mapToDelete.Count == 0)
			{
				ULS.SendTraceTag(2117647U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "RemoveWopiBinding: Didn't specify a WOPI Application to remove");
				return FileUrlRedirectResponse.NoInput;
			}
			if (!this.HasDiscoveryXml)
			{
				ULS.SendTraceTag(2117648U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "RemoveWopiBinding: Don't have discovery XML");
				return FileUrlRedirectResponse.WOPIApplicationNotExist;
			}
			FileUrlRedirectResponse fileUrlRedirectResponse;
			lock (this.m_DiscoveryMapLock)
			{
				using (SPDiscoveryActionsCacheWrapper spdiscoveryActionsCacheWrapper = new SPDiscoveryActionsCacheWrapper(this))
				{
					foreach (string text in mapToDelete.Keys)
					{
						List<ActionEntry> list = mapToDelete[text];
						if (list == null || list.Count == 0)
						{
							ULS.SendTraceTag(2117649U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "RemoveWopiBinding: Didn't specify an Action to remove");
							throw new SPException(SPResource.GetString("GenericUnexpectedError", new object[0]));
						}
						if (!this.m_DiscoveryServerToActionsMap.ContainsKey(text))
						{
							ULS.SendTraceTag(2117650U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "RemoveWopiBinding: WOPI application doesn't exist for currentServer={0}", new object[] { text });
							return FileUrlRedirectResponse.WOPIApplicationNotExist;
						}
						List<ActionEntry> list2 = this.m_DiscoveryServerToActionsMap[text];
						foreach (ActionEntry actionEntry in list)
						{
							ActionEntry actionEntry2 = list2.Find(ActionEntry.FindActionEntry(actionEntry));
							if (actionEntry2 == null)
							{
								ULS.SendTraceTag(2117651U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "RemoveWopiBinding: {0} couldn't be found", new object[] { actionEntry });
								return FileUrlRedirectResponse.WOPIApplicationNotExist;
							}
							list2.Remove(actionEntry2);
						}
						this.m_DiscoveryServerToActionsMap[text] = list2;
					}
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					foreach (string text2 in mapToDelete.Keys)
					{
						List<ActionEntry> list3 = this.m_DiscoveryServerToActionsMap[text2];
						string text3 = string.Empty;
						if (list3.Count > 0)
						{
							text3 = WopiOM.GenerateDiscoveryXml(new DiscoveryData(list3, null));
							if (string.IsNullOrEmpty(text3))
							{
								ULS.SendTraceTag(918046U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "RemoveWopiBinding: Generate discovery XML from discovery Data fail.");
								return FileUrlRedirectResponse.Fail;
							}
						}
						dictionary[text2] = text3;
					}
					foreach (string text4 in mapToDelete.Keys)
					{
						string text5 = dictionary[text4];
						if (string.IsNullOrEmpty(text5))
						{
							ULS.SendTraceTag(2117652U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "RemoveWopiBinding: Updating discovery for server={0}", new object[] { text4 });
							this.RemoveDiscoveryServer(text4);
						}
						else
						{
							this.m_DiscoveryServerToActionXmlMap[text4] = text5;
						}
					}
					try
					{
						this.InvalidateWopiRedirCache();
						ULS.SendTraceTag(2475790U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPFileUrlRedirectManager.RemoveWopiBinding: commit changes.");
						this.Update();
					}
					catch (SPUpdatedConcurrencyException ex)
					{
						ULS.SendTraceTag(2192782U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update after removing discovery data throw exception: {0}", new object[] { ex });
						return FileUrlRedirectResponse.Concurrent;
					}
					spdiscoveryActionsCacheWrapper.ShouldInvalidateCache = false;
					fileUrlRedirectResponse = FileUrlRedirectResponse.Success;
				}
			}
			return fileUrlRedirectResponse;
		}

		// Token: 0x06005E3F RID: 24127 RVA: 0x002CF4F8 File Offset: 0x002CD6F8
		private void RemoveDiscoveryServer(string serverToRemove)
		{
			string text;
			if (!this.m_DiscoveryServerToActionXmlMap.TryRemove(serverToRemove, out text))
			{
				ULS.SendTraceTag(2208859U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Remove action XML for server {0} failed", new object[] { serverToRemove });
			}
			SPPersistedProofKeySet proofKeysForServer = this.GetProofKeysForServer(serverToRemove);
			if (proofKeysForServer != null)
			{
				proofKeysForServer.Delete();
			}
			lock (this.m_ServerNameMapsLock)
			{
				List<string> list = new List<string>();
				foreach (string text2 in this.m_FileExtensionToServerMap.Keys)
				{
					if (this.m_FileExtensionToServerMap[text2].Equals(serverToRemove, StringComparison.OrdinalIgnoreCase))
					{
						list.Add(text2);
					}
				}
				string text4;
				foreach (string text3 in list)
				{
					if (!this.m_FileExtensionToServerMap.TryRemove(text3, out text4))
					{
						ULS.SendTraceTag(2208860U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Remove FileExtensionToServerMap for extension {0} failed", new object[] { text3 });
					}
				}
				List<string> list2 = new List<string>();
				foreach (string text5 in this.m_FolderProgIdToServerMap.Keys)
				{
					if (this.m_FolderProgIdToServerMap[text5].Equals(serverToRemove, StringComparison.OrdinalIgnoreCase))
					{
						list2.Add(text5);
					}
				}
				foreach (string text6 in list2)
				{
					if (!this.m_FolderProgIdToServerMap.TryRemove(text6, out text4))
					{
						ULS.SendTraceTag(2208861U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Remove FolderProgIdToServerMap for prog id {0} failed", new object[] { text6 });
					}
				}
				if (proofKeysForServer != null && !this.m_ServerNameReverseHashMap.TryRemove(proofKeysForServer.ServerHash, out text4))
				{
					ULS.SendTraceTag(2208862U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Remove ServerNameReverseHashMap for server name {0} failed", new object[] { serverToRemove });
				}
			}
		}

		// Token: 0x06005E40 RID: 24128 RVA: 0x002CF7A8 File Offset: 0x002CD9A8
		internal FileUrlRedirectResponse RemoveAllWopiBindings()
		{
			ULS.SendTraceTag(2475791U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPFileUrlRedirectManager.RemoveAllWopiBindings: begin.");
			FileUrlRedirectResponse fileUrlRedirectResponse;
			lock (this.m_DiscoveryMapLock)
			{
				this.m_DiscoveryServerToActionXmlMap = new SPFileUrlRedirectManager.SPDiscoveryDictionary();
				this.m_DiscoveryServerToActionsMap = null;
				List<Guid> list = new List<Guid>();
				foreach (SPPersistedProofKeySet sppersistedProofKeySet in this.DiscoveryProofKeys)
				{
					list.Add(sppersistedProofKeySet.Id);
				}
				foreach (Guid guid in list)
				{
					this.DiscoveryProofKeys.Remove(guid);
				}
				lock (this.m_ServerNameMapsLock)
				{
					this.m_FileExtensionToServerMap = new SPFileUrlRedirectManager.SPDiscoveryDictionary();
					this.m_FolderProgIdToServerMap = new SPFileUrlRedirectManager.SPDiscoveryDictionary();
					this.m_ServerNameReverseHashMap = new SPFileUrlRedirectManager.SPDiscoveryDictionary();
				}
				try
				{
					this.InvalidateWopiRedirCache();
					ULS.SendTraceTag(2475792U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPFileUrlRedirectManager.RemoveAllWopiBindings: commit changes");
					this.Update();
				}
				catch (SPUpdatedConcurrencyException ex)
				{
					ULS.SendTraceTag(2192783U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update after removing all discovery data throw exception: {0}", new object[] { ex });
					return FileUrlRedirectResponse.Concurrent;
				}
				fileUrlRedirectResponse = FileUrlRedirectResponse.Success;
			}
			return fileUrlRedirectResponse;
		}

		// Token: 0x06005E41 RID: 24129 RVA: 0x002CF988 File Offset: 0x002CDB88
		public FileUrlRedirectResponse SetWopiBinding(SPDiscoveryServerToActionsMap mapToSet, bool addIfNotExist = false)
		{
			ULS.SendTraceTag(2475793U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPFileUrlRedirectManager.SetWopiBinding: begin.");
			if (mapToSet.Count == 0)
			{
				ULS.SendTraceTag(2117653U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "SetWopiBinding: Didn't provide any input");
				return FileUrlRedirectResponse.NoInput;
			}
			FileUrlRedirectResponse fileUrlRedirectResponse;
			lock (this.m_DiscoveryMapLock)
			{
				using (SPDiscoveryActionsCacheWrapper spdiscoveryActionsCacheWrapper = new SPDiscoveryActionsCacheWrapper(this))
				{
					foreach (string text in mapToSet.Keys)
					{
						if (!this.m_DiscoveryServerToActionsMap.ContainsKey(text))
						{
							ULS.SendTraceTag(2117654U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "SetWopiBinding: No discovery XML for server={0}", new object[] { text });
							return FileUrlRedirectResponse.WOPIApplicationNotExist;
						}
						List<ActionEntry> list = this.m_DiscoveryServerToActionsMap[text];
						foreach (ActionEntry actionEntry in mapToSet[text])
						{
							ActionEntry actionEntry2 = list.Find(ActionEntry.FindActionEntry(actionEntry));
							if (actionEntry2 != null)
							{
								list.Remove(actionEntry2);
							}
							else if (!addIfNotExist)
							{
								ULS.SendTraceTag(2117655U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SetWopiBinding: {0}, didn't exist and we were told not to add it", new object[] { actionEntry });
								return FileUrlRedirectResponse.WOPIApplicationNotExist;
							}
							list.Add(actionEntry);
						}
					}
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					foreach (string text2 in mapToSet.Keys)
					{
						List<ActionEntry> list2 = this.m_DiscoveryServerToActionsMap[text2];
						string text3 = WopiOM.GenerateDiscoveryXml(new DiscoveryData(list2, null));
						if (string.IsNullOrEmpty(text3))
						{
							ULS.SendTraceTag(1627425U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "SetWopiBinding: Generate discovery XML from discovery Data fail.");
							return FileUrlRedirectResponse.Fail;
						}
						dictionary[text2] = text3;
					}
					foreach (string text4 in mapToSet.Keys)
					{
						string text5 = dictionary[text4];
						this.m_DiscoveryServerToActionXmlMap[text4] = text5;
						ULS.SendTraceTag(2117656U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SetWopiBinding: Adding WOPI Action for server {0}.", new object[] { text4 });
					}
					try
					{
						this.InvalidateWopiRedirCache();
						ULS.SendTraceTag(2475794U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPFileUrlRedirectManager.SetWopiBinding: commit changes.");
						this.Update();
					}
					catch (SPUpdatedConcurrencyException ex)
					{
						ULS.SendTraceTag(2192784U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update after setting discovery data throw exception: {0}", new object[] { ex });
						return FileUrlRedirectResponse.Concurrent;
					}
					spdiscoveryActionsCacheWrapper.ShouldInvalidateCache = false;
					fileUrlRedirectResponse = FileUrlRedirectResponse.Success;
				}
			}
			return fileUrlRedirectResponse;
		}

		// Token: 0x06005E42 RID: 24130 RVA: 0x002CFD00 File Offset: 0x002CDF00
		private void InvalidateWopiRedirCache()
		{
			this.m_WopiRedirChangeGuid = Guid.NewGuid();
		}

		// Token: 0x06005E43 RID: 24131 RVA: 0x002CFD10 File Offset: 0x002CDF10
		private void OnConfigurationChanged(object sender, SPConfigurationChangeEventArgs eventArgs)
		{
			if (eventArgs == null || null == eventArgs.Farm)
			{
				return;
			}
			if (eventArgs.ObjectId == base.Id && eventArgs.ChangeEvent == SPPersistedObjectChangeEvent.Change)
			{
				this.RefreshWopiDefaultClickCache();
				return;
			}
			if (eventArgs.ChangeEvent == SPPersistedObjectChangeEvent.Create)
			{
				SPWOPISuppressionSetting spwopisuppressionSetting = eventArgs.Farm.GetObject(eventArgs.ObjectId) as SPWOPISuppressionSetting;
				if (null != spwopisuppressionSetting)
				{
					spwopisuppressionSetting.RefreshWopiDefaultClickCache(true);
				}
			}
		}

		// Token: 0x06005E44 RID: 24132 RVA: 0x002CFD84 File Offset: 0x002CDF84
		private void RefreshWopiDefaultClickCache()
		{
			if (!SPWOPIHost.AttemptedGetWopiRedirectXml)
			{
				return;
			}
			if (this.m_WopiRedirChangeGuid != this.LastWopiRedirChangeGuid)
			{
				lock (this.RefreshWopiRedirLock)
				{
					if (this.m_WopiRedirChangeGuid != this.LastWopiRedirChangeGuid)
					{
						using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
						{
							ULS.SendTraceTag(2475795U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Refresh default-click cache for WOPI, because WOPI bindings have changed.");
							requestNoAuth.RefreshWOPIRedir();
						}
					}
					this.LastWopiRedirChangeGuid = this.m_WopiRedirChangeGuid;
				}
			}
		}

		// Token: 0x06005E45 RID: 24133 RVA: 0x002CFE34 File Offset: 0x002CE034
		private void RegistChangeEventHandler()
		{
			if (this.ChangeEventHandlerInitialized)
			{
				return;
			}
			SPFarm.ObjectCreated += this.OnConfigurationChanged;
			SPFarm.ObjectChanged += this.OnConfigurationChanged;
			this.ChangeEventHandlerInitialized = true;
		}

		// Token: 0x06005E46 RID: 24134 RVA: 0x002CFE68 File Offset: 0x002CE068
		private static Uri FullDiscoveryUri(string serverName, bool https)
		{
			string text = (https ? "https://" : "http://");
			return new Uri(text + serverName + "/hosting/discovery");
		}

		// Token: 0x06005E47 RID: 24135 RVA: 0x002CFE98 File Offset: 0x002CE098
		public FileUrlRedirectResponse GetDiscoveryDataFromStream(StreamReader inputStream, DiscoveryDataTypes dataTypes, out DiscoveryData discoveryData)
		{
			FileUrlRedirectResponse fileUrlRedirectResponse;
			using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
			{
				using (SPTextWriter sptextWriter = new SPTextWriter(spchunkedStringBuffer, CultureInfo.InvariantCulture))
				{
					char[] array = new char[75000];
					int num;
					while ((num = inputStream.ReadBlock(array, 0, 75000)) > 0)
					{
						sptextWriter.Write(array, 0, num);
					}
					sptextWriter.Flush();
				}
				using (SPXmlTextReader spxmlTextReader = new SPXmlTextReader(spchunkedStringBuffer))
				{
					fileUrlRedirectResponse = this.ParseAndValidateDiscoveryXML(spxmlTextReader, dataTypes, out discoveryData);
				}
			}
			return fileUrlRedirectResponse;
		}

		// Token: 0x06005E48 RID: 24136 RVA: 0x002CFF4C File Offset: 0x002CE14C
		public FileUrlRedirectResponse GetDiscoveryDataFromString(string input, DiscoveryDataTypes dataTypes, out DiscoveryData discoveryData)
		{
			if (string.IsNullOrEmpty(input))
			{
				discoveryData = new DiscoveryData(null, null);
				return FileUrlRedirectResponse.NoInput;
			}
			FileUrlRedirectResponse discoveryDataFromStream;
			using (MemoryStream memoryStream = new MemoryStream(WopiOM.DiscoveryXMLEncoding.GetBytes(input)))
			{
				using (StreamReader streamReader = new StreamReader(memoryStream, WopiOM.DiscoveryXMLEncoding))
				{
					discoveryDataFromStream = this.GetDiscoveryDataFromStream(streamReader, dataTypes, out discoveryData);
				}
			}
			return discoveryDataFromStream;
		}

		// Token: 0x06005E49 RID: 24137 RVA: 0x002CFFC8 File Offset: 0x002CE1C8
		private SPDiscoveryServerToActionsMap ConvertDiscoveryXMLMapToActionMap(SPFileUrlRedirectManager.SPDiscoveryDictionary serverToActionXmlMap)
		{
			SPDiscoveryServerToActionsMap spdiscoveryServerToActionsMap = new SPDiscoveryServerToActionsMap();
			if (serverToActionXmlMap.Count == 0)
			{
				return spdiscoveryServerToActionsMap;
			}
			foreach (string text in serverToActionXmlMap.Keys)
			{
				DiscoveryData discoveryData = WopiOM.ParseDiscoveryXml(serverToActionXmlMap[text], DiscoveryDataTypes.Actions);
				if (!discoveryData.ContainsDataTypes(DiscoveryDataTypes.Actions))
				{
					throw new SPException(SPResource.GetString("ParseDiscoveryXMLFail", new object[0]));
				}
				spdiscoveryServerToActionsMap[text] = discoveryData.Actions;
			}
			return spdiscoveryServerToActionsMap;
		}

		// Token: 0x06005E4A RID: 24138 RVA: 0x002D005C File Offset: 0x002CE25C
		public static bool HasWopiBinding()
		{
			return SPFileUrlRedirectManager.Local != null && SPFileUrlRedirectManager.Local.HasDiscoveryXml;
		}

		// Token: 0x06005E4B RID: 24139 RVA: 0x002D0078 File Offset: 0x002CE278
		private string ComputeSignature(string plainText)
		{
			byte[] bytes = Encoding.ASCII.GetBytes(plainText);
			byte[] array = new SHA256CryptoServiceProvider().ComputeHash(bytes);
			return BitConverter.ToString(array);
		}

		// Token: 0x06005E4C RID: 24140 RVA: 0x002D00A4 File Offset: 0x002CE2A4
		internal FileUrlRedirectResponse ParseAndValidateDiscoveryXML(SPXmlTextReader inputStream, DiscoveryDataTypes dataTypes, out DiscoveryData discoveryData)
		{
			try
			{
				discoveryData = WopiOM.ParseDiscoveryXml(inputStream, dataTypes);
			}
			catch (XmlException)
			{
				discoveryData = new DiscoveryData(null, null);
				return FileUrlRedirectResponse.ParseXMLFail;
			}
			if (!discoveryData.ContainsDataTypes(dataTypes))
			{
				return FileUrlRedirectResponse.ParseXMLFail;
			}
			return FileUrlRedirectResponse.Success;
		}

		// Token: 0x040038D2 RID: 14546
		private const string FileUrlRedirectManagerName = "FileUrlRedirectManager";

		// Token: 0x040038D3 RID: 14547
		internal const int DiscoveryXMLReadingBlocksize = 75000;

		// Token: 0x040038D4 RID: 14548
		private const string DiscoverySuffix = "hosting/discovery";

		// Token: 0x040038D5 RID: 14549
		private const WopiZone DefaulFarmWopiZone = WopiZone.InternalHttps;

		// Token: 0x040038D6 RID: 14550
		private object m_ServerNameMapsLock = new object();

		// Token: 0x040038D7 RID: 14551
		private object m_DiscoveryMapLock = new object();

		// Token: 0x040038D8 RID: 14552
		private object RefreshWopiRedirLock = new object();

		// Token: 0x040038D9 RID: 14553
		[Persisted]
		private SPFileUrlRedirectManager.SPDiscoveryDictionary m_DiscoveryServerToActionXmlMap;

		// Token: 0x040038DA RID: 14554
		private SPDiscoveryServerToActionsMap m_DiscoveryServerToActionsMap;

		// Token: 0x040038DB RID: 14555
		[Persisted]
		private SPFileUrlRedirectManager.SPDiscoveryDictionary m_FileExtensionToServerMap;

		// Token: 0x040038DC RID: 14556
		[Persisted]
		private SPFileUrlRedirectManager.SPDiscoveryDictionary m_FolderProgIdToServerMap;

		// Token: 0x040038DD RID: 14557
		[Persisted]
		private SPFileUrlRedirectManager.SPDiscoveryDictionary m_ServerNameReverseHashMap;

		// Token: 0x040038DE RID: 14558
		[Persisted]
		private string m_WopiZone;

		// Token: 0x040038DF RID: 14559
		private SPWOPISuppressionSettingCollection m_WOPISuppressionSettings;

		// Token: 0x040038E0 RID: 14560
		private SPProofKeySetCollection m_DiscoveryProofKeys;

		// Token: 0x040038E1 RID: 14561
		[Persisted]
		private Guid m_WopiRedirChangeGuid;

		// Token: 0x040038E2 RID: 14562
		private Guid LastWopiRedirChangeGuid = Guid.Empty;

		// Token: 0x040038E3 RID: 14563
		private bool ChangeEventHandlerInitialized;

		// Token: 0x020008EA RID: 2282
		private class SPDiscoveryDictionary : ConcurrentDictionary<string, string>
		{
			// Token: 0x06005E4D RID: 24141 RVA: 0x002D00EC File Offset: 0x002CE2EC
			public new bool TryGetValue(string key, out string value)
			{
				return base.TryGetValue(key.ToUpperInvariant(), out value);
			}

			// Token: 0x06005E4E RID: 24142 RVA: 0x002D00FB File Offset: 0x002CE2FB
			public new bool TryRemove(string key, out string value)
			{
				return base.TryRemove(key.ToUpperInvariant(), out value);
			}

			// Token: 0x17001A66 RID: 6758
			public string this[string key]
			{
				get
				{
					return base[key.ToUpperInvariant()];
				}
				set
				{
					base[key.ToUpperInvariant()] = value;
				}
			}

			// Token: 0x06005E51 RID: 24145 RVA: 0x002D0128 File Offset: 0x002CE328
			public override string ToString()
			{
				if (base.Count == 0)
				{
					return string.Empty;
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in base.Keys)
				{
					stringBuilder.Append("<");
					stringBuilder.Append(text);
					stringBuilder.Append(",");
					stringBuilder.Append(this[text]);
					stringBuilder.Append(">");
				}
				return stringBuilder.ToString();
			}
		}
	}
}
