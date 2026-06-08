using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Web;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Client.Services;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
[BasicHttpBindingServiceMetadataExchangeEndpoint]
[StreamServiceConfiguration]
public class BusinessDataService : IBdcServiceApplication
{
	private delegate T ExecuteDelegate<T>(BdcServiceApplicationProxy applicationProxy);

	private static BdcServiceApplicationProxy GetBdcServiceApplicationProxy()
	{
		SPServiceContext context = GetContext();
		SPServiceApplicationProxy defaultProxy = context.GetDefaultProxy(typeof(BdcServiceApplicationProxy));
		return (BdcServiceApplicationProxy)(object)((defaultProxy is BdcServiceApplicationProxy) ? defaultProxy : null);
	}

	private T Execute<T>(ExecuteDelegate<T> operation)
	{
		//IL_0025: Expected O, but got Unknown
		//IL_003e: Expected O, but got Unknown
		//IL_0058: Expected O, but got Unknown
		try
		{
			BdcAccessControlList.CameThroughRemoteAdminService = true;
			BdcServiceApplicationProxy bdcServiceApplicationProxy = GetBdcServiceApplicationProxy();
			T val = default(T);
			return operation(bdcServiceApplicationProxy);
		}
		catch (BdcException ex)
		{
			BdcException ex2 = ex;
			ex2.ServerStackTrace = ((Exception)(object)ex2).StackTrace;
			throw new FaultException<BdcExceptionState>(ex2.State);
		}
		catch (MetadataException ex3)
		{
			MetadataException ex4 = ex3;
			ex4.ServerStackTrace = ((Exception)(object)ex4).StackTrace;
			throw new FaultException<MetadataExceptionState>(ex4.State);
		}
		catch (PackageFormatException ex5)
		{
			PackageFormatException ex6 = ex5;
			ex6.ServerStackTrace = ((Exception)(object)ex6).StackTrace;
			throw new FaultException<PackageFormatExceptionState>(ex6.State);
		}
		catch (ArgumentNullException detail)
		{
			throw new FaultException<ArgumentNullException>(detail);
		}
		catch (ArgumentOutOfRangeException detail2)
		{
			throw new FaultException<ArgumentOutOfRangeException>(detail2);
		}
		catch (ArgumentException detail3)
		{
			throw new FaultException<ArgumentException>(detail3);
		}
		catch (InvalidOperationException detail4)
		{
			throw new FaultException<InvalidOperationException>(detail4);
		}
		catch (COMException)
		{
			HttpContext current = HttpContext.Current;
			if (current != null && current.Items["no-additional-http-header-at-end-request"] == null && current.Items["CanaryValidationFailure"] != null)
			{
				ULS.SendTraceTag(1680259u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "COMException due to Canary Validation Failure. Sending CanaryResponseCode with Valid Canary Header.");
				WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.Forbidden;
				WebOperationContext.Current.OutgoingResponse.StatusDescription = "FORBIDDEN";
				SPUtility.AddCanaryHeaderToResponse(current);
				return default(T);
			}
			throw;
		}
		finally
		{
			BdcAccessControlList.CameThroughRemoteAdminService = false;
		}
	}

