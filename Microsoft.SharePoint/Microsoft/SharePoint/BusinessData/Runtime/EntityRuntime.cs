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

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036FC RID: 14076
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class EntityRuntime : DataClassRuntime
	{
		// Token: 0x060208A8 RID: 133288 RVA: 0x00B46CD4 File Offset: 0x00B44ED4
		protected EntityRuntime()
		{
		}

		// Token: 0x1700A602 RID: 42498
		// (get) Token: 0x060208A9 RID: 133289 RVA: 0x00B46CDC File Offset: 0x00B44EDC
		public new static EntityRuntime Instance
		{
			get
			{
				if (EntityRuntime.instance == null)
				{
					lock (EntityRuntime.sync)
					{
						if (EntityRuntime.instance == null)
						{
							EntityRuntime.instance = new EntityRuntime();
						}
					}
				}
				return EntityRuntime.instance;
			}
		}

		// Token: 0x060208AA RID: 133290 RVA: 0x00B46D34 File Offset: 0x00B44F34
		public void CheckSystemType(SystemType type)
		{
			bool flag = SPFarm.Local.ServerDebugFlags.Contains(57007);
			bool flag2 = SPFarm.Local.ServerDebugFlags.Contains(57008);
			if (type == SystemType.DotNetAssembly && !flag)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_DotNetAssemblyTypeNotSupported"));
			}
			if (type == SystemType.WebService && !flag2)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_WebServiceTypeNotSupported"));
			}
		}

		// Token: 0x060208AB RID: 133291 RVA: 0x00B46E64 File Offset: 0x00B45064
		public IEntityInstanceEnumerator EnumerateIdentities(IEntity @this, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			if (filterCollection == null)
			{
				throw new ArgumentNullException("filterCollection");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (@this.GetLobSystem().Id != lobSystemInstance.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
			}
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			INamedMethodInstanceDictionary methodInstances = @this.GetMethodInstances(MethodInstanceType.IdEnumerator);
			if (methodInstances.Count == 0)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[]
				{
					MethodInstanceType.IdEnumerator.ToString(),
					@this.Name,
					@this.Namespace
				}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[]
				{
					"MethodInstanceType",
					MethodInstanceType.IdEnumerator.ToString()
				}), ExceptionHelper.Instance);
			}
			IMethodInstance value = methodInstances[0].Value;
			return EntityInstanceEnumeratorFactory.CreateEntityInstanceEnumerator(@this, value, filterCollection, lobSystemInstance, delegate(IEntity e, IMethodInstance mi, IFilterCollection fc, ILobSystemInstance lsi)
			{
				object obj = this.ExecuteFiltered(e, fc, mi, lsi);
				IEntityInstanceEnumerator entityInstanceEnumerator = obj as IEntityInstanceEnumerator;
				if (entityInstanceEnumerator == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), new object[]
					{
						mi,
						mi.GetMethod().GetDataClass().Name,
						mi.GetMethod().GetDataClass().Namespace,
						(obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
						typeof(IEntityInstanceEnumerator).FullName,
						mi.MethodInstanceType.ToString()
					}));
				}
				return entityInstanceEnumerator;
			});
		}

		// Token: 0x060208AC RID: 133292 RVA: 0x00B47058 File Offset: 0x00B45258
		public IEntityInstanceEnumerator EnumerateChangedIdentities(IEntity @this, DateTime timeStamp, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			if (filterCollection == null)
			{
				throw new ArgumentNullException("filterCollection");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (@this.GetLobSystem().Id != lobSystemInstance.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
			}
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			INamedMethodInstanceDictionary methodInstances = @this.GetMethodInstances(MethodInstanceType.ChangedIdEnumerator);
			if (methodInstances.Count == 0)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[]
				{
					MethodInstanceType.ChangedIdEnumerator.ToString(),
					@this.Name,
					@this.Namespace
				}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[]
				{
					"MethodInstanceType",
					MethodInstanceType.ChangedIdEnumerator.ToString()
				}), ExceptionHelper.Instance);
			}
			IMethodInstance value = methodInstances[0].Value;
			Microsoft.SharePoint.BusinessData.Runtime.FilterCollection filterCollection2 = new Microsoft.SharePoint.BusinessData.Runtime.FilterCollection();
			foreach (IFilter filter in filterCollection)
			{
				filterCollection2.Add(filter);
			}
			TimestampFilter timestampFilter = TimestampFilter.GetTimestampFilter(value);
			timestampFilter.SetValue(timeStamp);
			filterCollection2.Add(timestampFilter);
			return EntityInstanceEnumeratorFactory.CreateEntityInstanceEnumerator(@this, value, filterCollection2, lobSystemInstance, delegate(IEntity e, IMethodInstance mi, IFilterCollection filters, ILobSystemInstance lsi)
			{
				object obj = this.ExecuteFiltered(e, filters, mi, lsi);
				IEntityInstanceEnumerator entityInstanceEnumerator = obj as IEntityInstanceEnumerator;
				if (entityInstanceEnumerator == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), new object[]
					{
						mi,
						mi.GetMethod().GetDataClass().Name,
						mi.GetMethod().GetDataClass().Namespace,
						(obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
						typeof(IEntityInstanceEnumerator).FullName,
						mi.MethodInstanceType.ToString()
					}));
				}
				return entityInstanceEnumerator;
			});
		}

		// Token: 0x060208AD RID: 133293 RVA: 0x00B472B8 File Offset: 0x00B454B8
		public IEntityInstanceEnumerator EnumerateDeletedIdentities(IEntity @this, DateTime timeStamp, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			if (filterCollection == null)
			{
				throw new ArgumentNullException("filterCollection");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (@this.GetLobSystem().Id != lobSystemInstance.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
			}
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			INamedMethodInstanceDictionary methodInstances = @this.GetMethodInstances(MethodInstanceType.DeletedIdEnumerator);
			if (methodInstances.Count == 0)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[]
				{
					MethodInstanceType.DeletedIdEnumerator.ToString(),
					@this.Name,
					@this.Namespace
				}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[]
				{
					"MethodInstanceType",
					MethodInstanceType.DeletedIdEnumerator.ToString()
				}), ExceptionHelper.Instance);
			}
			IMethodInstance value = methodInstances[0].Value;
			Microsoft.SharePoint.BusinessData.Runtime.FilterCollection filterCollection2 = new Microsoft.SharePoint.BusinessData.Runtime.FilterCollection();
			foreach (IFilter filter in filterCollection)
			{
				filterCollection2.Add(filter);
			}
			TimestampFilter timestampFilter = TimestampFilter.GetTimestampFilter(value);
			timestampFilter.SetValue(timeStamp);
			filterCollection2.Add(timestampFilter);
			return EntityInstanceEnumeratorFactory.CreateEntityInstanceEnumerator(@this, value, filterCollection2, lobSystemInstance, delegate(IEntity e, IMethodInstance mi, IFilterCollection filters, ILobSystemInstance lsi)
			{
				object obj = this.ExecuteFiltered(e, filters, mi, lsi);
				IEntityInstanceEnumerator entityInstanceEnumerator = obj as IEntityInstanceEnumerator;
				if (entityInstanceEnumerator == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), new object[]
					{
						mi,
						mi.GetMethod().GetDataClass().Name,
						mi.GetMethod().GetDataClass().Namespace,
						(obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
						typeof(IEntityInstanceEnumerator).FullName,
						mi.MethodInstanceType.ToString()
					}));
				}
				return entityInstanceEnumerator;
			});
		}

		// Token: 0x060208AE RID: 133294 RVA: 0x00B47458 File Offset: 0x00B45658
		public object ExecuteScalar(IEntity @this, string methodInstanceName, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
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
			if (lobSystemInstance.GetLobSystem().Id != @this.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
			}
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			IMethodInstance methodInstance = @this.GetMethodInstance(methodInstanceName, MethodInstanceType.Scalar);
			return this.ExecuteFiltered(@this, filterCollection, methodInstance, lobSystemInstance);
		}

		// Token: 0x060208AF RID: 133295 RVA: 0x00B474E9 File Offset: 0x00B456E9
		public IEntityInstance FindSpecific(IEntity @this, Identity identifierValue, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			return this.FindSpecific(@this, identifierValue, lobSystemInstance, operationMode, true);
		}

		// Token: 0x060208B0 RID: 133296 RVA: 0x00B474F8 File Offset: 0x00B456F8
		public IEntityInstance FindSpecific(IEntity thisEntity, object identifierValue, string specificFinderName, ILobSystemInstance lobSystemInstance)
		{
			if (identifierValue == null)
			{
				throw new ArgumentNullException("identifierValue");
			}
			IIdentifierCollection identifiers = thisEntity.GetIdentifiers();
			if (identifiers.Count != 1)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs4"));
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			return thisEntity.FindSpecific(new Identity(new object[] { identifierValue }), specificFinderName, lobSystemInstance);
		}

		// Token: 0x060208B1 RID: 133297 RVA: 0x00B47578 File Offset: 0x00B45778
		public IEntityInstance FindSpecific(IEntity thisEntity, Identity entityInstanceIdentity, string specificFinderName, ILobSystemInstance lobSystemInstance)
		{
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
			if (identifierValues.Length != identifiers.Count)
			{
				throw new ArgumentOutOfRangeException("subIdentifierValues", string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_IdentifierCountMismatch"), new object[]
				{
					thisEntity.Namespace,
					thisEntity.Name,
					thisEntity.GetIdentifierCount(),
					entityInstanceIdentity.IdentifierCount
				}));
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (lobSystemInstance.GetLobSystem().Id != thisEntity.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
			}
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			if (identifierValues.Length == 0 && thisEntity.GetIdentifierCount() == 0)
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs6"), thisEntity, "Identifiers", ExceptionHelper.Instance);
			}
			IMethodInstance methodInstance = thisEntity.GetMethodInstance(specificFinderName, MethodInstanceType.SpecificFinder);
			IMethod method = methodInstance.GetMethod();
			IMethodInternal methodInternal = method as IMethodInternal;
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			object[] array = methodInternal.CreateDefaultParameterInstancesInternal(methodInstance, nonReturnParameters);
			IdentifierProvider identifierProvider = new IdentifierProvider(array, nonReturnParameters);
			CompositeIdentifier primaryIdentifier = identifierProvider.GetPrimaryIdentifier();
			primaryIdentifier.SetIdentity(entityInstanceIdentity);
			IEntityInstance entityInstance = null;
			IEntityInstanceEnumerator entityInstanceEnumerator = null;
			try
			{
				object obj = this.ExecuteInternal(thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstance, method, nonReturnParameters, ref array, methodInstance.GetFilters());
				entityInstance = obj as IEntityInstance;
				if (entityInstance == null)
				{
					entityInstanceEnumerator = obj as IEntityInstanceEnumerator;
					if (entityInstanceEnumerator == null)
					{
						throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs10"), methodInstance, "ReturnParameter", ExceptionHelper.Instance);
					}
					if (!entityInstanceEnumerator.MoveNext())
					{
						throw new ObjectNotFoundException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs9"));
					}
					entityInstance = entityInstanceEnumerator.Current;
					if (entityInstanceEnumerator.MoveNext())
					{
						throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs8"));
					}
				}
			}
			catch (BackendNullReturnException ex)
			{
				throw new ObjectNotFoundException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs0"), ex);
			}
			finally
			{
				if (entityInstanceEnumerator != null)
				{
					entityInstanceEnumerator.Close();
				}
			}
			return entityInstance;
		}

		// Token: 0x060208B2 RID: 133298 RVA: 0x00B477E0 File Offset: 0x00B459E0
		public IEntityInstance FindSpecific(IEntity thisEntity, Identity entityInstanceIdentity, string specificFinderName, ILobSystemInstance lobSystemInstance, bool readNow)
		{
			return this.FindSpecific(thisEntity, entityInstanceIdentity, specificFinderName, lobSystemInstance, thisEntity.GetDefaultOperationMode(), readNow);
		}

		// Token: 0x060208B3 RID: 133299 RVA: 0x00B477F8 File Offset: 0x00B459F8
		public IEntityInstance FindSpecific(IEntity @this, Identity identifierValue, ILobSystemInstance lobSystemInstance, OperationMode operationMode, bool readNow)
		{
			IMethodInstance defaultSpecificFinderMethodInstance = EntityCommon.Instance.GetDefaultSpecificFinderMethodInstance(@this);
			if (operationMode != null)
			{
				return this.FindSpecific(@this, identifierValue, defaultSpecificFinderMethodInstance.Name, lobSystemInstance, operationMode, readNow);
			}
			return this.FindSpecific(@this, identifierValue, defaultSpecificFinderMethodInstance.Name, lobSystemInstance, readNow);
		}

		// Token: 0x060208B4 RID: 133300 RVA: 0x00B4783A File Offset: 0x00B45A3A
		public IFilterCollection GetDefaultFinderFilters(IEntity @this)
		{
			return EntityCommon.Instance.GetDefaultFinderMethodInstance(@this).GetFilters();
		}

		// Token: 0x060208B5 RID: 133301 RVA: 0x00B4784C File Offset: 0x00B45A4C
		public IEntityInstanceEnumerator FindFiltered(IEntity @this, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			string name = EntityCommon.Instance.GetDefaultFinderMethodInstance(@this).Name;
			if (operationMode != null)
			{
				return this.FindFiltered(@this, filterCollection, name, lobSystemInstance, operationMode);
			}
			return this.FindFiltered(@this, filterCollection, name, lobSystemInstance);
		}

		// Token: 0x060208B6 RID: 133302 RVA: 0x00B47948 File Offset: 0x00B45B48
		public IEntityInstanceEnumerator FindFiltered(IEntity thisEntity, IFilterCollection filterCollection, string finderName, ILobSystemInstance lobSystemInstance)
		{
			if (filterCollection == null)
			{
				throw new ArgumentNullException("filterCollection");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (lobSystemInstance.GetLobSystem().Id != thisEntity.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
			}
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			IMethodInstance methodInstance = thisEntity.GetMethodInstance(finderName, MethodInstanceType.Finder);
			return EntityInstanceEnumeratorFactory.CreateEntityInstanceEnumerator(thisEntity, methodInstance, filterCollection, lobSystemInstance, delegate(IEntity e, IMethodInstance mi, IFilterCollection fc, ILobSystemInstance lsi)
			{
				object obj = this.ExecuteFiltered(e, fc, mi, lsi);
				IEntityInstanceEnumerator entityInstanceEnumerator = obj as IEntityInstanceEnumerator;
				if (entityInstanceEnumerator == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), new object[]
					{
						mi,
						mi.GetMethod().GetDataClass().Name,
						mi.GetMethod().GetDataClass().Namespace,
						(obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
						typeof(IEntityInstanceEnumerator).FullName,
						mi.MethodInstanceType.ToString()
					}));
				}
				return entityInstanceEnumerator;
			});
		}

		// Token: 0x060208B7 RID: 133303 RVA: 0x00B479D8 File Offset: 0x00B45BD8
		internal object ExecuteFiltered(IEntity @this, IFilterCollection filterCollection, IMethodInstance methodInstanceToExecute, ILobSystemInstance lobSystemInstance)
		{
			if (filterCollection == null)
			{
				throw new ArgumentNullException("filterCollection");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (lobSystemInstance.GetLobSystem().Id != @this.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
			}
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			IMethod method = methodInstanceToExecute.GetMethod();
			IMethodInternal methodInternal = method as IMethodInternal;
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			object[] array = methodInternal.CreateDefaultParameterInstancesInternal(methodInstanceToExecute, nonReturnParameters);
			DataClassRuntime.ApplyFilters(array, filterCollection, method, nonReturnParameters);
			return this.ExecuteInternal(@this, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstanceToExecute, method, nonReturnParameters, ref array, filterCollection);
		}

		// Token: 0x060208B8 RID: 133304 RVA: 0x00B47A88 File Offset: 0x00B45C88
		public virtual EntityInstanceReference CreateWithFields(IEntity thisEntity, IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary associationInfo, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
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
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			if (((View)fieldValues.ViewDefinition).MethodInstance.MethodInstanceType != MethodInstanceType.SpecificFinder)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CreateWithFieldsDoesNotAcceptCreatorView"));
			}
			CacheUsage cacheUsage;
			if (operationMode.CacheUsage == CacheUsage.Default)
			{
				cacheUsage = thisEntity.GetDefaultOperationMode().CacheUsage;
			}
			else
			{
				cacheUsage = operationMode.CacheUsage;
			}
			EntityInstanceReference entityInstanceReference;
			if (cacheUsage == CacheUsage.Online || this.OfflineController == null)
			{
				entityInstanceReference = this.CreateWithFields(thisEntity, fieldValues, identity, associationInfo, lobSystemInstance);
			}
			else
			{
				if (lobSystemInstance.GetLobSystem().Id != thisEntity.GetLobSystem().Id)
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
				for (int i = cacheAssociations.Count - 1; i >= 0; i--)
				{
					if (!ModelHelper.DoesStoreFK(cacheAssociations[i].First.Association, fieldValues.ViewDefinition))
					{
						list.Add(cacheAssociations[i]);
						cacheAssociations.RemoveAt(i);
					}
				}
				HashCode combinedHashCode = ModelHelper.GetCombinedHashCode(fieldValues.CalculateHashCode(), cacheAssociations);
				Identity identity2 = this.OfflineController.Create(identity, fieldValues.ViewDefinition, lobSystemInstance.Name, ModelHelper.GetCacheFields(fieldValues, this.OfflineController.GetFieldNames(fieldValues.ViewDefinition)), cacheAssociations, combinedHashCode);
				try
				{
					foreach (Pair<AssociationInfo, IList<Pair<IEntity, Identity>>> pair in list)
					{
						this.offlineController.Associate(pair.Second, identity2, pair.First, lobSystemInstance.Name);
					}
				}
				catch (Exception ex)
				{
					throw new PartialCreateException("One of the association operations with the newly created instance has failed. See Inner exception for details.", ex, identity2);
				}
				string relatedSpecificFinderName = fieldValues.ViewDefinition.RelatedSpecificFinderName;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[]
				{
					thisEntity.Namespace.Length,
					thisEntity.Namespace
				}));
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[]
				{
					thisEntity.Name.Length,
					thisEntity.Name
				}));
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[] { relatedSpecificFinderName.Length, relatedSpecificFinderName }));
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[]
				{
					lobSystemInstance.Name.Length,
					lobSystemInstance.Name
				}));
				stringBuilder.Append(identity2.Serialize());
				entityInstanceReference = EntityInstanceReference.Deserialize(stringBuilder.ToString(), thisEntity.Catalog);
			}
			return entityInstanceReference;
		}

		// Token: 0x060208B9 RID: 133305 RVA: 0x00B47DE8 File Offset: 0x00B45FE8
		private EntityInstanceReference CreateWithFields(IEntity thisEntity, IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary associationInfo, ILobSystemInstance lobSystemInstance)
		{
			MethodInstanceMatchFlags methodInstanceMatchFlags = MethodInstanceMatchFlags.SmallerThan;
			IMethodInstance methodInstance = EntityRuntime.MatchMethodInstance(fieldValues.ViewDefinition, thisEntity, MethodInstanceType.Creator, ref methodInstanceMatchFlags);
			View view = new View(methodInstance);
			IFieldValueDictionary defaultValues = view.GetDefaultValues();
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (IField field in fieldValues.ViewDefinition.Fields)
			{
				IField field2;
				if (view.FieldDictionary.TryGetValue(field.Name, out field2))
				{
					defaultValues[field2] = fieldValues[field];
				}
				else
				{
					dictionary.Add(Microsoft.BusinessData.Infrastructure.Util.EscapeDotNotationPath(field.Name), fieldValues[field]);
				}
			}
			IExecutionContextInternal current = ExecutionContext.Current;
			if (current != null && methodInstanceMatchFlags != MethodInstanceMatchFlags.EqualTo)
			{
				MethodInstanceMatchFlags methodInstanceMatchFlags2 = MethodInstanceMatchFlags.EqualTo;
				current.FollowingMethodInstance = EntityRuntime.MatchMethodInstance(fieldValues.ViewDefinition, thisEntity, MethodInstanceType.Updater, ref methodInstanceMatchFlags2);
			}
			Identity identity2 = this.Create(thisEntity, defaultValues, identity, associationInfo, lobSystemInstance);
			if (current != null)
			{
				current.FollowingMethodInstance = null;
			}
			EntityInstanceReference entityInstanceReference;
			if (methodInstanceMatchFlags != MethodInstanceMatchFlags.EqualTo)
			{
				Exception ex = null;
				entityInstanceReference = null;
				try
				{
					OperationMode operationMode = new OperationMode(CacheUsage.Online);
					operationMode.DoNotDetectConflicts = true;
					string relatedSpecificFinderName = fieldValues.ViewDefinition.RelatedSpecificFinderName;
					IEntityInstance entityInstance = this.FindSpecific(thisEntity, identity2, relatedSpecificFinderName, lobSystemInstance, operationMode);
					bool flag = false;
					foreach (string text in dictionary.Keys)
					{
						if (!FieldValueHelpers.GetTypeDescriptorByDotNotation(entityInstance.ViewDefinition, text).ContainsReadOnly)
						{
							entityInstance[text] = dictionary[text];
							flag = true;
						}
					}
					if (flag)
					{
						entityInstance.Update();
					}
					entityInstanceReference = new EntityInstanceReference(entityInstance);
				}
				catch (BdcException ex2)
				{
					ex = ex2;
				}
				catch (InvalidOperationException ex3)
				{
					ex = ex3;
				}
				if (ex != null)
				{
					throw new PartialCreateException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CreateWithFieldsUpdateFail"), new object[] { thisEntity.Name, thisEntity.Namespace, ex.Message }), ex, identity2);
				}
			}
			else
			{
				string relatedSpecificFinderName2 = fieldValues.ViewDefinition.RelatedSpecificFinderName;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[]
				{
					thisEntity.Namespace.Length,
					thisEntity.Namespace
				}));
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[]
				{
					thisEntity.Name.Length,
					thisEntity.Name
				}));
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[] { relatedSpecificFinderName2.Length, relatedSpecificFinderName2 }));
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[]
				{
					lobSystemInstance.Name.Length,
					lobSystemInstance.Name
				}));
				stringBuilder.Append(identity2.Serialize());
				entityInstanceReference = EntityInstanceReference.Deserialize(stringBuilder.ToString(), thisEntity.Catalog);
			}
			return entityInstanceReference;
		}

		// Token: 0x060208BA RID: 133306 RVA: 0x00B48148 File Offset: 0x00B46348
		public virtual Identity Create(IEntity thisEntity, IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary associationInfo, ILobSystemInstance lobSystemInstance)
		{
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
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			if (identity != null && identity.IsTemporary)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_TemporaryIdentityCannotBeUsedInOnlineMode"));
			}
			if (associationInfo != null)
			{
				foreach (IAssociation association in associationInfo.Keys)
				{
					foreach (IEntityInstance entityInstance in associationInfo[association])
					{
						if (entityInstance.GetIdentity().IsTemporary)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_TemporaryIdentityCannotBeUsedInOnlineModeForAssociations"));
						}
					}
				}
			}
			IMethodInstance methodInstance = ((View)fieldValues.ViewDefinition).MethodInstance;
			IMethodInternal methodInternal = methodInstance.GetMethod() as IMethodInternal;
			if (methodInstance.HasReturnTypeDescriptor)
			{
				ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
				if (returnTypeDescriptor.IsCollection)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_CreatorHasCollectionReturn"), new object[] { methodInstance.Name, thisEntity.Name, thisEntity.Namespace }), methodInstance, "ReturnTypeDescriptor", ExceptionHelper.Instance);
				}
			}
			else if (identity == null)
			{
				identity = RuntimeHelper.Instance.TryExtractIdentity(fieldValues);
				if (identity == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_CreatorDoesNotHaveReturnAndNoIdentityPassedIn"), new object[] { methodInstance.Name, thisEntity.Name, thisEntity.Namespace }));
				}
			}
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			object[] array = methodInternal.CreateDefaultParameterInstancesInternal(methodInstance, nonReturnParameters);
			EntityRuntime.FillInFields(ref array, nonReturnParameters, fieldValues);
			IList<KeyValuePair<IAssociation, Microsoft.BusinessData.Runtime.EntityInstanceCollection>> list = null;
			if (nonReturnParameters.Count > 0)
			{
				IdentifierProvider identifierProvider = new IdentifierProvider(array, nonReturnParameters);
				if (associationInfo != null)
				{
					IDictionary<IAssociation, IDictionary<IEntity, CompositeIdentifier>> foreignCompositeIdentifiers = identifierProvider.GetForeignCompositeIdentifiers(associationInfo);
					foreach (KeyValuePair<IAssociation, Microsoft.BusinessData.Runtime.EntityInstanceCollection> keyValuePair in associationInfo)
					{
						foreach (IEntityInstance entityInstance2 in keyValuePair.Value)
						{
							if (ModelHelper.DoesStoreFK(keyValuePair.Key, fieldValues.ViewDefinition))
							{
								foreignCompositeIdentifiers[keyValuePair.Key][entityInstance2.Entity].SetIdentity(entityInstance2.GetIdentity());
							}
							else
							{
								if (list == null)
								{
									list = new List<KeyValuePair<IAssociation, Microsoft.BusinessData.Runtime.EntityInstanceCollection>>(foreignCompositeIdentifiers.Count);
								}
								list.Add(keyValuePair);
							}
						}
					}
				}
				if (identity != null)
				{
					identifierProvider.GetPrimaryIdentifier().SetIdentity(identity);
				}
			}
			object obj = this.ExecuteInternal(thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstance, methodInternal, nonReturnParameters, ref array, methodInstance.GetFilters());
			Identity identity2 = null;
			if (obj != null)
			{
				array[(int)methodInstance.GetReturnTypeDescriptor().GetParameter().OrdinalNumber] = obj;
				IdentifierProvider identifierProvider2 = new IdentifierProvider(array, methodInstance.GetReturnTypeDescriptor().GetParameter(), thisEntity);
				identity2 = identifierProvider2.GetPrimaryIdentifierForMethodInstanceReturnTypeDescriptor(methodInstance).GetIdentity();
			}
			else
			{
				if (methodInstance.HasReturnTypeDescriptor)
				{
					throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_CreatorReturnedNull"), new object[] { methodInstance.Name, thisEntity.Name, thisEntity.Namespace }));
				}
				identity2 = identity;
			}
			if (list != null)
			{
				try
				{
					foreach (KeyValuePair<IAssociation, Microsoft.BusinessData.Runtime.EntityInstanceCollection> keyValuePair2 in list)
					{
						IList<Pair<IEntity, Identity>> entityIdentityPair = ModelHelper.GetEntityIdentityPair(keyValuePair2.Value);
						this.Associate(thisEntity, entityIdentityPair, identity2, keyValuePair2.Key, lobSystemInstance);
					}
				}
				catch (Exception ex)
				{
					throw new PartialCreateException("One of the association operations with the newly created instance has failed. See Inner exception for details.", ex, identity2);
				}
			}
			return identity2;
		}

		// Token: 0x060208BB RID: 133307 RVA: 0x00B485B0 File Offset: 0x00B467B0
		private static void FillInFields(ref object[] args, IParameterCollection parameters, IFieldValueDictionary fieldValues)
		{
			IDictionary<string, Pair<ITypeDescriptor, ITypeDescriptor>> dictionary = new Dictionary<string, Pair<ITypeDescriptor, ITypeDescriptor>>();
			foreach (IField field in fieldValues.ViewDefinition.Fields)
			{
				if (dictionary.ContainsKey(field.Name))
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs24"), new object[]
					{
						field.Name,
						((View)fieldValues.ViewDefinition).MethodInstance.Name,
						((View)fieldValues.ViewDefinition).MethodInstance.GetMethod().GetDataClass().Name,
						((View)fieldValues.ViewDefinition).MethodInstance.GetMethod().GetDataClass().Namespace
					}), field.TypeDescriptor, "Name", ExceptionHelper.Instance);
				}
				dictionary[field.Name] = default(Pair<ITypeDescriptor, ITypeDescriptor>);
			}
			foreach (IParameter parameter in parameters)
			{
				ITypeDescriptorCollection typeDescriptorsRecursive = ((ITypeDescriptorInternal)parameter.GetRootTypeDescriptor()).GetTypeDescriptorsRecursive((ITypeDescriptor candidate) => (short)(candidate.Flags & TypeDescriptorFlags.CreatorField) == 1);
				foreach (ITypeDescriptor typeDescriptor in typeDescriptorsRecursive)
				{
					if (!dictionary.ContainsKey(typeDescriptor.Name))
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_CreatorUpdaterMismatch"), new object[]
						{
							typeDescriptor.Name,
							typeDescriptor.GetParameter().GetMethod().Name,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Namespace,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Name,
							"CreatorField"
						}), typeDescriptor, "CreatorField", ExceptionHelper.Instance);
					}
					Pair<ITypeDescriptor, ITypeDescriptor> pair = dictionary[typeDescriptor.Name];
					if (pair.First != null || pair.Second != null)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs25"), new object[]
						{
							typeDescriptor.Name,
							typeDescriptor.GetParameter().GetMethod().Name,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Namespace,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Name,
							"CreatorField"
						}), typeDescriptor, "CreatorField", ExceptionHelper.Instance);
					}
					dictionary[typeDescriptor.Name] = new Pair<ITypeDescriptor, ITypeDescriptor>(parameter.GetRootTypeDescriptor(), typeDescriptor);
				}
			}
			foreach (IField field2 in fieldValues.ViewDefinition.Fields)
			{
				if (dictionary.ContainsKey(field2.Name))
				{
					Pair<ITypeDescriptor, ITypeDescriptor> pair2 = dictionary[field2.Name];
					if (pair2.First == null || pair2.Second == null)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs26"), new object[]
						{
							field2.Name,
							parameters[0].GetMethod().Name,
							parameters[0].GetMethod().GetDataClass().Name,
							parameters[0].GetMethod().GetDataClass().Namespace,
							"Creator"
						}));
					}
					ITypeDescriptor first = pair2.First;
					ITypeDescriptor second = pair2.Second;
					ITypeReflector typeReflector = second.GetParameter().TypeReflector;
					if (Microsoft.SharePoint.BusinessData.Infrastructure.Util.AreTypesIncompatible(second, fieldValues[field2], typeReflector))
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs27"), new object[]
						{
							(fieldValues[field2] != null) ? fieldValues[field2] : "null",
							(fieldValues[field2] != null) ? fieldValues[field2].GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
							typeReflector.GetDotNetType(second).FullName,
							second.Name,
							second.GetParameter().Name,
							second.GetParameter().GetMethod().Name,
							second.GetParameter().GetMethod().GetDataClass()
								.Name,
							second.GetParameter().GetMethod().GetDataClass()
								.Namespace
						}));
					}
					EntityRuntime.SetValue(typeReflector, second, first, ref args[(int)first.GetParameter().OrdinalNumber], fieldValues[field2]);
				}
			}
		}

		// Token: 0x060208BC RID: 133308 RVA: 0x00B48B70 File Offset: 0x00B46D70
		internal static IMethodInstance MatchMethodInstance(IView matchFrom, IEntity entity, MethodInstanceType matchTo, ref MethodInstanceMatchFlags flags)
		{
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
			INamedMethodInstanceDictionary methodInstances = entity.GetMethodInstances(matchTo);
			IFieldCollection fields = matchFrom.Fields;
			IMethodInstance methodInstance = null;
			MethodInstanceMatchFlags methodInstanceMatchFlags = flags;
			long num = long.MinValue;
			foreach (IMethodInstance methodInstance2 in methodInstances.Values)
			{
				View view = new View(methodInstance2);
				IDictionary<string, IField> fieldDictionary = view.FieldDictionary;
				long num2 = 0L;
				long num3 = 0L;
				foreach (IField field in fields)
				{
					if (field.TypeDescriptor.ContainsReadOnly)
					{
						if (matchTo == MethodInstanceType.Creator)
						{
							if (fieldDictionary.ContainsKey(field.Name))
							{
								num2 += 1L;
								continue;
							}
							continue;
						}
						else if (matchTo == MethodInstanceType.Updater)
						{
							continue;
						}
					}
					if (fieldDictionary.ContainsKey(field.Name))
					{
						num2 += 1L;
					}
					else
					{
						num3 += 1L;
					}
				}
				long num4 = (long)fieldDictionary.Count - num2;
				if (num3 == 0L && num4 == 0L)
				{
					flags = MethodInstanceMatchFlags.EqualTo;
					return methodInstance2;
				}
				long num5 = long.MinValue;
				switch (flags)
				{
				case MethodInstanceMatchFlags.SmallerThan:
					if (num4 == 0L)
					{
						num5 = num2 * 2147483647L - num3;
					}
					break;
				case MethodInstanceMatchFlags.LargerThan:
					if (num3 == 0L)
					{
						num5 = num2 * 2147483647L - num4;
					}
					break;
				case MethodInstanceMatchFlags.Closest:
					num5 = num2 * 2147483647L - num4 - num3;
					break;
				}
				if (num5 > num)
				{
					methodInstance = methodInstance2;
					num = num5;
					if (num3 == 0L)
					{
						methodInstanceMatchFlags = MethodInstanceMatchFlags.LargerThan;
					}
					else if (num4 == 0L)
					{
						methodInstanceMatchFlags = MethodInstanceMatchFlags.SmallerThan;
					}
					else
					{
						methodInstanceMatchFlags = MethodInstanceMatchFlags.Closest;
					}
				}
			}
			if (num > -9223372036854775808L)
			{
				flags = methodInstanceMatchFlags;
				return methodInstance;
			}
			string text = null;
			if (!flag)
			{
				return null;
			}
			switch (flags)
			{
			case MethodInstanceMatchFlags.EqualTo:
				text = Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeNotFoundByNameAndCondition_ConditionEqual");
				break;
			case MethodInstanceMatchFlags.SmallerThan:
				text = Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeNotFoundByNameAndCondition_ConditionSmallerThan");
				break;
			case MethodInstanceMatchFlags.LargerThan:
				text = Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeNotFoundByNameAndCondition_ConditionLargerThan");
				break;
			case MethodInstanceMatchFlags.Closest:
				text = Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeNotFoundByNameAndCondition_ConditionClosest");
				break;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeNotFoundByNameAndCondition"), new object[] { matchTo, text, matchFrom.Name, entity.Name, entity.Namespace }));
		}

		// Token: 0x060208BD RID: 133309 RVA: 0x00B48E40 File Offset: 0x00B47040
		private Identity FindAndGetForeignKeyForDestination(IEntityInstance sourceEntityInstance, IAssociation association, bool throwIfNull)
		{
			if (!ModelHelper.DoesContainFKOnReturn(sourceEntityInstance.ViewDefinition, association, association.GetDestination()))
			{
				string text = ModelHelper.FindSpecificFinderContainingFK(sourceEntityInstance.Entity, association, association.GetDestination());
				if (text != null)
				{
					sourceEntityInstance = sourceEntityInstance.SwitchView(text);
				}
			}
			Identity identity = RuntimeHelper.Instance.ExtractIdentity(sourceEntityInstance, association, association.GetDestination());
			if (identity == null && throwIfNull)
			{
				throw new ObjectNotFoundException(Resources.ResourceManager.GetString("ApplicationRegistry_Assocition_NoValueForForeignKey"));
			}
			return identity;
		}

		// Token: 0x060208BE RID: 133310 RVA: 0x00B48EAF File Offset: 0x00B470AF
		internal Pair<IMethodInstance, IMethodInstance> FindUpdaterMethodInstances(IEntityInstance thisEntityInstance, IEntity thisEntity)
		{
			return this.FindUpdaterMethodInstances(thisEntityInstance.ViewDefinition, thisEntity);
		}

		// Token: 0x060208BF RID: 133311 RVA: 0x00B48EC4 File Offset: 0x00B470C4
		internal Pair<IMethodInstance, IMethodInstance> FindUpdaterMethodInstances(IView thisIView, IEntity thisEntity)
		{
			INamedMethodInstanceDictionary methodInstances = thisEntity.GetMethodInstances(MethodInstanceType.Updater);
			SortedDictionary<int, string> sortedDictionary = new SortedDictionary<int, string>();
			View view = (View)thisIView;
			foreach (IMethodInstance methodInstance in methodInstances.Values)
			{
				IView updaterView = thisEntity.GetUpdaterView(methodInstance.Name);
				FieldCollection fieldCollection = (FieldCollection)updaterView.Fields;
				FieldCollection fieldCollection2 = (FieldCollection)view.Fields;
				FieldCollection fieldCollection3 = null;
				if (view.MethodInstance.MethodInstanceType != MethodInstanceType.SpecificFinder)
				{
					try
					{
						fieldCollection3 = fieldCollection2.SubsetComplement(fieldCollection, (ITypeDescriptor td) => true);
						goto IL_0194;
					}
					catch (InvalidOperationException ex)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs24"), new object[]
						{
							ex.Message,
							methodInstance.Name,
							methodInstance.GetMethod().GetDataClass().Name,
							methodInstance.GetMethod().GetDataClass().Namespace
						}));
					}
					goto Block_5;
				}
				goto IL_0102;
				IL_0194:
				if (fieldCollection3 == null)
				{
					continue;
				}
				if (!sortedDictionary.ContainsKey(fieldCollection3.Count))
				{
					sortedDictionary[fieldCollection3.Count] = methodInstance.Name;
					continue;
				}
				ULS.SendTraceTag(2471681U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "SpecificFinder is related to more than one Updater.");
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_MoreUpdatedMethodInstances"));
				Block_5:
				try
				{
					IL_0102:
					fieldCollection3 = fieldCollection.SubsetComplement(fieldCollection2, (ITypeDescriptor td) => true);
				}
				catch (InvalidOperationException ex2)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs24"), new object[]
					{
						ex2.Message,
						methodInstance.Name,
						methodInstance.GetMethod().GetDataClass().Name,
						methodInstance.GetMethod().GetDataClass().Namespace
					}));
				}
				goto IL_0194;
			}
			using (SortedDictionary<int, string>.Enumerator enumerator2 = sortedDictionary.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					KeyValuePair<int, string> keyValuePair = enumerator2.Current;
					IView updaterView2 = thisEntity.GetUpdaterView(keyValuePair.Value);
					IMethodInstance methodInstance2;
					if (view.MethodInstance.MethodInstanceType == MethodInstanceType.SpecificFinder)
					{
						methodInstance2 = view.MethodInstance;
					}
					else
					{
						string relatedSpecificFinderName = updaterView2.RelatedSpecificFinderName;
						if (string.IsNullOrEmpty(relatedSpecificFinderName))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_View_NoWiderSpecificFinder"), new object[]
							{
								((View)updaterView2).MethodInstance.Name,
								thisEntity.Name,
								thisEntity.Namespace
							}));
						}
						methodInstance2 = thisEntity.GetMethodInstances()[relatedSpecificFinderName];
					}
					return new Pair<IMethodInstance, IMethodInstance>(methodInstances[keyValuePair.Value], methodInstance2);
				}
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_NoBroaderUpdater"), new object[]
			{
				view.MethodInstance.Name,
				thisEntity.Name,
				thisEntity.Namespace
			}));
		}

		// Token: 0x060208C0 RID: 133312 RVA: 0x00B4926C File Offset: 0x00B4746C
		public IEntityInstanceEnumerator FindAssociated(IEntity thisEntity, Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, ILobSystemInstance lobSystemInstance)
		{
			INamedAssociationDictionary destinationAssociations = thisEntity.GetDestinationAssociations();
			if (destinationAssociations.Count != 1)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs11"));
			}
			IEnumerator<IAssociation> enumerator = destinationAssociations.Values.GetEnumerator();
			enumerator.MoveNext();
			IAssociation association = enumerator.Current;
			return thisEntity.FindAssociated(sourceEntityInstances, association, association.GetMethod().GetFilters(association), lobSystemInstance);
		}

		// Token: 0x060208C1 RID: 133313 RVA: 0x00B492D0 File Offset: 0x00B474D0
		public IEntityInstanceEnumerator FindAssociated(IEntity thisEntity, Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IFilterCollection filters, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			INamedAssociationDictionary destinationAssociations = thisEntity.GetDestinationAssociations();
			if (destinationAssociations.Count != 1)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs11"));
			}
			IEnumerator<IAssociation> enumerator = destinationAssociations.Values.GetEnumerator();
			enumerator.MoveNext();
			IAssociation association = enumerator.Current;
			return thisEntity.FindAssociated(sourceEntityInstances, association, filters, lobSystemInstance, operationMode);
		}

		// Token: 0x060208C2 RID: 133314 RVA: 0x00B49329 File Offset: 0x00B47529
		public IEntityInstanceEnumerator FindAssociated(IEntity thisEntity, Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			return thisEntity.FindAssociated(sourceEntityInstances, association, association.GetMethod().GetFilters(association), lobSystemInstance, operationMode);
		}

		// Token: 0x060208C3 RID: 133315 RVA: 0x00B49544 File Offset: 0x00B47744
		public IEntityInstanceEnumerator FindAssociated(IEntity thisEntity, Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			if (association.GetDestination().Id != thisEntity.Id)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_AssociationNavigatorCanOnlyBeExecutedFromTheDestination"));
			}
			if (filterCollection == null)
			{
				throw new ArgumentNullException("filterCollection");
			}
			this.CommonInputValidationForAssociations(association, sourceEntityInstances);
			foreach (IEntityInstance entityInstance in sourceEntityInstances)
			{
				if (entityInstance.GetIdentity().IsTemporary)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_TemporaryIdentityCannotBeUsedInOnlineModeForAssociations"));
				}
			}
			return EntityInstanceEnumeratorFactory.CreateEntityInstanceEnumerator(thisEntity, association, filterCollection, lobSystemInstance, delegate(IEntity e, IMethodInstance mi, IFilterCollection fc, ILobSystemInstance lsi)
			{
				IAssociation association2 = mi as IAssociation;
				IMethodInternal methodInternal = mi.GetMethod() as IMethodInternal;
				IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
				object[] array = methodInternal.CreateDefaultParameterInstancesInternal(mi, nonReturnParameters);
				IdentifierProvider identifierProvider = new IdentifierProvider(array, nonReturnParameters);
				IAssociationInternal associationInternal = association as IAssociationInternal;
				if (associationInternal.AssociationType == AssociationTypeEnum.ToOneByDestination)
				{
					CompositeIdentifier primaryIdentifier = identifierProvider.GetPrimaryIdentifier(association.GetDestination());
					IEntityInstance entityInstance2 = sourceEntityInstances[0];
					Identity identity = this.FindAndGetForeignKeyForDestination(entityInstance2, association, true);
					primaryIdentifier.SetIdentity(identity);
				}
				else
				{
					IDictionary<IEntity, CompositeIdentifier> foreignCompositeIdentifiers = identifierProvider.GetForeignCompositeIdentifiers(sourceEntityInstances, association2);
					foreach (IEntityInstance entityInstance3 in sourceEntityInstances)
					{
						CompositeIdentifier compositeIdentifier = foreignCompositeIdentifiers[entityInstance3.Entity];
						compositeIdentifier.SetIdentity(entityInstance3.GetIdentity());
					}
				}
				DataClassRuntime.ApplyFilters(array, fc, methodInternal, nonReturnParameters);
				object obj = this.ExecuteInternal(e, lsi, lsi.GetLobSystem(), mi, methodInternal, nonReturnParameters, ref array, fc);
				IEntityInstanceEnumerator entityInstanceEnumerator = obj as IEntityInstanceEnumerator;
				if (entityInstanceEnumerator == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), new object[]
					{
						association.Name,
						association.GetMethod().GetDataClass().Name,
						association.GetMethod().GetDataClass().Namespace,
						(obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
						typeof(IEntityInstanceEnumerator).FullName,
						association.MethodInstanceType.ToString()
					}));
				}
				return entityInstanceEnumerator;
			});
		}

		// Token: 0x060208C4 RID: 133316 RVA: 0x00B49638 File Offset: 0x00B47838
		public void AssociateOrDisassociate(IEntity thisEntity, Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IEntityInstance destinationEntityInstance, IAssociation association, ILobSystemInstance lobSystemInstance)
		{
			if (thisEntity == null)
			{
				throw new ArgumentNullException("thisEntity");
			}
			this.CommonInputValidationForAssociations(association, sourceEntityInstances);
			if (association.MethodInstanceType != MethodInstanceType.Associator && association.MethodInstanceType != MethodInstanceType.Disassociator)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Association_BadStereotype"), new object[] { association.Name }), "association");
			}
			if (destinationEntityInstance == null)
			{
				throw new ArgumentNullException("destinationEntityInstance");
			}
			if (association.GetDestination().Id != destinationEntityInstance.Entity.Id)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Association_BadDestination"), new object[]
				{
					destinationEntityInstance.Entity.Name,
					destinationEntityInstance.Entity.Namespace,
					association.Name
				}), "destinationEntityInstance");
			}
			OperationMode instanceOperationMode = destinationEntityInstance.InstanceOperationMode;
			if (instanceOperationMode.CacheUsage == CacheUsage.Online)
			{
				IList<Pair<IEntity, Identity>> list = new List<Pair<IEntity, Identity>>();
				foreach (IEntityInstance entityInstance in sourceEntityInstances)
				{
					Identity identity = entityInstance.GetIdentity();
					if (identity.IsTemporary)
					{
						throw new InvalidOperationException("Cannot associate in online mode with temporary ids");
					}
					list.Add(new Pair<IEntity, Identity>(entityInstance.Entity, identity));
				}
				Identity identity2 = destinationEntityInstance.GetIdentity();
				if (identity2.IsTemporary)
				{
					throw new InvalidOperationException("Cannot associate in online mode with temporary ids");
				}
				this.AssociateOrDisassociateInternal(thisEntity, list, identity2, association, lobSystemInstance);
				return;
			}
			else
			{
				IList<Pair<IEntity, Identity>> entityIdentityPair = ModelHelper.GetEntityIdentityPair(sourceEntityInstances);
				if (association.MethodInstanceType == MethodInstanceType.Associator)
				{
					this.OfflineController.Associate(entityIdentityPair, destinationEntityInstance.GetIdentity(), new AssociationInfo(association), lobSystemInstance.Name);
					return;
				}
				if (association.MethodInstanceType == MethodInstanceType.Disassociator)
				{
					this.OfflineController.Disassociate(entityIdentityPair, destinationEntityInstance.GetIdentity(), new AssociationInfo(association), lobSystemInstance.Name);
				}
				return;
			}
		}

		// Token: 0x060208C5 RID: 133317 RVA: 0x00B49838 File Offset: 0x00B47A38
		internal void AssociateOrDisassociateInternal(IEntity thisEntity, IList<Pair<IEntity, Identity>> sourceEntityInstances, Identity destinationEntityIdentity, IAssociation association, ILobSystemInstance lobSystemInstance)
		{
			IMethod method = association.GetMethod();
			IMethodInternal methodInternal = method as IMethodInternal;
			object[] array = methodInternal.CreateDefaultParameterInstances(association);
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			IdentifierProvider identifierProvider = new IdentifierProvider(array, nonReturnParameters);
			IDictionary<IEntity, CompositeIdentifier> foreignCompositeIdentifiers = identifierProvider.GetForeignCompositeIdentifiers(sourceEntityInstances, association);
			foreach (Pair<IEntity, Identity> pair in sourceEntityInstances)
			{
				CompositeIdentifier compositeIdentifier = foreignCompositeIdentifiers[pair.First];
				compositeIdentifier.SetIdentity(pair.Second);
			}
			CompositeIdentifier compositeIdentifier2;
			if (method.GetDataClass().Id == association.GetDestination().Id)
			{
				compositeIdentifier2 = identifierProvider.GetPrimaryIdentifier();
			}
			else
			{
				compositeIdentifier2 = identifierProvider.GetForeignIdentifier(association.GetDestination(), association);
			}
			compositeIdentifier2.SetIdentity(destinationEntityIdentity);
			this.ExecuteInternal(thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), association, method, nonReturnParameters, ref array, association.GetFilters());
		}

		// Token: 0x060208C6 RID: 133318 RVA: 0x00B49930 File Offset: 0x00B47B30
		internal void Associate(IEntity thisEntity, IList<Pair<IEntity, Identity>> sourceEntityInstances, Identity destinationEntityIdentity, IAssociation association, ILobSystemInstance lobSystemInstance)
		{
			IAssociation relatedAssociation = ModelHelper.GetRelatedAssociation(association, MethodInstanceType.Associator);
			if (relatedAssociation == null)
			{
				throw new InvalidOperationException("There as no Associators for this relationship.");
			}
			this.AssociateOrDisassociateInternal(thisEntity, sourceEntityInstances, destinationEntityIdentity, relatedAssociation, lobSystemInstance);
		}

		// Token: 0x060208C7 RID: 133319 RVA: 0x00B49964 File Offset: 0x00B47B64
		internal void Disassociate(IEntity thisEntity, IList<Pair<IEntity, Identity>> sourceEntityInstances, Identity destinationEntityIdentity, IAssociation association, ILobSystemInstance lobSystemInstance)
		{
			IAssociation relatedAssociation = ModelHelper.GetRelatedAssociation(association, MethodInstanceType.Disassociator);
			if (relatedAssociation == null)
			{
				throw new InvalidOperationException("There as no Disassociators for this relationship.");
			}
			this.AssociateOrDisassociateInternal(thisEntity, sourceEntityInstances, destinationEntityIdentity, relatedAssociation, lobSystemInstance);
		}

		// Token: 0x060208C8 RID: 133320 RVA: 0x00B49998 File Offset: 0x00B47B98
		internal void CommonInputValidationForAssociations(IAssociation association, Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances)
		{
			if (sourceEntityInstances == null)
			{
				throw new ArgumentNullException("sourceEntityInstances");
			}
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			INamespacedEntityDictionaryDictionary sources = association.GetSources();
			int entityCount = sources.EntityCount;
			if (sourceEntityInstances.Count != entityCount)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs12"), new object[] { association.Name, entityCount, sourceEntityInstances.Count }));
			}
			foreach (IEntityInstance entityInstance in sourceEntityInstances)
			{
				if (!sources.ContainsKey(entityInstance.Entity.Namespace) || !sources[entityInstance.Entity.Namespace].ContainsKey(entityInstance.Entity.Name))
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs23"), new object[]
					{
						entityInstance.Entity.Name,
						entityInstance.Entity.Namespace,
						association.Name
					}), "sourceEntityInstances");
				}
			}
		}

		// Token: 0x060208C9 RID: 133321 RVA: 0x00B49AF0 File Offset: 0x00B47CF0
		public IEntityInstanceEnumerator FindSpecificMultiple(IEntity thisEntity, IList<Identity> identities, ILobSystemInstance lobSystemInstance)
		{
			OperationMode defaultOperationMode = thisEntity.GetDefaultOperationMode();
			return this.FindSpecificMultiple(thisEntity, identities, lobSystemInstance, defaultOperationMode);
		}

		// Token: 0x060208CA RID: 133322 RVA: 0x00B49B10 File Offset: 0x00B47D10
		public IEntityInstanceEnumerator FindSpecificMultiple(IEntity thisEntity, IList<Identity> identities, ILobSystemInstance lobSystemInstance, OperationMode mode)
		{
			IMethodInstance defaultBulkSpecificFinderMethodInstance = EntityCommon.Instance.GetDefaultBulkSpecificFinderMethodInstance(thisEntity);
			return this.FindSpecificMultiple(thisEntity, identities, defaultBulkSpecificFinderMethodInstance.Name, lobSystemInstance, mode);
		}

		// Token: 0x060208CB RID: 133323 RVA: 0x00B49B3C File Offset: 0x00B47D3C
		public IEntityInstanceEnumerator FindSpecificMultiple(IEntity thisEntity, IList<Identity> identities, string bulkSpecificFinderName, ILobSystemInstance lobSystemInstance, OperationMode mode)
		{
			if (identities == null)
			{
				throw new ArgumentNullException("identities");
			}
			using (IEnumerator<Identity> enumerator = identities.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == null)
					{
						throw new ArgumentNullException("identities");
					}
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
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			if (mode == null)
			{
				mode = thisEntity.GetDefaultOperationMode();
			}
			if (mode.CacheUsage == CacheUsage.Online || this.OfflineController == null)
			{
				return this.FindSpecificMultiple(thisEntity, identities, bulkSpecificFinderName, lobSystemInstance);
			}
			if (lobSystemInstance.GetLobSystem().Id != thisEntity.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
			}
			this.ValidateBuilkIdInputs(thisEntity, identities, thisEntity.GetMethodInstance(bulkSpecificFinderName, MethodInstanceType.BulkSpecificFinder));
			IEntityInstanceEnumerator entityInstanceEnumerator = this.OfflineController.ReadMultiple(EntityCommon.Instance.GetBulkSpecificFinderView(thisEntity, bulkSpecificFinderName), identities, lobSystemInstance, mode.AllowPartialData);
			IOfflineEntityInstanceEnumeratorInternal offlineEntityInstanceEnumeratorInternal = entityInstanceEnumerator as IOfflineEntityInstanceEnumeratorInternal;
			if (offlineEntityInstanceEnumeratorInternal != null)
			{
				offlineEntityInstanceEnumeratorInternal.SharedEntityState = new SharedEntityState(thisEntity, thisEntity.GetMethodInstance(bulkSpecificFinderName, MethodInstanceType.BulkSpecificFinder), lobSystemInstance);
			}
			return new VerifyingEntityInstanceEnumerator(entityInstanceEnumerator, new List<Identity>(identities));
		}

		// Token: 0x060208CC RID: 133324 RVA: 0x00B49C88 File Offset: 0x00B47E88
		public IEntityInstanceEnumerator FindSpecificMultiple(IEntity thisEntity, IList<Identity> identities, string bulkSpecificFinderName, ILobSystemInstance lobSystemInstance)
		{
			IMethodInstance methodInstance = thisEntity.GetMethodInstance(bulkSpecificFinderName, MethodInstanceType.BulkSpecificFinder);
			IMethod method = methodInstance.GetMethod();
			IMethodInternal methodInternal = method as IMethodInternal;
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			object[] array = this.SetupBulkIdInputs(thisEntity, identities, methodInstance);
			ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
			if (!returnTypeDescriptor.IsCollection)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BulkSpecificFinderReturnTDNonCollection"), new object[] { returnTypeDescriptor.Name, returnTypeDescriptor.Id }), returnTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
			}
			IEntityInstanceEnumerator entityInstanceEnumerator = this.ExecuteInternal(thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstance, method, nonReturnParameters, ref array, methodInstance.GetFilters()) as IEntityInstanceEnumerator;
			if (entityInstanceEnumerator == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), new object[]
				{
					methodInstance,
					methodInstance.GetMethod().GetDataClass().Name,
					methodInstance.GetMethod().GetDataClass().Namespace,
					(entityInstanceEnumerator != null) ? entityInstanceEnumerator.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
					typeof(IEntityInstanceEnumerator).FullName,
					methodInstance.MethodInstanceType.ToString()
				}));
			}
			return new VerifyingEntityInstanceEnumerator(entityInstanceEnumerator, identities);
		}

		// Token: 0x060208CD RID: 133325 RVA: 0x00B49DF4 File Offset: 0x00B47FF4
		public IEntityInstanceEnumerator BulkEnumerateIds(IEntity thisEntity, IList<Identity> identities, ILobSystemInstance lobSystemInstance)
		{
			INamedMethodInstanceDictionary methodInstances = thisEntity.GetMethodInstances(MethodInstanceType.BulkIdEnumerator);
			if (methodInstances.Count == 0)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[]
				{
					MethodInstanceType.BulkIdEnumerator.ToString(),
					thisEntity.Name,
					thisEntity.Namespace
				}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[]
				{
					"MethodInstanceType",
					MethodInstanceType.BulkIdEnumerator.ToString()
				}), ExceptionHelper.Instance);
			}
			IMethodInstance value = methodInstances[0].Value;
			IMethod method = value.GetMethod();
			IMethodInternal methodInternal = method as IMethodInternal;
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			object[] array = this.SetupBulkIdInputs(thisEntity, identities, value);
			ITypeDescriptor returnTypeDescriptor = value.GetReturnTypeDescriptor();
			if (!returnTypeDescriptor.IsCollection)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BulkSpecificFinderReturnTDNonCollection"), new object[] { returnTypeDescriptor.Name, returnTypeDescriptor.Id }), returnTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
			}
			IEntityInstanceEnumerator entityInstanceEnumerator = this.ExecuteInternal(thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), value, method, nonReturnParameters, ref array, value.GetFilters()) as IEntityInstanceEnumerator;
			if (entityInstanceEnumerator == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), new object[]
				{
					value,
					value.GetMethod().GetDataClass().Name,
					value.GetMethod().GetDataClass().Namespace,
					(entityInstanceEnumerator != null) ? entityInstanceEnumerator.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
					typeof(IEntityInstanceEnumerator).FullName,
					value.MethodInstanceType.ToString()
				}));
			}
			return new VerifyingEntityInstanceEnumerator(entityInstanceEnumerator, identities);
		}

		// Token: 0x060208CE RID: 133326 RVA: 0x00B4A014 File Offset: 0x00B48214
		protected virtual void ValidateBuilkIdInputs(IEntity entityOfIdentities, IList<Identity> identities, IMethodInstance methodInstance)
		{
			if (identities.Count > 1)
			{
				INamedPropertyDictionary properties = methodInstance.GetProperties();
				object obj;
				if (!properties.TryGetValue("Bulk Input Limit", out obj))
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
				dictionary.Add(identities[i], true);
			}
		}

		// Token: 0x060208CF RID: 133327 RVA: 0x00B4A11C File Offset: 0x00B4831C
		protected virtual object[] SetupBulkIdInputs(IEntity entityOfIdentities, IList<Identity> identities, IMethodInstance methodInstance)
		{
			this.ValidateBuilkIdInputs(entityOfIdentities, identities, methodInstance);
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
			CheckAccessMethodInputParameter[] array2 = new CheckAccessMethodInputParameter[method.GetParameters().Count];
			bool flag = false;
			foreach (IParameter parameter in nonReturnParameters)
			{
				array2[(int)parameter.OrdinalNumber] = new CheckAccessMethodInputParameter(parameter, methodInstance, identifiers);
				array2[(int)parameter.OrdinalNumber].Initialize();
				if (array2[(int)parameter.OrdinalNumber].ExpectsIdentifierValues)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BulkSpecificFinderNoIdParams"), new object[] { entityOfIdentities.Name, entityOfIdentities.Id }), typeof(IMethodInstance), ExceptionHelper.Instance);
			}
			object[] array3 = new object[method.GetParameters().Count];
			int num = 0;
			foreach (CheckAccessMethodInputParameter checkAccessMethodInputParameter in array2)
			{
				if (checkAccessMethodInputParameter != null)
				{
					if (checkAccessMethodInputParameter.ExpectsIdentifierValues)
					{
						num += checkAccessMethodInputParameter.SetIdentifierValues(array);
					}
					array3[(int)checkAccessMethodInputParameter.UnderlyingParameter.OrdinalNumber] = checkAccessMethodInputParameter.ParameterInstance;
				}
			}
			if (num % entityOfIdentities.GetIdentifierCount() != 0 || num == 0)
			{
				throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BadInputIdCount"), new object[] { methodInstance.Name }), typeof(IIdentifier), ExceptionHelper.Instance);
			}
			return array3;
		}

		// Token: 0x060208D0 RID: 133328 RVA: 0x00B4A334 File Offset: 0x00B48534
		protected virtual object[] SetupBulkIdInputs(IList<IEntity> entitiesOfIdentities, IList<IList<Identity>> identitiesSet, IAssociation association)
		{
			if (identitiesSet.Count > 1)
			{
				INamedPropertyDictionary properties = association.GetProperties();
				object obj;
				if (!properties.TryGetValue("Bulk Input Limit", out obj))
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
			foreach (IEntity entity in entitiesOfIdentities)
			{
				foreach (IIdentifier identifier in entity.GetIdentifiers())
				{
					identifierCollection.Add(identifier);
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
					foreach (object obj2 in identifierValues)
					{
						array2[num++] = obj2;
					}
				}
				array[i] = array2;
			}
			IMethod method = association.GetMethod();
			IMethodInternal methodInternal = method as IMethodInternal;
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			CheckAccessMethodInputParameter[] array4 = new CheckAccessMethodInputParameter[method.GetParameters().Count];
			bool flag = false;
			foreach (IParameter parameter in nonReturnParameters)
			{
				array4[(int)parameter.OrdinalNumber] = new CheckAccessMethodInputParameter(parameter, association, identifierCollection);
				array4[(int)parameter.OrdinalNumber].Initialize();
				if (array4[(int)parameter.OrdinalNumber].ExpectsIdentifierValues)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(2471682U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Identifier not found in input parameters.");
				throw new MetadataException(Resources.ResourceManager.GetString("ApplicationRegistry_IdentifierNotFound"));
			}
			object[] array5 = new object[method.GetParameters().Count];
			int num2 = 0;
			foreach (CheckAccessMethodInputParameter checkAccessMethodInputParameter in array4)
			{
				if (checkAccessMethodInputParameter != null)
				{
					if (checkAccessMethodInputParameter.ExpectsIdentifierValues)
					{
						num2 += checkAccessMethodInputParameter.SetIdentifierValues(array);
					}
					array5[(int)checkAccessMethodInputParameter.UnderlyingParameter.OrdinalNumber] = checkAccessMethodInputParameter.ParameterInstance;
				}
			}
			if (num2 % identifierCollection.Count != 0 || num2 == 0)
			{
				throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BadInputIdCount"), new object[] { association.Name }), typeof(IIdentifier), ExceptionHelper.Instance);
			}
			return array5;
		}

		// Token: 0x060208D1 RID: 133329 RVA: 0x00B4A698 File Offset: 0x00B48898
		public IAssociatedIdSetEnumerator BulkEnumerateAssociatedIds(IEntity thisEntity, Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceInstances, IAssociation methodInstance, ILobSystemInstance lobSystemInstance)
		{
			return this.BulkEnumerateAssociatedIds(thisEntity, sourceInstances, methodInstance, methodInstance.GetFilters(), lobSystemInstance);
		}

		// Token: 0x060208D2 RID: 133330 RVA: 0x00B4A6AC File Offset: 0x00B488AC
		public IAssociatedIdSetEnumerator BulkEnumerateAssociatedIds(IEntity thisEntity, Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceInstances, IAssociation association, IFilterCollection filters, ILobSystemInstance lobSystemInstance)
		{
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
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			if (association.MethodInstanceType != MethodInstanceType.BulkAssociatedIdEnumerator)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_IncorrectAssociationStereotype"), new object[]
				{
					"BulkEnumerateAssociatedIds",
					MethodInstanceType.BulkAssociatedIdEnumerator,
					association.MethodInstanceType
				}));
			}
			IDictionary<Identity, bool> dictionary = new Dictionary<Identity, bool>();
			object[] array = new object[sourceInstances.Count];
			IEntity entity = null;
			for (int i = 0; i < sourceInstances.Count; i++)
			{
				IEntityInstance entityInstance = sourceInstances[i];
				Identity identity = entityInstance.GetIdentity();
				if (identity.IsTemporary)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_TemporaryIdentityCannotBeUsedInOnlineModeForAssociations"));
				}
				if (dictionary.ContainsKey(identity))
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_DuplicateInput"));
				}
				dictionary.Add(identity, true);
				array[i] = identity.GetIdentifierValues();
				if (entity == null)
				{
					entity = entityInstance.Entity;
				}
				else if (entityInstance.Entity != entity)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_MultipleSources"));
				}
			}
			bool flag = false;
			foreach (IEntity entity2 in association.GetSources())
			{
				if (entity2 == entity)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_AssociatedIdEnumerator_MultipleSources"));
			}
			IMethod method = association.GetMethod();
			IMethodInternal methodInternal = method as IMethodInternal;
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			IIdentifierCollection identifiers = entity.GetIdentifiers();
			CheckAccessMethodInputParameter[] array2 = new CheckAccessMethodInputParameter[method.GetParameters().Count];
			bool flag2 = false;
			foreach (IParameter parameter in nonReturnParameters)
			{
				array2[(int)parameter.OrdinalNumber] = new CheckAccessMethodInputParameter(parameter, association, identifiers);
				array2[(int)parameter.OrdinalNumber].Initialize();
				if (array2[(int)parameter.OrdinalNumber].ExpectsIdentifierValues)
				{
					flag2 = true;
				}
			}
			if (!flag2)
			{
				throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BulkSpecificFinderNoIdParams"), new object[] { thisEntity.Name, thisEntity.Id }), typeof(IMethodInstance), ExceptionHelper.Instance);
			}
			object[] array3 = new object[method.GetParameters().Count];
			int num = 0;
			foreach (CheckAccessMethodInputParameter checkAccessMethodInputParameter in array2)
			{
				if (checkAccessMethodInputParameter != null)
				{
					if (checkAccessMethodInputParameter.ExpectsIdentifierValues)
					{
						num += checkAccessMethodInputParameter.SetIdentifierValues(array);
					}
					array3[(int)checkAccessMethodInputParameter.UnderlyingParameter.OrdinalNumber] = checkAccessMethodInputParameter.ParameterInstance;
				}
			}
			if (num % entity.GetIdentifierCount() != 0 || num == 0)
			{
				throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BadInputIdCount"), new object[] { association.Name }), typeof(IIdentifier), ExceptionHelper.Instance);
			}
			DataClassRuntime.ApplyFilters(array3, filters, method, nonReturnParameters);
			IAssociatedIdSetEnumerator associatedIdSetEnumerator = this.ExecuteInternal(thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), association, method, nonReturnParameters, ref array3, filters) as IAssociatedIdSetEnumerator;
			if (associatedIdSetEnumerator == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), new object[]
				{
					association,
					association.GetMethod().GetDataClass().Name,
					association.GetMethod().GetDataClass().Namespace,
					(associatedIdSetEnumerator != null) ? associatedIdSetEnumerator.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
					typeof(IEntityInstanceEnumerator).FullName,
					association.MethodInstanceType.ToString()
				}));
			}
			return associatedIdSetEnumerator;
		}

		// Token: 0x060208D3 RID: 133331 RVA: 0x00B4AB04 File Offset: 0x00B48D04
		public IEntityInstanceEnumerator FindAssociatedMultiple(IEntity thisEntity, IList<Microsoft.BusinessData.Runtime.EntityInstanceCollection> sourceEntityInstanceSets, IAssociation association, ILobSystemInstance lobSystemInstance)
		{
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			IFilterCollection filters = association.GetFilters();
			return this.FindAssociatedMultiple(thisEntity, sourceEntityInstanceSets, association, filters, lobSystemInstance, thisEntity.GetDefaultOperationMode());
		}

		// Token: 0x060208D4 RID: 133332 RVA: 0x00B4AB38 File Offset: 0x00B48D38
		public IEntityInstanceEnumerator FindAssociatedMultiple(IEntity thisEntity, IList<Microsoft.BusinessData.Runtime.EntityInstanceCollection> sourceEntityInstanceSets, IAssociation association, ILobSystemInstance lobSystemInstance, OperationMode mode)
		{
			IFilterCollection filters = association.GetFilters();
			return this.FindAssociatedMultiple(thisEntity, sourceEntityInstanceSets, association, filters, lobSystemInstance, mode);
		}

		// Token: 0x060208D5 RID: 133333 RVA: 0x00B4AB5C File Offset: 0x00B48D5C
		public IEntityInstanceEnumerator FindAssociatedMultiple(IEntity thisEntity, IList<Microsoft.BusinessData.Runtime.EntityInstanceCollection> sourceEntityInstanceSets, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode mode)
		{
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
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			if (association.MethodInstanceType != MethodInstanceType.BulkAssociationNavigator)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_IncorrectAssociationStereotype"), new object[]
				{
					"FindAssociatedMultiple",
					MethodInstanceType.BulkAssociationNavigator,
					association.MethodInstanceType
				}));
			}
			if (mode == null)
			{
				throw new ArgumentNullException("mode");
			}
			if (association.MethodInstanceType != MethodInstanceType.BulkAssociationNavigator)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_IncorrectAssociationStereotype"), new object[]
				{
					"FindAssociatedMultiple",
					MethodInstanceType.BulkAssociationNavigator,
					association.MethodInstanceType
				}));
			}
			if (mode.CacheUsage == CacheUsage.Online || this.OfflineController == null)
			{
				return this.FindAssociatedMultiple(thisEntity, sourceEntityInstanceSets, association, filterCollection, lobSystemInstance);
			}
			if (lobSystemInstance.GetLobSystem().Id != thisEntity.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
			}
			IView associationView = association.GetDestination().GetAssociationView(association);
			IList<IDictionary<Pair<AssociationInfo, IEntity>, Identity>> list = new List<IDictionary<Pair<AssociationInfo, IEntity>, Identity>>();
			foreach (Microsoft.BusinessData.Runtime.EntityInstanceCollection entityInstanceCollection in sourceEntityInstanceSets)
			{
				this.CommonInputValidationForAssociations(association, entityInstanceCollection);
				IDictionary<Pair<AssociationInfo, IEntity>, Identity> dictionary = new Dictionary<Pair<AssociationInfo, IEntity>, Identity>();
				foreach (IEntityInstance entityInstance in entityInstanceCollection)
				{
					dictionary.Add(new Pair<AssociationInfo, IEntity>(new AssociationInfo(association), entityInstance.Entity), entityInstance.GetIdentity());
				}
				foreach (IDictionary<Pair<AssociationInfo, IEntity>, Identity> dictionary2 in list)
				{
					bool flag = true;
					foreach (Pair<AssociationInfo, IEntity> pair in dictionary2.Keys)
					{
						if (dictionary2[pair] != dictionary[pair])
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
			bool flag2 = false;
			if (association.AssociationGroup != null)
			{
				flag2 = association.AssociationGroup.IsReverse(association);
			}
			IAssociationInternal associationInternal = association as IAssociationInternal;
			IEntityInstanceEnumerator entityInstanceEnumerator;
			if (associationInternal.AssociationType != AssociationTypeEnum.ToMany && ModelHelper.DoesStoreFK(association, sourceEntityInstanceSets[0][0].ViewDefinition))
			{
				IList<Identity> list2 = new List<Identity>(sourceEntityInstanceSets.Count);
				foreach (Microsoft.BusinessData.Runtime.EntityInstanceCollection entityInstanceCollection2 in sourceEntityInstanceSets)
				{
					if (entityInstanceCollection2 == null)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NullInput"));
					}
					if (entityInstanceCollection2.Count != 1)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs12"), new object[]
						{
							association.Name,
							association.GetSources().EntityCount,
							entityInstanceCollection2.Count
						}));
					}
					Identity identity = this.FindAndGetForeignKeyForDestination(entityInstanceCollection2[0], association, true);
					list2.Add(identity);
				}
				entityInstanceEnumerator = this.OfflineController.ReadMultiple(associationView, list2, lobSystemInstance, mode.AllowPartialData);
			}
			else
			{
				IView view = associationView;
				string relatedSpecificFinderName = associationView.RelatedSpecificFinderName;
				if (relatedSpecificFinderName != null)
				{
					view = association.GetDestination().GetSpecificFinderView(relatedSpecificFinderName);
				}
				if (ModelHelper.DoesStoreFK(association, view))
				{
					entityInstanceEnumerator = this.OfflineController.QueryAssociatedMultiple(associationView, list, ModelHelper.GetCacheFilters(associationView, filterCollection), lobSystemInstance, mode.AllowPartialData);
				}
				else
				{
					entityInstanceEnumerator = this.OfflineController.QueryAssociatedNonForeignKeyMultiple(associationView, list, ModelHelper.GetCacheFilters(associationView, filterCollection), lobSystemInstance, flag2, mode.AllowPartialData);
				}
			}
			IOfflineEntityInstanceEnumeratorInternal offlineEntityInstanceEnumeratorInternal = entityInstanceEnumerator as IOfflineEntityInstanceEnumeratorInternal;
			if (offlineEntityInstanceEnumeratorInternal != null)
			{
				offlineEntityInstanceEnumeratorInternal.SharedEntityState = new SharedEntityState(thisEntity, association, lobSystemInstance);
			}
			return entityInstanceEnumerator;
		}

		// Token: 0x060208D6 RID: 133334 RVA: 0x00B4B034 File Offset: 0x00B49234
		protected IEntityInstanceEnumerator FindAssociatedMultiple(IEntity thisEntity, IList<Microsoft.BusinessData.Runtime.EntityInstanceCollection> sourceEntityInstanceSets, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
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
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			IList<IEntity> list = new List<IEntity>();
			foreach (IEntity entity in association.GetSources())
			{
				list.Add(entity);
			}
			IList<IList<Identity>> list2 = new List<IList<Identity>>();
			if (sourceEntityInstanceSets.Count == 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NoInput"));
			}
			if (sourceEntityInstanceSets.Count > 0)
			{
				INamedPropertyDictionary properties = association.GetProperties();
				object obj;
				if (!properties.TryGetValue("Bulk Input Limit", out obj))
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
			foreach (Microsoft.BusinessData.Runtime.EntityInstanceCollection entityInstanceCollection in sourceEntityInstanceSets)
			{
				if (entityInstanceCollection == null)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_NullInput"));
				}
				if (entityInstanceCollection.Count != list.Count)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_BulkNavigatorIncorrectSources"));
				}
				Identity[] array = new Identity[list.Count];
				for (int i = 0; i < list.Count; i++)
				{
					foreach (IEntityInstance entityInstance in entityInstanceCollection)
					{
						if (entityInstance.Entity.Id == list[i].Id)
						{
							array[i] = entityInstance.GetIdentity();
							break;
						}
					}
					if (array[i] == null)
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BulkMethods_BulkNavigatorIncorrectSources"));
					}
				}
				foreach (IList<Identity> list3 in list2)
				{
					bool flag = true;
					for (int j = 0; j < list3.Count; j++)
					{
						if (array[j] != list3[j])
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
			return this.FindAssociatedMultiple(thisEntity, list, list2, association, filterCollection, lobSystemInstance);
		}

		// Token: 0x060208D7 RID: 133335 RVA: 0x00B4B488 File Offset: 0x00B49688
		protected IEntityInstanceEnumerator FindAssociatedMultiple(IEntity thisEntity, IList<IEntity> entities, IList<IList<Identity>> identitiesSet, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			if (association.GetDestination().Id != thisEntity.Id)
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
			return EntityInstanceEnumeratorFactory.CreateEntityInstanceEnumerator(thisEntity, association, filterCollection, lobSystemInstance, delegate(IEntity e, IMethodInstance mi, IFilterCollection fc, ILobSystemInstance lsi)
			{
				IMethodInternal methodInternal = mi.GetMethod() as IMethodInternal;
				IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
				object[] array = this.SetupBulkIdInputs(entities, identitiesSet, association);
				methodInternal.CreateDefaultParameterInstancesInternal(mi, nonReturnParameters);
				DataClassRuntime.ApplyFilters(array, fc, methodInternal, nonReturnParameters);
				object obj = this.ExecuteInternal(e, lsi, lsi.GetLobSystem(), mi, methodInternal, nonReturnParameters, ref array, fc);
				IEntityInstanceEnumerator entityInstanceEnumerator = obj as IEntityInstanceEnumerator;
				if (obj == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), new object[]
					{
						association,
						association.GetMethod().GetDataClass().Name,
						association.GetMethod().GetDataClass().Namespace,
						(obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
						typeof(IEntityInstanceEnumerator).FullName,
						association.MethodInstanceType.ToString()
					}));
				}
				return entityInstanceEnumerator;
			});
		}

		// Token: 0x060208D8 RID: 133336 RVA: 0x00B4B538 File Offset: 0x00B49738
		public Microsoft.BusinessData.Runtime.Subscription Subscribe(IEntity thisEntity, Microsoft.BusinessData.Runtime.EntityEventType eventType, Microsoft.BusinessData.Runtime.NotificationCallback callback, ILobSystemInstance lobSystemInstance)
		{
			IMethodInstance defaultSubscriberMethodInstance = EntityCommon.Instance.GetDefaultSubscriberMethodInstance(thisEntity);
			return this.Subscribe(thisEntity, eventType, callback, defaultSubscriberMethodInstance.Name, lobSystemInstance);
		}

		// Token: 0x060208D9 RID: 133337 RVA: 0x00B4B564 File Offset: 0x00B49764
		public Microsoft.BusinessData.Runtime.Subscription Subscribe(IEntity thisEntity, Microsoft.BusinessData.Runtime.EntityEventType eventType, Microsoft.BusinessData.Runtime.NotificationCallback callback, string subscriberName, ILobSystemInstance lobSystemInstance)
		{
			Dictionary<string, TypeDescriptorValueRepository> dictionary = null;
			return this.Subscribe(thisEntity, eventType, callback, dictionary, subscriberName, lobSystemInstance);
		}

		// Token: 0x060208DA RID: 133338 RVA: 0x00B4B584 File Offset: 0x00B49784
		public Microsoft.BusinessData.Runtime.Subscription Subscribe(IEntity thisEntity, Microsoft.BusinessData.Runtime.EntityEventType eventType, Microsoft.BusinessData.Runtime.NotificationCallback callback, string onBehalfOfUser, string subscriberName, ILobSystemInstance lobSystemInstance)
		{
			Dictionary<string, TypeDescriptorValueRepository> dictionary = new Dictionary<string, TypeDescriptorValueRepository>(2);
			dictionary["IsOnBehalfOfField"] = new BoolPropertyTypeDescriptorValueRepository(onBehalfOfUser);
			return this.Subscribe(thisEntity, eventType, callback, dictionary, subscriberName, lobSystemInstance);
		}

		// Token: 0x060208DB RID: 133339 RVA: 0x00B4B708 File Offset: 0x00B49908
		private Microsoft.BusinessData.Runtime.Subscription Subscribe(IEntity thisEntity, Microsoft.BusinessData.Runtime.EntityEventType eventType, Microsoft.BusinessData.Runtime.NotificationCallback callback, Dictionary<string, TypeDescriptorValueRepository> additionalTdSubstitutionValues, string subscriberName, ILobSystemInstance lobSystemInstance)
		{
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
			if (!Enum.IsDefined(typeof(Microsoft.BusinessData.Runtime.EntityEventType), eventType) || eventType == Microsoft.BusinessData.Runtime.EntityEventType.None)
			{
				throw new ArgumentOutOfRangeException("eventType");
			}
			return BusinessNotificationCallbackHelper.Subscribe(callback, thisEntity, lobSystemInstance, eventType, delegate(string deliveryAddress)
			{
				IMethodInstance methodInstance = thisEntity.GetMethodInstance(subscriberName, MethodInstanceType.EventSubscriber);
				IMethodInternal methodInternal = methodInstance.GetMethod() as IMethodInternal;
				IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
				object[] array = methodInternal.CreateDefaultParameterInstancesInternal(methodInstance, nonReturnParameters);
				Dictionary<string, TypeDescriptorValueRepository> dictionary = new Dictionary<string, TypeDescriptorValueRepository>();
				dictionary["IsDeliveryAddress"] = new BoolPropertyTypeDescriptorValueRepository(deliveryAddress);
				dictionary["IsEventType"] = new BoolPropertyTypeDescriptorValueRepository((int)eventType);
				if (additionalTdSubstitutionValues != null)
				{
					foreach (string text in additionalTdSubstitutionValues.Keys)
					{
						dictionary[text] = additionalTdSubstitutionValues[text];
					}
				}
				this.FillInFields(nonReturnParameters, dictionary, ref array);
				object obj = this.ExecuteInternal(thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstance, methodInternal, nonReturnParameters, ref array, methodInstance.GetFilters());
				SubscriptionIdTypeDescriptorValueRepository subscriptionIdTypeDescriptorValueRepository = new SubscriptionIdTypeDescriptorValueRepository(new Dictionary<string, object>(5));
				return this.ReadValue(methodInstance.GetReturnTypeDescriptor(), "SubscriptionIdName", subscriptionIdTypeDescriptorValueRepository, obj) as Dictionary<string, object>;
			});
		}

		// Token: 0x060208DC RID: 133340 RVA: 0x00B4B7D0 File Offset: 0x00B499D0
		public void Unsubscribe(IEntity thisEntity, Microsoft.BusinessData.Runtime.Subscription subscription, ILobSystemInstance lobSystemInstance)
		{
			IMethodInstance defaultUnsubscriberMethodInstance = EntityCommon.Instance.GetDefaultUnsubscriberMethodInstance(thisEntity);
			this.Unsubscribe(thisEntity, subscription, defaultUnsubscriberMethodInstance.Name, lobSystemInstance);
		}

		// Token: 0x060208DD RID: 133341 RVA: 0x00B4B7F8 File Offset: 0x00B499F8
		public void Unsubscribe(IEntity thisEntity, Microsoft.BusinessData.Runtime.Subscription subscription, string unsubscriberName, ILobSystemInstance lobSystemInstance)
		{
			Dictionary<string, TypeDescriptorValueRepository> dictionary = null;
			this.Unsubscribe(thisEntity, subscription, dictionary, unsubscriberName, lobSystemInstance);
		}

		// Token: 0x060208DE RID: 133342 RVA: 0x00B4B814 File Offset: 0x00B49A14
		public void Unsubscribe(IEntity thisEntity, Microsoft.BusinessData.Runtime.Subscription subscription, string onBehalfOfUser, string unsubscriberName, ILobSystemInstance lobSystemInstance)
		{
			Dictionary<string, TypeDescriptorValueRepository> dictionary = new Dictionary<string, TypeDescriptorValueRepository>(2);
			dictionary["IsOnBehalfOfField"] = new BoolPropertyTypeDescriptorValueRepository(onBehalfOfUser);
			this.Unsubscribe(thisEntity, subscription, dictionary, unsubscriberName, lobSystemInstance);
		}

		// Token: 0x060208DF RID: 133343 RVA: 0x00B4B954 File Offset: 0x00B49B54
		private void Unsubscribe(IEntity thisEntity, Microsoft.BusinessData.Runtime.Subscription subscription, Dictionary<string, TypeDescriptorValueRepository> additionalTdSubstitutionValues, string unsubscriberName, ILobSystemInstance lobSystemInstance)
		{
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
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			BusinessNotificationCallbackHelper.Unsubscribe(subscription, delegate
			{
				IMethodInstance methodInstance = thisEntity.GetMethodInstance(unsubscriberName, MethodInstanceType.EventUnsubscriber);
				IMethodInternal methodInternal = methodInstance.GetMethod() as IMethodInternal;
				IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
				object[] array = methodInternal.CreateDefaultParameterInstancesInternal(methodInstance, nonReturnParameters);
				Dictionary<string, TypeDescriptorValueRepository> dictionary = new Dictionary<string, TypeDescriptorValueRepository>(2);
				dictionary["SubscriptionIdName"] = new SubscriptionIdTypeDescriptorValueRepository(subscription.ID);
				if (additionalTdSubstitutionValues != null)
				{
					foreach (string text in additionalTdSubstitutionValues.Keys)
					{
						dictionary[text] = additionalTdSubstitutionValues[text];
					}
				}
				this.FillInFields(nonReturnParameters, dictionary, ref array);
				this.ExecuteInternal(thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstance, methodInternal, nonReturnParameters, ref array, methodInstance.GetFilters());
			});
		}

		// Token: 0x060208E0 RID: 133344 RVA: 0x00B4B9FC File Offset: 0x00B49BFC
		private void FillInFields(IParameterCollection inputParams, Dictionary<string, TypeDescriptorValueRepository> values, ref object[] args)
		{
			foreach (IParameter parameter in inputParams)
			{
				Dictionary<string, IList<TypeDescriptorPropertyValuePair>> matchingTypeDescriptors = this.GetMatchingTypeDescriptors(parameter, values.Keys);
				foreach (KeyValuePair<string, IList<TypeDescriptorPropertyValuePair>> keyValuePair in matchingTypeDescriptors)
				{
					foreach (TypeDescriptorPropertyValuePair typeDescriptorPropertyValuePair in keyValuePair.Value)
					{
						object valueForTypeDescriptor = values[keyValuePair.Key].GetValueForTypeDescriptor(typeDescriptorPropertyValuePair);
						ITypeReflector typeReflector = parameter.TypeReflector;
						ITypeDescriptor typeDescriptor = typeDescriptorPropertyValuePair.TypeDescriptor;
						EntityRuntime.SetValue(typeReflector, typeDescriptor, parameter.GetRootTypeDescriptor(), ref args[(int)parameter.OrdinalNumber], valueForTypeDescriptor);
					}
				}
			}
		}

		// Token: 0x060208E1 RID: 133345 RVA: 0x00B4BBD8 File Offset: 0x00B49DD8
		private Dictionary<string, IList<TypeDescriptorPropertyValuePair>> GetMatchingTypeDescriptors(IParameter parameter, ICollection<string> flags)
		{
			Dictionary<string, IList<TypeDescriptorPropertyValuePair>> matchingTypeDescriptors = new Dictionary<string, IList<TypeDescriptorPropertyValuePair>>();
			((ITypeDescriptorInternal)parameter.GetRootTypeDescriptor()).GetTypeDescriptorsRecursive(delegate(ITypeDescriptor candidate)
			{
				INamedPropertyDictionary properties = candidate.GetProperties();
				foreach (string text in flags)
				{
					object obj;
					if (properties.TryGetValue(text, out obj))
					{
						IList<TypeDescriptorPropertyValuePair> list;
						if (matchingTypeDescriptors.ContainsKey(text))
						{
							list = matchingTypeDescriptors[text];
						}
						else
						{
							list = new List<TypeDescriptorPropertyValuePair>(4);
						}
						TypeDescriptorPropertyValuePair typeDescriptorPropertyValuePair = new TypeDescriptorPropertyValuePair
						{
							TypeDescriptor = candidate,
							PropertyValue = obj
						};
						list.Add(typeDescriptorPropertyValuePair);
						matchingTypeDescriptors[text] = list;
						return true;
					}
				}
				return false;
			});
			return matchingTypeDescriptors;
		}

		// Token: 0x060208E2 RID: 133346 RVA: 0x00B4BC20 File Offset: 0x00B49E20
		private static void SetValue(ITypeReflector typeReflector, ITypeDescriptor td, ITypeDescriptor rootTd, ref object holder, object value)
		{
			if (td.Id == rootTd.Id)
			{
				holder = RuleInterpretingTypeReflector.SetParameterRootValue(td, value);
				return;
			}
			typeReflector.Set(td, rootTd, ref holder, value);
		}

		// Token: 0x060208E3 RID: 133347 RVA: 0x00B4BC48 File Offset: 0x00B49E48
		private static object GetValue(ITypeReflector typeReflector, ITypeDescriptor td, ITypeDescriptor rootTd, object value)
		{
			object obj;
			if (td.Id == rootTd.Id)
			{
				obj = RuleInterpretingTypeReflector.GetParameterRootValue(td, value);
			}
			else
			{
				obj = typeReflector.Get(td, rootTd, value);
			}
			return obj;
		}

		// Token: 0x060208E4 RID: 133348 RVA: 0x00B4BC7C File Offset: 0x00B49E7C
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
			Dictionary<string, IList<TypeDescriptorPropertyValuePair>> matchingTypeDescriptors = this.GetMatchingTypeDescriptors(parameter, new string[] { flag });
			if (matchingTypeDescriptors.Count <= 0)
			{
				return string.Empty;
			}
			IList<TypeDescriptorPropertyValuePair> list = matchingTypeDescriptors[flag];
			foreach (TypeDescriptorPropertyValuePair typeDescriptorPropertyValuePair in list)
			{
				ITypeReflector typeReflector = parameter.TypeReflector;
				object value = EntityRuntime.GetValue(typeReflector, typeDescriptorPropertyValuePair.TypeDescriptor, parameter.GetRootTypeDescriptor(), lobObject);
				valueProvider.CollectValueFromTypeDescriptor(typeDescriptorPropertyValuePair, value);
			}
			return valueProvider.Value;
		}

		// Token: 0x060208E5 RID: 133349 RVA: 0x00B4BD58 File Offset: 0x00B49F58
		internal object ExecuteInternal(IDataClass thisDataClass, ILobSystemInstance lobSystemInstance, ILobSystem lobSystem, IMethodInstance methodInstanceToExecute, IMethod methodToExecute, IParameterCollection nonReturnParameters, ref object[] overrideArgs, IFilterCollection filters)
		{
			IEntity entity = thisDataClass as IEntity;
			base.ExecuteInternal(entity, lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, nonReturnParameters, ref overrideArgs);
			DataClassRuntime.SetOutputFilters(filters, overrideArgs);
			BcsUsage bcsUsage = new BcsUsage("BCSRequest", lobSystem.SystemType.ToString(), methodInstanceToExecute.MethodInstanceType.ToString(), lobSystem.Id.ToString(), entity.Id.ToString(), 0, "", "");
			SPSimpleUsageEventLog.WriteLog(bcsUsage);
			if (!methodInstanceToExecute.HasReturnTypeDescriptor)
			{
				return null;
			}
			ITypeDescriptor returnTypeDescriptor = methodInstanceToExecute.GetReturnTypeDescriptor();
			IParameter parameter = returnTypeDescriptor.GetParameter();
			IAssociation association = methodInstanceToExecute as IAssociation;
			IEntity entity2;
			if (association == null)
			{
				entity2 = (IEntity)methodToExecute.GetDataClass();
			}
			else
			{
				entity2 = association.GetDestination();
				if (methodInstanceToExecute.MethodInstanceType == MethodInstanceType.AssociationNavigator && !association.GetReturnTypeDescriptor().IsCollection)
				{
					return this.WrapAsForeignKeyAssociation(association, entity, parameter, returnTypeDescriptor, overrideArgs[(int)parameter.OrdinalNumber], entity2, lobSystemInstance);
				}
			}
			ISystemUtility systemUtility = DataClassRuntime.Instance.GetSystemUtility(entity2.GetLobSystem());
			object obj = overrideArgs[(int)parameter.OrdinalNumber];
			if (methodInstanceToExecute.MethodInstanceType == MethodInstanceType.BulkAssociatedIdEnumerator)
			{
				obj = this.WrapAsAssociatedIdEnumerator(methodInstanceToExecute, entity, parameter, returnTypeDescriptor, overrideArgs[(int)parameter.OrdinalNumber], systemUtility);
			}
			else if (methodInstanceToExecute.MethodInstanceType == MethodInstanceType.EventUnsubscriber)
			{
				obj = null;
			}
			else if (methodInstanceToExecute.MethodInstanceType != MethodInstanceType.Scalar && methodInstanceToExecute.MethodInstanceType != MethodInstanceType.Creator && methodInstanceToExecute.MethodInstanceType != MethodInstanceType.BinarySecurityDescriptorAccessor && methodInstanceToExecute.MethodInstanceType != MethodInstanceType.EventSubscriber)
			{
				obj = this.WrapAsEntities(methodInstanceToExecute, entity, parameter, returnTypeDescriptor, overrideArgs[(int)parameter.OrdinalNumber], entity2, systemUtility, lobSystemInstance);
			}
			else
			{
				obj = this.ExtractTargetAndTouchOuterStreams(entity, parameter, parameter.GetRootTypeDescriptor(), overrideArgs[(int)parameter.OrdinalNumber], returnTypeDescriptor, parameter.GetRootTypeDescriptor(), 0U);
			}
			return obj;
		}

		// Token: 0x060208E6 RID: 133350 RVA: 0x00B4BF1C File Offset: 0x00B4A11C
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
			IAssociation association = methodInstance as IAssociation;
			ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
			object obj = this.ExtractTargetAndTouchOuterStreams(thisEntity, parameter, rootTypeDescriptor, correspondingAdapterObject, entityInstanceRootTypeDescriptor, rootTypeDescriptor, 0U);
			if (entityInstanceRootTypeDescriptor.IsCollection && obj != null)
			{
				PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
				permissionSet.Assert();
				try
				{
					try
					{
						obj = dataSystemUtility.CreateEntityInstanceDataEnumerator(obj, null);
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

		// Token: 0x060208E7 RID: 133351 RVA: 0x00B4BFC8 File Offset: 0x00B4A1C8
		protected object WrapAsEntities(IMethodInstance methodInstance, IEntity thisEntity, IParameter parameter, ITypeDescriptor entityInstanceRootTypeDescriptor, object correspondingAdapterObject, IEntity targetEntity, ISystemUtility dataSystemUtility, ILobSystemInstance lobSystemInstance)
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
			if (targetEntity == null)
			{
				throw new ArgumentNullException("targetEntity");
			}
			ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
			object obj = this.ExtractTargetAndTouchOuterStreams(thisEntity, parameter, rootTypeDescriptor, correspondingAdapterObject, entityInstanceRootTypeDescriptor, rootTypeDescriptor, 0U);
			if (entityInstanceRootTypeDescriptor.IsCollection)
			{
				ITypeDescriptorCollection childTypeDescriptors = entityInstanceRootTypeDescriptor.GetChildTypeDescriptors();
				if (childTypeDescriptors.Count != 1)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IsCollectionHasMultipleChildren"), new object[] { entityInstanceRootTypeDescriptor.Name, entityInstanceRootTypeDescriptor.Id, parameter.Name, parameter.Id }), entityInstanceRootTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
				}
				SharedEntityState sharedEntityState = new SharedEntityState(targetEntity, methodInstance, lobSystemInstance);
				IEnumerator enumerator = null;
				PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
				permissionSet.Assert();
				try
				{
					try
					{
						enumerator = ((obj == null) ? null : dataSystemUtility.CreateEntityInstanceDataEnumerator(obj, sharedEntityState));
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
				return new EntityInstanceEnumeratorBase(enumerator, sharedEntityState);
			}
			else
			{
				if (obj == null)
				{
					throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull"), new object[0]));
				}
				IEntityInstance entityInstance = null;
				try
				{
					entityInstance = new AbstractEntityInstance(methodInstance, obj, lobSystemInstance);
				}
				catch (TargetInvocationException ex)
				{
					if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Error while invoking the Individual constructor for the EntityInstance: ", new object[0]);
						Exception ex2 = ex;
						int num = 1;
						while (ex2 != null)
						{
							PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ", new object[0]);
							PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString(), new object[0]);
							ex2 = ex2.InnerException;
							num++;
						}
					}
					throw ex.InnerException;
				}
				return entityInstance;
			}
		}

		// Token: 0x060208E8 RID: 133352 RVA: 0x00B4C1E0 File Offset: 0x00B4A3E0
		protected virtual object WrapAsForeignKeyAssociation(IAssociation association, IEntity thisEntity, IParameter parameter, ITypeDescriptor entityInstanceRootTypeDescriptor, object correspondingAdapterObject, IEntity targetEntity, ILobSystemInstance lobSystemInstance)
		{
			ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
			object obj = this.ExtractTargetAndTouchOuterStreams(thisEntity, parameter, rootTypeDescriptor, correspondingAdapterObject, entityInstanceRootTypeDescriptor, rootTypeDescriptor, 0U);
			IEnumerator enumerator = ((obj == null) ? null : new object[] { obj }.GetEnumerator());
			return new EntityInstanceEnumeratorBase(enumerator, new SharedEntityState(targetEntity, association, lobSystemInstance));
		}

		// Token: 0x060208E9 RID: 133353 RVA: 0x00B4C234 File Offset: 0x00B4A434
		public byte[] GetSecurityDescriptor(IEntity @this, Identity entityInstanceIdentity, ILobSystemInstance lobSystemInstance)
		{
			if (entityInstanceIdentity == null)
			{
				throw new ArgumentNullException("entityInstanceIdentity");
			}
			if (entityInstanceIdentity.IsTemporary)
			{
				ULS.SendTraceTag(2471683U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Temporary identities are only valid in Online mode, and specifically on the machine they are created on. Please specify the operation mode explicitly as Cached or Offline.");
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TemporaryIdentifierNotValid"));
			}
			IIdentifierCollection identifiers = @this.GetIdentifiers();
			object[] identifierValues = entityInstanceIdentity.GetIdentifierValues();
			if (identifierValues.Length != identifiers.Count)
			{
				ULS.SendTraceTag(2471684U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Please provide values for all the Identifiers defined for the Entity.");
				throw new ArgumentOutOfRangeException("subIdentifierValues", Resources.ResourceManager.GetString("ApplicationRegistry_MismatchIdentifierAndValueCount"));
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			if (lobSystemInstance.GetLobSystem().Id != @this.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
			}
			if (identifierValues.Length == 0 && @this.GetIdentifierCount() == 0)
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs6"), @this, "Identifiers", ExceptionHelper.Instance);
			}
			INamedMethodInstanceDictionary methodInstances = @this.GetMethodInstances(MethodInstanceType.BinarySecurityDescriptorAccessor);
			if (methodInstances.Count == 0)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[]
				{
					MethodInstanceType.BinarySecurityDescriptorAccessor.ToString(),
					@this.Name,
					@this.Namespace
				}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[]
				{
					"MethodInstanceType",
					MethodInstanceType.BinarySecurityDescriptorAccessor.ToString()
				}), ExceptionHelper.Instance);
			}
			IMethodInstance value = methodInstances[0].Value;
			IMethod method = value.GetMethod();
			IMethodInternal methodInternal = method as IMethodInternal;
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			object[] array = methodInternal.CreateDefaultParameterInstancesInternal(value, nonReturnParameters);
			IdentifierProvider identifierProvider = new IdentifierProvider(array, nonReturnParameters);
			CompositeIdentifier primaryIdentifier = identifierProvider.GetPrimaryIdentifier();
			primaryIdentifier.SetIdentity(entityInstanceIdentity);
			object obj = this.ExecuteInternal(@this, lobSystemInstance, lobSystemInstance.GetLobSystem(), value, method, nonReturnParameters, ref array, value.GetFilters());
			byte[] array2 = obj as byte[];
			if (array2 != null)
			{
				return array2;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs18"), new object[]
			{
				value,
				value.GetMethod().GetDataClass().Name,
				value.GetMethod().GetDataClass().Namespace,
				(obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
				"byte[]",
				value.MethodInstanceType.ToString()
			}));
		}

		// Token: 0x060208EA RID: 133354 RVA: 0x00B4C50C File Offset: 0x00B4A70C
		public long[] CheckAccess(IEntity thisEntity, Identity[] identityArray, ILobSystemInstance lobSystemInstance)
		{
			if (identityArray == null)
			{
				throw new ArgumentNullException("identityArray");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (lobSystemInstance.GetLobSystem().Id != thisEntity.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
			}
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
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
			CheckAccessMethodInputParameter[] array2 = new CheckAccessMethodInputParameter[method.GetParameters().Count];
			CheckAccessMethodInputParameter checkAccessMethodInputParameter = null;
			foreach (IParameter parameter in nonReturnParameters)
			{
				array2[(int)parameter.OrdinalNumber] = new CheckAccessMethodInputParameter(parameter, defaultAccessCheckerMethodInstance, identifiers);
				array2[(int)parameter.OrdinalNumber].Initialize();
				if (array2[(int)parameter.OrdinalNumber].ExpectsIdentifierValues)
				{
					checkAccessMethodInputParameter = array2[(int)parameter.OrdinalNumber];
				}
			}
			if (checkAccessMethodInputParameter == null)
			{
				throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CheckAccessNoIdParams"), new object[] { thisEntity.Name, thisEntity.Id }), typeof(IMethodInstance), ExceptionHelper.Instance);
			}
			ITypeDescriptor returnTypeDescriptor = defaultAccessCheckerMethodInstance.GetReturnTypeDescriptor();
			if (returnTypeDescriptor.IsCollection)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CheckAccessReturnTDNonCollection"), new object[] { returnTypeDescriptor.Name, returnTypeDescriptor.Id }), returnTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
			}
			ITypeDescriptor typeDescriptor = (returnTypeDescriptor.IsRoot() ? null : returnTypeDescriptor.GetParentTypeDescriptor());
			IParameter parameter2 = returnTypeDescriptor.GetParameter();
			while (typeDescriptor != null && !typeDescriptor.IsCollection)
			{
				typeDescriptor = (typeDescriptor.IsRoot() ? null : typeDescriptor.GetParentTypeDescriptor());
			}
			ISystemUtility systemUtility = DataClassRuntime.Instance.GetSystemUtility(thisEntity.GetLobSystem());
			if (checkAccessMethodInputParameter.ExpectsMultipleIdentifierValues)
			{
				return this.ExecuteCheckAccessBatch(thisEntity, array, returnTypeDescriptor, typeDescriptor, parameter2, array2, defaultAccessCheckerMethodInstance, method, nonReturnParameters, systemUtility, lobSystemInstance, identifiers.Count);
			}
			return this.ExecuteCheckAccessMultithreaded(thisEntity, array, returnTypeDescriptor, typeDescriptor, parameter2, array2, defaultAccessCheckerMethodInstance, method, nonReturnParameters, systemUtility, lobSystemInstance, identifiers.Count);
		}

		// Token: 0x060208EB RID: 133355 RVA: 0x00B4C7A8 File Offset: 0x00B4A9A8
		protected object ExtractTargetAndTouchOuterStreams(IEntity thisEntity, IParameter parameter, ITypeDescriptor nodeParentTypeDescriptor, object nodeAdapterObject, ITypeDescriptor targetTypeDescriptor, ITypeDescriptor node, uint recursionLevel)
		{
			if (recursionLevel > 20U)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs22"), new object[] { node.Id, 20U }), node, "ParentTypeDescriptorId", ExceptionHelper.Instance);
			}
			if (nodeAdapterObject == null)
			{
				return null;
			}
			ITypeReflector typeReflector = parameter.TypeReflector;
			RuleInterpretingTypeReflector ruleInterpretingTypeReflector = typeReflector as RuleInterpretingTypeReflector;
			if (ruleInterpretingTypeReflector != null)
			{
				nodeAdapterObject = ruleInterpretingTypeReflector.ConvertToFrontEnd(nodeParentTypeDescriptor, nodeAdapterObject);
			}
			nodeAdapterObject = parameter.TypeReflector.Get(node, nodeParentTypeDescriptor, nodeAdapterObject);
			if (node.Id == targetTypeDescriptor.Id)
			{
				return nodeAdapterObject;
			}
			object obj = null;
			if (!node.IsLeaf())
			{
				foreach (ITypeDescriptor typeDescriptor in node.GetChildTypeDescriptors())
				{
					object obj2 = this.ExtractTargetAndTouchOuterStreams(thisEntity, parameter, node, nodeAdapterObject, targetTypeDescriptor, typeDescriptor, recursionLevel + 1U);
					if (obj2 != null)
					{
						obj = obj2;
					}
				}
			}
			return obj;
		}

		// Token: 0x060208EC RID: 133356 RVA: 0x00B4C8BC File Offset: 0x00B4AABC
		internal long[] ExecuteCheckAccessBatch(IEntity thisEntity, object[] subIdentifierArrayArray, ITypeDescriptor returnTypeDescriptor, ITypeDescriptor returnCollectionTypeDescriptor, IParameter returnParameter, CheckAccessMethodInputParameter[] inputParameterDefinitions, IMethodInstance checkAccessMethodInstance, IMethod checkAccessMethod, IParameterCollection nonReturnParameters, ISystemUtility dataSystemUtility, ILobSystemInstance lobSystemInstance, int entityIdentifierCount)
		{
			if (returnCollectionTypeDescriptor == null)
			{
				ULS.SendTraceTag(2471685U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Must have a collection in the return parameter.");
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_NonCollectionReturnParamError"));
			}
			object[] array = new object[checkAccessMethod.GetParameters().Count];
			int num = 0;
			foreach (CheckAccessMethodInputParameter checkAccessMethodInputParameter in inputParameterDefinitions)
			{
				if (checkAccessMethodInputParameter != null)
				{
					if (checkAccessMethodInputParameter.ExpectsIdentifierValues)
					{
						num += checkAccessMethodInputParameter.SetIdentifierValues(subIdentifierArrayArray);
					}
					array[(int)checkAccessMethodInputParameter.UnderlyingParameter.OrdinalNumber] = checkAccessMethodInputParameter.ParameterInstance;
				}
			}
			if (num % entityIdentifierCount != 0 || num == 0)
			{
				throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BadInputIdCount"), new object[] { checkAccessMethodInstance.Name }), typeof(IIdentifier), ExceptionHelper.Instance);
			}
			base.ExecuteInternal(thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), checkAccessMethodInstance, checkAccessMethod, nonReturnParameters, ref array);
			if (array[(int)returnParameter.OrdinalNumber] == null)
			{
				throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull"), new object[0]));
			}
			object obj = this.ExtractTargetAndTouchOuterStreams(thisEntity, returnParameter, returnParameter.GetRootTypeDescriptor(), array[(int)returnParameter.OrdinalNumber], returnCollectionTypeDescriptor, returnParameter.GetRootTypeDescriptor(), 0U);
			if (obj == null)
			{
				throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull"), new object[0]));
			}
			ITypeDescriptorCollection childTypeDescriptors = returnCollectionTypeDescriptor.GetChildTypeDescriptors();
			if (childTypeDescriptors.Count != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IsCollectionHasMultipleChildren"), new object[] { returnCollectionTypeDescriptor.Name, returnCollectionTypeDescriptor.Id, returnParameter.Name, returnParameter.Id }), returnCollectionTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
			}
			ITypeDescriptor typeDescriptor = childTypeDescriptors[0];
			SharedEntityState sharedEntityState = new SharedEntityState(thisEntity, checkAccessMethodInstance, lobSystemInstance);
			IEnumerator enumerator = null;
			PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
			permissionSet.Assert();
			try
			{
				try
				{
					enumerator = dataSystemUtility.CreateEntityInstanceDataEnumerator(obj, sharedEntityState);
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
				throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull"), new object[0]));
			}
			IEntityInstanceEnumerator entityInstanceEnumerator = new EntityInstanceEnumeratorBase(enumerator, sharedEntityState);
			long[] array3;
			try
			{
				int num2 = 0;
				long[] array2 = new long[subIdentifierArrayArray.Length];
				while (entityInstanceEnumerator.MoveNext())
				{
					IEntityInstance entityInstance = entityInstanceEnumerator.Current;
					object adapterObject = entityInstance.AdapterObject;
					object obj2 = returnParameter.TypeReflector.Get(returnTypeDescriptor, typeDescriptor, adapterObject);
					array2[num2++] = Convert.ToInt64(obj2, CultureInfo.InvariantCulture);
				}
				if (num2 != subIdentifierArrayArray.Length)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CheckAccessInaccurateRightsCountReturned"), new object[]
					{
						num2,
						subIdentifierArrayArray.Length,
						checkAccessMethod.GetDataClass().Name,
						checkAccessMethod.GetDataClass().Id
					}));
				}
				array3 = array2;
			}
			finally
			{
				entityInstanceEnumerator.Close();
			}
			return array3;
		}

		// Token: 0x060208ED RID: 133357 RVA: 0x00B4CC18 File Offset: 0x00B4AE18
		internal long[] ExecuteCheckAccessMultithreaded(IEntity thisEntity, object[] subIdentifierArrayArray, ITypeDescriptor returnTypeDescriptor, ITypeDescriptor returnCollectionTypeDescriptor, IParameter returnParameter, CheckAccessMethodInputParameter[] inputParameterDefinitions, IMethodInstance checkAccessMethodInstance, IMethod checkAccessMethod, IParameterCollection nonReturnParameters, ISystemUtility dataSystemUtility, ILobSystemInstance lobSystemInstance, int entityIdentifierCount)
		{
			int num = 15;
			long[] array = new long[subIdentifierArrayArray.Length];
			for (int i = 0; i < subIdentifierArrayArray.Length; i += num)
			{
				IList<CheckAccessExecutionContext> list = new List<CheckAccessExecutionContext>(num);
				int num2 = i;
				while (num2 < i + num && num2 < subIdentifierArrayArray.Length)
				{
					object[] array2 = new object[inputParameterDefinitions.Length];
					int num3 = 0;
					foreach (CheckAccessMethodInputParameter checkAccessMethodInputParameter in inputParameterDefinitions)
					{
						if (checkAccessMethodInputParameter != null)
						{
							if (checkAccessMethodInputParameter.ExpectsIdentifierValues)
							{
								num3 += checkAccessMethodInputParameter.SetIdentifierValues(new object[] { subIdentifierArrayArray[num2] });
							}
							array2[(int)checkAccessMethodInputParameter.UnderlyingParameter.OrdinalNumber] = checkAccessMethodInputParameter.ParameterInstance;
						}
					}
					if (num3 % entityIdentifierCount != 0 || num3 == 0)
					{
						throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BadInputIdCount"), new object[] { checkAccessMethodInstance.Name }), typeof(IIdentifier), ExceptionHelper.Instance);
					}
					CheckAccessExecutionContext checkAccessExecutionContext = new CheckAccessExecutionContext();
					list.Add(checkAccessExecutionContext);
					checkAccessExecutionContext.thisEntity = thisEntity;
					checkAccessExecutionContext.index = num2;
					checkAccessExecutionContext.defaultParameterInstances = array2;
					checkAccessExecutionContext.lobSystemInstance = lobSystemInstance;
					checkAccessExecutionContext.checkAccessMethodInstance = checkAccessMethodInstance;
					checkAccessExecutionContext.checkAccessMethod = checkAccessMethod;
					checkAccessExecutionContext.nonReturnParameters = nonReturnParameters;
					checkAccessExecutionContext.returnTypeDescriptor = returnTypeDescriptor;
					checkAccessExecutionContext.returnCollectionTypeDescriptor = returnCollectionTypeDescriptor;
					checkAccessExecutionContext.returnParameter = returnParameter;
					checkAccessExecutionContext.dataSystemUtility = dataSystemUtility;
					checkAccessExecutionContext.signal = new AutoResetEvent(false);
					checkAccessExecutionContext.operationContext = this.GetOperationContext();
					if (SPSecurity.AuthenticationMode == AuthenticationMode.Windows)
					{
						SPThreadPool.QueueServiceRequestWorkItem(new WaitCallback(this.ExecuteCheckAccessWorker), checkAccessExecutionContext);
					}
					else
					{
						SPThreadPool.QueueUserWorkItemWithUserToken(new WaitCallback(this.ExecuteCheckAccessWorker), checkAccessExecutionContext, SPControl.GetContextSite(HttpContext.Current).UserToken);
					}
					num2++;
				}
				int num4 = i;
				while (num4 < i + num && num4 < subIdentifierArrayArray.Length)
				{
					try
					{
						list[num4 - i].signal.WaitOne();
					}
					finally
					{
						list[num4 - i].signal.Close();
					}
					array[list[num4 - i].index] = list[num4 - i].effectiveRights;
					num4++;
				}
			}
			return array;
		}

		// Token: 0x060208EE RID: 133358 RVA: 0x00B4CE68 File Offset: 0x00B4B068
		internal void ExecuteCheckAccessWorker(object executionContext)
		{
			CheckAccessExecutionContext checkAccessExecutionContext = executionContext as CheckAccessExecutionContext;
			OperationContext operationContext = this.GetOperationContext();
			this.SetOperationContext(checkAccessExecutionContext.operationContext);
			try
			{
				IEntity thisEntity = checkAccessExecutionContext.thisEntity;
				object[] defaultParameterInstances = checkAccessExecutionContext.defaultParameterInstances;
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
					base.ExecuteInternal(thisEntity, lobSystemInstance, lobSystemInstance.GetLobSystem(), checkAccessMethodInstance, checkAccessMethod, nonReturnParameters, ref defaultParameterInstances);
					if (defaultParameterInstances[(int)returnParameter.OrdinalNumber] == null)
					{
						throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull"), new object[0]));
					}
					if (returnCollectionTypeDescriptor != null)
					{
						object obj = this.ExtractTargetAndTouchOuterStreams(thisEntity, returnParameter, returnParameter.GetRootTypeDescriptor(), defaultParameterInstances[(int)returnParameter.OrdinalNumber], returnCollectionTypeDescriptor, returnParameter.GetRootTypeDescriptor(), 0U);
						if (obj == null)
						{
							throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull"), new object[0]));
						}
						ITypeDescriptorCollection childTypeDescriptors = returnCollectionTypeDescriptor.GetChildTypeDescriptors();
						if (childTypeDescriptors.Count != 1)
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IsCollectionHasMultipleChildren"), new object[] { returnCollectionTypeDescriptor.Name, returnCollectionTypeDescriptor.Id, returnParameter.Name, returnParameter.Id }), returnCollectionTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
						}
						ITypeDescriptor typeDescriptor = childTypeDescriptors[0];
						SharedEntityState sharedEntityState = new SharedEntityState(thisEntity, checkAccessMethodInstance, lobSystemInstance);
						IEnumerator enumerator = null;
						PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
						permissionSet.Assert();
						try
						{
							try
							{
								enumerator = dataSystemUtility.CreateEntityInstanceDataEnumerator(obj, sharedEntityState);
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
							throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull"), new object[0]));
						}
						IEntityInstanceEnumerator entityInstanceEnumerator = new EntityInstanceEnumeratorBase(enumerator, sharedEntityState);
						try
						{
							if (!entityInstanceEnumerator.MoveNext())
							{
								throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CheckAccessInaccurateRightsCountReturned"), new object[]
								{
									0,
									1,
									checkAccessMethod.GetDataClass().Name,
									checkAccessMethod.GetDataClass().Id
								}));
							}
							object adapterObject = entityInstanceEnumerator.Current.AdapterObject;
							if (entityInstanceEnumerator.MoveNext())
							{
								throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CheckAccessInaccurateRightsCountReturned"), new object[]
								{
									1,
									">1",
									checkAccessMethod.GetDataClass().Name,
									checkAccessMethod.GetDataClass().Id
								}));
							}
							object obj2 = returnParameter.TypeReflector.Get(returnTypeDescriptor, typeDescriptor, adapterObject);
							checkAccessExecutionContext.effectiveRights = Convert.ToInt64(obj2, CultureInfo.InvariantCulture);
							goto IL_036D;
						}
						finally
						{
							entityInstanceEnumerator.Close();
						}
					}
					object obj3 = this.ExtractTargetAndTouchOuterStreams(thisEntity, returnParameter, returnParameter.GetRootTypeDescriptor(), defaultParameterInstances[(int)returnParameter.OrdinalNumber], returnTypeDescriptor, returnParameter.GetRootTypeDescriptor(), 0U);
					if (obj3 == null)
					{
						throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull"), new object[0]));
					}
					checkAccessExecutionContext.effectiveRights = Convert.ToInt64(obj3, CultureInfo.InvariantCulture);
					IL_036D:;
				}
				catch (Exception ex)
				{
					if (PortalLog.ShouldLog(PortalLogLevel.Critical))
					{
						PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "An error occurred in an Access Check Worker thread: " + ex.ToString(), new object[0]);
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
				this.SetOperationContext(operationContext);
			}
		}

		// Token: 0x1700A603 RID: 42499
		// (get) Token: 0x060208EF RID: 133359 RVA: 0x00B4D2C8 File Offset: 0x00B4B4C8
		// (set) Token: 0x060208F0 RID: 133360 RVA: 0x00B4D2D0 File Offset: 0x00B4B4D0
		public IOfflineController OfflineController
		{
			get
			{
				return this.offlineController;
			}
			internal set
			{
				this.offlineController = value;
			}
		}

		// Token: 0x060208F1 RID: 133361 RVA: 0x00B4D2DC File Offset: 0x00B4B4DC
		public IEntityInstance FindSpecific(IEntity thisEntity, Identity entityInstanceIdentity, string specificFinderName, ILobSystemInstance lobSystemInstance, OperationMode mode, bool readNow)
		{
			if (readNow)
			{
				return this.FindSpecific(thisEntity, entityInstanceIdentity, specificFinderName, lobSystemInstance, mode);
			}
			CacheUsage cacheUsage = mode.CacheUsage;
			if (cacheUsage == CacheUsage.Default)
			{
				cacheUsage = thisEntity.GetDefaultOperationMode().CacheUsage;
			}
			if (this.OfflineController == null)
			{
				cacheUsage = CacheUsage.Online;
			}
			OperationMode operationMode = new OperationMode(cacheUsage, mode.Freshness, mode.AllowPartialData, mode.DoNotDetectConflicts);
			if (cacheUsage == CacheUsage.Online)
			{
				return new ReadOnAccessEntityInstance(thisEntity, entityInstanceIdentity, specificFinderName, lobSystemInstance, operationMode);
			}
			return new ReadOnAccessOfflineEntityInstance(thisEntity, entityInstanceIdentity, specificFinderName, lobSystemInstance, operationMode);
		}

		// Token: 0x060208F2 RID: 133362 RVA: 0x00B4D354 File Offset: 0x00B4B554
		public IEntityInstance FindSpecific(IEntity thisEntity, Identity entityInstanceIdentity, string specificFinderName, ILobSystemInstance lobSystemInstance, OperationMode mode)
		{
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
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			CacheUsage cacheUsage;
			if (mode.CacheUsage == CacheUsage.Default)
			{
				cacheUsage = thisEntity.GetDefaultOperationMode().CacheUsage;
			}
			else
			{
				cacheUsage = mode.CacheUsage;
			}
			IEntityInstance entityInstance;
			if (mode.CacheUsage == CacheUsage.Online || this.OfflineController == null)
			{
				entityInstance = this.FindSpecific(thisEntity, entityInstanceIdentity, specificFinderName, lobSystemInstance);
			}
			else
			{
				if (lobSystemInstance.GetLobSystem().Id != thisEntity.GetLobSystem().Id)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
				}
				IView specificFinderView = thisEntity.GetSpecificFinderView(specificFinderName);
				AuthoritativeDataStatus authoritativeDataStatus = AuthoritativeDataStatus.Invalid;
				IOfflineEntityInstance offlineEntityInstance = null;
				bool flag = false;
				try
				{
					DateTime dateTime;
					offlineEntityInstance = this.OfflineController.Read(specificFinderView, entityInstanceIdentity, lobSystemInstance, out dateTime, out authoritativeDataStatus);
					if (cacheUsage == CacheUsage.Cached && offlineEntityInstance.IsAuthoritative && DateTime.UtcNow - dateTime > mode.Freshness)
					{
						flag = true;
					}
				}
				catch (ObjectNotFoundException)
				{
					if (cacheUsage == CacheUsage.Offline || entityInstanceIdentity.IsTemporary)
					{
						throw;
					}
					flag = true;
				}
				if (offlineEntityInstance != null)
				{
					if (offlineEntityInstance.SynchronizationStatus == SynchronizationStatus.RefreshNeeded && authoritativeDataStatus == AuthoritativeDataStatus.Invalid)
					{
						if (!mode.AllowPartialData)
						{
							throw new ObjectNotFoundException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityInstanceNotFound"));
						}
						flag = cacheUsage == CacheUsage.Cached;
					}
					else if (offlineEntityInstance.SynchronizationStatus == SynchronizationStatus.PendingDelete && !mode.AllowPartialData)
					{
						throw new ObjectDeletedException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityInstanceIsDeleted"));
					}
				}
				if (flag)
				{
					IEntityInstance entityInstance2 = this.FindSpecific(thisEntity, entityInstanceIdentity, specificFinderName, lobSystemInstance);
					this.offlineController.UpdateAuthoritative(specificFinderView, entityInstanceIdentity, lobSystemInstance.Name, ModelHelper.GetCacheFields(entityInstance2, this.OfflineController.GetFieldNames(specificFinderView)), ModelHelper.GetCacheAssociations(entityInstance2), DateTime.MaxValue.ToUniversalTime(), AuthoritativeDataStatus.Fresh, entityInstance2.CalculateHashCode());
					DateTime dateTime;
					offlineEntityInstance = this.OfflineController.Read(specificFinderView, entityInstanceIdentity, lobSystemInstance, out dateTime, out authoritativeDataStatus);
				}
				entityInstance = offlineEntityInstance;
			}
			entityInstance.InstanceOperationMode.DoNotDetectConflicts = mode.DoNotDetectConflicts;
			return entityInstance;
		}

		// Token: 0x060208F3 RID: 133363 RVA: 0x00B4D578 File Offset: 0x00B4B778
		public IEntityInstanceEnumerator FindFiltered(IEntity thisEntity, IFilterCollection filterCollection, string finderName, ILobSystemInstance lobSystemInstance, OperationMode mode)
		{
			if (mode == null)
			{
				throw new ArgumentNullException("operationMode");
			}
			CacheUsage cacheUsage;
			if (mode.CacheUsage == CacheUsage.Default)
			{
				cacheUsage = thisEntity.GetDefaultOperationMode().CacheUsage;
			}
			else
			{
				cacheUsage = mode.CacheUsage;
			}
			if (cacheUsage == CacheUsage.Online || this.OfflineController == null)
			{
				return this.FindFiltered(thisEntity, filterCollection, finderName, lobSystemInstance);
			}
			if (lobSystemInstance.GetLobSystem().Id != thisEntity.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
			}
			IView view = thisEntity.GetFinderView(finderName);
			string relatedSpecificFinderName = view.RelatedSpecificFinderName;
			if (!string.IsNullOrEmpty(relatedSpecificFinderName))
			{
				view = thisEntity.GetSpecificFinderView(relatedSpecificFinderName);
			}
			IEntityInstanceEnumerator entityInstanceEnumerator = this.OfflineController.Query(view, ModelHelper.GetCacheFilters(view, filterCollection), lobSystemInstance, mode.AllowPartialData);
			IOfflineEntityInstanceEnumeratorInternal offlineEntityInstanceEnumeratorInternal = entityInstanceEnumerator as IOfflineEntityInstanceEnumeratorInternal;
			if (offlineEntityInstanceEnumeratorInternal != null)
			{
				offlineEntityInstanceEnumeratorInternal.SharedEntityState = new SharedEntityState(thisEntity, thisEntity.GetMethodInstance(finderName, MethodInstanceType.Finder), lobSystemInstance);
			}
			return entityInstanceEnumerator;
		}

		// Token: 0x060208F4 RID: 133364 RVA: 0x00B4D660 File Offset: 0x00B4B860
		public IEntityInstanceEnumerator FindAssociated(IEntity thisEntity, Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode mode)
		{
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
			this.CheckSystemType(lobSystemInstance.GetLobSystem().SystemType);
			if (association.MethodInstanceType != MethodInstanceType.AssociationNavigator)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_IncorrectAssociationStereotype"), new object[]
				{
					"FindAssociated",
					MethodInstanceType.AssociationNavigator,
					association.MethodInstanceType
				}));
			}
			if (association.GetDestination().Id != thisEntity.Id)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_AssociationNavigatorCanOnlyBeExecutedFromTheDestination"));
			}
			CacheUsage cacheUsage;
			if (mode.CacheUsage == CacheUsage.Default)
			{
				cacheUsage = thisEntity.GetDefaultOperationMode().CacheUsage;
			}
			else
			{
				cacheUsage = mode.CacheUsage;
			}
			if (cacheUsage == CacheUsage.Online || this.OfflineController == null)
			{
				return this.FindAssociated(thisEntity, sourceEntityInstances, association, filterCollection, lobSystemInstance);
			}
			if (lobSystemInstance.GetLobSystem().Id != thisEntity.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
			}
			this.CommonInputValidationForAssociations(association, sourceEntityInstances);
			IView associationView = association.GetDestination().GetAssociationView(association);
			IDictionary<Pair<AssociationInfo, IEntity>, Identity> dictionary = new Dictionary<Pair<AssociationInfo, IEntity>, Identity>();
			foreach (IEntityInstance entityInstance in sourceEntityInstances)
			{
				dictionary.Add(new Pair<AssociationInfo, IEntity>(new AssociationInfo(association), entityInstance.Entity), entityInstance.GetIdentity());
			}
			bool flag = false;
			if (association.AssociationGroup != null)
			{
				flag = association.AssociationGroup.IsReverse(association);
			}
			IAssociationInternal associationInternal = association as IAssociationInternal;
			IEntityInstanceEnumerator entityInstanceEnumerator;
			if (associationInternal.AssociationType != AssociationTypeEnum.ToMany && ModelHelper.DoesStoreFK(association, sourceEntityInstances[0].ViewDefinition))
			{
				IEntityInstance entityInstance2 = sourceEntityInstances[0];
				Identity identity = this.FindAndGetForeignKeyForDestination(entityInstance2, association, true);
				entityInstanceEnumerator = this.OfflineController.ReadMultiple(associationView, new List<Identity> { identity }, lobSystemInstance, mode.AllowPartialData);
			}
			else
			{
				IView view = associationView;
				string relatedSpecificFinderName = associationView.RelatedSpecificFinderName;
				if (relatedSpecificFinderName != null)
				{
					view = association.GetDestination().GetSpecificFinderView(relatedSpecificFinderName);
				}
				if (ModelHelper.DoesStoreFK(association, view))
				{
					entityInstanceEnumerator = this.OfflineController.QueryAssociated(associationView, dictionary, ModelHelper.GetCacheFilters(associationView, filterCollection), lobSystemInstance, mode.AllowPartialData);
				}
				else
				{
					entityInstanceEnumerator = this.OfflineController.QueryAssociatedNonForeignKey(associationView, dictionary, ModelHelper.GetCacheFilters(associationView, filterCollection), lobSystemInstance, flag, mode.AllowPartialData);
				}
			}
			IOfflineEntityInstanceEnumeratorInternal offlineEntityInstanceEnumeratorInternal = entityInstanceEnumerator as IOfflineEntityInstanceEnumeratorInternal;
			if (offlineEntityInstanceEnumeratorInternal != null)
			{
				offlineEntityInstanceEnumeratorInternal.SharedEntityState = new SharedEntityState(thisEntity, association, lobSystemInstance);
			}
			return entityInstanceEnumerator;
		}

		// Token: 0x060208F5 RID: 133365 RVA: 0x00B4D914 File Offset: 0x00B4BB14
		public void Delete(IEntityInstance thisInstance)
		{
			INamedMethodInstanceDictionary methodInstances = thisInstance.Entity.GetMethodInstances(MethodInstanceType.Deleter);
			if (methodInstances.Count == 1)
			{
				IMethodInstance value = methodInstances[0].Value;
				IParameterCollection nonReturnParameters = ((IMethodInternal)value.GetMethod()).GetNonReturnParameters();
				object[] array = ((IMethodInternal)value.GetMethod()).CreateDefaultParameterInstancesInternal(value, nonReturnParameters);
				this.ExecuteWithInstance(thisInstance, value, ref array);
				return;
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[]
			{
				MethodInstanceType.Deleter,
				thisInstance.Entity.Name,
				thisInstance.Entity.Namespace
			}), thisInstance.Entity, "MethodInstances", ExceptionHelper.Instance);
		}

		// Token: 0x060208F6 RID: 133366 RVA: 0x00B4D9DC File Offset: 0x00B4BBDC
		public object ExecuteWithInstance(IEntityInstance thisInstance, IMethodInstance methodInstance, ref object[] overrideArgs)
		{
			ILobSystem lobSystem = thisInstance.LobSystemInstance.GetLobSystem();
			IMethod method = methodInstance.GetMethod();
			if (methodInstance == null)
			{
				throw new ArgumentNullException("methodInstance");
			}
			if (overrideArgs.Length != method.GetParameters().Count)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractEntityInstance_cs7"), "overrideArgs");
			}
			IMethodInternal methodInternal = method as IMethodInternal;
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			Identity identity = thisInstance.GetIdentity();
			object[] identifierValues = identity.GetIdentifierValues();
			if (identifierValues.Length == 0)
			{
				IEntity entity = method.GetDataClass() as IEntity;
				if (entity != null && entity.GetIdentifierCount() == 0)
				{
					throw new MetadataException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractEntityInstance_cs8"), typeof(IEntity), ExceptionHelper.Instance);
				}
			}
			IdentifierProvider identifierProvider = new IdentifierProvider(overrideArgs, nonReturnParameters);
			CompositeIdentifier primaryIdentifier = identifierProvider.GetPrimaryIdentifier();
			primaryIdentifier.SetIdentity(identity);
			return this.ExecuteInternal(thisInstance.Entity, thisInstance.LobSystemInstance, lobSystem, methodInstance, method, nonReturnParameters, ref overrideArgs, methodInstance.GetFilters());
		}

		// Token: 0x060208F7 RID: 133367 RVA: 0x00B4DAD5 File Offset: 0x00B4BCD5
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust", Unrestricted = true)]
		private void SetOperationContext(OperationContext context)
		{
			OperationContext.Current = context;
		}

		// Token: 0x060208F8 RID: 133368 RVA: 0x00B4DADD File Offset: 0x00B4BCDD
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust", Unrestricted = true)]
		private OperationContext GetOperationContext()
		{
			return OperationContext.Current;
		}

		// Token: 0x0401A996 RID: 108950
		private const string LooselyEncodedString = "{0}:{1}";

		// Token: 0x0401A997 RID: 108951
		private const string IsDeliveryAddressProperty = "IsDeliveryAddress";

		// Token: 0x0401A998 RID: 108952
		private const string IsEventTypeProperty = "IsEventType";

		// Token: 0x0401A999 RID: 108953
		private const string SubscriptionIdNameProperty = "SubscriptionIdName";

		// Token: 0x0401A99A RID: 108954
		private const string IsOnBehalfOfProperty = "IsOnBehalfOfField";

		// Token: 0x0401A99B RID: 108955
		private static EntityRuntime instance;

		// Token: 0x0401A99C RID: 108956
		private static object sync = new object();

		// Token: 0x0401A99D RID: 108957
		private IOfflineController offlineController;
	}
}
