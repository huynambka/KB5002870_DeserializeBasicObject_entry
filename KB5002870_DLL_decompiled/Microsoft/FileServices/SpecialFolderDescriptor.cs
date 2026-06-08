using System;
using System.Collections.Generic;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices;

internal class SpecialFolderDescriptor
{
	internal enum SpecialFolderType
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

	public string TypeName { get; set; }

	public string FolderGuidPropertyName { get; set; }

	public string FolderLocalizedName { get; set; }

	public SpecialFolderType OneDriveSpecialFolderType { get; set; }

	public SpecialFolderType SPSpecialFolderType { get; set; }

	public static List<SpecialFolderDescriptor> GetAllDescriptors()
	{
		List<SpecialFolderDescriptor> list = new List<SpecialFolderDescriptor>();
		foreach (SpecialFolderType key in m_specialFolderTypeMap.Keys)
		{
			list.Add(Parse(key.ToString()));
		}
		return list;
	}

	public static SpecialFolderDescriptor Parse(string id)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (Enum.IsDefined(typeof(SpecialFolderType), id))
		{
			SpecialFolderType specialFolderType = (SpecialFolderType)Enum.Parse(typeof(SpecialFolderType), id, ignoreCase: false);
			SpecialFolderTypeInfo val = new SpecialFolderTypeInfo(m_specialFolderTypeMap[specialFolderType]);
			if ((string.IsNullOrEmpty(val.TypeName) || string.IsNullOrEmpty(val.FolderGuidPropertyName) || string.IsNullOrEmpty(val.FolderLocalizedName)) && specialFolderType != SpecialFolderType.approot)
			{
				throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "SpecialFolderTypeInfo members shouldn't be null or empty");
			}
			SpecialFolderDescriptor specialFolderDescriptor = new SpecialFolderDescriptor();
			specialFolderDescriptor.TypeName = val.TypeName;
			specialFolderDescriptor.FolderGuidPropertyName = val.FolderGuidPropertyName;
			specialFolderDescriptor.FolderLocalizedName = val.FolderLocalizedName;
			specialFolderDescriptor.OneDriveSpecialFolderType = specialFolderType;
			specialFolderDescriptor.SPSpecialFolderType = m_specialFolderTypeMap[specialFolderType];
			return specialFolderDescriptor;
		}
		ULS.SendTraceTag(19171491u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "The special folder identifier isnt valid. The provided value is {0}", new object[1] { id });
		string message = "The special folder identifier isnt valid";
		throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
	}
}
