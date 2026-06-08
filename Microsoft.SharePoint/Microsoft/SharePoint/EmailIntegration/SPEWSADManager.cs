using System;
using System.DirectoryServices;
using System.Runtime.InteropServices;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A64 RID: 6756
	internal class SPEWSADManager : IDisposable
	{
		// Token: 0x06010EE8 RID: 69352 RVA: 0x0068E7F4 File Offset: 0x0068C9F4
		internal SPEWSADManager()
		{
		}

		// Token: 0x1700538B RID: 21387
		// (get) Token: 0x06010EE9 RID: 69353 RVA: 0x0068E7FC File Offset: 0x0068C9FC
		// (set) Token: 0x06010EEA RID: 69354 RVA: 0x0068E88C File Offset: 0x0068CA8C
		internal string ADContainer
		{
			get
			{
				if (this.mADContainer == null)
				{
					using (SPSite spsite = new SPSite(SPFarm.Local, SPAlternateUrl.ContextUri, false, SPUserToken.SystemAccount))
					{
						SPWeb rootWeb = spsite.RootWeb;
						if (rootWeb.AllProperties.ContainsKey("EmailWebService_ADContainer"))
						{
							this.mADContainer = rootWeb.AllProperties["EmailWebService_ADContainer"] as string;
						}
						else
						{
							this.mADContainer = string.Empty;
						}
					}
				}
				return this.mADContainer;
			}
			set
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				SPWeb spweb = contextWeb;
				if (!contextWeb.IsRootWeb)
				{
					spweb = contextWeb.Site.RootWeb;
				}
				SPEWSUtil.ValidateADContainerValue(value);
				if (spweb.AllProperties.ContainsKey("EmailWebService_ADContainer"))
				{
					spweb.AllProperties["EmailWebService_ADContainer"] = value;
				}
				else
				{
					spweb.AllProperties.Add("EmailWebService_ADContainer", value);
				}
				spweb.Update();
				this.mADContainer = value;
			}
		}

		// Token: 0x1700538C RID: 21388
		// (get) Token: 0x06010EEB RID: 69355 RVA: 0x0068E904 File Offset: 0x0068CB04
		private DirectoryEntry ConfiguredADContainer
		{
			get
			{
				if (this.mConfiguredADNode == null)
				{
					try
					{
						string adcontainer = this.ADContainer;
						if (!string.IsNullOrEmpty(adcontainer))
						{
							using (SecurityContext.RevertToSelf())
							{
								DirectoryEntry directoryEntry = new DirectoryEntry("LDAP://" + adcontainer);
								this.mConfiguredADNode = directoryEntry;
								SPEWSUtil.EnsureCredentialsOnADObj(this.mConfiguredADNode);
							}
						}
					}
					catch (Exception ex)
					{
						SPEWSUtil.LogException("SPEWSADManager::ConfiguredADContainer", ex);
					}
				}
				return this.mConfiguredADNode;
			}
		}

		// Token: 0x06010EEC RID: 69356 RVA: 0x0068E994 File Offset: 0x0068CB94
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

		// Token: 0x06010EED RID: 69357 RVA: 0x0068EAA0 File Offset: 0x0068CCA0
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
						directoryEntry = this.ValidateADContactValue((string)memberList);
						distGroupEntry.Properties["member"].Add(directoryEntry.Properties["distinguishedName"].Value);
					}
				}
				else if (memberList is object[])
				{
					foreach (object obj in (object[])memberList)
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
				if (directoryEntry != null)
				{
					directoryEntry.Close();
				}
			}
		}

		// Token: 0x06010EEE RID: 69358 RVA: 0x0068EC44 File Offset: 0x0068CE44
		private DirectoryEntry ValidateADContactValue(string strContactName)
		{
			string text = "CN=" + strContactName;
			DirectoryEntry directoryEntry = null;
			DirectoryEntry directoryEntry2;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					directoryEntry = this.ConfiguredADContainer.Children.Find(text, "contact");
					if (directoryEntry == null || directoryEntry.Name == null)
					{
						throw new ADObjectNotFoundException("Object " + strContactName + " was not found on the ldap server");
					}
				}
				directoryEntry2 = directoryEntry;
			}
			catch (COMException ex)
			{
				SPEWSUtil.ThrowADException("SPEWSADManager:ValidateADContactValue", ex);
				directoryEntry2 = null;
			}
			catch (Exception ex2)
			{
				throw new ADException("Exception was thrown in ValidateADContactValue while validating contact " + strContactName, ex2);
			}
			return directoryEntry2;
		}

		// Token: 0x06010EEF RID: 69359 RVA: 0x0068ED00 File Offset: 0x0068CF00
		internal RequestStatus CreateContact(string Alias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags)
		{
			if (string.IsNullOrEmpty(this.ADContainer))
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
					directoryEntry = this.ConfiguredADContainer.Children.Add("CN=" + Alias, "contact");
					SPEWSUtil.EnsureCredentialsOnADObj(directoryEntry);
					this.SetContactProperties(directoryEntry, Alias, true, FirstName, LastName, ForwardingEmail, Flags);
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
				if (directoryEntry != null)
				{
					directoryEntry.Close();
				}
			}
			return RequestStatus.InternalError;
		}

		// Token: 0x06010EF0 RID: 69360 RVA: 0x0068EDF0 File Offset: 0x0068CFF0
		internal RequestStatus DeleteContact(string Alias)
		{
			if (string.IsNullOrEmpty(this.ADContainer))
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
					directoryEntry = this.ConfiguredADContainer.Children.Find("CN=" + Alias);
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
				if (directoryEntry != null)
				{
					directoryEntry.Close();
				}
			}
			return RequestStatus.InternalError;
		}

		// Token: 0x06010EF1 RID: 69361 RVA: 0x0068EEB4 File Offset: 0x0068D0B4
		internal RequestStatus ModifyContact(string OldAlias, string NewAlias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags)
		{
			if (string.IsNullOrEmpty(this.ADContainer))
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
					try
					{
						using (SecurityContext.RevertToSelf())
						{
							directoryEntry = this.ConfiguredADContainer.Children.Find("CN=" + OldAlias, "contact");
							this.SetContactProperties(directoryEntry, OldAlias, false, FirstName, LastName, ForwardingEmail, Flags);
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
					return RequestStatus.InternalError;
				}
				finally
				{
					if (directoryEntry != null)
					{
						directoryEntry.Close();
					}
				}
			}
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
					directoryEntry2 = this.ConfiguredADContainer.Children.Find("CN=" + OldAlias, "contact");
					if (directoryEntry2 == null)
					{
						SPEWSUtil.SPEWSLog("contactEntry returned for alias " + OldAlias + " is null.");
						return RequestStatus.InternalError;
					}
					directoryEntry2.MoveTo(this.ConfiguredADContainer, "CN=" + NewAlias);
					this.SetContactProperties(directoryEntry2, NewAlias, true, FirstName, LastName, ForwardingEmail, Flags);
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
				if (directoryEntry2 != null)
				{
					directoryEntry2.Close();
				}
			}
			return RequestStatus.InternalError;
		}

		// Token: 0x06010EF2 RID: 69362 RVA: 0x0068F0B0 File Offset: 0x0068D2B0
		internal RequestStatus CreateDistributionGroup(string Alias, string Name, string Description, string ContactCN, DistributionGroupFlags Flags)
		{
			return this.CreateDistributionGroup(Alias, Name, Description, ContactCN, true, Flags);
		}

		// Token: 0x06010EF3 RID: 69363 RVA: 0x0068F0C0 File Offset: 0x0068D2C0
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
					directoryEntry = this.ConfiguredADContainer.Children.Add("CN=" + Alias, "group");
					this.SetDistGroupProperties(directoryEntry, Alias, true, Name, Description, memberList, RequireContactValidation, Flags);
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
				if (directoryEntry != null)
				{
					directoryEntry.Close();
				}
			}
			return RequestStatus.InternalError;
		}

		// Token: 0x06010EF4 RID: 69364 RVA: 0x0068F200 File Offset: 0x0068D400
		internal RequestStatus DeleteDistributionGroup(string Alias)
		{
			DirectoryEntry directoryEntry = null;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					directoryEntry = this.ConfiguredADContainer.Children.Find("CN=" + Alias, "group");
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
				if (directoryEntry != null)
				{
					directoryEntry.Close();
				}
			}
			return RequestStatus.InternalError;
		}

		// Token: 0x06010EF5 RID: 69365 RVA: 0x0068F2B0 File Offset: 0x0068D4B0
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
					directoryEntry = this.ConfiguredADContainer.Children.Find("CN=" + OldAlias, "group");
					if (directoryEntry == null)
					{
						SPEWSUtil.SPEWSLog("distGroupEntry returned for alias " + OldAlias + " is null.");
						return RequestStatus.InternalError;
					}
					directoryEntry.MoveTo(this.ConfiguredADContainer, "CN=" + NewAlias);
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
				if (directoryEntry != null)
				{
					directoryEntry.Close();
				}
			}
			return RequestStatus.InternalError;
		}

		// Token: 0x06010EF6 RID: 69366 RVA: 0x0068F3C4 File Offset: 0x0068D5C4
		internal RequestStatus ModifyDistributionGroup(string Alias, string Name, string Description, string ContactCN, DistributionGroupFlags Flags)
		{
			DirectoryEntry directoryEntry = null;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					directoryEntry = this.ConfiguredADContainer.Children.Find("CN=" + Alias, "group");
					this.SetDistGroupProperties(directoryEntry, Alias, false, Name, Description, ContactCN, true, Flags);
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
				if (directoryEntry != null)
				{
					directoryEntry.Close();
				}
			}
			return RequestStatus.InternalError;
		}

		// Token: 0x06010EF7 RID: 69367 RVA: 0x0068F4A4 File Offset: 0x0068D6A4
		internal RequestStatus ChangeUsersMembershipInDistributionGroup(string Alias, string[] AddNt4NameList, string[] DeleteNt4NameList, bool DeleteAllCurrentMembers)
		{
			DirectoryEntry directoryEntry = null;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					directoryEntry = this.ConfiguredADContainer.Children.Find("CN=" + Alias, "group");
					if (!this.DeleteUsersAsMembers(directoryEntry, Alias, DeleteNt4NameList, DeleteAllCurrentMembers))
					{
						return RequestStatus.InternalError;
					}
					directoryEntry.CommitChanges();
					if (this.AddUsersAsMembers(directoryEntry, Alias, AddNt4NameList))
					{
						directoryEntry.CommitChanges();
						return RequestStatus.Success;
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
				if (directoryEntry != null)
				{
					directoryEntry.Close();
				}
			}
			return RequestStatus.InternalError;
		}

		// Token: 0x06010EF8 RID: 69368 RVA: 0x0068F57C File Offset: 0x0068D77C
		internal RequestStatus ChangeContactsMembershipInDistributionGroup(string Alias, string[] AddListForContacts, string[] DeleteListForContacts, bool DeleteAllCurrentMembers)
		{
			DirectoryEntry directoryEntry = null;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					directoryEntry = this.ConfiguredADContainer.Children.Find("CN=" + Alias, "group");
					if (!this.DeleteContactsAsMembers(directoryEntry, Alias, DeleteListForContacts, DeleteAllCurrentMembers))
					{
						return RequestStatus.InvalidMember;
					}
					directoryEntry.CommitChanges();
					if (this.AddContactsAsMembers(directoryEntry, Alias, AddListForContacts))
					{
						directoryEntry.CommitChanges();
						return RequestStatus.Success;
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
				if (directoryEntry != null)
				{
					directoryEntry.Close();
				}
			}
			return RequestStatus.InternalError;
		}

		// Token: 0x06010EF9 RID: 69369 RVA: 0x0068F678 File Offset: 0x0068D878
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

		// Token: 0x06010EFA RID: 69370 RVA: 0x0068F72C File Offset: 0x0068D92C
		private bool AddUsersAsMembers(DirectoryEntry distGroupEntry, string Alias, string[] MembersNt4NameList)
		{
			if (MembersNt4NameList == null || MembersNt4NameList.Length == 0)
			{
				SPEWSUtil.SPEWSLog("No new users to add to distribution group " + Alias);
				return true;
			}
			foreach (string text in MembersNt4NameList)
			{
				if (text != null && text.Length > 0)
				{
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
			}
			return true;
		}

		// Token: 0x06010EFB RID: 69371 RVA: 0x0068F7DC File Offset: 0x0068D9DC
		private bool AddContactsAsMembers(DirectoryEntry distGroupEntry, string Alias, string[] ContactsCanonicalNameList)
		{
			if (ContactsCanonicalNameList == null || ContactsCanonicalNameList.Length == 0)
			{
				SPEWSUtil.SPEWSLog("No new contacts to add to distribution group " + Alias);
				return true;
			}
			foreach (string text in ContactsCanonicalNameList)
			{
				if (text != null && text.Length > 0)
				{
					DirectoryEntry directoryEntry = null;
					try
					{
						directoryEntry = this.ValidateADContactValue(text);
						distGroupEntry.Properties["member"].Add(directoryEntry.Properties["distinguishedName"].Value);
					}
					catch (ADException ex)
					{
						SPEWSUtil.LogException("SPEWSADManager::AddContactsAsMembers Contact: " + text, ex);
					}
					finally
					{
						if (directoryEntry != null)
						{
							directoryEntry.Close();
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06010EFC RID: 69372 RVA: 0x0068F89C File Offset: 0x0068DA9C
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
				if (!string.IsNullOrEmpty(text))
				{
					DirectoryEntry directoryEntry = null;
					try
					{
						directoryEntry = this.ValidateADContactValue(text);
						distGroupEntry.Properties["member"].Remove(directoryEntry.Properties["distinguishedName"].Value);
					}
					catch (ADException ex)
					{
						SPEWSUtil.LogException("SPEWSADManager::DeleteContactsAsMembers", ex);
						return false;
					}
					finally
					{
						if (directoryEntry != null)
						{
							directoryEntry.Close();
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06010EFD RID: 69373 RVA: 0x0068F984 File Offset: 0x0068DB84
		public void Dispose()
		{
			if (this.mConfiguredADNode != null)
			{
				this.mConfiguredADNode.Close();
				this.mConfiguredADNode = null;
			}
		}

		// Token: 0x0400AD8D RID: 44429
		private const string SMTP_PREFIX = "SMTP:";

		// Token: 0x0400AD8E RID: 44430
		private const string LDAP_PREFIX = "LDAP://";

		// Token: 0x0400AD8F RID: 44431
		private const string CN_FILTER = "CN=";

		// Token: 0x0400AD90 RID: 44432
		private const string CONTACT_SCHEMA_NAME = "contact";

		// Token: 0x0400AD91 RID: 44433
		private const string GROUP_SCHEMA_NAME = "group";

		// Token: 0x0400AD92 RID: 44434
		private const string EMAILWEBSERVICE_ADCONTAINER_KEY = "EmailWebService_ADContainer";

		// Token: 0x0400AD93 RID: 44435
		private DirectoryEntry mConfiguredADNode;

		// Token: 0x0400AD94 RID: 44436
		private string mADContainer;
	}
}
