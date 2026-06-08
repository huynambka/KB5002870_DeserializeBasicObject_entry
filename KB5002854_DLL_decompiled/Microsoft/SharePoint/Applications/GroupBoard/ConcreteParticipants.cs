using System;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class ConcreteParticipants : IParticipants
{
	private SPWeb m_web;

	private string m_lookupValue;

	public ConcreteParticipants(SPWeb web, string lookupValue)
	{
		m_web = web;
		m_lookupValue = lookupValue;
	}

	public static IParticipants Create(SPWeb web, string lookupValue)
	{
		return new ConcreteParticipants(web, lookupValue);
	}

	private string[] ExpandGroupId(string[] ids)
	{
		ConcreteSchedule concreteSchedule = new ConcreteSchedule();
		concreteSchedule.Web = m_web;
		return concreteSchedule.ExpandGroupId(ids);
	}

	public void AddRole(SPSecurableObject securableObject, SPRoleType role)
	{
		string lookupValue = m_lookupValue;
		SPRoleAssignmentCollection roleAssignments = securableObject.RoleAssignments;
		string[] ids = GroupBoardUtility.LookupValueIds(lookupValue);
		ids = ExpandGroupId(ids);
		string[] array = ids;
		foreach (string value in array)
		{
			int id = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			SPRoleDefinitionBindingCollection sPRoleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
			sPRoleDefinitionBindingCollection.Add(m_web.RoleDefinitions.GetByType(role));
			SPUser byID = m_web.SiteUsers.GetByID(id);
			SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(byID);
			sPRoleAssignment.ImportRoleDefinitionBindings(sPRoleDefinitionBindingCollection);
			roleAssignments.Add(sPRoleAssignment);
		}
	}
}
