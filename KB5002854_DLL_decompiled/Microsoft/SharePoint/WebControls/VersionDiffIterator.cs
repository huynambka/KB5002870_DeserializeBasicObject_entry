using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class VersionDiffIterator : ListFieldIterator
{
	protected override string DefaultTemplateName
	{
		get
		{
			if (Version > 3)
			{
				return "VersionDiffIterator";
			}
			return "VersionDiffIteratorV3";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (ControlTemplate == null)
		{
			throw new ArgumentException(SPResource.GetString("MissingControlTemplate"));
		}
		if (base.List == null)
		{
			throw new SPException(SPResource.GetString("ListGone"));
		}
		foreach (SPField field in base.Fields)
		{
			if (!field.Hidden && !IsFieldExcluded(field) && !(field.InternalName == "FileLeafRef"))
			{
				string internalName = field.InternalName;
				TemplateContainer templateContainer = new TemplateContainer();
				Controls.Add(templateContainer);
				templateContainer.ControlMode = SPControlMode.Display;
				ControlTemplate.InstantiateIn(templateContainer);
				VersionDiff versionDiff = (VersionDiff)templateContainer.FindControl("VersionDiffControl");
				if (versionDiff != null)
				{
					versionDiff.FieldName = internalName;
					versionDiff.FieldTitle = field.Title;
				}
			}
		}
	}
}
