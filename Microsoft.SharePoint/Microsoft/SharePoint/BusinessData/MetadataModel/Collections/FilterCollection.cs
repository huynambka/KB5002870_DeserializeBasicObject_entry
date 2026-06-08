using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x02003649 RID: 13897
	[ClientCallableType(ServerTypeId = "508617EA-E4BD-4EC7-817C-B8335C6384A2", Name = "FilterCollection", CollectionChildItemType = typeof(Filter))]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class FilterCollection : ReadOnlyCollection<IFilter>
	{
		// Token: 0x0602044F RID: 132175 RVA: 0x00B2E80C File Offset: 0x00B2CA0C
		public FilterCollection(IFilterCollection filterCollection)
			: base(filterCollection.Count)
		{
			if (filterCollection != null)
			{
				this.m_filterCollection = filterCollection;
				foreach (IFilter filter in this.m_filterCollection)
				{
					Filter filter2 = new Filter(filter);
					base.Add(filter2);
				}
			}
		}

		// Token: 0x1700A527 RID: 42279
		// (get) Token: 0x06020450 RID: 132176 RVA: 0x00B2E878 File Offset: 0x00B2CA78
		public IFilterCollection BaseFilterCollection
		{
			get
			{
				return this.m_filterCollection;
			}
		}

		// Token: 0x06020451 RID: 132177 RVA: 0x00B2E880 File Offset: 0x00B2CA80
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to modify item.")]
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Requested filter cannot be modified. filter modification operation performed on a non-modifiable filter.")]
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "A filter item with the given name does not exist.")]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "The specified argument is null or empty")]
		[ClientCallableExceptionConstraint(FixedId = "outofrange", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "Value at index in the filter is not accessible for modification. This problem occurs due to index out of range.")]
		internal void SetFilterValue([ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] string inputFilterName, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.MinValue, Value = 0)] int valueIndex, object value)
		{
			if (string.IsNullOrEmpty(inputFilterName))
			{
				throw new ArgumentNullException("inputFilterName");
			}
			foreach (IFilter filter in this.m_filterCollection)
			{
				if (string.Compare(filter.FilterDescriptor.Name, inputFilterName, StringComparison.Ordinal) == 0)
				{
					IUserInputFilter userInputFilter = filter as IUserInputFilter;
					if (userInputFilter == null)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "FilterValueModificationError", new object[0]));
					}
					if (valueIndex < 0 || valueIndex >= userInputFilter.ValueCount)
					{
						throw new ArgumentOutOfRangeException("valueIndex", SPResource.GetString(CultureInfo.CurrentUICulture, "FilterModificationInvalidIndex", new object[0]));
					}
					try
					{
						userInputFilter[valueIndex] = value;
					}
					catch (InvalidCastException ex)
					{
						throw new BdcException(ex.Message, ex);
					}
					return;
				}
			}
			throw new ObjectNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "FilterNameMissing", new object[0]));
		}

		// Token: 0x0401A58A RID: 107914
		private IFilterCollection m_filterCollection;
	}
}
