using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class BaselineData
{
	[DataMember]
	public ICollection<int> lastSavedDates { get; internal set; }
}
