using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Models;
using OneDrive.DotNetUtilities.Extensions;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPFile))]
internal class SPFileWrapper : SPWrapperBase<SPFile>, ISPFile, ISPFileOrFolder, IHaveETag, IHaveModifiedDateTime, IHaveCTag, IHaveTag, IAmPreconditioned
{
	public string CTag => Get((SPFile file) => $"\"c:{{{file.UniqueId}}},{file.ContentVersion}\"", "CTag");

	public string ETag => Get<string>(null, "ETag");

	public bool Exists => GetExpensive<bool>(null, 1, "Exists");

	public string FullUrl => Get<string>(null, "FullUrl");

	public DateTimeOffset? LastModifiedDateTime => Get((SPFile file) => DateTimeExtensions.EnsureKind(file.TimeLastModified, DateTimeKind.Utc), "LastModifiedDateTime");

	public string Name => Get<string>(null, "Name");

	public ISPFolder ParentFolder => GetWrapperExpensive<ISPFolder, SPFolder>((SPFile file) => file.CachedParentFolder, null, 1, "ParentFolder");

	public Hashtable Properties => Get<Hashtable>(null, "Properties");

	public ISPResourcePath ServerRelativePath => GetWrapper<ISPResourcePath, SPResourcePath>(null, null, "ServerRelativePath");

	public string ServerRelativeUrl => ServerRelativePath.DecodedUrl;

	public DateTime TimeCreated => GetExpensive<DateTime>(null, 1, "TimeCreated");

	public Guid UniqueId => Get<Guid>(null, "UniqueId");

	public SPFileWrapper(SPFile underlying, ISelma selma)
		: base(underlying, selma)
	{
	}

	public void Delete()
	{
		Delete(null);
	}

	public void Delete(string eTag)
	{
		if (string.IsNullOrEmpty(eTag))
		{
			base.Underlying.Delete();
		}
		else
		{
			base.Underlying.Delete(eTag);
		}
	}

	public Stream GetStream(SPFileLevel? level, string scope, Guid guid, uint index)
	{
		return base.Underlying.GetStream(level, scope, guid, index);
	}

	public IList<Tuple<Guid, uint>> EnumerateStreams(SPFileLevel? level = null, string scope = "/preview/")
	{
		ULS.SendTraceTag(36282564u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SPFileWrapper:: Enumerating streams");
		return base.Underlying.EnumerateStreams(level, scope);
	}

	public Stream OpenBinaryStream()
	{
		return base.Underlying.OpenBinaryStream();
	}

	public void SaveBinary(Stream contentStream)
	{
		base.Underlying.SaveBinary(contentStream);
	}

	public void SetStreams(IEnumerable<Tuple<Guid, uint, Stream>> streamTuples, string scope, SPFileSaveBinaryParameters saveParams, SPFileLevel? level)
	{
		base.Underlying.SetStreams(level, scope, streamTuples, saveParams);
	}

	public void UpdateFile(SPFileUpdateInformation parameters)
	{
		if (parameters != null)
		{
			base.Underlying.Update(parameters);
		}
		else
		{
			base.Underlying.Update();
		}
		Update();
	}

	public void WriteFileActivityLog(SharePointAuditOperation operation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SPFile.WriteFileActivityLog(base.Underlying, operation, (SPResourcePath)null, (string)null, (string)null, default(Guid), default(Guid), false, 0L);
	}
}
