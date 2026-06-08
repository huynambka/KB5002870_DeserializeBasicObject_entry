using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

public class SPClientSideComponentManifestDeserializer : IClientSideComponentManifestDeserializer
{
	[Obsolete("Use DeserializeComponent or DeserializeContainer directly")]
	public SPClientSideComponentManifest Deserialize(string manifestJson, SPClientSideComponentType componentType, SPClientSideManifestType manifestType, uint manifestVersion)
	{
		if (string.IsNullOrEmpty(manifestJson))
		{
			throw new ArgumentException("manifestJson cannot be null or empty");
		}
		return manifestType switch
		{
			SPClientSideManifestType.Component => DeserializeComponent(manifestJson, componentType, manifestVersion), 
			SPClientSideManifestType.Container => DeserializeComponentFromContainer(manifestJson, componentType, manifestVersion), 
			_ => throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Wrong manifest type. Value: '{0}'.", new object[1] { manifestType }), "manifestType"), 
		};
	}

	public SPClientSideComponentManifest DeserializeComponent(string manifestJson, SPClientSideComponentType componentType, uint manifestVersion)
	{
		SPClientSideComponentManifest sPClientSideComponentManifest = null;
		switch (componentType)
		{
		case SPClientSideComponentType.Application:
			sPClientSideComponentManifest = JsonConvert.DeserializeObject<SPClientSideApplicationManifest>(manifestJson);
			break;
		case SPClientSideComponentType.WebPart:
			sPClientSideComponentManifest = JsonConvert.DeserializeObject<SPClientSideWebPartManifest>(manifestJson);
			break;
		case SPClientSideComponentType.Library:
			sPClientSideComponentManifest = JsonConvert.DeserializeObject<SPClientSideLibraryManifest>(manifestJson);
			break;
		case SPClientSideComponentType.Extension:
		{
			SPClientSideExtensionManifest sPClientSideExtensionManifest = JsonConvert.DeserializeObject<SPClientSideExtensionManifest>(manifestJson);
			switch (sPClientSideExtensionManifest.ExtensionType)
			{
			case SPExtensionType.FieldCustomizer:
				sPClientSideComponentManifest = JsonConvert.DeserializeObject<SPClientSideFieldCustomizerManifest>(manifestJson);
				break;
			case SPExtensionType.ApplicationCustomizer:
				sPClientSideComponentManifest = sPClientSideExtensionManifest;
				break;
			case SPExtensionType.ListViewCommandSet:
				sPClientSideComponentManifest = JsonConvert.DeserializeObject<SPClientSideCommandSetManifest>(manifestJson);
				break;
			default:
				ULS.SendTraceTag(21086405u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestDeserializer.DeserializeV2] Unsupported extension type '{0}'.", new object[1] { sPClientSideExtensionManifest.ExtensionType }));
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unsupported extension type '{0}'", new object[1] { sPClientSideExtensionManifest.ExtensionType }));
			}
			break;
		}
		default:
			ULS.SendTraceTag(21086406u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestDeserializer.DeserializeV2] Unsupported query result component type '{0}'.", new object[1] { componentType }));
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unsupported query result component type '{0}'", new object[1] { componentType }));
		}
		if (sPClientSideComponentManifest.ComponentType != componentType)
		{
			throw new ArgumentException($"Manifest has wrong ComponentType. Expected: '{componentType}', Actual: '{sPClientSideComponentManifest.ComponentType}'", "componentType");
		}
		if (sPClientSideComponentManifest.ManifestVersion != manifestVersion)
		{
			throw new ArgumentException($"Manifest has wrong version. Expected: '{manifestVersion}', actual: '{sPClientSideComponentManifest.ManifestVersion}'", "manifestJson");
		}
		return sPClientSideComponentManifest;
	}

