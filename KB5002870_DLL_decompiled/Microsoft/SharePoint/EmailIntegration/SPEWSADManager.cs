using System;
using System.DirectoryServices;
using System.Runtime.InteropServices;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.EmailIntegration;

internal class SPEWSADManager : IDisposable
{
	private const string SMTP_PREFIX = "SMTP:";

	private const string LDAP_PREFIX = "LDAP://";

	private const string CN_FILTER = "CN=";

	private const string CONTACT_SCHEMA_NAME = "contact";

	private const string GROUP_SCHEMA_NAME = "group";

	private const string EMAILWEBSERVICE_ADCONTAINER_KEY = "EmailWebService_ADContainer";

	private DirectoryEntry mConfiguredADNode;

	private string mADContainer;

	internal string ADContainer
	{
		get
		{
			if (mADContainer == null)
			{
				using SPSite sPSite = new SPSite(SPFarm.Local, SPAlternateUrl.ContextUri, contextSite: false, SPUserToken.SystemAccount);
				SPWeb rootWeb = sPSite.RootWeb;
				if (rootWeb.AllProperties.ContainsKey("EmailWebService_ADContainer"))
				{
					mADContainer = rootWeb.AllProperties["EmailWebService_ADContainer"] as string;
				}
				else
				{
					mADContainer = string.Empty;
				}
			}
			return mADContainer;
		}
		set
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPWeb sPWeb = contextWeb;
			if (!contextWeb.IsRootWeb)
			{
				sPWeb = contextWeb.Site.RootWeb;
			}
			SPEWSUtil.ValidateADContainerValue(value);
			if (sPWeb.AllProperties.ContainsKey("EmailWebService_ADContainer"))
			{
				sPWeb.AllProperties["EmailWebService_ADContainer"] = value;
			}
			else
			{
				sPWeb.AllProperties.Add("EmailWebService_ADContainer", value);
			}
			sPWeb.Update();
			mADContainer = value;
		}
	}

	private DirectoryEntry ConfiguredADContainer
	{
		get
		{
			if (mConfiguredADNode == null)
			{
				DirectoryEntry directoryEntry = null;
				try
				{
					string aDContainer = ADContainer;
					if (!string.IsNullOrEmpty(aDContainer))
					{
						using (SecurityContext.RevertToSelf())
						{
							directoryEntry = new DirectoryEntry("LDAP://" + aDContainer);
							mConfiguredADNode = directoryEntry;
							SPEWSUtil.EnsureCredentialsOnADObj(mConfiguredADNode);
						}
					}
				}
				catch (Exception ex)
				{
					SPEWSUtil.LogException("SPEWSADManager::ConfiguredADContainer", ex);
				}
			}
			return mConfiguredADNode;
		}
	}

	internal SPEWSADManager()
	{
	}

	private void SetContactProperties(DirectoryEntry contactEntry, string Alias, bool SetAlias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags)
	{
		contactEntry.Properties["givenName"].Value = FirstName;
		contactEntry.Properties["sn"].Value = LastName;
		contactEntry.Properties["displayName"].Value = FirstName + " " + LastName;
		contactEntry.Properties["TargetAddress"].Value = "SMTP:" + ForwardingEmail;
		contactEntry.Properties["mail"].Value = ForwardingEmail;
		contactEntry.Properties["MAPIRecipient"].Value = false;
		contactEntry.Properties["InternetEncoding"].Value = 1310720;
		if (SetAlias)
		{
			contactEntry.Properties["mailNickname"].Value = Alias;
		}
		if (Flags == ContactFlags.OnlyAllowAuthenticatedEmail)
		{
			contactEntry.Properties["msExchRequireAuthToSendTo"].Value = true;
		}
	}

	private void SetDistGroupProperties(DirectoryEntry distGroupEntry, string Alias, bool SetAlias, string Name, string Description, object memberList, bool RequireContactValidation, DistributionGroupFlags Flags)
	{
		DirectoryEntry directoryEntry = null;
		try
		{
			distGroupEntry.Properties["samAccountName"].Add(Alias);
			distGroupEntry.Properties["groupType"].Value = 8;
			distGroupEntry.Properties["displayName"].Value = Name;
			if (!string.IsNullOrEmpty(Description))
			{
				distGroupEntry.Properties["description"].Value = Description;
			}
			if (RequireContactValidation && memberList is string)
			{
				if (((string)memberList).Length > 0)
				{
					directoryEntry = ValidateADContactValue((string)memberList);
					distGroupEntry.Properties["member"].Add(directoryEntry.Properties["distinguishedName"].Value);
				}
			}
			else if (memberList is object[])
			{
				object[] array = (object[])memberList;
				foreach (object obj in array)
				{
					distGroupEntry.Properties["member"].Add(obj.ToString());
				}
			}
			else if (memberList != null && memberList.ToString().Length > 0)
			{
				distGroupEntry.Properties["member"].Add(memberList.ToString());
			}
			if (Flags == DistributionGroupFlags.OnlyAllowAuthenticatedEmail)
			{
				distGroupEntry.Properties["msExchRequireAuthToSendTo"].Value = true;
			}
			if (SetAlias)
			{
				distGroupEntry.Properties["mailNickname"].Value = Alias;
			}
		}
		finally
		{
			directoryEntry?.Close();
		}
	}

	private DirectoryEntry ValidateADContactValue(string strContactName)
	{
		string name = "CN=" + strContactName;
		DirectoryEntry directoryEntry = null;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				directoryEntry = ConfiguredADContainer.Children.Find(name, "contact");
				if (directoryEntry == null || directoryEntry.Name == null)
				{
					throw new ADObjectNotFoundException("Object " + strContactName + " was not found on the ldap server");
				}
			}
			return directoryEntry;
		}
		catch (COMException ex)
		{
			SPEWSUtil.ThrowADException("SPEWSADManager:ValidateADContactValue", ex);
			return null;
		}
		catch (Exception ex2)
		{
			throw new ADException("Exception was thrown in ValidateADContactValue while validating contact " + strContactName, ex2);
		}
	}

	internal RequestStatus CreateContact(string Alias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags)
	{
		if (string.IsNullOrEmpty(ADContainer))
		{
			return RequestStatus.ServiceNotConfigured;
		}
		if (!SPEWSUtil.IsValidContactAlias(Alias))
		{
			return RequestStatus.InvalidArgument;
		}
		DirectoryEntry directoryEntry = null;
		try
		{
			if (!SPEWSUtil.IsMailNickNameUnique(Alias))
			{
				return RequestStatus.DuplicateAlias;
			}
			using (SecurityContext.RevertToSelf())
			{
				directoryEntry = ConfiguredADContainer.Children.Add("CN=" + Alias, "contact");
				SPEWSUtil.EnsureCredentialsOnADObj(directoryEntry);
				SetContactProperties(directoryEntry, Alias, SetAlias: true, FirstName, LastName, ForwardingEmail, Flags);
				directoryEntry.CommitChanges();
			}
			return RequestStatus.Success;
		}
		catch (COMException ex)
		{
			return SPEWSUtil.LogCOMException("SPEWSADManager::CreateContact", ex);
		}
		catch (Exception ex2)
		{
			SPEWSUtil.LogException("SPEWSADManager::CreateContact", ex2);
		}
		finally
		{
			directoryEntry?.Close();
		}
		return RequestStatus.InternalError;
	}

	internal RequestStatus DeleteContact(string Alias)
	{
		if (string.IsNullOrEmpty(ADContainer))
		{
			return RequestStatus.ServiceNotConfigured;
		}
		if (!SPEWSUtil.IsValidContactAlias(Alias))
		{
			return RequestStatus.InvalidArgument;
		}
		DirectoryEntry directoryEntry = null;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				directoryEntry = ConfiguredADContainer.Children.Find("CN=" + Alias);
				directoryEntry.DeleteTree();
			}
			return RequestStatus.Success;
		}
		catch (COMException ex)
		{
			return SPEWSUtil.LogCOMException("SPEWSADManager::DeleteContact", ex);
		}
		catch (Exception ex2)
		{
			SPEWSUtil.LogException("SPEWSADManager::DeleteContact", ex2);
		}
		finally
		{
			directoryEntry?.Close();
		}
		return RequestStatus.InternalError;
	}

	internal RequestStatus ModifyContact(string OldAlias, string NewAlias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags)
	{
		if (string.IsNullOrEmpty(ADContainer))
		{
			return RequestStatus.ServiceNotConfigured;
		}
		if (!SPEWSUtil.IsValidContactAlias(OldAlias))
		{
			return RequestStatus.InvalidArgument;
		}
		if (string.IsNullOrEmpty(NewAlias) || string.Compare(OldAlias, NewAlias, StringComparison.OrdinalIgnoreCase) == 0)
		{
			DirectoryEntry directoryEntry = null;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					directoryEntry = ConfiguredADContainer.Children.Find("CN=" + OldAlias, "contact");
					SetContactProperties(directoryEntry, OldAlias, SetAlias: false, FirstName, LastName, ForwardingEmail, Flags);
					directoryEntry.CommitChanges();
				}
				return RequestStatus.Success;
			}
			catch (COMException ex)
			{
				return SPEWSUtil.LogCOMException("SPEWSADManager::ModifyContact", ex);
			}
			catch (Exception ex2)
			{
				SPEWSUtil.LogException("SPEWSADManager::ModifyContact", ex2);
			}
			finally
			{
				directoryEntry?.Close();
			}
		}
		else
		{
			if (!SPEWSUtil.IsValidContactAlias(NewAlias))
			{
				return RequestStatus.InvalidArgument;
			}
			DirectoryEntry directoryEntry2 = null;
			try
			{
				if (!SPEWSUtil.IsMailNickNameUnique(NewAlias))
				{
					return RequestStatus.DuplicateAlias;
				}
				using (SecurityContext.RevertToSelf())
				{
					directoryEntry2 = ConfiguredADContainer.Children.Find("CN=" + OldAlias, "contact");
					if (directoryEntry2 == null)
					{
						SPEWSUtil.SPEWSLog("contactEntry returned for alias " + OldAlias + " is null.");
						return RequestStatus.InternalError;
					}
					directoryEntry2.MoveTo(ConfiguredADContainer, "CN=" + NewAlias);
					SetContactProperties(directoryEntry2, NewAlias, SetAlias: true, FirstName, LastName, ForwardingEmail, Flags);
					directoryEntry2.CommitChanges();
				}
				return RequestStatus.Success;
			}
			catch (COMException ex3)
			{
				return SPEWSUtil.LogCOMException("SPEWSADManager::ModifyContact", ex3);
			}
			catch (Exception ex4)
			{
				SPEWSUtil.LogException("SPEWSADManager::ModifyContact", ex4);
			}
			finally
			{
				directoryEntry2?.Close();
			}
		}
		return RequestStatus.InternalError;
	}

	internal RequestStatus CreateDistributionGroup(string Alias, string Name, string Description, string ContactCN, DistributionGroupFlags Flags)
	{
		return CreateDistributionGroup(Alias, Name, Description, ContactCN, RequireContactValidation: true, Flags);
	}

	private RequestStatus CreateDistributionGroup(string Alias, string Name, string Description, object memberList, bool RequireContactValidation, DistributionGroupFlags Flags)
	{
		if (!SPEWSUtil.IsValidDistributionGroupAlias(Alias))
		{
			return RequestStatus.InvalidArgument;
		}
		DirectoryEntry directoryEntry = null;
		try
		{
			if (!SPEWSUtil.IsMailNickNameUnique(Alias))
			{
				return RequestStatus.DuplicateAlias;
			}
			SPEWSUtil.SPEWSLog("CreateDistributionGroup");
			SPEWSUtil.SPEWSLog("Alias: " + Alias);
			SPEWSUtil.SPEWSLog("Name: " + Name);
			if (memberList != null)
			{
				SPEWSUtil.SPEWSLog("memberList: " + memberList.ToString());
			}
			using (SecurityContext.RevertToSelf())
			{
				directoryEntry = ConfiguredADContainer.Children.Add("CN=" + Alias, "group");
				SetDistGroupProperties(directoryEntry, Alias, SetAlias: true, Name, Description, memberList, RequireContactValidation, Flags);
				directoryEntry.CommitChanges();
			}
			return RequestStatus.Success;
		}
		catch (COMException ex)
		{
			return SPEWSUtil.LogCOMException("SPEWSADManager::CreateDistributionGroup", ex);
		}
		catch (ADException ex2)
		{
			SPEWSUtil.LogException("SPEWSADManager::CreateDistributionGroup", ex2);
			return RequestStatus.ObjectNotFound;
		}
		catch (Exception ex3)
		{
			SPEWSUtil.LogException("SPEWSADManager::CreateDistributionGroup", ex3);
		}
		finally
		{
			directoryEntry?.Close();
		}
		return RequestStatus.InternalError;
	}

	internal RequestStatus DeleteDistributionGroup(string Alias)
	{
		DirectoryEntry directoryEntry = null;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				directoryEntry = ConfiguredADContainer.Children.Find("CN=" + Alias, "group");
				directoryEntry.DeleteTree();
			}
			return RequestStatus.Success;
		}
		catch (COMException ex)
		{
			return SPEWSUtil.LogCOMException("SPEWSADManager::DeleteDistributionGroup", ex);
		}
		catch (Exception ex2)
		{
			SPEWSUtil.LogException("SPEWSADManager::DeleteDistributionGroup", ex2);
		}
		finally
		{
			directoryEntry?.Close();
		}
		return RequestStatus.InternalError;
	}

	internal RequestStatus RenameDistributionGroup(string OldAlias, string NewAlias)
	{
		if (!SPEWSUtil.IsValidDistributionGroupAlias(NewAlias))
		{
			return RequestStatus.InvalidArgument;
		}
		DirectoryEntry directoryEntry = null;
		try
		{
			if (!SPEWSUtil.IsMailNickNameUnique(NewAlias))
			{
				return RequestStatus.DuplicateAlias;
			}
			using (SecurityContext.RevertToSelf())
			{
				directoryEntry = ConfiguredADContainer.Children.Find("CN=" + OldAlias, "group");
				if (directoryEntry == null)
				{
					SPEWSUtil.SPEWSLog("distGroupEntry returned for alias " + OldAlias + " is null.");
					return RequestStatus.InternalError;
				}
				directoryEntry.MoveTo(ConfiguredADContainer, "CN=" + NewAlias);
				directoryEntry.Properties["mailNickname"].Value = NewAlias;
				directoryEntry.CommitChanges();
			}
			return RequestStatus.Success;
		}
		catch (COMException ex)
		{
			return SPEWSUtil.LogCOMException("SPEWSADManager::RenameDistributionGroup", ex);
		}
		catch (Exception ex2)
		{
			SPEWSUtil.LogException("SPEWSADManager::RenameDistributionGroup", ex2);
		}
		finally
		{
			directoryEntry?.Close();
		}
		return RequestStatus.InternalError;
	}

	internal RequestStatus ModifyDistributionGroup(string Alias, string Name, string Description, string ContactCN, DistributionGroupFlags Flags)
	{
		DirectoryEntry directoryEntry = null;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				directoryEntry = ConfiguredADContainer.Children.Find("CN=" + Alias, "group");
				SetDistGroupProperties(directoryEntry, Alias, SetAlias: false, Name, Description, ContactCN, RequireContactValidation: true, Flags);
				directoryEntry.CommitChanges();
			}
			return RequestStatus.Success;
		}
		catch (COMException ex)
		{
			return SPEWSUtil.LogCOMException("SPEWSADManager::ModifyDistributionGroup", ex);
		}
		catch (ADException ex2)
		{
			SPEWSUtil.LogException("SPEWSADManager::ModifyDistributionGroup", ex2);
			return RequestStatus.ObjectNotFound;
		}
		catch (Exception ex3)
		{
			SPEWSUtil.LogException("SPEWSADManager::ModifyDistributionGroup", ex3);
		}
		finally
		{
			directoryEntry?.Close();
		}
		return RequestStatus.InternalError;
	}

	internal RequestStatus ChangeUsersMembershipInDistributionGroup(string Alias, string[] AddNt4NameList, string[] DeleteNt4NameList, bool DeleteAllCurrentMembers)
	{
		DirectoryEntry directoryEntry = null;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				directoryEntry = ConfiguredADContainer.Children.Find("CN=" + Alias, "group");
				if (DeleteUsersAsMembers(directoryEntry, Alias, DeleteNt4NameList, DeleteAllCurrentMembers))
				{
					directoryEntry.CommitChanges();
					if (AddUsersAsMembers(directoryEntry, Alias, AddNt4NameList))
					{
						directoryEntry.CommitChanges();
						return RequestStatus.Success;
					}
					return RequestStatus.InternalError;
				}
				return RequestStatus.InternalError;
			}
		}
		catch (COMException ex)
		{
			return SPEWSUtil.LogCOMException("SPEWSADManager::ChangeUsersMembershipInDistributionGroup", ex);
		}
		catch (Exception ex2)
		{
			SPEWSUtil.LogException("SPEWSADManager::ChangeUsersMembershipInDistributionGroup", ex2);
		}
		finally
		{
			directoryEntry?.Close();
		}
		return RequestStatus.InternalError;
	}

	internal RequestStatus ChangeContactsMembershipInDistributionGroup(string Alias, string[] AddListForContacts, string[] DeleteListForContacts, bool DeleteAllCurrentMembers)
	{
		DirectoryEntry directoryEntry = null;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				directoryEntry = ConfiguredADContainer.Children.Find("CN=" + Alias, "group");
				if (DeleteContactsAsMembers(directoryEntry, Alias, DeleteListForContacts, DeleteAllCurrentMembers))
				{
					directoryEntry.CommitChanges();
					if (AddContactsAsMembers(directoryEntry, Alias, AddListForContacts))
					{
						directoryEntry.CommitChanges();
						return RequestStatus.Success;
					}
					return RequestStatus.InvalidMember;
				}
				return RequestStatus.InvalidMember;
			}
		}
		catch (COMException ex)
		{
			return SPEWSUtil.LogCOMException("SPEWSADManager::ChangeContactsMembershipInDistributionGroup", ex);
		}
		catch (ADException ex2)
		{
			SPEWSUtil.LogException("SPEWSADManager::ChangeContactsMembershipInDistributionGroup", ex2);
			return RequestStatus.ObjectNotFound;
		}
		catch (Exception ex3)
		{
			SPEWSUtil.LogException("SPEWSADManager::ChangeContactsMembershipInDistributionGroup", ex3);
		}
		finally
		{
			directoryEntry?.Close();
		}
		return RequestStatus.InternalError;
	}

	private bool DeleteUsersAsMembers(DirectoryEntry distGroupEntry, string Alias, string[] MembersNt4NameList, bool DeleteCurrentMembers)
	{
		if (DeleteCurrentMembers)
		{
			SPEWSUtil.SPEWSLog("Deleting all members for distribution group " + Alias);
			distGroupEntry.Properties["member"].Clear();
			return true;
		}
		if (MembersNt4NameList == null || MembersNt4NameList.Length == 0)
		{
			SPEWSUtil.SPEWSLog("No new users to delete from the distribution group " + Alias);
			return true;
		}
		foreach (string text in MembersNt4NameList)
		{
			if (text != null && text.Length > 0)
			{
				string text2 = SPEWSUtil.TranslateUser(text);
				if (text2 == null)
				{
					SPEWSUtil.SPEWSLog("SPEWSADManager::DeleteUsersAsMembers Unable to translate user name " + text + " to FQDN name");
					return false;
				}
				distGroupEntry.Properties["member"].Remove(text2);
			}
		}
		return true;
	}

	private bool AddUsersAsMembers(DirectoryEntry distGroupEntry, string Alias, string[] MembersNt4NameList)
	{
		if (MembersNt4NameList == null || MembersNt4NameList.Length == 0)
		{
			SPEWSUtil.SPEWSLog("No new users to add to distribution group " + Alias);
			return true;
		}
		foreach (string text in MembersNt4NameList)
		{
			if (text == null || text.Length <= 0)
			{
				continue;
			}
			try
			{
				string text2 = SPEWSUtil.TranslateUser(text);
				if (text2 == null)
				{
					SPEWSUtil.SPEWSLog("SPEWSADManager::AddUsersAsMembers Unable to translate user name " + text + " to FQDN name");
				}
				else
				{
					distGroupEntry.Properties["member"].Add(text2);
				}
			}
			catch (Exception ex)
			{
				SPEWSUtil.LogException("SPEWSADManager::AddUsersAsMembers Unable to translate user name " + text + " to FQDN name.", ex);
			}
		}
		return true;
	}

	private bool AddContactsAsMembers(DirectoryEntry distGroupEntry, string Alias, string[] ContactsCanonicalNameList)
	{
		if (ContactsCanonicalNameList == null || ContactsCanonicalNameList.Length == 0)
		{
			SPEWSUtil.SPEWSLog("No new contacts to add to distribution group " + Alias);
			return true;
		}
		foreach (string text in ContactsCanonicalNameList)
		{
			if (text == null || text.Length <= 0)
			{
				continue;
			}
			DirectoryEntry directoryEntry = null;
			try
			{
				directoryEntry = ValidateADContactValue(text);
				distGroupEntry.Properties["member"].Add(directoryEntry.Properties["distinguishedName"].Value);
			}
			catch (ADException ex)
			{
				SPEWSUtil.LogException("SPEWSADManager::AddContactsAsMembers Contact: " + text, ex);
			}
			finally
			{
				directoryEntry?.Close();
			}
		}
		return true;
	}

	private bool DeleteContactsAsMembers(DirectoryEntry distGroupEntry, string Alias, string[] ContactsCanonicalNameList, bool DeleteCurrentMembers)
	{
		if (DeleteCurrentMembers)
		{
			SPEWSUtil.SPEWSLog("Deleting all members for distribution group " + Alias);
			distGroupEntry.Properties["member"].Clear();
			return true;
		}
		if (ContactsCanonicalNameList == null || ContactsCanonicalNameList.Length == 0)
		{
			SPEWSUtil.SPEWSLog("No new contacts to delete from distribution group " + Alias);
			return true;
		}
		foreach (string text in ContactsCanonicalNameList)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			DirectoryEntry directoryEntry = null;
			try
			{
				directoryEntry = ValidateADContactValue(text);
				distGroupEntry.Properties["member"].Remove(directoryEntry.Properties["distinguishedName"].Value);
			}
			catch (ADException ex)
			{
				SPEWSUtil.LogException("SPEWSADManager::DeleteContactsAsMembers", ex);
				return false;
			}
			finally
			{
				directoryEntry?.Close();
			}
		}
		return true;
	}

	public void Dispose()
	{
		if (mConfiguredADNode != null)
		{
			mConfiguredADNode.Close();
			mConfiguredADNode = null;
		}
	}
}
