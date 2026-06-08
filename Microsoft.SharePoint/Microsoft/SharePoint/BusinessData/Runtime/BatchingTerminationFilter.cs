using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036F1 RID: 14065
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class BatchingTerminationFilter : OutputFilter, IBatchingTerminationFilter, IOutputFilter, IFilter
	{
		// Token: 0x0602086A RID: 133226 RVA: 0x00B43DD8 File Offset: 0x00B41FD8
		public BatchingTerminationFilter(IFilterDescriptor fd, IMethodInstance mi)
			: base(fd, mi)
		{
			INamedPropertyDictionary properties = fd.GetProperties();
			properties.TryGetValue("TerminationValue", out this.terminationValue);
			if (!properties.ContainsKey("Comparator") || properties["Comparator"] == null)
			{
				return;
			}
			string text = properties["Comparator"] as string;
			if (text == null)
			{
				throw new InvalidMetadataPropertyException("Comparator", fd.Name, fd.GetType(), ExceptionHelper.Instance);
			}
			if (text.Equals("=") || text.Equals("==") || text.StartsWith("equal", StringComparison.OrdinalIgnoreCase))
			{
				this.comparator = ComparisonFilter.Comparator.Equals;
				return;
			}
			if (text.Equals("!=") || text.Equals("<>") || text.StartsWith("notequal", StringComparison.OrdinalIgnoreCase))
			{
				this.comparator = ComparisonFilter.Comparator.NotEquals;
				return;
			}
			throw new InvalidMetadataPropertyException("Comparator", fd.Name, fd.GetType(), ExceptionHelper.Instance);
		}

		// Token: 0x1700A5F5 RID: 42485
		// (get) Token: 0x0602086B RID: 133227 RVA: 0x00B43ED4 File Offset: 0x00B420D4
		public bool IsTerminated
		{
			get
			{
				bool flag = object.Equals(base.Value, this.terminationValue);
				if (this.comparator != ComparisonFilter.Comparator.Equals)
				{
					return !flag;
				}
				return flag;
			}
		}

		// Token: 0x0401A974 RID: 108916
		private const string TerminationValuePropertyName = "TerminationValue";

		// Token: 0x0401A975 RID: 108917
		private const string ComparatorPropertyName = "Comparator";

		// Token: 0x0401A976 RID: 108918
		private object terminationValue;

		// Token: 0x0401A977 RID: 108919
		private ComparisonFilter.Comparator comparator;
	}
}
