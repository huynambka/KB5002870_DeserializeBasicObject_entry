using System;

namespace Microsoft.SharePoint.Packaging;

internal class WebIdTokenValue : ITokenValue
{
	private Guid value;

	public Guid Value => value;

	public WebIdTokenValue(Guid value)
	{
		this.value = value;
	}
}
