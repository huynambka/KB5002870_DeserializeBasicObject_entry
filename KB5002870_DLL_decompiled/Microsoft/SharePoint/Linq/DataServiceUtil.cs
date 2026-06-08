using System;
using System.Collections.Generic;
using System.Data.Services.Providers;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Linq;

internal static class DataServiceUtil
{
	private static bool initialized;

	private static bool dataServiceEnabled;

	private static PropertyInfo dataServiceEntityProperties;

	private static MethodInfo lateBoundGetValue;

	private static MethodInfo lateBoundGetSequenceValue;

	private static MethodInfo lateBoundTypeIs;

	private static MethodInfo lateBoundConvert;

	private static MethodInfo dataServiceUtilGetValue;

	private static MethodInfo dataServiceUtilGetSequenceValue;

	private static MethodInfo dataServiceUtilTypeIs;

	private static MethodInfo dataServiceUtilConvert;

	internal static bool DataServiceEnabled
	{
		get
		{
			if (!initialized)
			{
				try
				{
					Assembly assembly = Assembly.Load("System.Data.Services, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
					dataServiceEnabled = null != assembly && null != assembly.GetType("System.Data.Services.Providers.IDataServiceMetadataProvider");
				}
				catch (FileNotFoundException)
				{
				}
				catch (FileLoadException)
				{
				}
				catch (BadImageFormatException)
				{
				}
				finally
				{
					initialized = true;
				}
			}
			return dataServiceEnabled;
		}
	}

	internal static PropertyInfo DataServiceEntityProperties
	{
		get
		{
			if (null == dataServiceEntityProperties)
			{
				dataServiceEntityProperties = OpUtil.GetPropertyOperator(() => new DataServiceEntity().Properties);
			}
			return dataServiceEntityProperties;
		}
	}

	internal static MethodInfo LateBoundGetValue
	{
		get
		{
			if (null == lateBoundGetValue)
			{
				lateBoundGetValue = OpUtil.GetMethodOperator(() => DataServiceProviderMethods.GetValue(null, null));
			}
			return lateBoundGetValue;
		}
	}

	internal static MethodInfo LateBoundGetSequenceValue
	{
		get
		{
			if (null == lateBoundGetSequenceValue)
			{
				lateBoundGetSequenceValue = OpUtil.GetMethodOperator(() => DataServiceProviderMethods.GetSequenceValue<int>(null, null));
			}
			return lateBoundGetSequenceValue;
		}
	}

	internal static MethodInfo LateBoundTypeIs
	{
		get
		{
			if (null == lateBoundTypeIs)
			{
				lateBoundTypeIs = OpUtil.GetMethodOperator(() => DataServiceProviderMethods.TypeIs(null, null));
			}
			return lateBoundTypeIs;
		}
	}

	internal static MethodInfo LateBoundConvert
	{
		get
		{
			if (null == lateBoundConvert)
			{
				lateBoundConvert = OpUtil.GetMethodOperator(() => DataServiceProviderMethods.Convert(null, null));
			}
			return lateBoundConvert;
		}
	}

	internal static MethodInfo DataServiceUtilGetValue
	{
		get
		{
			if (null == dataServiceUtilGetValue)
			{
				dataServiceUtilGetValue = OpUtil.GetMethodOperator(() => GetValue(null, null));
			}
			return dataServiceUtilGetValue;
		}
	}

	internal static MethodInfo DataServiceUtilGetSequenceValue
	{
		get
		{
			if (null == dataServiceUtilGetSequenceValue)
			{
				dataServiceUtilGetSequenceValue = OpUtil.GetMethodOperator(() => GetSequenceValue<int>(null, null));
			}
			return dataServiceUtilGetSequenceValue;
		}
	}

	internal static MethodInfo DataServiceUtilTypeIs
	{
		get
		{
			if (null == dataServiceUtilTypeIs)
			{
				dataServiceUtilTypeIs = OpUtil.GetMethodOperator(() => TypeIs(null, null));
			}
			return dataServiceUtilTypeIs;
		}
	}

	internal static MethodInfo DataServiceUtilConvert
	{
		get
		{
			if (null == dataServiceUtilConvert)
			{
				dataServiceUtilConvert = OpUtil.GetMethodOperator(() => Convert(null, null));
			}
			return dataServiceUtilConvert;
		}
	}

	internal static string GetResourcePropertyName(object resourceProperty)
	{
		return ((ResourceProperty)resourceProperty).Name;
	}

	internal static object GetValue(object target, ResourceProperty resourceProperty)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		if (resourceProperty == null)
		{
			throw new ArgumentNullException("resourceProperty");
		}
		DataServiceEntity dataServiceEntity = (DataServiceEntity)target;
		object obj = dataServiceEntity.Properties[resourceProperty.Name];
		if (obj != null)
		{
			if (obj is EntityRef<DataServiceEntity> entityRef)
			{
				return entityRef.GetEntity();
			}
			if (obj is DataFile dataFile)
			{
				return dataFile.GetName();
			}
		}
		return obj;
	}

	internal static IEnumerable<T> GetSequenceValue<T>(object target, ResourceProperty resourceProperty)
	{
		return (IEnumerable<T>)GetValue(target, resourceProperty);
	}

	internal static bool TypeIs(object target, ResourceType resourceType)
	{
		if (resourceType == null)
		{
			throw new ArgumentNullException("resourceType");
		}
		DataServiceResourceType dataServiceResourceType = resourceType as DataServiceResourceType;
		if (target == null)
		{
			return false;
		}
		DataServiceEntity dataServiceEntity = target as DataServiceEntity;
		return dataServiceEntity.Token == dataServiceResourceType.Token;
	}

	internal static object Convert(object target, ResourceType resourceType)
	{
		if (resourceType == null)
		{
			throw new ArgumentNullException("resourceType");
		}
		DataServiceResourceType dataServiceResourceType = resourceType as DataServiceResourceType;
		if (target == null)
		{
			return null;
		}
		DataServiceEntity dataServiceEntity = target as DataServiceEntity;
		if (dataServiceEntity.Token != dataServiceResourceType.Token)
		{
			ULS.SendTraceTag(6875159u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Entity type '{0}' does not match resource type '{1}'", new object[2] { dataServiceEntity.Token, dataServiceResourceType.Token });
			throw new InvalidCastException(Resources.GetString("InvalidCast", dataServiceResourceType.FullName));
		}
		return target;
	}
}
