using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Upgrade;

[AttributeUsage(AttributeTargets.Class)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class BackwardsCompatibleQueryComponentSchemaVersionAttribute : Attribute
{
	private Version m_verSchema;

	internal Version BackwardsCompatibleSchemaVersion => m_verSchema;

	internal BackwardsCompatibleQueryComponentSchemaVersionAttribute(string version)
	{
		m_verSchema = new Version(version);
	}
}
