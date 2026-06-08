using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class ActivityIdFilter : SystemFilter
{
	internal const string ActivityIdSlotKey = "BCSActivityId";

	private ITypeDescriptor activityIdTypeDescriptor;

	private bool isString;

	public ActivityIdFilter(IFilterDescriptor fd)
		: base(fd)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		if (base.FilterValuesTDCount != 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ActivityIdFilter_cs0"), new object[2]
			{
				((IMetadataStruct)base.FilterDescriptor).Id,
				base.FilterValuesTDCount
			}), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
		}
		activityIdTypeDescriptor = ((IReadOnlyCollection<ITypeDescriptor>)(object)base.FilterDescriptor.GetTypeDescriptors())[0];
		Type dotNetType = activityIdTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(activityIdTypeDescriptor);
		isString = dotNetType.Equals(typeof(string));
		if (!isString && !dotNetType.Equals(typeof(Guid)))
		{
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ActivityIdFilter_cs1"), (IMetadataObject)(object)base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
		}
	}

	internal static Guid GetActivityId()
	{
		return ULS.CorrelationGetVisibleID();
	}

	internal override void SetValue()
	{
		Guid guid = GetActivityId();
		if (guid == Guid.Empty)
		{
			guid = Guid.NewGuid();
			ULS.SendTraceTag(1714974770u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "New GUID generated ({0}) to be used as Request Id", guid.ToString());
		}
		else
		{
			ULS.SendTraceTag(1714974771u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Activity Id {0} to be used as Request Id", guid.ToString());
		}
		object value = ((!isString) ? ((object)guid) : guid.ToString());
		base[activityIdTypeDescriptor] = value;
	}
}
