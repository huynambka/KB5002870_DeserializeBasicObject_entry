using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class FieldTypeDescriptorCollection : IEnumerable<TypeDescriptor>, IEnumerable
{
	private IList<TypeDescriptor> fieldTypeDescriptors = new List<TypeDescriptor>(5);

	private string methodInstanceName;

	private Entity entity;

	private string queryToUse;

	private AdministrationMetadataCatalog metadataCatalog;

	internal FieldTypeDescriptorCollection(string methodInstanceName, Entity entity, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if (methodInstanceName == null)
		{
			throw new ArgumentNullException("methodInstanceName");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		this.metadataCatalog = metadataCatalog;
		this.methodInstanceName = methodInstanceName;
		this.entity = entity;
		queryToUse = "proc_ar_GetViewByMethodInstance";
	}

	public IEnumerator<TypeDescriptor> GetEnumerator()
	{
		EnsureChildTypeDescriptors();
		return fieldTypeDescriptors.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<TypeDescriptor>)this).GetEnumerator();
	}

	private void EnsureChildTypeDescriptors()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		fieldTypeDescriptors.Clear();
		TypeDescriptorStruct[] array = null;
		if (queryToUse.Equals("proc_ar_GetViewByMethodInstance"))
		{
			array = metadataCatalog.ServiceApplicationProxy.GetFieldTypeDescriptorsByMethodInstance(methodInstanceName, (EntityStruct)entity.CreateStruct());
		}
		TypeDescriptorStruct[] array2 = array;
		foreach (TypeDescriptorStruct typeDescriptorStruct in array2)
		{
			fieldTypeDescriptors.Add(new TypeDescriptor(typeDescriptorStruct.Id, typeDescriptorStruct.Name, typeDescriptorStruct.IsCached, typeDescriptorStruct.ObjectVersion, typeDescriptorStruct.ParameterId, typeDescriptorStruct.ParentTypeDescriptorId, typeDescriptorStruct.TypeName, typeDescriptorStruct.LobName, typeDescriptorStruct.ContainsIdentifier, TypeDescriptor.ConstructIdentifierReference(typeDescriptorStruct, metadataCatalog), typeDescriptorStruct.ContainsFilterDescriptor, typeDescriptorStruct.FilterDescriptorId, typeDescriptorStruct.ContainsReadOnly, typeDescriptorStruct.Flags, TypeDescriptor.ConstructAssociationReference(typeDescriptorStruct, metadataCatalog), metadataCatalog));
		}
	}
}
