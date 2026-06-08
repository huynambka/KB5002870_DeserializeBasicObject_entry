using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class TimerJobsControl : UserControl
{
	protected AdministrationDataSourceControl TimerJobsDS;

	protected SPGridView GvItems;

	public int PageSize
	{
		get
		{
			EnsureChildControls();
			return ((GridView)(object)GvItems).PageSize;
		}
		set
		{
			EnsureChildControls();
			((GridView)(object)GvItems).PageSize = value;
		}
	}

	public string WebApplicationControlId
	{
		get
		{
			if (ViewState["WebApplicationControlId"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["WebApplicationControlId"] = value;
		}
	}

	public string WebApplicationPropertyName
	{
		get
		{
			if (ViewState["WebApplicationPropertyName"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["WebApplicationPropertyName"] = value;
		}
	}

	public string ServiceControlId
	{
		get
		{
			if (ViewState["ServiceControlId"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["ServiceControlId"] = value;
		}
	}

	public string ServicePropertyName
	{
		get
		{
			if (ViewState["ServicePropertyName"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["ServicePropertyName"] = value;
		}
	}

	public string ServerControlId
	{
		get
		{
			if (ViewState["ServerControlId"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["ServerControlId"] = value;
		}
	}

	public string ServerPropertyName
	{
		get
		{
			if (ViewState["ServerPropertyName"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["ServerPropertyName"] = value;
		}
	}

	public string JobDefinitionControlId
	{
		get
		{
			if (ViewState["JobDefinitionControlId"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["JobDefinitionControlId"] = value;
		}
	}

	public string JobDefinitionPropertyName
	{
		get
		{
			if (ViewState["JobDefinitionPropertyName"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["JobDefinitionPropertyName"] = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!string.IsNullOrEmpty(WebApplicationControlId))
		{
			TimerJobsDS.SelectParameters.Add(new MasterPageControlParameter("WebApplicationId", WebApplicationControlId, WebApplicationPropertyName));
		}
		if (!string.IsNullOrEmpty(ServiceControlId))
		{
			TimerJobsDS.SelectParameters.Add(new MasterPageControlParameter("ServiceId", ServiceControlId, ServicePropertyName));
		}
		if (!string.IsNullOrEmpty(ServerControlId))
		{
			TimerJobsDS.SelectParameters.Add(new MasterPageControlParameter("ServerId", ServerControlId, ServerPropertyName));
		}
		if (!string.IsNullOrEmpty(JobDefinitionControlId))
		{
			TimerJobsDS.SelectParameters.Add(new MasterPageControlParameter("JobId", JobDefinitionControlId, JobDefinitionPropertyName));
		}
	}
}
