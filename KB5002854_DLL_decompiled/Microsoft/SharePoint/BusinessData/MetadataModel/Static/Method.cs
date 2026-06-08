using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class Method : MetadataObject, IMethodInternal, IMethod, IMetadataObject, IMetadataStruct
{
	internal const string ProxyPropertyName = "Proxy";

	internal const string DataClassFieldName = "dataClass";

	internal const string IsStaticFieldName = "isStatic";

	internal const string LobNameFieldName = "lobName";

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private bool isStatic;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private string lobName;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private DataClass dataClass;

	private uint dataClassObjectCacheInvalidationStamp;

	private NamedMethodInstanceDictionary methodInstances;

	private uint methodInstanceRelationshipCacheInvalidationStamp;

	private uint methodInstanceObjectCacheInvalidationStamp;

	private ParameterCollection parameters;

	private uint parameterRelationshipCacheInvalidationStamp;

	private uint parameterObjectCacheInvalidationStamp;

	private FilterDescriptorCollection filterDescriptors;

	private FilterDescriptorCollection systemFilterDescriptors;

	private FilterDescriptorCollection allFilterDescriptors;

	private uint filterDescriptorRelationshipCacheInvalidationStamp;

	private uint filterDescriptorObjectCacheInvalidationStamp;

	public bool IsStatic => isStatic;

	public string LobName => lobName;

	internal Method(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
		Initialize();
	}

	internal static Method GetById(uint methodId, MaterializerFactory materializerFactory)
	{
		return (Method)materializerFactory.CreateMethodMaterializer().GetById(methodId);
	}

	public IDataClass GetDataClass()
	{
		IDataClassMaterializer dataClassMaterializer = base.MaterializerFactory.CreateDataClassMaterializer();
		if (dataClassObjectCacheInvalidationStamp != dataClassMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (dataClassObjectCacheInvalidationStamp != dataClassMaterializer.ObjectCacheInvalidationStamp)
				{
					dataClass = (DataClass)dataClassMaterializer.GetById(Convert.ToUInt32(dataClass.Id, CultureInfo.InvariantCulture));
					dataClassObjectCacheInvalidationStamp = dataClassMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (IDataClass)(object)dataClass;
	}

	public INamedMethodInstanceDictionary GetMethodInstances()
	{
		uint[] array = null;
		IMethodInstanceMaterializer methodInstanceMaterializer = base.MaterializerFactory.CreateMethodInstanceMaterializer();
		if (methodInstances == null || methodInstanceRelationshipCacheInvalidationStamp != methodInstanceMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (methodInstances == null || methodInstanceRelationshipCacheInvalidationStamp != methodInstanceMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = methodInstanceMaterializer.GetMethodInstanceIdsForMethod((uint)base.Id);
					methodInstanceRelationshipCacheInvalidationStamp = methodInstanceMaterializer.RelationshipCacheInvalidationStamp;
					methodInstances = null;
				}
			}
		}
		if (methodInstances == null || methodInstanceObjectCacheInvalidationStamp != methodInstanceMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (methodInstances == null || methodInstanceObjectCacheInvalidationStamp != methodInstanceMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = methodInstanceMaterializer.GetMethodInstanceIdsForMethod((uint)base.Id);
					}
					methodInstances = methodInstanceMaterializer.GetNamedMethodInstanceDictionary(array);
					methodInstanceObjectCacheInvalidationStamp = methodInstanceMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (INamedMethodInstanceDictionary)(object)methodInstances;
	}

	public IParameterCollection GetParameters()
	{
		uint[] array = null;
		IParameterMaterializer parameterMaterializer = base.MaterializerFactory.CreateParameterMaterializer();
		if (parameters == null || parameterRelationshipCacheInvalidationStamp != parameterMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (parameters == null || parameterRelationshipCacheInvalidationStamp != parameterMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = parameterMaterializer.GetParameterIdsForMethod((uint)base.Id);
					parameterRelationshipCacheInvalidationStamp = parameterMaterializer.RelationshipCacheInvalidationStamp;
					parameters = null;
				}
			}
		}
		if (parameters == null || parameterObjectCacheInvalidationStamp != parameterMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (parameters == null || parameterObjectCacheInvalidationStamp != parameterMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = parameterMaterializer.GetParameterIdsForMethod((uint)base.Id);
					}
					parameters = parameterMaterializer.GetParameterCollection(array);
					parameterObjectCacheInvalidationStamp = parameterMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (IParameterCollection)(object)parameters;
	}

	IParameterCollection IMethodInternal.GetNonReturnParameters()
	{
		return MethodRuntime.Instance.GetNonReturnParameters((IMethod)(object)this);
	}

	public IFilterDescriptorCollection GetFilterDescriptors()
	{
		uint[] array = null;
		IFilterDescriptorMaterializer filterDescriptorMaterializer = base.MaterializerFactory.CreateFilterDescriptorMaterializer();
		if (filterDescriptors == null || filterDescriptorRelationshipCacheInvalidationStamp != filterDescriptorMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (filterDescriptors == null || filterDescriptorRelationshipCacheInvalidationStamp != filterDescriptorMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod((uint)base.Id);
					filterDescriptorRelationshipCacheInvalidationStamp = filterDescriptorMaterializer.RelationshipCacheInvalidationStamp;
					filterDescriptors = null;
				}
			}
		}
		if (filterDescriptors == null || filterDescriptorObjectCacheInvalidationStamp != filterDescriptorMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (filterDescriptors == null || filterDescriptorObjectCacheInvalidationStamp != filterDescriptorMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod((uint)base.Id);
					}
					filterDescriptors = filterDescriptorMaterializer.GetUserInputFilterDescriptorCollection(array);
					filterDescriptorObjectCacheInvalidationStamp = filterDescriptorMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (IFilterDescriptorCollection)(object)filterDescriptors;
	}

	public IFilterDescriptorCollection GetSystemFilterDescriptors()
	{
		uint[] array = null;
		IFilterDescriptorMaterializer filterDescriptorMaterializer = base.MaterializerFactory.CreateFilterDescriptorMaterializer();
		if (systemFilterDescriptors == null || filterDescriptorRelationshipCacheInvalidationStamp != filterDescriptorMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (systemFilterDescriptors == null || filterDescriptorRelationshipCacheInvalidationStamp != filterDescriptorMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod((uint)base.Id);
					filterDescriptorRelationshipCacheInvalidationStamp = filterDescriptorMaterializer.RelationshipCacheInvalidationStamp;
					systemFilterDescriptors = null;
				}
			}
		}
		if (systemFilterDescriptors == null || filterDescriptorObjectCacheInvalidationStamp != filterDescriptorMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (systemFilterDescriptors == null || filterDescriptorObjectCacheInvalidationStamp != filterDescriptorMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod((uint)base.Id);
					}
					systemFilterDescriptors = filterDescriptorMaterializer.GetSystemFilterDescriptorCollection(array);
					filterDescriptorObjectCacheInvalidationStamp = filterDescriptorMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (IFilterDescriptorCollection)(object)systemFilterDescriptors;
	}

	IFilterDescriptorCollection IMethodInternal.GetAllFilterDescriptors()
	{
		uint[] array = null;
		IFilterDescriptorMaterializer filterDescriptorMaterializer = base.MaterializerFactory.CreateFilterDescriptorMaterializer();
		if (allFilterDescriptors == null || filterDescriptorRelationshipCacheInvalidationStamp != filterDescriptorMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (allFilterDescriptors == null || filterDescriptorRelationshipCacheInvalidationStamp != filterDescriptorMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod((uint)base.Id);
					filterDescriptorRelationshipCacheInvalidationStamp = filterDescriptorMaterializer.RelationshipCacheInvalidationStamp;
					allFilterDescriptors = null;
				}
			}
		}
		if (allFilterDescriptors == null || filterDescriptorObjectCacheInvalidationStamp != filterDescriptorMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (allFilterDescriptors == null || filterDescriptorObjectCacheInvalidationStamp != filterDescriptorMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod((uint)base.Id);
					}
					allFilterDescriptors = filterDescriptorMaterializer.GetAllFilterDescriptorCollection(array);
					filterDescriptorObjectCacheInvalidationStamp = filterDescriptorMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (IFilterDescriptorCollection)(object)allFilterDescriptors;
	}

	public IFilterCollection GetFilters(IMethodInstance methodInstance)
	{
		return MethodRuntime.Instance.GetFilters((IMethod)(object)this, methodInstance);
	}

	public object[] CreateDefaultParameterInstances(IMethodInstance forMethodInstance)
	{
		return MethodRuntime.Instance.CreateDefaultParameterInstances((IMethod)(object)this, forMethodInstance);
	}

	object[] IMethodInternal.CreateDefaultParameterInstancesInternal(IMethodInstance forMethodInstance, IParameterCollection nonReturnParameters)
	{
		return MethodRuntime.Instance.CreateDefaultParameterInstancesInternal((IMethod)(object)this, forMethodInstance, nonReturnParameters);
	}

	protected new void Initialize()
	{
		isStatic = true;
		lobName = null;
		dataClass = null;
		dataClassObjectCacheInvalidationStamp = uint.MaxValue;
		methodInstances = null;
		methodInstanceRelationshipCacheInvalidationStamp = uint.MaxValue;
		methodInstanceObjectCacheInvalidationStamp = uint.MaxValue;
		filterDescriptors = null;
		systemFilterDescriptors = null;
		filterDescriptorRelationshipCacheInvalidationStamp = uint.MaxValue;
		filterDescriptorObjectCacheInvalidationStamp = uint.MaxValue;
		parameters = null;
		parameterRelationshipCacheInvalidationStamp = uint.MaxValue;
		parameterObjectCacheInvalidationStamp = uint.MaxValue;
	}
}
