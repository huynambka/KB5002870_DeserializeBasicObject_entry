namespace Microsoft.ProjectServer;

public interface IChangedEntity
{
	string[] ChangedProperties { get; }

	object GetExpandoFieldValues(string fieldName);
}
