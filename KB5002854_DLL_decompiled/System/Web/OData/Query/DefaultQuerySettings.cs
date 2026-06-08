using System.Web.Http;

namespace System.Web.OData.Query;

public class DefaultQuerySettings
{
	private bool _enableFilter;

	private bool _enableOrderBy;

	private bool _enableExpand;

	private bool _enableCount;

	private bool _enableSelect;

	private int? _maxTop = 0;

	public bool EnableExpand
	{
		get
		{
			return _enableExpand;
		}
		set
		{
			_enableExpand = value;
		}
	}

	public bool EnableSelect
	{
		get
		{
			return _enableSelect;
		}
		set
		{
			_enableSelect = value;
		}
	}

	public bool EnableCount
	{
		get
		{
			return _enableCount;
		}
		set
		{
			_enableCount = value;
		}
	}

	public bool EnableOrderBy
	{
		get
		{
			return _enableOrderBy;
		}
		set
		{
			_enableOrderBy = value;
		}
	}

	public bool EnableFilter
	{
		get
		{
			return _enableFilter;
		}
		set
		{
			_enableFilter = value;
		}
	}

	public int? MaxTop
	{
		get
		{
			return _maxTop;
		}
		set
		{
			if (value.HasValue && value < 0)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 0);
			}
			_maxTop = value;
		}
	}
}
