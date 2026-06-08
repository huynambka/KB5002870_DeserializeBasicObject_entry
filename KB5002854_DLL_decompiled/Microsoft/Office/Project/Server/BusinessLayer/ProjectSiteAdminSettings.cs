using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectSiteAdminSettings
{
	private readonly WssSettingsDataSet.WssAdminRow _row;

	public bool ForceProjectSitesIntoSPSiteHostingProjectData
	{
		get
		{
			return _row.WADMIN_WSS_RESTRICT_WORKSPACE_CREATION == 1;
		}
		set
		{
			_row.WADMIN_WSS_RESTRICT_WORKSPACE_CREATION = System.Convert.ToInt32(value);
		}
	}

	public bool ForceSyncProjectUsersToProjectSite
	{
		get
		{
			return System.Convert.ToBoolean(_row.WADMIN_AUTO_ADD_USER_TO_SUBWEB);
		}
		set
		{
			_row.WADMIN_AUTO_ADD_USER_TO_SUBWEB = System.Convert.ToByte(value);
		}
	}

	public AdminCreateSubWeb ProjectSiteCreationPolicy
	{
		get
		{
			return (AdminCreateSubWeb)_row.WADMIN_AUTO_CREATE_SUBWEBS;
		}
		set
		{
			_row.WADMIN_AUTO_CREATE_SUBWEBS = (byte)value;
		}
	}

	public string PWARootWebServerRelativeURL
	{
		get
		{
			return _row.WADMIN_DEFAULT_SITE_COLLECTION;
		}
		set
		{
			_row.WADMIN_DEFAULT_SITE_COLLECTION = value;
		}
	}

	public Guid PWASiteCollectionUID
	{
		get
		{
			return _row.WADMIN_CURRENT_STS_SERVER_UID;
		}
		set
		{
			_row.WADMIN_CURRENT_STS_SERVER_UID = value;
		}
	}

	public int SPTemplateLCID
	{
		get
		{
			return _row.WADMIN_STS_TEMPLATE_LCID;
		}
		set
		{
			_row.WADMIN_STS_TEMPLATE_LCID = value;
		}
	}

	public string SPTemplateName
	{
		get
		{
			return _row.WADMIN_STS_TEMPLATE_ID;
		}
		set
		{
			_row.WADMIN_STS_TEMPLATE_ID = value;
		}
	}

	public WssSettingsDataSet.WssAdminRow WssAdminRow => _row;

	public WssSettingsDataSet WssSettingsDataSet => (WssSettingsDataSet)_row.Table.DataSet;

	public ProjectSiteAdminSettings(WssSettingsDataSet.WssAdminRow row)
	{
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		_row = row;
	}
}
