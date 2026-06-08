using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SiteRegCatPicker : InputFormCategoryPicker
{
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	internal static SPList GetList(HttpRequest request)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		SPWeb val = null;
		val = SPControl.GetContextWeb(HttpContext.Current);
		if (request.Params.Get("Data") != null)
		{
			string text = request.Params.Get("Data").ToString();
			return val.Lists[text];
		}
		string leftPart = request.Url.GetLeftPart(UriPartial.Path);
		string[] array = leftPart.Split('/');
		checked
		{
			int num = array.Length - 2;
			int num2 = array.Length - 3;
			string value = array[num2] + "/" + array[num];
			val.Lists.IncludeRootFolder = true;
			foreach (SPList item in (SPBaseCollection)val.Lists)
			{
				SPList val2 = item;
				if (val2.RootFolder.Url.Equals(value))
				{
					return val2;
				}
			}
			return null;
		}
	}
}
