using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

internal class EntityCommon
{
	private static EntityCommon instance;

	private static object sync = new object();

	public static EntityCommon Instance
	{
		get
		{
			if (instance == null)
			{
				lock (sync)
				{
					if (instance == null)
					{
						instance = new EntityCommon();
					}
				}
			}
			return instance;
		}
	}

	protected EntityCommon()
	{
	}

	public IView GetCreatorView(IEntity @this, string constructorName)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (constructorName == null)
		{
			throw new ArgumentNullException("constructorName");
		}
		IMethodInstance val = ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)@this).GetMethodInstances())[constructorName];
		if ((int)val.MethodInstanceType == 8)
		{
			return (IView)(object)new View(val);
		}
		if ((int)val.MethodInstanceType == 2)
		{
			return (IView)(object)new View(val, ignoreReadOnly: true);
		}
		throw new MetadataObjectNotFoundException(typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CantGetCreatorView"), new object[3]
		{
			constructorName,
			((IDataClass)@this).Namespace,
			((IMetadataStruct)@this).Name
		}), ExceptionHelper.Instance);
	}

	public IView GetUpdaterView(IEntity @this, string updaterName)
	{
		if (updaterName == null)
		{
			throw new ArgumentNullException("updaterName");
		}
		return GetMethodInstanceView(@this, updaterName, (MethodInstanceType)9);
	}

	public IView GetFinderView(IEntity @this, string finderName)
	{
		if (finderName == null)
		{
			throw new ArgumentNullException("finderName");
		}
		return GetMethodInstanceView(@this, finderName, (MethodInstanceType)1);
	}

	public IView GetSpecificFinderView(IEntity @this, string specificFinderName)
	{
		if (specificFinderName == null)
		{
			throw new ArgumentNullException("specificFinderName");
		}
		return GetMethodInstanceView(@this, specificFinderName, (MethodInstanceType)2);
	}

	public IView GetBulkSpecificFinderView(IEntity @this, string bulkSpecificFinderName)
	{
		if (bulkSpecificFinderName == null)
		{
			throw new ArgumentNullException("bulkSpecificFinderName");
		}
		return GetMethodInstanceView(@this, bulkSpecificFinderName, (MethodInstanceType)20);
	}

	public IView GetAssociationView(IEntity @this, IAssociation association)
	{
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		if (((IMetadataStruct)association.GetDestination()).Id != ((IMetadataStruct)@this).Id)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BadAssociation"), ((IMetadataStruct)@this).Name, ((IMetadataStruct)@this).Id, ((IMetadataStruct)association).Name, ((IMetadataStruct)association).Id), "association");
		}
		return (IView)(object)new View((IMethodInstance)(object)association);
	}

	public IView GetIdentityEnumeratorView(IEntity @this)
	{
		return GetMethodInstanceView(@this, (MethodInstanceType)5);
	}

	public IView GetBulkIdentityEnumeratorView(IEntity @this)
	{
		return GetMethodInstanceView(@this, (MethodInstanceType)24);
	}

	public IView GetChangedIdentityEnumeratorView(IEntity @this)
	{
		return GetMethodInstanceView(@this, (MethodInstanceType)11);
	}

	public IView GetDeletedIdentityEnumeratorView(IEntity @this)
	{
		return GetMethodInstanceView(@this, (MethodInstanceType)12);
	}

	public IView GetDefaultSpecificFinderView(IEntity @this)
	{
		return (IView)(object)new View(GetDefaultSpecificFinderMethodInstance(@this));
	}

	public IView GetDefaultBulkSpecificFinderView(IEntity @this)
	{
		return (IView)(object)new View(GetDefaultBulkSpecificFinderMethodInstance(@this));
	}

	protected virtual IView GetMethodInstanceView(IEntity @this, MethodInstanceType forceType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		INamedMethodInstanceDictionary methodInstances = ((IDataClass)@this).GetMethodInstances(forceType);
		if (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances).Count == 1)
		{
			return (IView)(object)new View(((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances)[0].Value);
		}
		throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeUnavailable"), new object[3]
		{
			((object)forceType).ToString(),
			((IMetadataStruct)@this).Name,
			((IDataClass)@this).Namespace
		}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[2]
		{
			"MethodInstanceType",
			((object)forceType).ToString()
		}), ExceptionHelper.Instance);
	}

	protected virtual IView GetMethodInstanceView(IEntity @this, string methodInstanceName, MethodInstanceType forceType)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (methodInstanceName == null)
		{
			throw new ArgumentNullException("methodInstanceName");
		}
		IMethodInstance methodInstance = default(IMethodInstance);
		if (!((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)@this).GetMethodInstances(forceType)).TryGetValue(methodInstanceName, ref methodInstance))
		{
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_CantGetMethodInstanceWithName"), ((object)forceType).ToString(), methodInstanceName, ((IMetadataStruct)@this).Name, ((IDataClass)@this).Namespace), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_Abstract"), new object[2]
			{
				"MethodInstanceType",
				((object)forceType).ToString()
			}), ExceptionHelper.Instance);
		}
		return (IView)(object)new View(methodInstance);
	}

	public IMethodInstance GetDefaultFinderMethodInstance(IEntity @this)
	{
		return GetDefaultMethodInstance(@this, (MethodInstanceType)1);
	}

	internal IMethodInstance GetDefaultSpecificFinderMethodInstance(IEntity @this)
	{
		return GetDefaultMethodInstance(@this, (MethodInstanceType)2);
	}

	internal IMethodInstance GetDefaultBulkSpecificFinderMethodInstance(IEntity @this)
	{
		return GetDefaultMethodInstance(@this, (MethodInstanceType)20);
	}

	internal IMethodInstance GetDefaultAccessCheckerMethodInstance(IEntity @this)
	{
		return GetDefaultMethodInstance(@this, (MethodInstanceType)7);
	}

	internal IMethodInstance GetDefaultSubscriberMethodInstance(IEntity @this)
	{
		return GetDefaultMethodInstance(@this, (MethodInstanceType)25);
	}

	internal IMethodInstance GetDefaultUnsubscriberMethodInstance(IEntity @this)
	{
		return GetDefaultMethodInstance(@this, (MethodInstanceType)26);
	}

	protected virtual IMethodInstance GetDefaultMethodInstance(IEntity @this, MethodInstanceType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		INamedMethodInstanceDictionary methodInstances = ((IDataClass)@this).GetMethodInstances(type);
		if (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances).Count == 1)
		{
			return ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances)[0].Value;
		}
		foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances).Values)
		{
			if (value.IsDefault)
			{
				return value;
			}
		}
		throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_CannotFindDefaultMethodInstance"), new object[3]
		{
			type,
			((IMetadataStruct)@this).Name,
			((IDataClass)@this).Namespace
		}), typeof(IMethodInstance), "Default", ExceptionHelper.Instance);
	}

	internal IStreamableFieldDescriptorCollection GetStreamableFields(IDataClass dataClass)
	{
		INamedMethodInstanceDictionary methodInstances = dataClass.GetMethodInstances((MethodInstanceType)16);
		StreamableFieldDescriptorCollection streamableFieldDescriptorCollection = new StreamableFieldDescriptorCollection();
		foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances).Values)
		{
			StreamableFieldDescriptor t = new StreamableFieldDescriptor(value);
			streamableFieldDescriptorCollection.Add((IStreamableFieldDescriptor)(object)t);
		}
		return (IStreamableFieldDescriptorCollection)(object)streamableFieldDescriptorCollection;
	}
}
