using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ViewPart : PWAPart
{
	protected List<PWAViewReportField> _ViewFields;

	protected PWAViewManager _ViewManager;

	protected DataTable AvailableViews;

	protected Guid _ViewID = Guid.Empty;

	protected Guid _ViewTimeStamp = Guid.Empty;

	protected string _TabSelectedAlias = string.Empty;

	protected bool _TabExpandedStatus;

	protected bool _ShowViewButtons = true;

	public abstract ViewConstants.ViewType ViewType { get; }

	public abstract string GridClientId { get; }

	protected virtual string KeyColumn => string.Empty;

	protected virtual string GroupColumn => string.Empty;

	protected virtual string ViewDropDownFunction => "WebPart" + ((Control)(object)this).ClientID + "_ChangeView(this.value)";

	protected virtual Guid? DefaultViewId => null;

	[Browsable(false)]
	[DefaultValue(typeof(Guid))]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public virtual Guid ViewID
	{
		get
		{
			return _ViewID;
		}
		set
		{
			if (_ViewID != value)
			{
				_ViewID = value;
				((WebPart)this).SaveProperties = EnablePersonalization;
			}
		}
	}

	[Browsable(false)]
	[DefaultValue(typeof(Guid))]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public virtual Guid ViewTimeStamp
	{
		get
		{
			return _ViewTimeStamp;
		}
		set
		{
			if (_ViewTimeStamp != value)
			{
				_ViewTimeStamp = value;
				((WebPart)this).SaveProperties = EnablePersonalization;
			}
		}
	}

	[Browsable(false)]
	[PWAClientPersistable]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public virtual string TabSelectedAlias
	{
		get
		{
			return _TabSelectedAlias;
		}
		set
		{
			if (_TabSelectedAlias != value)
			{
				_TabSelectedAlias = value;
				((WebPart)this).SaveProperties = EnablePersonalization;
			}
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[PWAClientPersistable]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public virtual bool TabExpandedStatus
	{
		get
		{
			return _TabExpandedStatus;
		}
		set
		{
			if (_TabExpandedStatus != value)
			{
				_TabExpandedStatus = value;
				((WebPart)this).SaveProperties = EnablePersonalization;
			}
		}
	}

	[Browsable(false)]
	[DefaultValue(true)]
	[PWAClientPersistable]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public virtual bool ShowViewButtons
	{
		get
		{
			return _ShowViewButtons;
		}
		set
		{
			if (_ShowViewButtons != value)
			{
				_ShowViewButtons = value;
				((WebPart)this).SaveProperties = EnablePersonalization;
			}
		}
	}

	protected abstract void InitViewManager();

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveViewState()
	{
		return new object[2]
		{
			((WebControl)(object)this).SaveViewState(),
			_ViewFields
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadViewState(object savedState)
	{
		object[] array = (object[])savedState;
		((WebPart)this).LoadViewState(array[0]);
		if (array[1] is List<PWAViewReportField> viewFields)
		{
			_ViewFields = viewFields;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		InitViewManagerInternal();
		if (((Control)(object)this).Page != null)
		{
			((Control)(object)this).Page.Error += Page_Error;
		}
	}

	private void Page_Error(object sender, EventArgs e)
	{
		PJUtility.HandlePageError();
	}

	protected virtual void InitToolbar()
	{
	}

	protected virtual void InitViewDropdown()
	{
	}

	protected virtual void InitTabStrip()
	{
	}

	protected override void InitUITemplate()
	{
		base.InitUITemplate();
	}

	protected virtual void InitPropertiesFromView()
	{
	}

	private DataTable GetAvailableViews()
	{
		DataSet dataSet = PjContext.PSI.PWAWebService.ViewGetViewReportsByType(ViewType, Guid.Empty);
		return dataSet.Tables[0];
	}

	private bool IsValidView(Guid viewUid)
	{
		if (viewUid != Guid.Empty)
		{
			return AvailableViews.Rows.Find(new object[1] { viewUid }) != null;
		}
		return false;
	}

	protected virtual void InitViewManagerInternal()
	{
		_ViewManager = new PWAViewManager(PjContext);
		if (ViewType != ViewConstants.ViewType.NONE)
		{
			AvailableViews = GetAvailableViews();
			try
			{
				string text = ((Control)(object)this).Page.Request["WebPartID"];
				string text2 = ((Control)(object)this).Page.Request["ViewID"];
				if (!string.IsNullOrEmpty(text) && string.Compare(text, ((Control)(object)this).ClientID, StringComparison.OrdinalIgnoreCase) == 0 && !string.IsNullOrEmpty(text2) && string.Compare(ViewID.ToString(string.Empty, CultureInfo.InvariantCulture), text2, StringComparison.OrdinalIgnoreCase) != 0)
				{
					ViewID = new Guid(((Control)(object)this).Page.Request["ViewID"]);
				}
				if (!IsValidView(ViewID))
				{
					ViewID = Guid.Empty;
				}
				if (ViewID == Guid.Empty)
				{
					SetToDefaultView();
				}
			}
			catch
			{
				SetToDefaultView();
			}
		}
		InitViewManager();
		if (ViewTimeStamp != _ViewManager.TimeStampUID)
		{
			InitPropertiesFromView();
			ViewTimeStamp = _ViewManager.TimeStampUID;
			if (!((Control)(object)this).Page.IsPostBack)
			{
				_ = ((Control)(object)this).Page.Request.HttpMethod == "GET";
			}
		}
	}

	private void SetToDefaultView()
	{
		if (AvailableViews.Rows.Count != 0)
		{
			ViewID = ((DefaultViewId.HasValue && IsValidView(DefaultViewId.Value)) ? DefaultViewId.Value : ((Guid)AvailableViews.Rows[0]["WVIEW_UID"]));
		}
	}
}
