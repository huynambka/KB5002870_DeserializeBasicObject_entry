using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface ISharePointWrapper
{
	bool CheckIfUrlIsInDefaultSiteCollection(string urlToTest, Guid serverUID, string siteCollectionName);

	int CheckSPWebUrl(string inUrl, bool checkSPWebPresence, bool comingFromPwa, ref string refSPWebName, ref string refNormalizedUrl);

	bool CheckWssUrlPartsLimitations(string inUrl);

	bool FillServerPropertiesForServerUID(Guid serverUID, ref WssServersDataSet.WssServersRow row);

	bool FillServerPropertiesForServerUri(Uri virtualServerUri, ref WssServersDataSet.WssServersRow row);

	string GetServerRelativeUrl(string inUrl);

	string GetWssServerRootUrlFromUriObject(Uri webAppUri);

	string GetWssServerRootUrlFromWssServerUid(Guid WssServerUid);

	Uri GetWssVirtualServerUriObjectFromWssServerUid(Guid WssServerUid);

	bool WSSWebExists(string wssWebFullUrl);

	bool EnsureWebTemplateLCID(string url, int templateLCID);

	bool EnsureWebTemplate(string url, int templateLCID, string templateName);

	string GetWssCurrentPWARootUrl(WssSettingsDataSet.WssAdminRow row);

	int GetFirstAvailableLCIDForWeb(string url);

	string GetFirstAvailableTemplateForWeb(string url, int templateLCID);

	IEnumerable<int> SupportedTemplateLCID(string url, string templateName);
}
