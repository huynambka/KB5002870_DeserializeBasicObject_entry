using System;
using System.Web.Services;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/directory/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Permissions : GenericService, ISoapServicePermissions
{
	private IPermissions m_PermissionsImpl;

	public Permissions()
	{
		m_PermissionsImpl = base.Factory.CreatePermissions();
	}

	[WebMethod]
	public SoapXmlElement GetPermissionCollection(string objectName, string objectType)
	{
		try
		{
			return SoapXml.String2SoapXmlElement(m_PermissionsImpl.GetPermissionCollection(objectName, objectType));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void AddPermission(string objectName, string objectType, string permissionIdentifier, string permissionType, int permissionMask)
	{
		try
		{
			m_PermissionsImpl.AddPermission(objectName, objectType, permissionIdentifier, permissionType, permissionMask);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void AddPermissionCollection(string objectName, string objectType, SoapXmlElement permissionsInfoXml)
	{
		try
		{
			m_PermissionsImpl.AddPermissionCollection(objectName, objectType, SoapXml.SoapXmlElement2String(permissionsInfoXml));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void UpdatePermission(string objectName, string objectType, string permissionIdentifier, string permissionType, int permissionMask)
	{
		try
		{
			m_PermissionsImpl.UpdatePermission(objectName, objectType, permissionIdentifier, permissionType, permissionMask);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RemovePermission(string objectName, string objectType, string permissionIdentifier, string permissionType)
	{
		try
		{
			m_PermissionsImpl.RemovePermission(objectName, objectType, permissionIdentifier, permissionType);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RemovePermissionCollection(string objectName, string objectType, SoapXmlElement memberIdsXml)
	{
		try
		{
			m_PermissionsImpl.RemovePermissionCollection(objectName, objectType, SoapXml.SoapXmlElement2String(memberIdsXml));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}
}
