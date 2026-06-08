using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.RankerTuning;

[CollectionDataContract]
[Serializable]
public class Fields : NamedIDCollection<Field, int>
{
}
