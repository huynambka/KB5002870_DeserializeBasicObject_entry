using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library;

[DataContract]
public class ContextInfoHeader
{
	public const string HeaderName = "ContextInfoHeader";

	public const string HeaderNamespace = "http://Microsoft.Office.Project.Server";

	[DataMember]
	public Guid SiteId { get; private set; }

	[DataMember]
	public SPUrlZone UrlZone { get; private set; }

	[DataMember]
	public Guid PWAWebId { get; private set; }

	[DataMember]
	public Guid UlsCorrelationUid { get; private set; }

	[DataMember]
	public Guid TrackingGuid { get; private set; }

	[DataMember]
	public Guid RequestSiteId { get; private set; }

	[DataMember]
	public Guid RequestWebId { get; private set; }

	public CultureInfo LanguageCulture { get; private set; }

	public CultureInfo LocaleCulture { get; private set; }

	[DataMember]
	private string LanguageCultureName
	{
		get
		{
			if (LanguageCulture == null)
			{
				return null;
			}
			return LanguageCulture.Name;
		}
		set
		{
			LanguageCulture = CultureInfo.GetCultureInfo(value);
		}
	}

	[DataMember]
	private string LocaleCultureName
	{
		get
		{
			if (LocaleCulture == null)
			{
				return null;
			}
			return LocaleCulture.Name;
		}
		set
		{
			LocaleCulture = CultureInfo.GetCultureInfo(value);
		}
	}

	[DataMember]
	public bool OmitDatasetSchema { get; private set; }

	public ContextInfoHeader(IPSContextInfoInternal contextInfo)
		: this(contextInfo.SiteGuid, (SPUrlZone)contextInfo.UrlZone, contextInfo.RawPWAWebId, contextInfo.RequestSiteId, contextInfo.RequestWebId, contextInfo.TrackingGuid, contextInfo.UlsCorrelationUid, contextInfo.LanguageCulture, contextInfo.LocaleCulture)
	{
		OmitDatasetSchema = contextInfo.OmitDatasetSchema;
	}

	public ContextInfoHeader(Guid siteId, SPUrlZone urlZone, Guid pwaWebId, Guid requestSiteId, Guid requestWebId, Guid trackingGuid, Guid ulsCorrelationUid, CultureInfo languageCulture, CultureInfo localeCulture)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		SiteId = siteId;
		UrlZone = urlZone;
		PWAWebId = pwaWebId;
		RequestSiteId = requestSiteId;
		RequestWebId = requestWebId;
		TrackingGuid = trackingGuid;
		UlsCorrelationUid = ulsCorrelationUid;
		LanguageCulture = languageCulture;
		LocaleCulture = localeCulture;
	}

	public static string SerializeToString(ContextInfoHeader header)
	{
		return DataContractHelper.SerializeToString(header);
	}

	public static ContextInfoHeader DeserializeFromString(string serialized)
	{
		return DataContractHelper.DeserializeFromString<ContextInfoHeader>(serialized);
	}
}
