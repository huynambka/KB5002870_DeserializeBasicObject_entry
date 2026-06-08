using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
public sealed class ParameterOutProperty
{
	private string parameterName;

	private string parameterDisplayName;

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
