using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
[KnownType(typeof(BaseValue))]
public class OperationChange : BaseChange
{
	[DataMember]
	public BaseValue baseValue { get; internal set; }

	public OperationChange()
	{
	}

	public OperationChange(BaseValue baseValue)
	{
		this.baseValue = baseValue;
	}
}
