using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;

[ClientCallableType(ServerTypeId = "A59E617A-FED3-4c3f-8B2C-BB11EDBF7827", FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class LobSystemInstance : ILobSystemInstance, IMetadataObject, IMetadataStruct
{
	private ILobSystemInstance m_lobSystemInstance;

	internal string CanonicalId => BCSObjectFactory.GetLobSystemInstanceCanonicalId(m_lobSystemInstance);

	[ClientCallable]
	internal string Name => ((IMetadataStruct)m_lobSystemInstance).Name;

	object ILobSystemInstance.CurrentConnection => m_lobSystemInstance.CurrentConnection;

	long IMetadataStruct.Id => ((IMetadataStruct)m_lobSystemInstance).Id;

	bool IMetadataStruct.IsCached => ((IMetadataStruct)m_lobSystemInstance).IsCached;

	string IMetadataStruct.Name => ((IMetadataStruct)m_lobSystemInstance).Name;

	internal LobSystemInstance(ILobSystemInstance lobSystemInstance)
	{
		m_lobSystemInstance = lobSystemInstance;
	}

	void ILobSystemInstance.AssociateConnection(object connection)
	{
		m_lobSystemInstance.AssociateConnection(connection);
	}

	void ILobSystemInstance.CloseConnection()
	{
		m_lobSystemInstance.CloseConnection();
	}

	void ILobSystemInstance.DisassociateConnection()
	{
		m_lobSystemInstance.DisassociateConnection();
	}

	void ILobSystemInstance.FlushConnections()
	{
		m_lobSystemInstance.FlushConnections();
	}

	INamespacedDataClassDictionaryDictionary ILobSystemInstance.GetDataClasses()
	{
		return m_lobSystemInstance.GetDataClasses();
	}

	INamespacedEntityDictionaryDictionary ILobSystemInstance.GetEntities()
	{
		return m_lobSystemInstance.GetEntities();
	}

	ILobSystem ILobSystemInstance.GetLobSystem()
	{
		return m_lobSystemInstance.GetLobSystem();
	}

	void ILobSystemInstance.OpenConnection()
	{
		m_lobSystemInstance.OpenConnection();
	}

	bool IMetadataObject.ContainsLocalizedDisplayName()
	{
		return ((IMetadataObject)m_lobSystemInstance).ContainsLocalizedDisplayName();
	}

	string IMetadataObject.GetDefaultDisplayName()
	{
		return ((IMetadataObject)m_lobSystemInstance).GetDefaultDisplayName();
	}

	string IMetadataObject.GetLocalizedDisplayName()
	{
		return ((IMetadataObject)m_lobSystemInstance).GetLocalizedDisplayName();
	}

	ILocalizedNameDictionary IMetadataObject.GetLocalizedNames()
	{
		return ((IMetadataObject)m_lobSystemInstance).GetLocalizedNames();
	}

	INamedPropertyDictionary IMetadataObject.GetProperties()
	{
		return ((IMetadataObject)m_lobSystemInstance).GetProperties();
	}
}
