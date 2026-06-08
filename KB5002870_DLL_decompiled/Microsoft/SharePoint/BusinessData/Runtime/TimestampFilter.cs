using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class TimestampFilter : FilterBase
{
	public static TimestampFilter GetTimestampFilter(IMethodInstance methodInstance)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		TimestampFilter timestampFilter = null;
		IMethodInternal methodInternal = methodInstance.GetMethod() as IMethodInternal;
		foreach (IFilterDescriptor item in (IEnumerable<IFilterDescriptor>)methodInternal.GetAllFilterDescriptors())
		{
			if (item.FilterType.TypeHandle.Equals(typeof(TimestampFilter).TypeHandle))
			{
				if (timestampFilter != null)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TimeStampFilter_TooMany"), new object[3]
					{
						((IMetadataStruct)methodInstance.GetMethod()).Name,
						((IMetadataStruct)methodInstance.GetMethod().GetDataClass()).Name,
						methodInstance.GetMethod().GetDataClass().Namespace
					}), (IMetadataObject)(object)item, "FilterType", ExceptionHelper.Instance);
				}
				timestampFilter = new TimestampFilter(item);
			}
		}
		if (timestampFilter != null)
		{
			return timestampFilter;
		}
		throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TimeStampFilter_NotFound"), ((IMetadataStruct)methodInstance).Name, ((IMetadataStruct)methodInstance.GetMethod().GetDataClass()).Name, methodInstance.GetMethod().GetDataClass().Namespace, ((object)methodInstance.MethodInstanceType).ToString()), typeof(IFilterDescriptor), "FilterType", ExceptionHelper.Instance);
	}

	protected TimestampFilter(IFilterDescriptor fd)
		: base(fd)
	{
	}

	internal void SetValue(DateTime timeStamp)
	{
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)base.FilterDescriptor.GetTypeDescriptors())
		{
			base[item] = timeStamp;
		}
	}
}
