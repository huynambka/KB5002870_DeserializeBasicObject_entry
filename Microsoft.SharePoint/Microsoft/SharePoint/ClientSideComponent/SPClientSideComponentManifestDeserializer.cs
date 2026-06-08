using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001080 RID: 4224
	public class SPClientSideComponentManifestDeserializer : IClientSideComponentManifestDeserializer
	{
		// Token: 0x0600AAD5 RID: 43733 RVA: 0x0044A6C8 File Offset: 0x004488C8
		[Obsolete("Use DeserializeComponent or DeserializeContainer directly")]
		public SPClientSideComponentManifest Deserialize(string manifestJson, SPClientSideComponentType componentType, SPClientSideManifestType manifestType, uint manifestVersion)
		{
			if (string.IsNullOrEmpty(manifestJson))
			{
				throw new ArgumentException("manifestJson cannot be null or empty");
			}
			if (manifestType == SPClientSideManifestType.Component)
			{
				return this.DeserializeComponent(manifestJson, componentType, manifestVersion);
			}
			if (manifestType == SPClientSideManifestType.Container)
			{
				return this.DeserializeComponentFromContainer(manifestJson, componentType, manifestVersion);
			}
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Wrong manifest type. Value: '{0}'.", new object[] { manifestType }), "manifestType");
		}

		// Token: 0x0600AAD6 RID: 43734 RVA: 0x0044A730 File Offset: 0x00448930
		public SPClientSideComponentManifest DeserializeComponent(string manifestJson, SPClientSideComponentType componentType, uint manifestVersion)
		{
			SPClientSideComponentManifest spclientSideComponentManifest;
			if (componentType == SPClientSideComponentType.Application)
			{
				spclientSideComponentManifest = JsonConvert.DeserializeObject<SPClientSideApplicationManifest>(manifestJson);
			}
			else if (componentType == SPClientSideComponentType.WebPart)
			{
				spclientSideComponentManifest = JsonConvert.DeserializeObject<SPClientSideWebPartManifest>(manifestJson);
			}
			else if (componentType == SPClientSideComponentType.Library)
			{
				spclientSideComponentManifest = JsonConvert.DeserializeObject<SPClientSideLibraryManifest>(manifestJson);
			}
			else
			{
				if (componentType != SPClientSideComponentType.Extension)
				{
					ULS.SendTraceTag(21086406U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestDeserializer.DeserializeV2] Unsupported query result component type '{0}'.", new object[] { componentType }));
					throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unsupported query result component type '{0}'", new object[] { componentType }));
				}
				SPClientSideExtensionManifest spclientSideExtensionManifest = JsonConvert.DeserializeObject<SPClientSideExtensionManifest>(manifestJson);
				switch (spclientSideExtensionManifest.ExtensionType)
				{
				case SPExtensionType.FieldCustomizer:
					spclientSideComponentManifest = JsonConvert.DeserializeObject<SPClientSideFieldCustomizerManifest>(manifestJson);
					break;
				case SPExtensionType.ApplicationCustomizer:
					spclientSideComponentManifest = spclientSideExtensionManifest;
					break;
				case SPExtensionType.ListViewCommandSet:
					spclientSideComponentManifest = JsonConvert.DeserializeObject<SPClientSideCommandSetManifest>(manifestJson);
					break;
				default:
					ULS.SendTraceTag(21086405U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestDeserializer.DeserializeV2] Unsupported extension type '{0}'.", new object[] { spclientSideExtensionManifest.ExtensionType }));
					throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unsupported extension type '{0}'", new object[] { spclientSideExtensionManifest.ExtensionType }));
				}
			}
			if (spclientSideComponentManifest.ComponentType != componentType)
			{
				throw new ArgumentException(string.Format("Manifest has wrong ComponentType. Expected: '{0}', Actual: '{1}'", componentType, spclientSideComponentManifest.ComponentType), "componentType");
			}
			if (spclientSideComponentManifest.ManifestVersion != manifestVersion)
			{
				throw new ArgumentException(string.Format("Manifest has wrong version. Expected: '{0}', actual: '{1}'", manifestVersion, spclientSideComponentManifest.ManifestVersion), "manifestJson");
			}
			return spclientSideComponentManifest;
		}

		// Token: 0x0600AAD7 RID: 43735 RVA: 0x0044A8DC File Offset: 0x00448ADC
		public SPClientSideMultiVersionManifest DeserializeContainer(string manifestJson, SPClientSideComponentType componentType, uint manifestVersion)
		{
			if (componentType != SPClientSideComponentType.Library)
			{
				ULS.SendTraceTag(21086407U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestDeserializer.DeserializeV3] Unsupported query result component type '{0}'.", new object[] { componentType }));
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unsupported query result component type '{0}'", new object[] { componentType }));
			}
			SPClientSideMultiVersionManifest spclientSideMultiVersionManifest = JsonConvert.DeserializeObject<SPClientSideMultiVersionManifest<SPClientSideLibraryManifest>>(manifestJson);
			SPClientSideMultiVersionManifest<SPClientSideLibraryManifest> spclientSideMultiVersionManifest2 = spclientSideMultiVersionManifest as SPClientSideMultiVersionManifest<SPClientSideLibraryManifest>;
			if (spclientSideMultiVersionManifest2 != null && spclientSideMultiVersionManifest2.Versions.Count > 0)
			{
				spclientSideMultiVersionManifest2.ComponentType = spclientSideMultiVersionManifest2.Versions.Values.First<SPClientSideLibraryManifest>().ComponentType;
			}
			if (spclientSideMultiVersionManifest.ComponentType != componentType)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Manifest has wrong ComponentType. Expected: '{0}', Actual: '{1}'", new object[] { componentType, spclientSideMultiVersionManifest.ComponentType }), "componentType");
			}
			if (spclientSideMultiVersionManifest.ManifestVersion != manifestVersion)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Manifest has wrong version. Expected: '{0}', actual: '{1}'", new object[] { manifestVersion, spclientSideMultiVersionManifest.ManifestVersion }), "manifestJson");
			}
			return spclientSideMultiVersionManifest;
		}

		// Token: 0x0600AAD8 RID: 43736 RVA: 0x0044AA14 File Offset: 0x00448C14
		[Obsolete("This method is unreliable. Use DeserializeContainer and get the manifest from there")]
		private SPClientSideComponentManifest DeserializeComponentFromContainer(string manifestJson, SPClientSideComponentType componentType, uint manifestVersion)
		{
			SPClientSideComponentManifest spclientSideComponentManifest;
			if (componentType == SPClientSideComponentType.Application)
			{
				spclientSideComponentManifest = this.GetComponentManifestFromMultiVersion<SPClientSideApplicationManifest>(manifestJson, manifestVersion);
			}
			else if (componentType == SPClientSideComponentType.WebPart)
			{
				spclientSideComponentManifest = this.GetComponentManifestFromMultiVersion<SPClientSideWebPartManifest>(manifestJson, manifestVersion);
			}
			else
			{
				if (componentType != SPClientSideComponentType.Library)
				{
					ULS.SendTraceTag(25228816U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestDeserializer.DeserializeV3] Unsupported query result component type '{0}'.", new object[] { componentType }));
					throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unsupported query result component type '{0}'", new object[] { componentType }));
				}
				spclientSideComponentManifest = this.GetComponentManifestFromMultiVersion<SPClientSideLibraryManifest>(manifestJson, manifestVersion);
			}
			if (spclientSideComponentManifest.ComponentType != componentType)
			{
				throw new ArgumentException(string.Format("Manifest has wrong ComponentType. Expected: '{0}', Actual: '{1}'", componentType, spclientSideComponentManifest.ComponentType), "componentType");
			}
			return spclientSideComponentManifest;
		}

		// Token: 0x0600AAD9 RID: 43737 RVA: 0x0044AAD8 File Offset: 0x00448CD8
		[Obsolete("This method is unreliable. Use DeserializeContainer and get the manifest from there")]
		private T GetComponentManifestFromMultiVersion<T>(string manifestJson, uint manifestVersion) where T : SPClientSideComponentManifest
		{
			SPClientSideMultiVersionManifest<T> spclientSideMultiVersionManifest = JsonConvert.DeserializeObject<SPClientSideMultiVersionManifest<T>>(manifestJson);
			if (spclientSideMultiVersionManifest.ManifestVersion != manifestVersion)
			{
				throw new ArgumentException(string.Format("Manifest has wrong version. Expected: '{0}', actual: '{1}'", manifestVersion, spclientSideMultiVersionManifest.ManifestVersion), "manifestJson");
			}
			return spclientSideMultiVersionManifest.Versions.Values.First<T>();
		}

		// Token: 0x0600AADA RID: 43738 RVA: 0x0044AB2C File Offset: 0x00448D2C
		[Obsolete("Use DeserializeManifestServerData() instead")]
		internal static SPClientSideComponentQueryResult DeserializeManifestData(string serializedManifestData, Guid? id)
		{
			SPClientSideComponentQueryResult spclientSideComponentQueryResult2;
			try
			{
				SPClientSideComponentQueryResult spclientSideComponentQueryResult = JsonConvert.DeserializeObject<SPClientSideComponentQueryResult>(serializedManifestData);
				spclientSideComponentQueryResult2 = SPClientSideComponentManifestDeserializer.ProcessDeserializedManifestData(spclientSideComponentQueryResult, id);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22062208U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Exception occured while deserializing manifest. Exception : '{0}'", new object[] { ex.Message }));
				spclientSideComponentQueryResult2 = new SPClientSideComponentQueryResult
				{
					Status = SPClientSideQueryStatus.ErrorInvalidManifest,
					IdGuid = (id ?? default(Guid))
				};
			}
			return spclientSideComponentQueryResult2;
		}

		// Token: 0x0600AADB RID: 43739 RVA: 0x0044ABC8 File Offset: 0x00448DC8
		internal static SPClientSideComponentQueryResult DeserializeManifestServerData(string serializedManifestServerData, SPClientSideComponentQueryResult qr)
		{
			SPClientSideComponentQueryResult spclientSideComponentQueryResult;
			try
			{
				Guid? guid = ((qr != null) ? new Guid?(qr.IdGuid) : null);
				Version version = ((qr != null) ? qr.Version : null);
				SPClientSideManifestQueryResult spclientSideManifestQueryResult = JsonConvert.DeserializeObject<SPClientSideManifestQueryResult>(serializedManifestServerData);
				SPClientSideComponentQueryResult componentQueryResult = spclientSideManifestQueryResult.GetComponentQueryResult(version);
				spclientSideComponentQueryResult = SPClientSideComponentManifestDeserializer.ProcessDeserializedManifestData(componentQueryResult, guid);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25228817U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideComponentManifestDeserializer.DeserializeManifestServerData] Exception occured while deserializing manifest. Exception : '{0}'", new object[] { ex.Message }));
				spclientSideComponentQueryResult = new SPClientSideComponentQueryResult
				{
					Status = SPClientSideQueryStatus.ErrorInvalidManifest,
					IdGuid = ((qr != null) ? qr.IdGuid : default(Guid))
				};
			}
			return spclientSideComponentQueryResult;
		}

		// Token: 0x0600AADC RID: 43740 RVA: 0x0044AC94 File Offset: 0x00448E94
		internal static SPClientSideComponentQueryResult ProcessDeserializedManifestData(SPClientSideComponentQueryResult qr, Guid? id)
		{
			SPClientSideComponentQueryResult spclientSideComponentQueryResult;
			try
			{
				qr.Status = SPClientSideQueryStatus.ErrorInvalidManifest;
				if ((id == null || qr.IdGuid.Equals(id)) && !string.IsNullOrEmpty(qr.ComponentTypeString))
				{
					qr.ReturnIfCustomScriptDisabled = true;
					qr.FeatureId = Guid.Empty;
					qr.Status = SPClientSideQueryStatus.Success;
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("FirstPartyComponentFlaggedAsInternal", TaggingUtilities.ReserveTag(22062209U), TaggingUtilities.ReserveTag(22062210U), TaggingUtilities.ReserveTag(22062211U), SPLogType.Engagement, null))
					{
						if (!qr.ManifestObject.IsInternal)
						{
							qr.ManifestObject.IsInternal = true;
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062212U), "First party component is not tagged as internal component.", new Dictionary<string, object> { { "componentId", id } });
						}
						else
						{
							spreliabilityMonitor.Success(null);
						}
					}
				}
				spclientSideComponentQueryResult = qr;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22062213U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Exception occured while processing deserialized manifest. Exception : '{0}'", new object[] { ex.Message }));
				spclientSideComponentQueryResult = new SPClientSideComponentQueryResult
				{
					Status = SPClientSideQueryStatus.ErrorInvalidManifest,
					IdGuid = (id ?? default(Guid))
				};
			}
			return spclientSideComponentQueryResult;
		}
	}
}
