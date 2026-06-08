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

namespace Microsoft.SharePoint
{
	// Token: 0x02001480 RID: 5248
	[ClientCallableType(Name = "FileVersion", ServerTypeId = "96e4bc1b-e67f-4967-9327-36b79e20aebc", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "ID", DeleteMethodClientName = "DeleteObject", ReadStreamMethodClientName = "OpenBinaryStream", SampleUrl = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})/versions({versionid})")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFileVersion
	{
		// Token: 0x0600D472 RID: 54386 RVA: 0x00543F5A File Offset: 0x0054215A
		internal SPFileVersion(SPFileVersionCollection fileversions, int iIndex)
		{
			this.m_FileVersions = fileversions;
			this.m_FileBuffer = null;
			this.m_iIndex = iIndex;
			this.m_Web = ((this.m_FileVersions != null) ? this.m_FileVersions.Web : null);
		}

		// Token: 0x170040D4 RID: 16596
		// (get) Token: 0x0600D473 RID: 54387 RVA: 0x00543F93 File Offset: 0x00542193
		public SPFile File
		{
			get
			{
				return this.m_FileVersions.File;
			}
		}

		// Token: 0x170040D5 RID: 16597
		// (get) Token: 0x0600D474 RID: 54388 RVA: 0x00543FA0 File Offset: 0x005421A0
		internal SPWeb Web
		{
			get
			{
				return this.m_Web;
			}
		}

		// Token: 0x170040D6 RID: 16598
		// (get) Token: 0x0600D475 RID: 54389 RVA: 0x00543FA8 File Offset: 0x005421A8
		public Hashtable Properties
		{
			get
			{
				return this.m_FileVersions.GetProperties(this.m_iIndex);
			}
		}

		// Token: 0x170040D7 RID: 16599
		// (get) Token: 0x0600D476 RID: 54390 RVA: 0x00543FBB File Offset: 0x005421BB
		[ClientCallable]
		public DateTime Created
		{
			get
			{
				return DateTime.SpecifyKind((DateTime)this.Properties["vti_timelastmodified"], DateTimeKind.Utc);
			}
		}

		// Token: 0x170040D8 RID: 16600
		// (get) Token: 0x0600D477 RID: 54391 RVA: 0x00543FD8 File Offset: 0x005421D8
		internal long NextBSN
		{
			get
			{
				return long.Parse((string)this.Properties["vti_nextbsn"], CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170040D9 RID: 16601
		// (get) Token: 0x0600D478 RID: 54392 RVA: 0x00543FF9 File Offset: 0x005421F9
		internal SPFileStreamSchema StreamSchema
		{
			get
			{
				return (SPFileStreamSchema)Convert.ToByte(this.Properties["vti_streamschema"], CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170040DA RID: 16602
		// (get) Token: 0x0600D479 RID: 54393 RVA: 0x00544015 File Offset: 0x00542215
		[ClientCallable]
		public int ID
		{
			get
			{
				return SPFileVersionCollection.VersionIdFromObject(this.Properties);
			}
		}

		// Token: 0x170040DB RID: 16603
		// (get) Token: 0x0600D47A RID: 54394 RVA: 0x00544022 File Offset: 0x00542222
		internal int MajorVersionNumber
		{
			get
			{
				return this.ID / SPFile.MAX_MINORVERSION;
			}
		}

		// Token: 0x170040DC RID: 16604
		// (get) Token: 0x0600D47B RID: 54395 RVA: 0x00544030 File Offset: 0x00542230
		internal int MinorVersionNumber
		{
			get
			{
				return this.ID % SPFile.MAX_MINORVERSION;
			}
		}

		// Token: 0x170040DD RID: 16605
		// (get) Token: 0x0600D47C RID: 54396 RVA: 0x00544040 File Offset: 0x00542240
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string VersionLabel
		{
			get
			{
				return (this.ID / SPFile.MAX_MINORVERSION).ToString() + '.' + (this.ID % SPFile.MAX_MINORVERSION).ToString();
			}
		}

		// Token: 0x170040DE RID: 16606
		// (get) Token: 0x0600D47D RID: 54397 RVA: 0x00544084 File Offset: 0x00542284
		[ClientCallable]
		public long Length
		{
			get
			{
				object obj = this.Properties["vti_filesize"];
				if (!(obj is long))
				{
					return (long)((int)obj);
				}
				return (long)obj;
			}
		}

		// Token: 0x170040DF RID: 16607
		// (get) Token: 0x0600D47E RID: 54398 RVA: 0x005440B8 File Offset: 0x005422B8
		[ClientCallable(Name = "Size")]
		internal int Size_Client
		{
			get
			{
				if (this.Length > 2147483647L)
				{
					throw new InvalidOperationException();
				}
				return (int)this.Length;
			}
		}

		// Token: 0x170040E0 RID: 16608
		// (get) Token: 0x0600D47F RID: 54399 RVA: 0x005440D5 File Offset: 0x005422D5
		[Obsolete("Use SPFileVersion.Length instead.")]
		public int Size
		{
			get
			{
				return this.Size_Client;
			}
		}

		// Token: 0x170040E1 RID: 16609
		// (get) Token: 0x0600D480 RID: 54400 RVA: 0x005440DD File Offset: 0x005422DD
		public SPUser CreatedBy
		{
			get
			{
				return this.GetCreatedBy(true);
			}
		}

		// Token: 0x0600D481 RID: 54401 RVA: 0x005440E6 File Offset: 0x005422E6
		public override string ToString()
		{
			return string.Format("{{SPFileVersion: {0}.{1}, BSN: {2}}}", this.MajorVersionNumber, this.MinorVersionNumber, this.BlobSequenceNumber);
		}

		// Token: 0x170040E2 RID: 16610
		// (get) Token: 0x0600D482 RID: 54402 RVA: 0x00544113 File Offset: 0x00542313
		[ClientCallable(Name = "CreatedBy")]
		internal SPUser CreatedBy_Client
		{
			get
			{
				return this.GetCreatedBy(false);
			}
		}

		// Token: 0x0600D483 RID: 54403 RVA: 0x0054411C File Offset: 0x0054231C
		private SPUser GetCreatedBy(bool throwIfNotExists)
		{
			string text = (string)this.Properties["vti_modifiedby"];
			SPUser spuser = null;
			SPWeb web = this.m_FileVersions.Web;
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					spuser = web.SiteUsers[text];
				}
				catch (SPException ex)
				{
					if (throwIfNotExists && SPClaimEncodingManager.IsEncodedClaimUser(text))
					{
						throw;
					}
					if (SPClaimEncodingManager.IsEncodedClaimUser(text))
					{
						spuser = null;
					}
					else
					{
						ULS.SendTraceTag(22110617U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFileVersion.GetCreatedBy failed to look up the user:'{0}' with Exception: '{1}'. Trying with claims encoded name.", new object[] { text, ex });
						try
						{
							spuser = this.File.GetUserFallback(text);
						}
						catch (SPException ex2)
						{
							if (throwIfNotExists)
							{
								ULS.SendTraceTag(22110618U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFileVersion.GetCreatedBy unable to find user with claims fallback. Exception: '{0}'", new object[] { ex2 });
								throw;
							}
						}
						ULS.SendTraceTag(22110619U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFileVersion.GetCreatedBy found user with claims fallback.");
					}
				}
				return spuser;
			}
			if (this.File == null)
			{
				return null;
			}
			return this.File.Author;
		}

		// Token: 0x170040E3 RID: 16611
		// (get) Token: 0x0600D484 RID: 54404 RVA: 0x00544234 File Offset: 0x00542434
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.RelativeUrl)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallable]
		public string Url
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder("_vti_history/");
				stringBuilder.Append(this.ID);
				stringBuilder.Append('/');
				stringBuilder.Append(this.File.Url);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x170040E4 RID: 16612
		// (get) Token: 0x0600D485 RID: 54405 RVA: 0x0054427C File Offset: 0x0054247C
		[ClientCallable]
		public bool IsCurrentVersion
		{
			get
			{
				object obj = this.Properties["vti_currentversion"];
				return (string)obj == "true";
			}
		}

		// Token: 0x170040E5 RID: 16613
		// (get) Token: 0x0600D486 RID: 54406 RVA: 0x005442B0 File Offset: 0x005424B0
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = "1023")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public string CheckInComment
		{
			get
			{
				string text = (string)this.Properties["vti_sourcecontrolcheckincomment"];
				if (text == null)
				{
					text = "";
				}
				return text;
			}
		}

		// Token: 0x170040E6 RID: 16614
		// (get) Token: 0x0600D487 RID: 54407 RVA: 0x005442E0 File Offset: 0x005424E0
		public SPFileLevel Level
		{
			get
			{
				int num = (int)this.Properties["vti_level"];
				return (SPFileLevel)num;
			}
		}

		// Token: 0x170040E7 RID: 16615
		// (get) Token: 0x0600D488 RID: 54408 RVA: 0x00544305 File Offset: 0x00542505
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetFileVersionCanonicalId(this);
			}
		}

		// Token: 0x170040E8 RID: 16616
		// (get) Token: 0x0600D489 RID: 54409 RVA: 0x00544310 File Offset: 0x00542510
		internal ulong BlobSequenceNumber
		{
			get
			{
				ulong num = 0UL;
				string text = (string)this.Properties["vti_bsn"];
				if (!string.IsNullOrEmpty(text))
				{
					num = ulong.Parse(text, CultureInfo.InvariantCulture);
				}
				return num;
			}
		}

		// Token: 0x0600D48A RID: 54410 RVA: 0x0054434C File Offset: 0x0054254C
		public byte[] OpenBinary()
		{
			if (this.m_FileBuffer == null)
			{
				using (Stream stream = this.OpenBinaryStream())
				{
					this.m_FileBuffer = new byte[stream.Length];
					stream.Read(this.m_FileBuffer, 0, this.m_FileBuffer.Length);
				}
			}
			return this.m_FileBuffer;
		}

		// Token: 0x0600D48B RID: 54411 RVA: 0x005443B4 File Offset: 0x005425B4
		[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public Stream OpenBinaryStream()
		{
			return this.OpenBinaryStream(OpenBinaryFlags.OpenBinaryFlags_None);
		}

		// Token: 0x0600D48C RID: 54412 RVA: 0x005443BD File Offset: 0x005425BD
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		internal Stream OpenBinaryStream(OpenBinaryFlags options)
		{
			return SPFileVersion.GetFileVersionStream(this.m_Web, this.File.Url, this.ID, options);
		}

		// Token: 0x0600D48D RID: 54413 RVA: 0x005443DC File Offset: 0x005425DC
		internal static Stream GetFileVersionStream(SPWeb web, string fileUrl, int versionId, OpenBinaryFlags flags)
		{
			object fileVersionAsStream = web.Request.GetFileVersionAsStream(web.Url, fileUrl, versionId, flags);
			if (fileVersionAsStream == null)
			{
				return null;
			}
			SPCoordinatedLockBytesBase spcoordinatedLockBytesBase = fileVersionAsStream as SPCoordinatedLockBytesBase;
			if (spcoordinatedLockBytesBase != null)
			{
				return new SPFileStream(spcoordinatedLockBytesBase, web, false);
			}
			CobaltStream cobaltStream = fileVersionAsStream as CobaltStream;
			if (cobaltStream != null)
			{
				return new SPFileStream(cobaltStream.GetStream(), web, false);
			}
			return null;
		}

		// Token: 0x0600D48E RID: 54414 RVA: 0x0054442F File Offset: 0x0054262F
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		private void DeleteCore(DeleteOp deleteOp)
		{
			this.m_Web.Request.DeleteFileVersion(this.m_Web.Url, this.File.Url, this.ID, (uint)deleteOp);
			this.m_FileVersions.Dirty();
		}

		// Token: 0x0600D48F RID: 54415 RVA: 0x00544469 File Offset: 0x00542669
		[ClientCallableExceptionConstraint(FixedId = "notsupported", ErrorCode = -2147024846, Condition = "Recycle bin is disabled.", ErrorType = typeof(SPException))]
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", Condition = "User does not have permissions to update this file version.", ErrorType = typeof(UnauthorizedAccessException))]
		public void Delete()
		{
			this.DeleteCore(DeleteOp.Delete);
		}

		// Token: 0x0600D490 RID: 54416 RVA: 0x00544472 File Offset: 0x00542672
		public void Recycle()
		{
			this.DeleteCore(DeleteOp.Recycle);
		}

		// Token: 0x0600D491 RID: 54417 RVA: 0x0054447C File Offset: 0x0054267C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPLimitedWebPartManager GetLimitedWebPartManager()
		{
			Uri uri = new Uri(this.m_Web.Url + '/' + this.Url);
			return this.m_Web.GetLimitedWebPartManagerInternal(uri, this.ID, PageView.Shared, false, true);
		}

		// Token: 0x0600D492 RID: 54418 RVA: 0x005444C4 File Offset: 0x005426C4
		internal void VirusScan()
		{
			SPFileSlim spfileSlim = new SPFileSlim(this.Web.Site.ContentDatabase.Name, this.Web.Site.ID, this.File.UniqueId, this.File.ServerRelativeUrl, this.Level, this.IsCurrentVersion ? 0 : this.ID);
			SPAntivirusScanningChangeJob.Process(spfileSlim, "On-DemandVirusScan");
			this.m_FileVersions.Dirty();
		}

		// Token: 0x04008688 RID: 34440
		private SPFileVersionCollection m_FileVersions;

		// Token: 0x04008689 RID: 34441
		private byte[] m_FileBuffer;

		// Token: 0x0400868A RID: 34442
		private int m_iIndex;

		// Token: 0x0400868B RID: 34443
		private SPWeb m_Web;
	}
}
