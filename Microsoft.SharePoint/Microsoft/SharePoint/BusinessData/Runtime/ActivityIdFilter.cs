using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036EA RID: 14058
	internal class ActivityIdFilter : SystemFilter
	{
		// Token: 0x06020837 RID: 133175 RVA: 0x00B42C40 File Offset: 0x00B40E40
		public ActivityIdFilter(IFilterDescriptor fd)
			: base(fd)
		{
			if (base.FilterValuesTDCount != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ActivityIdFilter_cs0"), new object[]
				{
					base.FilterDescriptor.Id,
					base.FilterValuesTDCount
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			this.activityIdTypeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
			Type dotNetType = this.activityIdTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(this.activityIdTypeDescriptor);
			this.isString = dotNetType.Equals(typeof(string));
			if (!this.isString && !dotNetType.Equals(typeof(Guid)))
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ActivityIdFilter_cs1"), base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
			}
		}

		// Token: 0x06020838 RID: 133176 RVA: 0x00B42D3D File Offset: 0x00B40F3D
		internal static Guid GetActivityId()
		{
			return ULS.CorrelationGetVisibleID();
		}

		// Token: 0x06020839 RID: 133177 RVA: 0x00B42D44 File Offset: 0x00B40F44
		internal override void SetValue()
		{
			Guid guid = ActivityIdFilter.GetActivityId();
			if (guid == Guid.Empty)
			{
				guid = Guid.NewGuid();
				ULS.SendTraceTag(1714974770U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "New GUID generated ({0}) to be used as Request Id", new object[] { guid.ToString() });
			}
			else
			{
				ULS.SendTraceTag(1714974771U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Activity Id {0} to be used as Request Id", new object[] { guid.ToString() });
			}
			object obj;
			if (this.isString)
			{
				obj = guid.ToString();
			}
			else
			{
				obj = guid;
			}
			base[this.activityIdTypeDescriptor] = obj;
		}

		// Token: 0x0401A951 RID: 108881
		internal const string ActivityIdSlotKey = "BCSActivityId";

		// Token: 0x0401A952 RID: 108882
		private ITypeDescriptor activityIdTypeDescriptor;

		// Token: 0x0401A953 RID: 108883
		private bool isString;
	}
}
