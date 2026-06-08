namespace Microsoft.Office.Project.Conversion;

public interface ITaskLink
{
	string ProjectName { get; }

	IDuration LagDuration { get; }

	int? TaskId { get; }

	TaskLinkType Type { get; }
}
