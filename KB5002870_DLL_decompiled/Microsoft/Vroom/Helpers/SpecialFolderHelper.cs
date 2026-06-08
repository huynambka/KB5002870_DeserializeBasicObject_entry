using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Helpers;

internal static class SpecialFolderHelper
{
	public enum SpecialFolderType
	{
		attachments,
		documents,
		photos,
		cameraroll,
		music,
		apps,
		approot,
		desktop,
		screenshots,
		templates
	}

	public class SpecialFolderDescriptor
	{
		public string TypeName { get; set; }

		public string FolderGuidPropertyName { get; set; }

		public string FolderLocalizedName { get; set; }

		public SpecialFolderType OneDriveSpecialFolderType { get; set; }

		public SpecialFolderType SPSpecialFolderType { get; set; }

		public bool TryGetSpecialFolderId(ISPList spList, out Guid specialFolderId, bool checkExistsRoundTrip = true)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Expected O, but got Unknown
			SpecialFolderTypeInfo val = new SpecialFolderTypeInfo(SPSpecialFolderType);
			if (!spList.RootFolder.Properties.ContainsKey(val.FolderGuidPropertyName))
			{
				specialFolderId = Guid.Empty;
				return false;
			}
			Guid.TryParse(spList.RootFolder.Properties[val.FolderGuidPropertyName].ToString(), out specialFolderId);
			if (specialFolderId == Guid.Empty)
			{
				return false;
			}
			if (checkExistsRoundTrip)
			{
				SPFolder val2 = new SPFolder(SPWrapperBase<SPWeb>.Unwrap(spList.Web), specialFolderId);
				if (!val2.Exists)
				{
					specialFolderId = Guid.Empty;
					return false;
				}
			}
			return true;
		}

		public string GetSpecialFolderUrl(ISPList spList, bool forceCreate = true, Guid existingFolderGuid = default(Guid))
		{
			return GetSpecialFolderUrl(SPWrapperBase<SPWeb>.Unwrap(spList.Web), SPWrapperBase<SPList>.Unwrap(spList), forceCreate, existingFolderGuid);
		}

		public string GetSpecialFolderUrl(SPWeb spWeb, SPList spList, bool forceCreate = true, Guid existingFolderGuid = default(Guid))
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected O, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected O, but got Unknown
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				spWeb.AllowUnsafeUpdates = true;
			});
			SPBasePermissions val = (SPBasePermissions)0;
			if (((SPSecurableObject)spList).DoesUserHavePermissions((SPBasePermissions)4))
			{
				ULS.SendTraceTag(25744726u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SpecialFolderEntitySet.GetById :: Granting SPBasePermissions.FullMask since the user has EditListItems perms.");
				val = (SPBasePermissions)long.MaxValue;
			}
			else if (((SPSecurableObject)spList).DoesUserHavePermissions((SPBasePermissions)1))
			{
				ULS.SendTraceTag(25744727u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SpecialFolderEntitySet.GetById :: Granting SPBasePermissions.ManagePermissions since the user has ViewListItems perms.");
				val = (SPBasePermissions)33554432;
			}
			else
			{
				ULS.SendTraceTag(25744728u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SpecialFolderEntitySet.GetById :: The user doesnt have Edit or ViewListItems perms, so not granting any additional permissions");
			}
			GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope(val);
			try
			{
				return spList.GetSpecialFolderUrl(SPSpecialFolderType, forceCreate, existingFolderGuid);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
	}

	private static readonly Dictionary<SpecialFolderType, SpecialFolderType> m_specialFolderTypeMap = new Dictionary<SpecialFolderType, SpecialFolderType>
	{
		{
			SpecialFolderType.attachments,
			(SpecialFolderType)0
		},
		{
			SpecialFolderType.photos,
			(SpecialFolderType)1
		},
		{
			SpecialFolderType.cameraroll,
			(SpecialFolderType)2
		},
		{
			SpecialFolderType.music,
			(SpecialFolderType)3
		},
		{
			SpecialFolderType.apps,
			(SpecialFolderType)4
		},
		{
			SpecialFolderType.approot,
			(SpecialFolderType)5
		},
		{
			SpecialFolderType.documents,
			(SpecialFolderType)7
		},
		{
			SpecialFolderType.desktop,
			(SpecialFolderType)6
		},
		{
			SpecialFolderType.screenshots,
			(SpecialFolderType)8
		},
		{
			SpecialFolderType.templates,
			(SpecialFolderType)9
		}
	};

	public static List<SpecialFolderDescriptor> GetAllDescriptors()
	{
		return m_specialFolderTypeMap.Keys.Select((SpecialFolderType key) => Parse(key.ToString())).ToList();
	}

	public static SpecialFolderDescriptor Parse(string id, bool ignoreCase = false)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		if (!Enum.TryParse<SpecialFolderType>(id, ignoreCase, out var result))
		{
			ULS.SendTraceTag(25744724u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "The special folder identifier isnt valid. The provided value is {0}", new object[1] { id });
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The special folder identifier isnt valid")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(25744725u));
		}
		SpecialFolderTypeInfo val = new SpecialFolderTypeInfo(m_specialFolderTypeMap[result]);
		if ((string.IsNullOrEmpty(val.TypeName) || string.IsNullOrEmpty(val.FolderGuidPropertyName) || string.IsNullOrEmpty(val.FolderLocalizedName)) && result != SpecialFolderType.approot)
		{
			ULS.SendTraceTag(25744722u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "SpecialFolderTypeInfo members are empty!", new object[1] { id });
			throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)0, "SpecialFolderTypeInfo members shouldn't be null or empty"), TaggingUtilities.ReserveTag(25744723u));
		}
		SpecialFolderDescriptor specialFolderDescriptor = new SpecialFolderDescriptor();
		specialFolderDescriptor.TypeName = val.TypeName;
		specialFolderDescriptor.FolderGuidPropertyName = val.FolderGuidPropertyName;
		specialFolderDescriptor.FolderLocalizedName = val.FolderLocalizedName;
		specialFolderDescriptor.OneDriveSpecialFolderType = result;
		specialFolderDescriptor.SPSpecialFolderType = m_specialFolderTypeMap[result];
		return specialFolderDescriptor;
	}
}
