using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Base;

internal interface IPlatformContext : ICustomPropertyBag, IDisposable, IPJContext, ITextConvCultureProvider
{
	PSContextInfoInternal ContextInfo { get; }

	DAL Dal { get; }

	Guid SiteId { get; }

	int DefaultLCID { get; }

	string EntryPoint { get; set; }

	IPSError Error { get; set; }

	bool Initialized { get; }

	bool InQueue { get; }

	int LCID { get; }

	Guid ResId { get; set; }

	PsiServiceApplication SharedApplication { get; }

	int SqlCommandTimeout { get; set; }

	SPUrlZone UrlZone { get; }

	Guid PWAWebId { get; }

	ISecurityAuthorization Security { get; }

	ISet<string> EncodedClaims { get; }

	SPSite RequestSite { get; }

	SPWeb RequestWeb { get; }

	event Action<IPlatformContext> OnDispose;

	ProjectInstance GetProjectInstance();

	void ResetRequestState();

	void SetEntryPoint(string businessObject, string methodName);

	void EnsureDatabaseConnectionNotStale();

	void RefreshSiteAndDBCache();
}
