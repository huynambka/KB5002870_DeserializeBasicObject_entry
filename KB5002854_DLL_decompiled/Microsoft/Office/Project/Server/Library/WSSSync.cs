using System;

namespace Microsoft.Office.Project.Server.Library;

public class WSSSync
{
	public const string TitleFieldName = "Title";

	public const string StartDateFieldName = "StartDate";

	public const string FinishDateFieldName = "FinishDate";

	public const string PriorityFieldName = "Priority";

	public const string AssignedToFieldName = "AssignedTo";

	public const string PercentCompleteFieldName = "PercentComplete";

	public const string DescriptionFieldName = "Notes";

	public static readonly Guid TitleFieldUid = new Guid("{9594AB82-F7FD-4336-A387-F5D842E53EA5}");

	public static readonly Guid StartDateFieldUid = new Guid("{870004DC-A44C-4f5d-9CC9-72CE3025481B}");

	public static readonly Guid FinishDateFieldUid = new Guid("{0328D1C7-FC8B-4c41-BD58-66C1A4FF390A}");

	public static readonly Guid PriorityFieldUid = new Guid("{CDA3B2EE-9AF8-4d59-9581-1B682FD5FD6D}");

	public static readonly Guid AssignedToFieldUid = new Guid("{914829A1-3151-48c4-8F40-6D9E8D5BFD0F}");

	public static readonly Guid PercentCompleteFieldUid = new Guid("{041965EB-BB89-4be9-8843-7A40F78F8EE4}");

	public static readonly Guid DescriptionFieldUid = new Guid("{9EB68D1F-CAA3-41a8-8F6F-E97AE9FD0717}");
}
