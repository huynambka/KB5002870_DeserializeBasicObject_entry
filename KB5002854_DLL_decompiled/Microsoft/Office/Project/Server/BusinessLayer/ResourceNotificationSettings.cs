using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourceNotificationSettings
{
	private Guid m_recipientResourceUid;

	private string m_resourceName;

	private string m_emailAddress;

	private bool m_resourceIsActive;

	public Guid RecipientResourceUid => m_recipientResourceUid;

	public string ResourceName => m_resourceName;

	public string EmailAddress => m_emailAddress;

	public bool ResourceIsActive => m_resourceIsActive;

	internal ResourceNotificationSettings(Guid recipientResourceUid, string resourceName, string emailAddress, bool resourceIsActive)
	{
		m_recipientResourceUid = recipientResourceUid;
		m_resourceName = resourceName;
		m_emailAddress = emailAddress;
		m_resourceIsActive = resourceIsActive;
	}
}
