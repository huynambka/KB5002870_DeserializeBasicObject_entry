using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class MethodInstanceCollection : IEnumerable<MethodInstance>, IEnumerable
{
	private Method method;

	private Entity entity;

	private MethodInstanceType? methodInstanceType;

	private IList<MethodInstance> methodInstances = new List<MethodInstance>(5);

	private AdministrationMetadataCatalog metadataCatalog;

	internal MethodInstanceCollection(Method method, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		this.metadataCatalog = metadataCatalog;
		this.method = method;
		if (this.method == null)
		{
			throw new ArgumentNullException("method");
		}
	}

	internal MethodInstanceCollection(Entity entity, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		this.metadataCatalog = metadataCatalog;
		this.entity = entity;
		if (this.entity == null)
		{
			throw new ArgumentNullException("entity");
		}
	}

	internal MethodInstanceCollection(Entity entity, MethodInstanceType methodInstanceType, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		this.metadataCatalog = metadataCatalog;
		this.entity = entity;
		if (this.entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		this.methodInstanceType = methodInstanceType;
	}

	public IEnumerator<MethodInstance> GetEnumerator()
	{
		if (method != null)
		{
			EnsureMethodInstances(method);
		}
		else if (entity != null)
		{
			EnsureMethodInstances(entity);
		}
		return methodInstances.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<MethodInstance>)this).GetEnumerator();
	}

	public MethodInstance Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, MethodInstanceType type, bool isDefault)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type == 13 || (int)type == 14 || (int)type == 15 || (int)type == 22 || (int)type == 23)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceCollectionAdmin_AssociationRequiresSourcesAndDestination"));
		}
		if (method != null)
		{
			return MethodInstance.Create(name, isCached, returnTypeDescriptor, type, isDefault, method, metadataCatalog);
		}
		throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceCollectionAdmin_MethodMissing"));
	}

	public MethodInstance Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, MethodInstanceType type, bool isDefault, Method methodToUse)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (methodToUse == null)
		{
			throw new ArgumentNullException("methodToUse");
		}
		if ((int)type == 13 || (int)type == 14 || (int)type == 15 || (int)type == 22 || (int)type == 23)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceCollectionAdmin_AssociationRequiresSourcesAndDestination"));
		}
		if (methodToUse != null)
		{
			return MethodInstance.Create(name, isCached, returnTypeDescriptor, type, isDefault, methodToUse, metadataCatalog);
		}
		throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceCollectionAdmin_MethodFixed"));
	}

	public Association Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, MethodInstanceType associationType, EntityReference destinationEntityReference, EntityReference[] sourceEntityReferences)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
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
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcException_ArrayCannotBeEmpty"), "sourceEntityReferences");
		}
		if ((int)associationType == 13 && returnTypeDescriptor == null)
		{
			throw new ArgumentNullException("returnTypeDescriptor");
		}
		if ((int)associationType != 13 && (int)associationType != 14 && (int)associationType != 15 && (int)associationType != 22 && (int)associationType != 23)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AssociationAdmin_BadStereotype"), "associationType");
		}
		return Association.Create(name, isCached, returnTypeDescriptor, method, associationType, destinationEntityReference, sourceEntityReferences, metadataCatalog);
	}

	private void EnsureMethodInstances(Method forMethod)
	{
		methodInstances.Clear();
		MethodInstanceStruct[] methodInstancesForMethod = metadataCatalog.ServiceApplicationProxy.GetMethodInstancesForMethod(forMethod.Id, forMethod.MetadataCatalog.PartitionId);
		FillMethodInstances(methodInstancesForMethod, methodInstanceType);
	}

	private void EnsureMethodInstances(Entity forEntity)
	{
		methodInstances.Clear();
		MethodInstanceStruct[] methodInstancesForDataClass = metadataCatalog.ServiceApplicationProxy.GetMethodInstancesForDataClass(forEntity.Id, forEntity.MetadataCatalog.PartitionId);
		FillMethodInstances(methodInstancesForDataClass, methodInstanceType);
	}

	private void FillMethodInstances(MethodInstanceStruct[] miStructs, MethodInstanceType? methodInstanceTypeFilter)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		methodInstances.Clear();
		foreach (MethodInstanceStruct methodInstanceStruct in miStructs)
		{
			if (!methodInstanceTypeFilter.HasValue || ((object)methodInstanceStruct.MethodInstanceType).Equals((object)methodInstanceTypeFilter))
			{
				if (methodInstanceStruct is AssociationStruct)
				{
					methodInstances.Add(new Association(methodInstanceStruct.Id, methodInstanceStruct.Name, methodInstanceStruct.IsCached, methodInstanceStruct.ObjectVersion, methodInstanceStruct.MethodId, methodInstanceStruct.ReturnTypeDescriptorId, methodInstanceStruct.MethodInstanceType, metadataCatalog));
				}
				else if (methodInstanceStruct != null)
				{
					methodInstances.Add(new MethodInstance(methodInstanceStruct.Id, methodInstanceStruct.Name, methodInstanceStruct.IsCached, methodInstanceStruct.ObjectVersion, methodInstanceStruct.MethodId, methodInstanceStruct.MethodInstanceType, methodInstanceStruct.ReturnTypeDescriptorId, methodInstanceStruct.IsDefault, metadataCatalog));
				}
			}
		}
	}
}
