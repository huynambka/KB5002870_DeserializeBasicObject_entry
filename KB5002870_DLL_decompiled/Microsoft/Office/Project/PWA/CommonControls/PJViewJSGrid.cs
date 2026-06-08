using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PJViewJSGrid : PJJSGrid
{
	private DataSet _availableReports;

	private DataTable _availableViews;

	private ViewConstants.ViewType _viewType;

	protected Guid tsProjectUid = Guid.Empty;

	public DataSet AvailableReports
	{
		get
		{
			if (_availableReports == null)
			{
				_availableReports = base.PjContext.PSI.PWAWebService.ViewGetViewReportsByType(ViewType, TSProjectUid);
			}
			return _availableReports;
		}
	}

	public DataTable AvailableViews
	{
		get
		{
			if (_availableViews == null)
			{
				if (AvailableReports == null)
				{
					ULS.SendTraceTag(1594894u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PJViewJSGrid.AvailableReports == null");
				}
				else if (AvailableReports.Tables.Count == 0)
				{
					ULS.SendTraceTag(1594895u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PJViewJSGrid.AvailableReports.Tables.Count == 0");
				}
				else
				{
					try
					{
						_availableViews = AvailableReports.Tables[0];
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(1594896u, ULSCat.msoulscat_PS_ProjectWebAccess, ex);
					}
				}
				if (_availableViews == null)
				{
					_availableViews = new DataTable();
				}
			}
			return _availableViews;
		}
	}

	public string ViewReports { get; set; }

	public override string SPRibbonScript
	{
		get
		{
			string ribbonComponentFullyQualifiedClassName = base.RibbonComponentFullyQualifiedClassName;
			string ribbonComponentInstanceName = base.RibbonComponentInstanceName;
			if (ribbonComponentFullyQualifiedClassName == null)
			{
				return null;
			}
			return string.Format(CultureInfo.InvariantCulture, "\r\n                    ExecuteOrDelayUntilScriptLoaded(function() {{\r\n                        var {0} = new {1}(unescape('{2}'), {4}unescape('{5}'){6});          \r\n                        window['{0}'] = {0};\r\n                        ProjectServer.Ribbon.ProjectServerPageManager.get_instance().addPageComponent({0});\r\n                        {3}\r\n                    }}, '{7}');\r\n                    ", ribbonComponentInstanceName, ribbonComponentFullyQualifiedClassName, PJUtility.PJEscape(ViewReports), (base.RibbonContextualGroup != null && !base.RibbonContextualGroup.NormalizeGroup) ? PJUtility.FormatString("ProjectServer.Ribbon.ProjectServerPageManager.get_instance().addContextualGroup('{0}');", base.RibbonContextualGroup.GetId()) : string.Empty, string.IsNullOrEmpty(base.WebpartComponentId) ? string.Empty : ("'" + base.WebpartComponentId + "', "), PJUtility.PJEscape(base.PsiUrl), string.IsNullOrEmpty(base.RibbonComponentCustomConstructorArgs) ? "" : ("," + base.RibbonComponentCustomConstructorArgs), base.SatelliteImplementation);
		}
	}

	public ViewConstants.ViewType ViewType
	{
		get
		{
			return _viewType;
		}
		set
		{
			_viewType = value;
		}
	}

	public Guid TSProjectUid
	{
		get
		{
			return tsProjectUid;
		}
		set
		{
			tsProjectUid = value;
		}
	}

	public Guid DefaultViewId { get; set; }

	public JSGridViewPropertyGroup ViewPropertyGroup
	{
		get
		{
			if (base.PropertyGroup == null)
			{
				base.PropertyGroup = new JSGridViewPropertyGroup();
			}
			return (JSGridViewPropertyGroup)base.PropertyGroup;
		}
		set
		{
			base.PropertyGroup = value;
		}
	}

	public event EventHandler<EventArgs> OnPropertyGroupPostInitialize;

	protected override void PropertyGroupPostInitialize()
	{
		InitializeViewUid();
		ViewPropertyGroup.ViewType = ViewType.ToString();
		ViewPropertyGroup.TSProjectUid = TSProjectUid;
		if (this.OnPropertyGroupPostInitialize != null)
		{
			this.OnPropertyGroupPostInitialize(this, null);
		}
	}

	public void InitializeViewUid()
	{
		if (ViewPropertyGroup is ProjectCenterPropertyGroup projectCenterPropertyGroup && ViewPropertyGroup.ViewUid == Guid.Empty)
		{
			projectCenterPropertyGroup.ShowRollups = false;
			projectCenterPropertyGroup.ShowGanttChart = false;
		}
		ViewPropertyGroup.ViewUid = DetermineViewUid(ViewPropertyGroup.ViewUid, DefaultViewId);
		ViewPropertyGroup.DefaultViewUid = DefaultViewId;
	}

	private Guid ValidateView(Guid ViewUid)
	{
		if (_availableViews == null)
		{
			return ViewUid;
		}
		if (!AvailableViews.AsEnumerable().Any((DataRow row) => row.Field<Guid>("WVIEW_UID") == ViewUid))
		{
			if (AvailableViews.Rows.Count > 0)
			{
				return new Guid(AvailableViews.Rows[0]["WVIEW_UID"].ToString());
			}
			return Guid.Empty;
		}
		return ViewUid;
	}

	private Guid DetermineViewUid(Guid persistedViewUid, Guid defaultViewUid)
	{
		if (persistedViewUid != Guid.Empty)
		{
			return ValidateView(persistedViewUid);
		}
		if (defaultViewUid != Guid.Empty)
		{
			return ValidateView(defaultViewUid);
		}
		return Guid.Empty;
	}
}
