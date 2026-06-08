using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal static class PolicyConfigProviderHelper
{
	private delegate List<PolicyConfigBase> GetSaveObjectsDelegate(PolicyConfigProvider policyConfigProvider, PolicyConfigBase configObject, Func<Guid, bool> isObjectAlreadyDeleted, SyncMonitorEventTracker monitorTracker);

	private delegate List<PolicyConfigBase> GetDeleteObjectsDelegate(PolicyConfigProvider policyConfigProvider, PolicyConfigBase configObject, SyncMonitorEventTracker monitorTracker);

	private delegate T GetDelegate<T>(PolicyConfigProvider policyConfigProvider, Guid objectId);

	private delegate IEnumerable<PolicyConfigBase> GetAllDelegate<T>(PolicyConfigProvider policyConfigProvider, IEnumerable<Guid> policyIds = null);

	private static readonly IDictionary<Type, Tuple<GetSaveObjectsDelegate, GetDeleteObjectsDelegate, object, object>> RoutineTable = new Dictionary<Type, Tuple<GetSaveObjectsDelegate, GetDeleteObjectsDelegate, object, object>>
	{
		{
			typeof(PolicyDefinitionConfig),
			new Tuple<GetSaveObjectsDelegate, GetDeleteObjectsDelegate, object, object>(GetSavePolicyObjects, GetDeletePolicyObjects, new GetDelegate<PolicyDefinitionConfig>(InternalGetObject<PolicyDefinitionConfig>), new GetAllDelegate<PolicyDefinitionConfig>(InternalGetAllObjects<PolicyDefinitionConfig>))
		},
		{
			typeof(PolicyRuleConfig),
			new Tuple<GetSaveObjectsDelegate, GetDeleteObjectsDelegate, object, object>(GetSaveRuleObjects, GetDeleteRuleObjects, new GetDelegate<PolicyRuleConfig>(InternalGetObject<PolicyRuleConfig>), new GetAllDelegate<PolicyRuleConfig>(InternalGetAllObjectsByPolicyIds<PolicyRuleConfig>))
		},
		{
			typeof(PolicyBindingSetConfig),
			new Tuple<GetSaveObjectsDelegate, GetDeleteObjectsDelegate, object, object>(GetSaveBindingSetObjects, DefaultGetDeleteObjects, new GetDelegate<PolicyBindingSetConfig>(InternalGetObjectByPolicyId<PolicyBindingSetConfig>), new GetAllDelegate<PolicyBindingSetConfig>(InternalGetAllObjectsByPolicyIds<PolicyBindingSetConfig>))
		},
		{
			typeof(PolicyAssociationConfig),
			new Tuple<GetSaveObjectsDelegate, GetDeleteObjectsDelegate, object, object>(GetSaveAssociationObjects, DefaultGetDeleteObjects, new GetDelegate<PolicyAssociationConfig>(InternalGetObject<PolicyAssociationConfig>), new GetAllDelegate<PolicyAssociationConfig>(InternalGetAllObjects<PolicyAssociationConfig>))
		}
	};

	public static void SaveWrapper(this PolicyConfigProvider policyConfigProvider, PolicyConfigBase configObject, PolicyConfigBase originalConfigObject, Func<Guid, bool> isObjectAlreadyDeleted, Action<PolicyConfigBase> onObjectSaved, SyncMonitorEventTracker monitorTracker)
	{
		Type type = TryGetWorkloadCommonType(configObject.GetType());
		if (type != null && RoutineTable.ContainsKey(type))
		{
			if (type == typeof(PolicyDefinitionConfig))
			{
				PolicyDefinitionConfig policyDefinitionConfig = (PolicyDefinitionConfig)configObject;
				Guid? defaultPolicyRuleConfigId = policyDefinitionConfig.DefaultPolicyRuleConfigId;
				if (policyDefinitionConfig.ObjectState == ChangeType.Add && defaultPolicyRuleConfigId.HasValue)
				{
					policyDefinitionConfig.DefaultPolicyRuleConfigId = null;
					InternalWriteObjects(policyConfigProvider, new List<PolicyConfigBase>(1) { policyDefinitionConfig }, null, onObjectSaved, null, monitorTracker);
					policyDefinitionConfig = policyConfigProvider.GetWrapper<PolicyDefinitionConfig>(policyDefinitionConfig.Identity, monitorTracker);
					policyDefinitionConfig.DefaultPolicyRuleConfigId = defaultPolicyRuleConfigId;
					configObject = policyDefinitionConfig;
				}
			}
			List<PolicyConfigBase> objectsToWrite = RoutineTable[type].Item1(policyConfigProvider, configObject, isObjectAlreadyDeleted, monitorTracker);
			InternalWriteObjects(policyConfigProvider, objectsToWrite, originalConfigObject, onObjectSaved, null, monitorTracker);
			return;
		}
		throw new NotSupportedException();
	}

	public static void DeleteWrapper(this PolicyConfigProvider policyConfigProvider, PolicyConfigBase configObject, Action<PolicyConfigBase> onObjectDeleted, SyncMonitorEventTracker monitorTracker)
	{
		Type type = TryGetWorkloadCommonType(configObject.GetType());
		if (type != null && RoutineTable.ContainsKey(type))
		{
			List<PolicyConfigBase> objectsToWrite = RoutineTable[type].Item2(policyConfigProvider, configObject, monitorTracker);
			InternalWriteObjects(policyConfigProvider, objectsToWrite, null, null, onObjectDeleted, monitorTracker);
			return;
		}
		throw new NotSupportedException();
	}

	public static T GetWrapper<T>(this PolicyConfigProvider policyConfigProvider, Guid objectId, SyncMonitorEventTracker monitorTracker) where T : PolicyConfigBase
	{
		Type objectType = TryGetWorkloadCommonType(typeof(T));
		if (objectType != null && RoutineTable.ContainsKey(objectType))
		{
			T result = null;
			monitorTracker.TrackLatencyWrapper(LatencyType.CrudMgr, GetObjectType(objectType), delegate
			{
				result = ((GetDelegate<T>)RoutineTable[objectType].Item3)(policyConfigProvider, objectId);
			});
			return result;
		}
		throw new NotSupportedException();
	}

	public static T GetWrapper<T>(this PolicyConfigProvider policyConfigProvider, PolicyScenario scenario, Guid objectId, SyncMonitorEventTracker monitorTracker) where T : PolicyConfigBase
	{
		T result = null;
		Type workloadCommonType = TryGetWorkloadCommonType(typeof(T));
		monitorTracker.TrackLatencyWrapper(LatencyType.CrudMgr, GetObjectType(workloadCommonType), delegate
		{
			result = policyConfigProvider.FindByIdentity<T>(objectId, scenario);
		});
		return result;
	}

	public static IEnumerable<PolicyConfigBase> GetAllWrapper<T>(this PolicyConfigProvider policyConfigProvider, SyncMonitorEventTracker monitorTracker, IEnumerable<Guid> policyIds = null) where T : PolicyConfigBase
	{
		Type objectType = TryGetWorkloadCommonType(typeof(T));
		if (objectType != null && RoutineTable.ContainsKey(objectType))
		{
			IEnumerable<PolicyConfigBase> result = null;
			monitorTracker.TrackLatencyWrapper(LatencyType.CrudMgr, GetObjectType(objectType), delegate
			{
				result = ((GetAllDelegate<T>)RoutineTable[objectType].Item4)(policyConfigProvider, policyIds);
			});
			return result;
		}
		throw new NotSupportedException();
	}

	public static T NewBlankConfigInstanceWrapper<T>(this PolicyConfigProvider policyConfigProvider, Guid objectId) where T : PolicyConfigBase
	{
		T result = policyConfigProvider.NewBlankConfigInstance<T>();
		result.Identity = objectId;
		string name = result.Identity.ToString();
		result.Name = name;
		PolicyVersion empty = PolicyVersion.Empty;
		result.Version = empty;
		return result;
	}

	private static T InternalGetObject<T>(PolicyConfigProvider policyConfigProvider, Guid objectId) where T : PolicyConfigBase
	{
		return policyConfigProvider.FindByIdentity<T>(objectId);
	}

	private static T InternalGetObjectByPolicyId<T>(PolicyConfigProvider policyConfigProvider, Guid policyId) where T : PolicyConfigBase
	{
		T result = null;
		IEnumerable<T> enumerable = policyConfigProvider.FindByPolicyDefinitionConfigId<T>(policyId);
		if (enumerable != null && enumerable.Any())
		{
			return enumerable.First();
		}
		return result;
	}

	private static IEnumerable<PolicyConfigBase> InternalGetAllObjects<T>(PolicyConfigProvider policyConfigProvider, IEnumerable<Guid> policyIds) where T : PolicyConfigBase
	{
		return policyConfigProvider.FindByName<T>("*");
	}

	private static IEnumerable<PolicyConfigBase> InternalGetAllObjectsByPolicyIds<T>(PolicyConfigProvider policyConfigProvider, IEnumerable<Guid> policyIds) where T : PolicyConfigBase
	{
		List<PolicyConfigBase> list = new List<PolicyConfigBase>(16);
		if (policyIds != null)
		{
			foreach (Guid policyId in policyIds)
			{
				IEnumerable<PolicyConfigBase> enumerable = policyConfigProvider.FindByPolicyDefinitionConfigId<T>(policyId);
				if (enumerable != null)
				{
					list.AddRange(enumerable);
				}
			}
		}
		return list;
	}

	private static void InternalWriteObjects(PolicyConfigProvider policyConfigProvider, List<PolicyConfigBase> objectsToWrite, PolicyConfigBase originalObject, Action<PolicyConfigBase> onObjectSaved, Action<PolicyConfigBase> onObjectDeleted, SyncMonitorEventTracker monitorTracker)
	{
		if (objectsToWrite == null || !objectsToWrite.Any())
		{
			return;
		}
		foreach (PolicyConfigBase objectToWrite in objectsToWrite)
		{
			ConfigurationObjectType objectType = GetObjectType(TryGetWorkloadCommonType(objectToWrite.GetType()));
			Action action = delegate
			{
				if (ChangeType.Delete == objectToWrite.ObjectState)
				{
					policyConfigProvider.Delete(objectToWrite);
					if (onObjectDeleted != null)
					{
						onObjectDeleted(objectToWrite);
					}
				}
				else
				{
					policyConfigProvider.Save(objectToWrite, originalObject);
					if (onObjectSaved != null)
					{
						onObjectSaved(objectToWrite);
					}
				}
			};
			monitorTracker.TrackLatencyWrapper(LatencyType.CrudMgr, objectType, action);
		}
	}

	private static List<PolicyConfigBase> GetSavePolicyObjects(PolicyConfigProvider policyConfigProvider, PolicyConfigBase configObject, Func<Guid, bool> isObjectAlreadyDeleted, SyncMonitorEventTracker monitorTracker)
	{
		PolicyDefinitionConfig policyDefinitionConfig = (PolicyDefinitionConfig)configObject;
		Guid? defaultPolicyRuleConfigId = policyDefinitionConfig.DefaultPolicyRuleConfigId;
		List<PolicyConfigBase> list = new List<PolicyConfigBase>(4);
		if (!policyDefinitionConfig.IsModified(PolicyDefinitionConfigSchema.DefaultPolicyRuleConfigId) || !defaultPolicyRuleConfigId.HasValue)
		{
			list.Add(policyDefinitionConfig);
			return list;
		}
		PolicyRuleConfig wrapper = policyConfigProvider.GetWrapper<PolicyRuleConfig>(defaultPolicyRuleConfigId.Value, monitorTracker);
		if (wrapper == null)
		{
			if (!isObjectAlreadyDeleted(defaultPolicyRuleConfigId.Value))
			{
				wrapper = policyConfigProvider.NewBlankConfigInstanceWrapper<PolicyRuleConfig>(defaultPolicyRuleConfigId.Value);
				wrapper.PolicyDefinitionConfigId = policyDefinitionConfig.Identity;
				list.Add(wrapper);
			}
			else
			{
				defaultPolicyRuleConfigId = null;
			}
		}
		policyDefinitionConfig.DefaultPolicyRuleConfigId = defaultPolicyRuleConfigId;
		list.Add(policyDefinitionConfig);
		return list;
	}

	private static List<PolicyConfigBase> GetSaveRuleObjects(PolicyConfigProvider policyConfigProvider, PolicyConfigBase configObject, Func<Guid, bool> isObjectAlreadyDeleted, SyncMonitorEventTracker monitorTracker)
	{
		PolicyRuleConfig policyRuleConfig = (PolicyRuleConfig)configObject;
		Guid policyDefinitionConfigId = policyRuleConfig.PolicyDefinitionConfigId;
		if (isObjectAlreadyDeleted(policyDefinitionConfigId))
		{
			return null;
		}
		List<PolicyConfigBase> list = new List<PolicyConfigBase>(4);
		if (!policyRuleConfig.IsModified(PolicyRuleConfigSchema.PolicyDefinitionConfigId))
		{
			list.Add(policyRuleConfig);
			return list;
		}
		PolicyDefinitionConfig wrapper = policyConfigProvider.GetWrapper<PolicyDefinitionConfig>(policyDefinitionConfigId, monitorTracker);
		if (wrapper == null)
		{
			wrapper = policyConfigProvider.NewBlankConfigInstanceWrapper<PolicyDefinitionConfig>(policyRuleConfig.PolicyDefinitionConfigId);
			list.Add(wrapper);
		}
		list.Add(policyRuleConfig);
		return list;
	}

	private static List<PolicyConfigBase> GetSaveBindingSetObjects(PolicyConfigProvider policyConfigProvider, PolicyConfigBase configObject, Func<Guid, bool> isObjectAlreadyDeleted, SyncMonitorEventTracker monitorTracker)
	{
		PolicyBindingSetConfig policyBindingSetConfig = (PolicyBindingSetConfig)configObject;
		Guid policyDefinitionConfigId = policyBindingSetConfig.PolicyDefinitionConfigId;
		if (isObjectAlreadyDeleted(policyDefinitionConfigId))
		{
			return null;
		}
		List<PolicyConfigBase> list = new List<PolicyConfigBase>(4);
		if (!policyBindingSetConfig.IsModified(PolicyBindingSetConfigSchema.PolicyDefinitionConfigId))
		{
			list.Add(policyBindingSetConfig);
			return list;
		}
		PolicyDefinitionConfig wrapper = policyConfigProvider.GetWrapper<PolicyDefinitionConfig>(policyBindingSetConfig.PolicyDefinitionConfigId, monitorTracker);
		if (wrapper == null)
		{
			wrapper = policyConfigProvider.NewBlankConfigInstanceWrapper<PolicyDefinitionConfig>(policyBindingSetConfig.PolicyDefinitionConfigId);
			list.Add(wrapper);
		}
		list.Add(policyBindingSetConfig);
		return list;
	}

	private static List<PolicyConfigBase> GetSaveAssociationObjects(PolicyConfigProvider policyConfigProvider, PolicyConfigBase configObject, Func<Guid, bool> isObjectAlreadyDeleted, SyncMonitorEventTracker monitorTracker)
	{
		PolicyAssociationConfig policyAssociationConfig = (PolicyAssociationConfig)configObject;
		IEnumerable<Guid> policyDefinitionConfigIds = policyAssociationConfig.PolicyDefinitionConfigIds;
		if (policyDefinitionConfigIds == null || !policyDefinitionConfigIds.Any())
		{
			return null;
		}
		List<PolicyConfigBase> list = new List<PolicyConfigBase>(4);
		List<Guid> list2 = new List<Guid>(0);
		foreach (Guid item in policyDefinitionConfigIds)
		{
			if (isObjectAlreadyDeleted(item))
			{
				list2.Add(item);
				continue;
			}
			PolicyDefinitionConfig wrapper = policyConfigProvider.GetWrapper<PolicyDefinitionConfig>(item, monitorTracker);
			if (wrapper == null)
			{
				wrapper = policyConfigProvider.NewBlankConfigInstanceWrapper<PolicyDefinitionConfig>(item);
				list.Add(wrapper);
			}
		}
		if (list2.Any())
		{
			List<Guid> list3 = policyDefinitionConfigIds.ToList();
			if (list2.Count == list3.Count)
			{
				return null;
			}
			foreach (Guid item2 in list2)
			{
				list3.Remove(item2);
			}
			policyAssociationConfig.PolicyDefinitionConfigIds = list3;
			if (policyAssociationConfig.DefaultPolicyDefinitionConfigId.HasValue && !list3.Contains(policyAssociationConfig.DefaultPolicyDefinitionConfigId.Value))
			{
				policyAssociationConfig.DefaultPolicyDefinitionConfigId = null;
			}
		}
		list.Add(policyAssociationConfig);
		return list;
	}

	private static List<PolicyConfigBase> GetDeletePolicyObjects(PolicyConfigProvider policyConfigProvider, PolicyConfigBase configObject, SyncMonitorEventTracker monitorTracker)
	{
		PolicyDefinitionConfig policyDefinitionConfig = (PolicyDefinitionConfig)configObject;
		List<PolicyConfigBase> list = new List<PolicyConfigBase>(4);
		if (policyDefinitionConfig.DefaultPolicyRuleConfigId.HasValue)
		{
			policyDefinitionConfig.DefaultPolicyRuleConfigId = null;
			list.Add(policyDefinitionConfig.Clone());
		}
		Guid identity = policyDefinitionConfig.Identity;
		Type[] array = new Type[3]
		{
			typeof(PolicyAssociationConfig),
			typeof(PolicyBindingSetConfig),
			typeof(PolicyRuleConfig)
		};
		foreach (Type type in array)
		{
			IEnumerable<PolicyConfigBase> enumerable = null;
			if (typeof(PolicyAssociationConfig) == type)
			{
				enumerable = policyConfigProvider.GetAllWrapper<PolicyAssociationConfig>(monitorTracker, new List<Guid>(1) { identity });
			}
			else if (typeof(PolicyBindingSetConfig) == type)
			{
				enumerable = policyConfigProvider.GetAllWrapper<PolicyBindingSetConfig>(monitorTracker, new List<Guid>(1) { identity });
			}
			else if (typeof(PolicyRuleConfig) == type)
			{
				enumerable = policyConfigProvider.GetAllWrapper<PolicyRuleConfig>(monitorTracker, new List<Guid>(1) { identity });
			}
			if (enumerable == null)
			{
				continue;
			}
			foreach (PolicyConfigBase item in enumerable)
			{
				if (typeof(PolicyAssociationConfig) == type)
				{
					PolicyAssociationConfig policyAssociationConfig = (PolicyAssociationConfig)item;
					List<Guid> list2 = policyAssociationConfig.PolicyDefinitionConfigIds.ToList();
					list2.Remove(identity);
					policyAssociationConfig.PolicyDefinitionConfigIds = list2;
					if (policyAssociationConfig.DefaultPolicyDefinitionConfigId.HasValue && policyAssociationConfig.DefaultPolicyDefinitionConfigId.Value == identity)
					{
						policyAssociationConfig.DefaultPolicyDefinitionConfigId = null;
					}
					list.Add(item);
				}
				else
				{
					item.MarkAsDeleted();
					list.Add(item);
				}
			}
		}
		policyDefinitionConfig.MarkAsDeleted();
		list.Add(policyDefinitionConfig);
		return list;
	}

	private static List<PolicyConfigBase> GetDeleteRuleObjects(PolicyConfigProvider policyConfigProvider, PolicyConfigBase configObject, SyncMonitorEventTracker monitorTracker)
	{
		PolicyRuleConfig policyRuleConfig = (PolicyRuleConfig)configObject;
		List<PolicyConfigBase> list = new List<PolicyConfigBase>(4);
		PolicyDefinitionConfig wrapper = policyConfigProvider.GetWrapper<PolicyDefinitionConfig>(policyRuleConfig.PolicyDefinitionConfigId, monitorTracker);
		if (wrapper != null && wrapper.DefaultPolicyRuleConfigId.HasValue && policyRuleConfig.Identity == wrapper.DefaultPolicyRuleConfigId.Value)
		{
			wrapper.DefaultPolicyRuleConfigId = null;
			list.Add(wrapper);
		}
		policyRuleConfig.MarkAsDeleted();
		list.Add(policyRuleConfig);
		return list;
	}

	private static List<PolicyConfigBase> DefaultGetDeleteObjects(PolicyConfigProvider policyConfigProvider, PolicyConfigBase configObject, SyncMonitorEventTracker monitorTracker)
	{
		configObject.MarkAsDeleted();
		List<PolicyConfigBase> list = new List<PolicyConfigBase>(1);
		list.Add(configObject);
		return list;
	}

	private static Type TryGetWorkloadCommonType(Type objectType)
	{
		Type typeFromHandle = typeof(PolicyConfigBase);
		if (objectType.BaseType == typeFromHandle)
		{
			return objectType;
		}
		if (objectType.IsSubclassOf(typeFromHandle))
		{
			do
			{
				objectType = objectType.BaseType;
			}
			while (objectType.BaseType != typeFromHandle);
			return objectType;
		}
		return null;
	}

	private static ConfigurationObjectType GetObjectType(Type workloadCommonType)
	{
		if (workloadCommonType == typeof(PolicyDefinitionConfig))
		{
			return ConfigurationObjectType.Policy;
		}
		if (workloadCommonType == typeof(PolicyRuleConfig))
		{
			return ConfigurationObjectType.Rule;
		}
		if (workloadCommonType == typeof(PolicyBindingSetConfig) || workloadCommonType == typeof(PolicyBindingConfig))
		{
			return ConfigurationObjectType.Binding;
		}
		if (workloadCommonType == typeof(PolicyAssociationConfig))
		{
			return ConfigurationObjectType.Association;
		}
		throw new NotSupportedException();
	}
}