	public Guid GetServiceApplicationId()
	{
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetServiceApplicationId());
	}

	public void ReadSlicedXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct, int lcid)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		throw new FaultException<AccessDeniedException>(new AccessDeniedException(SPResource.GetString("NoSlicedXmlForClient", new object[0])));
	}

	public string WriteSlicedXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		throw new FaultException<AccessDeniedException>(new AccessDeniedException(SPResource.GetString("NoSlicedXmlForClient", new object[0])));
	}

	public Guid[] GetAllPartitionIds()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		throw new FaultException<AccessDeniedException>(new AccessDeniedException(SPResource.GetString("NoPartitionIdsForClient", new object[0])));
	}

	public LocalizedNameStruct[] GetAllLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged)
	{
		Stamp(metadataObjectStruct);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetAllLocalizedNames(metadataObjectStruct, settingId, merged));
	}

	public LocalizedNameStruct[] GetAllLocalizedNames(uint metadataObjectId, Guid partitionId, string settingId, bool merged)
	{
		Stamp(ref partitionId);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetAllLocalizedNames(metadataObjectId, partitionId, settingId, merged));
	}

	public PropertyStruct[] GetAllProperties(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged)
	{
		Stamp(metadataObjectStruct);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetAllProperties(metadataObjectStruct, settingId, merged));
	}

	public PropertyStruct[] GetAllProperties(uint metadataObjectId, Guid partitionId, string settingId, bool merged)
	{
		Stamp(ref partitionId);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetAllProperties(metadataObjectId, partitionId, settingId, merged));
	}

	public void SaveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string name, string settingId)
	{
		Stamp(metadataObjectStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.SaveLocalizedName(metadataObjectStruct, lcid, name, settingId);
			return (object)null;
		});
	}

	public void ClearLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId)
	{
		Stamp(metadataObjectStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.ClearLocalizedNames(metadataObjectStruct, settingId);
			return (object)null;
		});
	}

	public void RemoveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string settingId)
	{
		Stamp(metadataObjectStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.RemoveLocalizedName(metadataObjectStruct, lcid, settingId);
			return (object)null;
		});
	}

	public void SaveProperty(MetadataObjectStruct metadataObjectStruct, PropertyStruct propertyStruct)
	{
		Stamp(metadataObjectStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.SaveProperty(metadataObjectStruct, propertyStruct);
			return (object)null;
		});
	}

	public void ClearProperties(MetadataObjectStruct metadataObjectStruct, string settingId)
	{
		Stamp(metadataObjectStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.ClearProperties(metadataObjectStruct, settingId);
			return (object)null;
		});
	}

	public void RemoveProperty(MetadataObjectStruct metadataObjectStruct, string name, string settingId)
	{
		Stamp(metadataObjectStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.RemoveProperty(metadataObjectStruct, name, settingId);
			return (object)null;
		});
	}

	public bool HaveRights(MetadataObjectStruct metadataObjectStruct, BdcRights rights, bool fallback, string settingId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Stamp(metadataObjectStruct);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.HaveRights(metadataObjectStruct, rights, fallback, settingId));
	}

	public AccessControlEntryStruct[] GetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback)
	{
		Stamp(metadataObjectStruct);
		return Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			AccessControlEntryStruct[] accessControlEntries = serviceApplication.GetAccessControlEntries(metadataObjectStruct, settingId, fallback);
			List<AccessControlEntryStruct> list = new List<AccessControlEntryStruct>(accessControlEntries);
			AccessControlEntryStruct[] array = accessControlEntries;
			foreach (AccessControlEntryStruct val in array)
			{
				if (BdcAccessControlList.IsSystemAce(val))
				{
					list.Remove(val);
				}
				val.PrincipalName = BdcAccessControlList.TranslateAceToFriendlyString(val);
			}
			return list.ToArray();
		});
	}

	public void SetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, AccessControlEntryStruct[] aces, string settingId)
	{
		Stamp(metadataObjectStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			AccessControlEntryStruct[] array = aces;
			foreach (AccessControlEntryStruct val in array)
			{
				val.PrincipalName = BdcAccessControlList.TranslateFriendlyStringToEncodedClaim(val.PrincipalName);
			}
			serviceApplication.SetAccessControlEntries(metadataObjectStruct, aces, settingId);
			return (object)null;
		});
	}

	public MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct)
	{
		Stamp(rawValues);
		Stamp(parentStruct);
		MetadataObjectStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.Create(rawValues, parentStruct));
		RemovePartitionId(val);
		return val;
	}

	public MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct)
	{
		Stamp(metadataObjectStruct);
		MetadataObjectStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.Update(metadataObjectStruct));
		RemovePartitionId(val);
		return val;
	}

	public void Delete(MetadataObjectStruct metadataObjectStruct)
	{
		Stamp(metadataObjectStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.Delete(metadataObjectStruct);
			return (object)null;
		});
	}

	public void MergeXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct mergedStruct, string settingId, int lcid)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Stamp(parentStruct);
		Stamp(mergedStruct);
		string[] tmpErrors = null;
		MetadataObjectStruct tmpStruct = mergedStruct;
		Pair<string[], MetadataObjectStruct> val = Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			serviceApplication.MergeXml(xml, ref tmpErrors, packageContents, parentStruct, ref tmpStruct, settingId);
			return new Pair<string[], MetadataObjectStruct>(tmpErrors, tmpStruct);
		});
		errors = val.First;
		mergedStruct = val.Second;
		RemovePartitionId(mergedStruct);
	}

	public void ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct, int lcid)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Stamp(parentStruct);
		Stamp(readStruct);
		string[] tmpErrors = null;
		MetadataObjectStruct tmpStruct = readStruct;
		Pair<string[], MetadataObjectStruct> val = Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			serviceApplication.ReadXml(xml, ref tmpErrors, packageContents, parentStruct, ref tmpStruct);
			return new Pair<string[], MetadataObjectStruct>(tmpErrors, tmpStruct);
		});
		errors = val.First;
		readStruct = val.Second;
		RemovePartitionId(readStruct);
	}

	public string WriteXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents, string settingId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Stamp(metadataObjectStruct);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.WriteXml(metadataObjectStruct, packageContents, settingId));
	}

	public void CopyAclAcrossChildren(MetadataObjectStruct metadataObjectStruct)
	{
		Stamp(metadataObjectStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.CopyAclAcrossChildren(metadataObjectStruct);
			return (object)null;
		});
	}

	public void CopyAclAcrossChildrenForSetting(MetadataObjectStruct metadataObjectStruct, string settingId)
	{
		Stamp(metadataObjectStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.CopyAclAcrossChildrenForSetting(metadataObjectStruct, settingId);
			return (object)null;
		});
	}

	public void CopyAclToSetting(MetadataObjectStruct metadataObjectStruct, string settingId)
	{
		Stamp(metadataObjectStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.CopyAclToSetting(metadataObjectStruct, settingId);
			return (object)null;
		});
	}

	public CacheInvalidationRecordStruct[] GetCacheInvalidationRecordsSince(DateTime time)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		throw new FaultException<AccessDeniedException>(new AccessDeniedException(SPResource.GetString("NoCacheInvalidationRecordsForClient", new object[0])));
	}

	public ModelStruct ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, int lcid, bool updateModel)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Stamp((MetadataObjectStruct)(object)adminStruct);
		string[] tmpErrors = null;
		ModelStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.ImportPackage(xml, ref tmpErrors, packageContents, adminStruct, settingId, updateModel));
		errors = tmpErrors;
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public ModelStruct ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, int lcid, bool updateModel, Guid jobId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Stamp((MetadataObjectStruct)(object)adminStruct);
		string[] tmpErrors = null;
		ModelStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.ImportPackage(xml, ref tmpErrors, packageContents, adminStruct, settingId, updateModel, jobId));
		errors = tmpErrors;
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public double GetImportProgress(Guid jobId, Guid partitionId)
	{
		Stamp(ref partitionId);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetImportProgress(jobId, partitionId));
	}

	public string ExportPackage(ModelStruct modelStruct, PackageContents packageContents, string settingId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Stamp((MetadataObjectStruct)(object)modelStruct);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.ExportPackage(modelStruct, packageContents, settingId));
	}

	public ModelStruct GetModelById(uint modelId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		ModelStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetModelById(modelId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public ModelStruct[] GetModelsByName(string wildcardedName, int callerCultureLcid, Guid partitionId)
	{
		Stamp(ref partitionId);
		ModelStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetModelsByName(wildcardedName, callerCultureLcid, partitionId));
		ModelStruct[] array2 = array;
		foreach (ModelStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public ModelStruct GetModelByName(string name, Guid partitionId)
	{
		Stamp(ref partitionId);
		ModelStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetModelByName(name, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public ModelStruct[] GetModelsByEntityId(uint entityId, Guid partitionId)
	{
		Stamp(ref partitionId);
		ModelStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetModelsByEntityId(entityId, partitionId));
		ModelStruct[] array2 = array;
		foreach (ModelStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public void AddEntityToModel(ModelStruct modelStruct, EntityStruct entityStruct)
	{
		Stamp((MetadataObjectStruct)(object)modelStruct);
		Stamp((MetadataObjectStruct)(object)entityStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.AddEntityToModel(modelStruct, entityStruct);
			return (object)null;
		});
	}

	public void RemoveEntityFromModel(ModelStruct modelStruct, EntityStruct entityStruct)
	{
		Stamp((MetadataObjectStruct)(object)modelStruct);
		Stamp((MetadataObjectStruct)(object)entityStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.RemoveEntityFromModel(modelStruct, entityStruct);
			return (object)null;
		});
	}

	public void DeleteNoCascade(MetadataObjectStruct metadataObjectStruct)
	{
		Stamp(metadataObjectStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.DeleteNoCascade(metadataObjectStruct);
			return (object)null;
		});
	}

	public ModelStruct ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, int callerCultureLcid, bool updateModel)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Stamp(applicationRegistryStruct);
		string[] tmpErrors = null;
		ModelStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.ReadXml(xml, ref tmpErrors, packageContents, applicationRegistryStruct, updateModel));
		errors = tmpErrors;
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public List<byte[]> GetLobSystemAllAssembliesBytes(LobSystemStruct lobSystemStruct)
	{
		Stamp((MetadataObjectStruct)(object)lobSystemStruct);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetLobSystemAllAssembliesBytes(lobSystemStruct));
	}

	public byte[] GetLobSystemProxyAssemblyBytesByLobSystemId(LobSystemStruct lobSystemStruct)
	{
		Stamp((MetadataObjectStruct)(object)lobSystemStruct);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetLobSystemProxyAssemblyBytesByLobSystemId(lobSystemStruct));
	}

	public ProxyGenerationResult GetLobSystemDataByLobSystem(LobSystemStruct lobSystemStruct)
	{
		Stamp((MetadataObjectStruct)(object)lobSystemStruct);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetLobSystemDataByLobSystem(lobSystemStruct));
	}

	public void SetLobSystemDataByLobSystemId(uint lobSystemId, ProxyGenerationResult proxyGenerationResult, Guid partitionId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		throw new FaultException<BdcExceptionState>(((BdcException)new AccessDeniedException()).State);
	}

	public LobSystemStruct GetLobSystemByName(string name, Guid partitionId)
	{
		Stamp(ref partitionId);
		LobSystemStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetLobSystemByName(name, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public LobSystemStruct[] GetLobSystemsLikeName(string searchLikeName, int callerCultureLcid, Guid partitionId)
	{
		Stamp(ref partitionId);
		LobSystemStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetLobSystemsLikeName(searchLikeName, callerCultureLcid, partitionId));
		LobSystemStruct[] array2 = array;
		foreach (LobSystemStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public LobSystemStruct[] GetLobSystemsReferencedByEntitiesAssociatedWithModel(uint modelId, LobSystemsInModelQuery queryMode, Guid partitionId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Stamp(ref partitionId);
		LobSystemStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetLobSystemsReferencedByEntitiesAssociatedWithModel(modelId, queryMode, partitionId));
		LobSystemStruct[] array2 = array;
		foreach (LobSystemStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public LobSystemStruct GetLobSystemById(uint lobSystemId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		LobSystemStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetLobSystemById(lobSystemId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public int GetEntityCount(uint lobSystemId, Guid partitionId)
	{
		Stamp(ref partitionId);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetEntityCount(lobSystemId, partitionId));
	}

	public string GetSystemUtilityTypeNameForLobSystem(LobSystemStruct lobSystemStruct)
	{
		Stamp((MetadataObjectStruct)(object)lobSystemStruct);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetSystemUtilityTypeNameForLobSystem(lobSystemStruct));
	}

	public void GenerateProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct)
	{
		Stamp((MetadataObjectStruct)(object)lobSystemStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.GenerateProxyAssemblyForLobSystem(lobSystemStruct);
			return (object)null;
		});
	}

	public void DeleteProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct)
	{
		Stamp((MetadataObjectStruct)(object)lobSystemStruct);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.DeleteProxyAssemblyForLobSystem(lobSystemStruct);
			return (object)null;
		});
	}

	public LobSystemInstanceStruct[] GetLobSystemInstancesForLobSystem(uint lobSystemId, Guid partitionId)
	{
		Stamp(ref partitionId);
		LobSystemInstanceStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetLobSystemInstancesForLobSystem(lobSystemId, partitionId));
		LobSystemInstanceStruct[] array2 = array;
		foreach (LobSystemInstanceStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public LobSystemInstanceStruct GetLobSystemInstanceById(uint lobSystemInstanceId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		LobSystemInstanceStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetLobSystemInstanceById(lobSystemInstanceId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public DataClassStruct[] GetDataClassesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId)
	{
		Stamp(ref partitionId);
		DataClassStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetDataClassesForSystem(lobSystemId, activeOnly, partitionId));
		DataClassStruct[] array2 = array;
		foreach (DataClassStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public DataClassStruct GetDataClassById(uint dataClassId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		DataClassStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetDataClassById(dataClassId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public EntityStruct[] GetEntitiesReferencedByModelId(uint metadataObjectId, EntitiesInModelQuery mode, bool activeOnly, Guid partitionId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Stamp(ref partitionId);
		EntityStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetEntitiesReferencedByModelId(metadataObjectId, mode, activeOnly, partitionId));
		EntityStruct[] array2 = array;
		foreach (EntityStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public EntityStruct[] GetEntitiesLikeNameAndNamespace(string wildcardedNamespace, string wildcardedName, int callerCultureLcid, bool activeOnly, Guid partitionId)
	{
		Stamp(ref partitionId);
		EntityStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetEntitiesLikeNameAndNamespace(wildcardedNamespace, wildcardedName, callerCultureLcid, activeOnly, partitionId));
		EntityStruct[] array2 = array;
		foreach (EntityStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public EntityStruct GetEntityWithNameAndNamespace(string @namespace, string name, Guid partitionId)
	{
		Stamp(ref partitionId);
		EntityStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetEntityWithNameAndNamespace(@namespace, name, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public EntityStruct GetEntityWithNameAndNamespaceAndVersion(string @namespace, string name, Version version, Guid partitionId)
	{
		Stamp(ref partitionId);
		EntityStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetEntityWithNameAndNamespaceAndVersion(@namespace, name, version, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public EntityStruct[] GetEntitiesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId)
	{
		Stamp(ref partitionId);
		EntityStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetEntitiesForSystem(lobSystemId, activeOnly, partitionId));
		EntityStruct[] array2 = array;
		foreach (EntityStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public EntityStruct[] GetEntitiesForAssociationAndRole(uint associationId, byte role, bool activeOnly, Guid partitionId)
	{
		Stamp(ref partitionId);
		EntityStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetEntitiesForAssociationAndRole(associationId, role, activeOnly, partitionId));
		EntityStruct[] array2 = array;
		foreach (EntityStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public void GetEntityNameAndNamespacesForAssociationAndRole(uint associationId, byte role, out string[] namespaces, out string[] names, Guid partitionId)
	{
		Stamp(ref partitionId);
		string[] innerNamespaces = null;
		string[] innerNames = null;
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.GetEntityNameAndNamespacesForAssociationAndRole(associationId, role, ref innerNamespaces, ref innerNames, partitionId);
			return (object)null;
		});
		namespaces = innerNamespaces;
		names = innerNames;
	}

	public void SetDefaultActionForEntity(EntityStruct entityStruct, string actionName, Guid partitionId)
	{
		Stamp((MetadataObjectStruct)(object)entityStruct);
		Stamp(ref partitionId);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.SetDefaultActionForEntity(entityStruct, actionName, partitionId);
			return (object)null;
		});
	}

	public EntityStruct GetEntityById(uint entityId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		EntityStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetEntityById(entityId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public EntityStruct Create(EntityStruct rawValues, LobSystemStruct lobSystemStruct, ModelStruct modelStruct)
	{
		Stamp((MetadataObjectStruct)(object)rawValues);
		Stamp((MetadataObjectStruct)(object)lobSystemStruct);
		Stamp((MetadataObjectStruct)(object)modelStruct);
		EntityStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.Create(rawValues, lobSystemStruct, modelStruct));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public EntityStruct Activate(EntityStruct rawValues)
	{
		Stamp((MetadataObjectStruct)(object)rawValues);
		EntityStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.Activate(rawValues));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public EntityStruct Deactivate(EntityStruct rawValues)
	{
		Stamp((MetadataObjectStruct)(object)rawValues);
		EntityStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.Deactivate(rawValues));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public ActivationErrorRecordStruct[] BulkSwitchActiveOrValidate(ref EntityStruct[] rawValues, bool validate, ModelStruct modelStruct)
	{
		EntityStruct[] array = rawValues;
		foreach (EntityStruct o in array)
		{
			Stamp((MetadataObjectStruct)(object)o);
		}
		EntityStruct[] refRawValues = rawValues;
		ActivationErrorRecordStruct[] result = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.BulkSwitchActiveOrValidate(ref refRawValues, validate, modelStruct));
		rawValues = refRawValues;
		return result;
	}

	public string GetXmlSchemaForView(MethodInstanceStruct methodInstanceStruct)
	{
		Stamp((MetadataObjectStruct)(object)methodInstanceStruct);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetXmlSchemaForView(methodInstanceStruct));
	}

	public ActionStruct GetActionById(uint actionId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		ActionStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetActionById(actionId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public ActionStruct[] GetActionsForEntity(uint entityId, Guid partitionId)
	{
		Stamp(ref partitionId);
		ActionStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetActionsForEntity(entityId, partitionId));
		ActionStruct[] array2 = array;
		foreach (ActionStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public ActionParameterStruct GetActionParameterById(uint actionParameterId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		ActionParameterStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetActionParameterById(actionParameterId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public ActionParameterStruct[] GetActionParametersForAction(uint actionId, Guid partitionId)
	{
		Stamp(ref partitionId);
		ActionParameterStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetActionParametersForAction(actionId, partitionId));
		ActionParameterStruct[] array2 = array;
		foreach (ActionParameterStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public IdentifierStruct GetIdentifierById(uint identifierId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		IdentifierStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetIdentifierById(identifierId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public IdentifierStruct[] GetIdentifiersForEntity(uint entityId, Guid partitionId)
	{
		Stamp(ref partitionId);
		IdentifierStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetIdentifiersForEntity(entityId, partitionId));
		IdentifierStruct[] array2 = array;
		foreach (IdentifierStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public MethodStruct GetMethodById(uint methodId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		MethodStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetMethodById(methodId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public MethodStruct[] GetMethodsForDataClass(uint dataClassId, Guid partitionId)
	{
		Stamp(ref partitionId);
		MethodStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetMethodsForDataClass(dataClassId, partitionId));
		MethodStruct[] array2 = array;
		foreach (MethodStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public bool IsMethodInstantiated(uint methodId, Guid partitionId)
	{
		Stamp(ref partitionId);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.IsMethodInstantiated(methodId, partitionId));
	}

	public FilterDescriptorStruct GetFilterDescriptorById(uint filterDescriptorId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		FilterDescriptorStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetFilterDescriptorById(filterDescriptorId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public FilterDescriptorStruct[] GetFilterDescriptorsForMethod(uint methodId, Guid partitionId)
	{
		Stamp(ref partitionId);
		FilterDescriptorStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetFilterDescriptorsForMethod(methodId, partitionId));
		FilterDescriptorStruct[] array2 = array;
		foreach (FilterDescriptorStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public MethodInstanceStruct GetMethodInstanceById(uint methodInstanceId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		MethodInstanceStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetMethodInstanceById(methodInstanceId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public MethodInstanceStruct[] GetMethodInstancesForDataClass(uint dataClassId, Guid partitionId)
	{
		Stamp(ref partitionId);
		MethodInstanceStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetMethodInstancesForDataClass(dataClassId, partitionId));
		MethodInstanceStruct[] array2 = array;
		foreach (MethodInstanceStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public MethodInstanceStruct[] GetMethodInstancesForMethod(uint methodId, Guid partitionId)
	{
		Stamp(ref partitionId);
		MethodInstanceStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetMethodInstancesForMethod(methodId, partitionId));
		MethodInstanceStruct[] array2 = array;
		foreach (MethodInstanceStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	bool IBdcServiceApplication.CheckPathInMethodInstances(uint dataClassId, string dottedPath, MethodInstanceType type, Guid partitionId, out uint methodInstanceId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Stamp(ref partitionId);
		uint mid = 0u;
		bool result = Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			uint num = default(uint);
			bool result2 = serviceApplication.CheckPathInMethodInstances(dataClassId, dottedPath, type, partitionId, ref num);
			mid = num;
			return result2;
		});
		methodInstanceId = mid;
		return result;
	}

	public ParameterStruct GetParameterById(uint parameterId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		ParameterStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetParameterById(parameterId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public ParameterStruct[] GetParametersForMethod(uint methodId, Guid partitionId)
	{
		Stamp(ref partitionId);
		ParameterStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetParametersForMethod(methodId, partitionId));
		ParameterStruct[] array2 = array;
		foreach (ParameterStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public bool IsParameterReferencedByMethodInstance(uint parameterId, Guid partitionId)
	{
		Stamp(ref partitionId);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.IsParameterReferencedByMethodInstance(parameterId, partitionId));
	}

	public string GetTypeReflectorTypeNameForParameter(ParameterStruct parameterStruct)
	{
		Stamp((MetadataObjectStruct)(object)parameterStruct);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetTypeReflectorTypeNameForParameter(parameterStruct));
	}

	public TypeDescriptorStruct[] GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct)
	{
		Stamp((MetadataObjectStruct)(object)typeDescriptorStruct);
		TypeDescriptorStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(typeDescriptorStruct));
		TypeDescriptorStruct[] array2 = array;
		foreach (TypeDescriptorStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public TypeDescriptorStruct[] GetFieldTypeDescriptorsByMethodInstance(string methodInstanceName, EntityStruct entityStruct)
	{
		Stamp((MetadataObjectStruct)(object)entityStruct);
		TypeDescriptorStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetFieldTypeDescriptorsByMethodInstance(methodInstanceName, entityStruct));
		TypeDescriptorStruct[] array2 = array;
		foreach (TypeDescriptorStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public TypeDescriptorStruct GetTypeDescriptorById(uint typeDescriptorId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		TypeDescriptorStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetTypeDescriptorById(typeDescriptorId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public TypeDescriptorStruct GetRootTypeDescriptorForParameter(uint parameterId, Guid partitionId)
	{
		Stamp(ref partitionId);
		TypeDescriptorStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetRootTypeDescriptorForParameter(parameterId, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public TypeDescriptorStruct[] GetTypeDescriptorsByNameAndLevelForParameter(string name, uint parameterId, int level, Guid partitionId)
	{
		Stamp(ref partitionId);
		TypeDescriptorStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetTypeDescriptorsByNameAndLevelForParameter(name, parameterId, level, partitionId));
		TypeDescriptorStruct[] array2 = array;
		foreach (TypeDescriptorStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public TypeDescriptorStruct[] GetChildTypeDescriptorsForTypeDescriptor(uint parentTypeDescriptorId, Guid partitionId)
	{
		Stamp(ref partitionId);
		TypeDescriptorStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetChildTypeDescriptorsForTypeDescriptor(parentTypeDescriptorId, partitionId));
		TypeDescriptorStruct[] array2 = array;
		foreach (TypeDescriptorStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public TypeDescriptorStruct[] GetTypeDescriptorsForFilterDescriptor(uint filterDescriptorId, Guid partitionId)
	{
		Stamp(ref partitionId);
		TypeDescriptorStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetTypeDescriptorsForFilterDescriptor(filterDescriptorId, partitionId));
		TypeDescriptorStruct[] array2 = array;
		foreach (TypeDescriptorStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public DefaultValueStruct[] GetDefaultValuesForTypeDescriptor(uint typeDescriptorId, Guid partitionId)
	{
		Stamp(ref partitionId);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetDefaultValuesForTypeDescriptor(typeDescriptorId, partitionId));
	}

	public void SetDefaultValuesForTypeDescriptor(DefaultValueStruct defaultValueStruct, Guid partitionId)
	{
		Stamp(ref partitionId);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.SetDefaultValuesForTypeDescriptor(defaultValueStruct, partitionId);
			return (object)null;
		});
	}

	public void DeleteDefaultValueForTypeDescriptor(uint typeDescriptorId, uint methodInstanceId, Guid partitionId)
	{
		Stamp(ref partitionId);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.DeleteDefaultValueForTypeDescriptor(typeDescriptorId, methodInstanceId, partitionId);
			return (DefaultValueStruct[])null;
		});
	}

	public uint GetLevelForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct)
	{
		Stamp((MetadataObjectStruct)(object)typeDescriptorStruct);
		return Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetLevelForTypeDescriptor(typeDescriptorStruct));
	}

	public TypeDescriptorStruct Create(TypeDescriptorStruct rawValues, TypeDescriptorStruct parentTypeDescriptorStruct, ParameterStruct parameterStruct)
	{
		Stamp((MetadataObjectStruct)(object)rawValues);
		Stamp((MetadataObjectStruct)(object)parentTypeDescriptorStruct);
		Stamp((MetadataObjectStruct)(object)parameterStruct);
		TypeDescriptorStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.Create(rawValues, parentTypeDescriptorStruct, parameterStruct));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public TypeDescriptorStruct ReadXml(string xml, out string[] errors, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct, int lcid)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Stamp((MetadataObjectStruct)(object)parameterStruct);
		Stamp((MetadataObjectStruct)(object)parentTypeDescriptorStruct);
		string[] tmpErrors = null;
		TypeDescriptorStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.ReadXml(xml, ref tmpErrors, packageContents, parameterStruct, parentTypeDescriptorStruct));
		errors = tmpErrors;
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public TypeDescriptorStruct MergeXml(string xml, out string[] errors, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct, string settingId, int lcid)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Stamp((MetadataObjectStruct)(object)parameterStruct);
		Stamp((MetadataObjectStruct)(object)parentTypeDescriptorStruct);
		string[] tmpErrors = null;
		TypeDescriptorStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.MergeXml(xml, ref tmpErrors, packageContents, parameterStruct, parentTypeDescriptorStruct, settingId));
		errors = tmpErrors;
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public AssociationStruct GetAssociationById(uint associationId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		AssociationStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetAssociationById(associationId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public AssociationStruct[] GetAssociationsForEntityAndRole(uint entityId, byte role, bool activeOnly, Guid partitionId)
	{
		Stamp(ref partitionId);
		AssociationStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetAssociationsForEntityAndRole(entityId, role, activeOnly, partitionId));
		AssociationStruct[] array2 = array;
		foreach (AssociationStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public AssociationStruct[] GetAssociationsForDataClass(uint dataClassId, Guid partitionId)
	{
		Stamp(ref partitionId);
		AssociationStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetAssociationsForDataClass(dataClassId, partitionId));
		AssociationStruct[] array2 = array;
		foreach (AssociationStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public AssociationStruct[] GetAssociationsForMethod(uint methodId, Guid partitionId)
	{
		Stamp(ref partitionId);
		AssociationStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetAssociationsForMethod(methodId, partitionId));
		AssociationStruct[] array2 = array;
		foreach (AssociationStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public AssociationMemberStruct[] GetAssociationMembersInRole(uint associationId, byte role, Guid partitionId)
	{
		Stamp(ref partitionId);
		AssociationMemberStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetAssociationMembersInRole(associationId, role, partitionId));
		AssociationMemberStruct[] array2 = array;
		foreach (AssociationMemberStruct val in array2)
		{
			val.PartitionId = Guid.Empty;
		}
		return array;
	}

	public AssociationGroupStruct GetAssociationGroupById(uint associationGroupId, bool performErrorCheck, Guid partitionId)
	{
		Stamp(ref partitionId);
		AssociationGroupStruct val = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetAssociationGroupById(associationGroupId, performErrorCheck, partitionId));
		RemovePartitionId((MetadataObjectStruct)(object)val);
		return val;
	}

	public AssociationGroupStruct[] GetAssociationGroupsForEntity(uint entityId, Guid partitionId)
	{
		Stamp(ref partitionId);
		AssociationGroupStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetAssociationGroupsForEntity(entityId, partitionId));
		AssociationGroupStruct[] array2 = array;
		foreach (AssociationGroupStruct o in array2)
		{
			RemovePartitionId((MetadataObjectStruct)(object)o);
		}
		return array;
	}

	public AssociationReferenceStruct[] GetAssociationReferencesForAssociationGroup(uint associationGroupId, Guid partitionId)
	{
		Stamp(ref partitionId);
		AssociationReferenceStruct[] array = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.GetAssociationReferencesForAssociationGroup(associationGroupId, partitionId));
		AssociationReferenceStruct[] array2 = array;
		foreach (AssociationReferenceStruct val in array2)
		{
			val.PartitionId = GetServiceContextSiteSubscriptionId();
		}
		return array;
	}

	public AssociationGroupStruct AddAssociationReferenceToAssociationGroup(AssociationGroupStruct associationGroupStruct, ref AssociationReferenceStruct associationReferenceStruct)
	{
		Stamp((MetadataObjectStruct)(object)associationGroupStruct);
		associationReferenceStruct.PartitionId = GetServiceContextSiteSubscriptionId();
		AssociationReferenceStruct tmpRefStruct = associationReferenceStruct;
		associationGroupStruct = Execute((BdcServiceApplicationProxy serviceApplication) => serviceApplication.AddAssociationReferenceToAssociationGroup(associationGroupStruct, ref tmpRefStruct));
		associationReferenceStruct = tmpRefStruct;
		associationReferenceStruct.PartitionId = GetServiceContextSiteSubscriptionId();
		RemovePartitionId((MetadataObjectStruct)(object)associationGroupStruct);
		return associationGroupStruct;
	}

	public void DeleteAssociationReferenceFromAssociationGroup(AssociationReferenceStruct associationReferenceStruct, Guid partitionId)
	{
		associationReferenceStruct.PartitionId = GetServiceContextSiteSubscriptionId();
		Stamp(ref partitionId);
		Execute(delegate(BdcServiceApplicationProxy serviceApplication)
		{
			serviceApplication.DeleteAssociationReferenceFromAssociationGroup(associationReferenceStruct, partitionId);
			return (object)null;
		});
	}

	private static void RemovePartitionId(MetadataObjectStruct o)
	{
		if (o != null)
		{
			o.PartitionId = Guid.Empty;
		}
	}

	private static void Stamp(MetadataObjectStruct o)
	{
		if (o != null)
		{
			o.PartitionId = GetServiceContextSiteSubscriptionId();
		}
	}

	private static void Stamp(ref Guid g)
	{
		g = GetServiceContextSiteSubscriptionId();
	}

	internal static Guid GetServiceContextSiteSubscriptionId()
	{
		SPServiceContext context = GetContext();
		SPServiceApplicationProxy defaultProxy = context.GetDefaultProxy(typeof(BdcServiceApplicationProxy));
		if ((SPPersistedObject)(object)defaultProxy != (SPPersistedObject)null)
		{
			return SPServiceApplicationProxyUtilities.GetRawPartitionId(defaultProxy, SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscriptionId));
		}
		throw new FaultException<InvalidOperationException>(new InvalidOperationException(SPResource.GetString("NoBdc", new object[0])));
	}

	private static SPServiceContext GetContext()
	{
		SPServiceContext current = SPServiceContext.Current;
		if (current == (SPServiceContext)null)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidContextMaybeNoSiteCollection", new object[0]));
		}
		return current;
	}

	public SafetyNetStruct[] GetThrottlingRules()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		throw new FaultException<AccessDeniedException>(new AccessDeniedException());
	}

	public void AddThrottlingRule(SafetyNetStruct safetyNetStruct)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		throw new FaultException<AccessDeniedException>(new AccessDeniedException());
	}

	public void RemoveThrottlingRule(SafetyNetStruct safetyNetStruct)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		throw new FaultException<AccessDeniedException>(new AccessDeniedException());
	}
}
