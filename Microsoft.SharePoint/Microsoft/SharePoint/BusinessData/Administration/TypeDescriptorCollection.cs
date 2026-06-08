using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035EC RID: 13804
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class TypeDescriptorCollection : IEnumerable<TypeDescriptor>, IEnumerable
	{
		// Token: 0x060201C3 RID: 131523 RVA: 0x00B1E5B8 File Offset: 0x00B1C7B8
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

		// Token: 0x060201C4 RID: 131524 RVA: 0x00B1E5F6 File Offset: 0x00B1C7F6
		public IEnumerator<TypeDescriptor> GetEnumerator()
		{
			this.EnsureChildTypeDescriptors();
			return this.childTypeDescriptors.GetEnumerator();
		}

		// Token: 0x060201C5 RID: 131525 RVA: 0x00B1E609 File Offset: 0x00B1C809
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<TypeDescriptor>)this).GetEnumerator();
		}

		// Token: 0x060201C6 RID: 131526 RVA: 0x00B1E614 File Offset: 0x00B1C814
		public TypeDescriptor Create(string name, bool isCached, string typeName, string lobName, IdentifierReference identifierReference, FilterDescriptor filterDescriptor, TypeDescriptorFlags flags, AssociationReference associationReference)
		{
			return TypeDescriptor.Create(name, isCached, typeName, lobName, identifierReference, filterDescriptor, flags, associationReference, this.parentTypeDescriptor.Parameter, this.parentTypeDescriptor, this.metadataCatalog);
		}

		// Token: 0x060201C7 RID: 131527 RVA: 0x00B1E64C File Offset: 0x00B1C84C
		private void EnsureChildTypeDescriptors()
		{
			this.childTypeDescriptors.Clear();
			TypeDescriptorStruct[] childTypeDescriptorsForTypeDescriptor = this.metadataCatalog.ServiceApplicationProxy.GetChildTypeDescriptorsForTypeDescriptor(this.parentTypeDescriptor.Id, this.metadataCatalog.PartitionId);
			foreach (TypeDescriptorStruct typeDescriptorStruct in childTypeDescriptorsForTypeDescriptor)
			{
				this.childTypeDescriptors.Add(new TypeDescriptor(typeDescriptorStruct, this.metadataCatalog));
			}
		}

		// Token: 0x0401A464 RID: 107620
		private TypeDescriptor parentTypeDescriptor;

		// Token: 0x0401A465 RID: 107621
		private IList<TypeDescriptor> childTypeDescriptors = new List<TypeDescriptor>(5);

		// Token: 0x0401A466 RID: 107622
		private AdministrationMetadataCatalog metadataCatalog;
	}
}
