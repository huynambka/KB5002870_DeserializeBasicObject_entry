using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

[DataContract]
internal sealed class ActivityData
{
	public IList<ActivityDataEdge> Edges { get; set; }

	public string AuthorEmail { get; set; }

	public string AuthorName { get; set; }

	public string EditorEmail { get; set; }

	public string EditorName { get; set; }

	public DateTimeOffset LastModified { get; set; }

	public DateTimeOffset Created { get; set; }
}
