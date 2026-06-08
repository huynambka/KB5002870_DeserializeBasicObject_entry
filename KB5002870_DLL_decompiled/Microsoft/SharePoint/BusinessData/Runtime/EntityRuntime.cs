using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Offlining;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Offlining;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class EntityRuntime : DataClassRuntime
{
	private const string LooselyEncodedString = "{0}:{1}";

	private const string IsDeliveryAddressProperty = "IsDeliveryAddress";

	private const string IsEventTypeProperty = "IsEventType";

	private const string SubscriptionIdNameProperty = "SubscriptionIdName";

	private const string IsOnBehalfOfProperty = "IsOnBehalfOfField";

	private static EntityRuntime instance;

	private static object sync = new object();

	private IOfflineController offlineController;

	public new static EntityRuntime Instance
	{
		get
		{
			if (instance == null)
			{
				lock (sync)
				{
					if (instance == null)
					{
						instance = new EntityRuntime();
					}
				}
			}
			return instance;
		}
	}

	public IOfflineController OfflineController
	{
		get
		{
			return offlineController;
		}
		internal set
		{
			offlineController = value;
		}
	}

	protected EntityRuntime()
	{
	}

	public void CheckSystemType(SystemType type)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		bool flag = SPFarm.Local.ServerDebugFlags.Contains(57007);
		bool flag2 = SPFarm.Local.ServerDebugFlags.Contains(57008);
		if ((int)type == 9 && !flag)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_DotNetAssemblyTypeNotSupported"));
		}
		if ((int)type == 2 && !flag2)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_WebServiceTypeNotSupported"));
		}
	}

	public IEntityInstanceEnumerator EnumerateIdentities(IEntity @this, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		if (filterCollection == null)
		{
			throw new ArgumentNullException("filterCollection");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (((IMetadataStruct)((IDataClass)@this).GetLobSystem()).Id != ((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
		}
		CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
		INamedMethodInstanceDictionary methodInstances = ((IDataClass)@this).GetMethodInstances((MethodInstanceType)5);
		if (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances).Count == 0)
		{
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[3]
			{
				((object)(MethodInstanceType)5).ToString(),
				((IMetadataStruct)@this).Name,
				((IDataClass)@this).Namespace
			}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[2]
			{
				"MethodInstanceType",
				((object)(MethodInstanceType)5).ToString()
			}), ExceptionHelper.Instance);
		}
		IMethodInstance value = ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances)[0].Value;
		return EntityInstanceEnumeratorFactory.CreateEntityInstanceEnumerator(@this, value, filterCollection, lobSystemInstance, delegate(IEntity e, IMethodInstance mi, IFilterCollection fc, ILobSystemInstance lsi)
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			object obj = ExecuteFiltered(e, fc, mi, lsi);
			IEntityInstanceEnumerator val = (IEntityInstanceEnumerator)((obj is IEntityInstanceEnumerator) ? obj : null);
			if (val == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), mi, ((IMetadataStruct)mi.GetMethod().GetDataClass()).Name, mi.GetMethod().GetDataClass().Namespace, (obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeof(IEntityInstanceEnumerator).FullName, ((object)mi.MethodInstanceType).ToString()));
			}
			return val;
		});
	}

	public IEntityInstanceEnumerator EnumerateChangedIdentities(IEntity @this, DateTime timeStamp, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		if (filterCollection == null)
		{
			throw new ArgumentNullException("filterCollection");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (((IMetadataStruct)((IDataClass)@this).GetLobSystem()).Id != ((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
		}
		CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
		INamedMethodInstanceDictionary methodInstances = ((IDataClass)@this).GetMethodInstances((MethodInstanceType)11);
		if (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances).Count == 0)
		{
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[3]
			{
				((object)(MethodInstanceType)11).ToString(),
				((IMetadataStruct)@this).Name,
				((IDataClass)@this).Namespace
			}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[2]
			{
				"MethodInstanceType",
				((object)(MethodInstanceType)11).ToString()
			}), ExceptionHelper.Instance);
		}
		IMethodInstance value = ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances)[0].Value;
		FilterCollection filterCollection2 = new FilterCollection();
		foreach (IFilter item in (IEnumerable<IFilter>)filterCollection)
		{
			filterCollection2.Add(item);
		}
		TimestampFilter timestampFilter = TimestampFilter.GetTimestampFilter(value);
		timestampFilter.SetValue(timeStamp);
		filterCollection2.Add((IFilter)(object)timestampFilter);
		return EntityInstanceEnumeratorFactory.CreateEntityInstanceEnumerator(@this, value, (IFilterCollection)(object)filterCollection2, lobSystemInstance, delegate(IEntity e, IMethodInstance mi, IFilterCollection filters, ILobSystemInstance lsi)
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			object obj = ExecuteFiltered(e, filters, mi, lsi);
			IEntityInstanceEnumerator val = (IEntityInstanceEnumerator)((obj is IEntityInstanceEnumerator) ? obj : null);
			if (val == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), mi, ((IMetadataStruct)mi.GetMethod().GetDataClass()).Name, mi.GetMethod().GetDataClass().Namespace, (obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeof(IEntityInstanceEnumerator).FullName, ((object)mi.MethodInstanceType).ToString()));
			}
			return val;
		});
	}

	public IEntityInstanceEnumerator EnumerateDeletedIdentities(IEntity @this, DateTime timeStamp, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		if (filterCollection == null)
		{
			throw new ArgumentNullException("filterCollection");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (((IMetadataStruct)((IDataClass)@this).GetLobSystem()).Id != ((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
		}
		CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
		INamedMethodInstanceDictionary methodInstances = ((IDataClass)@this).GetMethodInstances((MethodInstanceType)12);
		if (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances).Count == 0)
		{
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[3]
			{
				((object)(MethodInstanceType)12).ToString(),
				((IMetadataStruct)@this).Name,
				((IDataClass)@this).Namespace
			}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[2]
			{
				"MethodInstanceType",
				((object)(MethodInstanceType)12).ToString()
			}), ExceptionHelper.Instance);
		}
		IMethodInstance value = ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances)[0].Value;
		FilterCollection filterCollection2 = new FilterCollection();
		foreach (IFilter item in (IEnumerable<IFilter>)filterCollection)
		{
			filterCollection2.Add(item);
		}
		TimestampFilter timestampFilter = TimestampFilter.GetTimestampFilter(value);
		timestampFilter.SetValue(timeStamp);
		filterCollection2.Add((IFilter)(object)timestampFilter);
		return EntityInstanceEnumeratorFactory.CreateEntityInstanceEnumerator(@this, value, (IFilterCollection)(object)filterCollection2, lobSystemInstance, delegate(IEntity e, IMethodInstance mi, IFilterCollection filters, ILobSystemInstance lsi)
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			object obj = ExecuteFiltered(e, filters, mi, lsi);
			IEntityInstanceEnumerator val = (IEntityInstanceEnumerator)((obj is IEntityInstanceEnumerator) ? obj : null);
			if (val == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), mi, ((IMetadataStruct)mi.GetMethod().GetDataClass()).Name, mi.GetMethod().GetDataClass().Namespace, (obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeof(IEntityInstanceEnumerator).FullName, ((object)mi.MethodInstanceType).ToString()));
			}
			return val;
		});
	}

	public object ExecuteScalar(IEntity @this, string methodInstanceName, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (methodInstanceName == null)
		{
			throw new ArgumentNullException("methodInstanceName");
		}
		if (filterCollection == null)
		{
			throw new ArgumentNullException("filterCollection");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id != ((IMetadataStruct)((IDataClass)@this).GetLobSystem()).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
		}
		CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
		IMethodInstance methodInstance = ((IDataClass)@this).GetMethodInstance(methodInstanceName, (MethodInstanceType)6);
		return ExecuteFiltered(@this, filterCollection, methodInstance, lobSystemInstance);
	}

	public IEntityInstance FindSpecific(IEntity @this, Identity identifierValue, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
	{
		return FindSpecific(@this, identifierValue, lobSystemInstance, operationMode, readNow: true);
	}

	public IEntityInstance FindSpecific(IEntity thisEntity, object identifierValue, string specificFinderName, ILobSystemInstance lobSystemInstance)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		if (identifierValue == null)
		{
			throw new ArgumentNullException("identifierValue");
		}
		IIdentifierCollection identifiers = thisEntity.GetIdentifiers();
		if (((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count != 1)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs4"));
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
		return thisEntity.FindSpecific(new Identity(new object[1] { identifierValue }), specificFinderName, lobSystemInstance);
	}

	public IEntityInstance FindSpecific(IEntity thisEntity, Identity entityInstanceIdentity, string specificFinderName, ILobSystemInstance lobSystemInstance)
	{
		//IL_0218: Expected O, but got Unknown
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		if (entityInstanceIdentity == null)
		{
			throw new ArgumentNullException("entityInstanceIdentity");
		}
		if (entityInstanceIdentity.IsTemporary)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_TemporaryIdentityCannotBeUsedInOnlineMode"));
		}
		IIdentifierCollection identifiers = thisEntity.GetIdentifiers();
		object[] identifierValues = entityInstanceIdentity.GetIdentifierValues();
		if (identifierValues.Length != ((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count)
		{
			throw new ArgumentOutOfRangeException("subIdentifierValues", string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_IdentifierCountMismatch"), ((IDataClass)thisEntity).Namespace, ((IMetadataStruct)thisEntity).Name, thisEntity.GetIdentifierCount(), entityInstanceIdentity.IdentifierCount));
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id != ((IMetadataStruct)((IDataClass)thisEntity).GetLobSystem()).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
		}
		CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
		if (identifierValues.Length == 0 && thisEntity.GetIdentifierCount() == 0)
		{
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs6"), (IMetadataObject)(object)thisEntity, "Identifiers", ExceptionHelper.Instance);
		}
		IMethodInstance methodInstance = ((IDataClass)thisEntity).GetMethodInstance(specificFinderName, (MethodInstanceType)2);
		IMethod method = methodInstance.GetMethod();
		IMethodInternal methodInternal = method as IMethodInternal;
		IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
		object[] overrideArgs = methodInternal.CreateDefaultParameterInstancesInternal(methodInstance, nonReturnParameters);
		IdentifierProvider identifierProvider = new IdentifierProvider(overrideArgs, nonReturnParameters);
		CompositeIdentifier primaryIdentifier = identifierProvider.GetPrimaryIdentifier();
		primaryIdentifier.SetIdentity(entityInstanceIdentity);
		object obj = null;
		IEntityInstance val = null;
		IEntityInstanceEnumerator val2 = null;
		try
		{
			obj = ExecuteInternal((IDataClass)(object)thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstance, method, nonReturnParameters, ref overrideArgs, methodInstance.GetFilters());
			val = (IEntityInstance)((obj is IEntityInstance) ? obj : null);
			if (val == null)
			{
				val2 = (IEntityInstanceEnumerator)((obj is IEntityInstanceEnumerator) ? obj : null);
				if (val2 == null)
				{
					throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs10"), (IMetadataObject)(object)methodInstance, "ReturnParameter", ExceptionHelper.Instance);
				}
				if (!((IEnumerator)val2).MoveNext())
				{
					throw new ObjectNotFoundException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs9"));
				}
				val = ((IEnumerator<IEntityInstance>)val2).Current;
				if (((IEnumerator)val2).MoveNext())
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs8"));
				}
			}
		}
		catch (BackendNullReturnException ex)
		{
			BackendNullReturnException ex2 = ex;
			throw new ObjectNotFoundException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs0"), (Exception)(object)ex2);
		}
		finally
		{
			if (val2 != null)
			{
				((ICloseable)val2).Close();
			}
		}
		return val;
	}

	public IEntityInstance FindSpecific(IEntity thisEntity, Identity entityInstanceIdentity, string specificFinderName, ILobSystemInstance lobSystemInstance, bool readNow)
	{
		return FindSpecific(thisEntity, entityInstanceIdentity, specificFinderName, lobSystemInstance, thisEntity.GetDefaultOperationMode(), readNow);
	}

	public IEntityInstance FindSpecific(IEntity @this, Identity identifierValue, ILobSystemInstance lobSystemInstance, OperationMode operationMode, bool readNow)
	{
		IMethodInstance defaultSpecificFinderMethodInstance = EntityCommon.Instance.GetDefaultSpecificFinderMethodInstance(@this);
		if (operationMode != null)
		{
			return FindSpecific(@this, identifierValue, ((IMetadataStruct)defaultSpecificFinderMethodInstance).Name, lobSystemInstance, operationMode, readNow);
		}
		return FindSpecific(@this, identifierValue, ((IMetadataStruct)defaultSpecificFinderMethodInstance).Name, lobSystemInstance, readNow);
	}

	public IFilterCollection GetDefaultFinderFilters(IEntity @this)
	{
		return EntityCommon.Instance.GetDefaultFinderMethodInstance(@this).GetFilters();
	}

	public IEntityInstanceEnumerator FindFiltered(IEntity @this, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
	{
		string name = ((IMetadataStruct)EntityCommon.Instance.GetDefaultFinderMethodInstance(@this)).Name;
		if (operationMode != null)
		{
			return FindFiltered(@this, filterCollection, name, lobSystemInstance, operationMode);
		}
		return FindFiltered(@this, filterCollection, name, lobSystemInstance);
	}

	public IEntityInstanceEnumerator FindFiltered(IEntity thisEntity, IFilterCollection filterCollection, string finderName, ILobSystemInstance lobSystemInstance)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (filterCollection == null)
		{
			throw new ArgumentNullException("filterCollection");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id != ((IMetadataStruct)((IDataClass)thisEntity).GetLobSystem()).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
		}
		CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
		IMethodInstance methodInstance = ((IDataClass)thisEntity).GetMethodInstance(finderName, (MethodInstanceType)1);
		return EntityInstanceEnumeratorFactory.CreateEntityInstanceEnumerator(thisEntity, methodInstance, filterCollection, lobSystemInstance, delegate(IEntity e, IMethodInstance mi, IFilterCollection fc, ILobSystemInstance lsi)
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			object obj = ExecuteFiltered(e, fc, mi, lsi);
			IEntityInstanceEnumerator val = (IEntityInstanceEnumerator)((obj is IEntityInstanceEnumerator) ? obj : null);
			if (val == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), mi, ((IMetadataStruct)mi.GetMethod().GetDataClass()).Name, mi.GetMethod().GetDataClass().Namespace, (obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeof(IEntityInstanceEnumerator).FullName, ((object)mi.MethodInstanceType).ToString()));
			}
			return val;
		});
	}

	internal object ExecuteFiltered(IEntity @this, IFilterCollection filterCollection, IMethodInstance methodInstanceToExecute, ILobSystemInstance lobSystemInstance)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (filterCollection == null)
		{
			throw new ArgumentNullException("filterCollection");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id != ((IMetadataStruct)((IDataClass)@this).GetLobSystem()).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
		}
		CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
		IMethod method = methodInstanceToExecute.GetMethod();
		IMethodInternal methodInternal = method as IMethodInternal;
		IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
		object[] overrideArgs = methodInternal.CreateDefaultParameterInstancesInternal(methodInstanceToExecute, nonReturnParameters);
		DataClassRuntime.ApplyFilters(overrideArgs, filterCollection, method, nonReturnParameters);
		return ExecuteInternal((IDataClass)(object)@this, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstanceToExecute, method, nonReturnParameters, ref overrideArgs, filterCollection);
	}

	public virtual EntityInstanceReference CreateWithFields(IEntity thisEntity, IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary associationInfo, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
	{
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		if (thisEntity == null)
		{
			throw new ArgumentNullException("thisEntity");
		}
		if (fieldValues == null)
		{
			throw new ArgumentNullException("fieldValues");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (operationMode == null)
		{
			throw new ArgumentNullException("operationMode");
		}
		CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
		if ((int)((View)(object)fieldValues.ViewDefinition).MethodInstance.MethodInstanceType != 2)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CreateWithFieldsDoesNotAcceptCreatorView"));
		}
		CacheUsage val = (((int)operationMode.CacheUsage != 0) ? operationMode.CacheUsage : thisEntity.GetDefaultOperationMode().CacheUsage);
		if ((int)val == 1 || OfflineController == null)
		{
			return CreateWithFields(thisEntity, fieldValues, identity, associationInfo, lobSystemInstance);
		}
		if (((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id != ((IMetadataStruct)((IDataClass)thisEntity).GetLobSystem()).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
		}
		if (identity != null)
		{
			RuntimeHelper.Instance.FixIdentity(fieldValues, identity);
		}
		if (associationInfo != null)
		{
			RuntimeHelper.Instance.FixIdentities(fieldValues, associationInfo);
		}
		IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> cacheAssociations = ModelHelper.GetCacheAssociations(associationInfo);
		IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> list = new List<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>>();
		for (int num = cacheAssociations.Count - 1; num >= 0; num--)
		{
			if (!ModelHelper.DoesStoreFK(cacheAssociations[num].First.Association, fieldValues.ViewDefinition))
			{
				list.Add(cacheAssociations[num]);
				cacheAssociations.RemoveAt(num);
			}
		}
		HashCode combinedHashCode = ModelHelper.GetCombinedHashCode(fieldValues.CalculateHashCode(), cacheAssociations);
		Identity val2 = OfflineController.Create(identity, fieldValues.ViewDefinition, ((IMetadataStruct)lobSystemInstance).Name, ModelHelper.GetCacheFields(fieldValues, OfflineController.GetFieldNames(fieldValues.ViewDefinition)), cacheAssociations, combinedHashCode);
		try
		{
			foreach (Pair<AssociationInfo, IList<Pair<IEntity, Identity>>> item in list)
			{
				offlineController.Associate(item.Second, val2, item.First, ((IMetadataStruct)lobSystemInstance).Name);
			}
		}
		catch (Exception ex)
		{
			throw new PartialCreateException("One of the association operations with the newly created instance has failed. See Inner exception for details.", ex, val2);
		}
		string relatedSpecificFinderName = fieldValues.ViewDefinition.RelatedSpecificFinderName;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
		{
			((IDataClass)thisEntity).Namespace.Length,
			((IDataClass)thisEntity).Namespace
		}));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
		{
			((IMetadataStruct)thisEntity).Name.Length,
			((IMetadataStruct)thisEntity).Name
		}));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { relatedSpecificFinderName.Length, relatedSpecificFinderName }));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
		{
			((IMetadataStruct)lobSystemInstance).Name.Length,
			((IMetadataStruct)lobSystemInstance).Name
		}));
		stringBuilder.Append(val2.Serialize());
		return EntityInstanceReference.Deserialize(stringBuilder.ToString(), ((IDataClass)thisEntity).Catalog);
	}

	private EntityInstanceReference CreateWithFields(IEntity thisEntity, IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary associationInfo, ILobSystemInstance lobSystemInstance)
	{
		//IL_0191: Expected O, but got Unknown
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected O, but got Unknown
		MethodInstanceMatchFlags flags = MethodInstanceMatchFlags.SmallerThan;
		IMethodInstance methodInstance = MatchMethodInstance(fieldValues.ViewDefinition, thisEntity, (MethodInstanceType)8, ref flags);
		View view = new View(methodInstance);
		IFieldValueDictionary defaultValues = view.GetDefaultValues();
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (IField item in (IEnumerable<IField>)fieldValues.ViewDefinition.Fields)
		{
			if (view.FieldDictionary.TryGetValue(item.Name, out var value))
			{
				defaultValues[value] = fieldValues[item];
			}
			else
			{
				dictionary.Add(Util.EscapeDotNotationPath(item.Name), fieldValues[item]);
			}
		}
		IExecutionContextInternal current2 = ExecutionContext.Current;
		if (current2 != null && flags != MethodInstanceMatchFlags.EqualTo)
		{
			MethodInstanceMatchFlags flags2 = MethodInstanceMatchFlags.EqualTo;
			current2.FollowingMethodInstance = MatchMethodInstance(fieldValues.ViewDefinition, thisEntity, (MethodInstanceType)9, ref flags2);
		}
		Identity val = Create(thisEntity, defaultValues, identity, associationInfo, lobSystemInstance);
		if (current2 != null)
		{
			current2.FollowingMethodInstance = null;
		}
		EntityInstanceReference result;
		if (flags != MethodInstanceMatchFlags.EqualTo)
		{
			Exception ex = null;
			result = null;
			try
			{
				OperationMode val2 = new OperationMode((CacheUsage)1);
				val2.DoNotDetectConflicts = true;
				string relatedSpecificFinderName = fieldValues.ViewDefinition.RelatedSpecificFinderName;
				IEntityInstance val3 = FindSpecific(thisEntity, val, relatedSpecificFinderName, lobSystemInstance, val2);
				bool flag = false;
				foreach (string key in dictionary.Keys)
				{
					if (!FieldValueHelpers.GetTypeDescriptorByDotNotation(((IFieldValueDictionary)val3).ViewDefinition, key).ContainsReadOnly)
					{
						((IFieldValueDictionary)val3)[key] = dictionary[key];
						flag = true;
					}
				}
				if (flag)
				{
					val3.Update();
				}
				result = new EntityInstanceReference(val3);
			}
			catch (BdcException ex2)
			{
				BdcException ex3 = ex2;
				ex = (Exception)(object)ex3;
			}
			catch (InvalidOperationException ex4)
			{
				ex = ex4;
			}
			if (ex != null)
			{
				throw new PartialCreateException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CreateWithFieldsUpdateFail"), new object[3]
				{
					((IMetadataStruct)thisEntity).Name,
					((IDataClass)thisEntity).Namespace,
					ex.Message
				}), ex, val);
			}
		}
		else
		{
			string relatedSpecificFinderName2 = fieldValues.ViewDefinition.RelatedSpecificFinderName;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
			{
				((IDataClass)thisEntity).Namespace.Length,
				((IDataClass)thisEntity).Namespace
			}));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
			{
				((IMetadataStruct)thisEntity).Name.Length,
				((IMetadataStruct)thisEntity).Name
			}));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { relatedSpecificFinderName2.Length, relatedSpecificFinderName2 }));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
			{
				((IMetadataStruct)lobSystemInstance).Name.Length,
				((IMetadataStruct)lobSystemInstance).Name
			}));
			stringBuilder.Append(val.Serialize());
			result = EntityInstanceReference.Deserialize(stringBuilder.ToString(), ((IDataClass)thisEntity).Catalog);
		}
		return result;
	}

	public virtual Identity Create(IEntity thisEntity, IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary associationInfo, ILobSystemInstance lobSystemInstance)
	{
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		if (thisEntity == null)
		{
			throw new ArgumentNullException("thisEntity");
		}
		if (fieldValues == null)
		{
			throw new ArgumentNullException("fieldValues");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
		if (identity != null && identity.IsTemporary)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_TemporaryIdentityCannotBeUsedInOnlineMode"));
		}
		if (associationInfo != null)
		{
			foreach (IAssociation key in ((Dictionary<IAssociation, EntityInstanceCollection>)(object)associationInfo).Keys)
			{
				foreach (IEntityInstance item in (List<IEntityInstance>)(object)((Dictionary<IAssociation, EntityInstanceCollection>)(object)associationInfo)[key])
				{
					if (item.GetIdentity().IsTemporary)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_TemporaryIdentityCannotBeUsedInOnlineModeForAssociations"));
					}
				}
			}
		}
		IMethodInstance methodInstance = ((View)(object)fieldValues.ViewDefinition).MethodInstance;
		IMethodInternal methodInternal = methodInstance.GetMethod() as IMethodInternal;
		if (methodInstance.HasReturnTypeDescriptor)
		{
			ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
			if (returnTypeDescriptor.IsCollection)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_CreatorHasCollectionReturn"), new object[3]
				{
					((IMetadataStruct)methodInstance).Name,
					((IMetadataStruct)thisEntity).Name,
					((IDataClass)thisEntity).Namespace
				}), (IMetadataObject)(object)methodInstance, "ReturnTypeDescriptor", ExceptionHelper.Instance);
			}
		}
		else if (identity == null)
		{
			identity = RuntimeHelper.Instance.TryExtractIdentity(fieldValues);
			if (identity == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_CreatorDoesNotHaveReturnAndNoIdentityPassedIn"), new object[3]
				{
					((IMetadataStruct)methodInstance).Name,
					((IMetadataStruct)thisEntity).Name,
					((IDataClass)thisEntity).Namespace
				}));
			}
		}
		IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
		object[] args = methodInternal.CreateDefaultParameterInstancesInternal(methodInstance, nonReturnParameters);
		FillInFields(ref args, nonReturnParameters, fieldValues);
		IList<KeyValuePair<IAssociation, EntityInstanceCollection>> list = null;
		if (((IReadOnlyCollection<IParameter>)(object)nonReturnParameters).Count > 0)
		{
			IdentifierProvider identifierProvider = new IdentifierProvider(args, nonReturnParameters);
			if (associationInfo != null)
			{
				IDictionary<IAssociation, IDictionary<IEntity, CompositeIdentifier>> foreignCompositeIdentifiers = identifierProvider.GetForeignCompositeIdentifiers(associationInfo);
				foreach (KeyValuePair<IAssociation, EntityInstanceCollection> item2 in (Dictionary<IAssociation, EntityInstanceCollection>)(object)associationInfo)
				{
					foreach (IEntityInstance item3 in (List<IEntityInstance>)(object)item2.Value)
					{
						if (ModelHelper.DoesStoreFK(item2.Key, fieldValues.ViewDefinition))
						{
							foreignCompositeIdentifiers[item2.Key][item3.Entity].SetIdentity(item3.GetIdentity());
							continue;
						}
						if (list == null)
						{
							list = new List<KeyValuePair<IAssociation, EntityInstanceCollection>>(foreignCompositeIdentifiers.Count);
						}
						list.Add(item2);
					}
				}
			}
			if (identity != null)
			{
				identifierProvider.GetPrimaryIdentifier().SetIdentity(identity);
			}
		}
		object obj = null;
		obj = ExecuteInternal((IDataClass)(object)thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstance, (IMethod)methodInternal, nonReturnParameters, ref args, methodInstance.GetFilters());
		Identity val = null;
		if (obj != null)
		{
			args[methodInstance.GetReturnTypeDescriptor().GetParameter().OrdinalNumber] = obj;
			IdentifierProvider identifierProvider2 = new IdentifierProvider(args, methodInstance.GetReturnTypeDescriptor().GetParameter(), thisEntity);
			val = identifierProvider2.GetPrimaryIdentifierForMethodInstanceReturnTypeDescriptor(methodInstance).GetIdentity();
		}
		else
		{
			if (methodInstance.HasReturnTypeDescriptor)
			{
				throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_CreatorReturnedNull"), new object[3]
				{
					((IMetadataStruct)methodInstance).Name,
					((IMetadataStruct)thisEntity).Name,
					((IDataClass)thisEntity).Namespace
				}));
			}
			val = identity;
		}
		if (list != null)
		{
			try
			{
				foreach (KeyValuePair<IAssociation, EntityInstanceCollection> item4 in list)
				{
					IList<Pair<IEntity, Identity>> entityIdentityPair = ModelHelper.GetEntityIdentityPair(item4.Value);
					Associate(thisEntity, entityIdentityPair, val, item4.Key, lobSystemInstance);
				}
			}
			catch (Exception ex)
			{
				throw new PartialCreateException("One of the association operations with the newly created instance has failed. See Inner exception for details.", ex, val);
			}
		}
		return val;
	}

	private static void FillInFields(ref object[] args, IParameterCollection parameters, IFieldValueDictionary fieldValues)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		IDictionary<string, Pair<ITypeDescriptor, ITypeDescriptor>> dictionary = new Dictionary<string, Pair<ITypeDescriptor, ITypeDescriptor>>();
		foreach (IField item in (IEnumerable<IField>)fieldValues.ViewDefinition.Fields)
		{
			if (dictionary.ContainsKey(item.Name))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs24"), item.Name, ((IMetadataStruct)((View)(object)fieldValues.ViewDefinition).MethodInstance).Name, ((IMetadataStruct)((View)(object)fieldValues.ViewDefinition).MethodInstance.GetMethod().GetDataClass()).Name, ((View)(object)fieldValues.ViewDefinition).MethodInstance.GetMethod().GetDataClass().Namespace), (IMetadataObject)(object)item.TypeDescriptor, "Name", ExceptionHelper.Instance);
			}
			dictionary[item.Name] = default(Pair<ITypeDescriptor, ITypeDescriptor>);
		}
		foreach (IParameter item2 in (IEnumerable<IParameter>)parameters)
		{
			ITypeDescriptorCollection typeDescriptorsRecursive = ((ITypeDescriptorInternal)item2.GetRootTypeDescriptor()).GetTypeDescriptorsRecursive((ITypeDescriptor candidate) => (short)(candidate.Flags & 1) == 1);
			foreach (ITypeDescriptor item3 in (IEnumerable<ITypeDescriptor>)typeDescriptorsRecursive)
			{
				if (dictionary.ContainsKey(((IMetadataStruct)item3).Name))
				{
					Pair<ITypeDescriptor, ITypeDescriptor> val = dictionary[((IMetadataStruct)item3).Name];
					if (val.First == null && val.Second == null)
					{
						dictionary[((IMetadataStruct)item3).Name] = new Pair<ITypeDescriptor, ITypeDescriptor>(item2.GetRootTypeDescriptor(), item3);
						continue;
					}
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs25"), ((IMetadataStruct)item3).Name, ((IMetadataStruct)item3.GetParameter().GetMethod()).Name, item3.GetParameter().GetMethod().GetDataClass()
						.Namespace, ((IMetadataStruct)item3.GetParameter().GetMethod().GetDataClass()).Name, "CreatorField"), (IMetadataObject)(object)item3, "CreatorField", ExceptionHelper.Instance);
					}
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_CreatorUpdaterMismatch"), ((IMetadataStruct)item3).Name, ((IMetadataStruct)item3.GetParameter().GetMethod()).Name, item3.GetParameter().GetMethod().GetDataClass()
						.Namespace, ((IMetadataStruct)item3.GetParameter().GetMethod().GetDataClass()).Name, "CreatorField"), (IMetadataObject)(object)item3, "CreatorField", ExceptionHelper.Instance);
					}
				}
				foreach (IField item4 in (IEnumerable<IField>)fieldValues.ViewDefinition.Fields)
				{
					if (dictionary.ContainsKey(item4.Name))
					{
						Pair<ITypeDescriptor, ITypeDescriptor> val2 = dictionary[item4.Name];
						if (val2.First == null || val2.Second == null)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs26"), item4.Name, ((IMetadataStruct)((IReadOnlyCollection<IParameter>)(object)parameters)[0].GetMethod()).Name, ((IMetadataStruct)((IReadOnlyCollection<IParameter>)(object)parameters)[0].GetMethod().GetDataClass()).Name, ((IReadOnlyCollection<IParameter>)(object)parameters)[0].GetMethod().GetDataClass().Namespace, "Creator"));
						}
						ITypeDescriptor first = val2.First;
						ITypeDescriptor second = val2.Second;
						ITypeReflector typeReflector = second.GetParameter().TypeReflector;
						if (Util.AreTypesIncompatible(second, fieldValues[item4], typeReflector))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs27"), (fieldValues[item4] != null) ? fieldValues[item4] : "null", (fieldValues[item4] != null) ? fieldValues[item4].GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeReflector.GetDotNetType(second).FullName, ((IMetadataStruct)second).Name, ((IMetadataStruct)second.GetParameter()).Name, ((IMetadataStruct)second.GetParameter().GetMethod()).Name, ((IMetadataStruct)second.GetParameter().GetMethod().GetDataClass()).Name, second.GetParameter().GetMethod().GetDataClass()
								.Namespace));
							}
							SetValue(typeReflector, second, first, ref args[first.GetParameter().OrdinalNumber], fieldValues[item4]);
						}
					}
				}

				internal static IMethodInstance MatchMethodInstance(IView matchFrom, IEntity entity, MethodInstanceType matchTo, ref MethodInstanceMatchFlags flags)
				{
					//IL_0015: Unknown result type (might be due to invalid IL or missing references)
					//IL_008e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0090: Invalid comparison between Unknown and I4
					//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
					//IL_00ae: Invalid comparison between Unknown and I4
					//IL_0252: Unknown result type (might be due to invalid IL or missing references)
					bool flag;
					if ((flags & MethodInstanceMatchFlags.DoNotThrow) != MethodInstanceMatchFlags.DoNotThrow)
					{
						flag = false;
					}
					else
					{
						flag = true;
						flags &= ~MethodInstanceMatchFlags.DoNotThrow;
					}
					INamedMethodInstanceDictionary methodInstances = ((IDataClass)entity).GetMethodInstances(matchTo);
					IFieldCollection fields = matchFrom.Fields;
					IMethodInstance result = null;
					MethodInstanceMatchFlags methodInstanceMatchFlags = flags;
					long num = long.MinValue;
					foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances).Values)
					{
						View view = new View(value);
						IDictionary<string, IField> fieldDictionary = view.FieldDictionary;
						long num2 = 0L;
						long num3 = 0L;
						long num4 = 0L;
						foreach (IField item in (IEnumerable<IField>)fields)
						{
							if (item.TypeDescriptor.ContainsReadOnly)
							{
								if ((int)matchTo == 8)
								{
									if (fieldDictionary.ContainsKey(item.Name))
									{
										num2++;
									}
									continue;
								}
								if ((int)matchTo == 9)
								{
									continue;
								}
							}
							if (fieldDictionary.ContainsKey(item.Name))
							{
								num2++;
							}
							else
							{
								num4++;
							}
						}
						num3 = fieldDictionary.Count - num2;
						if (num4 == 0 && num3 == 0)
						{
							flags = MethodInstanceMatchFlags.EqualTo;
							return value;
						}
						long num5 = long.MinValue;
						switch (flags)
						{
						case MethodInstanceMatchFlags.SmallerThan:
							if (num3 == 0)
							{
								num5 = num2 * int.MaxValue - num4;
							}
							break;
						case MethodInstanceMatchFlags.LargerThan:
							if (num4 == 0)
							{
								num5 = num2 * int.MaxValue - num3;
							}
							break;
						case MethodInstanceMatchFlags.Closest:
							num5 = num2 * int.MaxValue - num3 - num4;
							break;
						}
						if (num5 > num)
						{
							result = value;
							num = num5;
							methodInstanceMatchFlags = ((num4 != 0) ? ((num3 == 0) ? MethodInstanceMatchFlags.SmallerThan : MethodInstanceMatchFlags.Closest) : MethodInstanceMatchFlags.LargerThan);
						}
					}
					if (num > long.MinValue)
					{
						flags = methodInstanceMatchFlags;
						return result;
					}
					string text = null;
					if (!flag)
					{
						return null;
					}
					switch (flags)
					{
					case MethodInstanceMatchFlags.Closest:
						text = Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeNotFoundByNameAndCondition_ConditionClosest");
						break;
					case MethodInstanceMatchFlags.EqualTo:
						text = Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeNotFoundByNameAndCondition_ConditionEqual");
						break;
					case MethodInstanceMatchFlags.LargerThan:
						text = Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeNotFoundByNameAndCondition_ConditionLargerThan");
						break;
					case MethodInstanceMatchFlags.SmallerThan:
						text = Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeNotFoundByNameAndCondition_ConditionSmallerThan");
						break;
					}
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeNotFoundByNameAndCondition"), matchTo, text, matchFrom.Name, ((IMetadataStruct)entity).Name, ((IDataClass)entity).Namespace));
				}

				private Identity FindAndGetForeignKeyForDestination(IEntityInstance sourceEntityInstance, IAssociation association, bool throwIfNull)
				{
					//IL_005b: Unknown result type (might be due to invalid IL or missing references)
					if (!ModelHelper.DoesContainFKOnReturn(((IFieldValueDictionary)sourceEntityInstance).ViewDefinition, association, association.GetDestination()))
					{
						string text = ModelHelper.FindSpecificFinderContainingFK(sourceEntityInstance.Entity, association, association.GetDestination());
						if (text != null)
						{
							sourceEntityInstance = sourceEntityInstance.SwitchView(text);
						}
					}
					Identity val = RuntimeHelper.Instance.ExtractIdentity((IFieldValueDictionary)(object)sourceEntityInstance, association, association.GetDestination());
					if (val == null && throwIfNull)
					{
						throw new ObjectNotFoundException(Resources.ResourceManager.GetString("ApplicationRegistry_Assocition_NoValueForForeignKey"));
					}
					return val;
				}

				internal Pair<IMethodInstance, IMethodInstance> FindUpdaterMethodInstances(IEntityInstance thisEntityInstance, IEntity thisEntity)
				{
					//IL_0008: Unknown result type (might be due to invalid IL or missing references)
					return FindUpdaterMethodInstances(((IFieldValueDictionary)thisEntityInstance).ViewDefinition, thisEntity);
				}

				internal Pair<IMethodInstance, IMethodInstance> FindUpdaterMethodInstances(IView thisIView, IEntity thisEntity)
				{
					//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
					//IL_018e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0062: Unknown result type (might be due to invalid IL or missing references)
					//IL_0068: Invalid comparison between Unknown and I4
					//IL_022f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0235: Invalid comparison between Unknown and I4
					//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
					//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
					//IL_0334: Unknown result type (might be due to invalid IL or missing references)
					INamedMethodInstanceDictionary methodInstances = ((IDataClass)thisEntity).GetMethodInstances((MethodInstanceType)9);
					SortedDictionary<int, string> sortedDictionary = new SortedDictionary<int, string>();
					View view = (View)(object)thisIView;
					foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances).Values)
					{
						IView updaterView = thisEntity.GetUpdaterView(((IMetadataStruct)value).Name);
						FieldCollection fieldCollection = (FieldCollection)(object)updaterView.Fields;
						FieldCollection fieldCollection2 = (FieldCollection)(object)view.Fields;
						FieldCollection fieldCollection3 = null;
						if ((int)view.MethodInstance.MethodInstanceType != 2)
						{
							try
							{
								fieldCollection3 = fieldCollection2.SubsetComplement(fieldCollection, (ITypeDescriptor td) => true);
							}
							catch (InvalidOperationException ex)
							{
								throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs24"), ex.Message, ((IMetadataStruct)value).Name, ((IMetadataStruct)value.GetMethod().GetDataClass()).Name, value.GetMethod().GetDataClass().Namespace));
							}
						}
						else
						{
							try
							{
								fieldCollection3 = fieldCollection.SubsetComplement(fieldCollection2, (ITypeDescriptor td) => true);
							}
							catch (InvalidOperationException ex2)
							{
								throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs24"), ex2.Message, ((IMetadataStruct)value).Name, ((IMetadataStruct)value.GetMethod().GetDataClass()).Name, value.GetMethod().GetDataClass().Namespace));
							}
						}
						if (fieldCollection3 != null)
						{
							if (sortedDictionary.ContainsKey(fieldCollection3.Count))
							{
								ULS.SendTraceTag(2471681u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "SpecificFinder is related to more than one Updater.");
								throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_MoreUpdatedMethodInstances"));
							}
							sortedDictionary[fieldCollection3.Count] = ((IMetadataStruct)value).Name;
						}
					}
					using (SortedDictionary<int, string>.Enumerator enumerator2 = sortedDictionary.GetEnumerator())
					{
						if (enumerator2.MoveNext())
						{
							KeyValuePair<int, string> current2 = enumerator2.Current;
							IView updaterView2 = thisEntity.GetUpdaterView(current2.Value);
							IMethodInstance val = null;
							if ((int)view.MethodInstance.MethodInstanceType == 2)
							{
								val = view.MethodInstance;
							}
							else
							{
								string relatedSpecificFinderName = updaterView2.RelatedSpecificFinderName;
								if (string.IsNullOrEmpty(relatedSpecificFinderName))
								{
									throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_View_NoWiderSpecificFinder"), new object[3]
									{
										((IMetadataStruct)((View)(object)updaterView2).MethodInstance).Name,
										((IMetadataStruct)thisEntity).Name,
										((IDataClass)thisEntity).Namespace
									}));
								}
								val = ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)thisEntity).GetMethodInstances())[relatedSpecificFinderName];
							}
							return new Pair<IMethodInstance, IMethodInstance>(((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances)[current2.Value], val);
						}
					}
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_NoBroaderUpdater"), new object[3]
					{
						((IMetadataStruct)view.MethodInstance).Name,
						((IMetadataStruct)thisEntity).Name,
						((IDataClass)thisEntity).Namespace
					}));
				}

				public IEntityInstanceEnumerator FindAssociated(IEntity thisEntity, EntityInstanceCollection sourceEntityInstances, ILobSystemInstance lobSystemInstance)
				{
					INamedAssociationDictionary destinationAssociations = thisEntity.GetDestinationAssociations();
					if (((IReadOnlyCollection<KeyValuePair<string, IAssociation>>)(object)destinationAssociations).Count != 1)
					{
						throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs11"));
					}
					IEnumerator<IAssociation> enumerator = ((IReadOnlyDictionary<string, IAssociation>)(object)destinationAssociations).Values.GetEnumerator();
					enumerator.MoveNext();
					IAssociation current = enumerator.Current;
					return thisEntity.FindAssociated(sourceEntityInstances, current, ((IMethodInstance)current).GetMethod().GetFilters((IMethodInstance)(object)current), lobSystemInstance);
				}

				public IEntityInstanceEnumerator FindAssociated(IEntity thisEntity, EntityInstanceCollection sourceEntityInstances, IFilterCollection filters, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
				{
					INamedAssociationDictionary destinationAssociations = thisEntity.GetDestinationAssociations();
					if (((IReadOnlyCollection<KeyValuePair<string, IAssociation>>)(object)destinationAssociations).Count != 1)
					{
						throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs11"));
					}
					IEnumerator<IAssociation> enumerator = ((IReadOnlyDictionary<string, IAssociation>)(object)destinationAssociations).Values.GetEnumerator();
					enumerator.MoveNext();
					IAssociation current = enumerator.Current;
					return thisEntity.FindAssociated(sourceEntityInstances, current, filters, lobSystemInstance, operationMode);
				}

				public IEntityInstanceEnumerator FindAssociated(IEntity thisEntity, EntityInstanceCollection sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
				{
					return thisEntity.FindAssociated(sourceEntityInstances, association, ((IMethodInstance)association).GetMethod().GetFilters((IMethodInstance)(object)association), lobSystemInstance, operationMode);
				}

				public IEntityInstanceEnumerator FindAssociated(IEntity thisEntity, EntityInstanceCollection sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
				{
					if (((IMetadataStruct)association.GetDestination()).Id != ((IMetadataStruct)thisEntity).Id)
					{
						throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_AssociationNavigatorCanOnlyBeExecutedFromTheDestination"));
					}
					if (filterCollection == null)
					{
						throw new ArgumentNullException("filterCollection");
					}
					CommonInputValidationForAssociations(association, sourceEntityInstances);
					foreach (IEntityInstance item in (List<IEntityInstance>)(object)sourceEntityInstances)
					{
						if (item.GetIdentity().IsTemporary)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_TemporaryIdentityCannotBeUsedInOnlineModeForAssociations"));
						}
					}
					return EntityInstanceEnumeratorFactory.CreateEntityInstanceEnumerator(thisEntity, (IMethodInstance)(object)association, filterCollection, lobSystemInstance, delegate(IEntity e, IMethodInstance mi, IFilterCollection fc, ILobSystemInstance lsi)
					{
						//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
						IAssociation association2 = (IAssociation)(object)((mi is IAssociation) ? mi : null);
						IMethodInternal methodInternal = mi.GetMethod() as IMethodInternal;
						IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
						object[] overrideArgs = methodInternal.CreateDefaultParameterInstancesInternal(mi, nonReturnParameters);
						IdentifierProvider identifierProvider = new IdentifierProvider(overrideArgs, nonReturnParameters);
						IAssociationInternal associationInternal = association as IAssociationInternal;
						if (associationInternal.AssociationType == AssociationTypeEnum.ToOneByDestination)
						{
							CompositeIdentifier primaryIdentifier = identifierProvider.GetPrimaryIdentifier(association.GetDestination());
							IEntityInstance sourceEntityInstance = ((List<IEntityInstance>)(object)sourceEntityInstances)[0];
							Identity identity = FindAndGetForeignKeyForDestination(sourceEntityInstance, association, throwIfNull: true);
							primaryIdentifier.SetIdentity(identity);
						}
						else
						{
							IDictionary<IEntity, CompositeIdentifier> foreignCompositeIdentifiers = identifierProvider.GetForeignCompositeIdentifiers((IList<IEntityInstance>)sourceEntityInstances, association2);
							foreach (IEntityInstance item2 in (List<IEntityInstance>)(object)sourceEntityInstances)
							{
								CompositeIdentifier compositeIdentifier = foreignCompositeIdentifiers[item2.Entity];
								compositeIdentifier.SetIdentity(item2.GetIdentity());
							}
						}
						DataClassRuntime.ApplyFilters(overrideArgs, fc, (IMethod)methodInternal, nonReturnParameters);
						object obj = ExecuteInternal((IDataClass)(object)e, lsi, lsi.GetLobSystem(), mi, (IMethod)methodInternal, nonReturnParameters, ref overrideArgs, fc);
						IEntityInstanceEnumerator val = (IEntityInstanceEnumerator)((obj is IEntityInstanceEnumerator) ? obj : null);
						if (val == null)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), ((IMetadataStruct)association).Name, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, (obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeof(IEntityInstanceEnumerator).FullName, ((object)((IMethodInstance)association).MethodInstanceType).ToString()));
						}
						return val;
					});
				}

				public void AssociateOrDisassociate(IEntity thisEntity, EntityInstanceCollection sourceEntityInstances, IEntityInstance destinationEntityInstance, IAssociation association, ILobSystemInstance lobSystemInstance)
				{
					//IL_0019: Unknown result type (might be due to invalid IL or missing references)
					//IL_0020: Invalid comparison between Unknown and I4
					//IL_0024: Unknown result type (might be due to invalid IL or missing references)
					//IL_002b: Invalid comparison between Unknown and I4
					//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
					//IL_00f2: Invalid comparison between Unknown and I4
					//IL_0189: Unknown result type (might be due to invalid IL or missing references)
					//IL_0190: Invalid comparison between Unknown and I4
					//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
					//IL_01bd: Invalid comparison between Unknown and I4
					//IL_0131: Unknown result type (might be due to invalid IL or missing references)
					if (thisEntity == null)
					{
						throw new ArgumentNullException("thisEntity");
					}
					CommonInputValidationForAssociations(association, sourceEntityInstances);
					if ((int)((IMethodInstance)association).MethodInstanceType != 14 && (int)((IMethodInstance)association).MethodInstanceType != 15)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Association_BadStereotype"), new object[1] { ((IMetadataStruct)association).Name }), "association");
					}
					if (destinationEntityInstance == null)
					{
						throw new ArgumentNullException("destinationEntityInstance");
					}
					if (((IMetadataStruct)association.GetDestination()).Id != ((IMetadataStruct)destinationEntityInstance.Entity).Id)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Association_BadDestination"), new object[3]
						{
							((IMetadataStruct)destinationEntityInstance.Entity).Name,
							((IDataClass)destinationEntityInstance.Entity).Namespace,
							((IMetadataStruct)association).Name
						}), "destinationEntityInstance");
					}
					OperationMode instanceOperationMode = destinationEntityInstance.InstanceOperationMode;
					if ((int)instanceOperationMode.CacheUsage == 1)
					{
						IList<Pair<IEntity, Identity>> list = new List<Pair<IEntity, Identity>>();
						foreach (IEntityInstance item in (List<IEntityInstance>)(object)sourceEntityInstances)
						{
							Identity identity = item.GetIdentity();
							if (identity.IsTemporary)
							{
								throw new InvalidOperationException("Cannot associate in online mode with temporary ids");
							}
							list.Add(new Pair<IEntity, Identity>(item.Entity, identity));
						}
						Identity identity2 = destinationEntityInstance.GetIdentity();
						if (identity2.IsTemporary)
						{
							throw new InvalidOperationException("Cannot associate in online mode with temporary ids");
						}
						AssociateOrDisassociateInternal(thisEntity, list, identity2, association, lobSystemInstance);
					}
					else
					{
						IList<Pair<IEntity, Identity>> entityIdentityPair = ModelHelper.GetEntityIdentityPair(sourceEntityInstances);
						if ((int)((IMethodInstance)association).MethodInstanceType == 14)
						{
							OfflineController.Associate(entityIdentityPair, destinationEntityInstance.GetIdentity(), new AssociationInfo(association), ((IMetadataStruct)lobSystemInstance).Name);
						}
						else if ((int)((IMethodInstance)association).MethodInstanceType == 15)
						{
							OfflineController.Disassociate(entityIdentityPair, destinationEntityInstance.GetIdentity(), new AssociationInfo(association), ((IMetadataStruct)lobSystemInstance).Name);
						}
					}
				}

				internal void AssociateOrDisassociateInternal(IEntity thisEntity, IList<Pair<IEntity, Identity>> sourceEntityInstances, Identity destinationEntityIdentity, IAssociation association, ILobSystemInstance lobSystemInstance)
				{
					//IL_0040: Unknown result type (might be due to invalid IL or missing references)
					//IL_0045: Unknown result type (might be due to invalid IL or missing references)
					IMethod method = ((IMethodInstance)association).GetMethod();
					IMethodInternal methodInternal = method as IMethodInternal;
					object[] overrideArgs = ((IMethod)methodInternal).CreateDefaultParameterInstances((IMethodInstance)(object)association);
					IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
					IdentifierProvider identifierProvider = new IdentifierProvider(overrideArgs, nonReturnParameters);
					IDictionary<IEntity, CompositeIdentifier> foreignCompositeIdentifiers = identifierProvider.GetForeignCompositeIdentifiers(sourceEntityInstances, association);
					foreach (Pair<IEntity, Identity> sourceEntityInstance in sourceEntityInstances)
					{
						CompositeIdentifier compositeIdentifier = foreignCompositeIdentifiers[sourceEntityInstance.First];
						compositeIdentifier.SetIdentity(sourceEntityInstance.Second);
					}
					CompositeIdentifier compositeIdentifier2 = ((((IMetadataStruct)method.GetDataClass()).Id != ((IMetadataStruct)association.GetDestination()).Id) ? identifierProvider.GetForeignIdentifier(association.GetDestination(), association) : identifierProvider.GetPrimaryIdentifier());
					compositeIdentifier2.SetIdentity(destinationEntityIdentity);
					ExecuteInternal((IDataClass)(object)thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), (IMethodInstance)(object)association, method, nonReturnParameters, ref overrideArgs, ((IMethodInstance)association).GetFilters());
				}

				internal void Associate(IEntity thisEntity, IList<Pair<IEntity, Identity>> sourceEntityInstances, Identity destinationEntityIdentity, IAssociation association, ILobSystemInstance lobSystemInstance)
				{
					IAssociation relatedAssociation = ModelHelper.GetRelatedAssociation(association, (MethodInstanceType)14);
					if (relatedAssociation == null)
					{
						throw new InvalidOperationException("There as no Associators for this relationship.");
					}
					AssociateOrDisassociateInternal(thisEntity, sourceEntityInstances, destinationEntityIdentity, relatedAssociation, lobSystemInstance);
				}

				internal void Disassociate(IEntity thisEntity, IList<Pair<IEntity, Identity>> sourceEntityInstances, Identity destinationEntityIdentity, IAssociation association, ILobSystemInstance lobSystemInstance)
				{
					IAssociation relatedAssociation = ModelHelper.GetRelatedAssociation(association, (MethodInstanceType)15);
					if (relatedAssociation == null)
					{
						throw new InvalidOperationException("There as no Disassociators for this relationship.");
					}
					AssociateOrDisassociateInternal(thisEntity, sourceEntityInstances, destinationEntityIdentity, relatedAssociation, lobSystemInstance);
				}

				internal void CommonInputValidationForAssociations(IAssociation association, EntityInstanceCollection sourceEntityInstances)
				{
					if (sourceEntityInstances == null)
					{
						throw new ArgumentNullException("sourceEntityInstances");
					}
					if (association == null)
					{
						throw new ArgumentNullException("association");
					}
					int num = 0;
					INamespacedEntityDictionaryDictionary sources = association.GetSources();
					num = sources.EntityCount;
					if (((List<IEntityInstance>)(object)sourceEntityInstances).Count != num)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs12"), new object[3]
						{
							((IMetadataStruct)association).Name,
							num,
							((List<IEntityInstance>)(object)sourceEntityInstances).Count
						}));
					}
					foreach (IEntityInstance item in (List<IEntityInstance>)(object)sourceEntityInstances)
					{
						if (!((IReadOnlyDictionary<string, INamedEntityDictionary>)(object)sources).ContainsKey(((IDataClass)item.Entity).Namespace) || !((IReadOnlyDictionary<string, IEntity>)(object)((IReadOnlyDictionary<string, INamedEntityDictionary>)(object)sources)[((IDataClass)item.Entity).Namespace]).ContainsKey(((IMetadataStruct)item.Entity).Name))
						{
							throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs23"), new object[3]
							{
								((IMetadataStruct)item.Entity).Name,
								((IDataClass)item.Entity).Namespace,
								((IMetadataStruct)association).Name
							}), "sourceEntityInstances");
						}
					}
				}

				public IEntityInstanceEnumerator FindSpecificMultiple(IEntity thisEntity, IList<Identity> identities, ILobSystemInstance lobSystemInstance)
				{
					OperationMode defaultOperationMode = thisEntity.GetDefaultOperationMode();
					return FindSpecificMultiple(thisEntity, identities, lobSystemInstance, defaultOperationMode);
				}

				public IEntityInstanceEnumerator FindSpecificMultiple(IEntity thisEntity, IList<Identity> identities, ILobSystemInstance lobSystemInstance, OperationMode mode)
				{
					IMethodInstance defaultBulkSpecificFinderMethodInstance = EntityCommon.Instance.GetDefaultBulkSpecificFinderMethodInstance(thisEntity);
					return FindSpecificMultiple(thisEntity, identities, ((IMetadataStruct)defaultBulkSpecificFinderMethodInstance).Name, lobSystemInstance, mode);
				}

				public IEntityInstanceEnumerator FindSpecificMultiple(IEntity thisEntity, IList<Identity> identities, string bulkSpecificFinderName, ILobSystemInstance lobSystemInstance, OperationMode mode)
				{
					//IL_0065: Unknown result type (might be due to invalid IL or missing references)
					//IL_007d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0083: Invalid comparison between Unknown and I4
					if (identities == null)
					{
						throw new ArgumentNullException("identities");
					}
					foreach (Identity identity in identities)
					{
						if (identity == null)
						{
							throw new ArgumentNullException("identities");
						}
					}
					if (bulkSpecificFinderName == null)
					{
						throw new ArgumentNullException("bulkSpecificFinderName");
					}
					if (lobSystemInstance == null)
					{
						throw new ArgumentNullException("lobSystemInstance");
					}
					CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
					if (mode == null)
					{
						mode = thisEntity.GetDefaultOperationMode();
					}
					if ((int)mode.CacheUsage == 1 || OfflineController == null)
					{
						return FindSpecificMultiple(thisEntity, identities, bulkSpecificFinderName, lobSystemInstance);
					}
					if (((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id != ((IMetadataStruct)((IDataClass)thisEntity).GetLobSystem()).Id)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
					}
					ValidateBuilkIdInputs(thisEntity, identities, ((IDataClass)thisEntity).GetMethodInstance(bulkSpecificFinderName, (MethodInstanceType)20));
					IEntityInstanceEnumerator val = OfflineController.ReadMultiple(EntityCommon.Instance.GetBulkSpecificFinderView(thisEntity, bulkSpecificFinderName), identities, lobSystemInstance, mode.AllowPartialData);
					if (val is IOfflineEntityInstanceEnumeratorInternal offlineEntityInstanceEnumeratorInternal)
					{
						offlineEntityInstanceEnumeratorInternal.SharedEntityState = (ISharedEntityState)(object)new SharedEntityState(thisEntity, ((IDataClass)thisEntity).GetMethodInstance(bulkSpecificFinderName, (MethodInstanceType)20), lobSystemInstance);
					}
					return (IEntityInstanceEnumerator)(object)new VerifyingEntityInstanceEnumerator(val, new List<Identity>(identities));
				}

				public IEntityInstanceEnumerator FindSpecificMultiple(IEntity thisEntity, IList<Identity> identities, string bulkSpecificFinderName, ILobSystemInstance lobSystemInstance)
				{
					//IL_0085: Unknown result type (might be due to invalid IL or missing references)
					//IL_0139: Unknown result type (might be due to invalid IL or missing references)
					IMethodInstance methodInstance = ((IDataClass)thisEntity).GetMethodInstance(bulkSpecificFinderName, (MethodInstanceType)20);
					IMethod method = methodInstance.GetMethod();
					IMethodInternal methodInternal = method as IMethodInternal;
					IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
					object[] overrideArgs = SetupBulkIdInputs(thisEntity, identities, methodInstance);
					ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
					if (!returnTypeDescriptor.IsCollection)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BulkSpecificFinderReturnTDNonCollection"), new object[2]
						{
							((IMetadataStruct)returnTypeDescriptor).Name,
							((IMetadataStruct)returnTypeDescriptor).Id
						}), (IMetadataObject)(object)returnTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
					}
					object obj = ExecuteInternal((IDataClass)(object)thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstance, method, nonReturnParameters, ref overrideArgs, methodInstance.GetFilters());
					IEntityInstanceEnumerator val = (IEntityInstanceEnumerator)((obj is IEntityInstanceEnumerator) ? obj : null);
					if (val == null)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), methodInstance, ((IMetadataStruct)methodInstance.GetMethod().GetDataClass()).Name, methodInstance.GetMethod().GetDataClass().Namespace, (val != null) ? ((object)val).GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeof(IEntityInstanceEnumerator).FullName, ((object)methodInstance.MethodInstanceType).ToString()));
					}
					return (IEntityInstanceEnumerator)(object)new VerifyingEntityInstanceEnumerator(val, identities);
				}

				public IEntityInstanceEnumerator BulkEnumerateIds(IEntity thisEntity, IList<Identity> identities, ILobSystemInstance lobSystemInstance)
				{
					//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
					//IL_0139: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
					INamedMethodInstanceDictionary methodInstances = ((IDataClass)thisEntity).GetMethodInstances((MethodInstanceType)24);
					if (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances).Count == 0)
					{
						throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[3]
						{
							((object)(MethodInstanceType)24).ToString(),
							((IMetadataStruct)thisEntity).Name,
							((IDataClass)thisEntity).Namespace
						}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[2]
						{
							"MethodInstanceType",
							((object)(MethodInstanceType)24).ToString()
						}), ExceptionHelper.Instance);
					}
					IMethodInstance value = ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances)[0].Value;
					IMethod method = value.GetMethod();
					IMethodInternal methodInternal = method as IMethodInternal;
					IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
					object[] overrideArgs = SetupBulkIdInputs(thisEntity, identities, value);
					ITypeDescriptor returnTypeDescriptor = value.GetReturnTypeDescriptor();
					if (!returnTypeDescriptor.IsCollection)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BulkSpecificFinderReturnTDNonCollection"), new object[2]
						{
							((IMetadataStruct)returnTypeDescriptor).Name,
							((IMetadataStruct)returnTypeDescriptor).Id
						}), (IMetadataObject)(object)returnTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
					}
					object obj = ExecuteInternal((IDataClass)(object)thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), value, method, nonReturnParameters, ref overrideArgs, value.GetFilters());
					IEntityInstanceEnumerator val = (IEntityInstanceEnumerator)((obj is IEntityInstanceEnumerator) ? obj : null);
					if (val == null)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), value, ((IMetadataStruct)value.GetMethod().GetDataClass()).Name, value.GetMethod().GetDataClass().Namespace, (val != null) ? ((object)val).GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeof(IEntityInstanceEnumerator).FullName, ((object)value.MethodInstanceType).ToString()));
					}
					return (IEntityInstanceEnumerator)(object)new VerifyingEntityInstanceEnumerator(val, identities);
				}

				protected virtual void ValidateBuilkIdInputs(IEntity entityOfIdentities, IList<Identity> identities, IMethodInstance methodInstance)
				{
					//IL_002e: Unknown result type (might be due to invalid IL or missing references)
					//IL_006e: Unknown result type (might be due to invalid IL or missing references)
					if (identities.Count > 1)
					{
						INamedPropertyDictionary properties = ((IMetadataObject)methodInstance).GetProperties();
						object obj = default(object);
						if (!((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("Bulk Input Limit", ref obj))
						{
							throw new MissingMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NoLimit"));
						}
						if (!(obj is int))
						{
							throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NoLimit"));
						}
						if ((int)obj < identities.Count)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_InputExceedsTheLimit"));
						}
					}
					else if (identities.Count == 0)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NoInput"));
					}
					IDictionary<Identity, bool> dictionary = new Dictionary<Identity, bool>();
					for (int i = 0; i < identities.Count; i++)
					{
						if (identities[i] == null)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NullInput"));
						}
						if (dictionary.ContainsKey(identities[i]))
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_DuplicateInput"));
						}
						dictionary.Add(identities[i], value: true);
					}
					dictionary = null;
				}

				protected virtual object[] SetupBulkIdInputs(IEntity entityOfIdentities, IList<Identity> identities, IMethodInstance methodInstance)
				{
					//IL_013c: Unknown result type (might be due to invalid IL or missing references)
					//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
					ValidateBuilkIdInputs(entityOfIdentities, identities, methodInstance);
					object[] array = new object[identities.Count];
					for (int i = 0; i < identities.Count; i++)
					{
						if (identities[i].IsTemporary)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_TemporaryIdentityCannotBeUsedInOnlineMode"));
						}
						array[i] = identities[i].GetIdentifierValues();
					}
					IMethod method = methodInstance.GetMethod();
					IMethodInternal methodInternal = method as IMethodInternal;
					IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
					IIdentifierCollection identifiers = entityOfIdentities.GetIdentifiers();
					CheckAccessMethodInputParameter[] array2 = new CheckAccessMethodInputParameter[((IReadOnlyCollection<IParameter>)(object)method.GetParameters()).Count];
					bool flag = false;
					foreach (IParameter item in (IEnumerable<IParameter>)nonReturnParameters)
					{
						array2[item.OrdinalNumber] = new CheckAccessMethodInputParameter(item, methodInstance, identifiers);
						array2[item.OrdinalNumber].Initialize();
						if (array2[item.OrdinalNumber].ExpectsIdentifierValues)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BulkSpecificFinderNoIdParams"), new object[2]
						{
							((IMetadataStruct)entityOfIdentities).Name,
							((IMetadataStruct)entityOfIdentities).Id
						}), typeof(IMethodInstance), ExceptionHelper.Instance);
					}
					object[] array3 = new object[((IReadOnlyCollection<IParameter>)(object)method.GetParameters()).Count];
					int num = 0;
					CheckAccessMethodInputParameter[] array4 = array2;
					foreach (CheckAccessMethodInputParameter checkAccessMethodInputParameter in array4)
					{
						if (checkAccessMethodInputParameter != null)
						{
							if (checkAccessMethodInputParameter.ExpectsIdentifierValues)
							{
								num += checkAccessMethodInputParameter.SetIdentifierValues(array);
							}
							array3[checkAccessMethodInputParameter.UnderlyingParameter.OrdinalNumber] = checkAccessMethodInputParameter.ParameterInstance;
						}
					}
					if (num % entityOfIdentities.GetIdentifierCount() != 0 || num == 0)
					{
						throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BadInputIdCount"), new object[1] { ((IMetadataStruct)methodInstance).Name }), typeof(IIdentifier), ExceptionHelper.Instance);
					}
					return array3;
				}

				protected virtual object[] SetupBulkIdInputs(IList<IEntity> entitiesOfIdentities, IList<IList<Identity>> identitiesSet, IAssociation association)
				{
					//IL_002e: Unknown result type (might be due to invalid IL or missing references)
					//IL_006e: Unknown result type (might be due to invalid IL or missing references)
					//IL_026f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0324: Unknown result type (might be due to invalid IL or missing references)
					if (identitiesSet.Count > 1)
					{
						INamedPropertyDictionary properties = ((IMetadataObject)association).GetProperties();
						object obj = default(object);
						if (!((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("Bulk Input Limit", ref obj))
						{
							throw new MissingMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NoLimit"));
						}
						if (!(obj is int))
						{
							throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NoLimit"));
						}
						if ((int)obj < identitiesSet.Count)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_InputExceedsTheLimit"));
						}
					}
					else if (identitiesSet.Count == 0)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NoInput"));
					}
					object[] array = new object[identitiesSet.Count];
					IdentifierCollection identifierCollection = new IdentifierCollection();
					foreach (IEntity entitiesOfIdentity in entitiesOfIdentities)
					{
						foreach (IIdentifier item in (IEnumerable<IIdentifier>)entitiesOfIdentity.GetIdentifiers())
						{
							identifierCollection.Add(item);
						}
					}
					for (int i = 0; i < identitiesSet.Count; i++)
					{
						IList<Identity> list = identitiesSet[i];
						int num = 0;
						object[] array2 = new object[identifierCollection.Count];
						for (int j = 0; j < list.Count; j++)
						{
							if (list[j].IsTemporary)
							{
								throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_TemporaryIdentityCannotBeUsedInOnlineMode"));
							}
							object[] identifierValues = list[j].GetIdentifierValues();
							object[] array3 = identifierValues;
							foreach (object obj2 in array3)
							{
								array2[num++] = obj2;
							}
						}
						array[i] = array2;
					}
					IMethod method = ((IMethodInstance)association).GetMethod();
					IMethodInternal methodInternal = method as IMethodInternal;
					IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
					CheckAccessMethodInputParameter[] array4 = new CheckAccessMethodInputParameter[((IReadOnlyCollection<IParameter>)(object)method.GetParameters()).Count];
					bool flag = false;
					foreach (IParameter item2 in (IEnumerable<IParameter>)nonReturnParameters)
					{
						array4[item2.OrdinalNumber] = new CheckAccessMethodInputParameter(item2, (IMethodInstance)(object)association, (IIdentifierCollection)(object)identifierCollection);
						array4[item2.OrdinalNumber].Initialize();
						if (array4[item2.OrdinalNumber].ExpectsIdentifierValues)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						ULS.SendTraceTag(2471682u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Identifier not found in input parameters.");
						throw new MetadataException(Resources.ResourceManager.GetString("ApplicationRegistry_IdentifierNotFound"));
					}
					object[] array5 = new object[((IReadOnlyCollection<IParameter>)(object)method.GetParameters()).Count];
					int num2 = 0;
					CheckAccessMethodInputParameter[] array6 = array4;
					foreach (CheckAccessMethodInputParameter checkAccessMethodInputParameter in array6)
					{
						if (checkAccessMethodInputParameter != null)
						{
							if (checkAccessMethodInputParameter.ExpectsIdentifierValues)
							{
								num2 += checkAccessMethodInputParameter.SetIdentifierValues(array);
							}
							array5[checkAccessMethodInputParameter.UnderlyingParameter.OrdinalNumber] = checkAccessMethodInputParameter.ParameterInstance;
						}
					}
					if (num2 % identifierCollection.Count != 0 || num2 == 0)
					{
						throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BadInputIdCount"), new object[1] { ((IMetadataStruct)association).Name }), typeof(IIdentifier), ExceptionHelper.Instance);
					}
					return array5;
				}

				public IAssociatedIdSetEnumerator BulkEnumerateAssociatedIds(IEntity thisEntity, EntityInstanceCollection sourceInstances, IAssociation methodInstance, ILobSystemInstance lobSystemInstance)
				{
					return BulkEnumerateAssociatedIds(thisEntity, sourceInstances, methodInstance, ((IMethodInstance)methodInstance).GetFilters(), lobSystemInstance);
				}

				public IAssociatedIdSetEnumerator BulkEnumerateAssociatedIds(IEntity thisEntity, EntityInstanceCollection sourceInstances, IAssociation association, IFilterCollection filters, ILobSystemInstance lobSystemInstance)
				{
					//IL_0042: Unknown result type (might be due to invalid IL or missing references)
					//IL_004d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0054: Invalid comparison between Unknown and I4
					//IL_008a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0299: Unknown result type (might be due to invalid IL or missing references)
					//IL_034e: Unknown result type (might be due to invalid IL or missing references)
					//IL_040d: Unknown result type (might be due to invalid IL or missing references)
					if (sourceInstances == null)
					{
						throw new ArgumentNullException("sourceInstances");
					}
					if (association == null)
					{
						throw new ArgumentNullException("association");
					}
					if (filters == null)
					{
						throw new ArgumentNullException("filters");
					}
					if (lobSystemInstance == null)
					{
						throw new ArgumentNullException("lobSystemInstance");
					}
					CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
					if ((int)((IMethodInstance)association).MethodInstanceType != 22)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_IncorrectAssociationStereotype"), new object[3]
						{
							"BulkEnumerateAssociatedIds",
							(object)(MethodInstanceType)22,
							((IMethodInstance)association).MethodInstanceType
						}));
					}
					IDictionary<Identity, bool> dictionary = new Dictionary<Identity, bool>();
					object[] array = new object[((List<IEntityInstance>)(object)sourceInstances).Count];
					IEntity val = null;
					for (int i = 0; i < ((List<IEntityInstance>)(object)sourceInstances).Count; i++)
					{
						IEntityInstance val2 = ((List<IEntityInstance>)(object)sourceInstances)[i];
						Identity identity = val2.GetIdentity();
						if (identity.IsTemporary)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_TemporaryIdentityCannotBeUsedInOnlineModeForAssociations"));
						}
						if (dictionary.ContainsKey(identity))
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_DuplicateInput"));
						}
						dictionary.Add(identity, value: true);
						array[i] = identity.GetIdentifierValues();
						if (val == null)
						{
							val = val2.Entity;
						}
						else if (val2.Entity != val)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_MultipleSources"));
						}
					}
					bool flag = false;
					foreach (IEntity source in association.GetSources())
					{
						if (source == val)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_MultipleSources"));
					}
					IMethod method = ((IMethodInstance)association).GetMethod();
					IMethodInternal methodInternal = method as IMethodInternal;
					IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
					IIdentifierCollection identifiers = val.GetIdentifiers();
					CheckAccessMethodInputParameter[] array2 = new CheckAccessMethodInputParameter[((IReadOnlyCollection<IParameter>)(object)method.GetParameters()).Count];
					bool flag2 = false;
					foreach (IParameter item in (IEnumerable<IParameter>)nonReturnParameters)
					{
						array2[item.OrdinalNumber] = new CheckAccessMethodInputParameter(item, (IMethodInstance)(object)association, identifiers);
						array2[item.OrdinalNumber].Initialize();
						if (array2[item.OrdinalNumber].ExpectsIdentifierValues)
						{
							flag2 = true;
						}
					}
					if (!flag2)
					{
						throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BulkSpecificFinderNoIdParams"), new object[2]
						{
							((IMetadataStruct)thisEntity).Name,
							((IMetadataStruct)thisEntity).Id
						}), typeof(IMethodInstance), ExceptionHelper.Instance);
					}
					object[] overrideArgs = new object[((IReadOnlyCollection<IParameter>)(object)method.GetParameters()).Count];
					int num = 0;
					CheckAccessMethodInputParameter[] array3 = array2;
					foreach (CheckAccessMethodInputParameter checkAccessMethodInputParameter in array3)
					{
						if (checkAccessMethodInputParameter != null)
						{
							if (checkAccessMethodInputParameter.ExpectsIdentifierValues)
							{
								num += checkAccessMethodInputParameter.SetIdentifierValues(array);
							}
							overrideArgs[checkAccessMethodInputParameter.UnderlyingParameter.OrdinalNumber] = checkAccessMethodInputParameter.ParameterInstance;
						}
					}
					if (num % val.GetIdentifierCount() != 0 || num == 0)
					{
						throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BadInputIdCount"), new object[1] { ((IMetadataStruct)association).Name }), typeof(IIdentifier), ExceptionHelper.Instance);
					}
					DataClassRuntime.ApplyFilters(overrideArgs, filters, method, nonReturnParameters);
					object obj = ExecuteInternal((IDataClass)(object)thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), (IMethodInstance)(object)association, method, nonReturnParameters, ref overrideArgs, filters);
					IAssociatedIdSetEnumerator val3 = (IAssociatedIdSetEnumerator)((obj is IAssociatedIdSetEnumerator) ? obj : null);
					if (val3 == null)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), association, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, (val3 != null) ? ((object)val3).GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeof(IEntityInstanceEnumerator).FullName, ((object)((IMethodInstance)association).MethodInstanceType).ToString()));
					}
					return val3;
				}

				public IEntityInstanceEnumerator FindAssociatedMultiple(IEntity thisEntity, IList<EntityInstanceCollection> sourceEntityInstanceSets, IAssociation association, ILobSystemInstance lobSystemInstance)
				{
					if (association == null)
					{
						throw new ArgumentNullException("association");
					}
					IFilterCollection filters = ((IMethodInstance)association).GetFilters();
					return FindAssociatedMultiple(thisEntity, sourceEntityInstanceSets, association, filters, lobSystemInstance, thisEntity.GetDefaultOperationMode());
				}

				public IEntityInstanceEnumerator FindAssociatedMultiple(IEntity thisEntity, IList<EntityInstanceCollection> sourceEntityInstanceSets, IAssociation association, ILobSystemInstance lobSystemInstance, OperationMode mode)
				{
					IFilterCollection filters = ((IMethodInstance)association).GetFilters();
					return FindAssociatedMultiple(thisEntity, sourceEntityInstanceSets, association, filters, lobSystemInstance, mode);
				}

				public IEntityInstanceEnumerator FindAssociatedMultiple(IEntity thisEntity, IList<EntityInstanceCollection> sourceEntityInstanceSets, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode mode)
				{
					//IL_0042: Unknown result type (might be due to invalid IL or missing references)
					//IL_004d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0054: Invalid comparison between Unknown and I4
					//IL_008a: Unknown result type (might be due to invalid IL or missing references)
					//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
					//IL_00b9: Invalid comparison between Unknown and I4
					//IL_0109: Unknown result type (might be due to invalid IL or missing references)
					//IL_010f: Invalid comparison between Unknown and I4
					//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
					//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
					//IL_0203: Unknown result type (might be due to invalid IL or missing references)
					//IL_0208: Unknown result type (might be due to invalid IL or missing references)
					//IL_020c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0214: Unknown result type (might be due to invalid IL or missing references)
					if (sourceEntityInstanceSets == null)
					{
						throw new ArgumentNullException("sourceEntityInstanceSets");
					}
					if (association == null)
					{
						throw new ArgumentNullException("association");
					}
					if (filterCollection == null)
					{
						throw new ArgumentNullException("filterCollection");
					}
					if (lobSystemInstance == null)
					{
						throw new ArgumentNullException("lobSystemInstance");
					}
					CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
					if ((int)((IMethodInstance)association).MethodInstanceType != 23)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_IncorrectAssociationStereotype"), new object[3]
						{
							"FindAssociatedMultiple",
							(object)(MethodInstanceType)23,
							((IMethodInstance)association).MethodInstanceType
						}));
					}
					if (mode == null)
					{
						throw new ArgumentNullException("mode");
					}
					if ((int)((IMethodInstance)association).MethodInstanceType != 23)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_IncorrectAssociationStereotype"), new object[3]
						{
							"FindAssociatedMultiple",
							(object)(MethodInstanceType)23,
							((IMethodInstance)association).MethodInstanceType
						}));
					}
					if ((int)mode.CacheUsage == 1 || OfflineController == null)
					{
						return FindAssociatedMultiple(thisEntity, sourceEntityInstanceSets, association, filterCollection, lobSystemInstance);
					}
					if (((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id != ((IMetadataStruct)((IDataClass)thisEntity).GetLobSystem()).Id)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
					}
					IView associationView = association.GetDestination().GetAssociationView(association);
					IList<IDictionary<Pair<AssociationInfo, IEntity>, Identity>> list = new List<IDictionary<Pair<AssociationInfo, IEntity>, Identity>>();
					foreach (EntityInstanceCollection sourceEntityInstanceSet in sourceEntityInstanceSets)
					{
						CommonInputValidationForAssociations(association, sourceEntityInstanceSet);
						IDictionary<Pair<AssociationInfo, IEntity>, Identity> dictionary = new Dictionary<Pair<AssociationInfo, IEntity>, Identity>();
						foreach (IEntityInstance item2 in (List<IEntityInstance>)(object)sourceEntityInstanceSet)
						{
							dictionary.Add(new Pair<AssociationInfo, IEntity>(new AssociationInfo(association), item2.Entity), item2.GetIdentity());
						}
						foreach (IDictionary<Pair<AssociationInfo, IEntity>, Identity> item3 in list)
						{
							bool flag = true;
							foreach (Pair<AssociationInfo, IEntity> key in item3.Keys)
							{
								if (item3[key] != dictionary[key])
								{
									flag = false;
									break;
								}
							}
							if (flag)
							{
								throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_DuplicateInput"));
							}
						}
						list.Add(dictionary);
					}
					bool reverse = false;
					if (association.AssociationGroup != null)
					{
						reverse = association.AssociationGroup.IsReverse(association);
					}
					IAssociationInternal associationInternal = association as IAssociationInternal;
					IEntityInstanceEnumerator val;
					if (associationInternal.AssociationType != AssociationTypeEnum.ToMany && ModelHelper.DoesStoreFK(association, ((IFieldValueDictionary)((List<IEntityInstance>)(object)sourceEntityInstanceSets[0])[0]).ViewDefinition))
					{
						IList<Identity> list2 = new List<Identity>(sourceEntityInstanceSets.Count);
						foreach (EntityInstanceCollection sourceEntityInstanceSet2 in sourceEntityInstanceSets)
						{
							if (sourceEntityInstanceSet2 == null)
							{
								throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NullInput"));
							}
							if (((List<IEntityInstance>)(object)sourceEntityInstanceSet2).Count != 1)
							{
								throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs12"), new object[3]
								{
									((IMetadataStruct)association).Name,
									association.GetSources().EntityCount,
									((List<IEntityInstance>)(object)sourceEntityInstanceSet2).Count
								}));
							}
							Identity item = FindAndGetForeignKeyForDestination(((List<IEntityInstance>)(object)sourceEntityInstanceSet2)[0], association, throwIfNull: true);
							list2.Add(item);
						}
						val = OfflineController.ReadMultiple(associationView, list2, lobSystemInstance, mode.AllowPartialData);
					}
					else
					{
						IView viewToCheck = associationView;
						string relatedSpecificFinderName = associationView.RelatedSpecificFinderName;
						if (relatedSpecificFinderName != null)
						{
							viewToCheck = association.GetDestination().GetSpecificFinderView(relatedSpecificFinderName);
						}
						val = ((!ModelHelper.DoesStoreFK(association, viewToCheck)) ? OfflineController.QueryAssociatedNonForeignKeyMultiple(associationView, list, ModelHelper.GetCacheFilters(associationView, filterCollection), lobSystemInstance, reverse, mode.AllowPartialData) : OfflineController.QueryAssociatedMultiple(associationView, list, ModelHelper.GetCacheFilters(associationView, filterCollection), lobSystemInstance, mode.AllowPartialData));
					}
					if (val is IOfflineEntityInstanceEnumeratorInternal offlineEntityInstanceEnumeratorInternal)
					{
						offlineEntityInstanceEnumeratorInternal.SharedEntityState = (ISharedEntityState)(object)new SharedEntityState(thisEntity, (IMethodInstance)(object)association, lobSystemInstance);
					}
					return val;
				}

				protected IEntityInstanceEnumerator FindAssociatedMultiple(IEntity thisEntity, IList<EntityInstanceCollection> sourceEntityInstanceSets, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
				{
					//IL_0042: Unknown result type (might be due to invalid IL or missing references)
					//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
					//IL_011a: Unknown result type (might be due to invalid IL or missing references)
					if (sourceEntityInstanceSets == null)
					{
						throw new ArgumentNullException("sourceEntityInstanceSets");
					}
					if (association == null)
					{
						throw new ArgumentNullException("association");
					}
					if (filterCollection == null)
					{
						throw new ArgumentNullException("filterCollection");
					}
					if (lobSystemInstance == null)
					{
						throw new ArgumentNullException("lobSystemInstance");
					}
					CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
					IList<IEntity> list = new List<IEntity>();
					foreach (IEntity source in association.GetSources())
					{
						list.Add(source);
					}
					IList<IList<Identity>> list2 = new List<IList<Identity>>();
					if (sourceEntityInstanceSets.Count == 0)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NoInput"));
					}
					if (sourceEntityInstanceSets.Count > 0)
					{
						INamedPropertyDictionary properties = ((IMetadataObject)association).GetProperties();
						object obj = default(object);
						if (!((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("Bulk Input Limit", ref obj))
						{
							throw new MissingMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NoLimit"));
						}
						if (!(obj is int))
						{
							throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NoLimit"));
						}
						if ((int)obj < sourceEntityInstanceSets.Count)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_InputExceedsTheLimit"));
						}
					}
					foreach (EntityInstanceCollection sourceEntityInstanceSet in sourceEntityInstanceSets)
					{
						if (sourceEntityInstanceSet == null)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NullInput"));
						}
						if (((List<IEntityInstance>)(object)sourceEntityInstanceSet).Count != list.Count)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_BulkNavigatorIncorrectSources"));
						}
						Identity[] array = (Identity[])(object)new Identity[list.Count];
						for (int i = 0; i < list.Count; i++)
						{
							foreach (IEntityInstance item in (List<IEntityInstance>)(object)sourceEntityInstanceSet)
							{
								if (((IMetadataStruct)item.Entity).Id == ((IMetadataStruct)list[i]).Id)
								{
									array[i] = item.GetIdentity();
									break;
								}
							}
							if (array[i] == null)
							{
								throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_BulkNavigatorIncorrectSources"));
							}
						}
						foreach (IList<Identity> item2 in list2)
						{
							bool flag = true;
							for (int j = 0; j < item2.Count; j++)
							{
								if (array[j] != item2[j])
								{
									flag = false;
									break;
								}
							}
							if (flag)
							{
								throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_DuplicateInput"));
							}
						}
						list2.Add(array);
					}
					return FindAssociatedMultiple(thisEntity, list, list2, association, filterCollection, lobSystemInstance);
				}

				protected IEntityInstanceEnumerator FindAssociatedMultiple(IEntity thisEntity, IList<IEntity> entities, IList<IList<Identity>> identitiesSet, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
				{
					if (((IMetadataStruct)association.GetDestination()).Id != ((IMetadataStruct)thisEntity).Id)
					{
						throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_AssociationNavigatorCanOnlyBeExecutedFromTheDestination"));
					}
					if (filterCollection == null)
					{
						throw new ArgumentNullException("filterCollection");
					}
					if (identitiesSet == null)
					{
						throw new ArgumentNullException("identitiesSet");
					}
					if (entities == null)
					{
						throw new ArgumentNullException("entities");
					}
					return EntityInstanceEnumeratorFactory.CreateEntityInstanceEnumerator(thisEntity, (IMethodInstance)(object)association, filterCollection, lobSystemInstance, delegate(IEntity e, IMethodInstance mi, IFilterCollection fc, ILobSystemInstance lsi)
					{
						//IL_0104: Unknown result type (might be due to invalid IL or missing references)
						IMethodInternal methodInternal = mi.GetMethod() as IMethodInternal;
						IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
						object[] overrideArgs = SetupBulkIdInputs(entities, identitiesSet, association);
						methodInternal.CreateDefaultParameterInstancesInternal(mi, nonReturnParameters);
						DataClassRuntime.ApplyFilters(overrideArgs, fc, (IMethod)methodInternal, nonReturnParameters);
						object obj = ExecuteInternal((IDataClass)(object)e, lsi, lsi.GetLobSystem(), mi, (IMethod)methodInternal, nonReturnParameters, ref overrideArgs, fc);
						IEntityInstanceEnumerator result = (IEntityInstanceEnumerator)((obj is IEntityInstanceEnumerator) ? obj : null);
						if (obj == null)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), association, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, (obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeof(IEntityInstanceEnumerator).FullName, ((object)((IMethodInstance)association).MethodInstanceType).ToString()));
						}
						return result;
					});
				}

				public Subscription Subscribe(IEntity thisEntity, EntityEventType eventType, NotificationCallback callback, ILobSystemInstance lobSystemInstance)
				{
					//IL_000e: Unknown result type (might be due to invalid IL or missing references)
					IMethodInstance defaultSubscriberMethodInstance = EntityCommon.Instance.GetDefaultSubscriberMethodInstance(thisEntity);
					return Subscribe(thisEntity, eventType, callback, ((IMetadataStruct)defaultSubscriberMethodInstance).Name, lobSystemInstance);
				}

				public Subscription Subscribe(IEntity thisEntity, EntityEventType eventType, NotificationCallback callback, string subscriberName, ILobSystemInstance lobSystemInstance)
				{
					//IL_0004: Unknown result type (might be due to invalid IL or missing references)
					Dictionary<string, TypeDescriptorValueRepository> additionalTdSubstitutionValues = null;
					return Subscribe(thisEntity, eventType, callback, additionalTdSubstitutionValues, subscriberName, lobSystemInstance);
				}

				public Subscription Subscribe(IEntity thisEntity, EntityEventType eventType, NotificationCallback callback, string onBehalfOfUser, string subscriberName, ILobSystemInstance lobSystemInstance)
				{
					//IL_001b: Unknown result type (might be due to invalid IL or missing references)
					Dictionary<string, TypeDescriptorValueRepository> dictionary = new Dictionary<string, TypeDescriptorValueRepository>(2);
					dictionary["IsOnBehalfOfField"] = new BoolPropertyTypeDescriptorValueRepository(onBehalfOfUser);
					return Subscribe(thisEntity, eventType, callback, dictionary, subscriberName, lobSystemInstance);
				}

				private Subscription Subscribe(IEntity thisEntity, EntityEventType eventType, NotificationCallback callback, Dictionary<string, TypeDescriptorValueRepository> additionalTdSubstitutionValues, string subscriberName, ILobSystemInstance lobSystemInstance)
				{
					//IL_000e: Unknown result type (might be due to invalid IL or missing references)
					//IL_000f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0072: Unknown result type (might be due to invalid IL or missing references)
					//IL_0084: Unknown result type (might be due to invalid IL or missing references)
					//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
					if (thisEntity == null)
					{
						throw new ArgumentNullException("thisEntity");
					}
					if (callback == null)
					{
						throw new ArgumentNullException("callback");
					}
					if (lobSystemInstance == null)
					{
						throw new ArgumentNullException("lobSystemInstance");
					}
					if (!Enum.IsDefined(typeof(EntityEventType), eventType) || (int)eventType == 0)
					{
						throw new ArgumentOutOfRangeException("eventType");
					}
					return BusinessNotificationCallbackHelper.Subscribe(callback, thisEntity, lobSystemInstance, eventType, delegate(string deliveryAddress)
					{
						//IL_0051: Unknown result type (might be due to invalid IL or missing references)
						//IL_005b: Expected I4, but got Unknown
						IMethodInstance methodInstance = ((IDataClass)thisEntity).GetMethodInstance(subscriberName, (MethodInstanceType)25);
						IMethodInternal methodInternal = methodInstance.GetMethod() as IMethodInternal;
						IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
						object[] args = methodInternal.CreateDefaultParameterInstancesInternal(methodInstance, nonReturnParameters);
						Dictionary<string, TypeDescriptorValueRepository> dictionary = new Dictionary<string, TypeDescriptorValueRepository>
						{
							["IsDeliveryAddress"] = new BoolPropertyTypeDescriptorValueRepository(deliveryAddress),
							["IsEventType"] = new BoolPropertyTypeDescriptorValueRepository((int)eventType)
						};
						if (additionalTdSubstitutionValues != null)
						{
							foreach (string key in additionalTdSubstitutionValues.Keys)
							{
								dictionary[key] = additionalTdSubstitutionValues[key];
							}
						}
						FillInFields(nonReturnParameters, dictionary, ref args);
						object obj = null;
						obj = ExecuteInternal((IDataClass)(object)thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstance, (IMethod)methodInternal, nonReturnParameters, ref args, methodInstance.GetFilters());
						SubscriptionIdTypeDescriptorValueRepository valueProvider = new SubscriptionIdTypeDescriptorValueRepository(new Dictionary<string, object>(5));
						return ReadValue(methodInstance.GetReturnTypeDescriptor(), "SubscriptionIdName", valueProvider, obj) as Dictionary<string, object>;
					});
				}

				public void Unsubscribe(IEntity thisEntity, Subscription subscription, ILobSystemInstance lobSystemInstance)
				{
					IMethodInstance defaultUnsubscriberMethodInstance = EntityCommon.Instance.GetDefaultUnsubscriberMethodInstance(thisEntity);
					Unsubscribe(thisEntity, subscription, ((IMetadataStruct)defaultUnsubscriberMethodInstance).Name, lobSystemInstance);
				}

				public void Unsubscribe(IEntity thisEntity, Subscription subscription, string unsubscriberName, ILobSystemInstance lobSystemInstance)
				{
					Dictionary<string, TypeDescriptorValueRepository> additionalTdSubstitutionValues = null;
					Unsubscribe(thisEntity, subscription, additionalTdSubstitutionValues, unsubscriberName, lobSystemInstance);
				}

				public void Unsubscribe(IEntity thisEntity, Subscription subscription, string onBehalfOfUser, string unsubscriberName, ILobSystemInstance lobSystemInstance)
				{
					Dictionary<string, TypeDescriptorValueRepository> dictionary = new Dictionary<string, TypeDescriptorValueRepository>(2);
					dictionary["IsOnBehalfOfField"] = new BoolPropertyTypeDescriptorValueRepository(onBehalfOfUser);
					Unsubscribe(thisEntity, subscription, dictionary, unsubscriberName, lobSystemInstance);
				}

				private void Unsubscribe(IEntity thisEntity, Subscription subscription, Dictionary<string, TypeDescriptorValueRepository> additionalTdSubstitutionValues, string unsubscriberName, ILobSystemInstance lobSystemInstance)
				{
					//IL_0077: Unknown result type (might be due to invalid IL or missing references)
					if (thisEntity == null)
					{
						throw new ArgumentNullException("thisEntity");
					}
					if (subscription == null)
					{
						throw new ArgumentNullException("subscription");
					}
					if (lobSystemInstance == null)
					{
						throw new ArgumentNullException("lobSystemInstance");
					}
					CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
					BusinessNotificationCallbackHelper.Unsubscribe(subscription, delegate
					{
						IMethodInstance methodInstance = ((IDataClass)thisEntity).GetMethodInstance(unsubscriberName, (MethodInstanceType)26);
						IMethodInternal methodInternal = methodInstance.GetMethod() as IMethodInternal;
						IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
						object[] args = methodInternal.CreateDefaultParameterInstancesInternal(methodInstance, nonReturnParameters);
						Dictionary<string, TypeDescriptorValueRepository> dictionary = new Dictionary<string, TypeDescriptorValueRepository>(2) { ["SubscriptionIdName"] = new SubscriptionIdTypeDescriptorValueRepository(subscription.ID) };
						if (additionalTdSubstitutionValues != null)
						{
							foreach (string key in additionalTdSubstitutionValues.Keys)
							{
								dictionary[key] = additionalTdSubstitutionValues[key];
							}
						}
						FillInFields(nonReturnParameters, dictionary, ref args);
						ExecuteInternal((IDataClass)(object)thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstance, (IMethod)methodInternal, nonReturnParameters, ref args, methodInstance.GetFilters());
					});
				}

				private void FillInFields(IParameterCollection inputParams, Dictionary<string, TypeDescriptorValueRepository> values, ref object[] args)
				{
					foreach (IParameter item in (IEnumerable<IParameter>)inputParams)
					{
						Dictionary<string, IList<TypeDescriptorPropertyValuePair>> matchingTypeDescriptors = GetMatchingTypeDescriptors(item, values.Keys);
						foreach (KeyValuePair<string, IList<TypeDescriptorPropertyValuePair>> item2 in matchingTypeDescriptors)
						{
							foreach (TypeDescriptorPropertyValuePair item3 in item2.Value)
							{
								object valueForTypeDescriptor = values[item2.Key].GetValueForTypeDescriptor(item3);
								ITypeReflector typeReflector = item.TypeReflector;
								ITypeDescriptor typeDescriptor = item3.TypeDescriptor;
								SetValue(typeReflector, typeDescriptor, item.GetRootTypeDescriptor(), ref args[item.OrdinalNumber], valueForTypeDescriptor);
							}
						}
					}
				}

				private Dictionary<string, IList<TypeDescriptorPropertyValuePair>> GetMatchingTypeDescriptors(IParameter parameter, ICollection<string> flags)
				{
					Dictionary<string, IList<TypeDescriptorPropertyValuePair>> matchingTypeDescriptors = new Dictionary<string, IList<TypeDescriptorPropertyValuePair>>();
					((ITypeDescriptorInternal)parameter.GetRootTypeDescriptor()).GetTypeDescriptorsRecursive(delegate(ITypeDescriptor candidate)
					{
						INamedPropertyDictionary properties = ((IMetadataObject)candidate).GetProperties();
						object propertyValue = default(object);
						foreach (string flag in flags)
						{
							if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue(flag, ref propertyValue))
							{
								IList<TypeDescriptorPropertyValuePair> list = null;
								list = ((!matchingTypeDescriptors.ContainsKey(flag)) ? new List<TypeDescriptorPropertyValuePair>(4) : matchingTypeDescriptors[flag]);
								TypeDescriptorPropertyValuePair item = new TypeDescriptorPropertyValuePair
								{
									TypeDescriptor = candidate,
									PropertyValue = propertyValue
								};
								list.Add(item);
								matchingTypeDescriptors[flag] = list;
								return true;
							}
						}
						return false;
					});
					return matchingTypeDescriptors;
				}

				private static void SetValue(ITypeReflector typeReflector, ITypeDescriptor td, ITypeDescriptor rootTd, ref object holder, object value)
				{
					if (((IMetadataStruct)td).Id == ((IMetadataStruct)rootTd).Id)
					{
						holder = RuleInterpretingTypeReflector.SetParameterRootValue(td, value);
					}
					else
					{
						typeReflector.Set(td, rootTd, ref holder, value);
					}
				}

				private static object GetValue(ITypeReflector typeReflector, ITypeDescriptor td, ITypeDescriptor rootTd, object value)
				{
					object obj = null;
					if (((IMetadataStruct)td).Id == ((IMetadataStruct)rootTd).Id)
					{
						return RuleInterpretingTypeReflector.GetParameterRootValue(td, value);
					}
					return typeReflector.Get(td, rootTd, value);
				}

				private object ReadValue(ITypeDescriptor typeDescriptor, string flag, TypeDescriptorValueRepository valueProvider, object lobObject)
				{
					if (typeDescriptor == null)
					{
						throw new ArgumentNullException("typeDescriptor");
					}
					if (lobObject == null)
					{
						throw new ArgumentNullException("lobObject");
					}
					if (string.IsNullOrEmpty(flag))
					{
						throw new ArgumentNullException("flag");
					}
					IParameter parameter = typeDescriptor.GetParameter();
					Dictionary<string, IList<TypeDescriptorPropertyValuePair>> matchingTypeDescriptors = GetMatchingTypeDescriptors(parameter, new string[1] { flag });
					if (matchingTypeDescriptors.Count <= 0)
					{
						return string.Empty;
					}
					IList<TypeDescriptorPropertyValuePair> list = matchingTypeDescriptors[flag];
					foreach (TypeDescriptorPropertyValuePair item in list)
					{
						ITypeReflector typeReflector = parameter.TypeReflector;
						object value = GetValue(typeReflector, item.TypeDescriptor, parameter.GetRootTypeDescriptor(), lobObject);
						valueProvider.CollectValueFromTypeDescriptor(item, value);
					}
					return valueProvider.Value;
				}

				internal object ExecuteInternal(IDataClass thisDataClass, ILobSystemInstance lobSystemInstance, ILobSystem lobSystem, IMethodInstance methodInstanceToExecute, IMethod methodToExecute, IParameterCollection nonReturnParameters, ref object[] overrideArgs, IFilterCollection filters)
				{
					//IL_0029: Unknown result type (might be due to invalid IL or missing references)
					//IL_003a: Unknown result type (might be due to invalid IL or missing references)
					//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
					//IL_00ca: Invalid comparison between Unknown and I4
					//IL_00af: Unknown result type (might be due to invalid IL or missing references)
					//IL_00b6: Expected O, but got Unknown
					//IL_0114: Unknown result type (might be due to invalid IL or missing references)
					//IL_011b: Invalid comparison between Unknown and I4
					//IL_013a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0141: Invalid comparison between Unknown and I4
					//IL_014a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0150: Invalid comparison between Unknown and I4
					//IL_0154: Unknown result type (might be due to invalid IL or missing references)
					//IL_015a: Invalid comparison between Unknown and I4
					//IL_015e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0165: Invalid comparison between Unknown and I4
					//IL_0169: Unknown result type (might be due to invalid IL or missing references)
					//IL_0170: Invalid comparison between Unknown and I4
					IEntity val = (IEntity)(object)((thisDataClass is IEntity) ? thisDataClass : null);
					base.ExecuteInternal((IDataClass)(object)val, lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, nonReturnParameters, ref overrideArgs);
					DataClassRuntime.SetOutputFilters(filters, overrideArgs);
					BcsUsage usageEvent = new BcsUsage("BCSRequest", ((object)((ILobSystemStruct)lobSystem).SystemType).ToString(), ((object)methodInstanceToExecute.MethodInstanceType).ToString(), ((IMetadataStruct)lobSystem).Id.ToString(), ((IMetadataStruct)val).Id.ToString(), 0, "", "");
					SPSimpleUsageEventLog.WriteLog(usageEvent);
					if (!methodInstanceToExecute.HasReturnTypeDescriptor)
					{
						return null;
					}
					ITypeDescriptor returnTypeDescriptor = methodInstanceToExecute.GetReturnTypeDescriptor();
					IParameter parameter = returnTypeDescriptor.GetParameter();
					IAssociation val2 = (IAssociation)(object)((methodInstanceToExecute is IAssociation) ? methodInstanceToExecute : null);
					IEntity val3 = null;
					if (val2 == null)
					{
						val3 = (IEntity)methodToExecute.GetDataClass();
					}
					else
					{
						val3 = val2.GetDestination();
						if ((int)methodInstanceToExecute.MethodInstanceType == 13 && !((IMethodInstance)val2).GetReturnTypeDescriptor().IsCollection)
						{
							return WrapAsForeignKeyAssociation(val2, val, parameter, returnTypeDescriptor, overrideArgs[parameter.OrdinalNumber], val3, lobSystemInstance);
						}
					}
					ISystemUtility systemUtility = DataClassRuntime.Instance.GetSystemUtility(((IDataClass)val3).GetLobSystem());
					object obj = overrideArgs[parameter.OrdinalNumber];
					if ((int)methodInstanceToExecute.MethodInstanceType == 22)
					{
						return WrapAsAssociatedIdEnumerator(methodInstanceToExecute, val, parameter, returnTypeDescriptor, overrideArgs[parameter.OrdinalNumber], systemUtility);
					}
					if ((int)methodInstanceToExecute.MethodInstanceType == 26)
					{
						return null;
					}
					if ((int)methodInstanceToExecute.MethodInstanceType != 6 && (int)methodInstanceToExecute.MethodInstanceType != 8 && (int)methodInstanceToExecute.MethodInstanceType != 17 && (int)methodInstanceToExecute.MethodInstanceType != 25)
					{
						return WrapAsEntities(methodInstanceToExecute, val, parameter, returnTypeDescriptor, overrideArgs[parameter.OrdinalNumber], val3, systemUtility, lobSystemInstance);
					}
					return ExtractTargetAndTouchOuterStreams(val, parameter, parameter.GetRootTypeDescriptor(), overrideArgs[parameter.OrdinalNumber], returnTypeDescriptor, parameter.GetRootTypeDescriptor(), 0u);
				}

				protected object WrapAsAssociatedIdEnumerator(IMethodInstance methodInstance, IEntity thisEntity, IParameter parameter, ITypeDescriptor entityInstanceRootTypeDescriptor, object correspondingAdapterObject, ISystemUtility dataSystemUtility)
				{
					if (parameter == null)
					{
						throw new ArgumentNullException("parameter");
					}
					if (dataSystemUtility == null)
					{
						throw new ArgumentNullException("dataSystemUtility");
					}
					if (entityInstanceRootTypeDescriptor == null)
					{
						throw new ArgumentNullException("entityInstanceRootTypeDescriptor");
					}
					IAssociation association = (IAssociation)(object)((methodInstance is IAssociation) ? methodInstance : null);
					ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
					object obj = ExtractTargetAndTouchOuterStreams(thisEntity, parameter, rootTypeDescriptor, correspondingAdapterObject, entityInstanceRootTypeDescriptor, rootTypeDescriptor, 0u);
					if (entityInstanceRootTypeDescriptor.IsCollection && obj != null)
					{
						PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
						permissionSet.Assert();
						try
						{
							try
							{
								obj = dataSystemUtility.CreateEntityInstanceDataEnumerator(obj, (ISharedEntityState)null);
							}
							finally
							{
								PermissionSet.RevertAssert();
							}
						}
						catch
						{
							throw;
						}
					}
					return new AssociatedIdSetEnumerator(association, obj, entityInstanceRootTypeDescriptor);
				}

				protected object WrapAsEntities(IMethodInstance methodInstance, IEntity thisEntity, IParameter parameter, ITypeDescriptor entityInstanceRootTypeDescriptor, object correspondingAdapterObject, IEntity targetEntity, ISystemUtility dataSystemUtility, ILobSystemInstance lobSystemInstance)
				{
					//IL_013e: Unknown result type (might be due to invalid IL or missing references)
					//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
					if (parameter == null)
					{
						throw new ArgumentNullException("parameter");
					}
					if (dataSystemUtility == null)
					{
						throw new ArgumentNullException("dataSystemUtility");
					}
					if (entityInstanceRootTypeDescriptor == null)
					{
						throw new ArgumentNullException("entityInstanceRootTypeDescriptor");
					}
					if (targetEntity == null)
					{
						throw new ArgumentNullException("targetEntity");
					}
					ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
					object obj = ExtractTargetAndTouchOuterStreams(thisEntity, parameter, rootTypeDescriptor, correspondingAdapterObject, entityInstanceRootTypeDescriptor, rootTypeDescriptor, 0u);
					if (entityInstanceRootTypeDescriptor.IsCollection)
					{
						ITypeDescriptorCollection childTypeDescriptors = entityInstanceRootTypeDescriptor.GetChildTypeDescriptors();
						if (((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors).Count != 1)
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IsCollectionHasMultipleChildren"), ((IMetadataStruct)entityInstanceRootTypeDescriptor).Name, ((IMetadataStruct)entityInstanceRootTypeDescriptor).Id, ((IMetadataStruct)parameter).Name, ((IMetadataStruct)parameter).Id), (IMetadataObject)(object)entityInstanceRootTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
						}
						SharedEntityState sharedEntityState = new SharedEntityState(targetEntity, methodInstance, lobSystemInstance);
						IEnumerator lobAdapterEnumerator = null;
						PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
						permissionSet.Assert();
						try
						{
							try
							{
								lobAdapterEnumerator = ((obj == null) ? null : dataSystemUtility.CreateEntityInstanceDataEnumerator(obj, (ISharedEntityState)(object)sharedEntityState));
							}
							finally
							{
								PermissionSet.RevertAssert();
							}
						}
						catch
						{
							throw;
						}
						return new EntityInstanceEnumeratorBase(lobAdapterEnumerator, (ISharedEntityState)(object)sharedEntityState);
					}
					if (obj == null)
					{
						throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull")));
					}
					IEntityInstance val = null;
					try
					{
						return new AbstractEntityInstance(methodInstance, obj, lobSystemInstance);
					}
					catch (TargetInvocationException ex)
					{
						if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
						{
							PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Error while invoking the Individual constructor for the EntityInstance: ");
							Exception ex2 = ex;
							int num = 1;
							while (ex2 != null)
							{
								PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
								PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
								ex2 = ex2.InnerException;
								num++;
							}
						}
						throw ex.InnerException;
					}
				}

				protected virtual object WrapAsForeignKeyAssociation(IAssociation association, IEntity thisEntity, IParameter parameter, ITypeDescriptor entityInstanceRootTypeDescriptor, object correspondingAdapterObject, IEntity targetEntity, ILobSystemInstance lobSystemInstance)
				{
					ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
					object obj = ExtractTargetAndTouchOuterStreams(thisEntity, parameter, rootTypeDescriptor, correspondingAdapterObject, entityInstanceRootTypeDescriptor, rootTypeDescriptor, 0u);
					IEnumerator lobAdapterEnumerator = ((obj == null) ? null : new object[1] { obj }.GetEnumerator());
					return new EntityInstanceEnumeratorBase(lobAdapterEnumerator, (ISharedEntityState)(object)new SharedEntityState(targetEntity, (IMethodInstance)(object)association, lobSystemInstance));
				}

				public byte[] GetSecurityDescriptor(IEntity @this, Identity entityInstanceIdentity, ILobSystemInstance lobSystemInstance)
				{
					//IL_009f: Unknown result type (might be due to invalid IL or missing references)
					//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
					//IL_0102: Unknown result type (might be due to invalid IL or missing references)
					//IL_02af: Unknown result type (might be due to invalid IL or missing references)
					if (entityInstanceIdentity == null)
					{
						throw new ArgumentNullException("entityInstanceIdentity");
					}
					if (entityInstanceIdentity.IsTemporary)
					{
						ULS.SendTraceTag(2471683u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Temporary identities are only valid in Online mode, and specifically on the machine they are created on. Please specify the operation mode explicitly as Cached or Offline.");
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TemporaryIdentifierNotValid"));
					}
					IIdentifierCollection identifiers = @this.GetIdentifiers();
					object[] identifierValues = entityInstanceIdentity.GetIdentifierValues();
					if (identifierValues.Length != ((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count)
					{
						ULS.SendTraceTag(2471684u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Please provide values for all the Identifiers defined for the Entity.");
						throw new ArgumentOutOfRangeException("subIdentifierValues", Resources.ResourceManager.GetString("ApplicationRegistry_MismatchIdentifierAndValueCount"));
					}
					if (lobSystemInstance == null)
					{
						throw new ArgumentNullException("lobSystemInstance");
					}
					CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
					if (((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id != ((IMetadataStruct)((IDataClass)@this).GetLobSystem()).Id)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
					}
					if (identifierValues.Length == 0 && @this.GetIdentifierCount() == 0)
					{
						throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs6"), (IMetadataObject)(object)@this, "Identifiers", ExceptionHelper.Instance);
					}
					INamedMethodInstanceDictionary methodInstances = ((IDataClass)@this).GetMethodInstances((MethodInstanceType)17);
					if (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances).Count == 0)
					{
						throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[3]
						{
							((object)(MethodInstanceType)17).ToString(),
							((IMetadataStruct)@this).Name,
							((IDataClass)@this).Namespace
						}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[2]
						{
							"MethodInstanceType",
							((object)(MethodInstanceType)17).ToString()
						}), ExceptionHelper.Instance);
					}
					IMethodInstance value = ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances)[0].Value;
					IMethod method = value.GetMethod();
					IMethodInternal methodInternal = method as IMethodInternal;
					IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
					object[] overrideArgs = methodInternal.CreateDefaultParameterInstancesInternal(value, nonReturnParameters);
					IdentifierProvider identifierProvider = new IdentifierProvider(overrideArgs, nonReturnParameters);
					CompositeIdentifier primaryIdentifier = identifierProvider.GetPrimaryIdentifier();
					primaryIdentifier.SetIdentity(entityInstanceIdentity);
					object obj = ExecuteInternal((IDataClass)(object)@this, lobSystemInstance, lobSystemInstance.GetLobSystem(), value, method, nonReturnParameters, ref overrideArgs, value.GetFilters());
					if (obj is byte[] result)
					{
						return result;
					}
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), value, ((IMetadataStruct)value.GetMethod().GetDataClass()).Name, value.GetMethod().GetDataClass().Namespace, (obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), "byte[]", ((object)value.MethodInstanceType).ToString()));
				}

				public long[] CheckAccess(IEntity thisEntity, Identity[] identityArray, ILobSystemInstance lobSystemInstance)
				{
					//IL_0055: Unknown result type (might be due to invalid IL or missing references)
					//IL_017c: Unknown result type (might be due to invalid IL or missing references)
					//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
					if (identityArray == null)
					{
						throw new ArgumentNullException("identityArray");
					}
					if (lobSystemInstance == null)
					{
						throw new ArgumentNullException("lobSystemInstance");
					}
					if (((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id != ((IMetadataStruct)((IDataClass)thisEntity).GetLobSystem()).Id)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
					}
					CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
					object[] array = new object[identityArray.Length];
					for (int i = 0; i < identityArray.Length; i++)
					{
						array[i] = identityArray[i].GetIdentifierValues();
					}
					IMethodInstance defaultAccessCheckerMethodInstance = EntityCommon.Instance.GetDefaultAccessCheckerMethodInstance(thisEntity);
					IMethod method = defaultAccessCheckerMethodInstance.GetMethod();
					IMethodInternal methodInternal = method as IMethodInternal;
					IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
					IIdentifierCollection identifiers = thisEntity.GetIdentifiers();
					CheckAccessMethodInputParameter[] array2 = new CheckAccessMethodInputParameter[((IReadOnlyCollection<IParameter>)(object)method.GetParameters()).Count];
					CheckAccessMethodInputParameter checkAccessMethodInputParameter = null;
					foreach (IParameter item in (IEnumerable<IParameter>)nonReturnParameters)
					{
						array2[item.OrdinalNumber] = new CheckAccessMethodInputParameter(item, defaultAccessCheckerMethodInstance, identifiers);
						array2[item.OrdinalNumber].Initialize();
						if (array2[item.OrdinalNumber].ExpectsIdentifierValues)
						{
							checkAccessMethodInputParameter = array2[item.OrdinalNumber];
						}
					}
					if (checkAccessMethodInputParameter == null)
					{
						throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CheckAccessNoIdParams"), new object[2]
						{
							((IMetadataStruct)thisEntity).Name,
							((IMetadataStruct)thisEntity).Id
						}), typeof(IMethodInstance), ExceptionHelper.Instance);
					}
					ITypeDescriptor returnTypeDescriptor = defaultAccessCheckerMethodInstance.GetReturnTypeDescriptor();
					if (returnTypeDescriptor.IsCollection)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CheckAccessReturnTDNonCollection"), new object[2]
						{
							((IMetadataStruct)returnTypeDescriptor).Name,
							((IMetadataStruct)returnTypeDescriptor).Id
						}), (IMetadataObject)(object)returnTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
					}
					ITypeDescriptor val = (returnTypeDescriptor.IsRoot() ? null : returnTypeDescriptor.GetParentTypeDescriptor());
					IParameter parameter = returnTypeDescriptor.GetParameter();
					while (val != null && !val.IsCollection)
					{
						val = (val.IsRoot() ? null : val.GetParentTypeDescriptor());
					}
					ISystemUtility systemUtility = DataClassRuntime.Instance.GetSystemUtility(((IDataClass)thisEntity).GetLobSystem());
					if (checkAccessMethodInputParameter.ExpectsMultipleIdentifierValues)
					{
						return ExecuteCheckAccessBatch(thisEntity, array, returnTypeDescriptor, val, parameter, array2, defaultAccessCheckerMethodInstance, method, nonReturnParameters, systemUtility, lobSystemInstance, ((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count);
					}
					return ExecuteCheckAccessMultithreaded(thisEntity, array, returnTypeDescriptor, val, parameter, array2, defaultAccessCheckerMethodInstance, method, nonReturnParameters, systemUtility, lobSystemInstance, ((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count);
				}

				protected object ExtractTargetAndTouchOuterStreams(IEntity thisEntity, IParameter parameter, ITypeDescriptor nodeParentTypeDescriptor, object nodeAdapterObject, ITypeDescriptor targetTypeDescriptor, ITypeDescriptor node, uint recursionLevel)
				{
					//IL_0050: Unknown result type (might be due to invalid IL or missing references)
					if (recursionLevel > 20)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs22"), new object[2]
						{
							((IMetadataStruct)node).Id,
							20u
						}), (IMetadataObject)(object)node, "ParentTypeDescriptorId", ExceptionHelper.Instance);
					}
					if (nodeAdapterObject == null)
					{
						return null;
					}
					ITypeReflector typeReflector = parameter.TypeReflector;
					if (typeReflector is RuleInterpretingTypeReflector ruleInterpretingTypeReflector)
					{
						nodeAdapterObject = ruleInterpretingTypeReflector.ConvertToFrontEnd(nodeParentTypeDescriptor, nodeAdapterObject);
					}
					nodeAdapterObject = parameter.TypeReflector.Get(node, nodeParentTypeDescriptor, nodeAdapterObject);
					if (((IMetadataStruct)node).Id == ((IMetadataStruct)targetTypeDescriptor).Id)
					{
						return nodeAdapterObject;
					}
					object result = null;
					if (!node.IsLeaf())
					{
						foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)node.GetChildTypeDescriptors())
						{
							object obj = ExtractTargetAndTouchOuterStreams(thisEntity, parameter, node, nodeAdapterObject, targetTypeDescriptor, item, recursionLevel + 1);
							if (obj != null)
							{
								result = obj;
							}
						}
					}
					return result;
				}

				internal long[] ExecuteCheckAccessBatch(IEntity thisEntity, object[] subIdentifierArrayArray, ITypeDescriptor returnTypeDescriptor, ITypeDescriptor returnCollectionTypeDescriptor, IParameter returnParameter, CheckAccessMethodInputParameter[] inputParameterDefinitions, IMethodInstance checkAccessMethodInstance, IMethod checkAccessMethod, IParameterCollection nonReturnParameters, ISystemUtility dataSystemUtility, ILobSystemInstance lobSystemInstance, int entityIdentifierCount)
				{
					//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
					//IL_0117: Unknown result type (might be due to invalid IL or missing references)
					//IL_0163: Unknown result type (might be due to invalid IL or missing references)
					//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
					//IL_024b: Unknown result type (might be due to invalid IL or missing references)
					if (returnCollectionTypeDescriptor == null)
					{
						ULS.SendTraceTag(2471685u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Must have a collection in the return parameter.");
						throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_NonCollectionReturnParamError"));
					}
					object[] overrideArgs = new object[((IReadOnlyCollection<IParameter>)(object)checkAccessMethod.GetParameters()).Count];
					int num = 0;
					foreach (CheckAccessMethodInputParameter checkAccessMethodInputParameter in inputParameterDefinitions)
					{
						if (checkAccessMethodInputParameter != null)
						{
							if (checkAccessMethodInputParameter.ExpectsIdentifierValues)
							{
								num += checkAccessMethodInputParameter.SetIdentifierValues(subIdentifierArrayArray);
							}
							overrideArgs[checkAccessMethodInputParameter.UnderlyingParameter.OrdinalNumber] = checkAccessMethodInputParameter.ParameterInstance;
						}
					}
					if (num % entityIdentifierCount != 0 || num == 0)
					{
						throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BadInputIdCount"), new object[1] { ((IMetadataStruct)checkAccessMethodInstance).Name }), typeof(IIdentifier), ExceptionHelper.Instance);
					}
					base.ExecuteInternal((IDataClass)(object)thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), checkAccessMethodInstance, checkAccessMethod, nonReturnParameters, ref overrideArgs);
					if (overrideArgs[returnParameter.OrdinalNumber] == null)
					{
						throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull")));
					}
					object obj = ExtractTargetAndTouchOuterStreams(thisEntity, returnParameter, returnParameter.GetRootTypeDescriptor(), overrideArgs[returnParameter.OrdinalNumber], returnCollectionTypeDescriptor, returnParameter.GetRootTypeDescriptor(), 0u);
					if (obj == null)
					{
						throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull")));
					}
					ITypeDescriptorCollection childTypeDescriptors = returnCollectionTypeDescriptor.GetChildTypeDescriptors();
					if (((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors).Count != 1)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IsCollectionHasMultipleChildren"), ((IMetadataStruct)returnCollectionTypeDescriptor).Name, ((IMetadataStruct)returnCollectionTypeDescriptor).Id, ((IMetadataStruct)returnParameter).Name, ((IMetadataStruct)returnParameter).Id), (IMetadataObject)(object)returnCollectionTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
					}
					ITypeDescriptor val = ((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors)[0];
					SharedEntityState sharedEntityState = new SharedEntityState(thisEntity, checkAccessMethodInstance, lobSystemInstance);
					IEnumerator enumerator = null;
					PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
					permissionSet.Assert();
					try
					{
						try
						{
							enumerator = dataSystemUtility.CreateEntityInstanceDataEnumerator(obj, (ISharedEntityState)(object)sharedEntityState);
						}
						finally
						{
							PermissionSet.RevertAssert();
						}
					}
					catch
					{
						throw;
					}
					if (enumerator == null)
					{
						throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull")));
					}
					IEntityInstanceEnumerator val2 = (IEntityInstanceEnumerator)(object)new EntityInstanceEnumeratorBase(enumerator, (ISharedEntityState)(object)sharedEntityState);
					try
					{
						int num2 = 0;
						long[] array = new long[subIdentifierArrayArray.Length];
						while (((IEnumerator)val2).MoveNext())
						{
							object adapterObject = ((IInstance)((IEnumerator<IEntityInstance>)val2).Current).AdapterObject;
							object value = returnParameter.TypeReflector.Get(returnTypeDescriptor, val, adapterObject);
							array[num2++] = Convert.ToInt64(value, CultureInfo.InvariantCulture);
						}
						if (num2 == subIdentifierArrayArray.Length)
						{
							return array;
						}
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CheckAccessInaccurateRightsCountReturned"), num2, subIdentifierArrayArray.Length, ((IMetadataStruct)checkAccessMethod.GetDataClass()).Name, ((IMetadataStruct)checkAccessMethod.GetDataClass()).Id));
					}
					finally
					{
						((ICloseable)val2).Close();
					}
				}

				internal long[] ExecuteCheckAccessMultithreaded(IEntity thisEntity, object[] subIdentifierArrayArray, ITypeDescriptor returnTypeDescriptor, ITypeDescriptor returnCollectionTypeDescriptor, IParameter returnParameter, CheckAccessMethodInputParameter[] inputParameterDefinitions, IMethodInstance checkAccessMethodInstance, IMethod checkAccessMethod, IParameterCollection nonReturnParameters, ISystemUtility dataSystemUtility, ILobSystemInstance lobSystemInstance, int entityIdentifierCount)
				{
					//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
					int num = 15;
					long[] array = new long[subIdentifierArrayArray.Length];
					for (int i = 0; i < subIdentifierArrayArray.Length; i += num)
					{
						IList<CheckAccessExecutionContext> list = new List<CheckAccessExecutionContext>(num);
						for (int j = i; j < i + num && j < subIdentifierArrayArray.Length; j++)
						{
							object[] array2 = new object[inputParameterDefinitions.Length];
							int num2 = 0;
							foreach (CheckAccessMethodInputParameter checkAccessMethodInputParameter in inputParameterDefinitions)
							{
								if (checkAccessMethodInputParameter != null)
								{
									if (checkAccessMethodInputParameter.ExpectsIdentifierValues)
									{
										num2 += checkAccessMethodInputParameter.SetIdentifierValues(new object[1] { subIdentifierArrayArray[j] });
									}
									array2[checkAccessMethodInputParameter.UnderlyingParameter.OrdinalNumber] = checkAccessMethodInputParameter.ParameterInstance;
								}
							}
							if (num2 % entityIdentifierCount != 0 || num2 == 0)
							{
								throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BadInputIdCount"), new object[1] { ((IMetadataStruct)checkAccessMethodInstance).Name }), typeof(IIdentifier), ExceptionHelper.Instance);
							}
							CheckAccessExecutionContext checkAccessExecutionContext = new CheckAccessExecutionContext();
							list.Add(checkAccessExecutionContext);
							checkAccessExecutionContext.thisEntity = thisEntity;
							checkAccessExecutionContext.index = j;
							checkAccessExecutionContext.defaultParameterInstances = array2;
							checkAccessExecutionContext.lobSystemInstance = lobSystemInstance;
							checkAccessExecutionContext.checkAccessMethodInstance = checkAccessMethodInstance;
							checkAccessExecutionContext.checkAccessMethod = checkAccessMethod;
							checkAccessExecutionContext.nonReturnParameters = nonReturnParameters;
							checkAccessExecutionContext.returnTypeDescriptor = returnTypeDescriptor;
							checkAccessExecutionContext.returnCollectionTypeDescriptor = returnCollectionTypeDescriptor;
							checkAccessExecutionContext.returnParameter = returnParameter;
							checkAccessExecutionContext.dataSystemUtility = dataSystemUtility;
							checkAccessExecutionContext.signal = new AutoResetEvent(initialState: false);
							checkAccessExecutionContext.operationContext = GetOperationContext();
							if (SPSecurity.AuthenticationMode == AuthenticationMode.Windows)
							{
								SPThreadPool.QueueServiceRequestWorkItem(ExecuteCheckAccessWorker, checkAccessExecutionContext);
							}
							else
							{
								SPThreadPool.QueueUserWorkItemWithUserToken(ExecuteCheckAccessWorker, checkAccessExecutionContext, SPControl.GetContextSite(HttpContext.Current).UserToken);
							}
						}
						for (int l = i; l < i + num && l < subIdentifierArrayArray.Length; l++)
						{
							try
							{
								list[l - i].signal.WaitOne();
							}
							finally
							{
								list[l - i].signal.Close();
							}
							array[list[l - i].index] = list[l - i].effectiveRights;
						}
					}
					return array;
				}

				internal void ExecuteCheckAccessWorker(object executionContext)
				{
					//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
					//IL_0355: Unknown result type (might be due to invalid IL or missing references)
					//IL_0100: Unknown result type (might be due to invalid IL or missing references)
					//IL_017e: Unknown result type (might be due to invalid IL or missing references)
					//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
					CheckAccessExecutionContext checkAccessExecutionContext = executionContext as CheckAccessExecutionContext;
					OperationContext operationContext = GetOperationContext();
					SetOperationContext(checkAccessExecutionContext.operationContext);
					try
					{
						IEntity thisEntity = checkAccessExecutionContext.thisEntity;
						object[] overrideArgs = checkAccessExecutionContext.defaultParameterInstances;
						ILobSystemInstance lobSystemInstance = checkAccessExecutionContext.lobSystemInstance;
						IMethodInstance checkAccessMethodInstance = checkAccessExecutionContext.checkAccessMethodInstance;
						IMethod checkAccessMethod = checkAccessExecutionContext.checkAccessMethod;
						IParameterCollection nonReturnParameters = checkAccessExecutionContext.nonReturnParameters;
						ITypeDescriptor returnTypeDescriptor = checkAccessExecutionContext.returnTypeDescriptor;
						ITypeDescriptor returnCollectionTypeDescriptor = checkAccessExecutionContext.returnCollectionTypeDescriptor;
						IParameter returnParameter = checkAccessExecutionContext.returnParameter;
						ISystemUtility dataSystemUtility = checkAccessExecutionContext.dataSystemUtility;
						try
						{
							base.ExecuteInternal((IDataClass)(object)thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), checkAccessMethodInstance, checkAccessMethod, nonReturnParameters, ref overrideArgs);
							if (overrideArgs[returnParameter.OrdinalNumber] == null)
							{
								throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull")));
							}
							if (returnCollectionTypeDescriptor != null)
							{
								object obj = ExtractTargetAndTouchOuterStreams(thisEntity, returnParameter, returnParameter.GetRootTypeDescriptor(), overrideArgs[returnParameter.OrdinalNumber], returnCollectionTypeDescriptor, returnParameter.GetRootTypeDescriptor(), 0u);
								if (obj == null)
								{
									throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull")));
								}
								ITypeDescriptorCollection childTypeDescriptors = returnCollectionTypeDescriptor.GetChildTypeDescriptors();
								if (((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors).Count != 1)
								{
									throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IsCollectionHasMultipleChildren"), ((IMetadataStruct)returnCollectionTypeDescriptor).Name, ((IMetadataStruct)returnCollectionTypeDescriptor).Id, ((IMetadataStruct)returnParameter).Name, ((IMetadataStruct)returnParameter).Id), (IMetadataObject)(object)returnCollectionTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
								}
								ITypeDescriptor val = ((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors)[0];
								SharedEntityState sharedEntityState = new SharedEntityState(thisEntity, checkAccessMethodInstance, lobSystemInstance);
								IEnumerator enumerator = null;
								PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
								permissionSet.Assert();
								try
								{
									try
									{
										enumerator = dataSystemUtility.CreateEntityInstanceDataEnumerator(obj, (ISharedEntityState)(object)sharedEntityState);
									}
									finally
									{
										PermissionSet.RevertAssert();
									}
								}
								catch
								{
									throw;
								}
								if (enumerator == null)
								{
									throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull")));
								}
								IEntityInstanceEnumerator val2 = (IEntityInstanceEnumerator)(object)new EntityInstanceEnumeratorBase(enumerator, (ISharedEntityState)(object)sharedEntityState);
								try
								{
									if (!((IEnumerator)val2).MoveNext())
									{
										throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CheckAccessInaccurateRightsCountReturned"), 0, 1, ((IMetadataStruct)checkAccessMethod.GetDataClass()).Name, ((IMetadataStruct)checkAccessMethod.GetDataClass()).Id));
									}
									object adapterObject = ((IInstance)((IEnumerator<IEntityInstance>)val2).Current).AdapterObject;
									if (((IEnumerator)val2).MoveNext())
									{
										throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CheckAccessInaccurateRightsCountReturned"), 1, ">1", ((IMetadataStruct)checkAccessMethod.GetDataClass()).Name, ((IMetadataStruct)checkAccessMethod.GetDataClass()).Id));
									}
									object value = returnParameter.TypeReflector.Get(returnTypeDescriptor, val, adapterObject);
									checkAccessExecutionContext.effectiveRights = Convert.ToInt64(value, CultureInfo.InvariantCulture);
									return;
								}
								finally
								{
									((ICloseable)val2).Close();
								}
							}
							object obj3 = ExtractTargetAndTouchOuterStreams(thisEntity, returnParameter, returnParameter.GetRootTypeDescriptor(), overrideArgs[returnParameter.OrdinalNumber], returnTypeDescriptor, returnParameter.GetRootTypeDescriptor(), 0u);
							if (obj3 == null)
							{
								throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull")));
							}
							checkAccessExecutionContext.effectiveRights = Convert.ToInt64(obj3, CultureInfo.InvariantCulture);
						}
						catch (Exception ex)
						{
							if (PortalLog.ShouldLog(PortalLogLevel.Critical))
							{
								PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "An error occurred in an Access Check Worker thread: " + ex.ToString());
							}
							checkAccessExecutionContext.effectiveRights = 0L;
						}
						finally
						{
							checkAccessExecutionContext.signal.Set();
						}
					}
					finally
					{
						SetOperationContext(operationContext);
					}
				}

				public IEntityInstance FindSpecific(IEntity thisEntity, Identity entityInstanceIdentity, string specificFinderName, ILobSystemInstance lobSystemInstance, OperationMode mode, bool readNow)
				{
					//IL_0014: Unknown result type (might be due to invalid IL or missing references)
					//IL_0019: Unknown result type (might be due to invalid IL or missing references)
					//IL_001a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0023: Unknown result type (might be due to invalid IL or missing references)
					//IL_0028: Unknown result type (might be due to invalid IL or missing references)
					//IL_0033: Unknown result type (might be due to invalid IL or missing references)
					//IL_0049: Unknown result type (might be due to invalid IL or missing references)
					//IL_004f: Expected O, but got Unknown
					//IL_004f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0051: Invalid comparison between Unknown and I4
					//IL_0032: Unknown result type (might be due to invalid IL or missing references)
					if (readNow)
					{
						return FindSpecific(thisEntity, entityInstanceIdentity, specificFinderName, lobSystemInstance, mode);
					}
					CacheUsage val = mode.CacheUsage;
					if ((int)val == 0)
					{
						val = thisEntity.GetDefaultOperationMode().CacheUsage;
					}
					if (OfflineController == null)
					{
						val = (CacheUsage)1;
					}
					OperationMode mode2 = new OperationMode(val, mode.Freshness, mode.AllowPartialData, mode.DoNotDetectConflicts);
					if ((int)val == 1)
					{
						return (IEntityInstance)(object)new ReadOnAccessEntityInstance(thisEntity, entityInstanceIdentity, specificFinderName, lobSystemInstance, mode2);
					}
					return (IEntityInstance)(object)new ReadOnAccessOfflineEntityInstance(thisEntity, entityInstanceIdentity, specificFinderName, lobSystemInstance, mode2);
				}

				public IEntityInstance FindSpecific(IEntity thisEntity, Identity entityInstanceIdentity, string specificFinderName, ILobSystemInstance lobSystemInstance, OperationMode mode)
				{
					//IL_0113: Unknown result type (might be due to invalid IL or missing references)
					//IL_0115: Invalid comparison between Unknown and I4
					//IL_0042: Unknown result type (might be due to invalid IL or missing references)
					//IL_004e: Unknown result type (might be due to invalid IL or missing references)
					//IL_012c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0132: Invalid comparison between Unknown and I4
					//IL_0065: Unknown result type (might be due to invalid IL or missing references)
					//IL_006a: Unknown result type (might be due to invalid IL or missing references)
					//IL_005b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0060: Unknown result type (might be due to invalid IL or missing references)
					//IL_0161: Unknown result type (might be due to invalid IL or missing references)
					//IL_0167: Invalid comparison between Unknown and I4
					//IL_0134: Unknown result type (might be due to invalid IL or missing references)
					//IL_0137: Invalid comparison between Unknown and I4
					//IL_006d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0073: Invalid comparison between Unknown and I4
					//IL_0181: Unknown result type (might be due to invalid IL or missing references)
					//IL_0159: Unknown result type (might be due to invalid IL or missing references)
					//IL_0142: Unknown result type (might be due to invalid IL or missing references)
					//IL_0144: Invalid comparison between Unknown and I4
					//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
					//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
					//IL_00e9: Invalid comparison between Unknown and I4
					if (mode == null)
					{
						throw new ArgumentNullException("operationMode");
					}
					if (entityInstanceIdentity == null)
					{
						throw new ArgumentNullException("entityInstanceIdentity");
					}
					if (specificFinderName == null)
					{
						throw new ArgumentNullException("specificFinderName");
					}
					if (lobSystemInstance == null)
					{
						throw new ArgumentNullException("lobSystemInstance");
					}
					CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
					CacheUsage val = (((int)mode.CacheUsage != 0) ? mode.CacheUsage : thisEntity.GetDefaultOperationMode().CacheUsage);
					IEntityInstance val2;
					if ((int)mode.CacheUsage == 1 || OfflineController == null)
					{
						val2 = FindSpecific(thisEntity, entityInstanceIdentity, specificFinderName, lobSystemInstance);
					}
					else
					{
						if (((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id != ((IMetadataStruct)((IDataClass)thisEntity).GetLobSystem()).Id)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
						}
						IView specificFinderView = thisEntity.GetSpecificFinderView(specificFinderName);
						AuthoritativeDataStatus status = (AuthoritativeDataStatus)3;
						IOfflineEntityInstance val3 = null;
						bool flag = false;
						DateTime lastRefreshAt;
						try
						{
							val3 = OfflineController.Read(specificFinderView, entityInstanceIdentity, lobSystemInstance, out lastRefreshAt, out status);
							if ((int)val == 2 && val3.IsAuthoritative && DateTime.UtcNow - lastRefreshAt > mode.Freshness)
							{
								flag = true;
							}
						}
						catch (ObjectNotFoundException)
						{
							if ((int)val == 3 || entityInstanceIdentity.IsTemporary)
							{
								throw;
							}
							flag = true;
						}
						if (val3 != null)
						{
							if ((int)val3.SynchronizationStatus == 6 && (int)status == 3)
							{
								if (!mode.AllowPartialData)
								{
									throw new ObjectNotFoundException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityInstanceNotFound"));
								}
								flag = (int)val == 2;
							}
							else if ((int)val3.SynchronizationStatus == 3 && !mode.AllowPartialData)
							{
								throw new ObjectDeletedException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityInstanceIsDeleted"));
							}
						}
						if (flag)
						{
							IEntityInstance val4 = FindSpecific(thisEntity, entityInstanceIdentity, specificFinderName, lobSystemInstance);
							offlineController.UpdateAuthoritative(specificFinderView, entityInstanceIdentity, ((IMetadataStruct)lobSystemInstance).Name, ModelHelper.GetCacheFields((IFieldValueDictionary)(object)val4, OfflineController.GetFieldNames(specificFinderView)), ModelHelper.GetCacheAssociations((IFieldValueDictionary)(object)val4), DateTime.MaxValue.ToUniversalTime(), (AuthoritativeDataStatus)0, ((IFieldValueDictionary)val4).CalculateHashCode());
							val3 = OfflineController.Read(specificFinderView, entityInstanceIdentity, lobSystemInstance, out lastRefreshAt, out status);
						}
						val2 = (IEntityInstance)(object)val3;
					}
					val2.InstanceOperationMode.DoNotDetectConflicts = mode.DoNotDetectConflicts;
					return val2;
				}

				public IEntityInstanceEnumerator FindFiltered(IEntity thisEntity, IFilterCollection filterCollection, string finderName, ILobSystemInstance lobSystemInstance, OperationMode mode)
				{
					//IL_0011: Unknown result type (might be due to invalid IL or missing references)
					//IL_0028: Unknown result type (might be due to invalid IL or missing references)
					//IL_002d: Unknown result type (might be due to invalid IL or missing references)
					//IL_001e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0023: Unknown result type (might be due to invalid IL or missing references)
					//IL_002e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0030: Invalid comparison between Unknown and I4
					if (mode == null)
					{
						throw new ArgumentNullException("operationMode");
					}
					CacheUsage val = (((int)mode.CacheUsage != 0) ? mode.CacheUsage : thisEntity.GetDefaultOperationMode().CacheUsage);
					if ((int)val == 1 || OfflineController == null)
					{
						return FindFiltered(thisEntity, filterCollection, finderName, lobSystemInstance);
					}
					if (((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id != ((IMetadataStruct)((IDataClass)thisEntity).GetLobSystem()).Id)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
					}
					IView val2 = thisEntity.GetFinderView(finderName);
					string relatedSpecificFinderName = val2.RelatedSpecificFinderName;
					if (!string.IsNullOrEmpty(relatedSpecificFinderName))
					{
						val2 = thisEntity.GetSpecificFinderView(relatedSpecificFinderName);
					}
					IEntityInstanceEnumerator val3 = OfflineController.Query(val2, ModelHelper.GetCacheFilters(val2, filterCollection), lobSystemInstance, mode.AllowPartialData);
					if (val3 is IOfflineEntityInstanceEnumeratorInternal offlineEntityInstanceEnumeratorInternal)
					{
						offlineEntityInstanceEnumeratorInternal.SharedEntityState = (ISharedEntityState)(object)new SharedEntityState(thisEntity, ((IDataClass)thisEntity).GetMethodInstance(finderName, (MethodInstanceType)1), lobSystemInstance);
					}
					return val3;
				}

				public IEntityInstanceEnumerator FindAssociated(IEntity thisEntity, EntityInstanceCollection sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode mode)
				{
					//IL_0033: Unknown result type (might be due to invalid IL or missing references)
					//IL_003e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0045: Invalid comparison between Unknown and I4
					//IL_007b: Unknown result type (might be due to invalid IL or missing references)
					//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
					//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
					//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
					//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
					//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
					//IL_00da: Unknown result type (might be due to invalid IL or missing references)
					//IL_00dc: Invalid comparison between Unknown and I4
					//IL_0161: Unknown result type (might be due to invalid IL or missing references)
					if (sourceEntityInstances == null)
					{
						throw new ArgumentNullException("sourceEntityInstances");
					}
					if (association == null)
					{
						throw new ArgumentNullException("association");
					}
					if (lobSystemInstance == null)
					{
						throw new ArgumentNullException("lobSystemInstance");
					}
					CheckSystemType(((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
					if ((int)((IMethodInstance)association).MethodInstanceType != 13)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_IncorrectAssociationStereotype"), new object[3]
						{
							"FindAssociated",
							(object)(MethodInstanceType)13,
							((IMethodInstance)association).MethodInstanceType
						}));
					}
					if (((IMetadataStruct)association.GetDestination()).Id != ((IMetadataStruct)thisEntity).Id)
					{
						throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_AssociationNavigatorCanOnlyBeExecutedFromTheDestination"));
					}
					CacheUsage val = (((int)mode.CacheUsage != 0) ? mode.CacheUsage : thisEntity.GetDefaultOperationMode().CacheUsage);
					if ((int)val == 1 || OfflineController == null)
					{
						return FindAssociated(thisEntity, sourceEntityInstances, association, filterCollection, lobSystemInstance);
					}
					if (((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id != ((IMetadataStruct)((IDataClass)thisEntity).GetLobSystem()).Id)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
					}
					CommonInputValidationForAssociations(association, sourceEntityInstances);
					IView associationView = association.GetDestination().GetAssociationView(association);
					IDictionary<Pair<AssociationInfo, IEntity>, Identity> dictionary = new Dictionary<Pair<AssociationInfo, IEntity>, Identity>();
					foreach (IEntityInstance item2 in (List<IEntityInstance>)(object)sourceEntityInstances)
					{
						dictionary.Add(new Pair<AssociationInfo, IEntity>(new AssociationInfo(association), item2.Entity), item2.GetIdentity());
					}
					bool reverse = false;
					if (association.AssociationGroup != null)
					{
						reverse = association.AssociationGroup.IsReverse(association);
					}
					IAssociationInternal associationInternal = association as IAssociationInternal;
					IEntityInstanceEnumerator val2;
					if (associationInternal.AssociationType != AssociationTypeEnum.ToMany && ModelHelper.DoesStoreFK(association, ((IFieldValueDictionary)((List<IEntityInstance>)(object)sourceEntityInstances)[0]).ViewDefinition))
					{
						IEntityInstance sourceEntityInstance = ((List<IEntityInstance>)(object)sourceEntityInstances)[0];
						Identity item = FindAndGetForeignKeyForDestination(sourceEntityInstance, association, throwIfNull: true);
						val2 = OfflineController.ReadMultiple(associationView, new List<Identity> { item }, lobSystemInstance, mode.AllowPartialData);
					}
					else
					{
						IView viewToCheck = associationView;
						string relatedSpecificFinderName = associationView.RelatedSpecificFinderName;
						if (relatedSpecificFinderName != null)
						{
							viewToCheck = association.GetDestination().GetSpecificFinderView(relatedSpecificFinderName);
						}
						val2 = ((!ModelHelper.DoesStoreFK(association, viewToCheck)) ? OfflineController.QueryAssociatedNonForeignKey(associationView, dictionary, ModelHelper.GetCacheFilters(associationView, filterCollection), lobSystemInstance, reverse, mode.AllowPartialData) : OfflineController.QueryAssociated(associationView, dictionary, ModelHelper.GetCacheFilters(associationView, filterCollection), lobSystemInstance, mode.AllowPartialData));
					}
					if (val2 is IOfflineEntityInstanceEnumeratorInternal offlineEntityInstanceEnumeratorInternal)
					{
						offlineEntityInstanceEnumeratorInternal.SharedEntityState = (ISharedEntityState)(object)new SharedEntityState(thisEntity, (IMethodInstance)(object)association, lobSystemInstance);
					}
					return val2;
				}

				public void Delete(IEntityInstance thisInstance)
				{
					//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
					INamedMethodInstanceDictionary methodInstances = ((IDataClass)thisInstance.Entity).GetMethodInstances((MethodInstanceType)10);
					if (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances).Count == 1)
					{
						IMethodInstance value = ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances)[0].Value;
						IParameterCollection nonReturnParameters = ((IMethodInternal)value.GetMethod()).GetNonReturnParameters();
						object[] overrideArgs = ((IMethodInternal)value.GetMethod()).CreateDefaultParameterInstancesInternal(value, nonReturnParameters);
						ExecuteWithInstance(thisInstance, value, ref overrideArgs);
						return;
					}
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[3]
					{
						(object)(MethodInstanceType)10,
						((IMetadataStruct)thisInstance.Entity).Name,
						((IDataClass)thisInstance.Entity).Namespace
					}), (IMetadataObject)(object)thisInstance.Entity, "MethodInstances", ExceptionHelper.Instance);
				}

				public object ExecuteWithInstance(IEntityInstance thisInstance, IMethodInstance methodInstance, ref object[] overrideArgs)
				{
					//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
					ILobSystem lobSystem = thisInstance.LobSystemInstance.GetLobSystem();
					IMethod method = methodInstance.GetMethod();
					if (methodInstance == null)
					{
						throw new ArgumentNullException("methodInstance");
					}
					if (overrideArgs.Length != ((IReadOnlyCollection<IParameter>)(object)method.GetParameters()).Count)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractEntityInstance_cs7"), "overrideArgs");
					}
					IMethodInternal methodInternal = method as IMethodInternal;
					IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
					Identity identity = thisInstance.GetIdentity();
					object[] identifierValues = identity.GetIdentifierValues();
					if (identifierValues.Length == 0)
					{
						IDataClass dataClass = method.GetDataClass();
						IEntity val = (IEntity)(object)((dataClass is IEntity) ? dataClass : null);
						if (val != null && val.GetIdentifierCount() == 0)
						{
							throw new MetadataException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractEntityInstance_cs8"), typeof(IEntity), ExceptionHelper.Instance);
						}
					}
					IdentifierProvider identifierProvider = new IdentifierProvider(overrideArgs, nonReturnParameters);
					CompositeIdentifier primaryIdentifier = identifierProvider.GetPrimaryIdentifier();
					primaryIdentifier.SetIdentity(identity);
					return ExecuteInternal((IDataClass)(object)thisInstance.Entity, thisInstance.LobSystemInstance, lobSystem, methodInstance, method, nonReturnParameters, ref overrideArgs, methodInstance.GetFilters());
				}

				[PermissionSet(SecurityAction.Assert, Name = "FullTrust", Unrestricted = true)]
				private void SetOperationContext(OperationContext context)
				{
					OperationContext.Current = context;
				}

				[PermissionSet(SecurityAction.Assert, Name = "FullTrust", Unrestricted = true)]
				private OperationContext GetOperationContext()
				{
					return OperationContext.Current;
				}
			}
