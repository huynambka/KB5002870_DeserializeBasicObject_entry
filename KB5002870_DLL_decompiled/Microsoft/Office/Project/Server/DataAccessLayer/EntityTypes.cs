using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct EntityTypes
{
	public static Guid Task = new Guid("5790f07d-8dea-4ac5-92b1-31bee59e996c");

	public static Guid Assignment = new Guid("fb1e561f-0cb7-4af1-a3fb-ed9552a96c0c");

	public static Guid AssignmentSaved = new Guid("5a6e1d10-e108-4c03-b48f-68d44300909d");

	public static Guid Resource = new Guid("fd2b4243-9cb8-480e-9df8-c6be42844b8f");

	public static Guid ResourcePlan = new Guid("0000682b-9ba6-4e96-8940-9d258f6ec214");

	public static Guid Project = new Guid("f3b12a23-9c66-4b6a-82cb-d9067e9c19ae");

	public static Guid Calendar = new Guid("3da0f23d-e63f-4ead-8bf1-9981043fa4fc");

	public static Guid TaskDependency = new Guid("f3d37f1d-bd6d-4704-a193-809b68df5260");
}
