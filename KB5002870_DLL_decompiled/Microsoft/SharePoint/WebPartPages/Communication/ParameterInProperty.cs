using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
public sealed class ParameterInProperty
{
	private string parameterName;

	private string parameterDisplayName;

	private bool required;

	private string description;

	public string ParameterName
	{
		get
		{
			return parameterName;
		}
		set
		{
			parameterName = value;
		}
	}

	public string ParameterDisplayName
	{
		get
		{
			return parameterDisplayName;
		}
		set
		{
			parameterDisplayName = value;
		}
	}

	public bool Required
	{
		get
		{
			return required;
		}
		set
		{
			required = value;
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}
}
