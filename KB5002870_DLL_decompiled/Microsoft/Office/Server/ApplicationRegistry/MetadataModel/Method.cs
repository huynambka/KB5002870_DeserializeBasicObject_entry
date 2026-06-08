using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Method : MetadataObject
{
	internal const string ProxyPropertyName = "Proxy";

	internal const string DataClassIdFieldName = "dataClassId";

	internal const string IsStaticFieldName = "isStatic";

	public const string HttpHeaderUserNamePropertyName = "HttpHeaderUserName";

	public const string HttpHeaderPasswordPropertyName = "HttpHeaderPassword";

	public const string SoapHeaderUserNamePropertyName = "SoapHeaderUserNameMemberName";

	public const string SoapHeaderPasswordPropertyName = "SoapHeaderPasswordMemberName";

	public const string SoapHeaderUserNameFieldPropertyName = "SoapHeaderUserNameMemberFieldName";

	public const string SoapHeaderPasswordFieldPropertyName = "SoapHeaderPasswordMemberFieldName";

	private static IMethodInstanceMaterializer methodInstanceMaterializer = MaterializerFactory.CreateMethodInstanceMaterializer();

	private static IMethodMaterializer methodMaterializer = MaterializerFactory.CreateMethodMaterializer();

	private static IDataClassMaterializer dataClassMaterializer = MaterializerFactory.CreateDataClassMaterializer();

	private static IParameterMaterializer parameterMaterializer = MaterializerFactory.CreateParameterMaterializer();

	private static IFilterDescriptorMaterializer filterDescriptorMaterializer = MaterializerFactory.CreateFilterDescriptorMaterializer();

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private bool isStatic;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint dataClassId;

	private uint[] methodInstanceIds;

	private uint methodInstanceCacheInvalidationStamp;

	private uint[] parameterIds;

	private uint parameterCacheInvalidationStamp;

	private uint[] filterDescriptorIds;

	private uint filterDescriptorCacheInvalidationStamp;

	public bool IsStatic => isStatic;

	internal Method()
	{
		Initialize();
	}

	public static Method GetById(uint methodId)
	{
		return (Method)methodMaterializer.GetById(methodId);
	}

	public DataClass GetDataClass()
	{
		return (DataClass)dataClassMaterializer.GetById(dataClassId);
	}

	public NamedMethodInstanceDictionary GetMethodInstances()
	{
		if (methodInstanceIds == null || methodInstanceCacheInvalidationStamp != methodInstanceMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (methodInstanceIds == null || methodInstanceCacheInvalidationStamp != methodInstanceMaterializer.CacheInvalidationStamp)
				{
					methodInstanceIds = methodInstanceMaterializer.GetMethodInstanceIdsForMethod(base.Id);
					methodInstanceCacheInvalidationStamp = methodInstanceMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return methodInstanceMaterializer.GetNamedMethodInstanceDictionary(methodInstanceIds);
	}

	public ParameterCollection GetParameters()
	{
		if (parameterIds == null || parameterCacheInvalidationStamp != parameterMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (parameterIds == null || parameterCacheInvalidationStamp != parameterMaterializer.CacheInvalidationStamp)
				{
					parameterIds = parameterMaterializer.GetParameterIdsForMethod(base.Id);
					parameterCacheInvalidationStamp = parameterMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return parameterMaterializer.GetParameterCollection(parameterIds);
	}

	public ParameterCollection GetInputParameters()
	{
		if (parameterIds == null || parameterCacheInvalidationStamp != parameterMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (parameterIds == null || parameterCacheInvalidationStamp != parameterMaterializer.CacheInvalidationStamp)
				{
					parameterIds = parameterMaterializer.GetParameterIdsForMethod(base.Id);
					parameterCacheInvalidationStamp = parameterMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return parameterMaterializer.GetInputParameterCollection(parameterIds);
	}

	public FilterDescriptorCollection GetFilterDescriptors()
	{
		if (filterDescriptorIds == null || filterDescriptorCacheInvalidationStamp != filterDescriptorMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (filterDescriptorIds == null || filterDescriptorCacheInvalidationStamp != filterDescriptorMaterializer.CacheInvalidationStamp)
				{
					filterDescriptorIds = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod(base.Id);
					filterDescriptorCacheInvalidationStamp = filterDescriptorMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return filterDescriptorMaterializer.GetUserInputFilterDescriptorCollection(filterDescriptorIds);
	}

	internal FilterDescriptorCollection GetSystemFilterDescriptors()
	{
		if (filterDescriptorIds == null || filterDescriptorCacheInvalidationStamp != filterDescriptorMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (filterDescriptorIds == null || filterDescriptorCacheInvalidationStamp != filterDescriptorMaterializer.CacheInvalidationStamp)
				{
					filterDescriptorIds = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod(base.Id);
					filterDescriptorCacheInvalidationStamp = filterDescriptorMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return filterDescriptorMaterializer.GetSystemFilterDescriptorCollection(filterDescriptorIds);
	}

	public FilterCollection GetFilters(MethodInstance methodInstance)
	{
		FilterDescriptorCollection filterDescriptors = GetFilterDescriptors();
		FilterCollection filterCollection = new FilterCollection();
		foreach (FilterDescriptor item in filterDescriptors)
		{
			FilterBase filterBase = null;
			try
			{
				filterBase = (FilterBase)Activator.CreateInstance(item.FilterType, item, methodInstance);
			}
			catch (TargetInvocationException ex)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987122u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating Filter Type: " + item.FilterType.AssemblyQualifiedName);
					Exception ex2 = ex;
					int num = 1;
					while (ex2 != null)
					{
						PortalLog.LogStringTag(925987123u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
						PortalLog.LogStringTag(925987124u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
						ex2 = ex2.InnerException;
						num = checked(num + 1);
					}
				}
				throw ex.InnerException;
			}
			filterCollection.Add(filterBase);
		}
		return filterCollection;
	}

	public object[] CreateDefaultParameterInstances(MethodInstance forMethodInstance)
	{
		if (forMethodInstance == null)
		{
			throw new ArgumentNullException("forMethodInstance");
		}
		object[] array = null;
		if (forMethodInstance.GetMethod().Id == base.Id)
		{
			ParameterCollection inputParameters = GetInputParameters();
			return CreateDefaultParameterInstancesInternal(forMethodInstance, inputParameters);
		}
		throw new ArgumentException(StringResourceManager.GetString((LocStringId)8940), "forMethodInstance");
	}

	internal object[] CreateDefaultParameterInstancesInternal(MethodInstance forMethodInstance, ParameterCollection inputParameters)
	{
		object[] array = new object[inputParameters.Count];
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			Parameter parameter = inputParameters[i];
			if (parameter.Direction == DirectionType.Out || parameter.Direction == DirectionType.Return)
			{
				array[i] = null;
			}
			else
			{
				array[i] = parameter.CreateDefaultInstanceInternal(forMethodInstance);
			}
		}
		return array;
	}

	protected new void Initialize()
	{
		isStatic = true;
		dataClassId = 0u;
		methodInstanceIds = null;
		methodInstanceCacheInvalidationStamp = uint.MaxValue;
		filterDescriptorIds = null;
		filterDescriptorCacheInvalidationStamp = uint.MaxValue;
		parameterIds = null;
		parameterCacheInvalidationStamp = uint.MaxValue;
	}
}
