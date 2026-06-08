using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EB0 RID: 7856
	internal static class SPSharedWithHelper
	{
		// Token: 0x06013729 RID: 79657 RVA: 0x0077CFC4 File Offset: 0x0077B1C4
		internal static SPFieldUserValueCollection AddPrincipalsToSharedWithField(SPWeb web, SPSecurableObject target, IEnumerable<SPPrincipal> principals, bool additivePermissions)
		{
			List<string> list = null;
			return SPSharedWithHelper.AddPrincipalsToSharedWithField(web, target, principals, additivePermissions, out list);
		}

		// Token: 0x0601372A RID: 79658 RVA: 0x0077CFE0 File Offset: 0x0077B1E0
		internal static SPFieldUserValueCollection AddPrincipalsToSharedWithField(SPWeb web, SPSecurableObject target, IEnumerable<SPPrincipal> principals, bool additivePermissions, out List<string> newlyAddedLoginNames)
		{
			List<string> list = null;
			return SPSharedWithHelper.AddPrincipalsToSharedWithField(web, target, principals, additivePermissions, out newlyAddedLoginNames, out list);
		}

		// Token: 0x0601372B RID: 79659 RVA: 0x0077CFFC File Offset: 0x0077B1FC
		internal static SPFieldUserValueCollection AddPrincipalsToSharedWithField(SPWeb web, SPSecurableObject target, IEnumerable<SPPrincipal> principals, bool additivePermissions, out List<string> newlyAddedLoginNames, out List<string> guestUserLoginNames)
		{
			return SPSharedWithHelper.UpdatePrincipalsToSharedWithField(web, target, principals, SPSharedWithHelper.SharedWithFieldUpdateActions.Add, additivePermissions, out newlyAddedLoginNames, out guestUserLoginNames);
		}

		// Token: 0x0601372C RID: 79660 RVA: 0x0077D00C File Offset: 0x0077B20C
		internal static SPFieldUserValueCollection RemovePrincipalsFromSharedWithField(SPWeb web, SPSecurableObject target, IEnumerable<SPPrincipal> principals)
		{
			return SPSharedWithHelper.UpdatePrincipalsToSharedWithField(web, target, principals, SPSharedWithHelper.SharedWithFieldUpdateActions.Remove);
		}

		// Token: 0x0601372D RID: 79661 RVA: 0x0077D018 File Offset: 0x0077B218
		internal static SPFieldUserValueCollection UpdatePrincipalsToSharedWithField(SPWeb web, SPSecurableObject target, IEnumerable<SPPrincipal> principals, SPSharedWithHelper.SharedWithFieldUpdateActions updateAction)
		{
			List<string> list = null;
			return SPSharedWithHelper.UpdatePrincipalsToSharedWithField(web, target, principals, updateAction, out list);
		}

		// Token: 0x0601372E RID: 79662 RVA: 0x0077D03C File Offset: 0x0077B23C
		private static void UpdateSharedWithDetailsAndLastSharedByFields(SPWeb web, SPListItem targetItem, string sharedWithDetailsFieldInternalName, List<string> addedLoginNames, List<string> removedLoginNames, string lastSharedByUserFieldInternalName, string lastSharedByTimeFieldInternalName, bool updateLastSharedByFields, ref bool bItemUpdated)
		{
			Dictionary<string, SPSharedWithHelper.SharedUser> dictionary = null;
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			try
			{
				dictionary = javaScriptSerializer.Deserialize<Dictionary<string, SPSharedWithHelper.SharedUser>>(targetItem.SharedWithDetails);
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, SPSharedWithHelper.SharedUser>();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7094492U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "SPSharedWithHelper.UpdateSharedWithDetailsAndLastSharedByFields: Deserialize Failure: {0} - JSON: {1}\n", new object[] { ex.Message, targetItem.SharedWithDetails });
				return;
			}
			string currentUserLoginName = SPUtility.GetCurrentUserLoginName(web);
			DateTime dateTime = DateTime.Now.ToUniversalTime();
			foreach (string text in addedLoginNames)
			{
				dictionary[text] = new SPSharedWithHelper.SharedUser(dateTime, currentUserLoginName);
			}
			foreach (string text2 in removedLoginNames)
			{
				dictionary.Remove(text2);
			}
			if (addedLoginNames.Count > 0 || removedLoginNames.Count > 0)
			{
				targetItem[sharedWithDetailsFieldInternalName] = javaScriptSerializer.Serialize(dictionary);
				bItemUpdated = true;
				ULS.SendTraceTag(7094493U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedWithHelper.UpdateSharedWithDetailsAndLastSharedByFields: Successfully updated the 'SharedWithDetails' column for list item '{0}' under site '{1}'.", new object[] { targetItem.Url, web.Url });
				if (updateLastSharedByFields && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPDlpLastSharedByTesting))
				{
					bool flag = false;
					SPSharedWithHelper.SharedUser sharedUser;
					if (dictionary == null || dictionary.Values == null || dictionary.Values.Count <= 0)
					{
						sharedUser = null;
					}
					else
					{
						sharedUser = dictionary.Values.OrderBy<SPSharedWithHelper.SharedUser, DateTime>((SPSharedWithHelper.SharedUser s) => s.DateTime).Last<SPSharedWithHelper.SharedUser>();
					}
					SPSharedWithHelper.SharedUser sharedUser2 = sharedUser;
					if (sharedUser2 != null)
					{
						if (targetItem[lastSharedByUserFieldInternalName] == null || !string.Equals((string)targetItem[lastSharedByUserFieldInternalName], sharedUser2.LoginName, StringComparison.InvariantCultureIgnoreCase))
						{
							targetItem[lastSharedByUserFieldInternalName] = sharedUser2.LoginName;
							flag = true;
						}
						if (targetItem[lastSharedByTimeFieldInternalName] == null || ((DateTime)targetItem[lastSharedByTimeFieldInternalName] - sharedUser2.DateTime).Duration() >= TimeSpan.FromSeconds(1.0))
						{
							targetItem[lastSharedByTimeFieldInternalName] = sharedUser2.DateTime;
							flag = true;
						}
					}
					else
					{
						if (targetItem[lastSharedByUserFieldInternalName] != null)
						{
							targetItem[lastSharedByUserFieldInternalName] = null;
							flag = true;
						}
						if (targetItem[lastSharedByTimeFieldInternalName] != null)
						{
							targetItem[lastSharedByTimeFieldInternalName] = null;
							flag = true;
						}
					}
					if (flag)
					{
						bItemUpdated = true;
						ULS.SendTraceTag(8704153U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedWithHelper.UpdateSharedWithDetailsAndLastSharedByFields: Successfully updated 'LastSharedByUser' to '{0}' and 'LastSharedByTime' to '{1}' for list item '{2}' under site '{3}'.", new object[]
						{
							targetItem[lastSharedByUserFieldInternalName],
							targetItem[lastSharedByTimeFieldInternalName],
							targetItem.Url,
							web.Url
						});
					}
				}
			}
		}

		// Token: 0x0601372F RID: 79663 RVA: 0x0077D330 File Offset: 0x0077B530
		private static void SetListItemValue(SPWeb web, SPListItem targetListItem)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EditListItems))
			{
				bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
				try
				{
					web.AllowUnsafeUpdates = true;
					targetListItem.SystemUpdate();
				}
				finally
				{
					web.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
		}

		// Token: 0x06013730 RID: 79664 RVA: 0x0077D38C File Offset: 0x0077B58C
		internal static SPFieldUserValueCollection UpdatePrincipalsToSharedWithField(SPWeb web, SPSecurableObject target, IEnumerable<SPPrincipal> principals, SPSharedWithHelper.SharedWithFieldUpdateActions updateAction, out List<string> addedLoginNames)
		{
			List<string> list = null;
			return SPSharedWithHelper.UpdatePrincipalsToSharedWithField(web, target, principals, updateAction, true, out addedLoginNames, out list);
		}

		// Token: 0x06013731 RID: 79665 RVA: 0x0077D3AC File Offset: 0x0077B5AC
		internal static SPFieldUserValueCollection UpdatePrincipalsToSharedWithField(SPWeb web, SPSecurableObject target, IEnumerable<SPPrincipal> principals, SPSharedWithHelper.SharedWithFieldUpdateActions updateAction, bool additivePermissions, out List<string> addedLoginNames, out List<string> guestUserLoginNames)
		{
			SPFieldUserValueCollection spfieldUserValueCollection = null;
			addedLoginNames = new List<string>();
			List<string> list = new List<string>();
			guestUserLoginNames = new List<string>();
			uint num;
			uint num2;
			uint num3;
			if (updateAction == SPSharedWithHelper.SharedWithFieldUpdateActions.Add && additivePermissions)
			{
				num = TaggingUtilities.ReserveTag(8996877U);
				num2 = TaggingUtilities.ReserveTag(8996878U);
				num3 = TaggingUtilities.ReserveTag(8996879U);
			}
			else
			{
				num = TaggingUtilities.ReserveTag(7094494U);
				num2 = TaggingUtilities.ReserveTag(7094529U);
				num3 = TaggingUtilities.ReserveTag(8941981U);
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("UpdatePrincipalsToSharedWithField", num, num2, num3, SPLogType.Engagement, null))
			{
				SPListItem splistItem = target as SPListItem;
				bool flag = false;
				if (splistItem == null)
				{
					SPSharedWithHelper.LogUpdateActionUnexpectedFailure(spreliabilityMonitor, updateAction, additivePermissions, TaggingUtilities.ReserveTag(9192970U), TaggingUtilities.ReserveTag(9192971U), "SPSharedWithHelper.AddPrincipalsToSharedWithField: Target list item was null");
				}
				else if (!SPSharedWithHelper.DoesListSupportSharedWithColumn(splistItem.ParentList))
				{
					SPSharedWithHelper.LogUpdateActionExpectedFailure(spreliabilityMonitor, updateAction, additivePermissions, TaggingUtilities.ReserveTag(9192972U), TaggingUtilities.ReserveTag(9192973U), "SPSharedWithHelper.AddPrincipalsToSharedWithField: List doesn't support SharedWith column so nothing to update");
				}
				else
				{
					ULS.SendTraceTag(7094495U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "SPSharedWithHelper.AddPrincipalsToSharedWithField: Started SharedWithMe monitoring scope");
					SPFieldUserValueCollection spfieldUserValueCollection2 = null;
					int num4 = -1;
					int i = 0;
					int num5 = 10;
					while (i < num5)
					{
						spfieldUserValueCollection2 = null;
						ULS.SendTraceTag(8996880U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedWithHelper.AddPrincipalsToSharedWithField: Attempt {0} to update principals", new object[] { i });
						try
						{
							if (i > 0)
							{
								splistItem = SPListUtility.RefreshListItem(web, splistItem);
							}
							string text;
							string text2;
							string text3;
							string text4;
							string text5;
							if (SPSharedWithHelper.EnsureSharedWithRelatedFieldsOnList(splistItem.ParentList, out text, out text2, out text3, out text4, out text5))
							{
								splistItem = SPListUtility.RefreshListItem(web, splistItem);
							}
							if (!string.IsNullOrEmpty(text))
							{
								object obj = splistItem[text];
								spfieldUserValueCollection2 = ((obj != null) ? (obj as SPFieldUserValueCollection) : new SPFieldUserValueCollection());
								if (spfieldUserValueCollection2 == null)
								{
									string text6 = obj as string;
									if (!string.IsNullOrEmpty(text6))
									{
										spfieldUserValueCollection2 = new SPFieldUserValueCollection(splistItem.ParentList.ParentWeb, text6);
									}
								}
								if (spfieldUserValueCollection2 == null)
								{
									string text7 = string.Format("SPSharedWithHelper.AddPrincipalsToSharedWithField: Cannot update the 'SharedWith' column for list item '{0}' under site '{1}' because the 'SharedWith' column is invalid.", splistItem.Url, web.Url);
									ULS.SendTraceTag(7094496U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text7);
									if (i == num5 - 1)
									{
										SPSharedWithHelper.LogUpdateActionUnexpectedFailure(spreliabilityMonitor, updateAction, additivePermissions, TaggingUtilities.ReserveTag(8996881U), TaggingUtilities.ReserveTag(8941983U), text7);
									}
								}
								else
								{
									num4 = spfieldUserValueCollection2.Count;
									if (principals != null)
									{
										foreach (SPPrincipal spprincipal in principals)
										{
											int num6 = SPSharedWithHelper.IndexOfPrincipalInUserCollection(spfieldUserValueCollection2, spprincipal);
											bool flag2 = num6 > -1;
											bool flag3 = false;
											if (spprincipal.PrincipalType == SPPrincipalType.User || spprincipal.PrincipalType == SPPrincipalType.SecurityGroup)
											{
												if (!flag2 && updateAction == SPSharedWithHelper.SharedWithFieldUpdateActions.Add)
												{
													ULS.SendTraceTag(9197079U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedWithHelper.AddPrincipalsToSharedWithField: Attempting to add to the 'SharedWith' column for list item '{0}' under site '{1}'. SPPrincipleType='{2}'. LoginName=<name>'{3}'</name>", new object[] { splistItem.Url, web.Url, spprincipal.PrincipalType, spprincipal.LoginName });
													spfieldUserValueCollection2.Add(new SPFieldUserValue(web, spprincipal.ID, spprincipal.Name));
													addedLoginNames.Add(spprincipal.LoginName);
													flag3 = true;
													if (spprincipal.PrincipalType == SPPrincipalType.User)
													{
														SPUser spuser = (SPUser)spprincipal;
														if (spuser != null && spuser.IsShareByEmailGuestUser)
														{
															guestUserLoginNames.Add(spuser.LoginName);
														}
													}
												}
												else if (flag2 && updateAction == SPSharedWithHelper.SharedWithFieldUpdateActions.Remove)
												{
													ULS.SendTraceTag(7094498U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedWithHelper.AddPrincipalsToSharedWithField: Attempting to remove from the 'SharedWith' column for list item '{0}' under site '{1}'. SPPrincipleType='{2}.'", new object[] { splistItem.Url, web.Url, spprincipal.PrincipalType });
													spfieldUserValueCollection2.RemoveAt(num6);
													flag3 = true;
													list.Add(spprincipal.LoginName);
												}
											}
											if (!flag3)
											{
												ULS.SendTraceTag(7094499U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedWithHelper.AddPrincipalsToSharedWithField: Skipping updating the 'SharedWith' column for list item '{0}' under site '{1}'. SPPrincipleType='{2}'. UserCollectionContainsPrincipal='{3}'.", new object[] { splistItem.Url, web.Url, spprincipal.PrincipalType, flag2 });
											}
										}
									}
									if (num4 != spfieldUserValueCollection2.Count)
									{
										flag = true;
									}
									ULS.SendTraceTag(7094528U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedWithHelper.AddPrincipalsToSharedWithField: Finished configuring changes for SharedWith column");
								}
							}
							else
							{
								string text8 = string.Format("SPSharedWithHelper.AddPrincipalsToSharedWithField: Cannot update the 'SharedWith' column for list item '{0}' under site '{1}' because the 'SharedWith' column could not be added to the list.", splistItem.Url, web.Url);
								ULS.SendTraceTag(7094530U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text8);
								if (i == num5 - 1)
								{
									SPSharedWithHelper.LogUpdateActionUnexpectedFailure(spreliabilityMonitor, updateAction, additivePermissions, TaggingUtilities.ReserveTag(8996882U), TaggingUtilities.ReserveTag(8941984U), text8);
								}
							}
							if (!string.IsNullOrEmpty(text2))
							{
								try
								{
									if (!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5))
									{
										SPSharedWithHelper.UpdateSharedWithDetailsAndLastSharedByFields(web, splistItem, text2, addedLoginNames, list, text4, text5, true, ref flag);
									}
									else
									{
										SPSharedWithHelper.UpdateSharedWithDetailsAndLastSharedByFields(web, splistItem, text2, addedLoginNames, list, text4, text5, false, ref flag);
									}
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(7094531U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "SPSharedWithHelper.AddPrincipalsToSharedWithField: Cannot update the 'SharedWithDetails' and 'LastSharedBy*' columns for list item '{0}' under site '{1}' because of an unexpected exception. Details: {2}", new object[] { splistItem.Url, web.Url, ex });
								}
							}
							if (!string.IsNullOrEmpty(text3))
							{
								try
								{
									string text9;
									SPFieldUserValueCollection spfieldUserValueCollection3 = SPSharedWithHelper.RemovePermRevokedUsers(web, splistItem, text3, spfieldUserValueCollection2, out text9);
									if (spfieldUserValueCollection3 != null && !string.IsNullOrEmpty(text9))
									{
										splistItem[text3] = text9;
										spfieldUserValueCollection2 = spfieldUserValueCollection3;
										flag = true;
									}
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(7094532U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "SPSharedWithHelper.AddPrincipalsToSharedWithField: Cannot update the 'SharingHintHash' column for list item '{0}' under site '{1}' because of an unexpected exception. Details: {2}", new object[] { splistItem.Url, web.Url, ex2 });
								}
							}
							if (flag)
							{
								splistItem[text] = spfieldUserValueCollection2;
								SPSharedWithHelper.SetListItemValue(web, splistItem);
								ULS.SendTraceTag(7094533U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedWithHelper.AddPrincipalsToSharedWithField: Successfully updated the 'SharedWith' column for list item '{0}' under site '{1}'. The SharedWith user count went from '{2}' to '{3}' users.", new object[] { splistItem.Url, web.Url, num4, spfieldUserValueCollection2.Count });
							}
							if (spfieldUserValueCollection2 != null)
							{
								spfieldUserValueCollection = spfieldUserValueCollection2;
								Dictionary<string, object> dictionary = new Dictionary<string, object>();
								dictionary["RetryCount"] = i;
								spreliabilityMonitor.Success(dictionary);
								break;
							}
						}
						catch (COMException ex3)
						{
							ULS.SendTraceTag(7094534U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedWithHelper.AddPrincipalsToSharedWithField: [Attempt {0} of {1}]: Failed to update SharedWithMe column for list item because of a COMException. Details: {2}.", new object[]
							{
								i + 1,
								num5,
								ex3
							});
							if (i == num5 - 1)
							{
								SPSharedWithHelper.LogUpdateActionUnexpectedFailure(spreliabilityMonitor, updateAction, additivePermissions, TaggingUtilities.ReserveTag(8996883U), TaggingUtilities.ReserveTag(8941985U), "SPSharedWithHelper.AddPrincipalsToSharedWithField: COMException when trying to update SharedWithMeColumn");
								throw;
							}
						}
						catch (SPConcurrencyException ex4)
						{
							ULS.SendTraceTag(7094535U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharedWithHelper.AddPrincipalsToSharedWithField: Cannot update the 'SharedWith' column for list item because of an SPConcurrencyException exception. Details: {0}", new object[] { ex4 });
							if (i == num5 - 1)
							{
								SPSharedWithHelper.LogUpdateActionUnexpectedFailure(spreliabilityMonitor, updateAction, additivePermissions, TaggingUtilities.ReserveTag(8996884U), TaggingUtilities.ReserveTag(8941986U), "SPSharedWithHelper.AddPrincipalsToSharedWithField: SPConcurrencyException when trying to update SharedWithMeColumn");
							}
						}
						catch (Exception ex5)
						{
							ULS.SendTraceTag(7094536U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharedWithHelper.AddPrincipalsToSharedWithField: Cannot update the 'SharedWith' column for list item because of an unexpected exception. Details: {0}", new object[] { ex5 });
							if (i == num5 - 1)
							{
								SPSharedWithHelper.LogUpdateActionUnexpectedFailure(spreliabilityMonitor, updateAction, additivePermissions, TaggingUtilities.ReserveTag(8996885U), TaggingUtilities.ReserveTag(8941987U), "SPSharedWithHelper.AddPrincipalsToSharedWithField: Exception when trying to update SharedWithMeColumn");
							}
						}
						i++;
					}
				}
			}
			return spfieldUserValueCollection;
		}

		// Token: 0x06013732 RID: 79666 RVA: 0x0077DBBC File Offset: 0x0077BDBC
		private static void LogUpdateActionUnexpectedFailure(SPReliabilityMonitor monitor, SPSharedWithHelper.SharedWithFieldUpdateActions updateAction, bool additivePermissions, uint addPrincipalTag, uint removePrincipalTag, string failureMessage)
		{
			if (updateAction == SPSharedWithHelper.SharedWithFieldUpdateActions.Add && additivePermissions)
			{
				monitor.UnexpectedFailure(addPrincipalTag, failureMessage, null);
				return;
			}
			monitor.UnexpectedFailure(removePrincipalTag, failureMessage, null);
		}

		// Token: 0x06013733 RID: 79667 RVA: 0x0077DBDA File Offset: 0x0077BDDA
		private static void LogUpdateActionExpectedFailure(SPReliabilityMonitor monitor, SPSharedWithHelper.SharedWithFieldUpdateActions updateAction, bool additivePermissions, uint addPrincipalTag, uint removePrincipalTag, string failureMessage)
		{
			if (updateAction == SPSharedWithHelper.SharedWithFieldUpdateActions.Add && additivePermissions)
			{
				monitor.ExpectedFailure(addPrincipalTag, failureMessage, null);
				return;
			}
			monitor.ExpectedFailure(removePrincipalTag, failureMessage, null);
		}

		// Token: 0x06013734 RID: 79668 RVA: 0x0077DC18 File Offset: 0x0077BE18
		private static SPFieldUserValueCollection RemovePermRevokedUsers(SPWeb web, SPSecurableObject target, string sharingHintHashFieldInternalName, SPFieldUserValueCollection cachedSharedWithUsers, out string newHash)
		{
			newHash = null;
			if (web == null || target == null || cachedSharedWithUsers == null)
			{
				return null;
			}
			List<SPObjectSharingInformationUser> list = new List<SPObjectSharingInformationUser>();
			SPListItem splistItem = target as SPListItem;
			List<SPPrincipal> list2;
			SPSecurableObjectExtensions.GetSharedWithMeUsers(splistItem, out list2);
			foreach (SPPrincipal spprincipal in list2)
			{
				list.Add(new SPObjectSharingInformationUser(spprincipal));
			}
			SPListItem splistItem2 = target as SPListItem;
			if (cachedSharedWithUsers.Count == 0 && list.Count == 0)
			{
				return null;
			}
			newHash = SPSharingHintHelper.GetNewHashIfDirty(splistItem2, cachedSharedWithUsers, list, sharingHintHashFieldInternalName);
			if (string.IsNullOrEmpty(newHash))
			{
				return null;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RemovePermRevokedUsers", TaggingUtilities.ReserveTag(7094537U), TaggingUtilities.ReserveTag(7094538U), TaggingUtilities.ReserveTag(7094539U), SPLogType.Engagement, null))
			{
				for (int i = 0; i < cachedSharedWithUsers.Count; i++)
				{
					SPUser _user = cachedSharedWithUsers[i].User;
					try
					{
						if (!list.Exists((SPObjectSharingInformationUser user) => user.ID == _user.ID))
						{
							SPReliabilityMonitorBase.WriteStartTag(7094540U, "Check if user has permission", null, default(Guid), SPLogType.Diagnostic, null, null);
							if (!splistItem2.DoesUserHavePermissions(_user, SPBasePermissions.ViewListItems))
							{
								cachedSharedWithUsers.RemoveAt(i--);
							}
						}
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7094541U), ex, null);
						throw;
					}
				}
				spreliabilityMonitor.Success(null);
			}
			return cachedSharedWithUsers;
		}

		// Token: 0x06013735 RID: 79669 RVA: 0x0077DDCC File Offset: 0x0077BFCC
		private static bool EnsureSharedWithRelatedFieldsOnList(SPList list, out string sharedWithFieldInternalName, out string sharedWithDetailsFieldInternalName, out string sharingHintHashFieldInternalName, out string lastSharedByUserFieldInternalName, out string lastSharedByTimeFieldInternalName)
		{
			bool flag = false;
			sharedWithFieldInternalName = null;
			sharedWithDetailsFieldInternalName = null;
			sharingHintHashFieldInternalName = null;
			lastSharedByUserFieldInternalName = null;
			lastSharedByTimeFieldInternalName = null;
			try
			{
				SPWeb parentWeb = list.ParentWeb;
				SPField spfield = SPSharedWithHelper.EnsureFieldOnWeb(parentWeb, SPSharedWithHelper.SharedWithFieldID, "<Field\r\n                ID=\"{EF991A83-108D-4407-8EE5-CCC0C3D836B9}\"\r\n                Type=\"UserMulti\"\r\n                DisplayName=\"$Resources:core,SharedWithFieldDisplayName;\"\r\n                Mult=\"TRUE\"\r\n                Name=\"SharedWithUsers\"\r\n                StaticName=\"SharedWithUsers\"\r\n                Group=\"_Hidden\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />", "SharedWithUsers");
				flag = SPListUtility.EnsureFieldOnList(list, spfield, out sharedWithFieldInternalName);
				SPField spfield2 = SPSharedWithHelper.EnsureFieldOnWeb(parentWeb, SPSharedWithHelper.SharedWithDetailsFieldID, "<Field\r\n                ID=\"{D3C9CAF7-044C-4C71-AE64-092981E54B33}\"\r\n                Type=\"Note\"\r\n                DisplayName=\"$Resources:core,SharedWithDetailsFieldDisplayName;\"\r\n                Name=\"SharedWithDetails\"\r\n                StaticName=\"SharedWithDetails\"\r\n                Group=\"_Hidden\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />", "SharedWithDetails");
				flag |= SPListUtility.EnsureFieldOnList(list, spfield2, out sharedWithDetailsFieldInternalName);
				if (list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
				{
					SPField spfield3 = SPSharedWithHelper.EnsureFieldOnWeb(parentWeb, SPSharedWithHelper.SharingHintHashFieldID, "<Field\r\n                ID=\"{89A0FBBC-67B4-40BD-8C9A-386B325AB4CA}\"\r\n                Type=\"Text\"\r\n                DisplayName=\"$Resources:core,SharingHintHashFieldDisplayName\"\r\n                Name=\"SharingHintHash\"\r\n                StaticName=\"SharingHintHash\"\r\n                Group=\"_Hidden\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n                Hidden=\"TRUE\"\r\n            />", "SharingHintHash");
					flag |= SPListUtility.EnsureFieldOnList(list, spfield3, out sharingHintHashFieldInternalName);
				}
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPDlpLastSharedByTesting))
				{
					SPField spfield4 = SPSharedWithHelper.EnsureFieldOnWeb(parentWeb, SPSharedWithHelper.LastSharedByUserFieldID, "<Field\r\n                ID=\"{725E8DC4-EE43-488A-94FA-85A380AA1302}\"\r\n                Type=\"Note\"\r\n                DisplayName=\"$Resources:core,LastSharedByUserFieldDisplayName;\"\r\n                Name=\"LastSharedByUser\"\r\n                StaticName=\"LastSharedByUser\"\r\n                Group=\"_Hidden\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n                Hidden=\"TRUE\"\r\n            />", "LastSharedByUser");
					flag |= SPListUtility.EnsureFieldOnList(list, spfield4, out lastSharedByUserFieldInternalName);
					SPField spfield5 = SPSharedWithHelper.EnsureFieldOnWeb(parentWeb, SPSharedWithHelper.LastSharedByTimeFieldID, "<Field\r\n                ID=\"{E954460E-4AC3-463A-A9C4-BF9E55564E24}\"\r\n                Type=\"DateTime\"\r\n                DisplayName=\"$Resources:core,LastSharedByTimeFieldDisplayName;\"\r\n                Name=\"LastSharedByTime\"\r\n                StaticName=\"LastSharedByTime\"\r\n                Group=\"_Hidden\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n                Hidden=\"TRUE\"\r\n            />", "LastSharedByTime");
					flag |= SPListUtility.EnsureFieldOnList(list, spfield5, out lastSharedByTimeFieldInternalName);
				}
			}
			catch (Exception ex)
			{
				if (list != null && list.ParentWeb != null)
				{
					ULS.SendTraceTag(7094543U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharedWithHelper.EnsureSharedWithRelatedFieldsOnList: Failed to add 'SharedWith', 'SharedWithDetails', 'SharingHintHash' and 'LastSharedBy*' field on list '{0}' under site '{1}'. Details: {2}", new object[]
					{
						list.Title,
						list.ParentWeb.Url,
						ex
					});
				}
			}
			return flag;
		}

		// Token: 0x06013736 RID: 79670 RVA: 0x0077DF18 File Offset: 0x0077C118
		private static SPField EnsureFieldOnWeb(SPWeb web, Guid fieldId, string fieldSchema, string fieldName)
		{
			SPField spfield = SPListUtility.EnsureFieldOnWeb(web, fieldId, fieldSchema, fieldName);
			if (spfield == null)
			{
				return spfield;
			}
			if (spfield.Id == fieldId)
			{
				return spfield;
			}
			if (fieldName == "SharedWithUsers" && !SPSharedWithHelper.VerifySharedWithFieldProperties(spfield))
			{
				spfield = null;
				ULS.SendTraceTag(16786438U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharedWithHelper.EnsureFieldOnWeb: Unable to add field. Found field with internal name '{0}' on site '{1}', but it did not match the expected field type and properties.", new object[] { fieldName, web.Url });
			}
			else
			{
				ULS.SendTraceTag(16786439U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedWithHelper.EnsureFieldOnWeb: Did not find field with id '{0}' but found field with internal name '{1}' on site '{2}'", new object[] { fieldId, fieldName, web.Url });
			}
			return spfield;
		}

		// Token: 0x06013737 RID: 79671 RVA: 0x0077DFBD File Offset: 0x0077C1BD
		private static bool VerifySharedWithFieldProperties(SPField sharedWithField)
		{
			return sharedWithField.Type == SPFieldType.User && sharedWithField.TypeAsString == "UserMulti" && sharedWithField.ReadOnlyField;
		}

		// Token: 0x06013738 RID: 79672 RVA: 0x0077DFE4 File Offset: 0x0077C1E4
		private static int IndexOfPrincipalInUserCollection(SPFieldUserValueCollection userCollection, SPPrincipal principal)
		{
			for (int i = 0; i < userCollection.Count; i++)
			{
				SPFieldUserValue spfieldUserValue = userCollection[i];
				if (spfieldUserValue.LookupId == principal.ID)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06013739 RID: 79673 RVA: 0x0077E01C File Offset: 0x0077C21C
		private static bool DoesListSupportSharedWithColumn(SPList list)
		{
			SPListTemplateType[] array = new SPListTemplateType[]
			{
				SPListTemplateType.DocumentLibrary,
				SPListTemplateType.PictureLibrary,
				SPListTemplateType.MySiteDocumentLibrary,
				SPListTemplateType.WebPageLibrary,
				(SPListTemplateType)851
			};
			foreach (SPListTemplateType splistTemplateType in array)
			{
				if (list.BaseTemplate == splistTemplateType)
				{
					return true;
				}
			}
			ULS.SendTraceTag(9192974U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharedWithHelper.DoesListSupportSharedWithColumn: Skipping adding SharedWith column data because list is of template type: {0}.", new object[] { list.BaseTemplate });
			return false;
		}

		// Token: 0x0400CADB RID: 51931
		internal const string SharedWithFieldIDString = "{EF991A83-108D-4407-8EE5-CCC0C3D836B9}";

		// Token: 0x0400CADC RID: 51932
		private const string SharedWithFieldSchema = "<Field\r\n                ID=\"{EF991A83-108D-4407-8EE5-CCC0C3D836B9}\"\r\n                Type=\"UserMulti\"\r\n                DisplayName=\"$Resources:core,SharedWithFieldDisplayName;\"\r\n                Mult=\"TRUE\"\r\n                Name=\"SharedWithUsers\"\r\n                StaticName=\"SharedWithUsers\"\r\n                Group=\"_Hidden\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />";

		// Token: 0x0400CADD RID: 51933
		private const string SharedWithDetailsFieldIDString = "{D3C9CAF7-044C-4C71-AE64-092981E54B33}";

		// Token: 0x0400CADE RID: 51934
		private const string SharedWithDetailsFieldSchema = "<Field\r\n                ID=\"{D3C9CAF7-044C-4C71-AE64-092981E54B33}\"\r\n                Type=\"Note\"\r\n                DisplayName=\"$Resources:core,SharedWithDetailsFieldDisplayName;\"\r\n                Name=\"SharedWithDetails\"\r\n                StaticName=\"SharedWithDetails\"\r\n                Group=\"_Hidden\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />";

		// Token: 0x0400CADF RID: 51935
		private const string SharingHintHashFieldIDString = "{89A0FBBC-67B4-40BD-8C9A-386B325AB4CA}";

		// Token: 0x0400CAE0 RID: 51936
		private const string SharingHintHashFieldSchema = "<Field\r\n                ID=\"{89A0FBBC-67B4-40BD-8C9A-386B325AB4CA}\"\r\n                Type=\"Text\"\r\n                DisplayName=\"$Resources:core,SharingHintHashFieldDisplayName\"\r\n                Name=\"SharingHintHash\"\r\n                StaticName=\"SharingHintHash\"\r\n                Group=\"_Hidden\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n                Hidden=\"TRUE\"\r\n            />";

		// Token: 0x0400CAE1 RID: 51937
		private const string LastSharedByUserFieldIDString = "{725E8DC4-EE43-488A-94FA-85A380AA1302}";

		// Token: 0x0400CAE2 RID: 51938
		private const string LastSharedByUserFieldSchema = "<Field\r\n                ID=\"{725E8DC4-EE43-488A-94FA-85A380AA1302}\"\r\n                Type=\"Note\"\r\n                DisplayName=\"$Resources:core,LastSharedByUserFieldDisplayName;\"\r\n                Name=\"LastSharedByUser\"\r\n                StaticName=\"LastSharedByUser\"\r\n                Group=\"_Hidden\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n                Hidden=\"TRUE\"\r\n            />";

		// Token: 0x0400CAE3 RID: 51939
		private const string LastSharedByTimeFieldIDString = "{E954460E-4AC3-463A-A9C4-BF9E55564E24}";

		// Token: 0x0400CAE4 RID: 51940
		private const string LastSharedByTimeFieldSchema = "<Field\r\n                ID=\"{E954460E-4AC3-463A-A9C4-BF9E55564E24}\"\r\n                Type=\"DateTime\"\r\n                DisplayName=\"$Resources:core,LastSharedByTimeFieldDisplayName;\"\r\n                Name=\"LastSharedByTime\"\r\n                StaticName=\"LastSharedByTime\"\r\n                Group=\"_Hidden\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n                Hidden=\"TRUE\"\r\n            />";

		// Token: 0x0400CAE5 RID: 51941
		private static readonly Guid SharedWithFieldID = new Guid("{EF991A83-108D-4407-8EE5-CCC0C3D836B9}");

		// Token: 0x0400CAE6 RID: 51942
		private static readonly Guid SharedWithDetailsFieldID = new Guid("{D3C9CAF7-044C-4C71-AE64-092981E54B33}");

		// Token: 0x0400CAE7 RID: 51943
		private static readonly Guid SharingHintHashFieldID = new Guid("{89A0FBBC-67B4-40BD-8C9A-386B325AB4CA}");

		// Token: 0x0400CAE8 RID: 51944
		private static readonly Guid LastSharedByUserFieldID = new Guid("{725E8DC4-EE43-488A-94FA-85A380AA1302}");

		// Token: 0x0400CAE9 RID: 51945
		private static readonly Guid LastSharedByTimeFieldID = new Guid("{E954460E-4AC3-463A-A9C4-BF9E55564E24}");

		// Token: 0x02001EB1 RID: 7857
		internal enum SharedWithFieldUpdateActions
		{
			// Token: 0x0400CAEC RID: 51948
			Add,
			// Token: 0x0400CAED RID: 51949
			Remove
		}

		// Token: 0x02001EB2 RID: 7858
		private class SharedUser
		{
			// Token: 0x17005E6E RID: 24174
			// (get) Token: 0x0601373C RID: 79676 RVA: 0x0077E104 File Offset: 0x0077C304
			// (set) Token: 0x0601373D RID: 79677 RVA: 0x0077E10C File Offset: 0x0077C30C
			public DateTime DateTime { get; set; }

			// Token: 0x17005E6F RID: 24175
			// (get) Token: 0x0601373E RID: 79678 RVA: 0x0077E115 File Offset: 0x0077C315
			// (set) Token: 0x0601373F RID: 79679 RVA: 0x0077E11D File Offset: 0x0077C31D
			public string LoginName { get; set; }

			// Token: 0x06013740 RID: 79680 RVA: 0x0077E126 File Offset: 0x0077C326
			public SharedUser()
			{
			}

			// Token: 0x06013741 RID: 79681 RVA: 0x0077E12E File Offset: 0x0077C32E
			public SharedUser(DateTime dateTime, string loginName)
			{
				this.DateTime = dateTime;
				this.LoginName = loginName;
			}
		}
	}
}
