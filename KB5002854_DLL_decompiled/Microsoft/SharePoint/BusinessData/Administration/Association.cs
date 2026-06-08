using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Association : MethodInstance, IAssociationReference
{
	private EntityReferenceCollection sourceEntityReferenceCollection;

	private EntityReference destinationEntityReference;

	public override TypeDescriptor ReturnTypeDescriptor
	{
		get
		{
			return base.ReturnTypeDescriptor;
		}
		set
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Association_FixedReturnTypeDescriptor"));
		}
	}

	public EntityReferenceCollection SourceEntityReferences => sourceEntityReferenceCollection;

	public EntityReference DestinationEntityReference
	{
		get
		{
			if (destinationEntityReference == null)
			{
				AssociationMemberStruct[] associationMembersInRole = MetadataCatalog.ServiceApplicationProxy.GetAssociationMembersInRole(base.Id, 1, MetadataCatalog.PartitionId);
				AssociationMemberStruct associationMemberStruct = associationMembersInRole[0];
				if (associationMemberStruct.EntityId != 0)
				{
					destinationEntityReference = new EntityReference(associationMemberStruct.EntityId, MetadataCatalog);
				}
				else
				{
					destinationEntityReference = new EntityReference(associationMemberStruct._EntityNamespace, associationMemberStruct._EntityName, MetadataCatalog);
				}
			}
			return destinationEntityReference;
		}
	}

	public AssociationGroup AssociationGroup
	{
		get
		{
			AssociationStruct associationById = MetadataCatalog.ServiceApplicationProxy.GetAssociationById(base.Id, performErrorCheck: false, MetadataCatalog.PartitionId);
			if (associationById != null && associationById.AssociationGroupId != 0)
			{
				AssociationGroupStruct associationGroupById = MetadataCatalog.ServiceApplicationProxy.GetAssociationGroupById(associationById.AssociationGroupId, performErrorCheck: false, MetadataCatalog.PartitionId);
				if (associationGroupById != null)
				{
					return AssociationGroup.CreateFrom(associationGroupById, MetadataCatalog);
				}
				return null;
			}
			return null;
		}
	}

	IEntityReference IAssociationReference.Entity => (IEntityReference)(object)base.Method.Entity;

	internal IEntityReference Entity => (IEntityReference)(object)base.Method.Entity;

	internal Association(uint id, string name, bool isCached, int version, uint methodId, uint returnTypeDescriptorId, MethodInstanceType methodInstanceType, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, methodId, methodInstanceType, returnTypeDescriptorId, isDefault: false, metadataCatalog)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		sourceEntityReferenceCollection = new EntityReferenceCollection(this, metadataCatalog);
	}

	public new static Association GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		AssociationStruct associationById = metadataCatalog.ServiceApplicationProxy.GetAssociationById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(associationById, metadataCatalog);
	}

	internal static Association Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, Method method, MethodInstanceType associationType, EntityReference destinationEntityReference, EntityReference[] sourceEntityReferences, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "Association" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "Association" }), "name");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if (destinationEntityReference == null)
		{
			throw new ArgumentNullException("destinationEntityReference");
		}
		if (sourceEntityReferences == null)
		{
			throw new ArgumentNullException("sourceEntityReferences");
		}
		if (sourceEntityReferences.Length == 0)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Association_NSourceEntities"), "sourceEntityReferences");
		}
		IList<string> list = new List<string>(5);
		IList<string> list2 = new List<string>(5);
		foreach (EntityReference entityReference in sourceEntityReferences)
		{
			list.Add(entityReference.Name);
			list2.Add(entityReference.Namespace);
		}
		string[] array = new string[list.Count];
		string[] array2 = new string[list2.Count];
		list.CopyTo(array, 0);
		list2.CopyTo(array2, 0);
		AssociationStruct rawValues = new AssociationStruct(0u, name, isCached, 0, associationType, isDefault: false, method.Id, returnTypeDescriptor?.Id ?? 0, array, array2, destinationEntityReference.Name, destinationEntityReference.Namespace, 0u, metadataCatalog.PartitionId);
		AssociationStruct associationStruct = (AssociationStruct)metadataCatalog.ServiceApplicationProxy.Create(rawValues, method.CreateStruct());
		metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(associationStruct, metadataCatalog);
	}

	public override void Read()
	{
		AssociationStruct associationById = MetadataCatalog.ServiceApplicationProxy.GetAssociationById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(associationById);
		if ((ReturnTypeDescriptor != null && ReturnTypeDescriptor.Id != associationById.ReturnTypeDescriptorId) || (ReturnTypeDescriptor == null && associationById.ReturnTypeDescriptorId != 0))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[2] { "ReturnTypeDescriptor", "Association" }));
		}
		if (base.MethodId != associationById.MethodId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[2] { "Method", "Association" }));
		}
	}

	public new static Association MergeXml(string xml, out string[] errors, PackageContents packageContents, Method method, string settingId)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		MetadataObjectStruct mergedStruct = new AssociationStruct();
		method.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, method.CreateStruct(), ref mergedStruct, settingId);
		method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((AssociationStruct)mergedStruct, method.MetadataCatalog);
	}

	public new static Association ReadXml(string xml, out string[] errors, PackageContents packageContents, Method method)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		MetadataObjectStruct readStruct = new AssociationStruct();
		method.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, method.CreateStruct(), ref readStruct);
		method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((AssociationStruct)readStruct, method.MetadataCatalog);
	}

	internal static Association CreateFrom(AssociationStruct associationStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		return new Association(associationStruct.Id, associationStruct.Name, associationStruct.IsCached, associationStruct.ObjectVersion, associationStruct.MethodId, associationStruct.ReturnTypeDescriptorId, associationStruct.MethodInstanceType, metadataCatalog);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new AssociationStruct(this);
	}
}
