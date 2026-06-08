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

namespace Microsoft.SharePoint.Administration;

[Guid("CD0FBEA4-7E15-48cc-A5AB-E57CBA8A4E36")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPFileUrlRedirectManager : SPPersistedObject
{
	private class SPDiscoveryDictionary : ConcurrentDictionary<string, string>
	{
		public new string this[string key]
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

		public new bool TryGetValue(string key, out string value)
		{
			return base.TryGetValue(key.ToUpperInvariant(), out value);
		}

		public new bool TryRemove(string key, out string value)
		{
			return base.TryRemove(key.ToUpperInvariant(), out value);
		}

		public override string ToString()
		{
			if (base.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string key in base.Keys)
			{
				stringBuilder.Append("<");
				stringBuilder.Append(key);
				stringBuilder.Append(",");
				stringBuilder.Append(this[key]);
				stringBuilder.Append(">");
			}
			return stringBuilder.ToString();
		}
	}

	private const string FileUrlRedirectManagerName = "FileUrlRedirectManager";

	internal const int DiscoveryXMLReadingBlocksize = 75000;

	private const string DiscoverySuffix = "hosting/discovery";

	private const WopiZone DefaulFarmWopiZone = WopiZone.InternalHttps;

	private object m_ServerNameMapsLock = new object();

	private object m_DiscoveryMapLock = new object();

	private object RefreshWopiRedirLock = new object();

	[Persisted]
	private SPDiscoveryDictionary m_DiscoveryServerToActionXmlMap;

	private SPDiscoveryServerToActionsMap m_DiscoveryServerToActionsMap;

	[Persisted]
	private SPDiscoveryDictionary m_FileExtensionToServerMap;

	[Persisted]
	private SPDiscoveryDictionary m_FolderProgIdToServerMap;

	[Persisted]
	private SPDiscoveryDictionary m_ServerNameReverseHashMap;

	[Persisted]
	private string m_WopiZone;

	private SPWOPISuppressionSettingCollection m_WOPISuppressionSettings;

	private SPProofKeySetCollection m_DiscoveryProofKeys;

	[Persisted]
	private Guid m_WopiRedirChangeGuid;

	private Guid LastWopiRedirChangeGuid = Guid.Empty;

	private bool ChangeEventHandlerInitialized;

	public static SPFileUrlRedirectManager Local => SPFarm.Local.GetChild<SPFileUrlRedirectManager>("FileUrlRedirectManager");

	public bool HasDiscoveryXml => m_DiscoveryServerToActionXmlMap.Count > 0;

	internal SPDiscoveryServerToActionsMap DiscoveryServerToActionsMap
	{
		get
		{
			if (m_DiscoveryServerToActionsMap == null)
			{
				m_DiscoveryServerToActionsMap = ConvertDiscoveryXMLMapToActionMap(m_DiscoveryServerToActionXmlMap);
			}
			return m_DiscoveryServerToActionsMap;
		}
	}

	internal SPProofKeySetCollection DiscoveryProofKeys
	{
		get
		{
			SPProofKeySetCollection sPProofKeySetCollection = m_DiscoveryProofKeys;
			if (sPProofKeySetCollection == null)
			{
				sPProofKeySetCollection = (m_DiscoveryProofKeys = new SPProofKeySetCollection(this));
			}
			return sPProofKeySetCollection;
		}
	}

	internal WopiZone WOPIZone
	{
		get
		{
			if (!WopiOM.ZoneMap.TryGetValue(m_WopiZone, out var value))
			{
				return WopiZone.Invalid;
			}
			return value;
		}
		set
		{
			if (WopiOM.ReverseZoneMap.TryGetValue(value, out var _))
			{
				m_WopiZone = WopiOM.ReverseZoneMap[value];
				try
				{
					InvalidateWopiRedirCache();
					ULS.SendTraceTag(2475787u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPFileUrlRedirectManager: set WOPI zone to {0}.", m_WopiZone);
					Update();
					return;
				}
				catch (SPUpdatedConcurrencyException ex)
				{
					ULS.SendTraceTag(2192776u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update WOPI zone {0} throw exception: {1}", value, ex);
					throw;
				}
			}
			ULS.SendTraceTag(1127066u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Try to set a wopi zone " + value.ToString() + " which is not in the reverse zone map.");
		}
	}

	internal SPWOPISuppressionSettingCollection WOPISuppressionSettings
	{
		get
		{
			SPWOPISuppressionSettingCollection sPWOPISuppressionSettingCollection = m_WOPISuppressionSettings;
			if (sPWOPISuppressionSettingCollection == null)
			{
				sPWOPISuppressionSettingCollection = (m_WOPISuppressionSettings = new SPWOPISuppressionSettingCollection(this));
			}
			return sPWOPISuppressionSettingCollection;
		}
	}

	internal string WOPISuppressionSignature
	{
		get
		{
			if (WOPISuppressionSettings.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPWOPISuppressionSetting wOPISuppressionSetting in WOPISuppressionSettings)
			{
				stringBuilder.Append(SPWOPISuppressionSetting.GetWOPISuppressionSettingKey(wOPISuppressionSetting.ExtOrProgId, wOPISuppressionSetting.Action));
				stringBuilder.Append(";");
			}
			return ComputeSignature(stringBuilder.ToString());
		}
	}

	public SPFileUrlRedirectManager()
	{
		RegistChangeEventHandler();
		if (Guid.Empty == LastWopiRedirChangeGuid && Guid.Empty != m_WopiRedirChangeGuid)
		{
			LastWopiRedirChangeGuid = m_WopiRedirChangeGuid;
		}
	}

	public SPFileUrlRedirectManager(SPFarm parent)
		: base("FileUrlRedirectManager", parent)
	{
		m_DiscoveryServerToActionXmlMap = new SPDiscoveryDictionary();
		m_DiscoveryServerToActionsMap = null;
		lock (m_ServerNameMapsLock)
		{
			m_FileExtensionToServerMap = new SPDiscoveryDictionary();
			m_FolderProgIdToServerMap = new SPDiscoveryDictionary();
			m_ServerNameReverseHashMap = new SPDiscoveryDictionary();
		}
		m_WopiZone = WopiOM.ReverseZoneMap[WopiZone.InternalHttps];
		m_WopiRedirChangeGuid = Guid.NewGuid();
		LastWopiRedirChangeGuid = m_WopiRedirChangeGuid;
		RegistChangeEventHandler();
	}

	public static SPFileUrlRedirectManager Create(SPFarm farm)
	{
		SPFileUrlRedirectManager sPFileUrlRedirectManager = new SPFileUrlRedirectManager(farm);
		try
		{
			sPFileUrlRedirectManager.Update();
		}
		catch (SPUpdatedConcurrencyException ex)
		{
			ULS.SendTraceTag(2192775u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Update SPFileUrlRedirectManager to database throw exception: {0}. WOPI will not work when this happens.", ex);
		}
		return sPFileUrlRedirectManager;
	}

	internal void InvalidateCachedActions()
	{
		m_DiscoveryServerToActionsMap = null;
	}

	[Conditional("DEBUG")]
	private void ValidateCachedActionsConsistency()
	{
		if (m_DiscoveryServerToActionsMap == null || m_DiscoveryServerToActionsMap.Count == 0)
		{
			if (HasDiscoveryXml)
			{
				throw new InvalidDataException("Cached discovery data is not consistent with XMl in config DB.");
			}
			return;
		}
		SPDiscoveryServerToActionsMap sPDiscoveryServerToActionsMap = ConvertDiscoveryXMLMapToActionMap(m_DiscoveryServerToActionXmlMap);
		List<ActionEntry> list = sPDiscoveryServerToActionsMap.ToDiscoveryActions();
		List<ActionEntry> list2 = m_DiscoveryServerToActionsMap.ToDiscoveryActions();
		if (list.Count != list2.Count)
		{
			throw new InvalidDataException("Cached discovery data is not consistent with XMl in config DB.");
		}
		foreach (string key in sPDiscoveryServerToActionsMap.Keys)
		{
			List<ActionEntry> list3 = sPDiscoveryServerToActionsMap[key];
			if (!m_DiscoveryServerToActionsMap.ContainsKey(key))
			{
				throw new InvalidDataException("Cached discovery data is not consistent with XMl in config DB.");
			}
			List<ActionEntry> list4 = m_DiscoveryServerToActionsMap[key];
			foreach (ActionEntry item in list3)
			{
				if (!list4.Contains(item))
				{
					throw new InvalidDataException("Cached discovery data is not consistent with XMl in config DB.");
				}
			}
		}
	}

	internal string GetProofKeyIdForFile(string fileExtension)
	{
		if (string.IsNullOrEmpty(fileExtension))
		{
			ULS.SendTraceTag(1708947u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "WOPI Proof Keys - Can't lookup WOPI Proof Key ID for this request.  No file extension!");
			return null;
		}
		if (!m_FileExtensionToServerMap.TryGetValue(fileExtension, out var value))
		{
			ULS.SendTraceTag(1708948u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "WOPI Proof Keys - Unrecognized file extension: {0}", fileExtension);
			return null;
		}
		SPPersistedProofKeySet proofKeysForServer = GetProofKeysForServer(value);
		if (proofKeysForServer == null)
		{
			ULS.SendTraceTag(2371929u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "WOPI Proof Keys - Couldn't find Proof Keys for this server: {0}", value);
			return null;
		}
		return proofKeysForServer.ServerHash;
	}

	internal string GetProofKeyIdForFolder(string progId)
	{
		if (string.IsNullOrEmpty(progId))
		{
			ULS.SendTraceTag(1708949u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "WOPI Proof Keys - Can't lookup WOPI Proof Key ID for this request.  No folder Prog ID!");
			return null;
		}
		if (!m_FolderProgIdToServerMap.TryGetValue(progId, out var value))
		{
			ULS.SendTraceTag(1708950u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "WOPI Proof Keys - Unrecognized folder progId: {0}", progId);
			return null;
		}
		SPPersistedProofKeySet proofKeysForServer = GetProofKeysForServer(value);
		if (proofKeysForServer == null)
		{
			ULS.SendTraceTag(2371930u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "WOPI Proof Keys - Couldn't find Proof Keys for this server: {0}", value);
			return null;
		}
		return proofKeysForServer.ServerHash;
	}

	internal SPPersistedProofKeySet LookupProofKeysById(string proofKeyId)
	{
		if (!m_ServerNameReverseHashMap.TryGetValue(proofKeyId, out var value))
		{
			ULS.SendTraceTag(1967360u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Can't lookup WOPI Proof Keys for this request.  Unrecognized ProofKeyId found in AppContext: '{0}'", proofKeyId);
			return null;
		}
		SPPersistedProofKeySet proofKeysForServer = GetProofKeysForServer(value);
		if (proofKeysForServer == null)
		{
			ULS.SendTraceTag(1967361u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Can't lookup WOPI Proof Keys for this request.  Proof keys not found for server: '{0}'", value);
			return null;
		}
		return proofKeysForServer;
	}

	internal SPPersistedProofKeySet GetProofKeysForServer(string serverName)
	{
		return GetChild<SPPersistedProofKeySet>(SPPersistedProofKeySet.NameFromServerName(serverName));
	}

	public bool RefreshProofKeysViaDiscovery(SPPersistedProofKeySet proofKeys)
	{
		string serverName = proofKeys.ServerName;
		string text = proofKeys.DiscoveryEndpoint;
		bool flag;
		Uri uri;
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1708951u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Rerunning WOPI Discovery: No Discovery Endpoint computed yet for server {0}.  Trying HTTPS then HTTP", serverName);
			flag = true;
			uri = FullDiscoveryUri(serverName, https: true);
		}
		else
		{
			flag = false;
			uri = new Uri(text);
		}
		FileUrlRedirectResponse fileUrlRedirectResponse = LoadDiscoveryXMLFromAddress(uri, serverName, null, proofKeyRefresh: true);
		if (fileUrlRedirectResponse != FileUrlRedirectResponse.Success && flag)
		{
			ULS.SendTraceTag(1708952u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Rerunning WOPI Discovery: HTTPS failed for server {0}.  Trying HTTP instead", serverName);
			uri = FullDiscoveryUri(serverName, https: false);
			fileUrlRedirectResponse = LoadDiscoveryXMLFromAddress(uri, serverName, null, proofKeyRefresh: true);
		}
		if (fileUrlRedirectResponse != FileUrlRedirectResponse.Success)
		{
			ULS.SendTraceTag(1708953u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Rerunning WOPI Discovery Failure: Could not load new WOPI Proof Keys for server {0} against Discovery Endpoint {1}", serverName, text);
			return false;
		}
		if (flag)
		{
			text = uri.AbsoluteUri;
			ULS.SendTraceTag(1708954u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Rerunning WOPI Discovery: Rediscovery succeeded for server {0} against endpoint {1}", serverName, text);
			try
			{
				proofKeys.DiscoveryEndpoint = text;
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				ULS.SendTraceTag(2192777u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update DiscoveryEndpoint throw exception: {0}", ex);
				return false;
			}
		}
		SPPersistedProofKeySet proofKeysForServer = GetProofKeysForServer(serverName);
		if (proofKeysForServer == null)
		{
			ULS.SendTraceTag(1708955u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Rerunning WOPI Discovery Failure: LoadDiscoveryXMLFromAddress reported success, but we can't find the refreshed WOPI proof keys for server {0}", serverName);
			return false;
		}
		ULS.SendTraceTag(1708956u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Rerunning WOPI Discovery: Loaded Old/Current Public Keys for server {0} against WOPI Discovery Endpoint {1}: \n{2}  /  \n{3}", serverName, text, proofKeysForServer.Old, proofKeysForServer.Current);
		return true;
	}

	public FileUrlRedirectResponse LoadDiscoveryXMLFromServer(string serverName, ActionEntry filter, bool allowHttp = false)
	{
		try
		{
			Uri uri = null;
			Uri discoveryUri = FullDiscoveryUri(serverName, https: true);
			if (allowHttp)
			{
				uri = FullDiscoveryUri(serverName, https: false);
			}
			FileUrlRedirectResponse fileUrlRedirectResponse = FileUrlRedirectResponse.Fail;
			fileUrlRedirectResponse = LoadDiscoveryXMLFromAddress(discoveryUri, serverName, filter);
			if (fileUrlRedirectResponse == FileUrlRedirectResponse.Success)
			{
				return fileUrlRedirectResponse;
			}
			if (uri != null)
			{
				fileUrlRedirectResponse = LoadDiscoveryXMLFromAddress(uri, serverName, filter);
			}
			return fileUrlRedirectResponse;
		}
		catch (UriFormatException)
		{
			return FileUrlRedirectResponse.UrlInvalid;
		}
	}

	private FileUrlRedirectResponse LoadDiscoveryXMLFromAddress(Uri discoveryUri, string serverName, ActionEntry filter = null, bool proofKeyRefresh = false)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		FileUrlRedirectResponse fileUrlRedirectResponse;
		try
		{
			ULS.SendTraceTag(2117639u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "LoadDiscoveryXMLFromAddress: Begin");
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(discoveryUri);
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = httpWebResponse.GetResponseStream();
			StreamReader inputStream = new StreamReader(responseStream);
			fileUrlRedirectResponse = LoadDiscoveryXML(inputStream, serverName, filter, discoveryUri.AbsoluteUri, proofKeyRefresh);
		}
		catch (WebException ex)
		{
			HttpWebResponse httpWebResponse = (HttpWebResponse)ex.Response;
			if (httpWebResponse != null)
			{
				ULS.SendTraceTag(1430812u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "LoadDiscoveryXMLFromAddress getting HTTP response failed with status code " + httpWebResponse.StatusCode);
				fileUrlRedirectResponse = ((httpWebResponse.StatusCode == HttpStatusCode.NotFound) ? FileUrlRedirectResponse.WebRequestNotFound : ((httpWebResponse.StatusCode != HttpStatusCode.Unauthorized) ? FileUrlRedirectResponse.Fail : FileUrlRedirectResponse.WebRequestUnauthorized));
			}
			else
			{
				ULS.SendTraceTag(1627422u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "LoadDiscoveryXMLFromAddress getting HTTP response failed");
				fileUrlRedirectResponse = FileUrlRedirectResponse.NoWebResponse;
			}
		}
		ULS.SendTraceTag(2117640u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "LoadDiscoveryXMLFromAddress: End [result={0}, elapsed time (ms)={1}]", fileUrlRedirectResponse, stopwatch.ElapsedMilliseconds);
		return fileUrlRedirectResponse;
	}

	public FileUrlRedirectResponse LoadDiscoveryXMLFromFile(string fileName, string serverName, ActionEntry filter, bool allowHttp = false)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		FileUrlRedirectResponse fileUrlRedirectResponse;
		try
		{
			ULS.SendTraceTag(2117641u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "LoadDiscoveryXMLFromFile: Begin");
			if (string.IsNullOrEmpty(serverName))
			{
				ULS.SendTraceTag(1415045u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "LoadDiscoveryXMLFromFile: ServerName should be specified even when load discovery info from a file.");
				fileUrlRedirectResponse = FileUrlRedirectResponse.Fail;
			}
			else
			{
				using StreamReader inputStream = new StreamReader(fileName);
				string discoveryEndpoint = (allowHttp ? string.Empty : FullDiscoveryUri(serverName, https: true).AbsoluteUri);
				fileUrlRedirectResponse = LoadDiscoveryXML(inputStream, serverName, filter, discoveryEndpoint);
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(2117642u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "LoadDiscoveryXMLFromFile: Failed. Tried an invalid filename. [Exception: {0}]", ex.Message);
			fileUrlRedirectResponse = FileUrlRedirectResponse.FileNameInvalid;
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendTraceTag(2117643u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "LoadDiscoveryXMLFromFile: Failed. File not found. [Exception: {0}]", ex2.Message);
			fileUrlRedirectResponse = FileUrlRedirectResponse.FileNotFound;
		}
		catch (DirectoryNotFoundException ex3)
		{
			ULS.SendTraceTag(2117644u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "LoadDiscoveryXMLFromFile: Failed. Directory not found. [Exception: {0}]", ex3.Message);
			fileUrlRedirectResponse = FileUrlRedirectResponse.FileNotFound;
		}
		catch (IOException ex4)
		{
			ULS.SendTraceTag(2117645u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "LoadDiscoveryXMLFromFile: Failed.  The flename was invalid. [Exception: {0}]", ex4.Message);
			fileUrlRedirectResponse = FileUrlRedirectResponse.FileNameInvalid;
		}
		ULS.SendTraceTag(2117646u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "LoadDiscoveryXMLFromFile: End [result={0}, elapsed time (ms)={1}]", fileUrlRedirectResponse, stopwatch.ElapsedMilliseconds);
		return fileUrlRedirectResponse;
	}

	public FileUrlRedirectResponse LoadDiscoveryXML(StreamReader inputStream, string serverName, ActionEntry filter, string discoveryEndpoint, bool proofKeyRefresh = false)
	{
		ULS.SendTraceTag(1708957u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Loading {0} Discovery XML for server {1}", proofKeyRefresh ? "Proof Key Refresh" : "initial", serverName);
		DiscoveryDataTypes dataTypes = (proofKeyRefresh ? DiscoveryDataTypes.ProofKeys : DiscoveryDataTypes.All);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WACDiscoveryUpdate))
		{
			dataTypes = DiscoveryDataTypes.All;
		}
		FileUrlRedirectResponse discoveryDataFromStream = GetDiscoveryDataFromStream(inputStream, dataTypes, out var discoveryData);
		if (discoveryDataFromStream != FileUrlRedirectResponse.Success)
		{
			ULS.SendTraceTag(1708958u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Failed to parse the Discovery Data from the given input stream for serverName {0}", serverName);
			return discoveryDataFromStream;
		}
		lock (m_DiscoveryMapLock)
		{
			using SPDiscoveryActionsCacheWrapper sPDiscoveryActionsCacheWrapper = new SPDiscoveryActionsCacheWrapper(this);
			string actionXmlToAdd = string.Empty;
			Dictionary<string, bool> fileExtensions = new Dictionary<string, bool>();
			Dictionary<string, bool> progIds = new Dictionary<string, bool>();
			bool flag = discoveryData.Actions.Count > 0;
			if (flag)
			{
				WopiAction wopiAction = filter?.Action ?? WopiAction.Invalid;
				string text = ((filter == null) ? string.Empty : filter.Extension);
				string text2 = ((filter == null) ? string.Empty : filter.ProgId);
				string text3 = ((filter == null) ? string.Empty : filter.App);
				ULS.SendTraceTag(1708959u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Filtering Actions: extension={0}, progid={1}, action={2}, appName={3}", text, text2, (wopiAction == WopiAction.Invalid) ? "Invalid" : WopiOM.ReverseActionMap[wopiAction], text3);
				List<ActionEntry> actionsToAdd = discoveryData.Actions.FindAll(ActionEntry.FindActionEntry(text3, WopiZone.Invalid, wopiAction, text, text2, WopiCapability.Invalid));
				discoveryDataFromStream = AddActionsToCache(serverName, actionsToAdd, out actionXmlToAdd, out fileExtensions, out progIds);
				if (discoveryDataFromStream != FileUrlRedirectResponse.Success)
				{
					ULS.SendTraceTag(1708960u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Failed to generate the ActionXML to add from the Discovery Data for server {0}", serverName);
					return discoveryDataFromStream;
				}
			}
			ProofKeySet proofKeys = discoveryData.ProofKeys;
			if (proofKeys != null)
			{
				discoveryDataFromStream = ValidateProofKeysToAdd(proofKeyRefresh, serverName, proofKeys);
				if (discoveryDataFromStream != FileUrlRedirectResponse.Success)
				{
					ULS.SendTraceTag(1708961u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Failed to get valid Proof Keys to add from the Discovery XML for server {0}", serverName);
					return discoveryDataFromStream;
				}
			}
			if (flag)
			{
				m_DiscoveryServerToActionXmlMap[serverName] = actionXmlToAdd;
				ULS.SendTraceTag(1708962u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Updated Action XML for server {0}", serverName);
				List<string> list = new List<string>(fileExtensions.Count);
				List<string> list2 = new List<string>(progIds.Count);
				foreach (string key in fileExtensions.Keys)
				{
					m_FileExtensionToServerMap[key] = serverName;
					list.Add(key);
				}
				foreach (string key2 in progIds.Keys)
				{
					m_FolderProgIdToServerMap[key2] = serverName;
					list2.Add(key2);
				}
				ULS.SendTraceTag(1708963u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Associating file extensions {0} and prog IDs {1} with server {2}", string.Join(", ", list), string.Join(", ", list2), serverName);
			}
			bool flag2 = false;
			if (proofKeys != null)
			{
				SPPersistedProofKeySet proofKeysForServer = GetProofKeysForServer(serverName);
				if (proofKeysForServer != null)
				{
					try
					{
						proofKeysForServer.UpdateKeyData(proofKeys);
					}
					catch (SPUpdatedConcurrencyException ex)
					{
						ULS.SendTraceTag(2192778u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update ProofKey throw exception: {0}", ex);
						return FileUrlRedirectResponse.Concurrent;
					}
					ULS.SendTraceTag(1708992u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Verified the ProofKeys are up to date for server {0}", serverName);
				}
				else
				{
					flag2 = true;
					SPPersistedProofKeySet sPPersistedProofKeySet = new SPPersistedProofKeySet(serverName, proofKeys, discoveryEndpoint);
					m_ServerNameReverseHashMap[sPPersistedProofKeySet.ServerHash] = serverName;
					try
					{
						sPPersistedProofKeySet.Update();
					}
					catch (SPUpdatedConcurrencyException ex2)
					{
						ULS.SendTraceTag(2192779u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update new ProofKey to database throw exception: {0}", ex2);
						return FileUrlRedirectResponse.Concurrent;
					}
					ULS.SendTraceTag(1708993u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Added ProofKeys for server {0} for the first time", serverName);
				}
			}
			try
			{
				if (flag || flag2)
				{
					if (flag)
					{
						InvalidateWopiRedirCache();
					}
					ULS.SendTraceTag(2475788u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPFileUrlRedirectManager.LoadDiscoveryXML: commit changes.");
					Update();
				}
			}
			catch (SPUpdatedConcurrencyException ex3)
			{
				ULS.SendTraceTag(2192780u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update discovery data to database throw exception: {0}", ex3);
				return FileUrlRedirectResponse.Concurrent;
			}
			sPDiscoveryActionsCacheWrapper.ShouldInvalidateCache = false;
		}
		if (base.Farm.TimerService.JobDefinitions.GetValue<SPRerunDiscoveryJobDefinition>("job-rerun-discovery") == null)
		{
			ULS.SendTraceTag(1680144u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Creating a new SPRerunDiscoveryJobDefinition instance to run every thirty minutes");
			SPRerunDiscoveryJobDefinition sPRerunDiscoveryJobDefinition = new SPRerunDiscoveryJobDefinition();
			sPRerunDiscoveryJobDefinition.Schedule = SPRerunDiscoveryJobDefinition.HalfHourly;
			try
			{
				sPRerunDiscoveryJobDefinition.Update();
			}
			catch (SPUpdatedConcurrencyException ex4)
			{
				ULS.SendTraceTag(2192781u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update re-discovery job definition to database throw exception: {0}", ex4);
			}
		}
		return FileUrlRedirectResponse.Success;
	}

	private FileUrlRedirectResponse ValidateProofKeysToAdd(bool proofKeyRefresh, string serverName, ProofKeySet proofKeysToAdd)
	{
		if (string.IsNullOrEmpty(serverName))
		{
			ULS.SendTraceTag(1708994u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "serverName must not be empty when add new WOPI Proof Keys");
			return FileUrlRedirectResponse.InvalidProofKeyInput;
		}
		if (proofKeysToAdd == null)
		{
			ULS.SendTraceTag(1708995u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Trying to add null ProofKeys to serverName {0}", serverName);
			return FileUrlRedirectResponse.InvalidProofKeyInput;
		}
		if (proofKeyRefresh && GetProofKeysForServer(serverName) == null)
		{
			ULS.SendTraceTag(1708996u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Error Refreshing Proof Keys:  Existing ProofKeys not found for ServerName {0}", serverName);
			return FileUrlRedirectResponse.ProofKeysError;
		}
		return FileUrlRedirectResponse.Success;
	}

	private FileUrlRedirectResponse AddActionsToCache(string serverName, List<ActionEntry> actionsToAdd, out string actionXmlToAdd, out Dictionary<string, bool> fileExtensions, out Dictionary<string, bool> progIds)
	{
		actionXmlToAdd = string.Empty;
		fileExtensions = new Dictionary<string, bool>();
		progIds = new Dictionary<string, bool>();
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WACDiscoveryUpdate);
		if (string.IsNullOrEmpty(serverName))
		{
			ULS.SendTraceTag(918043u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Server should not be empty when add new WOPI applications");
			return FileUrlRedirectResponse.Fail;
		}
		if (actionsToAdd == null || actionsToAdd.Count == 0)
		{
			ULS.SendTraceTag(1708997u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "No Action Entries found in the Discovery Data for serverName {0}", serverName);
			return FileUrlRedirectResponse.NoInput;
		}
		if (m_DiscoveryServerToActionsMap == null)
		{
			ULS.SendTraceTag(2413728u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "m_DiscoveryServerToActionsMap is null!  \nIs this instance of SPFileUrlRedirectManager the same as returned by the Config DB? {0}", (this == Local) ? "YES" : "NO");
			return FileUrlRedirectResponse.Fail;
		}
		if (!m_DiscoveryServerToActionsMap.ContainsKey(serverName))
		{
			m_DiscoveryServerToActionsMap[serverName] = new List<ActionEntry>();
		}
		if (m_DiscoveryServerToActionsMap[serverName] == null)
		{
			ULS.SendTraceTag(2413729u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Replacing null entry for server {0} in m_DiscoveryServerToActionsMap with an empty List.", serverName);
			m_DiscoveryServerToActionsMap[serverName] = new List<ActionEntry>();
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
			list = m_DiscoveryServerToActionsMap[serverName];
			list2 = m_DiscoveryServerToActionsMap.ToDiscoveryActions();
		}
		foreach (ActionEntry item in actionsToAdd)
		{
			if (!flag || !ShouldExcludeFromSPO(item.App, item.Extension, item.Action))
			{
				if (list2.Find(ActionEntry.FindActionEntry(item)) != null)
				{
					ULS.SendTraceTag(1627424u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Action exists already: {0} ({1}{2}) - {3}", item.App, item.FixedExtension, item.ProgId, item.Action);
					return FileUrlRedirectResponse.WOPIApplicationConflict;
				}
				list.Add(item);
				list2.Add(item);
				string fixedExtension = item.FixedExtension;
				if (!string.IsNullOrEmpty(fixedExtension))
				{
					fileExtensions[fixedExtension] = true;
				}
				string progId = item.ProgId;
				if (!string.IsNullOrEmpty(progId))
				{
					progIds[progId] = true;
				}
			}
		}
		if (flag)
		{
			m_DiscoveryServerToActionsMap[serverName] = list;
		}
		List<ActionEntry> actions = m_DiscoveryServerToActionsMap[serverName];
		string text = WopiOM.GenerateDiscoveryXml(new DiscoveryData(actions));
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(918044u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Generate discovery XML from discovery Data fail.");
			return FileUrlRedirectResponse.Fail;
		}
		actionXmlToAdd = text;
		return FileUrlRedirectResponse.Success;
	}

	private bool ShouldExcludeFromSPO(string app, string extension, WopiAction action)
	{
		bool result = false;
		if (app == "WordPdf" && extension == "pdf")
		{
			result = true;
			if (action == WopiAction.ImagePreview || action == WopiAction.InteractivePreview)
			{
				result = false;
			}
		}
		return result;
	}

	internal FileUrlRedirectResponse RemoveWopiBinding(SPDiscoveryServerToActionsMap mapToDelete)
	{
		ULS.SendTraceTag(2475789u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPFileUrlRedirectManager.RemoveWopiBinding: begin");
		if (mapToDelete.Count == 0)
		{
			ULS.SendTraceTag(2117647u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "RemoveWopiBinding: Didn't specify a WOPI Application to remove");
			return FileUrlRedirectResponse.NoInput;
		}
		if (!HasDiscoveryXml)
		{
			ULS.SendTraceTag(2117648u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "RemoveWopiBinding: Don't have discovery XML");
			return FileUrlRedirectResponse.WOPIApplicationNotExist;
		}
		lock (m_DiscoveryMapLock)
		{
			using SPDiscoveryActionsCacheWrapper sPDiscoveryActionsCacheWrapper = new SPDiscoveryActionsCacheWrapper(this);
			foreach (string key in mapToDelete.Keys)
			{
				List<ActionEntry> list = mapToDelete[key];
				if (list == null || list.Count == 0)
				{
					ULS.SendTraceTag(2117649u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "RemoveWopiBinding: Didn't specify an Action to remove");
					throw new SPException(SPResource.GetString("GenericUnexpectedError"));
				}
				if (!m_DiscoveryServerToActionsMap.ContainsKey(key))
				{
					ULS.SendTraceTag(2117650u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "RemoveWopiBinding: WOPI application doesn't exist for currentServer={0}", key);
					return FileUrlRedirectResponse.WOPIApplicationNotExist;
				}
				List<ActionEntry> list2 = m_DiscoveryServerToActionsMap[key];
				foreach (ActionEntry item in list)
				{
					ActionEntry actionEntry = list2.Find(ActionEntry.FindActionEntry(item));
					if (actionEntry != null)
					{
						list2.Remove(actionEntry);
						continue;
					}
					ULS.SendTraceTag(2117651u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "RemoveWopiBinding: {0} couldn't be found", item);
					return FileUrlRedirectResponse.WOPIApplicationNotExist;
				}
				m_DiscoveryServerToActionsMap[key] = list2;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string key2 in mapToDelete.Keys)
			{
				List<ActionEntry> list3 = m_DiscoveryServerToActionsMap[key2];
				string value = string.Empty;
				if (list3.Count > 0)
				{
					value = WopiOM.GenerateDiscoveryXml(new DiscoveryData(list3));
					if (string.IsNullOrEmpty(value))
					{
						ULS.SendTraceTag(918046u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "RemoveWopiBinding: Generate discovery XML from discovery Data fail.");
						return FileUrlRedirectResponse.Fail;
					}
				}
				dictionary[key2] = value;
			}
			foreach (string key3 in mapToDelete.Keys)
			{
				string value2 = dictionary[key3];
				if (string.IsNullOrEmpty(value2))
				{
					ULS.SendTraceTag(2117652u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "RemoveWopiBinding: Updating discovery for server={0}", key3);
					RemoveDiscoveryServer(key3);
				}
				else
				{
					m_DiscoveryServerToActionXmlMap[key3] = value2;
				}
			}
			try
			{
				InvalidateWopiRedirCache();
				ULS.SendTraceTag(2475790u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPFileUrlRedirectManager.RemoveWopiBinding: commit changes.");
				Update();
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				ULS.SendTraceTag(2192782u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update after removing discovery data throw exception: {0}", ex);
				return FileUrlRedirectResponse.Concurrent;
			}
			sPDiscoveryActionsCacheWrapper.ShouldInvalidateCache = false;
			return FileUrlRedirectResponse.Success;
		}
	}

	private void RemoveDiscoveryServer(string serverToRemove)
	{
		if (!m_DiscoveryServerToActionXmlMap.TryRemove(serverToRemove, out var _))
		{
			ULS.SendTraceTag(2208859u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Remove action XML for server {0} failed", serverToRemove);
		}
		SPPersistedProofKeySet proofKeysForServer = GetProofKeysForServer(serverToRemove);
		if (proofKeysForServer != null)
		{
			proofKeysForServer.Delete();
		}
		lock (m_ServerNameMapsLock)
		{
			List<string> list = new List<string>();
			foreach (string key in m_FileExtensionToServerMap.Keys)
			{
				if (m_FileExtensionToServerMap[key].Equals(serverToRemove, StringComparison.OrdinalIgnoreCase))
				{
					list.Add(key);
				}
			}
			string value2;
			foreach (string item in list)
			{
				if (!m_FileExtensionToServerMap.TryRemove(item, out value2))
				{
					ULS.SendTraceTag(2208860u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Remove FileExtensionToServerMap for extension {0} failed", item);
				}
			}
			List<string> list2 = new List<string>();
			foreach (string key2 in m_FolderProgIdToServerMap.Keys)
			{
				if (m_FolderProgIdToServerMap[key2].Equals(serverToRemove, StringComparison.OrdinalIgnoreCase))
				{
					list2.Add(key2);
				}
			}
			foreach (string item2 in list2)
			{
				if (!m_FolderProgIdToServerMap.TryRemove(item2, out value2))
				{
					ULS.SendTraceTag(2208861u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Remove FolderProgIdToServerMap for prog id {0} failed", item2);
				}
			}
			if (proofKeysForServer != null && !m_ServerNameReverseHashMap.TryRemove(proofKeysForServer.ServerHash, out value2))
			{
				ULS.SendTraceTag(2208862u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "Remove ServerNameReverseHashMap for server name {0} failed", serverToRemove);
			}
		}
	}

	internal FileUrlRedirectResponse RemoveAllWopiBindings()
	{
		ULS.SendTraceTag(2475791u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPFileUrlRedirectManager.RemoveAllWopiBindings: begin.");
		lock (m_DiscoveryMapLock)
		{
			m_DiscoveryServerToActionXmlMap = new SPDiscoveryDictionary();
			m_DiscoveryServerToActionsMap = null;
			List<Guid> list = new List<Guid>();
			foreach (SPPersistedProofKeySet discoveryProofKey in DiscoveryProofKeys)
			{
				list.Add(discoveryProofKey.Id);
			}
			foreach (Guid item in list)
			{
				DiscoveryProofKeys.Remove(item);
			}
			lock (m_ServerNameMapsLock)
			{
				m_FileExtensionToServerMap = new SPDiscoveryDictionary();
				m_FolderProgIdToServerMap = new SPDiscoveryDictionary();
				m_ServerNameReverseHashMap = new SPDiscoveryDictionary();
			}
			try
			{
				InvalidateWopiRedirCache();
				ULS.SendTraceTag(2475792u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPFileUrlRedirectManager.RemoveAllWopiBindings: commit changes");
				Update();
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				ULS.SendTraceTag(2192783u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update after removing all discovery data throw exception: {0}", ex);
				return FileUrlRedirectResponse.Concurrent;
			}
			return FileUrlRedirectResponse.Success;
		}
	}

	public FileUrlRedirectResponse SetWopiBinding(SPDiscoveryServerToActionsMap mapToSet, bool addIfNotExist = false)
	{
		ULS.SendTraceTag(2475793u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPFileUrlRedirectManager.SetWopiBinding: begin.");
		if (mapToSet.Count == 0)
		{
			ULS.SendTraceTag(2117653u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "SetWopiBinding: Didn't provide any input");
			return FileUrlRedirectResponse.NoInput;
		}
		lock (m_DiscoveryMapLock)
		{
			using SPDiscoveryActionsCacheWrapper sPDiscoveryActionsCacheWrapper = new SPDiscoveryActionsCacheWrapper(this);
			foreach (string key in mapToSet.Keys)
			{
				if (!m_DiscoveryServerToActionsMap.ContainsKey(key))
				{
					ULS.SendTraceTag(2117654u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "SetWopiBinding: No discovery XML for server={0}", key);
					return FileUrlRedirectResponse.WOPIApplicationNotExist;
				}
				List<ActionEntry> list = m_DiscoveryServerToActionsMap[key];
				foreach (ActionEntry item in mapToSet[key])
				{
					ActionEntry actionEntry = list.Find(ActionEntry.FindActionEntry(item));
					if (actionEntry != null)
					{
						list.Remove(actionEntry);
					}
					else if (!addIfNotExist)
					{
						ULS.SendTraceTag(2117655u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SetWopiBinding: {0}, didn't exist and we were told not to add it", item);
						return FileUrlRedirectResponse.WOPIApplicationNotExist;
					}
					list.Add(item);
				}
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string key2 in mapToSet.Keys)
			{
				List<ActionEntry> actions = m_DiscoveryServerToActionsMap[key2];
				string value = WopiOM.GenerateDiscoveryXml(new DiscoveryData(actions));
				if (string.IsNullOrEmpty(value))
				{
					ULS.SendTraceTag(1627425u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "SetWopiBinding: Generate discovery XML from discovery Data fail.");
					return FileUrlRedirectResponse.Fail;
				}
				dictionary[key2] = value;
			}
			foreach (string key3 in mapToSet.Keys)
			{
				string value2 = dictionary[key3];
				m_DiscoveryServerToActionXmlMap[key3] = value2;
				ULS.SendTraceTag(2117656u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SetWopiBinding: Adding WOPI Action for server {0}.", key3);
			}
			try
			{
				InvalidateWopiRedirCache();
				ULS.SendTraceTag(2475794u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPFileUrlRedirectManager.SetWopiBinding: commit changes.");
				Update();
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				ULS.SendTraceTag(2192784u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Update after setting discovery data throw exception: {0}", ex);
				return FileUrlRedirectResponse.Concurrent;
			}
			sPDiscoveryActionsCacheWrapper.ShouldInvalidateCache = false;
			return FileUrlRedirectResponse.Success;
		}
	}

	private void InvalidateWopiRedirCache()
	{
		m_WopiRedirChangeGuid = Guid.NewGuid();
	}

	private void OnConfigurationChanged(object sender, SPConfigurationChangeEventArgs eventArgs)
	{
		if (eventArgs == null || null == eventArgs.Farm)
		{
			return;
		}
		if (eventArgs.ObjectId == base.Id && eventArgs.ChangeEvent == SPPersistedObjectChangeEvent.Change)
		{
			RefreshWopiDefaultClickCache();
		}
		else if (eventArgs.ChangeEvent == SPPersistedObjectChangeEvent.Create)
		{
			SPWOPISuppressionSetting sPWOPISuppressionSetting = eventArgs.Farm.GetObject(eventArgs.ObjectId) as SPWOPISuppressionSetting;
			if (null != sPWOPISuppressionSetting)
			{
				sPWOPISuppressionSetting.RefreshWopiDefaultClickCache(isCreate: true);
			}
		}
	}

	private void RefreshWopiDefaultClickCache()
	{
		if (!SPWOPIHost.AttemptedGetWopiRedirectXml || !(m_WopiRedirChangeGuid != LastWopiRedirChangeGuid))
		{
			return;
		}
		lock (RefreshWopiRedirLock)
		{
			if (m_WopiRedirChangeGuid != LastWopiRedirChangeGuid)
			{
				using SPRequest sPRequest = SPFarm.RequestNoAuth;
				ULS.SendTraceTag(2475795u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Refresh default-click cache for WOPI, because WOPI bindings have changed.");
				sPRequest.RefreshWOPIRedir();
			}
			LastWopiRedirChangeGuid = m_WopiRedirChangeGuid;
		}
	}

	private void RegistChangeEventHandler()
	{
		if (!ChangeEventHandlerInitialized)
		{
			SPFarm.ObjectCreated += OnConfigurationChanged;
			SPFarm.ObjectChanged += OnConfigurationChanged;
			ChangeEventHandlerInitialized = true;
		}
	}

	private static Uri FullDiscoveryUri(string serverName, bool https)
	{
		string text = (https ? "https://" : "http://");
		return new Uri(text + serverName + "/hosting/discovery");
	}

	public FileUrlRedirectResponse GetDiscoveryDataFromStream(StreamReader inputStream, DiscoveryDataTypes dataTypes, out DiscoveryData discoveryData)
	{
		using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		using (SPTextWriter sPTextWriter = new SPTextWriter(sPChunkedStringBuffer, CultureInfo.InvariantCulture))
		{
			char[] buffer = new char[75000];
			int count;
			while ((count = inputStream.ReadBlock(buffer, 0, 75000)) > 0)
			{
				sPTextWriter.Write(buffer, 0, count);
			}
			sPTextWriter.Flush();
		}
		using SPXmlTextReader inputStream2 = new SPXmlTextReader(sPChunkedStringBuffer);
		return ParseAndValidateDiscoveryXML(inputStream2, dataTypes, out discoveryData);
	}

	public FileUrlRedirectResponse GetDiscoveryDataFromString(string input, DiscoveryDataTypes dataTypes, out DiscoveryData discoveryData)
	{
		if (string.IsNullOrEmpty(input))
		{
			discoveryData = new DiscoveryData();
			return FileUrlRedirectResponse.NoInput;
		}
		using MemoryStream stream = new MemoryStream(WopiOM.DiscoveryXMLEncoding.GetBytes(input));
		using StreamReader inputStream = new StreamReader(stream, WopiOM.DiscoveryXMLEncoding);
		return GetDiscoveryDataFromStream(inputStream, dataTypes, out discoveryData);
	}

	private SPDiscoveryServerToActionsMap ConvertDiscoveryXMLMapToActionMap(SPDiscoveryDictionary serverToActionXmlMap)
	{
		SPDiscoveryServerToActionsMap sPDiscoveryServerToActionsMap = new SPDiscoveryServerToActionsMap();
		if (serverToActionXmlMap.Count == 0)
		{
			return sPDiscoveryServerToActionsMap;
		}
		foreach (string key in serverToActionXmlMap.Keys)
		{
			DiscoveryData discoveryData = WopiOM.ParseDiscoveryXml(serverToActionXmlMap[key], DiscoveryDataTypes.Actions);
			if (!discoveryData.ContainsDataTypes(DiscoveryDataTypes.Actions))
			{
				throw new SPException(SPResource.GetString("ParseDiscoveryXMLFail"));
			}
			sPDiscoveryServerToActionsMap[key] = discoveryData.Actions;
		}
		return sPDiscoveryServerToActionsMap;
	}

	public static bool HasWopiBinding()
	{
		if (Local != null)
		{
			return Local.HasDiscoveryXml;
		}
		return false;
	}

	private string ComputeSignature(string plainText)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(plainText);
		byte[] array = new SHA256CryptoServiceProvider().ComputeHash(bytes);
		return BitConverter.ToString(array);
	}

	internal FileUrlRedirectResponse ParseAndValidateDiscoveryXML(SPXmlTextReader inputStream, DiscoveryDataTypes dataTypes, out DiscoveryData discoveryData)
	{
		try
		{
			discoveryData = WopiOM.ParseDiscoveryXml(inputStream, dataTypes);
		}
		catch (XmlException)
		{
			discoveryData = new DiscoveryData();
			return FileUrlRedirectResponse.ParseXMLFail;
		}
		if (!discoveryData.ContainsDataTypes(dataTypes))
		{
			return FileUrlRedirectResponse.ParseXMLFail;
		}
		return FileUrlRedirectResponse.Success;
	}
}
