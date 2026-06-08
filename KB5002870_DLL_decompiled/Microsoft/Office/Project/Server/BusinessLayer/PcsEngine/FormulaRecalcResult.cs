using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class FormulaRecalcResult
{
	[DataMember]
	public ICollection<SingleDataChange> formulaResults { get; internal set; }
}
