using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001353 RID: 4947
	[SubsetCallableType]
	[ClientCallableType(Name = "CheckedOutFileCollection", CollectionChildItemType = typeof(SPCheckedOutFile), ServerTypeId = "{41f73d00-1c59-49a6-a3ed-dd0982f80d24}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPCheckedOutFileCollection : SPBaseCollection
	{
		// Token: 0x0600C5D1 RID: 50641 RVA: 0x004FC11A File Offset: 0x004FA31A
		internal SPCheckedOutFileCollection(SPDocumentLibrary library, IList<SPCheckedOutFile> checkedOutFiles)
		{
			if (checkedOutFiles == null)
			{
				return;
			}
			if (checkedOutFiles.Count > 0)
			{
				this.m_CheckedOutFiles = new SPCheckedOutFile[checkedOutFiles.Count];
				checkedOutFiles.CopyTo((SPCheckedOutFile[])this.m_CheckedOutFiles, 0);
				this.m_Library = library;
			}
		}

		// Token: 0x17003BA1 RID: 15265
		// (get) Token: 0x0600C5D2 RID: 50642 RVA: 0x004FC159 File Offset: 0x004FA359
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.m_CheckedOutFiles == null)
				{
					return 0;
				}
				return this.m_CheckedOutFiles.Count;
			}
		}

		// Token: 0x0600C5D3 RID: 50643 RVA: 0x004FC170 File Offset: 0x004FA370
		internal override object ItemAtIndex(int iIndex)
		{
			if (this.m_CheckedOutFiles != null)
			{
				return this.m_CheckedOutFiles[iIndex];
			}
			return null;
		}

		// Token: 0x0600C5D4 RID: 50644 RVA: 0x004FC188 File Offset: 0x004FA388
		[ClientCallableMethod(Name = "GetByPath", IsBeta = true)]
		internal SPCheckedOutFile GetByPath_Client([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPResourcePath path)
		{
			if (SPResourcePath.IsNullOrEmpty(path))
			{
				throw SPUtility.GetStandardArgumentException("path");
			}
			for (int i = 0; i < this.Count; i++)
			{
				SPCheckedOutFile spcheckedOutFile = this.m_CheckedOutFiles[i];
				if (SPResourcePath.Equals(path, spcheckedOutFile.Path))
				{
					return spcheckedOutFile;
				}
			}
			throw SPUtility.GetStandardArgumentException("path");
		}

		// Token: 0x0600C5D5 RID: 50645 RVA: 0x004FC1E0 File Offset: 0x004FA3E0
		internal SPCheckedOutFile GetById(int id)
		{
			foreach (SPCheckedOutFile spcheckedOutFile in this.m_CheckedOutFiles)
			{
				if (spcheckedOutFile.ListItemId == id)
				{
					return spcheckedOutFile;
				}
			}
			return null;
		}

		// Token: 0x0600C5D6 RID: 50646 RVA: 0x004FC238 File Offset: 0x004FA438
		internal override void Undirty()
		{
		}

		// Token: 0x17003BA2 RID: 15266
		// (get) Token: 0x0600C5D7 RID: 50647 RVA: 0x004FC23A File Offset: 0x004FA43A
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400747D RID: 29821
		private IList<SPCheckedOutFile> m_CheckedOutFiles;

		// Token: 0x0400747E RID: 29822
		private SPDocumentLibrary m_Library;
	}
}
