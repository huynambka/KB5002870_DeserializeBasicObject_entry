using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;

[ClientCallableType(ServerTypeId = "86B6671B-E6E1-4f99-AA9D-D7A3FFBD6C16", Name = "EntityIdentifier", FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class Identifier : IIdentifier, IMetadataObject, IMetadataStruct
{
	private IIdentifier m_identifier;

	internal string CanonicalId => BCSObjectFactory.GetIdentifierCanonicalId(m_identifier);

	[ClientCallable]
	internal string IdentifierType
	{
		get
		{
			Type identifierType = m_identifier.IdentifierType;
			return identifierType.ToString();
		}
	}

	[ClientCallable]
	internal string Name => ((IMetadataStruct)m_identifier).Name;

	Type IIdentifier.IdentifierType => m_identifier.IdentifierType;

	byte IIdentifier.OrdinalNumber => m_identifier.OrdinalNumber;

	long IMetadataStruct.Id => ((IMetadataStruct)m_identifier).Id;

	bool IMetadataStruct.IsCached => ((IMetadataStruct)m_identifier).IsCached;

	string IMetadataStruct.Name => ((IMetadataStruct)m_identifier).Name;

	internal Identifier(IIdentifier identifier)
	{
		m_identifier = identifier;
	}

	[ClientCallable]
	internal string GetDefaultDisplayName()
	{
		return ((IMetadataObject)m_identifier).GetDefaultDisplayName();
	}

	[ClientCallable]
	internal bool ContainsLocalizedDisplayName()
	{
		return ((IMetadataObject)m_identifier).ContainsLocalizedDisplayName();
	}

	[ClientCallableExceptionConstraint(FixedId = "invalidmetadataobject", ErrorType = typeof(InvalidMetadataObjectException), Condition = "Localized display name for current locale does not exist.")]
	[ClientCallable]
	internal string GetLocalizedDisplayName()
	{
		return ((IMetadataObject)m_identifier).GetLocalizedDisplayName();
	}

	IEntity IIdentifier.GetEntity()
	{
		return m_identifier.GetEntity();
	}

	bool IMetadataObject.ContainsLocalizedDisplayName()
	{
		return ((IMetadataObject)m_identifier).ContainsLocalizedDisplayName();
	}

	string IMetadataObject.GetDefaultDisplayName()
	{
		return ((IMetadataObject)m_identifier).GetDefaultDisplayName();
	}

	string IMetadataObject.GetLocalizedDisplayName()
	{
		return ((IMetadataObject)m_identifier).GetLocalizedDisplayName();
	}

	ILocalizedNameDictionary IMetadataObject.GetLocalizedNames()
	{
		return ((IMetadataObject)m_identifier).GetLocalizedNames();
	}

	INamedPropertyDictionary IMetadataObject.GetProperties()
	{
		return ((IMetadataObject)m_identifier).GetProperties();
	}
}
