using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DocumentLibraryFields : FormComponent
{
	protected override string DefaultTemplateName => "FileFormFields";

	protected override string DefaultAlternateTemplateName => "FolderFormFields";

	public override bool ComponentRequiresPostback => false;

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ItemContext.InSavePostBack)
			{
				return false;
			}
			if (!base.ItemContext.FormContext.IsFolder && base.List != null && base.List.BaseType != SPBaseType.DocumentLibrary)
			{
				return false;
			}
			SPContentTypeId parent = base.ItemContext.ListItem.ContentTypeId.Parent;
			if (parent.Equals(SPBuiltInContentTypeId.Message) || parent.Equals(SPBuiltInContentTypeId.Discussion))
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	protected override ITemplate ControlTemplate
	{
		get
		{
			if (base.ItemContext.FormContext.IsFolder)
			{
				return base.AlternateTemplate;
			}
			return base.Template;
		}
	}
}
