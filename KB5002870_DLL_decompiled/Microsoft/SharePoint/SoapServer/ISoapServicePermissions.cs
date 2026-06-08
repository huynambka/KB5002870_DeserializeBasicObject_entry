namespace Microsoft.SharePoint.SoapServer;

public interface ISoapServicePermissions
{
	SoapXmlElement GetPermissionCollection(string strObjectName, string strObjectType);

	void AddPermission(string strObjectName, string strObjectType, string strPermissionIdentifier, string strPermissionType, int permissionMask);

	void AddPermissionCollection(string strObjectName, string strObjectType, SoapXmlElement xePermissionsInfoXml);

	void UpdatePermission(string strObjectName, string strObjectType, string strPermissionIdentifier, string strPermissionType, int permissionMask);

	void RemovePermission(string strObjectName, string strObjectType, string strPermissionIdentifier, string strPermissionType);

	void RemovePermissionCollection(string strObjectName, string strObjectType, SoapXmlElement xeMemberIdsXml);
}
