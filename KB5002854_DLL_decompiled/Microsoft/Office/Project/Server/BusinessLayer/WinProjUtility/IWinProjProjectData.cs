using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal interface IWinProjProjectData
{
	string[] CustomFieldValuesColumns { get; }

	short DataFormatVersion { get; }

	int[] GetNonBooleanPropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId);

	int[] GetBooleanPropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId);

	int[] GetFixedPropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId);

	int[] GetCustomRowFixedPropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId);

	int[] GetSaveOnlyPropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId);

	bool IsLoadOnlyProperty(IProjectServerSqlSessionProvider provider, ContainerID cntrId, int pid);

	bool IsValidProperty(IProjectServerSqlSessionProvider provider, ContainerID cntrId, int pid);

	int[] GetBaselineFixedPropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId);

	int[] GetBaselinePropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId);

	Property GetPrototypeBaselineProperty(IProjectServerSqlSessionProvider provider, ContainerID cntrId, int pid);

	bool IsBaselineProperty(IProjectServerSqlSessionProvider provider, ContainerID cntrId, int pid);

	bool IsBaselineProperty(IProjectServerSqlSessionProvider provider, int pid);

	short GetBaselineNumber(IProjectServerSqlSessionProvider provider, ContainerID cntrId, int pid);

	int[] GetBaselineProperties(IProjectServerSqlSessionProvider provider, ContainerID cntrId, short baselineNum);

	string GetBaselinePropertySqlName(IProjectServerSqlSessionProvider provider, int pid);

	int GetBaselinePropertyPid(IProjectServerSqlSessionProvider provider, string sqlName);

	bool IsBaselineScheduledPidWithEstimateCounterpart(IProjectServerSqlSessionProvider provider, int pid);

	string GetBaselineEstimateFromScheduledField(IProjectServerSqlSessionProvider provider, string fieldName);

	string GetBaselineScheduledFromEstimateField(IProjectServerSqlSessionProvider provider, string fieldName);
}
