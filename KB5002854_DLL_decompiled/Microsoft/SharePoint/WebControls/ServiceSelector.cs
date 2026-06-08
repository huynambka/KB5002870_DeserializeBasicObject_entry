using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebControls;

public class ServiceSelector : PersistedObjectContextSelector<SPService>
{
	protected override string NavigateUrl => "/_admin/SelectService.aspx";

	protected override string TypeName => SPResource.GetString("ServiceTypeName", new object[0]);

	public override string CurrentName
	{
		get
		{
			if ((SPPersistedObject)(object)((ContextSelector<SPService>)(object)this).CurrentItem != (SPPersistedObject)null)
			{
				return ((SPPersistedObject)((ContextSelector<SPService>)(object)this).CurrentItem).TypeName;
			}
			return string.Empty;
		}
	}

	protected override string Key => "ServiceId";

	public ServiceSelector()
	{
		((ContextSelector<SPService>)(object)this).DialogHeight = uint.Parse(SPResource.GetString("SiteSelectorHeight", new object[0]), NumberFormatInfo.InvariantInfo);
		((ContextSelector<SPService>)(object)this).DialogWidth = uint.Parse(SPResource.GetString("SiteSelectorWidth", new object[0]), NumberFormatInfo.InvariantInfo);
	}
}
