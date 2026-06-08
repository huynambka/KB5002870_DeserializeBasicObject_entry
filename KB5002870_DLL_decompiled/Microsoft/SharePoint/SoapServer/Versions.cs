using System;
using System.Web.Services;
using System.Web.Services.Protocols;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Versions : GenericService, ISoapServerVersions
{
	private IVersions m_VersionsImpl;

	internal UrlMetadata m_UrlMetadata;

	public UrlMetadata UrlMetadata
	{
		get
		{
			return m_UrlMetadata;
		}
		set
		{
			m_UrlMetadata = value;
		}
	}

	public Versions()
	{
		m_VersionsImpl = base.Factory.CreateVersions();
	}

	[SoapHeader("UrlMetadata", Direction = SoapHeaderDirection.In)]
	[WebMethod]
	public SoapXmlElement GetVersions(string fileName)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_VersionsImpl.GetVersions(fileName, UrlMetadata));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[SoapHeader("UrlMetadata", Direction = SoapHeaderDirection.In)]
	[WebMethod]
	public SoapXmlElement RestoreVersion(string fileName, string fileVersion)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_VersionsImpl.RestoreVersion(fileName, fileVersion, UrlMetadata));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[SoapHeader("UrlMetadata", Direction = SoapHeaderDirection.In)]
	[WebMethod]
	public SoapXmlElement DeleteVersion(string fileName, string fileVersion)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_VersionsImpl.DeleteVersion(fileName, fileVersion, UrlMetadata));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[SoapHeader("UrlMetadata", Direction = SoapHeaderDirection.In)]
	[WebMethod]
	public SoapXmlElement DeleteAllVersions(string fileName)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_VersionsImpl.DeleteAllVersions(fileName, UrlMetadata));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}
}
