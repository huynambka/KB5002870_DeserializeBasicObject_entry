using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class PSContextInfoQStorage
{
	public string UserName { get; set; }

	public Guid UserGuid { get; set; }

	public Guid TrackingGuid { get; set; }

	public Guid SiteGuid { get; set; }

	public int UrlZone { get; set; }

	public CultureInfo LanguageCulture { get; set; }

	public CultureInfo LocaleCulture { get; set; }

	public Guid DelegateGuid { get; set; }

	public string DelegateName { get; set; }

	public Guid UlsCorrelationUid { get; set; }

	public ISet<string> EncodedClaims { get; private set; }

	public SPDiagnosticsState DiagnosticsState { get; set; }

	public PSContextInfoQStorage(IPSContextInfoInternal psContextInfo, ISet<string> encodedClaims)
	{
		UserName = psContextInfo.UserName;
		UserGuid = psContextInfo.UserGuid;
		TrackingGuid = psContextInfo.TrackingGuid;
		SiteGuid = psContextInfo.SiteGuid;
		UrlZone = psContextInfo.UrlZone;
		LanguageCulture = psContextInfo.LanguageCulture;
		LocaleCulture = psContextInfo.LocaleCulture;
		DelegateGuid = psContextInfo.DelegateGuid;
		DelegateName = psContextInfo.DelegateName;
		UlsCorrelationUid = psContextInfo.UlsCorrelationUid;
		EncodedClaims = encodedClaims;
		DiagnosticsState = SPDiagnosticsState.Current;
	}
}
