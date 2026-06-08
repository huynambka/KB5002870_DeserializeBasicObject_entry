using System;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class BatchingTerminationFilter : OutputFilter, IBatchingTerminationFilter, IOutputFilter, IFilter
{
	private const string TerminationValuePropertyName = "TerminationValue";

	private const string ComparatorPropertyName = "Comparator";

	private object terminationValue;

	private ComparisonFilter.Comparator comparator;

	public bool IsTerminated
	{
		get
		{
			bool flag = object.Equals(base.Value, terminationValue);
			if (comparator != ComparisonFilter.Comparator.Equals)
			{
				return !flag;
			}
			return flag;
		}
	}

	public BatchingTerminationFilter(IFilterDescriptor fd, IMethodInstance mi)
		: base(fd, mi)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		INamedPropertyDictionary properties = ((IMetadataObject)fd).GetProperties();
		((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("TerminationValue", ref terminationValue);
		if (!((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("Comparator") || ((IReadOnlyDictionary<string, object>)(object)properties)["Comparator"] == null)
		{
			return;
		}
		if (((IReadOnlyDictionary<string, object>)(object)properties)["Comparator"] is string text)
		{
			if (text.Equals("=") || text.Equals("==") || text.StartsWith("equal", StringComparison.OrdinalIgnoreCase))
			{
				comparator = ComparisonFilter.Comparator.Equals;
				return;
			}
			if (text.Equals("!=") || text.Equals("<>") || text.StartsWith("notequal", StringComparison.OrdinalIgnoreCase))
			{
				comparator = ComparisonFilter.Comparator.NotEquals;
				return;
			}
			throw new InvalidMetadataPropertyException("Comparator", ((IMetadataStruct)fd).Name, ((object)fd).GetType(), ExceptionHelper.Instance);
		}
		throw new InvalidMetadataPropertyException("Comparator", ((IMetadataStruct)fd).Name, ((object)fd).GetType(), ExceptionHelper.Instance);
	}
}
