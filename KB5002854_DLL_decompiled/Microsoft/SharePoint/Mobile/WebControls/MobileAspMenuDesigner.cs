using System;
using System.Security.Permissions;
using System.Web.UI.Design.WebControls;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class MobileAspMenuDesigner : MenuDesigner
{
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void DataBind(BaseDataBoundControl dataBoundControl)
	{
		try
		{
			dataBoundControl.DataBind();
		}
		catch
		{
			base.DataBind(dataBoundControl);
			throw;
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override string GetDesignTimeHtml()
	{
		MobileAspMenu mobileAspMenu = (MobileAspMenu)base.ViewControl;
		int maximumDynamicDisplayLevels = mobileAspMenu.MaximumDynamicDisplayLevels;
		string empty = string.Empty;
		try
		{
			return base.GetDesignTimeHtml();
		}
		catch (Exception e)
		{
			empty = GetErrorDesignTimeHtml(e);
			throw;
		}
		finally
		{
			mobileAspMenu.MaximumDynamicDisplayLevels = maximumDynamicDisplayLevels;
		}
	}
}
