using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[AttributeUsage(AttributeTargets.Class)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TestOwnerAttribute : Attribute
{
	private string m_strTestOwner;

	public string TestOwner => m_strTestOwner;

	public TestOwnerAttribute(string testowner)
	{
		m_strTestOwner = testowner;
	}
}
