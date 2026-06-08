using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PickerItem
{
	private int m_order;

	private string m_id;

	private string m_name;

	private string m_descriptionHtml;

	private string m_group;

	public int Order => m_order;

	public string Id => m_id;

	public string Name => m_name;

	public string DescriptionHtml => m_descriptionHtml;

	public string Group => m_group;

	internal PickerItem()
	{
	}

	internal PickerItem(int order, string id, string name, string descriptionHtml, string group)
	{
		m_order = order;
		m_id = id;
		m_name = name;
		m_descriptionHtml = descriptionHtml;
		m_group = group;
	}
}
