using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035E3 RID: 13795
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class MethodInstanceCollection : IEnumerable<MethodInstance>, IEnumerable
	{
		// Token: 0x06020144 RID: 131396 RVA: 0x00B1C14C File Offset: 0x00B1A34C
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

		// Token: 0x06020145 RID: 131397 RVA: 0x00B1C19C File Offset: 0x00B1A39C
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

		// Token: 0x06020146 RID: 131398 RVA: 0x00B1C1EC File Offset: 0x00B1A3EC
		internal MethodInstanceCollection(Entity entity, MethodInstanceType methodInstanceType, AdministrationMetadataCatalog metadataCatalog)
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
			this.methodInstanceType = new MethodInstanceType?(methodInstanceType);
		}

		// Token: 0x06020147 RID: 131399 RVA: 0x00B1C246 File Offset: 0x00B1A446
		public IEnumerator<MethodInstance> GetEnumerator()
		{
			if (this.method != null)
			{
				this.EnsureMethodInstances(this.method);
			}
			else if (this.entity != null)
			{
				this.EnsureMethodInstances(this.entity);
			}
			return this.methodInstances.GetEnumerator();
		}

		// Token: 0x06020148 RID: 131400 RVA: 0x00B1C27D File Offset: 0x00B1A47D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<MethodInstance>)this).GetEnumerator();
		}

		// Token: 0x06020149 RID: 131401 RVA: 0x00B1C288 File Offset: 0x00B1A488
		public MethodInstance Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, MethodInstanceType type, bool isDefault)
		{
			if (type == MethodInstanceType.AssociationNavigator || type == MethodInstanceType.Associator || type == MethodInstanceType.Disassociator || type == MethodInstanceType.BulkAssociatedIdEnumerator || type == MethodInstanceType.BulkAssociationNavigator)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceCollectionAdmin_AssociationRequiresSourcesAndDestination"));
			}
			if (this.method != null)
			{
				return MethodInstance.Create(name, isCached, returnTypeDescriptor, type, isDefault, this.method, this.metadataCatalog);
			}
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceCollectionAdmin_MethodMissing"));
		}

		// Token: 0x0602014A RID: 131402 RVA: 0x00B1C300 File Offset: 0x00B1A500
		public MethodInstance Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, MethodInstanceType type, bool isDefault, Method methodToUse)
		{
			if (methodToUse == null)
			{
				throw new ArgumentNullException("methodToUse");
			}
			if (type == MethodInstanceType.AssociationNavigator || type == MethodInstanceType.Associator || type == MethodInstanceType.Disassociator || type == MethodInstanceType.BulkAssociatedIdEnumerator || type == MethodInstanceType.BulkAssociationNavigator)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceCollectionAdmin_AssociationRequiresSourcesAndDestination"));
			}
			if (methodToUse != null)
			{
				return MethodInstance.Create(name, isCached, returnTypeDescriptor, type, isDefault, methodToUse, this.metadataCatalog);
			}
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceCollectionAdmin_MethodFixed"));
		}

		// Token: 0x0602014B RID: 131403 RVA: 0x00B1C37C File Offset: 0x00B1A57C
		public Association Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, MethodInstanceType associationType, EntityReference destinationEntityReference, EntityReference[] sourceEntityReferences)
		{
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
			if (associationType == MethodInstanceType.AssociationNavigator && returnTypeDescriptor == null)
			{
				throw new ArgumentNullException("returnTypeDescriptor");
			}
			if (associationType != MethodInstanceType.AssociationNavigator && associationType != MethodInstanceType.Associator && associationType != MethodInstanceType.Disassociator && associationType != MethodInstanceType.BulkAssociatedIdEnumerator && associationType != MethodInstanceType.BulkAssociationNavigator)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AssociationAdmin_BadStereotype"), "associationType");
			}
			return Association.Create(name, isCached, returnTypeDescriptor, this.method, associationType, destinationEntityReference, sourceEntityReferences, this.metadataCatalog);
		}

		// Token: 0x0602014C RID: 131404 RVA: 0x00B1C430 File Offset: 0x00B1A630
		private void EnsureMethodInstances(Method forMethod)
		{
			this.methodInstances.Clear();
			MethodInstanceStruct[] methodInstancesForMethod = this.metadataCatalog.ServiceApplicationProxy.GetMethodInstancesForMethod(forMethod.Id, forMethod.MetadataCatalog.PartitionId);
			this.FillMethodInstances(methodInstancesForMethod, this.methodInstanceType);
		}

		// Token: 0x0602014D RID: 131405 RVA: 0x00B1C478 File Offset: 0x00B1A678
		private void EnsureMethodInstances(Entity forEntity)
		{
			this.methodInstances.Clear();
			MethodInstanceStruct[] methodInstancesForDataClass = this.metadataCatalog.ServiceApplicationProxy.GetMethodInstancesForDataClass(forEntity.Id, forEntity.MetadataCatalog.PartitionId);
			this.FillMethodInstances(methodInstancesForDataClass, this.methodInstanceType);
		}

		// Token: 0x0602014E RID: 131406 RVA: 0x00B1C4C0 File Offset: 0x00B1A6C0
		private void FillMethodInstances(MethodInstanceStruct[] miStructs, MethodInstanceType? methodInstanceTypeFilter)
		{
			this.methodInstances.Clear();
			foreach (MethodInstanceStruct methodInstanceStruct in miStructs)
			{
				if (methodInstanceTypeFilter == null || methodInstanceStruct.MethodInstanceType.Equals(methodInstanceTypeFilter))
				{
					if (methodInstanceStruct is AssociationStruct)
					{
						this.methodInstances.Add(new Association(methodInstanceStruct.Id, methodInstanceStruct.Name, methodInstanceStruct.IsCached, methodInstanceStruct.ObjectVersion, methodInstanceStruct.MethodId, methodInstanceStruct.ReturnTypeDescriptorId, methodInstanceStruct.MethodInstanceType, this.metadataCatalog));
					}
					else if (methodInstanceStruct != null)
					{
						this.methodInstances.Add(new MethodInstance(methodInstanceStruct.Id, methodInstanceStruct.Name, methodInstanceStruct.IsCached, methodInstanceStruct.ObjectVersion, methodInstanceStruct.MethodId, methodInstanceStruct.MethodInstanceType, methodInstanceStruct.ReturnTypeDescriptorId, methodInstanceStruct.IsDefault, this.metadataCatalog));
					}
				}
			}
		}

		// Token: 0x0401A43E RID: 107582
		private Method method;

		// Token: 0x0401A43F RID: 107583
		private Entity entity;

		// Token: 0x0401A440 RID: 107584
		private MethodInstanceType? methodInstanceType;

		// Token: 0x0401A441 RID: 107585
		private IList<MethodInstance> methodInstances = new List<MethodInstance>(5);

		// Token: 0x0401A442 RID: 107586
		private AdministrationMetadataCatalog metadataCatalog;
	}
}
