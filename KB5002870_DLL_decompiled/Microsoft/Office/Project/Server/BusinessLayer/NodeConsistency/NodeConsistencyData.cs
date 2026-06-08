namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal class NodeConsistencyData
{
	private ProjectTable _projects;

	private TaskTable _tasks;

	private ResourceTable _resources;

	private AssignmentTable _assignments;

	private CalendarTable _calendars;

	public ProjectTable Projects => _projects;

	public TaskTable Tasks => _tasks;

	public ResourceTable Resources => _resources;

	public AssignmentTable Assignments => _assignments;

	public CalendarTable Calendars => _calendars;

	public NodeConsistencyData()
	{
		_projects = new ProjectTable();
		_tasks = new TaskTable();
		_resources = new ResourceTable();
		_assignments = new AssignmentTable();
		_calendars = new CalendarTable();
	}
}
