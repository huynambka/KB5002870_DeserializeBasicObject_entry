using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SnippetMasterPage : MasterPage
{
	private Component componentObject;

	internal Component ComponentObject
	{
		get
		{
			return componentObject;
		}
		set
		{
			componentObject = value;
		}
	}

	public SnippetMasterPage()
	{
		if (SPContext.Current != null)
		{
			base.MasterPageFile = SPContext.Current.Web.MasterUrl;
		}
		ComponentObject = new Component();
	}
}
