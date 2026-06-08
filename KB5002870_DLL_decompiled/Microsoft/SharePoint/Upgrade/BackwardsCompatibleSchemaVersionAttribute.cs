using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[AttributeUsage(AttributeTargets.Class)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BackwardsCompatibleSchemaVersionAttribute : Attribute
{
	private Version m_verSchema;

	public Version BackwardsCompatibleSchemaVersion => m_verSchema;

	public BackwardsCompatibleSchemaVersionAttribute(string version)
	{
		m_verSchema = new Version(version);
	}
}
