using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class CubeReportsUploader : PWABIReportContentUploader
{
	private CubeAdmin _cubeAdmin;

	private Guid _olapDatabaseGuid;

	public CubeReportsUploader(IPlatformContext context, Guid olapDbGuid, SPWeb pwaWeb)
		: base(pwaWeb, new ProjectServerReportCenter.ContentTarget[1] { ProjectServerReportCenter.ContentTarget.ForOlapDb })
	{
		_cubeAdmin = new CubeAdmin(context);
		_olapDatabaseGuid = olapDbGuid;
	}

	protected override DeployDataSourceInfo GetOLAPDatabaseInfo()
	{
		CubeSettingsDataSet cubeSettingsDataSet = _cubeAdmin.ReadOlapDatabaseSetting(_olapDatabaseGuid);
		if (cubeSettingsDataSet.CubeSettings.Rows.Count <= 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Failed to get Olap database information: The specified Olap database ('{0}}') was not found", new object[1] { _olapDatabaseGuid.ToString(string.Empty, CultureInfo.InvariantCulture) }));
		}
		CubeSettingsDataSet.CubeSettingsRow cubeSettingsRow = cubeSettingsDataSet.CubeSettings[0];
		DeployDataSourceInfo instance = DeployDataSourceInfo.GetInstance(cubeSettingsRow.WADMIN_CUBE_OLAP_SERVER, cubeSettingsRow.WADMIN_CUBE_NAME, ProjectServerReportCenter.ContentTarget.ForOlapDb);
		if (string.IsNullOrEmpty(instance.ServerName) || string.IsNullOrEmpty(instance.DatabaseName))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToGetOlapDbInfo, "Failed to get Olap database information");
		}
		return instance;
	}
}
