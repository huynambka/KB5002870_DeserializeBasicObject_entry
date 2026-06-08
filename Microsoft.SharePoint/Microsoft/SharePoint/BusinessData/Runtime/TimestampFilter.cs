using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003727 RID: 14119
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class TimestampFilter : FilterBase
	{
		// Token: 0x06020A9C RID: 133788 RVA: 0x00B57F44 File Offset: 0x00B56144
		public static TimestampFilter GetTimestampFilter(IMethodInstance methodInstance)
		{
			TimestampFilter timestampFilter = null;
			IMethodInternal methodInternal = methodInstance.GetMethod() as IMethodInternal;
			foreach (IFilterDescriptor filterDescriptor in methodInternal.GetAllFilterDescriptors())
			{
				if (filterDescriptor.FilterType.TypeHandle.Equals(typeof(TimestampFilter).TypeHandle))
				{
					if (timestampFilter != null)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TimeStampFilter_TooMany"), new object[]
						{
							methodInstance.GetMethod().Name,
							methodInstance.GetMethod().GetDataClass().Name,
							methodInstance.GetMethod().GetDataClass().Namespace
						}), filterDescriptor, "FilterType", ExceptionHelper.Instance);
					}
					timestampFilter = new TimestampFilter(filterDescriptor);
				}
			}
			if (timestampFilter != null)
			{
				return timestampFilter;
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TimeStampFilter_NotFound"), new object[]
			{
				methodInstance.Name,
				methodInstance.GetMethod().GetDataClass().Name,
				methodInstance.GetMethod().GetDataClass().Namespace,
				methodInstance.MethodInstanceType.ToString()
			}), typeof(IFilterDescriptor), "FilterType", ExceptionHelper.Instance);
		}

		// Token: 0x06020A9D RID: 133789 RVA: 0x00B580C4 File Offset: 0x00B562C4
		protected TimestampFilter(IFilterDescriptor fd)
			: base(fd)
		{
		}

		// Token: 0x06020A9E RID: 133790 RVA: 0x00B580D0 File Offset: 0x00B562D0
		internal void SetValue(DateTime timeStamp)
		{
			foreach (ITypeDescriptor typeDescriptor in base.FilterDescriptor.GetTypeDescriptors())
			{
				base[typeDescriptor] = timeStamp;
			}
		}
	}
}
