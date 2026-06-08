using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class TypeDescriptorCollection : IEnumerable<TypeDescriptor>, IEnumerable
{
	private TypeDescriptor parentTypeDescriptor;

	private IList<TypeDescriptor> childTypeDescriptors = new List<TypeDescriptor>(5);

	private AdministrationMetadataCatalog metadataCatalog;

	internal TypeDescriptorCollection(TypeDescriptor parentTypeDescriptor, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if (parentTypeDescriptor == null)
		{
			throw new ArgumentNullException("parentTypeDescriptor");
		}
		this.metadataCatalog = metadataCatalog;
		this.parentTypeDescriptor = parentTypeDescriptor;
	}

	public IEnumerator<TypeDescriptor> GetEnumerator()
	{
		EnsureChildTypeDescriptors();
		return childTypeDescriptors.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<TypeDescriptor>)this).GetEnumerator();
	}

	public TypeDescriptor Create(string name, bool isCached, string typeName, string lobName, IdentifierReference identifierReference, FilterDescriptor filterDescriptor, TypeDescriptorFlags flags, AssociationReference associationReference)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return TypeDescriptor.Create(name, isCached, typeName, lobName, identifierReference, filterDescriptor, flags, associationReference, parentTypeDescriptor.Parameter, parentTypeDescriptor, metadataCatalog);
	}

	private void EnsureChildTypeDescriptors()
	{
		childTypeDescriptors.Clear();
		TypeDescriptorStruct[] childTypeDescriptorsForTypeDescriptor = metadataCatalog.ServiceApplicationProxy.GetChildTypeDescriptorsForTypeDescriptor(parentTypeDescriptor.Id, metadataCatalog.PartitionId);
		TypeDescriptorStruct[] array = childTypeDescriptorsForTypeDescriptor;
		foreach (TypeDescriptorStruct typeDescriptorStruct in array)
		{
			childTypeDescriptors.Add(new TypeDescriptor(typeDescriptorStruct, metadataCatalog));
		}
	}
}
