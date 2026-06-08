using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
internal class SPClientSideCustomActionElement
{
	[DataMember(Name = "title")]
	internal string Title { get; private set; }

	[DataMember(Name = "location")]
	internal string Location { get; private set; }

	[DataMember(Name = "registrationType")]
	internal string RegistrationType { get; private set; }

	[DataMember(Name = "registrationId")]
	internal string RegistrationId { get; private set; }

	[DataMember(Name = "clientSideComponentId")]
	internal Guid ClientSideComponentId { get; private set; }

	[DataMember(Name = "clientSideComponentProperties")]
	internal string ClientSideComponentProperties { get; private set; }

	[DataMember(Name = "sequence")]
	internal int Sequence { get; private set; }

	[DataMember(Name = "requireSiteAdministrator")]
	internal bool RequireSiteAdministrator { get; private set; }

	[DataMember(Name = "rights")]
	internal SPBasePermissions_Client Rights { get; private set; }

	[DataMember(Name = "id")]
	internal string Id { get; private set; }

	internal SPClientSideCustomActionElement(SPCustomActionElement customAction)
	{
		if (customAction == null)
		{
			throw new ArgumentNullException("customAction");
		}
		Title = customAction.Title;
		Location = customAction.Location;
		ClientSideComponentId = customAction.ClientSideComponentId;
		ClientSideComponentProperties = customAction.ClientSideComponentProperties;
		RegistrationType = customAction.RegistrationType;
		RegistrationId = customAction.RegistrationId;
		Sequence = customAction.Sequence;
		RequireSiteAdministrator = customAction.RequireSiteAdministrator;
		Rights = customAction.Rights_Client;
		Id = customAction.Id;
	}
}
