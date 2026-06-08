using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class WebServiceClassAttribute : Attribute
{
	private string _name;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public WebServiceClassAttribute(string name)
	{
		_name = name;
	}
}
