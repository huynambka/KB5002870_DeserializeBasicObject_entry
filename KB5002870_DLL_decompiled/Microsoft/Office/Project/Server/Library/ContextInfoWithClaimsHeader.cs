using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library;

[DataContract]
public class ContextInfoWithClaimsHeader
{
	public const string HeaderName = "ContextInfoWithClaimsHeader";

	public const string HeaderNamespace = "http://Microsoft.Office.Project.Server";

	[DataMember]
	public Guid TrackingGuid { get; private set; }

	[DataMember]
	public Guid SiteId { get; private set; }

	[DataMember]
	public SPUrlZone UrlZone { get; private set; }

	public CultureInfo LanguageCulture { get; private set; }

	public CultureInfo LocaleCulture { get; private set; }

	[DataMember]
	public Guid UlsCorrelationUid { get; private set; }

	[DataMember]
	public string UserName { get; private set; }

	[DataMember]
	public Guid UserGuid { get; private set; }

	[DataMember]
	public string DelegateName { get; private set; }

	[DataMember]
	public Guid DelegateGuid { get; private set; }

	[DataMember]
	public ISet<string> EncodedClaims { get; private set; }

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

	public ContextInfoWithClaimsHeader(IPSContextInfoInternal contextInfo, ISet<string> encodedClaims)
		: this(contextInfo.TrackingGuid, contextInfo.SiteGuid, contextInfo.UrlZone, contextInfo.LanguageCulture, contextInfo.LocaleCulture, contextInfo.UlsCorrelationUid, contextInfo.UserName, contextInfo.UserGuid, contextInfo.DelegateName, contextInfo.DelegateGuid, encodedClaims)
	{
	}

	private ContextInfoWithClaimsHeader(Guid trackingGuid, Guid siteGuid, int urlZone, CultureInfo languageCulture, CultureInfo localeCulture, Guid ulsCorrelationId, string userName, Guid userGuid, string delegateName, Guid delegateGuid, ISet<string> encodedClaims)
	{
		TrackingGuid = trackingGuid;
		SiteId = siteGuid;
		UrlZone = (SPUrlZone)urlZone;
		LanguageCulture = languageCulture;
		LocaleCulture = localeCulture;
		UlsCorrelationUid = ulsCorrelationId;
		UserName = userName;
		UserGuid = userGuid;
		DelegateName = delegateName;
		DelegateGuid = delegateGuid;
		EncodedClaims = encodedClaims;
	}

	public static string SerializeToString(ContextInfoWithClaimsHeader header)
	{
		return DataContractHelper.SerializeToString(header, new Type[2]
		{
			typeof(ISet<string>),
			typeof(HashSet<string>)
		});
	}

	public static ContextInfoWithClaimsHeader DeserializeFromString(string serialized)
	{
		return DataContractHelper.DeserializeFromString<ContextInfoWithClaimsHeader>(serialized, new Type[2]
		{
			typeof(ISet<string>),
			typeof(HashSet<string>)
		});
	}
}
