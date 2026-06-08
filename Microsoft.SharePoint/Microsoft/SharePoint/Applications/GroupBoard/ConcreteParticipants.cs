using System;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034D9 RID: 13529
	internal sealed class ConcreteParticipants : IParticipants
	{
		// Token: 0x0601F8C7 RID: 129223 RVA: 0x00AF5839 File Offset: 0x00AF3A39
		public ConcreteParticipants(SPWeb web, string lookupValue)
		{
			this.m_web = web;
			this.m_lookupValue = lookupValue;
		}

		// Token: 0x0601F8C8 RID: 129224 RVA: 0x00AF584F File Offset: 0x00AF3A4F
		public static IParticipants Create(SPWeb web, string lookupValue)
		{
			return new ConcreteParticipants(web, lookupValue);
		}

		// Token: 0x0601F8C9 RID: 129225 RVA: 0x00AF5858 File Offset: 0x00AF3A58
		private string[] ExpandGroupId(string[] ids)
		{
			return new ConcreteSchedule
			{
				Web = this.m_web
			}.ExpandGroupId(ids);
		}

		// Token: 0x0601F8CA RID: 129226 RVA: 0x00AF5880 File Offset: 0x00AF3A80
		public void AddRole(SPSecurableObject securableObject, SPRoleType role)
		{
			string lookupValue = this.m_lookupValue;
			SPRoleAssignmentCollection roleAssignments = securableObject.RoleAssignments;
			string[] array = GroupBoardUtility.LookupValueIds(lookupValue);
			array = this.ExpandGroupId(array);
			foreach (string text in array)
			{
				int num = Convert.ToInt32(text, CultureInfo.InvariantCulture);
				SPRoleDefinitionBindingCollection sproleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
				sproleDefinitionBindingCollection.Add(this.m_web.RoleDefinitions.GetByType(role));
				SPUser byID = this.m_web.SiteUsers.GetByID(num);
				SPRoleAssignment sproleAssignment = new SPRoleAssignment(byID);
				sproleAssignment.ImportRoleDefinitionBindings(sproleDefinitionBindingCollection);
				roleAssignments.Add(sproleAssignment);
			}
		}

		// Token: 0x04019DE8 RID: 105960
		private SPWeb m_web;

		// Token: 0x04019DE9 RID: 105961
		private string m_lookupValue;
	}
}
