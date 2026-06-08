using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class FormulaCustomFieldData
{
	[DataMember]
	public ICollection<CustomFieldDescription> cfDescriptions { get; internal set; }

	[DataMember]
	public ICollection<CustomFieldDependency> dependencies { get; internal set; }
}
