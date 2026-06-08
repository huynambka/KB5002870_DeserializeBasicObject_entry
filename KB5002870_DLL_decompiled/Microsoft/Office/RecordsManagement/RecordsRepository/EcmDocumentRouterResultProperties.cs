using System;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterResultProperties
{
	private bool isExternalRouter;

	private string externalRouterName;

	private string listName;

	private SPList listFinal;

	private string folderUrl;

	private SPFolder folderFinal;

	private ICustomRouter iRouter;

	private DocumentRoutingResultType result;

	private RoutableContentType targetCT;

	private bool isRoutedByAlias;

	private SPWeb targetWeb;

	private string ruleName;

	private bool targetFound;

	internal bool IsExternalRouter
	{
		get
		{
			return isExternalRouter;
		}
		set
		{
			isExternalRouter = value;
		}
	}

	internal string ExternalRouterName
	{
		get
		{
			return externalRouterName;
		}
		set
		{
			externalRouterName = value;
		}
	}

	internal SPWeb TargetWeb
	{
		get
		{
			return targetWeb;
		}
		set
		{
			targetWeb = value;
		}
	}

	internal string ListName
	{
		get
		{
			if (string.IsNullOrEmpty(listName))
			{
				listName = ListFinal.Title;
			}
			return listName;
		}
	}

	internal SPList ListFinal
	{
		get
		{
			if (listFinal == null && !string.IsNullOrEmpty(folderUrl))
			{
				try
				{
					listFinal = targetWeb.GetList(SPResourcePath.FromDecodedUrl(folderUrl));
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(1681352057u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "There is no folder {0} in site {1}: {2}", folderUrl, TargetWeb.ServerRelativeUrl, ex.Message);
					listFinal = null;
				}
			}
			if (listFinal == null)
			{
				ULS.SendTraceTag(2004449651u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Routing Engine: Rule '{0}' incorrectly specified: the target library at {1} was not found", RuleName, ListName);
				throw new DirectoryNotFoundException(folderUrl);
			}
			return listFinal;
		}
	}

	internal string FolderUrl
	{
		get
		{
			return folderUrl;
		}
		set
		{
			if (value != folderUrl)
			{
				folderFinal = null;
			}
			folderUrl = value;
		}
	}

	internal SPFolder FolderFinal
	{
		get
		{
			if (folderFinal == null)
			{
				if (!string.IsNullOrEmpty(folderUrl))
				{
					try
					{
						folderFinal = targetWeb.GetFolder(SPResourcePath.FromDecodedUrl(FolderUrl));
					}
					catch (ArgumentException ex)
					{
						ULS.SendTraceTag(1681352058u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "There is no folder {0} in site {1}: {2}", folderUrl, targetWeb.ServerRelativeUrl, ex.Message);
						folderFinal = null;
					}
				}
				if (folderFinal == null || !folderFinal.Exists)
				{
					ULS.SendTraceTag(2004449652u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Rule '{0}' incorrectly specified: the target folder {1} was not found", ruleName, FolderUrl);
					throw new DirectoryNotFoundException(folderUrl);
				}
			}
			return folderFinal;
		}
		set
		{
			folderFinal = value;
			folderUrl = ((value == null) ? string.Empty : SPResourcePath.GetDecodedUrlOrDefault(folderFinal.ServerRelativePath));
		}
	}

	internal ICustomRouter ICustomRouter
	{
		get
		{
			return iRouter;
		}
		set
		{
			iRouter = value;
		}
	}

	internal DocumentRoutingResultType Result
	{
		get
		{
			return result;
		}
		set
		{
			result = value;
		}
	}

	internal RoutableContentType TargetContentType
	{
		get
		{
			return targetCT;
		}
		set
		{
			targetCT = value;
		}
	}

	internal bool IsRoutedByAlias
	{
		get
		{
			return isRoutedByAlias;
		}
		set
		{
			isRoutedByAlias = value;
		}
	}

	internal string RuleName
	{
		get
		{
			return ruleName;
		}
		set
		{
			ruleName = value;
		}
	}

	internal bool TargetFound
	{
		get
		{
			return targetFound;
		}
		set
		{
			targetFound = value;
		}
	}

	internal EcmDocumentRouterResultProperties()
	{
		externalRouterName = string.Empty;
		result = DocumentRoutingResultType.Success;
	}
}
