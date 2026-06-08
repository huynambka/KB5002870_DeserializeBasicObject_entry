using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AttributeUsage(AttributeTargets.Property)]
public sealed class HtmlDesignerAttribute : Attribute
{
	private string _builderUrl = string.Empty;

	private string _builderType = string.Empty;

	private string _builderArguments = string.Empty;

	private string _dialogArguments = "dialogHeight:570px;dialogWidth:430px;help:no;status:no;resizable:yes";

	public string BuilderUrl => _builderUrl;

	public string HtmlEditorBuilderType
	{
		get
		{
			return _builderType;
		}
		set
		{
			if (value != null)
			{
				_builderType = value;
			}
		}
	}

	public string BuilderArguments
	{
		get
		{
			return _builderArguments;
		}
		set
		{
			if (value != null)
			{
				_builderArguments = value;
			}
		}
	}

	public string DialogFeatures
	{
		get
		{
			return _dialogArguments;
		}
		set
		{
			if (value != null)
			{
				_dialogArguments = value;
			}
		}
	}

	public HtmlDesignerAttribute(string url)
	{
		if (url != null)
		{
			_builderUrl = url;
		}
	}
}
