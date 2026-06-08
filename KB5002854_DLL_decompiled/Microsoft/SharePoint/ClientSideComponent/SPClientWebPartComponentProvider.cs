using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientWebPartComponentProvider
{
	private const string ClientWebPartManifestIdString = "243166f5-4dc3-4fe2-9df2-a7971b546a0a";

	internal static readonly Guid ClientWebPartManifestId = new Guid("243166f5-4dc3-4fe2-9df2-a7971b546a0a");

	private SPWeb _web;

	private List<WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem> _items;

	private IClientWebPartManifestBuilder _manifestBuilder;

	internal SPClientWebPartComponentProvider(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		ULS.SendTraceTag(19752834u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, $"[SPClientWebPartComponentProvider] Client Web Part provider for web '{web.ID}'");
		Init(web, new WebPartAdder.SPAppsWebPartGalleryProvider(new Page(), web), new SPClientWebPartManifestBuilder());
	}

	internal SPClientWebPartComponentProvider(SPWeb web, WebPartAdder.SPAppsWebPartGalleryProvider provider, IClientWebPartManifestBuilder manifestBuilder)
	{
		Init(web, provider, manifestBuilder);
	}

	private void Init(SPWeb web, WebPartAdder.SPAppsWebPartGalleryProvider provider, IClientWebPartManifestBuilder manifestBuilder)
	{
		_web = web;
		_items = (from item in provider.GetItems()
			select item as WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem into item
			where item != null
			select item).ToList();
		_manifestBuilder = manifestBuilder;
		ULS.SendTraceTag(19752835u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, $"[SPClientWebPartComponentProvider.Init] {_items.Count} Client Web Parts found");
	}

	internal static bool HasClientWebParts(SPClientSideComponentQueryResultCollection queryResults)
	{
		return queryResults.Items.Where((SPClientSideComponentQueryResult qr) => qr.IdGuid.Equals(ClientWebPartManifestId)).FirstOrDefault() != null;
	}

	internal int GetNotFoundComponents(SPClientSideComponentQueryResultCollection requests)
	{
		if (!requests.NotFoundComponents.Contains(ClientWebPartManifestId))
		{
			return 0;
		}
		requests.SetQueryResult(GetQueryResult());
		return 1;
	}

	internal bool HasComponents()
	{
		return _items.Count > 0;
	}

	internal SPClientSideComponentQueryResult GetQueryResult()
	{
		SPClientSideComponentQueryResult sPClientSideComponentQueryResult = BuildQueryResult(_items);
		if (sPClientSideComponentQueryResult.Status == SPClientSideQueryStatus.Success)
		{
			SPClientSideWebPartManifest sPClientSideWebPartManifest = sPClientSideComponentQueryResult.ManifestObject as SPClientSideWebPartManifest;
			if (sPClientSideWebPartManifest.PreConfiguredEntries != null && sPClientSideWebPartManifest.PreConfiguredEntries.Length > 0)
			{
				ULS.SendTraceTag(19752836u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientWebPartComponentProvider.GetQueryResult] {0} Client Web Parts added to the manifest.", sPClientSideWebPartManifest.PreConfiguredEntries.Length);
			}
			else
			{
				ULS.SendTraceTag(19752837u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientWebPartComponentProvider.GetQueryResult] No Client Web Parts added to the manifest.");
			}
		}
		else
		{
			ULS.SendTraceTag(19752838u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientWebPartComponentProvider.GetQueryResult] QueryResult failed with status {0}.", sPClientSideComponentQueryResult.Status);
		}
		return sPClientSideComponentQueryResult;
	}

	private SPClientSideComponentQueryResult BuildQueryResult(List<WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem> items)
	{
		SPClientSideComponentQueryResult sPClientSideComponentQueryResult = null;
		try
		{
			string resourceManifestFromService = SPManifests.GetResourceManifestFromService("243166f5-4dc3-4fe2-9df2-a7971b546a0a");
			sPClientSideComponentQueryResult = JsonConvert.DeserializeObject<SPClientSideComponentQueryResult>(resourceManifestFromService);
			sPClientSideComponentQueryResult.Manifest = BuildManifest(items, sPClientSideComponentQueryResult.ManifestObject as SPClientSideWebPartManifest);
			sPClientSideComponentQueryResult.ManifestObject.IsInternal = false;
			sPClientSideComponentQueryResult.Status = SPClientSideQueryStatus.Success;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(19752839u, ULSCat.msoulscat_WSS_WebParts, ex);
			if (sPClientSideComponentQueryResult == null)
			{
				sPClientSideComponentQueryResult = new SPClientSideComponentQueryResult();
			}
			sPClientSideComponentQueryResult.IdGuid = ClientWebPartManifestId;
			sPClientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorInvalidManifest;
		}
		return sPClientSideComponentQueryResult;
	}

	private string BuildManifest(List<WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem> items, SPClientSideWebPartManifest manifest)
	{
		if (manifest == null)
		{
			throw new ArgumentNullException("manifest");
		}
		List<ClientWebPart> list = new List<ClientWebPart>();
		foreach (WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem item in items)
		{
			ClientWebPart clientWebPart = item.StandaloneInstantiate();
			if (clientWebPart == null)
			{
				ULS.SendTraceTag(19752840u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "[SPClientWebPartComponentProvider.BuildManifest] ClientWebPart could not be instantiated from the SPAppsWebPartItem with id '{0}'.", item.Id);
			}
			else
			{
				clientWebPart.Web = _web;
				list.Add(clientWebPart);
			}
		}
		return _manifestBuilder.BuildJson(list, manifest);
	}
}
