using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FileVersion", ServerTypeId = "96e4bc1b-e67f-4967-9327-36b79e20aebc", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "ID", DeleteMethodClientName = "DeleteObject", ReadStreamMethodClientName = "OpenBinaryStream", SampleUrl = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})/versions({versionid})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFileVersion
{
	private SPFileVersionCollection m_FileVersions;

	private byte[] m_FileBuffer;

	private int m_iIndex;

	private SPWeb m_Web;

	public SPFile File => m_FileVersions.File;

	internal SPWeb Web => m_Web;

	public Hashtable Properties => m_FileVersions.GetProperties(m_iIndex);

	[ClientCallable]
	public DateTime Created => DateTime.SpecifyKind((DateTime)Properties["vti_timelastmodified"], DateTimeKind.Utc);

	internal long NextBSN => long.Parse((string)Properties["vti_nextbsn"], CultureInfo.InvariantCulture);

	internal SPFileStreamSchema StreamSchema => (SPFileStreamSchema)Convert.ToByte(Properties["vti_streamschema"], CultureInfo.InvariantCulture);

	[ClientCallable]
	public int ID => SPFileVersionCollection.VersionIdFromObject(Properties);

	internal int MajorVersionNumber => ID / SPFile.MAX_MINORVERSION;

	internal int MinorVersionNumber => ID % SPFile.MAX_MINORVERSION;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string VersionLabel => (ID / SPFile.MAX_MINORVERSION).ToString() + '.' + (ID % SPFile.MAX_MINORVERSION).ToString();

	[ClientCallable]
	public long Length
	{
		get
		{
			object obj = Properties["vti_filesize"];
			if (!(obj is long))
			{
				return (int)obj;
			}
			return (long)obj;
		}
	}

	[ClientCallable(Name = "Size")]
	internal int Size_Client
	{
		get
		{
			if (Length > int.MaxValue)
			{
				throw new InvalidOperationException();
			}
			return (int)Length;
		}
	}

	[Obsolete("Use SPFileVersion.Length instead.")]
	public int Size => Size_Client;

	public SPUser CreatedBy => GetCreatedBy(throwIfNotExists: true);

	[ClientCallable(Name = "CreatedBy")]
	internal SPUser CreatedBy_Client => GetCreatedBy(throwIfNotExists: false);

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.RelativeUrl)]
	[ClientCallable]
	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public string Url
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder("_vti_history/");
			stringBuilder.Append(ID);
			stringBuilder.Append('/');
			stringBuilder.Append(File.Url);
			return stringBuilder.ToString();
		}
	}

	[ClientCallable]
	public bool IsCurrentVersion
	{
		get
		{
			object obj = Properties["vti_currentversion"];
			if ((string)obj == "true")
			{
				return true;
			}
			return false;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = "1023")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string CheckInComment
	{
		get
		{
			string text = (string)Properties["vti_sourcecontrolcheckincomment"];
			if (text == null)
			{
				text = "";
			}
			return text;
		}
	}

	public SPFileLevel Level
	{
		get
		{
			int num = (int)Properties["vti_level"];
			return (SPFileLevel)num;
		}
	}

	internal string CanonicalId => SPObjectFactory.GetFileVersionCanonicalId(this);

	internal ulong BlobSequenceNumber
	{
		get
		{
			ulong result = 0uL;
			string text = (string)Properties["vti_bsn"];
			if (!string.IsNullOrEmpty(text))
			{
				result = ulong.Parse(text, CultureInfo.InvariantCulture);
			}
			return result;
		}
	}

	internal SPFileVersion(SPFileVersionCollection fileversions, int iIndex)
	{
		m_FileVersions = fileversions;
		m_FileBuffer = null;
		m_iIndex = iIndex;
		m_Web = ((m_FileVersions != null) ? m_FileVersions.Web : null);
	}

	public override string ToString()
	{
		return $"{{SPFileVersion: {MajorVersionNumber}.{MinorVersionNumber}, BSN: {BlobSequenceNumber}}}";
	}

	private SPUser GetCreatedBy(bool throwIfNotExists)
	{
		string text = (string)Properties["vti_modifiedby"];
		SPUser result = null;
		SPWeb web = m_FileVersions.Web;
		if (string.IsNullOrEmpty(text))
		{
			if (File == null)
			{
				return null;
			}
			return File.Author;
		}
		try
		{
			result = web.SiteUsers[text];
		}
		catch (SPException ex)
		{
			if (throwIfNotExists && SPClaimEncodingManager.IsEncodedClaimUser(text))
			{
				throw;
			}
			if (SPClaimEncodingManager.IsEncodedClaimUser(text))
			{
				result = null;
			}
			else
			{
				ULS.SendTraceTag(22110617u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFileVersion.GetCreatedBy failed to look up the user:'{0}' with Exception: '{1}'. Trying with claims encoded name.", text, ex);
				try
				{
					result = File.GetUserFallback(text);
				}
				catch (SPException ex2)
				{
					if (throwIfNotExists)
					{
						ULS.SendTraceTag(22110618u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFileVersion.GetCreatedBy unable to find user with claims fallback. Exception: '{0}'", ex2);
						throw;
					}
				}
				ULS.SendTraceTag(22110619u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFileVersion.GetCreatedBy found user with claims fallback.");
			}
		}
		return result;
	}

	public byte[] OpenBinary()
	{
		if (m_FileBuffer == null)
		{
			using Stream stream = OpenBinaryStream();
			m_FileBuffer = new byte[stream.Length];
			stream.Read(m_FileBuffer, 0, m_FileBuffer.Length);
		}
		return m_FileBuffer;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful))]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public Stream OpenBinaryStream()
	{
		return OpenBinaryStream((OpenBinaryFlags)0);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	internal Stream OpenBinaryStream(OpenBinaryFlags options)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		return GetFileVersionStream(m_Web, File.Url, ID, options);
	}

	internal static Stream GetFileVersionStream(SPWeb web, string fileUrl, int versionId, OpenBinaryFlags flags)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		object fileVersionAsStream = web.Request.GetFileVersionAsStream(web.Url, fileUrl, versionId, flags);
		if (fileVersionAsStream == null)
		{
			return null;
		}
		if (fileVersionAsStream is SPCoordinatedLockBytesBase clbb)
		{
			return new SPFileStream(clbb, web, readOnly: false);
		}
		if (fileVersionAsStream is CobaltStream cobaltStream)
		{
			return new SPFileStream(cobaltStream.GetStream(), web, readOnly: false);
		}
		return null;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	private void DeleteCore(DeleteOp deleteOp)
	{
		m_Web.Request.DeleteFileVersion(m_Web.Url, File.Url, ID, (uint)deleteOp);
		m_FileVersions.Dirty();
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", Condition = "User does not have permissions to update this file version.", ErrorType = typeof(UnauthorizedAccessException))]
	[ClientCallableExceptionConstraint(FixedId = "notsupported", ErrorCode = -2147024846, Condition = "Recycle bin is disabled.", ErrorType = typeof(SPException))]
	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	public void Delete()
	{
		DeleteCore(DeleteOp.Delete);
	}

	public void Recycle()
	{
		DeleteCore(DeleteOp.Recycle);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPLimitedWebPartManager GetLimitedWebPartManager()
	{
		Uri pageUrl = new Uri(m_Web.Url + '/' + Url);
		return m_Web.GetLimitedWebPartManagerInternal(pageUrl, ID, PageView.Shared, forRender: false, includeHidden: true);
	}

	internal void VirusScan()
	{
		SPFileSlim doc = new SPFileSlim(Web.Site.ContentDatabase.Name, Web.Site.ID, File.UniqueId, File.ServerRelativeUrl, Level, (!IsCurrentVersion) ? ID : 0);
		SPAntivirusScanningChangeJob.Process(doc, "On-DemandVirusScan");
		m_FileVersions.Dirty();
	}
}
