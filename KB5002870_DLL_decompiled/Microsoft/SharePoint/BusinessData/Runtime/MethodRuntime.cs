using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class MethodRuntime
{
	private static MethodRuntime instance;

	private static object sync = new object();

	public static MethodRuntime Instance
	{
		get
		{
			if (instance == null)
			{
				lock (sync)
				{
					if (instance == null)
					{
						instance = new MethodRuntime();
					}
				}
			}
			return instance;
		}
	}

	protected MethodRuntime()
	{
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public IFilterCollection GetFilters(IMethod thisMethod, IMethodInstance methodInstance)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		IFilterDescriptorCollection filterDescriptors = thisMethod.GetFilterDescriptors();
		FilterCollection filterCollection = new FilterCollection();
		foreach (IFilterDescriptor item in (IEnumerable<IFilterDescriptor>)filterDescriptors)
		{
			if (!item.FilterType.IsSubclassOf(typeof(UserInputFilter)) && (int)item.Type != 16 && (int)item.Type != 15 && (int)item.Type != 17 && (int)item.Type != 18)
			{
				continue;
			}
			FilterBase filterBase = null;
			try
			{
				filterBase = (FilterBase)Activator.CreateInstance(item.FilterType, item, methodInstance);
			}
			catch (TargetInvocationException ex)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating Filter Type: " + item.FilterType.AssemblyQualifiedName);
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
			filterCollection.Add((IFilter)(object)filterBase);
		}
		return (IFilterCollection)(object)filterCollection;
	}

	public object[] CreateDefaultParameterInstances(IMethod thisMethod, IMethodInstance forMethodInstance)
	{
		if (forMethodInstance == null)
		{
			throw new ArgumentNullException("forMethodInstance");
		}
		object[] array = null;
		if (((IMetadataStruct)forMethodInstance.GetMethod()).Id == ((IMetadataStruct)thisMethod).Id)
		{
			IMethodInternal methodInternal = thisMethod as IMethodInternal;
			IParameterCollection parameters = thisMethod.GetParameters();
			return methodInternal.CreateDefaultParameterInstancesInternal(forMethodInstance, parameters);
		}
		throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Method_cs0"), "forMethodInstance");
	}

	public object[] CreateDefaultParameterInstancesInternal(IMethod thisMethod, IMethodInstance forMethodInstance, IParameterCollection parameters)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		parameters = thisMethod.GetParameters();
		object[] array = new object[((IReadOnlyCollection<IParameter>)(object)parameters).Count];
		int num = 0;
		IParameter val = null;
		foreach (IParameter item in (IEnumerable<IParameter>)parameters)
		{
			if ((int)item.Direction == 2 || (int)item.Direction == 4)
			{
				array[item.OrdinalNumber] = null;
			}
			else
			{
				IParameterInternal parameterInternal = item as IParameterInternal;
				array[item.OrdinalNumber] = parameterInternal.CreateDefaultInstanceInternal(forMethodInstance);
			}
			if ((int)item.Direction == 4)
			{
				num++;
				val = item;
			}
		}
		if (num > 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_MultipleReturnParameters_AtRuntime"), new object[3]
			{
				((IMetadataStruct)thisMethod).Name,
				((IMetadataStruct)thisMethod.GetDataClass()).Name,
				thisMethod.GetDataClass().Namespace
			}), (IMetadataObject)(object)val, "DirectionType", ExceptionHelper.Instance);
		}
		return array;
	}

	public IParameterCollection GetNonReturnParameters(IMethod @this)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		ParameterCollection parameterCollection = new ParameterCollection();
		foreach (IParameter item in (IEnumerable<IParameter>)@this.GetParameters())
		{
			if ((int)item.Direction != 4 && (int)item.Direction != 2)
			{
				parameterCollection.Add(item);
			}
		}
		return (IParameterCollection)(object)parameterCollection;
	}
}
