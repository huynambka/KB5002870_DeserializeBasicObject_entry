using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientSideDevCookieDebugComponentProvider
{
	private static readonly Guid UseUberManifestKillSwitch = new Guid("{F18E119F-10BB-4835-BD87-474B48E6E770}");

	private static readonly Guid DoNotThrowOnComponentNotFoundKillSwitch = new Guid("{6DAA12A0-7F35-498A-94E8-36A3B4D15DB0}");

	private IClientSideDevCookie devCookie;

	private string buildId;

	private HashSet<string> componentIds;

	private bool isInitialized;

	private SPFirstPartyProjects firstPartyProjects;

	internal bool ShouldLoadManifest => buildId != null;

	internal bool IsLoadingSpecifiedComponents
	{
		get
		{
			if (componentIds != null)
			{
				return componentIds.Count > 0;
			}
			return false;
		}
	}

	private SPFirstPartyProjects SPFirstPartyProjects
	{
		get
		{
			if (firstPartyProjects == null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[2] { buildId, "sp-client_index" });
				string clientSideComponentManifestJsonByBuildId = GetClientSideComponentManifestJsonByBuildId(text);
				if (string.IsNullOrEmpty(clientSideComponentManifestJsonByBuildId))
				{
					ULS.SendTraceTag(36540879u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Could not find project index {0}", new object[1] { text }));
					throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
				}
				SPFirstPartyProjectIndex sPFirstPartyProjectIndex = JsonConvert.DeserializeObject<SPFirstPartyProjectIndex>(clientSideComponentManifestJsonByBuildId);
				if (sPFirstPartyProjectIndex == null || sPFirstPartyProjectIndex.ProjectMap == null)
				{
					ULS.SendTraceTag(36540883u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Could not deserialize project index");
					throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
				}
				if (!sPFirstPartyProjectIndex.ProjectMap.TryGetValue("default", out var value))
				{
					ULS.SendTraceTag(36540882u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Could not find project in project index");
					throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
				}
				string text2 = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[2] { buildId, value });
				string clientSideComponentManifestJsonByBuildId2 = GetClientSideComponentManifestJsonByBuildId(text2);
				if (string.IsNullOrEmpty(clientSideComponentManifestJsonByBuildId2))
				{
					ULS.SendTraceTag(36540880u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Uber manifests id {0} does not exist", text2);
					throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
				}
				firstPartyProjects = JsonConvert.DeserializeObject<SPFirstPartyProjects>(clientSideComponentManifestJsonByBuildId2);
				if (firstPartyProjects == null)
				{
					ULS.SendTraceTag(36540881u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Could not deserialize projects");
					throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
				}
			}
			return firstPartyProjects;
		}
	}

	internal SPClientSideDevCookieDebugComponentProvider()
	{
		Initialize();
	}

	internal SPClientSideDevCookieDebugComponentProvider(IClientSideDevCookie devCookie)
	{
		Initialize(devCookie);
	}

	[Obsolete("Use GetNotFoundQueryResults() instead")]
	internal int GetNotFoundComponents(SPClientSideComponentQueryResultCollection requests)
	{
		if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
		{
			return GetNotFoundQueryResults(requests);
		}
		int num = 0;
		int num2 = 0;
		if (ShouldLoadManifest)
		{
			Guid[] array = requests.NotFoundComponents.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				Guid id = array[i];
				if (componentIds == null || componentIds.Contains(id.ToString()))
				{
					SPClientSideComponentQueryResult clientSideComponentQueryResultFromManifestServer = GetClientSideComponentQueryResultFromManifestServer(id);
					if (clientSideComponentQueryResultFromManifestServer != null)
					{
						num++;
						requests.SetQueryResult(clientSideComponentQueryResultFromManifestServer);
					}
					else
					{
						ULS.SendTraceTag(22143443u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Cannot find manifest for component id '{0}'.", new object[1] { id.ToString() }));
					}
				}
				num2++;
			}
		}
		if (num != num2)
		{
			ULS.SendTraceTag(22062215u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "manifestsSearched = '{0}' manifestsFound = '{1}'.", new object[2] { num2, num }));
		}
		return num;
	}

	internal int GetNotFoundQueryResults(SPClientSideComponentQueryResultCollection requests)
	{
		int num = 0;
		int num2 = 0;
		if (ShouldLoadManifest)
		{
			SPClientSideComponentQueryResult[] array = requests.NotFoundQueryResults.ToArray();
			foreach (SPClientSideComponentQueryResult sPClientSideComponentQueryResult in array)
			{
				if (componentIds == null || componentIds.Contains(sPClientSideComponentQueryResult.Id))
				{
					SPClientSideComponentQueryResult clientSideComponentQueryResultFromManifestServer = GetClientSideComponentQueryResultFromManifestServer(sPClientSideComponentQueryResult);
					if (clientSideComponentQueryResultFromManifestServer != null)
					{
						num++;
						requests.SetQueryResult(clientSideComponentQueryResultFromManifestServer);
					}
					else
					{
						ULS.SendTraceTag(25228827u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[SPClientSideDevCookieDebugComponentProvider.GetNotFoundQueryResults] Cannot find manifest for component id '{0}'.", new object[1] { sPClientSideComponentQueryResult.Id }));
					}
				}
				num2++;
			}
		}
		if (num != num2)
		{
			ULS.SendTraceTag(25228828u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[SPClientSideDevCookieDebugComponentProvider.GetNotFoundQueryResults] manifestsSearched = '{0}' manifestsFound = '{1}'.", new object[2] { num2, num }));
		}
		return num;
	}

	private void Initialize(IClientSideDevCookie devCookie = null)
	{
		if (!SPKillSwitch.IsActivated(SPClientSideScriptRender.InitializeDevCookieEarlyKillSwitch, "2017/07/05", "Dev cookie can be initialized early"))
		{
			if (isInitialized)
			{
				throw new InvalidOperationException("SPClientSideDevCookieDebugComponentProvider has been initialized already.");
			}
			isInitialized = true;
			this.devCookie = devCookie ?? new SPClientSideDevCookie();
		}
		else if (this.devCookie == null)
		{
			this.devCookie = new SPClientSideDevCookie();
		}
		if (this.devCookie.IsEmpty)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(this.devCookie.BuildId))
		{
			buildId = this.devCookie.BuildId;
			if (this.devCookie.ComponentIds != null && this.devCookie.ComponentIds.Count() > 0)
			{
				componentIds = new HashSet<string>(this.devCookie.ComponentIds);
			}
			else
			{
				componentIds = null;
			}
		}
		else
		{
			buildId = null;
			componentIds = null;
		}
	}

	[Obsolete("Use GetClientSideComponentQueryResultFromManifestServer(SPClientSideComponentQueryResult) instead")]
	private SPClientSideComponentQueryResult GetClientSideComponentQueryResultFromManifestServer(Guid id)
	{
		SPClientSideComponentQueryResult sPClientSideComponentQueryResult = null;
		string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[2]
		{
			buildId,
			id.ToString()
		});
		string clientSideComponentManifestJsonByBuildId = GetClientSideComponentManifestJsonByBuildId(text);
		if (string.IsNullOrWhiteSpace(clientSideComponentManifestJsonByBuildId))
		{
			ULS.SendTraceTag(22143444u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Manifest data for project id (buildid-componentId) '{0}' not found in manifest server.", new object[1] { text }));
			throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
		}
		return SPClientSideComponentManifestDeserializer.DeserializeManifestData(clientSideComponentManifestJsonByBuildId, null);
	}

	private SPClientSideComponentQueryResult GetClientSideComponentQueryResultFromManifestServer(SPClientSideComponentQueryResult qr)
	{
		SPClientSideComponentQueryResult sPClientSideComponentQueryResult = null;
		string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[2] { buildId, qr.Id });
		if (SPKillSwitch.IsActivated(UseUberManifestKillSwitch, "3/13/2018", "Kill switch for using the uber manifest for getting manifests by build id"))
		{
			string clientSideComponentManifestJsonByBuildId = GetClientSideComponentManifestJsonByBuildId(text);
			if (string.IsNullOrWhiteSpace(clientSideComponentManifestJsonByBuildId))
			{
				ULS.SendTraceTag(25228829u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Manifest data for project id (buildid-componentId) '{0}' not found in manifest server.", new object[1] { text }));
				throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
			}
			return SPClientSideComponentManifestDeserializer.DeserializeManifestServerData(clientSideComponentManifestJsonByBuildId, qr);
		}
		SPClientSideManifestQueryResult manifest = SPFirstPartyProjects.GetManifest(qr.Id);
		if (manifest != null)
		{
			try
			{
				return manifest.GetComponentQueryResult(qr.Version);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36540884u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Component manifest not found for id '{0}' and version '{1}'. Original exception: {2}", qr.Id, qr.Version, ex);
				throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
			}
		}
		ULS.SendTraceTag(36540885u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Component {0} does not exist in build ID", qr.Id);
		if (!SPKillSwitch.IsActivated(DoNotThrowOnComponentNotFoundKillSwitch, "3/30/2018", "Kill switch for no longer throwing if a component is not found when using build id"))
		{
			return qr;
		}
		throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
	}

	private string GetClientSideComponentManifestJsonByBuildId(string buildId)
	{
		if (string.IsNullOrEmpty(buildId))
		{
			throw new ArgumentNullException("buildId");
		}
		string resourceManifestDataById = SPManifests.GetResourceManifestDataById(buildId);
		return JsonConvert.DeserializeObject<string>(resourceManifestDataById);
	}
}
