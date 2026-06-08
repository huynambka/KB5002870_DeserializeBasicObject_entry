using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Errors;

internal sealed class ULSMetaData
{
	private ULSCat _category;

	private string[] _parameters;

	private bool[] _customerDataInfo;

	public ULSCat Category => _category;

	public string[] Parameters => _parameters;

	public bool[] CustomerDataInfo => _customerDataInfo;

	public ULSMetaData(ULSCat category, string[] parameters, bool[] customerDataInfo)
	{
		_category = category;
		_parameters = parameters;
		_customerDataInfo = customerDataInfo;
	}
}
