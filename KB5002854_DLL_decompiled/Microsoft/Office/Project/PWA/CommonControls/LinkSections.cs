using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LinkSections : FeatureLinkSections
{
	private IList<SectionDefinition> _sectionDefinitions = new List<SectionDefinition>();

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override IList<LinkSection> ReadLinkSections()
	{
		return (from sectionDefinition in _sectionDefinitions
			where sectionDefinition.IsVisible
			select sectionDefinition.SectionControl).ToList();
	}

	public void SetSections(IList<SectionDefinition> sectionDefinitions)
	{
		_sectionDefinitions = sectionDefinitions;
	}
}
