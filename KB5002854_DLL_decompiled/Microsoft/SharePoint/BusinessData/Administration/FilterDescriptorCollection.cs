using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class FilterDescriptorCollection : IEnumerable<FilterDescriptor>, IEnumerable
{
	private Method method;

	private IList<FilterDescriptor> filterDescriptors = new List<FilterDescriptor>(5);

	private AdministrationMetadataCatalog metadataCatalog;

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

	public IEnumerator<FilterDescriptor> GetEnumerator()
	{
		EnsureFilterDescriptors();
		return filterDescriptors.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<FilterDescriptor>)this).GetEnumerator();
	}

	public FilterDescriptor Create(string name, bool isCached, FilterType filterType, string filterField)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return FilterDescriptor.Create(name, isCached, filterType, filterField, method, metadataCatalog);
	}

	internal void EnsureFilterDescriptors()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		filterDescriptors.Clear();
		FilterDescriptorStruct[] filterDescriptorsForMethod = metadataCatalog.ServiceApplicationProxy.GetFilterDescriptorsForMethod(method.Id, method.MetadataCatalog.PartitionId);
		FilterDescriptorStruct[] array = filterDescriptorsForMethod;
		foreach (FilterDescriptorStruct filterDescriptorStruct in array)
		{
			filterDescriptors.Add(new FilterDescriptor(filterDescriptorStruct.Id, filterDescriptorStruct.Name, filterDescriptorStruct.IsCached, filterDescriptorStruct.ObjectVersion, filterDescriptorStruct.MethodId, filterDescriptorStruct.FilterType, filterDescriptorStruct.FilterField, metadataCatalog));
		}
	}
}
