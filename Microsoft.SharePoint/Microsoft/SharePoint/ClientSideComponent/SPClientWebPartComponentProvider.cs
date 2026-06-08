using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001092 RID: 4242
	internal class SPClientWebPartComponentProvider
	{
		// Token: 0x0600AB4A RID: 43850 RVA: 0x0044E368 File Offset: 0x0044C568
		internal SPClientWebPartComponentProvider(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			ULS.SendTraceTag(19752834U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format("[SPClientWebPartComponentProvider] Client Web Part provider for web '{0}'", web.ID));
			this.Init(web, new WebPartAdder.SPAppsWebPartGalleryProvider(new Page(), web), new SPClientWebPartManifestBuilder());
		}

		// Token: 0x0600AB4B RID: 43851 RVA: 0x0044E3C6 File Offset: 0x0044C5C6
		internal SPClientWebPartComponentProvider(SPWeb web, WebPartAdder.SPAppsWebPartGalleryProvider provider, IClientWebPartManifestBuilder manifestBuilder)
		{
			this.Init(web, provider, manifestBuilder);
		}

		// Token: 0x0600AB4C RID: 43852 RVA: 0x0044E3E8 File Offset: 0x0044C5E8
		private void Init(SPWeb web, WebPartAdder.SPAppsWebPartGalleryProvider provider, IClientWebPartManifestBuilder manifestBuilder)
		{
			this._web = web;
			this._items = (from item in provider.GetItems()
				select item as WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem into item
				where item != null
				select item).ToList<WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem>();
			this._manifestBuilder = manifestBuilder;
			ULS.SendTraceTag(19752835U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format("[SPClientWebPartComponentProvider.Init] {0} Client Web Parts found", this._items.Count));
		}

		// Token: 0x0600AB4D RID: 43853 RVA: 0x0044E4A4 File Offset: 0x0044C6A4
		internal static bool HasClientWebParts(SPClientSideComponentQueryResultCollection queryResults)
		{
			return queryResults.Items.Where<SPClientSideComponentQueryResult>((SPClientSideComponentQueryResult qr) => qr.IdGuid.Equals(SPClientWebPartComponentProvider.ClientWebPartManifestId)).FirstOrDefault<SPClientSideComponentQueryResult>() != null;
		}

		// Token: 0x0600AB4E RID: 43854 RVA: 0x0044E4D9 File Offset: 0x0044C6D9
		internal int GetNotFoundComponents(SPClientSideComponentQueryResultCollection requests)
		{
			if (!requests.NotFoundComponents.Contains(SPClientWebPartComponentProvider.ClientWebPartManifestId))
			{
				return 0;
			}
			requests.SetQueryResult(this.GetQueryResult());
			return 1;
		}

		// Token: 0x0600AB4F RID: 43855 RVA: 0x0044E4FD File Offset: 0x0044C6FD
		internal bool HasComponents()
		{
			return this._items.Count > 0;
		}

		// Token: 0x0600AB50 RID: 43856 RVA: 0x0044E510 File Offset: 0x0044C710
		internal SPClientSideComponentQueryResult GetQueryResult()
		{
			SPClientSideComponentQueryResult spclientSideComponentQueryResult = this.BuildQueryResult(this._items);
			if (spclientSideComponentQueryResult.Status == SPClientSideQueryStatus.Success)
			{
				SPClientSideWebPartManifest spclientSideWebPartManifest = spclientSideComponentQueryResult.ManifestObject as SPClientSideWebPartManifest;
				if (spclientSideWebPartManifest.PreConfiguredEntries != null && spclientSideWebPartManifest.PreConfiguredEntries.Length > 0)
				{
					ULS.SendTraceTag(19752836U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientWebPartComponentProvider.GetQueryResult] {0} Client Web Parts added to the manifest.", new object[] { spclientSideWebPartManifest.PreConfiguredEntries.Length });
				}
				else
				{
					ULS.SendTraceTag(19752837U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientWebPartComponentProvider.GetQueryResult] No Client Web Parts added to the manifest.");
				}
			}
			else
			{
				ULS.SendTraceTag(19752838U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientWebPartComponentProvider.GetQueryResult] QueryResult failed with status {0}.", new object[] { spclientSideComponentQueryResult.Status });
			}
			return spclientSideComponentQueryResult;
		}

		// Token: 0x0600AB51 RID: 43857 RVA: 0x0044E5C8 File Offset: 0x0044C7C8
		private SPClientSideComponentQueryResult BuildQueryResult(List<WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem> items)
		{
			SPClientSideComponentQueryResult spclientSideComponentQueryResult = null;
			try
			{
				string resourceManifestFromService = SPManifests.GetResourceManifestFromService("243166f5-4dc3-4fe2-9df2-a7971b546a0a");
				spclientSideComponentQueryResult = JsonConvert.DeserializeObject<SPClientSideComponentQueryResult>(resourceManifestFromService);
				spclientSideComponentQueryResult.Manifest = this.BuildManifest(items, spclientSideComponentQueryResult.ManifestObject as SPClientSideWebPartManifest);
				spclientSideComponentQueryResult.ManifestObject.IsInternal = false;
				spclientSideComponentQueryResult.Status = SPClientSideQueryStatus.Success;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(19752839U, ULSCat.msoulscat_WSS_WebParts, ex);
				if (spclientSideComponentQueryResult == null)
				{
					spclientSideComponentQueryResult = new SPClientSideComponentQueryResult();
				}
				spclientSideComponentQueryResult.IdGuid = SPClientWebPartComponentProvider.ClientWebPartManifestId;
				spclientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorInvalidManifest;
			}
			return spclientSideComponentQueryResult;
		}

		// Token: 0x0600AB52 RID: 43858 RVA: 0x0044E658 File Offset: 0x0044C858
		private string BuildManifest(List<WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem> items, SPClientSideWebPartManifest manifest)
		{
			if (manifest == null)
			{
				throw new ArgumentNullException("manifest");
			}
			List<ClientWebPart> list = new List<ClientWebPart>();
			foreach (WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem spappsWebPartItem in items)
			{
				ClientWebPart clientWebPart = spappsWebPartItem.StandaloneInstantiate();
				if (clientWebPart == null)
				{
					ULS.SendTraceTag(19752840U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "[SPClientWebPartComponentProvider.BuildManifest] ClientWebPart could not be instantiated from the SPAppsWebPartItem with id '{0}'.", new object[] { spappsWebPartItem.Id });
				}
				else
				{
					clientWebPart.Web = this._web;
					list.Add(clientWebPart);
				}
			}
			return this._manifestBuilder.BuildJson(list, manifest);
		}

		// Token: 0x04006229 RID: 25129
		private const string ClientWebPartManifestIdString = "243166f5-4dc3-4fe2-9df2-a7971b546a0a";

		// Token: 0x0400622A RID: 25130
		internal static readonly Guid ClientWebPartManifestId = new Guid("243166f5-4dc3-4fe2-9df2-a7971b546a0a");

		// Token: 0x0400622B RID: 25131
		private SPWeb _web;

		// Token: 0x0400622C RID: 25132
		private List<WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem> _items;

		// Token: 0x0400622D RID: 25133
		private IClientWebPartManifestBuilder _manifestBuilder;
	}
}
