using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001481 RID: 5249
	[ClientCallableType(Name = "FileVersionCollection", ServerTypeId = "3826e282-67a6-4861-88fb-474e8aac897b", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPFileVersion), SampleUrl = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})/versions")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFileVersionCollection : SPBaseCollection
	{
		// Token: 0x0600D493 RID: 54419 RVA: 0x0054453F File Offset: 0x0054273F
		internal SPFileVersionCollection(SPWeb web, SPFile file)
		{
			this.m_Web = web;
			this.m_File = file;
			this.m_FileVersions = null;
			this.m_cVersions = 0;
			this.m_BeingDirtied = false;
			this.m_level = (SPFileLevel)0;
		}

		// Token: 0x0600D494 RID: 54420 RVA: 0x00544571 File Offset: 0x00542771
		internal SPFileVersionCollection(SPWeb web, SPFile file, SPFileLevel lvl)
			: this(web, file)
		{
			this.m_level = lvl;
		}

		// Token: 0x170040E9 RID: 16617
		// (get) Token: 0x0600D495 RID: 54421 RVA: 0x00544582 File Offset: 0x00542782
		public SPWeb Web
		{
			get
			{
				return this.m_Web;
			}
		}

		// Token: 0x170040EA RID: 16618
		// (get) Token: 0x0600D496 RID: 54422 RVA: 0x0054458A File Offset: 0x0054278A
		public SPFile File
		{
			get
			{
				return this.m_File;
			}
		}

		// Token: 0x170040EB RID: 16619
		// (get) Token: 0x0600D497 RID: 54423 RVA: 0x00544592 File Offset: 0x00542792
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.m_FileVersions == null)
				{
					this.GetFileVersions();
				}
				return this.m_cVersions;
			}
		}

		// Token: 0x0600D498 RID: 54424 RVA: 0x005445A8 File Offset: 0x005427A8
		internal Hashtable GetProperties(int iIndex)
		{
			if (this.m_FileVersions == null)
			{
				this.GetFileVersions();
			}
			if (iIndex >= this.m_cVersions)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.m_FileVersions[iIndex];
		}

		// Token: 0x170040EC RID: 16620
		// (get) Token: 0x0600D499 RID: 54425 RVA: 0x005445CF File Offset: 0x005427CF
		internal override bool IsDirty
		{
			get
			{
				return null == this.m_FileVersions;
			}
		}

		// Token: 0x0600D49A RID: 54426 RVA: 0x005445DA File Offset: 0x005427DA
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600D49B RID: 54427 RVA: 0x005445E3 File Offset: 0x005427E3
		internal override void Undirty()
		{
			if (this.m_FileVersions == null)
			{
				this.GetFileVersions();
			}
		}

		// Token: 0x0600D49C RID: 54428 RVA: 0x005445F3 File Offset: 0x005427F3
		internal void Dirty()
		{
			this.m_FileVersions = null;
			if (!this.m_BeingDirtied)
			{
				this.m_BeingDirtied = true;
				this.m_File.Dirty();
				this.m_BeingDirtied = false;
			}
		}

		// Token: 0x0600D49D RID: 54429 RVA: 0x00544620 File Offset: 0x00542820
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		private void GetFileVersions()
		{
			object obj = null;
			uint num = 0U;
			this.m_Web.Request.GetFileVersions(this.m_Web.Url, this.m_File.Url, (byte)this.m_level, out obj, out num);
			this.m_cVersions = (int)num;
			object[,] array = (object[,])obj;
			this.m_FileVersions = new Hashtable[this.m_cVersions];
			for (int i = 0; i < this.m_cVersions; i++)
			{
				this.m_FileVersions[i] = SPUtility.HashtableFromArray(array[0, i]);
			}
		}

		// Token: 0x170040ED RID: 16621
		public SPFileVersion this[int iIndex]
		{
			get
			{
				if (iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return new SPFileVersion(this, iIndex);
			}
		}

		// Token: 0x0600D49F RID: 54431 RVA: 0x005446C0 File Offset: 0x005428C0
		internal static int VersionIdFromObject(object o)
		{
			if (o.GetType() == typeof(int))
			{
				return (int)o;
			}
			if (o.GetType() == typeof(Hashtable))
			{
				Hashtable hashtable = o as Hashtable;
				string text = (string)hashtable["vti_sourcecontrolversion"];
				if (text != null && text[0] == 'V')
				{
					return SPFileVersionCollection.GetVersion(text.Substring(1));
				}
			}
			if (o.GetType() == typeof(string))
			{
				return SPFileVersionCollection.GetVersion((string)o);
			}
			throw new ArgumentException();
		}

		// Token: 0x0600D4A0 RID: 54432 RVA: 0x00544760 File Offset: 0x00542960
		private static ulong BsnFromObject(object o)
		{
			Hashtable hashtable = o as Hashtable;
			string text;
			if (hashtable != null)
			{
				text = (string)hashtable["vti_bsn"];
			}
			else
			{
				text = o as string;
			}
			ulong num;
			if (!string.IsNullOrEmpty(text) && ulong.TryParse(text, out num))
			{
				return num;
			}
			if (o.GetType() == typeof(ulong))
			{
				return (ulong)o;
			}
			throw SPUtility.GetStandardArgumentException("o");
		}

		// Token: 0x0600D4A1 RID: 54433 RVA: 0x005447D0 File Offset: 0x005429D0
		[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
		public SPFileVersion GetVersionFromID(int versionid)
		{
			if (this.m_FileVersions == null)
			{
				this.GetFileVersions();
			}
			int num = Array.BinarySearch(this.m_FileVersions, versionid, new SPFileVersionCollection.VersionComparer());
			if (num < 0)
			{
				return null;
			}
			return this[num];
		}

		// Token: 0x0600D4A2 RID: 54434 RVA: 0x00544810 File Offset: 0x00542A10
		internal SPFileVersion GetVersionFromBsn(ulong bsn)
		{
			if (this.m_FileVersions == null)
			{
				this.GetFileVersions();
			}
			int num = -1;
			try
			{
				num = Array.BinarySearch(this.m_FileVersions, bsn, new SPFileVersionCollection.BsnComparer());
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(18957764U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Exception when searching for BSN {0} in versions for file {1}.", new object[]
				{
					bsn.ToString(CultureInfo.InvariantCulture),
					((this.File == null) ? Guid.Empty : this.File.UniqueId).ToString("B")
				});
			}
			if (num < 0)
			{
				return null;
			}
			return this[num];
		}

		// Token: 0x0600D4A3 RID: 54435 RVA: 0x005448C0 File Offset: 0x00542AC0
		internal SPFileVersion GetVersionFromBsnOrNextClosest(ulong bsn)
		{
			if (this.m_FileVersions == null)
			{
				this.GetFileVersions();
			}
			IComparer comparer = new SPFileVersionCollection.BsnComparer();
			int i = 0;
			int num = this.m_FileVersions.Length - 1;
			int num2 = num;
			while (i <= num)
			{
				int num3 = i + (num - i >> 1);
				int num4 = comparer.Compare(this.m_FileVersions[num3], bsn);
				if (num4 == 0)
				{
					return this[num3];
				}
				if (num4 < 0)
				{
					i = num3 + 1;
				}
				else
				{
					num = num3 - 1;
					if (i <= num)
					{
						num2 = num;
					}
				}
			}
			if (num2 >= 0 && num2 < this.m_FileVersions.Length && bsn <= this[num2].BlobSequenceNumber)
			{
				return this[num2];
			}
			return null;
		}

		// Token: 0x0600D4A4 RID: 54436 RVA: 0x00544964 File Offset: 0x00542B64
		public SPFileVersion GetVersionFromLabel(string versionlabel)
		{
			int version = SPFileVersionCollection.GetVersion(versionlabel);
			return this.GetVersionFromID(version);
		}

		// Token: 0x0600D4A5 RID: 54437 RVA: 0x00544980 File Offset: 0x00542B80
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The specified version label is invalid.")]
		[ClientCallable]
		public void DeleteByID([ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "Version Id cannot be zero.")] int vid)
		{
			try
			{
				this.m_Web.Request.DeleteFileVersion(this.m_Web.Url, this.m_File.Url, vid, 3U);
			}
			finally
			{
				this.Dirty();
			}
		}

		// Token: 0x0600D4A6 RID: 54438 RVA: 0x005449D0 File Offset: 0x00542BD0
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		[ClientCallable(IsBeta = true)]
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(FileNotFoundException), Condition = "The specified version label is invalid.")]
		public void RecycleByID([ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "b", Value = "Version Id cannot be zero.")] int vid)
		{
			try
			{
				this.m_Web.Request.DeleteFileVersion(this.m_Web.Url, this.m_File.Url, vid, 4U);
			}
			finally
			{
				this.Dirty();
			}
		}

		// Token: 0x0600D4A7 RID: 54439 RVA: 0x00544A20 File Offset: 0x00542C20
		public void Delete(int iIndex)
		{
			this.DeleteByID(this[iIndex].ID);
		}

		// Token: 0x0600D4A8 RID: 54440 RVA: 0x00544A34 File Offset: 0x00542C34
		internal static int GetVersion(string fileVersion)
		{
			string[] array = fileVersion.Split(new char[] { '.' });
			int num = 0;
			int num2 = int.Parse(array[0]);
			if (array.Length > 1)
			{
				num = int.Parse(array[1]);
			}
			if (num2 < 214783648 / SPFile.MAX_MINORVERSION && num2 >= 0 && num < SPFile.MAX_MINORVERSION && num >= 0 && (num2 != 0 || num != 0))
			{
				return num2 * SPFile.MAX_MINORVERSION + num;
			}
			throw new ArgumentException();
		}

		// Token: 0x0600D4A9 RID: 54441 RVA: 0x00544AA4 File Offset: 0x00542CA4
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(FileNotFoundException), Condition = "The specified version label is invalid.")]
		[ClientCallable]
		public void DeleteByLabel([ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "d", Value = "Version label must be the return value from VersionLabel property of a Microsoft.Sharepoint.Client.FileVersion object.")] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "Version label MUST not be NULL")] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Value = "Version label MUST not be empty")] string versionlabel)
		{
			int version = SPFileVersionCollection.GetVersion(versionlabel);
			this.DeleteByID(version);
		}

		// Token: 0x0600D4AA RID: 54442 RVA: 0x00544AC0 File Offset: 0x00542CC0
		[ClientCallable(IsBeta = true)]
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(FileNotFoundException), Condition = "The specified version label is invalid.")]
		public void RecycleByLabel([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Value = "Version label MUST not be empty")] [ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "e", Value = "Version label must be the return value from VersionLabel property of a Microsoft.Sharepoint.Client.FileVersion object.")] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "Version label MUST not be NULL")] string versionlabel)
		{
			int version = SPFileVersionCollection.GetVersion(versionlabel);
			this.RecycleByID(version);
		}

		// Token: 0x0600D4AB RID: 54443 RVA: 0x00544ADC File Offset: 0x00542CDC
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPException), ErrorCode = -2130575312, Condition = "The specified file URL is invalid.")]
		[ClientCallable]
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public void DeleteAll()
		{
			try
			{
				this.m_Web.Request.DeleteAllFileVersions(this.m_Web.Url, this.m_File.Url, false, 3U);
			}
			finally
			{
				this.Dirty();
			}
		}

		// Token: 0x0600D4AC RID: 54444 RVA: 0x00544B2C File Offset: 0x00542D2C
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public void RecycleAll()
		{
			try
			{
				this.m_Web.Request.DeleteAllFileVersions(this.m_Web.Url, this.m_File.Url, false, 4U);
			}
			finally
			{
				this.Dirty();
			}
		}

		// Token: 0x0600D4AD RID: 54445 RVA: 0x00544B7C File Offset: 0x00542D7C
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public void DeleteAllMinorVersions()
		{
			try
			{
				this.m_Web.Request.DeleteAllFileVersions(this.m_Web.Url, this.m_File.Url, true, 3U);
			}
			finally
			{
				this.Dirty();
			}
		}

		// Token: 0x0600D4AE RID: 54446 RVA: 0x00544BCC File Offset: 0x00542DCC
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public void RecycleAllMinorVersions()
		{
			try
			{
				this.m_Web.Request.DeleteAllFileVersions(this.m_Web.Url, this.m_File.Url, true, 4U);
			}
			finally
			{
				this.Dirty();
			}
		}

		// Token: 0x0600D4AF RID: 54447 RVA: 0x00544C1C File Offset: 0x00542E1C
		public void RestoreByID(int vid)
		{
			this.RestoreByID(vid, null);
		}

		// Token: 0x0600D4B0 RID: 54448 RVA: 0x00544C28 File Offset: 0x00542E28
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public void RestoreByID(int vid, string bypassSharedLockId)
		{
			try
			{
				this.m_Web.Request.RestoreFileVersion(this.m_Web.Url, this.m_File.Url, vid, bypassSharedLockId);
			}
			finally
			{
				this.Dirty();
			}
		}

		// Token: 0x0600D4B1 RID: 54449 RVA: 0x00544C78 File Offset: 0x00542E78
		public void Restore(int iIndex)
		{
			this.RestoreByID(this[iIndex].ID);
		}

		// Token: 0x0600D4B2 RID: 54450 RVA: 0x00544C8C File Offset: 0x00542E8C
		[ClientCallable]
		public void RestoreByLabel([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "Version label MUST not be NULL")] [ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "d", Value = "Version label MUST be the return value from VersionLabel property of a Microsoft.Sharepoint.Client.FileVersion object.")] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Value = "Version label MUST not be empty")] string versionlabel)
		{
			int version = SPFileVersionCollection.GetVersion(versionlabel);
			this.RestoreByID(version);
		}

		// Token: 0x0400868C RID: 34444
		private SPWeb m_Web;

		// Token: 0x0400868D RID: 34445
		private SPFile m_File;

		// Token: 0x0400868E RID: 34446
		private bool m_BeingDirtied;

		// Token: 0x0400868F RID: 34447
		private SPFileLevel m_level;

		// Token: 0x04008690 RID: 34448
		private Hashtable[] m_FileVersions;

		// Token: 0x04008691 RID: 34449
		private int m_cVersions;

		// Token: 0x02001482 RID: 5250
		private class VersionComparer : IComparer
		{
			// Token: 0x0600D4B3 RID: 54451 RVA: 0x00544CA8 File Offset: 0x00542EA8
			int IComparer.Compare(object o1, object o2)
			{
				int num = SPFileVersionCollection.VersionIdFromObject(o1);
				int num2 = SPFileVersionCollection.VersionIdFromObject(o2);
				return num.CompareTo(num2);
			}
		}

		// Token: 0x02001483 RID: 5251
		private class BsnComparer : IComparer
		{
			// Token: 0x0600D4B5 RID: 54453 RVA: 0x00544CD4 File Offset: 0x00542ED4
			int IComparer.Compare(object o1, object o2)
			{
				ulong num = SPFileVersionCollection.BsnFromObject(o1);
				ulong num2 = SPFileVersionCollection.BsnFromObject(o2);
				return num.CompareTo(num2);
			}
		}
	}
}
