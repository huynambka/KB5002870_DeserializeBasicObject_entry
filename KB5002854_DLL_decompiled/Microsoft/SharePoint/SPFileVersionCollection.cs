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

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FileVersionCollection", ServerTypeId = "3826e282-67a6-4861-88fb-474e8aac897b", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPFileVersion), SampleUrl = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})/versions")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFileVersionCollection : SPBaseCollection
{
	private class VersionComparer : IComparer
	{
		int IComparer.Compare(object o1, object o2)
		{
			int num = VersionIdFromObject(o1);
			int value = VersionIdFromObject(o2);
			return num.CompareTo(value);
		}
	}

	private class BsnComparer : IComparer
	{
		int IComparer.Compare(object o1, object o2)
		{
			ulong num = BsnFromObject(o1);
			ulong value = BsnFromObject(o2);
			return num.CompareTo(value);
		}
	}

	private SPWeb m_Web;

	private SPFile m_File;

	private bool m_BeingDirtied;

	private SPFileLevel m_level;

	private Hashtable[] m_FileVersions;

	private int m_cVersions;

	public SPWeb Web => m_Web;

	public SPFile File => m_File;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (m_FileVersions == null)
			{
				GetFileVersions();
			}
			return m_cVersions;
		}
	}

	internal override bool IsDirty => null == m_FileVersions;

	public SPFileVersion this[int iIndex]
	{
		get
		{
			if (iIndex >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return new SPFileVersion(this, iIndex);
		}
	}

	internal SPFileVersionCollection(SPWeb web, SPFile file)
	{
		m_Web = web;
		m_File = file;
		m_FileVersions = null;
		m_cVersions = 0;
		m_BeingDirtied = false;
		m_level = (SPFileLevel)0;
	}

	internal SPFileVersionCollection(SPWeb web, SPFile file, SPFileLevel lvl)
		: this(web, file)
	{
		m_level = lvl;
	}

	internal Hashtable GetProperties(int iIndex)
	{
		if (m_FileVersions == null)
		{
			GetFileVersions();
		}
		if (iIndex >= m_cVersions)
		{
			throw new ArgumentOutOfRangeException();
		}
		return m_FileVersions[iIndex];
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		if (m_FileVersions == null)
		{
			GetFileVersions();
		}
	}

	internal void Dirty()
	{
		m_FileVersions = null;
		if (!m_BeingDirtied)
		{
			m_BeingDirtied = true;
			m_File.Dirty();
			m_BeingDirtied = false;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	private void GetFileVersions()
	{
		object pvarVersions = null;
		uint pdwcVersions = 0u;
		m_Web.Request.GetFileVersions(m_Web.Url, m_File.Url, (byte)m_level, out pvarVersions, out pdwcVersions);
		m_cVersions = (int)pdwcVersions;
		object[,] array = (object[,])pvarVersions;
		m_FileVersions = new Hashtable[m_cVersions];
		for (int i = 0; i < m_cVersions; i++)
		{
			m_FileVersions[i] = SPUtility.HashtableFromArray(array[0, i]);
		}
	}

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
				return GetVersion(text.Substring(1));
			}
		}
		if (o.GetType() == typeof(string))
		{
			return GetVersion((string)o);
		}
		throw new ArgumentException();
	}

	private static ulong BsnFromObject(object o)
	{
		string text = ((!(o is Hashtable hashtable)) ? (o as string) : ((string)hashtable["vti_bsn"]));
		if (!string.IsNullOrEmpty(text) && ulong.TryParse(text, out var result))
		{
			return result;
		}
		if (o.GetType() == typeof(ulong))
		{
			return (ulong)o;
		}
		throw SPUtility.GetStandardArgumentException("o");
	}

	[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
	public SPFileVersion GetVersionFromID(int versionid)
	{
		if (m_FileVersions == null)
		{
			GetFileVersions();
		}
		int num = Array.BinarySearch(m_FileVersions, versionid, new VersionComparer());
		if (num < 0)
		{
			return null;
		}
		return this[num];
	}

	internal SPFileVersion GetVersionFromBsn(ulong bsn)
	{
		if (m_FileVersions == null)
		{
			GetFileVersions();
		}
		int num = -1;
		try
		{
			num = Array.BinarySearch(m_FileVersions, bsn, new BsnComparer());
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(18957764u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Exception when searching for BSN {0} in versions for file {1}.", bsn.ToString(CultureInfo.InvariantCulture), ((File == null) ? Guid.Empty : File.UniqueId).ToString("B"));
		}
		if (num < 0)
		{
			return null;
		}
		return this[num];
	}

	internal SPFileVersion GetVersionFromBsnOrNextClosest(ulong bsn)
	{
		if (m_FileVersions == null)
		{
			GetFileVersions();
		}
		IComparer comparer = new BsnComparer();
		int num = 0;
		int num2 = m_FileVersions.Length - 1;
		int num3 = num2;
		while (num <= num2)
		{
			int num4 = num + (num2 - num >> 1);
			int num5 = comparer.Compare(m_FileVersions[num4], bsn);
			if (num5 == 0)
			{
				return this[num4];
			}
			if (num5 < 0)
			{
				num = num4 + 1;
				continue;
			}
			num2 = num4 - 1;
			if (num <= num2)
			{
				num3 = num2;
			}
		}
		if (num3 >= 0 && num3 < m_FileVersions.Length && bsn <= this[num3].BlobSequenceNumber)
		{
			return this[num3];
		}
		return null;
	}

	public SPFileVersion GetVersionFromLabel(string versionlabel)
	{
		int version = GetVersion(versionlabel);
		return GetVersionFromID(version);
	}

	[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(FileNotFoundException), Condition = "The specified version label is invalid.")]
	[ClientCallable]
	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void DeleteByID([ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "Version Id cannot be zero.")] int vid)
	{
		try
		{
			m_Web.Request.DeleteFileVersion(m_Web.Url, m_File.Url, vid, 3u);
		}
		finally
		{
			Dirty();
		}
	}

	[ClientCallable(IsBeta = true)]
	[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(FileNotFoundException), Condition = "The specified version label is invalid.")]
	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void RecycleByID([ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "b", Value = "Version Id cannot be zero.")] int vid)
	{
		try
		{
			m_Web.Request.DeleteFileVersion(m_Web.Url, m_File.Url, vid, 4u);
		}
		finally
		{
			Dirty();
		}
	}

	public void Delete(int iIndex)
	{
		DeleteByID(this[iIndex].ID);
	}

	internal static int GetVersion(string fileVersion)
	{
		string[] array = fileVersion.Split('.');
		int num = 0;
		int num2 = 0;
		num = int.Parse(array[0]);
		if (array.Length > 1)
		{
			num2 = int.Parse(array[1]);
		}
		if (num < 214783648 / SPFile.MAX_MINORVERSION && num >= 0 && num2 < SPFile.MAX_MINORVERSION && num2 >= 0 && (num != 0 || num2 != 0))
		{
			return num * SPFile.MAX_MINORVERSION + num2;
		}
		throw new ArgumentException();
	}

	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(FileNotFoundException), Condition = "The specified version label is invalid.")]
	[ClientCallable]
	public void DeleteByLabel([ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "d", Value = "Version label must be the return value from VersionLabel property of a Microsoft.Sharepoint.Client.FileVersion object.")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Value = "Version label MUST not be empty")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "Version label MUST not be NULL")] string versionlabel)
	{
		int version = GetVersion(versionlabel);
		DeleteByID(version);
	}

	[ClientCallable(IsBeta = true)]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(FileNotFoundException), Condition = "The specified version label is invalid.")]
	public void RecycleByLabel([ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "e", Value = "Version label must be the return value from VersionLabel property of a Microsoft.Sharepoint.Client.FileVersion object.")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Value = "Version label MUST not be empty")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "Version label MUST not be NULL")] string versionlabel)
	{
		int version = GetVersion(versionlabel);
		RecycleByID(version);
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPException), ErrorCode = -2130575312, Condition = "The specified file URL is invalid.")]
	[ClientCallable]
	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void DeleteAll()
	{
		try
		{
			m_Web.Request.DeleteAllFileVersions(m_Web.Url, m_File.Url, bOnlyMinors: false, 3u);
		}
		finally
		{
			Dirty();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void RecycleAll()
	{
		try
		{
			m_Web.Request.DeleteAllFileVersions(m_Web.Url, m_File.Url, bOnlyMinors: false, 4u);
		}
		finally
		{
			Dirty();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void DeleteAllMinorVersions()
	{
		try
		{
			m_Web.Request.DeleteAllFileVersions(m_Web.Url, m_File.Url, bOnlyMinors: true, 3u);
		}
		finally
		{
			Dirty();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void RecycleAllMinorVersions()
	{
		try
		{
			m_Web.Request.DeleteAllFileVersions(m_Web.Url, m_File.Url, bOnlyMinors: true, 4u);
		}
		finally
		{
			Dirty();
		}
	}

	public void RestoreByID(int vid)
	{
		RestoreByID(vid, null);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void RestoreByID(int vid, string bypassSharedLockId)
	{
		try
		{
			m_Web.Request.RestoreFileVersion(m_Web.Url, m_File.Url, vid, bypassSharedLockId);
		}
		finally
		{
			Dirty();
		}
	}

	public void Restore(int iIndex)
	{
		RestoreByID(this[iIndex].ID);
	}

	[ClientCallable]
	public void RestoreByLabel([ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "d", Value = "Version label MUST be the return value from VersionLabel property of a Microsoft.Sharepoint.Client.FileVersion object.")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Value = "Version label MUST not be empty")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = "Version label MUST not be NULL")] string versionlabel)
	{
		int version = GetVersion(versionlabel);
		RestoreByID(version);
	}
}
