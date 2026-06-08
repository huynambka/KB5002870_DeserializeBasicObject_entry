using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(DeviceChannelPanelDesigner))]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:DeviceChannelPanel runat=server></{0}:DeviceChannelPanel>")]
public class DeviceChannelPanel : Panel, INamingContainer, IParserAccessor
{
	private const int MaximumIncludedChannelsStringLength = 1000;

	private string includedChannelsString = string.Empty;

	private HashSet<string> includedChannelsSet = new HashSet<string>();

	private bool shouldRender;

	[Category("Important")]
	public string IncludedChannels
	{
		get
		{
			return includedChannelsString;
		}
		set
		{
			includedChannelsString = value.ToUpperInvariant();
			string[] array = includedChannelsString.Split(',');
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				includedChannelsSet.Add(array[i].Trim());
			}
		}
	}

	private void calculateShouldRender()
	{
		string item = DeviceChannel.GetEffectiveDeviceChannelSafely().ToUpperInvariant();
		shouldRender = includedChannelsSet.Contains(item);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void AddParsedSubObject(object obj)
	{
		calculateShouldRender();
		if (shouldRender)
		{
			base.AddParsedSubObject(obj);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderBeginTag(HtmlTextWriter writer)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderEndTag(HtmlTextWriter writer)
	{
	}
}
