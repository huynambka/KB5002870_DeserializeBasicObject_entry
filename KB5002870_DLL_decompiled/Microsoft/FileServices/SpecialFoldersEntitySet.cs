using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Helpers;

namespace Microsoft.FileServices;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "A736C486-12F9-4AA1-8E74-8B28E7E53D9B", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(FileSystemItem), Internal = true)]
internal sealed class SpecialFoldersEntitySet : IEnumerable<FileSystemItem>, IEnumerable
{
	private SPList m_list;

	private Drive m_drive;

	internal static readonly Guid UseVroomSpecialFoldersKillSwitch = new Guid("CE0A7943-5DB5-4BC1-979B-1F318B10B697");

	internal SpecialFoldersEntitySet(Drive drive, SPList list)
	{
		m_drive = drive;
		m_list = list;
	}

	public IEnumerator<FileSystemItem> GetEnumerator()
	{
		return Enumerable.Empty<FileSystemItem>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "getByIdThenPath", RequiredRight = ResourceRight.None)]
	public FileSystemItem GetByIdThenPath(string id, string path)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.SpecialFolderEntitySetGetByIdThenPathMonitoringData.APIName, TaggingUtilities.ReserveTag(17069587u), TaggingUtilities.ReserveTag(17069588u), TaggingUtilities.ReserveTag(17069589u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			string path2 = path;
			FileSystemItem byId = GetById(id);
			if (byId.ParentReference != null && byId.ParentReference.Path != null)
			{
				path2 = SPUrlUtility.CombineUrl(new string[3]
				{
					byId.ParentReference.Path,
					byId.NameInternal,
					path
				});
			}
			ItemEntitySet itemEntitySet = new ItemEntitySet(m_drive, m_list, m_list.RootFolder.ServerRelativeUrl, string.Empty, FileSystemItemIdType.CompositeId, FileSystemItem.GetFolderItemReference(m_drive, m_list.RootFolder, m_drive.Site.ID, m_drive.Web.ID), m_list.RootFolder);
			FileSystemItem byPath = itemEntitySet.GetByPath(FileServiceHelper.ConvertAbsolutePathToSPPath(path2));
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return byPath;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.SpecialFolderEntitySetGetByIdThenPathMonitoringData, e, val);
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

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public FileSystemItem GetById(string id)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Expected O, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Expected O, but got Unknown
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		CodeToRunElevated val = null;
		SPReliabilityMonitor val2 = new SPReliabilityMonitor(MonitoringDataProvider.SpecialFolderEntitySetGetByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(17069591u), TaggingUtilities.ReserveTag(17069592u), TaggingUtilities.ReserveTag(17069593u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			CodeToRunElevated val3 = null;
			bool allowUnsafeUpdates = m_list.ParentWeb.AllowUnsafeUpdates;
			if (!string.IsNullOrEmpty(id))
			{
				id = id.ToLowerInvariant();
			}
			try
			{
				FileSystemItem fileSystemItem = null;
				if (RESTfulOperationContext.Current.RequestProcessor is IRestRequestProcessor { HttpMethod: "HEAD" })
				{
					if (RESTfulOperationContext.Current != null)
					{
						if (m_drive.SpecialFoldersMap.ContainsValue(id))
						{
							string key = m_drive.SpecialFoldersMap.FirstOrDefault((KeyValuePair<string, string> x) => x.Value.Equals(id, StringComparison.OrdinalIgnoreCase)).Key;
							if (Guid.TryParse(key, out var result))
							{
								SPFolder folder = m_drive.Web.GetFolder(result);
								if (folder.Exists)
								{
									RESTfulOperationContext.Current.StatusCode = HttpStatusCode.OK;
									((SPReliabilityMonitorBase)val2).Success((Dictionary<string, object>)null);
									return fileSystemItem;
								}
							}
							RESTfulOperationContext.Current.StatusCode = HttpStatusCode.NotFound;
						}
						else
						{
							RESTfulOperationContext.Current.StatusCode = HttpStatusCode.NotFound;
						}
					}
				}
				else
				{
					string text = null;
					if (!FeatureHelper.Instance.IsKilled(UseVroomSpecialFoldersKillSwitch, "11/29/2017", "MoveSpecialFoldersToVroom"))
					{
						SpecialFolderHelper.SpecialFolderDescriptor specialFolderDescriptor = SpecialFolderHelper.Parse(id);
						text = specialFolderDescriptor.GetSpecialFolderUrl(m_list.ParentWeb, m_list, forceCreate: true, Guid.Empty);
					}
					else
					{
						SpecialFolderDescriptor specialFolderDescriptor2 = SpecialFolderDescriptor.Parse(id);
						if (val == null)
						{
							val = (CodeToRunElevated)delegate
							{
								m_list.ParentWeb.AllowUnsafeUpdates = true;
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val);
						SPBasePermissions val4 = (SPBasePermissions)0;
						if (((SPSecurableObject)m_list).DoesUserHavePermissions((SPBasePermissions)4))
						{
							ULS.SendTraceTag(17883845u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SpecialFolderEntitySet.GetById :: Granting SPBasePermissions.FullMask since the user has EditListItems perms.");
							val4 = (SPBasePermissions)long.MaxValue;
						}
						else if (((SPSecurableObject)m_list).DoesUserHavePermissions((SPBasePermissions)1))
						{
							ULS.SendTraceTag(17883846u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SpecialFolderEntitySet.GetById :: Granting SPBasePermissions.ManagePermissions since the user has ViewListItems perms.");
							val4 = (SPBasePermissions)33554432;
						}
						else
						{
							ULS.SendTraceTag(17883847u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SpecialFolderEntitySet.GetById :: The user doesnt have Edit or ViewListItems perms, so not granting any additional permissions");
						}
						GrantAdditionalPermissionsInScope val5 = new GrantAdditionalPermissionsInScope(val4);
						try
						{
							text = m_list.GetSpecialFolderUrl(specialFolderDescriptor2.SPSpecialFolderType, true, Guid.Empty);
						}
						finally
						{
							((IDisposable)val5)?.Dispose();
						}
					}
					string text2 = (text.StartsWith(m_list.RootFolder.ServerRelativeUrl) ? text.Substring(m_list.RootFolder.ServerRelativeUrl.Length) : text);
					text2 = (text2.StartsWith("/") ? text2.Remove(0, 1) : text2);
					fileSystemItem = FileServiceHelper.GetFileSystemItem(m_drive, m_list, m_list.RootFolder.ServerRelativeUrl, text2, FileSystemItemIdType.Path);
				}
				if (fileSystemItem != null && fileSystemItem.SpecialFolderFacet == null)
				{
					fileSystemItem.SpecialFolderFacet = new SpecialFolderFacet(id);
				}
				((SPReliabilityMonitorBase)val2).Success((Dictionary<string, object>)null);
				return fileSystemItem;
			}
			catch (Exception e)
			{
				Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.SpecialFolderEntitySetGetByIdMonitoringData, e, val2);
				if (ex != null)
				{
					throw ex;
				}
				throw;
			}
			finally
			{
				if (val3 == null)
				{
					val3 = (CodeToRunElevated)delegate
					{
						m_list.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val3);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
