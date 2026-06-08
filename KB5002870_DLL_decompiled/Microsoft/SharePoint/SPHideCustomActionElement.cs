using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

internal class SPHideCustomActionElement : SPElementDefinition
{
	internal const string c_attrHideActionId = "HideActionId";

	internal const string c_attrUIVersion = "UIVersion";

	public string Location => GetRootAttrVal("Location");

	public string HideActionId => GetRootAttrVal("HideActionId");

	public string GroupId => GetRootAttrVal("GroupId");

	public static string RootTag => "HideCustomAction";

	public override string UIVersion => GetRootAttrVal("UIVersion");
}
