using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023F5 RID: 9205
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class VersionDiffIterator : ListFieldIterator
	{
		// Token: 0x17006C58 RID: 27736
		// (get) Token: 0x060169A3 RID: 92579 RVA: 0x008A3BE8 File Offset: 0x008A1DE8
		protected override string DefaultTemplateName
		{
			get
			{
				if (this.Version > 3)
				{
					return "VersionDiffIterator";
				}
				return "VersionDiffIteratorV3";
			}
		}

		// Token: 0x060169A4 RID: 92580 RVA: 0x008A3C00 File Offset: 0x008A1E00
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.ControlTemplate == null)
			{
				throw new ArgumentException(SPResource.GetString("MissingControlTemplate", new object[0]));
			}
			if (base.List == null)
			{
				throw new SPException(SPResource.GetString("ListGone", new object[0]));
			}
			foreach (object obj in base.Fields)
			{
				SPField spfield = (SPField)obj;
				if (!spfield.Hidden && !this.IsFieldExcluded(spfield) && !(spfield.InternalName == "FileLeafRef"))
				{
					string internalName = spfield.InternalName;
					TemplateContainer templateContainer = new TemplateContainer();
					this.Controls.Add(templateContainer);
					templateContainer.ControlMode = SPControlMode.Display;
					this.ControlTemplate.InstantiateIn(templateContainer);
					VersionDiff versionDiff = (VersionDiff)templateContainer.FindControl("VersionDiffControl");
					if (versionDiff != null)
					{
						versionDiff.FieldName = internalName;
						versionDiff.FieldTitle = spfield.Title;
					}
				}
			}
		}
	}
}
