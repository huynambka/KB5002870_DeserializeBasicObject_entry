using System;

namespace Microsoft.Office.Project.Server.Library;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
internal sealed class ULSParameterAttribute : Attribute
{
	private int _order;

	private string _paramName;

	private bool _isCustomerData;

	public int Order => _order;

	public string ParamName => _paramName;

	public bool IsCustomerData => _isCustomerData;

	public ULSParameterAttribute(int order, string paramName, bool isCustomerData = false)
	{
		_order = order;
		_paramName = paramName;
		_isCustomerData = isCustomerData;
	}
}
