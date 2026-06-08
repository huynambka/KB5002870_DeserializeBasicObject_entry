using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint;
using Microsoft.Vroom.Models;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPFile : ISPFileOrFolder, IHaveETag, IHaveModifiedDateTime, IHaveCTag, IHaveTag, IAmPreconditioned
{
	string FullUrl { get; }

	DateTime TimeCreated { get; }

	void Delete(string eTag = null);

	Stream GetStream(SPFileLevel? level, string scope, Guid guid, uint index);

	IList<Tuple<Guid, uint>> EnumerateStreams(SPFileLevel? level = null, string scope = "/preview/");

	Stream OpenBinaryStream();

	void SaveBinary(Stream contentStream);

	void SetStreams(IEnumerable<Tuple<Guid, uint, Stream>> streamTuples, string scope, SPFileSaveBinaryParameters saveParams, SPFileLevel? level);

	void UpdateFile(SPFileUpdateInformation parameters = null);

	void WriteFileActivityLog(SharePointAuditOperation operation);
}