	public SPClientSideMultiVersionManifest DeserializeContainer(string manifestJson, SPClientSideComponentType componentType, uint manifestVersion)
	{
		SPClientSideMultiVersionManifest sPClientSideMultiVersionManifest = null;
		if (componentType == SPClientSideComponentType.Library)
		{
			sPClientSideMultiVersionManifest = JsonConvert.DeserializeObject<SPClientSideMultiVersionManifest<SPClientSideLibraryManifest>>(manifestJson);
			if (sPClientSideMultiVersionManifest is SPClientSideMultiVersionManifest<SPClientSideLibraryManifest> sPClientSideMultiVersionManifest2 && sPClientSideMultiVersionManifest2.Versions.Count > 0)
			{
				sPClientSideMultiVersionManifest2.ComponentType = sPClientSideMultiVersionManifest2.Versions.Values.First().ComponentType;
			}
			if (sPClientSideMultiVersionManifest.ComponentType != componentType)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Manifest has wrong ComponentType. Expected: '{0}', Actual: '{1}'", new object[2] { componentType, sPClientSideMultiVersionManifest.ComponentType }), "componentType");
			}
			if (sPClientSideMultiVersionManifest.ManifestVersion != manifestVersion)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Manifest has wrong version. Expected: '{0}', actual: '{1}'", new object[2] { manifestVersion, sPClientSideMultiVersionManifest.ManifestVersion }), "manifestJson");
			}
			return sPClientSideMultiVersionManifest;
		}
		ULS.SendTraceTag(21086407u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestDeserializer.DeserializeV3] Unsupported query result component type '{0}'.", new object[1] { componentType }));
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unsupported query result component type '{0}'", new object[1] { componentType }));
	}

	[Obsolete("This method is unreliable. Use DeserializeContainer and get the manifest from there")]
	private SPClientSideComponentManifest DeserializeComponentFromContainer(string manifestJson, SPClientSideComponentType componentType, uint manifestVersion)
	{
		SPClientSideComponentManifest sPClientSideComponentManifest = null;
		switch (componentType)
		{
		case SPClientSideComponentType.Application:
			sPClientSideComponentManifest = GetComponentManifestFromMultiVersion<SPClientSideApplicationManifest>(manifestJson, manifestVersion);
			break;
		case SPClientSideComponentType.WebPart:
			sPClientSideComponentManifest = GetComponentManifestFromMultiVersion<SPClientSideWebPartManifest>(manifestJson, manifestVersion);
			break;
		case SPClientSideComponentType.Library:
			sPClientSideComponentManifest = GetComponentManifestFromMultiVersion<SPClientSideLibraryManifest>(manifestJson, manifestVersion);
			break;
		default:
			ULS.SendTraceTag(25228816u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestDeserializer.DeserializeV3] Unsupported query result component type '{0}'.", new object[1] { componentType }));
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unsupported query result component type '{0}'", new object[1] { componentType }));
		}
		if (sPClientSideComponentManifest.ComponentType != componentType)
		{
			throw new ArgumentException($"Manifest has wrong ComponentType. Expected: '{componentType}', Actual: '{sPClientSideComponentManifest.ComponentType}'", "componentType");
		}
		return sPClientSideComponentManifest;
	}

	[Obsolete("This method is unreliable. Use DeserializeContainer and get the manifest from there")]
	private T GetComponentManifestFromMultiVersion<T>(string manifestJson, uint manifestVersion) where T : SPClientSideComponentManifest
	{
		SPClientSideMultiVersionManifest<T> sPClientSideMultiVersionManifest = JsonConvert.DeserializeObject<SPClientSideMultiVersionManifest<T>>(manifestJson);
		if (sPClientSideMultiVersionManifest.ManifestVersion != manifestVersion)
		{
			throw new ArgumentException($"Manifest has wrong version. Expected: '{manifestVersion}', actual: '{sPClientSideMultiVersionManifest.ManifestVersion}'", "manifestJson");
		}
		return sPClientSideMultiVersionManifest.Versions.Values.First();
	}

	[Obsolete("Use DeserializeManifestServerData() instead")]
	internal static SPClientSideComponentQueryResult DeserializeManifestData(string serializedManifestData, Guid? id)
	{
		try
		{
			SPClientSideComponentQueryResult qr = JsonConvert.DeserializeObject<SPClientSideComponentQueryResult>(serializedManifestData);
			return ProcessDeserializedManifestData(qr, id);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22062208u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Exception occured while deserializing manifest. Exception : '{0}'", new object[1] { ex.Message }));
			SPClientSideComponentQueryResult sPClientSideComponentQueryResult = new SPClientSideComponentQueryResult();
			sPClientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorInvalidManifest;
			sPClientSideComponentQueryResult.IdGuid = id ?? default(Guid);
			return sPClientSideComponentQueryResult;
		}
	}

	internal static SPClientSideComponentQueryResult DeserializeManifestServerData(string serializedManifestServerData, SPClientSideComponentQueryResult qr)
	{
		try
		{
			Guid? id = qr?.IdGuid;
			Version version = qr?.Version;
			SPClientSideManifestQueryResult sPClientSideManifestQueryResult = JsonConvert.DeserializeObject<SPClientSideManifestQueryResult>(serializedManifestServerData);
			SPClientSideComponentQueryResult componentQueryResult = sPClientSideManifestQueryResult.GetComponentQueryResult(version);
			return ProcessDeserializedManifestData(componentQueryResult, id);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25228817u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestDeserializer.DeserializeManifestServerData] Exception occured while deserializing manifest. Exception : '{0}'", new object[1] { ex.Message }));
			SPClientSideComponentQueryResult sPClientSideComponentQueryResult = new SPClientSideComponentQueryResult();
			sPClientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorInvalidManifest;
			sPClientSideComponentQueryResult.IdGuid = qr?.IdGuid ?? default(Guid);
			return sPClientSideComponentQueryResult;
		}
	}

	internal static SPClientSideComponentQueryResult ProcessDeserializedManifestData(SPClientSideComponentQueryResult qr, Guid? id)
	{
		try
		{
			qr.Status = SPClientSideQueryStatus.ErrorInvalidManifest;
			if ((!id.HasValue || qr.IdGuid.Equals(id)) && !string.IsNullOrEmpty(qr.ComponentTypeString))
			{
				qr.ReturnIfCustomScriptDisabled = true;
				qr.FeatureId = Guid.Empty;
				qr.Status = SPClientSideQueryStatus.Success;
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("FirstPartyComponentFlaggedAsInternal", TaggingUtilities.ReserveTag(22062209u), TaggingUtilities.ReserveTag(22062210u), TaggingUtilities.ReserveTag(22062211u));
				if (!qr.ManifestObject.IsInternal)
				{
					qr.ManifestObject.IsInternal = true;
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062212u), "First party component is not tagged as internal component.", new Dictionary<string, object> { { "componentId", id } });
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
			return qr;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22062213u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Exception occured while processing deserialized manifest. Exception : '{0}'", new object[1] { ex.Message }));
			SPClientSideComponentQueryResult sPClientSideComponentQueryResult = new SPClientSideComponentQueryResult();
			sPClientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorInvalidManifest;
			sPClientSideComponentQueryResult.IdGuid = id ?? default(Guid);
			return sPClientSideComponentQueryResult;
		}
	}
}
