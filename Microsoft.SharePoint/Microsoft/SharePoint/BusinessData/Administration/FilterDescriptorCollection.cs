using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035D1 RID: 13777
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class FilterDescriptorCollection : IEnumerable<FilterDescriptor>, IEnumerable
	{
		// Token: 0x0602008B RID: 131211 RVA: 0x00B18CAC File Offset: 0x00B16EAC
		internal FilterDescriptorCollection(Method method, AdministrationMetadataCatalog metadataCatalog)
		{
			this.method = method;
			if (this.method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			this.metadataCatalog = metadataCatalog;
		}

		// Token: 0x0602008C RID: 131212 RVA: 0x00B18CFA File Offset: 0x00B16EFA
		public IEnumerator<FilterDescriptor> GetEnumerator()
		{
			this.EnsureFilterDescriptors();
			return this.filterDescriptors.GetEnumerator();
		}

		// Token: 0x0602008D RID: 131213 RVA: 0x00B18D0D File Offset: 0x00B16F0D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<FilterDescriptor>)this).GetEnumerator();
		}

		// Token: 0x0602008E RID: 131214 RVA: 0x00B18D15 File Offset: 0x00B16F15
		public FilterDescriptor Create(string name, bool isCached, FilterType filterType, string filterField)
		{
			return FilterDescriptor.Create(name, isCached, filterType, filterField, this.method, this.metadataCatalog);
		}

		// Token: 0x0602008F RID: 131215 RVA: 0x00B18D30 File Offset: 0x00B16F30
		internal void EnsureFilterDescriptors()
		{
			this.filterDescriptors.Clear();
			FilterDescriptorStruct[] filterDescriptorsForMethod = this.metadataCatalog.ServiceApplicationProxy.GetFilterDescriptorsForMethod(this.method.Id, this.method.MetadataCatalog.PartitionId);
			foreach (FilterDescriptorStruct filterDescriptorStruct in filterDescriptorsForMethod)
			{
				this.filterDescriptors.Add(new FilterDescriptor(filterDescriptorStruct.Id, filterDescriptorStruct.Name, filterDescriptorStruct.IsCached, filterDescriptorStruct.ObjectVersion, filterDescriptorStruct.MethodId, filterDescriptorStruct.FilterType, filterDescriptorStruct.FilterField, this.metadataCatalog));
			}
		}

		// Token: 0x0401A409 RID: 107529
		private Method method;

		// Token: 0x0401A40A RID: 107530
		private IList<FilterDescriptor> filterDescriptors = new List<FilterDescriptor>(5);

		// Token: 0x0401A40B RID: 107531
		private AdministrationMetadataCatalog metadataCatalog;
	}
}
