using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;

[ClientCallableType(ServerTypeId = "D981A4B4-5FBD-4c46-9101-5C5E67D4AB3B", FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class TypeDescriptor : ITypeDescriptor, IMetadataObject, IMetadataStruct
{
	private ITypeDescriptor m_typeDescriptor;

	internal string CanonicalId => BCSObjectFactory.GetTypeDescriptorCanonicalId(m_typeDescriptor);

	[ClientCallable]
	internal string Name => ((IMetadataStruct)m_typeDescriptor).Name;

	[ClientCallable]
	internal string TypeName => m_typeDescriptor.TypeName;

	[ClientCallable]
	internal bool IsReadOnly => m_typeDescriptor.IsReadOnly;

	[ClientCallable]
	internal bool ContainsReadOnly => m_typeDescriptor.ContainsReadOnly;

	[ClientCallable]
	internal bool IsCollection => m_typeDescriptor.IsCollection;

	bool ITypeDescriptor.ContainsFilterDescriptor => m_typeDescriptor.ContainsFilterDescriptor;

	bool ITypeDescriptor.ContainsIdentifier => m_typeDescriptor.ContainsIdentifier;

	bool ITypeDescriptor.ContainsReadOnly => m_typeDescriptor.ContainsReadOnly;

	TypeDescriptorFlags ITypeDescriptor.Flags => m_typeDescriptor.Flags;

	string ITypeDescriptor.InterpretedTypeName => m_typeDescriptor.InterpretedTypeName;

	bool ITypeDescriptor.IsAssociationSet => m_typeDescriptor.IsAssociationSet;

	bool ITypeDescriptor.IsCollection => m_typeDescriptor.IsCollection;

	bool ITypeDescriptor.IsFilterDescriptorSet => m_typeDescriptor.IsFilterDescriptorSet;

	bool ITypeDescriptor.IsIdentifierSet => m_typeDescriptor.IsIdentifierSet;

	bool ITypeDescriptor.IsReadOnly => m_typeDescriptor.IsReadOnly;

	bool ITypeDescriptor.IsSortInput => m_typeDescriptor.IsSortInput;

	string ITypeDescriptor.LobName => m_typeDescriptor.LobName;

	string ITypeDescriptor.TypeName => m_typeDescriptor.TypeName;

	long IMetadataStruct.Id => ((IMetadataStruct)m_typeDescriptor).Id;

	bool IMetadataStruct.IsCached => ((IMetadataStruct)m_typeDescriptor).IsCached;

	string IMetadataStruct.Name => ((IMetadataStruct)m_typeDescriptor).Name;

	internal TypeDescriptor(ITypeDescriptor typeDescriptor)
	{
		m_typeDescriptor = typeDescriptor;
	}

	[ClientCallable]
	internal bool ContainsLocalizedDisplayName()
	{
		return ((IMetadataObject)m_typeDescriptor).ContainsLocalizedDisplayName();
	}

	[ClientCallableExceptionConstraint(FixedId = "invalidmetadataobject", ErrorType = typeof(InvalidMetadataObjectException), Condition = "Localized display name for the current locale doesn't exist.")]
	[ClientCallable]
	internal string GetLocalizedDisplayName()
	{
		return ((IMetadataObject)m_typeDescriptor).GetLocalizedDisplayName();
	}

	[ClientCallable]
	internal string GetDefaultDisplayName()
	{
		return ((IMetadataObject)m_typeDescriptor).GetDefaultDisplayName();
	}

	[ClientCallable]
	internal bool IsRoot()
	{
		return m_typeDescriptor.IsRoot();
	}

	[ClientCallable]
	internal bool IsLeaf()
	{
		return m_typeDescriptor.IsLeaf();
	}

	[ClientCallableMethod]
	internal TypeDescriptorCollection GetChildTypeDescriptors()
	{
		ITypeDescriptorCollection childTypeDescriptors = m_typeDescriptor.GetChildTypeDescriptors();
		TypeDescriptorCollection typeDescriptorCollection = new TypeDescriptorCollection(((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors).Count);
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)childTypeDescriptors)
		{
			typeDescriptorCollection.Add((ITypeDescriptor)(object)new TypeDescriptor(item));
		}
		return typeDescriptorCollection;
	}

	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "This type descriptor represents the root of a data structure.")]
	[ClientCallableMethod]
	internal TypeDescriptor GetParentTypeDescriptor()
	{
		return new TypeDescriptor(m_typeDescriptor.GetParentTypeDescriptor());
	}

	IAssociation ITypeDescriptor.GetAssociation()
	{
		return m_typeDescriptor.GetAssociation();
	}

	ITypeDescriptorCollection ITypeDescriptor.GetChildTypeDescriptors()
	{
		return m_typeDescriptor.GetChildTypeDescriptors();
	}

	IFilterDescriptor ITypeDescriptor.GetFilterDescriptor()
	{
		return m_typeDescriptor.GetFilterDescriptor();
	}

	IIdentifier ITypeDescriptor.GetIdentifier()
	{
		return m_typeDescriptor.GetIdentifier();
	}

	IParameter ITypeDescriptor.GetParameter()
	{
		return m_typeDescriptor.GetParameter();
	}

	ITypeDescriptor ITypeDescriptor.GetParentTypeDescriptor()
	{
		return m_typeDescriptor.GetParentTypeDescriptor();
	}

	bool ITypeDescriptor.IsLeaf()
	{
		return m_typeDescriptor.IsLeaf();
	}

	bool ITypeDescriptor.IsRoot()
	{
		return m_typeDescriptor.IsRoot();
	}

	bool ITypeDescriptor.TryGetDefaultValue(IMethodInstance forMethodInstance, out object value)
	{
		return m_typeDescriptor.TryGetDefaultValue(forMethodInstance, ref value);
	}

	bool IMetadataObject.ContainsLocalizedDisplayName()
	{
		return ((IMetadataObject)m_typeDescriptor).ContainsLocalizedDisplayName();
	}

	string IMetadataObject.GetDefaultDisplayName()
	{
		return ((IMetadataObject)m_typeDescriptor).GetDefaultDisplayName();
	}

	string IMetadataObject.GetLocalizedDisplayName()
	{
		return ((IMetadataObject)m_typeDescriptor).GetLocalizedDisplayName();
	}

	ILocalizedNameDictionary IMetadataObject.GetLocalizedNames()
	{
		return ((IMetadataObject)m_typeDescriptor).GetLocalizedNames();
	}

	INamedPropertyDictionary IMetadataObject.GetProperties()
	{
		return ((IMetadataObject)m_typeDescriptor).GetProperties();
	}
}
