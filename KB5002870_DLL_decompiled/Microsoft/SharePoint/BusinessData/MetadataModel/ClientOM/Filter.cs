using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;

[ClientCallableType(ServerTypeId = "EA36AF83-3D6A-4AE3-9EB1-4ED8E85EB176")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class Filter : IFilter
{
	private IFilter m_filter;

	[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallable]
	internal string Name => ((IMetadataStruct)m_filter.FilterDescriptor).Name;

	[ClientCallable]
	internal string FilterField
	{
		get
		{
			string result = null;
			try
			{
				result = m_filter.FilterDescriptor.FilterField;
			}
			catch (InvalidMetadataObjectException)
			{
			}
			return result;
		}
	}

	[ClientCallable]
	internal string DefaultDisplayName
	{
		get
		{
			string result = null;
			try
			{
				result = ((IMetadataObject)m_filter.FilterDescriptor).GetDefaultDisplayName();
			}
			catch (InvalidMetadataObjectException)
			{
			}
			return result;
		}
	}

	[ClientCallable]
	public string LocalizedDisplayName
	{
		get
		{
			string result = null;
			try
			{
				result = m_filter.LocalizedDisplayName;
			}
			catch (InvalidMetadataObjectException)
			{
			}
			return result;
		}
	}

	[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallable]
	internal string FilterType => Enum.GetName(typeof(FilterType), m_filter.FilterDescriptor.Type);

	[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.MinValue, Value = 0)]
	[ClientCallable]
	internal int ValueCount
	{
		get
		{
			int result = 0;
			IFilter filter = m_filter;
			IUserInputFilter val = (IUserInputFilter)(object)((filter is IUserInputFilter) ? filter : null);
			if (val != null)
			{
				result = val.ValueCount;
			}
			return result;
		}
	}

	public IFilterDescriptor FilterDescriptor => m_filter.FilterDescriptor;

	internal Filter(IFilter filter)
	{
		if (filter == null)
		{
			throw new ArgumentNullException("filter");
		}
		m_filter = filter;
	}
}
