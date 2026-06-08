using System;

namespace Microsoft.Office.Project.Server.Library;

public class CubeBuildingService
{
	public static readonly int MAX_OLAP_DATABASES = 100;

	public static readonly Guid CubeProjectNonTimephased = new Guid("90A5671B-37FE-41D0-92F8-225C067DD2D9");

	public static readonly Guid CubeResourceNonTimephased = new Guid("82D3EE49-B2D0-4EE7-AE1D-2F4622CF2EAB");

	public static readonly Guid CubeResourceTimephased = new Guid("BAD2CCAD-028D-4F94-864D-578AA85B16C8");

	public static readonly Guid CubeTaskNonTimephased = new Guid("08BA2238-790A-43F6-8CEE-5A9FECE32264");

	public static readonly Guid CubeAssignmentNonTimephased = new Guid("1C7857F9-3A56-4E27-B8A8-6271ED6E6C86");

	public static readonly Guid CubeAssignmentTimephased = new Guid("C0447427-6C31-4A0D-9FDE-A284639149C2");

	public static readonly Guid CubeTimesheet = new Guid("E379B4A3-E086-4B17-89E6-A506FDFC439F");

	public static readonly Guid CubeEpmTimesheet = new Guid("A145C5F3-4933-4B8B-85D2-A87573B2564A");

	public static readonly Guid CubeWssIssue = new Guid("1373C5D3-F0E7-4107-88CF-BD761ACDD10E");

	public static readonly Guid CubeWssRisk = new Guid("8BBB7636-D4E8-4643-B165-C1D74543BE7C");

	public static readonly Guid CubeWssDeliverable = new Guid("16600F82-A309-43AC-B99D-C49E3F3EDC14");

	public static readonly Guid CubePortfolioAnalyzerVirtual = new Guid("1F1538B3-382E-4A2D-A798-D26C61D81C6A");

	public static readonly Guid CubeTimesheetVirtual = new Guid("4854D0FB-3776-459C-A1B7-D3D6AA4003B6");

	public static readonly Guid CubeWssVirtual = new Guid("38A4DCE0-CCAE-4F87-B711-D57242DFACBC");
}
