using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal interface ISharePointAccess : ISharePointUpdate, IDisposable
{
	string PwaUrl { get; }

	SPWeb RCWeb { get; }

	bool CheckIfTheBITemplateExists(CultureInfo language);

	void CreateReportCenterWeb(string webRelativeUrl, string webTitle, string webDescription, uint templateLcid);

	bool OpenReportCenterWebByRelativeUrl(string relativeUrl);

	bool ValidateReportCenterWeb();

	void CreateRoleAssignmentsForOOBGroupsOnBISite(IPlatformContext context);

	void UpdateWebTitleWithTheLocalizedValue(CultureInfo language, string titleResource, string descriptionResource);

	bool ActivateFeatures(Guid[] featuresToActivate);

	bool ActivateWebFeatures(Guid[] featuresToActivate);

	void EnsureReportCenterWebStructure(CultureInfo ci);

	string ReadReportCenterLink(IPlatformContext context);
}
