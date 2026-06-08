using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "CheckedOutFileCollection", CollectionChildItemType = typeof(SPCheckedOutFile), ServerTypeId = "{41f73d00-1c59-49a6-a3ed-dd0982f80d24}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPCheckedOutFileCollection : SPBaseCollection
{
	private IList<SPCheckedOutFile> m_CheckedOutFiles;

	private SPDocumentLibrary m_Library;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (m_CheckedOutFiles == null)
			{
				return 0;
			}
			return m_CheckedOutFiles.Count;
		}
	}

	internal override bool IsDirty => false;

	internal SPCheckedOutFileCollection(SPDocumentLibrary library, IList<SPCheckedOutFile> checkedOutFiles)
	{
		if (checkedOutFiles != null && checkedOutFiles.Count > 0)
		{
			m_CheckedOutFiles = new SPCheckedOutFile[checkedOutFiles.Count];
			checkedOutFiles.CopyTo((SPCheckedOutFile[])m_CheckedOutFiles, 0);
			m_Library = library;
		}
	}

	internal override object ItemAtIndex(int iIndex)
	{
		if (m_CheckedOutFiles != null)
		{
			return m_CheckedOutFiles[iIndex];
		}
		return null;
	}

	[ClientCallableMethod(Name = "GetByPath", IsBeta = true)]
	internal SPCheckedOutFile GetByPath_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath path)
	{
		if (SPResourcePath.IsNullOrEmpty(path))
		{
			throw SPUtility.GetStandardArgumentException("path");
		}
		for (int i = 0; i < Count; i++)
		{
			SPCheckedOutFile sPCheckedOutFile = m_CheckedOutFiles[i];
			if (SPResourcePath.Equals(path, sPCheckedOutFile.Path))
			{
				return sPCheckedOutFile;
			}
		}
		throw SPUtility.GetStandardArgumentException("path");
	}

	internal SPCheckedOutFile GetById(int id)
	{
		foreach (SPCheckedOutFile checkedOutFile in m_CheckedOutFiles)
		{
			if (checkedOutFile.ListItemId == id)
			{
				return checkedOutFile;
			}
		}
		return null;
	}

	internal override void Undirty()
	{
	}
}
