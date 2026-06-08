using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "permission", RequiredRight = ResourceRight.None, ServerTypeId = "B92EE72F-C6F7-477B-9EA2-EE5EF6FF64E4", EntityKeyPropertyNames = "Id", ETagPropertyName = "ETag", DeleteMethodClientName = "DeletePermission", ObjectUrlPathPropertyName = "UrlPath", PatchUpdateMethodClientName = "PatchPermission", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class Permission
{
	private readonly FileSystemItem m_item;

	private string[] m_roles;

	private SharingLinkFacet m_sharingLinkFacet;

	private IdentitySet m_grantedTo;

	private ItemReference m_inheritedFrom;

	private SharingInvitationFacet m_invitation;

	private DateTime? m_expirationDateTime;

	private string m_id;

	private string m_eTag;

	private List<IdentitySet> m_grantedToIdentities;

	private static readonly Guid NullableExpirationDateTimeForPermissionKillSwitch = Guid.Parse("C917AFB9-D100-4D53-8B4D-A46BBD296EB9");

	internal string ETag => m_eTag;

	[ClientCallable(Name = "id", RequiredRight = ResourceRight.None)]
	public string Id => m_id;

	[ClientCallable(Name = "expirationDateTime", RequiredRight = ResourceRight.None)]
	public DateTime? ExpirationDateTime
	{
		get
		{
			if (FeatureHelper.Instance.IsKilled(NullableExpirationDateTimeForPermissionKillSwitch, "03/07/2018", "NullableExpirationDateTimeForPermissionKillSwitch") || m_expirationDateTime.HasValue)
			{
				return DateTime.SpecifyKind(m_expirationDateTime.GetValueOrDefault(), DateTimeKind.Utc);
			}
			return null;
		}
	}

	[ClientCallable(Name = "roles", RequiredRight = ResourceRight.None)]
	public string[] Roles
	{
		get
		{
			return m_roles;
		}
		set
		{
			m_roles = value;
		}
	}

	[ClientCallable(Name = "link", RequiredRight = ResourceRight.None)]
	public SharingLinkFacet SharingLinkFacet => m_sharingLinkFacet;

	[ClientCallable(Name = "grantedTo", RequiredRight = ResourceRight.None)]
	public IdentitySet GrantedTo => m_grantedTo;

	[ClientCallable(Name = "grantedToIdentities", RequiredRight = ResourceRight.None)]
	public List<IdentitySet> GrantedToIdentities => m_grantedToIdentities;

	[ClientCallable(Name = "inheritedFrom", RequiredRight = ResourceRight.None)]
	public ItemReference InheritedFrom => m_inheritedFrom;

	[ClientCallable(Name = "invitation", RequiredRight = ResourceRight.None)]
	public SharingInvitationFacet Invitation => m_invitation;

	internal Uri UrlPath => new Uri(m_item.UrlPath.ToString() + "/permissions/" + Id, UriKind.Relative);

	internal Permission(RoleType role, FileSystemItem item)
	{
		m_roles = new string[1] { role.ToString() };
		m_item = item;
	}

	internal Permission(RoleType role, SharingLinkFacet facet, string id, FileSystemItem item)
		: this(role, facet, id, item, null, null)
	{
	}

	internal Permission(RoleType role, SharingLinkFacet facet, string id, FileSystemItem item, List<IdentitySet> grantedToIdentities, DateTime? expirationDateTime)
	{
		m_roles = new string[1] { role.ToString() };
		m_sharingLinkFacet = facet;
		m_id = id;
		m_item = item;
		m_grantedToIdentities = grantedToIdentities;
		m_expirationDateTime = expirationDateTime;
	}

	internal Permission(RoleType role, SharingLinkFacet facet, string id, FileSystemItem item, List<IdentitySet> grantedToIdentities, DateTime? expirationDateTime, bool isInherited)
		: this(role, facet, id, item, grantedToIdentities, expirationDateTime)
	{
		m_inheritedFrom = (isInherited ? new ItemReference() : null);
	}

	internal Permission(IdentitySet grantedTo, string id, FileSystemItem item)
	{
		m_grantedTo = grantedTo;
		m_id = id;
		m_item = item;
	}

	internal Permission(IdentitySet grantedTo, string id, string role, FileSystemItem item)
		: this(grantedTo, id, item)
	{
		m_roles = new string[1] { role };
	}

	internal Permission(IdentitySet grantedTo, string id, string[] roles, FileSystemItem item)
		: this(grantedTo, id, item)
	{
		m_roles = roles;
	}

	internal Permission(IdentitySet grantedTo, string id, string[] roles, FileSystemItem item, bool isInherited)
		: this(grantedTo, id, roles, item)
	{
		m_inheritedFrom = (isInherited ? new ItemReference() : null);
	}

	internal Permission(IdentitySet grantedTo, string id, string[] roles, FileSystemItem item, SharingLinkFacet sharingLink)
		: this(grantedTo, id, roles, item)
	{
		m_sharingLinkFacet = sharingLink;
	}

	internal Permission(List<IdentitySet> grantedToIdentities, string id, string[] roles, FileSystemItem item, SharingLinkFacet sharingLink)
	{
		m_grantedToIdentities = grantedToIdentities;
		m_id = id;
		m_roles = roles;
		m_item = item;
		m_sharingLinkFacet = sharingLink;
	}

	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true, RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public void DeletePermission()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.PermissionDeleteMonitoringData.APIName, TaggingUtilities.ReserveTag(16785421u), TaggingUtilities.ReserveTag(16785422u), TaggingUtilities.ReserveTag(16785423u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			string text = ((m_item != null && m_item.Item != null && ((SPSecurableObject)m_item.Item).DoesUserHavePermissions((SPBasePermissions)4)) ? "allsites.fullcontrol" : string.Empty);
			using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope(text))
			{
				SPSite val2 = new SPSite(m_item.Drive.Site.ID);
				try
				{
					SPWeb val3 = val2.OpenWeb(m_item.Drive.Web.ID);
					try
					{
						SPListItem listItem = PermissionHelper.GetListItem(val3, m_item);
						if (PermissionHelper.TryDetermineSharingLinkKind(Id, out var linkKind))
						{
							if (listItem == null)
							{
								MonitoringData permissionDeleteMonitoringData = MonitoringDataProvider.PermissionDeleteMonitoringData;
								string message = "Delete link is not supported on the root folder.";
								throw new NotSupportedFileServiceException(permissionDeleteMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
							}
							ULS.SendTraceTag(20771413u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Calling Item.DeleteLinkByKind for link with Url = {0}. Id = {1}. LinkKind = {2}", new object[3] { m_item.Url, Id, linkKind });
							SPSecurableObjectExtensions.DeleteLinkByKind(listItem, linkKind);
						}
						else if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.HonorFlexibleLinksKillSwitch, "03/14/2018", "HonorFlexibleLinksKillSwitch") && SharingLinkFacet != null)
						{
							if (listItem == null)
							{
								MonitoringData permissionDeleteMonitoringData2 = MonitoringDataProvider.PermissionDeleteMonitoringData;
								string message2 = "Delete link is not supported on the root folder.";
								throw new NotSupportedFileServiceException(permissionDeleteMonitoringData2, exposeMessageToClient: true, isExpected: true, null, message2);
							}
							ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Calling Item.UnshareLink for link with Url = {0}. Id = {1}. LinkKind = {2}", new object[3] { m_item.Url, Id, SharingLinkFacet.InternalKind });
							SPSecurableObjectExtensions.UnshareLink(listItem, SharingLinkFacet.InternalKind, Guid.Parse(Id));
						}
						else
						{
							List<UserRoleAssignment> list = new List<UserRoleAssignment>();
							list.Add(new UserRoleAssignment(SPHttpUtility.Base64UrlDecode(Id), (Role)0));
							if (m_item.IsRoot)
							{
								SPDocumentSharingManager.UpdateDocumentSharingInfo(m_item.Url, list, false, false, false, (string)null, false, true);
							}
							else
							{
								if (listItem == null)
								{
									MonitoringData permissionDeleteMonitoringData3 = MonitoringDataProvider.PermissionDeleteMonitoringData;
									string message3 = "Delete permissions is not supported in this item.";
									throw new NotSupportedFileServiceException(permissionDeleteMonitoringData3, exposeMessageToClient: true, isExpected: true, null, message3);
								}
								SPSecurableObjectExtensions.UpdateDocumentSharingInfo(listItem, list, false, false, false, (string)null, false, true);
							}
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.PermissionDeleteMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public Permission PatchPermission(PermissionInformation parameters)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Expected O, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected O, but got Unknown
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.PermissionPatchMonitoringData.APIName, TaggingUtilities.ReserveTag(16785425u), TaggingUtilities.ReserveTag(16785426u), TaggingUtilities.ReserveTag(16785427u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			string text = ((m_item != null && m_item.Item != null && ((SPSecurableObject)m_item.Item).DoesUserHavePermissions((SPBasePermissions)4)) ? "allsites.fullcontrol" : string.Empty);
			using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope(text))
			{
				SPSite val2 = new SPSite(m_item.Drive.Site.ID);
				try
				{
					SPWeb val3 = val2.OpenWeb(m_item.Drive.Web.ID);
					try
					{
						if (PermissionHelper.TryDetermineSharingLinkKind(Id, out var linkKind))
						{
							ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Old link ids found.");
							if (parameters.ExpirationDateTime != DateTime.MinValue && SharingLinkFacet != null && SharingLinkFacet.Scope != null && SharingLinkFacet.Scope.Equals(ScopeType.organization.ToString(), StringComparison.OrdinalIgnoreCase))
							{
								MonitoringData createLinkMonitoringData = MonitoringDataProvider.CreateLinkMonitoringData;
								string message = "ExpirationDateTime is not supported for organization links.";
								throw new BadArgumentFileServiceException(createLinkMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
							}
							SPListItem listItem = PermissionHelper.GetListItem(val3, m_item);
							if (listItem == null)
							{
								MonitoringData createLinkMonitoringData2 = MonitoringDataProvider.CreateLinkMonitoringData;
								string message2 = "Patch permission is not supported on this item.";
								throw new NotSupportedFileServiceException(createLinkMonitoringData2, exposeMessageToClient: true, isExpected: true, null, message2);
							}
							ShareLinkRequest val4 = new ShareLinkRequest();
							val4.CreateLink = true;
							ShareLinkSettings val5 = new ShareLinkSettings();
							val5.Expiration = ((parameters.ExpirationDateTime != DateTime.MinValue) ? parameters.ExpirationDateTime.ToString("yyyy-MM-ddTHH:mm:ssK") : null);
							val5.LinkKind = linkKind;
							val4.Settings = val5;
							ShareLinkRequest val6 = val4;
							SharingLinkInfo sharingLinkInfo = SPSecurableObjectExtensions.ShareLink(listItem, val6).SharingLinkInfo;
							m_expirationDateTime = sharingLinkInfo.ExpirationDateTime.GetValueOrDefault(DateTime.MaxValue);
							if (m_sharingLinkFacet != null)
							{
								m_sharingLinkFacet.WebUrl = sharingLinkInfo.Url;
							}
							((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
							return this;
						}
						if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.HonorFlexibleLinksKillSwitch, "03/14/2018", "HonorFlexibleLinksKillSwitch") && SharingLinkFacet != null)
						{
							if (parameters.ExpirationDateTime != DateTime.MinValue && SharingLinkFacet.Scope != null && !SharingLinkFacet.Scope.Equals(ScopeType.anonymous.ToString(), StringComparison.OrdinalIgnoreCase))
							{
								MonitoringData createLinkMonitoringData3 = MonitoringDataProvider.CreateLinkMonitoringData;
								string message3 = "ExpirationDateTime is not supported for non-anonymous links.";
								throw new BadArgumentFileServiceException(createLinkMonitoringData3, exposeMessageToClient: true, isExpected: true, null, message3);
							}
							SPListItem listItem2 = PermissionHelper.GetListItem(val3, m_item);
							if (listItem2 == null)
							{
								MonitoringData createLinkMonitoringData4 = MonitoringDataProvider.CreateLinkMonitoringData;
								string message4 = "Patch permission is not supported on this item.";
								throw new NotSupportedFileServiceException(createLinkMonitoringData4, exposeMessageToClient: true, isExpected: true, null, message4);
							}
							ShareLinkRequest val7 = new ShareLinkRequest();
							val7.CreateLink = true;
							ShareLinkSettings val8 = new ShareLinkSettings();
							val8.Expiration = ((parameters.ExpirationDateTime != DateTime.MinValue) ? parameters.ExpirationDateTime.ToString("yyyy-MM-ddTHH:mm:ssK") : null);
							val8.LinkKind = SharingLinkFacet.InternalKind;
							val8.ShareId = Guid.Parse(Id);
							val7.Settings = val8;
							ShareLinkRequest val9 = val7;
							ShareLinkResponse val10 = SPSecurableObjectExtensions.ShareLink(listItem2, val9);
							Permission result = null;
							if (val10 != null)
							{
								SharingLinkInfo sharingLinkInfo2 = val10.SharingLinkInfo;
								if (sharingLinkInfo2 != null)
								{
									result = PermissionHelper.ProcessLinkInfo(sharingLinkInfo2, null, m_item, isInherited: false);
								}
							}
							((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
							return result;
						}
						List<UserRoleAssignment> list = new List<UserRoleAssignment>();
						if (parameters != null && parameters.Roles != null)
						{
							list.Add(new UserRoleAssignment(SPHttpUtility.Base64UrlDecode(Id), PermissionHelper.Parse(parameters.Roles).SimplifiedRole));
						}
						UserSharingResult val11;
						if (m_item.IsRoot)
						{
							val11 = SPDocumentSharingManager.UpdateDocumentSharingInfo(m_item.Url, list, false, false, false, (string)null, false, true).First();
						}
						else
						{
							SPListItem listItem3 = PermissionHelper.GetListItem(val3, m_item);
							if (listItem3 == null)
							{
								MonitoringData createLinkMonitoringData5 = MonitoringDataProvider.CreateLinkMonitoringData;
								string message5 = "Patch permission is not supported in this item.";
								throw new NotSupportedFileServiceException(createLinkMonitoringData5, exposeMessageToClient: true, isExpected: true, null, message5);
							}
							val11 = SPSecurableObjectExtensions.UpdateDocumentSharingInfo(listItem3, list, false, false, false, (string)null, false, true).First();
						}
						m_grantedTo = new IdentitySet
						{
							User = new Identity
							{
								Name = val11.DisplayName
							}
						};
						m_roles = parameters.Roles;
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						return this;
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.PermissionPatchMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
