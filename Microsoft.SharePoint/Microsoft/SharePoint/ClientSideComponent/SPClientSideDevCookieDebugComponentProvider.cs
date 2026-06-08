using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200108C RID: 4236
	internal class SPClientSideDevCookieDebugComponentProvider
	{
		// Token: 0x0600AB2C RID: 43820 RVA: 0x0044DA26 File Offset: 0x0044BC26
		internal SPClientSideDevCookieDebugComponentProvider()
		{
			this.Initialize(null);
		}

		// Token: 0x0600AB2D RID: 43821 RVA: 0x0044DA35 File Offset: 0x0044BC35
		internal SPClientSideDevCookieDebugComponentProvider(IClientSideDevCookie devCookie)
		{
			this.Initialize(devCookie);
		}

		// Token: 0x0600AB2E RID: 43822 RVA: 0x0044DA44 File Offset: 0x0044BC44
		[Obsolete("Use GetNotFoundQueryResults() instead")]
		internal int GetNotFoundComponents(SPClientSideComponentQueryResultCollection requests)
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				return this.GetNotFoundQueryResults(requests);
			}
			int num = 0;
			int num2 = 0;
			if (this.ShouldLoadManifest)
			{
				foreach (Guid guid in requests.NotFoundComponents.ToArray<Guid>())
				{
					if (this.componentIds == null || this.componentIds.Contains(guid.ToString()))
					{
						SPClientSideComponentQueryResult clientSideComponentQueryResultFromManifestServer = this.GetClientSideComponentQueryResultFromManifestServer(guid);
						if (clientSideComponentQueryResultFromManifestServer != null)
						{
							num++;
							requests.SetQueryResult(clientSideComponentQueryResultFromManifestServer);
						}
						else
						{
							ULS.SendTraceTag(22143443U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Cannot find manifest for component id '{0}'.", new object[] { guid.ToString() }));
						}
					}
					num2++;
				}
			}
			if (num != num2)
			{
				ULS.SendTraceTag(22062215U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "manifestsSearched = '{0}' manifestsFound = '{1}'.", new object[] { num2, num }));
			}
			return num;
		}

		// Token: 0x0600AB2F RID: 43823 RVA: 0x0044DB70 File Offset: 0x0044BD70
		internal int GetNotFoundQueryResults(SPClientSideComponentQueryResultCollection requests)
		{
			int num = 0;
			int num2 = 0;
			if (this.ShouldLoadManifest)
			{
				foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult in requests.NotFoundQueryResults.ToArray<SPClientSideComponentQueryResult>())
				{
					if (this.componentIds == null || this.componentIds.Contains(spclientSideComponentQueryResult.Id))
					{
						SPClientSideComponentQueryResult clientSideComponentQueryResultFromManifestServer = this.GetClientSideComponentQueryResultFromManifestServer(spclientSideComponentQueryResult);
						if (clientSideComponentQueryResultFromManifestServer != null)
						{
							num++;
							requests.SetQueryResult(clientSideComponentQueryResultFromManifestServer);
						}
						else
						{
							ULS.SendTraceTag(25228827U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[SPClientSideDevCookieDebugComponentProvider.GetNotFoundQueryResults] Cannot find manifest for component id '{0}'.", new object[] { spclientSideComponentQueryResult.Id }));
						}
					}
					num2++;
				}
			}
			if (num != num2)
			{
				ULS.SendTraceTag(25228828U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[SPClientSideDevCookieDebugComponentProvider.GetNotFoundQueryResults] manifestsSearched = '{0}' manifestsFound = '{1}'.", new object[] { num2, num }));
			}
			return num;
		}

		// Token: 0x170033EC RID: 13292
		// (get) Token: 0x0600AB30 RID: 43824 RVA: 0x0044DC61 File Offset: 0x0044BE61
		internal bool ShouldLoadManifest
		{
			get
			{
				return this.buildId != null;
			}
		}

		// Token: 0x170033ED RID: 13293
		// (get) Token: 0x0600AB31 RID: 43825 RVA: 0x0044DC6F File Offset: 0x0044BE6F
		internal bool IsLoadingSpecifiedComponents
		{
			get
			{
				return this.componentIds != null && this.componentIds.Count > 0;
			}
		}

		// Token: 0x0600AB32 RID: 43826 RVA: 0x0044DC8C File Offset: 0x0044BE8C
		private void Initialize(IClientSideDevCookie devCookie = null)
		{
			if (!SPKillSwitch.IsActivated(SPClientSideScriptRender.InitializeDevCookieEarlyKillSwitch, "2017/07/05", "Dev cookie can be initialized early"))
			{
				if (this.isInitialized)
				{
					throw new InvalidOperationException("SPClientSideDevCookieDebugComponentProvider has been initialized already.");
				}
				this.isInitialized = true;
				this.devCookie = devCookie ?? new SPClientSideDevCookie();
			}
			else if (this.devCookie == null)
			{
				this.devCookie = new SPClientSideDevCookie();
			}
			if (!this.devCookie.IsEmpty)
			{
				if (!string.IsNullOrWhiteSpace(this.devCookie.BuildId))
				{
					this.buildId = this.devCookie.BuildId;
					if (this.devCookie.ComponentIds != null && this.devCookie.ComponentIds.Count<string>() > 0)
					{
						this.componentIds = new HashSet<string>(this.devCookie.ComponentIds);
						return;
					}
					this.componentIds = null;
					return;
				}
				else
				{
					this.buildId = null;
					this.componentIds = null;
				}
			}
		}

		// Token: 0x0600AB33 RID: 43827 RVA: 0x0044DD6C File Offset: 0x0044BF6C
		[Obsolete("Use GetClientSideComponentQueryResultFromManifestServer(SPClientSideComponentQueryResult) instead")]
		private SPClientSideComponentQueryResult GetClientSideComponentQueryResultFromManifestServer(Guid id)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[]
			{
				this.buildId,
				id.ToString()
			});
			string clientSideComponentManifestJsonByBuildId = this.GetClientSideComponentManifestJsonByBuildId(text);
			if (string.IsNullOrWhiteSpace(clientSideComponentManifestJsonByBuildId))
			{
				ULS.SendTraceTag(22143444U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Manifest data for project id (buildid-componentId) '{0}' not found in manifest server.", new object[] { text }));
				throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
			}
			return SPClientSideComponentManifestDeserializer.DeserializeManifestData(clientSideComponentManifestJsonByBuildId, null);
		}

		// Token: 0x170033EE RID: 13294
		// (get) Token: 0x0600AB34 RID: 43828 RVA: 0x0044DE08 File Offset: 0x0044C008
		private SPFirstPartyProjects SPFirstPartyProjects
		{
			get
			{
				if (this.firstPartyProjects == null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[] { this.buildId, "sp-client_index" });
					string clientSideComponentManifestJsonByBuildId = this.GetClientSideComponentManifestJsonByBuildId(text);
					if (string.IsNullOrEmpty(clientSideComponentManifestJsonByBuildId))
					{
						ULS.SendTraceTag(36540879U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Could not find project index {0}", new object[] { text }));
						throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
					}
					SPFirstPartyProjectIndex spfirstPartyProjectIndex = JsonConvert.DeserializeObject<SPFirstPartyProjectIndex>(clientSideComponentManifestJsonByBuildId);
					if (spfirstPartyProjectIndex == null || spfirstPartyProjectIndex.ProjectMap == null)
					{
						ULS.SendTraceTag(36540883U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Could not deserialize project index");
						throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
					}
					string text2;
					if (!spfirstPartyProjectIndex.ProjectMap.TryGetValue("default", out text2))
					{
						ULS.SendTraceTag(36540882U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Could not find project in project index");
						throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
					}
					string text3 = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[] { this.buildId, text2 });
					string clientSideComponentManifestJsonByBuildId2 = this.GetClientSideComponentManifestJsonByBuildId(text3);
					if (string.IsNullOrEmpty(clientSideComponentManifestJsonByBuildId2))
					{
						ULS.SendTraceTag(36540880U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Uber manifests id {0} does not exist", new object[] { text3 });
						throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
					}
					this.firstPartyProjects = JsonConvert.DeserializeObject<SPFirstPartyProjects>(clientSideComponentManifestJsonByBuildId2);
					if (this.firstPartyProjects == null)
					{
						ULS.SendTraceTag(36540881U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Could not deserialize projects");
						throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
					}
				}
				return this.firstPartyProjects;
			}
		}

		// Token: 0x0600AB35 RID: 43829 RVA: 0x0044DFA4 File Offset: 0x0044C1A4
		private SPClientSideComponentQueryResult GetClientSideComponentQueryResultFromManifestServer(SPClientSideComponentQueryResult qr)
		{
			SPClientSideComponentQueryResult spclientSideComponentQueryResult = null;
			string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[] { this.buildId, qr.Id });
			if (SPKillSwitch.IsActivated(SPClientSideDevCookieDebugComponentProvider.UseUberManifestKillSwitch, "3/13/2018", "Kill switch for using the uber manifest for getting manifests by build id"))
			{
				string clientSideComponentManifestJsonByBuildId = this.GetClientSideComponentManifestJsonByBuildId(text);
				if (string.IsNullOrWhiteSpace(clientSideComponentManifestJsonByBuildId))
				{
					ULS.SendTraceTag(25228829U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Manifest data for project id (buildid-componentId) '{0}' not found in manifest server.", new object[] { text }));
					throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
				}
				spclientSideComponentQueryResult = SPClientSideComponentManifestDeserializer.DeserializeManifestServerData(clientSideComponentManifestJsonByBuildId, qr);
			}
			else
			{
				SPClientSideManifestQueryResult manifest = this.SPFirstPartyProjects.GetManifest(qr.Id);
				if (manifest != null)
				{
					try
					{
						return manifest.GetComponentQueryResult(qr.Version);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(36540884U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Component manifest not found for id '{0}' and version '{1}'. Original exception: {2}", new object[] { qr.Id, qr.Version, ex });
						throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
					}
				}
				ULS.SendTraceTag(36540885U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideDevCookieDebugComponentProvider.GetClientSideComponentQueryResultFromManifestServer] Component {0} does not exist in build ID", new object[] { qr.Id });
				if (SPKillSwitch.IsActivated(SPClientSideDevCookieDebugComponentProvider.DoNotThrowOnComponentNotFoundKillSwitch, "3/30/2018", "Kill switch for no longer throwing if a component is not found when using build id"))
				{
					throw new ClientSideComponentException(ClientSideComponentException.ErrorType.BuildIdNotFound, text);
				}
				spclientSideComponentQueryResult = qr;
			}
			return spclientSideComponentQueryResult;
		}

		// Token: 0x0600AB36 RID: 43830 RVA: 0x0044E114 File Offset: 0x0044C314
		private string GetClientSideComponentManifestJsonByBuildId(string buildId)
		{
			if (string.IsNullOrEmpty(buildId))
			{
				throw new ArgumentNullException("buildId");
			}
			string resourceManifestDataById = SPManifests.GetResourceManifestDataById(buildId);
			return JsonConvert.DeserializeObject<string>(resourceManifestDataById);
		}

		// Token: 0x0400621C RID: 25116
		private static readonly Guid UseUberManifestKillSwitch = new Guid("{F18E119F-10BB-4835-BD87-474B48E6E770}");

		// Token: 0x0400621D RID: 25117
		private static readonly Guid DoNotThrowOnComponentNotFoundKillSwitch = new Guid("{6DAA12A0-7F35-498A-94E8-36A3B4D15DB0}");

		// Token: 0x0400621E RID: 25118
		private IClientSideDevCookie devCookie;

		// Token: 0x0400621F RID: 25119
		private string buildId;

		// Token: 0x04006220 RID: 25120
		private HashSet<string> componentIds;

		// Token: 0x04006221 RID: 25121
		private bool isInitialized;

		// Token: 0x04006222 RID: 25122
		private SPFirstPartyProjects firstPartyProjects;
	}
}
