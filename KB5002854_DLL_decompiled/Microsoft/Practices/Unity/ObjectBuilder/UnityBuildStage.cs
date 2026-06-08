namespace Microsoft.Practices.Unity.ObjectBuilder;

public enum UnityBuildStage
{
	Setup,
	TypeMapping,
	Lifetime,
	PreCreation,
	Creation,
	Initialization,
	PostInitialization
}
