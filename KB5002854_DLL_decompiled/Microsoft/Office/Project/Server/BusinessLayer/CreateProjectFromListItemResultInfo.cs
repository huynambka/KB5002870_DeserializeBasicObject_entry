using System;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[DataContract]
[Serializable]
public class CreateProjectFromListItemResultInfo
{
	private Collection<string> errors = new Collection<string>();

	private Collection<string> warnings = new Collection<string>();

	[DataMember]
	public Guid projUid { get; set; }

	[DataMember]
	public string projectName { get; set; }

	[DataMember]
	public Collection<string> Errors => errors;

	[DataMember]
	public Collection<string> Warnings => warnings;

	public void AddError(string err)
	{
		errors.Add(err);
	}

	public void AddWarning(string warn)
	{
		warnings.Add(warn);
	}
}
