using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[ClientCallableType(ServerTypeId = "508617EA-E4BD-4EC7-817C-B8335C6384A2", Name = "FilterCollection", CollectionChildItemType = typeof(Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.Filter))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class FilterCollection : ReadOnlyCollection<IFilter>
{
	private IFilterCollection m_filterCollection;

	public IFilterCollection BaseFilterCollection => m_filterCollection;

	public FilterCollection(IFilterCollection filterCollection)
		: base(((IReadOnlyCollection<IFilter>)(object)filterCollection).Count)
	{
		if (filterCollection == null)
		{
			return;
		}
		m_filterCollection = filterCollection;
		foreach (IFilter item in (IEnumerable<IFilter>)m_filterCollection)
		{
			Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.Filter t = new Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.Filter(item);
			Add((IFilter)(object)t);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to modify item.")]
	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "The specified argument is null or empty")]
	[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Requested filter cannot be modified. filter modification operation performed on a non-modifiable filter.")]
	[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "A filter item with the given name does not exist.")]
	[ClientCallableExceptionConstraint(FixedId = "outofrange", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "Value at index in the filter is not accessible for modification. This problem occurs due to index out of range.")]
	[ClientCallableMethod]
	internal void SetFilterValue([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string inputFilterName, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.MinValue, Value = 0)] int valueIndex, object value)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(inputFilterName))
		{
			throw new ArgumentNullException("inputFilterName");
		}
		foreach (IFilter item in (IEnumerable<IFilter>)m_filterCollection)
		{
			if (string.Compare(((IMetadataStruct)item.FilterDescriptor).Name, inputFilterName, StringComparison.Ordinal) == 0)
			{
				IUserInputFilter val = (IUserInputFilter)(object)((item is IUserInputFilter) ? item : null);
				if (val == null)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "FilterValueModificationError"));
				}
				if (valueIndex < 0 || valueIndex >= val.ValueCount)
				{
					throw new ArgumentOutOfRangeException("valueIndex", SPResource.GetString(CultureInfo.CurrentUICulture, "FilterModificationInvalidIndex"));
				}
				try
				{
					val[valueIndex] = value;
					return;
				}
				catch (InvalidCastException ex)
				{
					throw new BdcException(ex.Message, (Exception)ex);
				}
			}
		}
		throw new ObjectNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "FilterNameMissing"));
	}
}
