using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[ClientCallableType(Name = "SharedWithMeDocumentUser", ServerTypeId = "{481BEE8F-8AB5-4E40-BE53-1B091AE6A45F}", ValueObject = true)]
internal class SharedWithMeDocumentUser
{
	[ClientCallableProperty(SetProperty = false)]
	public string Title { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string LoginName { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string SipAddress { get; private set; }

	public SharedWithMeDocumentUser(string title, string loginName, string sip)
	{
		Title = title;
		LoginName = loginName;
		SipAddress = sip;
	}
}
