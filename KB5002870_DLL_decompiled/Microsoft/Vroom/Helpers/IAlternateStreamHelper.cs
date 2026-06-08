using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Helpers;

internal interface IAlternateStreamHelper
{
	void GetExtendedGuidFromStreamName(string fullName, out Guid streamGuid, out uint streamIndex);

	string GetStreamNameFromExtendedGuid(Guid streamGuid, uint streamIndex);

	Stream GetAlternateStream(ISPFile spFile, string streamName, out bool requestedStreamDoesNotExist, SPFileLevel? streamLevel = null, string ifNotExistReturn = null);

	void SetAlternateStreams(IEnumerable<Tuple<Guid, uint, Stream>> streamTuples, ISPFile spFile, SPFileLevel? level = null);

	void SetAlternateStreams(SPAppRequestContext appContext, IEnumerable<Tuple<Guid, uint, Stream>> streamTuples, SPFile spFile, SPFileLevel? level = null);
}
