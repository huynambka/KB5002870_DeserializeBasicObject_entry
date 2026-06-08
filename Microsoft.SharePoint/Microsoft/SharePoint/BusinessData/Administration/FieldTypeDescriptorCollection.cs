using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035CF RID: 13775
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class FieldTypeDescriptorCollection : IEnumerable<TypeDescriptor>, IEnumerable
	{
		// Token: 0x0602007A RID: 131194 RVA: 0x00B18730 File Offset: 0x00B16930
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
			this.queryToUse = "proc_ar_GetViewByMethodInstance";
		}

		// Token: 0x0602007B RID: 131195 RVA: 0x00B18799 File Offset: 0x00B16999
		public IEnumerator<TypeDescriptor> GetEnumerator()
		{
			this.EnsureChildTypeDescriptors();
			return this.fieldTypeDescriptors.GetEnumerator();
		}

		// Token: 0x0602007C RID: 131196 RVA: 0x00B187AC File Offset: 0x00B169AC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<TypeDescriptor>)this).GetEnumerator();
		}

		// Token: 0x0602007D RID: 131197 RVA: 0x00B187B4 File Offset: 0x00B169B4
		private void EnsureChildTypeDescriptors()
		{
			this.fieldTypeDescriptors.Clear();
			TypeDescriptorStruct[] array = null;
			if (this.queryToUse.Equals("proc_ar_GetViewByMethodInstance"))
			{
				array = this.metadataCatalog.ServiceApplicationProxy.GetFieldTypeDescriptorsByMethodInstance(this.methodInstanceName, (EntityStruct)this.entity.CreateStruct());
			}
			foreach (TypeDescriptorStruct typeDescriptorStruct in array)
			{
				this.fieldTypeDescriptors.Add(new TypeDescriptor(typeDescriptorStruct.Id, typeDescriptorStruct.Name, typeDescriptorStruct.IsCached, typeDescriptorStruct.ObjectVersion, typeDescriptorStruct.ParameterId, typeDescriptorStruct.ParentTypeDescriptorId, typeDescriptorStruct.TypeName, typeDescriptorStruct.LobName, typeDescriptorStruct.ContainsIdentifier, TypeDescriptor.ConstructIdentifierReference(typeDescriptorStruct, this.metadataCatalog), typeDescriptorStruct.ContainsFilterDescriptor, typeDescriptorStruct.FilterDescriptorId, typeDescriptorStruct.ContainsReadOnly, typeDescriptorStruct.Flags, TypeDescriptor.ConstructAssociationReference(typeDescriptorStruct, this.metadataCatalog), this.metadataCatalog));
			}
		}

		// Token: 0x0401A401 RID: 107521
		private IList<TypeDescriptor> fieldTypeDescriptors = new List<TypeDescriptor>(5);

		// Token: 0x0401A402 RID: 107522
		private string methodInstanceName;

		// Token: 0x0401A403 RID: 107523
		private Entity entity;

		// Token: 0x0401A404 RID: 107524
		private string queryToUse;

		// Token: 0x0401A405 RID: 107525
		private AdministrationMetadataCatalog metadataCatalog;
	}
}
