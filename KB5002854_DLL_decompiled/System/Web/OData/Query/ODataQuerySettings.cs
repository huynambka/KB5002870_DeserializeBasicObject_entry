using System.Web.Http;

namespace System.Web.OData.Query;

public class ODataQuerySettings
{
	private HandleNullPropagationOption _handleNullPropagationOption;

	private int? _pageSize;

	private int? _modelBoundPageSize;

	internal int? ModelBoundPageSize
	{
		get
		{
			return _modelBoundPageSize;
		}
		set
		{
			if (value.HasValue && value <= 0)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 1);
			}
			_modelBoundPageSize = value;
		}
	}

	public bool EnsureStableOrdering { get; set; }

	public HandleNullPropagationOption HandleNullPropagation
	{
		get
		{
			return _handleNullPropagationOption;
		}
		set
		{
			HandleNullPropagationOptionHelper.Validate(value, "value");
			_handleNullPropagationOption = value;
		}
	}

	public bool EnableConstantParameterization { get; set; }

	public int? PageSize
	{
		get
		{
			return _pageSize;
		}
		set
		{
			if (value.HasValue && value <= 0)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 1);
			}
			_pageSize = value;
		}
	}

	public ODataQuerySettings()
	{
		EnsureStableOrdering = true;
		EnableConstantParameterization = true;
	}

	internal void CopyFrom(ODataQuerySettings settings)
	{
		EnsureStableOrdering = settings.EnsureStableOrdering;
		EnableConstantParameterization = settings.EnableConstantParameterization;
		HandleNullPropagation = settings.HandleNullPropagation;
		PageSize = settings.PageSize;
		ModelBoundPageSize = settings.ModelBoundPageSize;
	}
}
