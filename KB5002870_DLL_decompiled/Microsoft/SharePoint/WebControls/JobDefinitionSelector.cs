using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebControls;

public sealed class JobDefinitionSelector : PersistedObjectContextSelector<SPJobDefinition>
{
	protected override string NavigateUrl => "/_admin/SelectJobDefinition.aspx";

	protected override string TypeName => SPResource.GetString("JobDefinitionTypeName", new object[0]);

	public override string CurrentName
	{
		get
		{
			if ((SPPersistedObject)(object)((ContextSelector<SPJobDefinition>)(object)this).CurrentItem != (SPPersistedObject)null)
			{
				return ((SPPersistedObject)((ContextSelector<SPJobDefinition>)(object)this).CurrentItem).DisplayName;
			}
			return string.Empty;
		}
	}

	protected override string Key => "JobId";

	public JobDefinitionSelector()
	{
		((ContextSelector<SPJobDefinition>)(object)this).DialogHeight = uint.Parse(SPResource.GetString("SiteSelectorHeight", new object[0]), NumberFormatInfo.InvariantInfo);
		((ContextSelector<SPJobDefinition>)(object)this).DialogWidth = uint.Parse(SPResource.GetString("SiteSelectorWidth", new object[0]), NumberFormatInfo.InvariantInfo);
	}
}
