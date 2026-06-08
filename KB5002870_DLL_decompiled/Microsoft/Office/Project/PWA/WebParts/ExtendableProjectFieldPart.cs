using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ExtendableProjectFieldPart : ProjectFieldPartBase
{
	protected sealed override string TemplateId => typeof(ProjectFieldPart).Name;

	[Personalizable(PersonalizationScope.Shared)]
	[TypeConverter(typeof(ProjectFieldPartConverter))]
	[WebBrowsable(false)]
	public sealed override Guid[] FieldList
	{
		get
		{
			Guid[] array = CustomFieldList();
			if (array != null)
			{
				return array;
			}
			return base.FieldList;
		}
		set
		{
			base.FieldList = value;
		}
	}

	protected virtual Guid[] CustomFieldList()
	{
		return null;
	}

	protected virtual ITemplate WebPartTemplate()
	{
		return null;
	}

	protected sealed override ITemplate GetWebPartTemplate()
	{
		ITemplate template = WebPartTemplate();
		if (template != null)
		{
			return template;
		}
		return base.GetWebPartTemplate();
	}
}
